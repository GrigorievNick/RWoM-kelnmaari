using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic
{
    // Battle branding: while drafted, a brander with the toggle on brands a drafted ally (or own golem) in line of sight
    // and within the brand's own range (capped at Radius) that lacks a chosen brand, one brand every PulseTicks.
    // Brands spread: the target holding the fewest chosen brands goes first, nearest on ties. Same effect, mana and XP
    // as a manual cast. Keeps ManaReserve and never adds a brand link that would drop mana regen below MinRegen.
    // Brands do not expire while their brander lives and keeps the link, so live own brands are never recast;
    // an own brand whose link was lost, or a brand whose brander is gone (decaying), is recast. Another caster's live
    // brand is never overwritten.
    public static class BattleBranding
    {
        public const float Radius = 40f;
        public const float RadiusSq = Radius * Radius;
        public const int PulseTicks = 120;
        // Mod settings (default 20% each). MinRegen: lowest mana regen (1 = 100%) a new brand link may leave; manual brand casts use it too
        public static float ManaReserve => ModOptions.ExtendedSettings.Get.brandManaReserve;
        public static float MinRegen => ModOptions.ExtendedSettings.Get.brandMinRegen;

        public enum Block { None, Mana, Regen }

        public sealed class BrandSpell
        {
            public TMAbilityDef ability;
            public HediffDef hediff;
            public Verb_Brand verb;
            public BrandTargetsExtension targets;
        }

        private static List<BrandSpell> all;
        private static Dictionary<AbilityUser.AbilityDef, BrandSpell> byAbility;
        private static readonly List<BrandSpell> tmpChosen = new List<BrandSpell>();
        private static readonly List<Pawn> tmpTargets = new List<Pawn>();
        private static readonly List<Pawn> tmpColonists = new List<Pawn>();
        private static readonly List<float> tmpCost = new List<float>();
        private static readonly List<float> tmpRangeSq = new List<float>();

        private static void EnsureCache()
        {
            if (all != null) return;
            all = new List<BrandSpell>();
            byAbility = new Dictionary<AbilityUser.AbilityDef, BrandSpell>();
            foreach (TMAbilityDef def in DefDatabase<TMAbilityDef>.AllDefsListForReading)
            {
                Type verbClass = def.MainVerb?.verbClass;
                if (verbClass == null || verbClass.IsAbstract || !typeof(Verb_Brand).IsAssignableFrom(verbClass)) continue;
                try
                {
                    var verb = (Verb_Brand)Activator.CreateInstance(verbClass);
                    HediffDef hediff = verb.BrandEffect;
                    if (hediff != null)
                    {
                        var entry = new BrandSpell { ability = def, hediff = hediff, verb = verb, targets = def.GetModExtension<BrandTargetsExtension>() };
                        all.Add(entry);
                        byAbility[def] = entry;
                    }
                }
                catch (Exception e)
                {
                    Log.Warning("[TM] Battle branding skips " + def.defName + ": " + e.Message);
                }
            }
        }

        // Every ability whose verb is a Verb_Brand, so new brands join without changes here
        public static List<BrandSpell> All
        {
            get
            {
                EnsureCache();
                return all;
            }
        }

        public static bool HasAnyKnown(Pawn p)
        {
            CompAbilityUserMagic comp = p?.GetCompAbilityUserMagic();
            var powers = comp?.AbilityData?.Powers;
            if (comp == null || !comp.IsMagicUser || powers == null || powers.Count == 0) return false;
            EnsureCache();
            for (int i = 0; i < powers.Count; i++)
            {
                AbilityUser.AbilityDef def = powers[i]?.Def;
                if (def != null && byAbility.ContainsKey(def)) return true;
            }
            return false;
        }

        public static List<BrandSpell> Known(Pawn p)
        {
            var result = new List<BrandSpell>();
            CompAbilityUserMagic comp = p?.GetCompAbilityUserMagic();
            var powers = comp?.AbilityData?.Powers;
            if (comp == null || !comp.IsMagicUser || powers == null || powers.Count == 0) return result;
            EnsureCache();
            for (int i = 0; i < all.Count; i++)
            {
                BrandSpell b = all[i];
                if (Golems.Extended.GolemFeatureToggles.BrandOff(b.hediff)) continue;
                for (int j = 0; j < powers.Count; j++)
                {
                    if (powers[j]?.Def == b.ability)
                    {
                        result.Add(b);
                        break;
                    }
                }
            }
            return result;
        }

        private static void CollectChosen(Pawn caster, CompAbilityUserMagic comp, GameComponent_BattleBranding state, List<BrandSpell> outList)
        {
            outList.Clear();
            var powers = comp?.AbilityData?.Powers;
            if (powers == null || powers.Count == 0) return;
            EnsureCache();
            for (int i = 0; i < all.Count; i++)
            {
                BrandSpell b = all[i];
                if (Golems.Extended.GolemFeatureToggles.BrandOff(b.hediff)) continue;
                if (!state.IsChosen(caster, b.ability.defName)) continue;
                for (int j = 0; j < powers.Count; j++)
                {
                    if (powers[j]?.Def == b.ability)
                    {
                        outList.Add(b);
                        break;
                    }
                }
            }
        }

        // Regen one more brand link costs; same formula as CompAbilityUserMagic.ResolveEnchantments
        public static float BrandUpkeep(CompAbilityUserMagic comp)
        {
            TMAbilityDef branding = TorannMagicDefOf.TM_Branding;
            if (branding == null || comp?.MagicData == null) return 0f;
            float cost = comp.SustainedUpkeep(branding, true).Regen;
            if (comp.sigilSurging)
                cost *= 5f * (1f - .1f * (comp.MagicData.GetSkill_Efficiency(TorannMagicDefOf.TM_SigilSurge)?.level ?? 0));
            if (comp.sigilDraining)
                cost *= 1.5f * (1f - .2f * (comp.MagicData.GetSkill_Efficiency(TorannMagicDefOf.TM_SigilDrain)?.level ?? 0));
            return Mathf.Max(0f, cost);
        }

        // True if branding target adds a new link that drops a player brander's regen below MinRegen
        public static bool RegenBlocked(CompAbilityUserMagic comp, Pawn target, HediffDef brand, out float regenAfter)
        {
            regenAfter = comp?.mpRegenRate ?? 1f;
            if (Current.Game?.World?.factionManager == null) return false;
            Faction player = Faction.OfPlayerSilentFail;
            if (player == null || comp?.Pawn?.Faction != player || target?.health?.hediffSet == null || brand == null) return false;
            Hediff held = target.health.hediffSet.GetFirstHediffOfDef(brand);
            if (held?.TryGetComp<HediffComp_BrandingBase>()?.BranderPawn == comp.Pawn && IsLinked(comp, target, brand)) return false; // a refresh adds no link
            float upkeep = BrandUpkeep(comp);
            if (upkeep <= 0f) return false;
            regenAfter = comp.mpRegenRate - upkeep;
            return regenAfter < MinRegen;
        }

        public static string RegenBlockedText(Pawn brander, CompAbilityUserMagic comp, float regenAfter)
            => "TM_BrandBlockedRegen".Translate(brander.LabelShort, Pct(comp.mpRegenRate), Pct(regenAfter), Pct(MinRegen));

        public static int Pct(float f) => Mathf.RoundToInt(f * 100f);

        // Battle branding reach of one brand: its own verb range, capped at Radius
        public static float RangeOf(BrandSpell b)
        {
            float range = b?.ability?.MainVerb?.range ?? 0f;
            return range > 0f ? Mathf.Min(range, Radius) : Radius;
        }

        // Largest reach among brands, for tooltips
        public static float MaxRange(List<BrandSpell> brands)
        {
            float max = 0f;
            if (brands != null)
            {
                for (int i = 0; i < brands.Count; i++) max = Mathf.Max(max, RangeOf(brands[i]));
            }
            return max > 0f ? max : Radius;
        }

        // True if the brander's link list holds this exact brand on this target
        public static bool IsLinked(CompAbilityUserMagic comp, Pawn target, HediffDef brand)
        {
            if (comp == null) return false;
            List<Pawn> pawns = comp.BrandPawns;
            List<HediffDef> defs = comp.BrandDefs;
            int n = Math.Min(pawns.Count, defs.Count);
            for (int i = 0; i < n; i++)
            {
                if (pawns[i] == target && defs[i] == brand) return true;
            }
            return false;
        }

        // True if the caster may (re)brand: no brand, a brand whose brander is gone (decaying), or the caster's own brand
        // that lost its link and would expire. A live own brand needs no refresh; another caster's brand is never overwritten.
        public static bool NeedsBrand(Pawn caster, CompAbilityUserMagic comp, Pawn t, HediffDef brand)
        {
            Hediff held = t.health.hediffSet.GetFirstHediffOfDef(brand);
            if (held == null) return true;
            HediffComp_BrandingBase marker = held.TryGetComp<HediffComp_BrandingBase>();
            if (marker == null) return false;
            Pawn brander = marker.BranderPawn;
            if (brander == null || brander.Dead || brander.Destroyed) return true;
            return brander == caster && (marker.ShouldRemove || !IsLinked(comp, t, brand));
        }

        // Golem target rule: own golems only, and with followOnly only those that follow their drafted master
        public static bool GolemQualifies(Pawn t, Pawn caster, bool followOnly)
        {
            if (!(t is Golems.TMPawnGolem)) return false;
            Golems.CompGolem golem = t.TryGetComp<Golems.CompGolem>();
            if (golem == null || golem.pawnMaster != caster) return false;
            return !followOnly || (golem.followsMaster && golem.followsMasterDrafted);
        }

        // Tries one brand for one brander; true if a brand was cast
        public static bool TryPulse(Pawn caster, GameComponent_BattleBranding state)
        {
            if (caster?.Map == null || caster.Dead || caster.Downed || !caster.Drafted)
            {
                state.SetBlock(caster, Block.None);
                return false;
            }
            CompAbilityUserMagic comp = caster.GetCompAbilityUserMagic();
            Need_Mana mana = comp?.Mana;
            if (mana == null || !comp.IsMagicUser)
            {
                state.SetBlock(caster, Block.None);
                return false;
            }
            CollectChosen(caster, comp, state, tmpChosen);
            if (tmpChosen.Count == 0)
            {
                state.SetBlock(caster, Block.None);
                return false;
            }

            float reserve = ManaReserve * Mathf.Max(0.01f, mana.MaxLevel);
            float scanSq = 0f;
            tmpCost.Clear();
            tmpRangeSq.Clear();
            for (int bi = 0; bi < tmpChosen.Count; bi++)
            {
                float r = RangeOf(tmpChosen[bi]);
                tmpRangeSq.Add(r * r);
                if (r * r > scanSq) scanSq = r * r;
                tmpCost.Add(comp.ActualManaCost(tmpChosen[bi].ability));
            }

            Map map = caster.Map;
            IntVec3 cPos = caster.Position;
            bool golemFollowOnly = state.GolemsFollowOnly(caster);
            tmpTargets.Clear();
            IReadOnlyList<Pawn> playerPawns = map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer);
            for (int i = 0; i < playerPawns.Count; i++)
            {
                Pawn t = playerPawns[i];
                if (t == null || t == caster || t.Dead || t.health?.hediffSet == null) continue;
                if (!t.Drafted && !GolemQualifies(t, caster, golemFollowOnly)) continue;
                if ((t.Position - cPos).LengthHorizontalSquared > scanSq) continue;
                if (t.Position.Fogged(map)) continue;
                if (!GenSight.LineOfSight(cPos, t.Position, map, skipFirstCell: true)) continue;
                tmpTargets.Add(t);
            }

            // Pick the target holding the fewest chosen brands (nearest on ties) that has a castable brand
            Pawn best = null;
            BrandSpell bestBrand = null;
            float bestCost = 0f;
            int bestHeld = int.MaxValue;
            int bestDist = int.MaxValue;
            bool sawMana = false, sawRegen = false;
            float regenAfter = 0f;
            for (int ti = 0; ti < tmpTargets.Count; ti++)
            {
                Pawn t = tmpTargets[ti];
                int dist = (t.Position - cPos).LengthHorizontalSquared;
                int held = 0;
                for (int bi = 0; bi < tmpChosen.Count; bi++)
                {
                    if (t.health.hediffSet.HasHediff(tmpChosen[bi].hediff) && !NeedsBrand(caster, comp, t, tmpChosen[bi].hediff)) held++;
                }
                if (held > bestHeld || (held == bestHeld && dist >= bestDist)) continue;
                for (int bi = 0; bi < tmpChosen.Count; bi++)
                {
                    BrandSpell b = tmpChosen[bi];
                    if (dist > tmpRangeSq[bi]) continue;
                    if (!NeedsBrand(caster, comp, t, b.hediff)) continue;
                    if (!b.verb.Accepts(caster, t) || (b.targets != null && !b.targets.Allows(t))) continue;
                    if (mana.CurLevel - tmpCost[bi] < reserve)
                    {
                        sawMana = true; // too expensive now; a cheaper brand may still fit
                        continue;
                    }
                    if (RegenBlocked(comp, t, b.hediff, out float after))
                    {
                        sawRegen = true;
                        regenAfter = after;
                        continue;
                    }
                    best = t;
                    bestBrand = b;
                    bestCost = tmpCost[bi];
                    bestHeld = held;
                    bestDist = dist;
                    break;
                }
            }
            tmpTargets.Clear();
            tmpChosen.Clear();

            if (best != null && Cast(caster, comp, best, bestBrand, bestCost))
            {
                state.SetBlock(caster, Block.None);
                return true;
            }
            if (best == null && sawRegen) state.SetBlock(caster, Block.Regen, regenAfter, comp.mpRegenRate);
            else if (best == null && sawMana) state.SetBlock(caster, Block.Mana);
            else state.SetBlock(caster, Block.None); // nothing left to brand
            return false;
        }

        internal static List<Pawn> ColonistsBuffer => tmpColonists;

        private static bool Cast(Pawn caster, CompAbilityUserMagic comp, Pawn target, BrandSpell b, float cost)
        {
            TM_Action.UpdateBrand(target, caster, comp, b.hediff);
            var marker = target.health.hediffSet.GetFirstHediffOfDef(b.hediff)?.TryGetComp<HediffComp_BrandingBase>();
            if (marker == null) return false;
            marker.BranderPawn = caster;
            marker.ShouldRemove = false; // relinked: a lost-link or brander-less brand would otherwise be removed
            comp.Mana.UseMagicPower(cost);
            float xpMultiplier = ModOptions.Settings.Instance?.xpMultiplier ?? 1f;
            comp.MagicUserXP += Mathf.Clamp((int)(b.ability.manaCost * 300f * comp.xpGain * xpMultiplier), 0, 9999);
            if (target.Map != null) b.verb.DrawBrandEffect(target);
            return true;
        }
    }

    // On a brand's TMAbilityDef: battle branding casts it only on magic users and the listed races
    public class BrandTargetsExtension : DefModExtension
    {
        public bool magicUsersOnly;
        public List<ThingDef> alsoRaces;

        public bool Allows(Pawn t)
            => !magicUsersOnly || t.GetCompAbilityUserMagic()?.IsMagicUser == true || (alsoRaces?.Contains(t.def) ?? false);
    }

    [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetGizmos))]
    public static class BattleBrandingGizmo
    {
        private static IEnumerable<Gizmo> AppendGizmo(IEnumerable<Gizmo> src, Gizmo extra)
        {
            if (src != null)
            {
                foreach (Gizmo g in src) yield return g;
            }
            yield return extra;
        }

        public static void Postfix(Pawn __instance, ref IEnumerable<Gizmo> __result)
        {
            try
            {
                Pawn p = __instance;
                if (p == null || !ModOptions.ExtendedSettings.Get.battleBranding) return;
                if (!p.IsColonistPlayerControlled || Find.Selector?.IsSelected(p) != true) return;
                if (!BattleBranding.HasAnyKnown(p)) return;
                List<BattleBranding.BrandSpell> known = BattleBranding.Known(p);   // empty when its brands are switched off
                if (known.Count == 0) return;
                __result = AppendGizmo(__result, new Command_BattleBranding(p, known));
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[TM] Battle branding button failed; it is hidden. " + e, 0x5EB4A11);
            }
        }
    }

    // Battle branding options on the Branding page (Brands window)
    [StaticConstructorOnStartup]
    public static class BattleBrandingBrandsSection
    {
        static BattleBrandingBrandsSection()
        {
            Func<Rect, Pawn, float> previous = Brands.BrandsWindow.DrawExtraSection;
            Brands.BrandsWindow.DrawExtraSection = (rect, brander) =>
            {
                float used = previous != null ? previous(rect, brander) : 0f;
                return used + Draw(new Rect(rect.x, rect.y + used, rect.width, rect.height - used), brander);
            };
        }

        public static float Draw(Rect rect, Pawn brander)
        {
            GameComponent_BattleBranding state = GameComponent_BattleBranding.Get();
            if (state == null || brander == null || !ModOptions.ExtendedSettings.Get.battleBranding || !BattleBranding.HasAnyKnown(brander)) return 0f;
            Rect row = new Rect(rect.x, rect.y, rect.width, 24f);
            bool on = state.GolemsFollowOnly(brander);
            bool before = on;
            Widgets.CheckboxLabeled(row, "TM_BattleBrandingGolemsFollowOnly".Translate(), ref on);
            TooltipHandler.TipRegion(row, "TM_BattleBrandingGolemsFollowOnlyDesc".Translate());
            if (on != before) state.SetGolemsFollowOnly(brander, on);
            return 28f;
        }
    }

    public class Command_BattleBranding : Command_Toggle
    {
        private readonly Pawn pawn;
        private readonly List<BattleBranding.BrandSpell> known;

        public Command_BattleBranding(Pawn pawn, List<BattleBranding.BrandSpell> known)
        {
            this.pawn = pawn;
            this.known = known;
            GameComponent_BattleBranding state = GameComponent_BattleBranding.Get();
            defaultLabel = "TM_BattleBranding".Translate();
            var chosenLabels = new List<string>(known.Count);
            for (int i = 0; i < known.Count; i++)
            {
                var b = known[i];
                if (state != null && state.IsChosen(pawn, b.ability.defName))
                    chosenLabels.Add(b.ability.label);
            }
            string chosen = chosenLabels.Count > 0 ? string.Join(", ", chosenLabels) : "TM_BattleBrandingNone".Translate().ToString();
            defaultDesc = "TM_BattleBrandingDesc".Translate((int)BattleBranding.MaxRange(known), chosen);
            CompAbilityUserMagic comp = pawn.GetCompAbilityUserMagic();
            if (comp != null)
            {
                defaultDesc += "\n\n" + "TM_BattleBrandingRegen".Translate(BattleBranding.Pct(comp.mpRegenRate),
                    BattleBranding.Pct(BattleBranding.BrandUpkeep(comp)), BattleBranding.Pct(BattleBranding.MinRegen));
            }
            BattleBranding.Block block = state?.GetBlock(pawn) ?? BattleBranding.Block.None;
            if (block != BattleBranding.Block.None && state.IsEnabled(pawn))
            {
                defaultLabel = "TM_BattleBrandingPaused".Translate();
                string why = block == BattleBranding.Block.Regen
                    ? "TM_BattleBrandBlockedRegenShort".Translate(BattleBranding.Pct(BattleBranding.MinRegen)).ToString()
                    : "TM_BattleBrandBlockedManaShort".Translate(BattleBranding.Pct(BattleBranding.ManaReserve)).ToString();
                defaultDesc += "\n\n" + why.Colorize(ColorLibrary.RedReadable);
            }
            icon = TorannMagicDefOf.TM_Branding?.uiIcon ?? known[0].ability.uiIcon ?? BaseContent.BadTex;
            isActive = () => GameComponent_BattleBranding.Get()?.IsEnabled(pawn) ?? false;
            toggleAction = () =>
            {
                GameComponent_BattleBranding s = GameComponent_BattleBranding.Get();
                s?.SetEnabled(pawn, !s.IsEnabled(pawn));
            };
        }

        public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions
        {
            get
            {
                GameComponent_BattleBranding state = GameComponent_BattleBranding.Get();
                if (state == null) yield break;
                for (int i = 0; i < known.Count; i++)
                {
                    BattleBranding.BrandSpell b = known[i];
                    string defName = b.ability.defName;
                    bool on = state.IsChosen(pawn, defName);
                    string label = (on ? "[x] " : "[  ] ") + b.ability.label.CapitalizeFirst();
                    yield return new FloatMenuOption(label, () => state.SetChosen(pawn, defName, !on));
                }
            }
        }
    }

    // Per-pawn battle branding settings, saved with the game; pulses every PulseTicks (O(1) runtime caches)
    public sealed class GameComponent_BattleBranding : GameComponent
    {
        private const int MoteEvery = 600;
        private const int SameMessageEvery = 2500;

        private List<string> enabled = new List<string>();
        private Dictionary<string, string> chosen = new Dictionary<string, string>();
        // branders already given the "on for new branders" default (mod setting)
        private HashSet<string> defaulted = new HashSet<string>();
        // branders who also brand golems that don't follow them while drafted; empty on old saves = follow-only for all
        private HashSet<string> allGolems = new HashSet<string>(StringComparer.Ordinal);
        // Not saved: per-pulse lookup keyed by thingIDNumber so it doesn't build the ThingID string
        private readonly Dictionary<int, bool> followOnlyCache = new Dictionary<int, bool>();

        private HashSet<string> enabledSet = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, HashSet<string>> chosenSets = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        // Not saved: why each brander's last pulse cast nothing, and when the player was last told
        private readonly Dictionary<string, BattleBranding.Block> blocks = new Dictionary<string, BattleBranding.Block>();
        private readonly Dictionary<string, int> lastMote = new Dictionary<string, int>();
        private readonly Dictionary<string, int> lastMessageTick = new Dictionary<string, int>();
        private readonly Dictionary<string, BattleBranding.Block> lastMessageBlock = new Dictionary<string, BattleBranding.Block>();

        public GameComponent_BattleBranding(Game game)
        {
        }

        public static GameComponent_BattleBranding Get() => Current.Game?.GetComponent<GameComponent_BattleBranding>();

        public BattleBranding.Block GetBlock(Pawn p)
            => p != null && blocks.TryGetValue(p.ThingID, out BattleBranding.Block b) ? b : BattleBranding.Block.None;

        // Records why a pulse cast nothing and tells the player: a message on change, floating text every 10 s
        public void SetBlock(Pawn p, BattleBranding.Block block, float regenAfter = 0f, float regenNow = 0f)
        {
            if (p == null) return;
            string id = p.ThingID;
            BattleBranding.Block prev = GetBlock(p);
            blocks[id] = block;
            if (block == BattleBranding.Block.None) return;
            int now = Find.TickManager.TicksGame;
            bool regen = block == BattleBranding.Block.Regen;

            if (prev != block)
            {
                bool sameAsLast = lastMessageBlock.TryGetValue(id, out BattleBranding.Block lb) && lb == block
                    && lastMessageTick.TryGetValue(id, out int lt) && now - lt < SameMessageEvery;
                if (!sameAsLast)
                {
                    string text = regen
                        ? "TM_BattleBrandBlockedRegen".Translate(p.LabelShort, BattleBranding.Pct(regenNow), BattleBranding.Pct(regenAfter), BattleBranding.Pct(BattleBranding.MinRegen)).ToString()
                        : "TM_BattleBrandBlockedMana".Translate(p.LabelShort, BattleBranding.Pct(BattleBranding.ManaReserve)).ToString();
                    Messages.Message(text, p, regen ? MessageTypeDefOf.NegativeEvent : MessageTypeDefOf.CautionInput, false);
                    lastMessageBlock[id] = block;
                    lastMessageTick[id] = now;
                }
            }

            if (p.Map != null && (prev != block || !lastMote.TryGetValue(id, out int lm) || now - lm >= MoteEvery))
            {
                string mote = (regen ? "TM_BattleBrandMoteRegen" : "TM_BattleBrandMoteMana").Translate();
                MoteMaker.ThrowText(p.DrawPos, p.Map, mote, regen ? new Color(1f, 0.35f, 0.35f) : new Color(1f, 0.85f, 0.3f), 3.5f);
                lastMote[id] = now;
            }
        }

        public bool IsEnabled(Pawn p) => p != null && enabledSet.Contains(p.ThingID);

        // On (default): battle branding brands only own golems that follow their master while drafted
        public bool GolemsFollowOnly(Pawn p)
        {
            if (p == null) return true;
            if (!followOnlyCache.TryGetValue(p.thingIDNumber, out bool on))
            {
                on = !allGolems.Contains(p.ThingID);
                followOnlyCache[p.thingIDNumber] = on;
            }
            return on;
        }

        public void SetGolemsFollowOnly(Pawn p, bool on)
        {
            if (p == null) return;
            if (on) allGolems.Remove(p.ThingID);
            else allGolems.Add(p.ThingID);
            followOnlyCache[p.thingIDNumber] = on;
        }

        public void SetEnabled(Pawn p, bool on)
        {
            if (p == null) return;
            string id = p.ThingID;
            if (on) enabledSet.Add(id);
            else enabledSet.Remove(id);
        }

        private HashSet<string> GetChosenSet(string id, bool create)
        {
            if (chosenSets.TryGetValue(id, out HashSet<string> set)) return set;
            if (!chosen.TryGetValue(id, out string s) || string.IsNullOrEmpty(s))
            {
                if (!create) return null;
                set = new HashSet<string>(StringComparer.Ordinal);
                chosenSets[id] = set;
                return set;
            }
            set = new HashSet<string>(s.Split(','), StringComparer.Ordinal);
            set.Remove(string.Empty);
            chosenSets[id] = set;
            return set;
        }

        public bool IsChosen(Pawn p, string brand)
        {
            if (p == null || string.IsNullOrEmpty(brand)) return false;
            HashSet<string> set = GetChosenSet(p.ThingID, false);
            return set != null && set.Contains(brand);
        }

        public void SetChosen(Pawn p, string brand, bool on)
        {
            if (p == null || string.IsNullOrEmpty(brand)) return;
            string id = p.ThingID;
            HashSet<string> set = GetChosenSet(id, on);
            if (set == null) return;
            if (on) set.Add(brand);
            else set.Remove(brand);
            chosen[id] = string.Join(",", set);
        }

        // Mod setting "on for new branders": a colonist who knows a brand starts with battle branding on, once
        private void ApplyDefaults()
        {
            foreach (Map map in Find.Maps)
            {
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (defaulted.Contains(p.ThingID) || BattleBranding.Known(p).Count == 0) continue;
                    defaulted.Add(p.ThingID);
                    SetEnabled(p, true);
                }
            }
        }

        public override void GameComponentTick()
        {
            ModOptions.ExtendedSettings s = ModOptions.ExtendedSettings.Get;
            if (!s.battleBranding) return;
            if (s.battleBrandingDefaultOn && Find.TickManager.TicksGame % 2500 == 0)
            {
                try
                {
                    ApplyDefaults();
                }
                catch (Exception e)
                {
                    Log.ErrorOnce("[TM] Battle branding default failed; skipped. " + e, 0x5EB4A13);
                }
            }
            if (enabledSet.Count == 0 || Find.TickManager.TicksGame % BattleBranding.PulseTicks != 0) return;
            var maps = Find.Maps;
            List<Pawn> buffer = BattleBranding.ColonistsBuffer;
            for (int mi = 0; mi < maps.Count; mi++)
            {
                buffer.Clear();
                List<Pawn> spawned = maps[mi].mapPawns.FreeColonistsSpawned;
                for (int pi = 0; pi < spawned.Count; pi++)
                {
                    Pawn p = spawned[pi];
                    if (enabledSet.Contains(p.ThingID)) buffer.Add(p);
                }
                for (int i = 0; i < buffer.Count; i++)
                {
                    Pawn p = buffer[i];
                    try
                    {
                        BattleBranding.TryPulse(p, this);
                    }
                    catch (Exception e)
                    {
                        Log.ErrorOnce("[TM] Battle branding failed for " + p.LabelShort + "; skipped. " + e, p.thingIDNumber ^ 0x5EB4A12);
                    }
                }
            }
            buffer.Clear();
        }

        public override void ExposeData()
        {
            base.ExposeData();
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                enabled = new List<string>(enabledSet);
            }
            Scribe_Collections.Look(ref enabled, "tmBattleBrandEnabled", LookMode.Value);
            Scribe_Collections.Look(ref chosen, "tmBattleBrandChosen", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref defaulted, "tmBattleBrandDefaulted", LookMode.Value);
            Scribe_Collections.Look(ref allGolems, "tmBattleBrandAllGolems", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                enabled ??= new List<string>();
                chosen ??= new Dictionary<string, string>();
                defaulted ??= new HashSet<string>();
                allGolems = allGolems == null ? new HashSet<string>(StringComparer.Ordinal) : new HashSet<string>(allGolems, StringComparer.Ordinal);
                enabledSet = new HashSet<string>(enabled, StringComparer.Ordinal);
                chosenSets.Clear();
                followOnlyCache.Clear();
            }
        }
    }
}
