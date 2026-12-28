using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic
{
    // Battle branding target groups. Each brander allows or denies each group and orders them by priority.
    public enum BattleBrandTarget
    {
        Pawns = 0,       // drafted colonists and other drafted allies (mechanoids too, unless they count as automatons)
        Golems = 1,      // own RoM golems
        Automatons = 2,  // Arcane Aristocracy automatons other than RoM golems and animals (mechanoids, Epochs golems)
        Animals = 3,     // drafted animals, or animals that follow the brander while drafted
    }

    public sealed class BattleBrandTargetRules
    {
        public const int Count = 4;
        private const string DefaultCode = "P,G,A,-N";

        // Kinds in priority order (first = branded first) and the allow flag per kind
        public readonly BattleBrandTarget[] order = new BattleBrandTarget[Count];
        public readonly bool[] allow = new bool[Count];
        private readonly int[] rank = new int[Count];

        public static readonly BattleBrandTargetRules Default = Parse(DefaultCode);

        public bool Allows(BattleBrandTarget kind) => allow[(int)kind];

        public int RankOf(BattleBrandTarget kind) => rank[(int)kind];

        public BattleBrandTargetRules Copy()
        {
            var c = new BattleBrandTargetRules();
            Array.Copy(order, c.order, Count);
            Array.Copy(allow, c.allow, Count);
            Array.Copy(rank, c.rank, Count);
            return c;
        }

        // Moves kind by delta places in the priority order; false if it can't move
        public bool Move(BattleBrandTarget kind, int delta)
        {
            int from = rank[(int)kind];
            int to = from + delta;
            if (delta == 0 || to < 0 || to >= Count) return false;
            order[from] = order[to];
            order[to] = kind;
            Reindex();
            return true;
        }

        private void Reindex()
        {
            for (int i = 0; i < Count; i++) rank[(int)order[i]] = i;
        }

        private static char Letter(BattleBrandTarget kind)
        {
            switch (kind)
            {
                case BattleBrandTarget.Golems: return 'G';
                case BattleBrandTarget.Automatons: return 'A';
                case BattleBrandTarget.Animals: return 'N';
                default: return 'P';
            }
        }

        private static bool TryKind(char c, out BattleBrandTarget kind)
        {
            switch (c)
            {
                case 'P': kind = BattleBrandTarget.Pawns; return true;
                case 'G': kind = BattleBrandTarget.Golems; return true;
                case 'A': kind = BattleBrandTarget.Automatons; return true;
                case 'N': kind = BattleBrandTarget.Animals; return true;
                default: kind = BattleBrandTarget.Pawns; return false;
            }
        }

        // Saved form: kinds in priority order, '-' marks a denied kind, e.g. "P,G,A,-N"
        public string Encode()
        {
            var sb = new System.Text.StringBuilder(12);
            for (int i = 0; i < Count; i++)
            {
                if (i > 0) sb.Append(',');
                if (!allow[(int)order[i]]) sb.Append('-');
                sb.Append(Letter(order[i]));
            }
            return sb.ToString();
        }

        // Unknown tokens are ignored; kinds missing from the code keep their default place and flag
        public static BattleBrandTargetRules Parse(string code)
        {
            var r = new BattleBrandTargetRules();
            var seen = new bool[Count];
            int n = 0;
            if (!string.IsNullOrEmpty(code))
            {
                string[] parts = code.Split(',');
                for (int i = 0; i < parts.Length && n < Count; i++)
                {
                    string p = parts[i].Trim();
                    bool denied = p.StartsWith("-", StringComparison.Ordinal);
                    if (denied) p = p.Substring(1);
                    if (p.Length != 1 || !TryKind(p[0], out BattleBrandTarget kind) || seen[(int)kind]) continue;
                    seen[(int)kind] = true;
                    r.order[n++] = kind;
                    r.allow[(int)kind] = !denied;
                }
            }
            if (n < Count)
            {
                BattleBrandTargetRules d = Default; // null only while Default itself is parsed, from the full DefaultCode
                for (int i = 0; i < Count && n < Count; i++)
                {
                    BattleBrandTarget kind = d != null ? d.order[i] : (BattleBrandTarget)i;
                    if (seen[(int)kind]) continue;
                    seen[(int)kind] = true;
                    r.order[n++] = kind;
                    r.allow[(int)kind] = d == null || d.allow[(int)kind];
                }
            }
            r.Reindex();
            return r;
        }
    }

    public static class BattleBrandingTargets
    {
        public static BattleBrandTarget KindOf(Pawn t)
        {
            if (t is Golems.TMPawnGolem) return BattleBrandTarget.Golems;
            if (t.RaceProps != null && t.RaceProps.Animal) return BattleBrandTarget.Animals;
            if (Ideology.ThoughtWorker_AA_Automation.IsAutomaton(t)) return BattleBrandTarget.Automatons;
            return BattleBrandTarget.Pawns;
        }

        // An animal joins the fight when drafted (other mods) or when it follows its drafted master, the brander
        public static bool AnimalFollows(Pawn t, Pawn caster)
            => t.playerSettings != null && t.playerSettings.Master == caster && t.playerSettings.followDrafted;

        public static string Label(BattleBrandTarget kind) => ("TM_BattleBrandTarget_" + kind).Translate();

        public static string Desc(BattleBrandTarget kind) => ("TM_BattleBrandTarget_" + kind + "Desc").Translate();
    }

    // Per-brander battle branding target rules, saved with the game. A separate component so old saves just start with defaults.
    public sealed class GameComponent_BattleBrandingTargets : GameComponent
    {
        private Dictionary<string, string> rules = new Dictionary<string, string>();
        // Keyed by thingIDNumber so the per-pulse lookup doesn't build the ThingID string
        private readonly Dictionary<int, BattleBrandTargetRules> cache = new Dictionary<int, BattleBrandTargetRules>();

        public GameComponent_BattleBrandingTargets(Game game)
        {
        }

        public static GameComponent_BattleBrandingTargets Get() => Current.Game?.GetComponent<GameComponent_BattleBrandingTargets>();

        // Rules for a brander; the shared default when none were set (don't modify the result)
        public BattleBrandTargetRules RulesFor(Pawn p)
        {
            if (p == null) return BattleBrandTargetRules.Default;
            if (cache.TryGetValue(p.thingIDNumber, out BattleBrandTargetRules r)) return r;
            r = rules.TryGetValue(p.ThingID, out string code) ? BattleBrandTargetRules.Parse(code) : BattleBrandTargetRules.Default;
            cache[p.thingIDNumber] = r;
            return r;
        }

        public void SetAllowed(Pawn p, BattleBrandTarget kind, bool on)
        {
            if (p == null || RulesFor(p).Allows(kind) == on) return;
            BattleBrandTargetRules r = RulesFor(p).Copy();
            r.allow[(int)kind] = on;
            Store(p, r);
        }

        public void Move(Pawn p, BattleBrandTarget kind, int delta)
        {
            if (p == null) return;
            BattleBrandTargetRules r = RulesFor(p).Copy();
            if (r.Move(kind, delta)) Store(p, r);
        }

        private void Store(Pawn p, BattleBrandTargetRules r)
        {
            cache[p.thingIDNumber] = r;
            rules[p.ThingID] = r.Encode();
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref rules, "tmBattleBrandTargets", LookMode.Value, LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                rules ??= new Dictionary<string, string>();
                cache.Clear();
            }
        }
    }

    // Branding page (Grimoire > Brands): battle branding settings for this brander
    [StaticConstructorOnStartup]
    public static class BattleBrandingSettingsSection
    {
        private const float RowH = 24f;
        private const float SliderH = 32f;
        private static bool expanded = true;
        private static bool settingsChanged;

        static BattleBrandingSettingsSection()
        {
            Brands.BrandsWindow.DrawExtraSection = Draw;
            Brands.BrandsWindow.ExtraSectionClosed = Closed;
        }

        private static void Closed(Pawn brander)
        {
            if (!settingsChanged) return;
            settingsChanged = false;
            ModOptions.Controller.Instance?.WriteSettings();
        }

        // Status, "why" tooltip, golem follow-only option and regen preview first, then the settings
        public static float Draw(Rect r, Pawn brander)
        {
            float used = BattleBrandingBrandsSection.Draw(r, brander);
            return used + DrawSettings(new Rect(r.x, r.y + used, r.width, Mathf.Max(0f, r.height - used)), brander);
        }

        private static float DrawSettings(Rect r, Pawn brander)
        {
            if (!ModOptions.ExtendedSettings.Get.battleBranding || !BattleBranding.HasAnyKnown(brander)) return 0f;
            GameComponent_BattleBranding state = GameComponent_BattleBranding.Get();
            GameComponent_BattleBrandingTargets targets = GameComponent_BattleBrandingTargets.Get();
            if (state == null || targets == null) return 0f;
            float y = r.y;
            Text.Anchor = TextAnchor.MiddleLeft;
            try
            {
                Rect head = new Rect(r.x, y, r.width, RowH);
                Widgets.DrawHighlightIfMouseover(head);
                Text.Font = GameFont.Small;
                Widgets.Label(head, (expanded ? "▼ " : "▶ ") + "TM_BattleBrandPageHeader".Translate());
                if (Widgets.ButtonInvisible(head)) expanded = !expanded;
                y += RowH;
                if (!expanded) return y - r.y + 4f;

                float x = r.x + 12f;
                float w = r.width - 12f;
                bool on = state.IsEnabled(brander);
                bool before = on;
                Rect enableRow = new Rect(x, y, w, RowH);
                Widgets.CheckboxLabeled(enableRow, "TM_BattleBrandPageEnabled".Translate(), ref on);
                TooltipHandler.TipRegion(enableRow, "TM_BattleBrandPageEnabledDesc".Translate());
                if (on != before) state.SetEnabled(brander, on);
                y += RowH;

                y = DrawBrands(x, y, w, brander, state);
                y = DrawMana(x, y, w);
                y = DrawTargets(x, y, w, brander, targets);
            }
            finally
            {
                Text.Anchor = TextAnchor.UpperLeft;
                GUI.color = Color.white;
            }
            return y - r.y + 4f;
        }

        // Every brand spell, found automatically; brands this pawn hasn't learned are shown grayed out
        private static float DrawBrands(float x, float y, float w, Pawn brander, GameComponent_BattleBranding state)
        {
            Widgets.Label(new Rect(x, y, w, RowH), "TM_BattleBrandPageBrands".Translate());
            y += RowH;
            List<BattleBranding.BrandSpell> all = BattleBranding.All;
            List<BattleBranding.BrandSpell> known = BattleBranding.Known(brander);
            float colW = (w - 12f) / 2f;
            int shown = 0;
            for (int i = 0; i < all.Count; i++)
            {
                BattleBranding.BrandSpell b = all[i];
                if (Golems.Extended.GolemFeatureToggles.BrandOff(b.hediff)) continue;
                Rect cell = new Rect(x + 12f + (shown % 2) * colW, y + (shown / 2) * RowH, colW - 8f, RowH);
                shown++;
                bool learned = known.Contains(b);
                if (!learned) GUI.color = Color.gray;
                GUI.DrawTexture(new Rect(cell.x, cell.y + 2f, 20f, 20f), BattleBranding.IconOf(b));
                Rect check = new Rect(cell.x + 24f, cell.y, cell.width - 24f, RowH);
                string defName = b.ability.defName;
                bool chosen = state.IsChosen(brander, defName);
                bool was = chosen;
                Widgets.CheckboxLabeled(check, b.ability.label.CapitalizeFirst(), ref chosen, !learned);
                GUI.color = Color.white;
                TooltipHandler.TipRegion(check, learned ? b.ability.description ?? string.Empty : "TM_BattleBrandPageNotLearned".Translate().ToString());
                if (learned && chosen != was) state.SetChosen(brander, defName, chosen);
            }
            return y + ((shown + 1) / 2) * RowH + 2f;
        }

        // Mana thresholds are shared by all branders (also in Mod settings > Golemancer Brands)
        private static float DrawMana(float x, float y, float w)
        {
            ModOptions.ExtendedSettings e = ModOptions.Settings.Instance?.extended;
            if (e == null) return y;
            Rect reserveRow = new Rect(x, y, w, SliderH);
            float reserve = Widgets.HorizontalSlider(reserveRow, e.brandManaReserve, 0f, 0.8f, false,
                "TM_BattleBrandPageReserve".Translate(BattleBranding.Pct(e.brandManaReserve)), "0%", "80%", 0.01f);
            TooltipHandler.TipRegion(reserveRow, "TM_BattleBrandPageReserveDesc".Translate());
            if (!Mathf.Approximately(reserve, e.brandManaReserve))
            {
                e.brandManaReserve = reserve;
                settingsChanged = true;
            }
            y += SliderH;
            Rect regenRow = new Rect(x, y, w, SliderH);
            float regen = Widgets.HorizontalSlider(regenRow, e.brandMinRegen, 0f, 0.5f, false,
                "TM_BattleBrandPageMinRegen".Translate(BattleBranding.Pct(e.brandMinRegen)), "0%", "50%", 0.01f);
            TooltipHandler.TipRegion(regenRow, "TM_BattleBrandPageMinRegenDesc".Translate());
            if (!Mathf.Approximately(regen, e.brandMinRegen))
            {
                e.brandMinRegen = regen;
                settingsChanged = true;
            }
            return y + SliderH;
        }

        private static float DrawTargets(float x, float y, float w, Pawn brander, GameComponent_BattleBrandingTargets targets)
        {
            Rect label = new Rect(x, y, w, RowH);
            Widgets.Label(label, "TM_BattleBrandPageTargets".Translate());
            TooltipHandler.TipRegion(label, "TM_BattleBrandPageTargetsDesc".Translate());
            y += RowH;
            BattleBrandTargetRules rules = targets.RulesFor(brander);
            for (int i = 0; i < BattleBrandTargetRules.Count; i++)
            {
                BattleBrandTarget kind = rules.order[i];
                Rect row = new Rect(x + 12f, y, w - 12f, RowH);
                Widgets.DrawHighlightIfMouseover(row);
                Rect up = new Rect(row.x, y + 2f, 20f, 20f);
                Rect down = new Rect(row.x + 22f, y + 2f, 20f, 20f);
                if (i > 0 && Widgets.ButtonImage(up, Verse.TexButton.ReorderUp)) targets.Move(brander, kind, -1);
                if (i < BattleBrandTargetRules.Count - 1 && Widgets.ButtonImage(down, Verse.TexButton.ReorderDown)) targets.Move(brander, kind, 1);
                Rect check = new Rect(row.x + 48f, y, Mathf.Min(320f, row.width - 48f), RowH);
                bool allowed = rules.Allows(kind);
                bool was = allowed;
                Widgets.CheckboxLabeled(check, (i + 1) + ". " + BattleBrandingTargets.Label(kind), ref allowed);
                TooltipHandler.TipRegion(row, BattleBrandingTargets.Desc(kind));
                if (allowed != was) targets.SetAllowed(brander, kind, allowed);
                y += RowH;
            }
            return y;
        }
    }
}
