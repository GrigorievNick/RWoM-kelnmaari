using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using TorannMagic.ClassProgression;
using TorannMagic.Utils;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace TorannMagic
{
    public partial class Window_TMGrimoire
    {
        private static readonly Color TrialAccentDone = new Color(0.28f, 0.78f, 0.45f, 1f);
        private static readonly Color TrialAccentPending = new Color(0.86f, 0.68f, 0.25f, 1f);
        private static readonly Color TrialAccentInfo = new Color(0.42f, 0.66f, 0.90f, 1f);
        private static readonly Color TrialAccentMuted = new Color(0.45f, 0.50f, 0.58f, 0.85f);
        private static readonly Color TrialBadgeBgDone = new Color(0.11f, 0.28f, 0.16f, 0.92f);
        private static readonly Color TrialBadgeBgPending = new Color(0.30f, 0.22f, 0.08f, 0.92f);
        private static readonly Color TrialDividerColor = new Color(0.50f, 0.46f, 0.36f, 0.35f);
        private static readonly Color TrialSubtleText = new Color(0.68f, 0.72f, 0.76f, 1f);
        private static readonly Color TrialAltBg = new Color(0.08f, 0.10f, 0.13f, 0.65f);

        private sealed class TrialBarData
        {
            public string label;
            public float current;
            public float target;
            public string valueText;
        }

        private sealed class DetailCardData
        {
            public string title;
            public string badgeText;
            public Color accent = TrialAccentInfo;
            public bool isDone;
            public bool showBadge;
            public int stageIndex = -1; // 0..3 for 4-stage pip bar (Foundation..Ascended)
            public string body;
            public List<TrialBarData> bars = new List<TrialBarData>();
            public string nextStep;
            public string altHint;
            public bool compact;
        }

        private static string GrimoirePanelTr(string key, string fallback)
        {
            if (LanguageDatabase.activeLanguage != null && key.CanTranslate())
                return key.Translate().ToString();
            return fallback;
        }

        private List<DetailCardData> BuildProgressionCards()
        {
            var cards = new List<DetailCardData>();
            if (!ClassProgressionFeature.Enabled) return cards;

            if (!ClassIdentity.TryGetState(pawn, out var state))
            {
                cards.Add(new DetailCardData
                {
                    title = GrimoirePanelTr("TM_GrimoirePanel_Progression", "Progression"),
                    accent = TrialAccentMuted,
                    body = "TM_GrimoireClassicRequirements".Translate().ToString(),
                    compact = true
                });
                return cards;
            }

            // Active discipline stage overview cards & specific trials
            var handledTrialClasses = new HashSet<string>(StringComparer.Ordinal);

            // 1. Custom addon classes (Kure's etc.)
            foreach (var customPath in state.Disciplines.Where(d => d != null && CustomClassProgression.IsCustomProfileId(d.ClassId)))
            {
                var customCls = CustomClassProgression.FindClassByProfileId(customPath.ClassId);
                string stageName = ("TM_ProgressionStage_" + customPath.Stage).Translate().ToString();
                var card = new DetailCardData
                {
                    title = ClassIdentity.DisciplineLabel(customPath.ClassId),
                    badgeText = stageName,
                    showBadge = true,
                    stageIndex = Mathf.Clamp((int)customPath.Stage, 0, 3),
                    accent = customPath.Stage >= InitiationStage.Ascended ? TrialAccentDone : TrialAccentInfo
                };
                if (customCls != null && customPath.Stage < InitiationStage.Ascended)
                {
                    int need = CustomClassProgression.RequiredLevelForNextStage(customPath.Stage);
                    int have = CustomClassProgression.CurrentLevel(pawn, customCls);
                    var nextStage = (InitiationStage)((int)customPath.Stage + 1);
                    card.bars.Add(new TrialBarData
                    {
                        label = ("TM_ProgressionStage_" + nextStage).Translate().ToString(),
                        current = have,
                        target = Math.Max(1, need),
                        valueText = $"Lv {have} / {need}"
                    });
                    if (have >= need)
                    {
                        card.isDone = true;
                        card.accent = TrialAccentDone;
                    }
                }
                cards.Add(card);
                handledTrialClasses.Add(customPath.ClassId);
            }

            // 2. Additional martial registry paths
            foreach (var (extra, extraPath) in AdditionalMartialRegistry.AllActive(state))
            {
                string req = extra.Requirements(pawn, extraPath);
                string stageName = ("TM_ProgressionStage_" + extraPath.Stage).Translate().ToString();
                cards.Add(new DetailCardData
                {
                    title = ClassIdentity.DisciplineLabel(extraPath.ClassId),
                    badgeText = stageName,
                    showBadge = true,
                    stageIndex = Mathf.Clamp((int)extraPath.Stage, 0, 3),
                    accent = extraPath.Stage >= InitiationStage.Ascended ? TrialAccentDone : TrialAccentPending,
                    body = req
                });
                handledTrialClasses.Add(extraPath.ClassId);
            }

            // 3. Blade
            var blade = state.Find(BladeCareer.Id);
            if (blade != null)
            {
                cards.Add(BuildBladeCard(blade));
                handledTrialClasses.Add(BladeCareer.Id);
            }

            // 4. Ranger
            var ranger = state.Find(RangerCareer.Id);
            if (ranger != null)
            {
                cards.Add(BuildRangerCard(ranger));
                handledTrialClasses.Add(RangerCareer.Id);
            }

            // 5. Sniper
            var sniper = state.Find(SniperFoundation.Id);
            if (sniper != null)
            {
                cards.Add(BuildSniperCard(state, sniper));
                handledTrialClasses.Add(SniperFoundation.Id);
            }

            // 6. Wanderer / Shadow / Chaos
            if (state.Find("rwom.wanderer") is DisciplineProgress wanderer)
            {
                cards.Add(new DetailCardData
                {
                    title = ClassIdentity.DisciplineLabel("rwom.wanderer"),
                    badgeText = ("TM_ProgressionStage_" + wanderer.Stage).Translate().ToString(),
                    showBadge = true,
                    stageIndex = Mathf.Clamp((int)wanderer.Stage, 0, 3),
                    accent = wanderer.Stage >= InitiationStage.Master ? TrialAccentDone : TrialAccentInfo,
                    isDone = wanderer.Stage >= InitiationStage.Master,
                    body = WandererStatusText(wanderer, pawn)
                });
                handledTrialClasses.Add("rwom.wanderer");
            }
            var shadow = state.Find("rwom.shadow");
            if (shadow != null)
            {
                cards.Add(new DetailCardData
                {
                    title = ClassIdentity.DisciplineLabel("rwom.shadow"),
                    badgeText = ("TM_ProgressionStage_" + shadow.Stage).Translate().ToString(),
                    showBadge = true,
                    stageIndex = Mathf.Clamp((int)shadow.Stage, 0, 3),
                    accent = shadow.Stage > InitiationStage.Foundation ? TrialAccentDone : TrialAccentPending,
                    isDone = shadow.Stage > InitiationStage.Foundation,
                    body = (shadow.Stage == InitiationStage.Foundation ? "TM_ShadowCrossingTrial" : "TM_ShadowCrossingReward").Translate().ToString()
                });
                handledTrialClasses.Add("rwom.shadow");
            }
            var chaos = state.Find("rwom.chaos");
            if (chaos != null)
            {
                var cd = chaos.Chaos;
                var profileChaos = ClassIdentity.Profile("rwom.chaos");
                var nextTome = chaos.Stage == InitiationStage.Foundation ? profileChaos?.adeptBook : chaos.Stage == InitiationStage.Adept ? profileChaos?.masterBook : null;
                cards.Add(new DetailCardData
                {
                    title = ClassIdentity.DisciplineLabel("rwom.chaos"),
                    badgeText = ("TM_ProgressionStage_" + chaos.Stage).Translate().ToString(),
                    showBadge = true,
                    stageIndex = Mathf.Clamp((int)chaos.Stage, 0, 3),
                    accent = chaos.Stage >= InitiationStage.Ascended ? TrialAccentDone : TrialAccentPending,
                    body = "TM_ChaosProgress".Translate(cd?.Practiced ?? 0, cd?.DiverseSets ?? 0) + "\n" + "TM_ChaosRoadmap".Translate(),
                    nextStep = nextTome != null
                        ? "TM_ProgressionNextBook".Translate(nextTome.LabelCap).ToString()
                        : chaos.Stage == InitiationStage.Master ? "TM_ChaosAscensionInfo".Translate().ToString() : null
                });
                handledTrialClasses.Add("rwom.chaos");
            }

            // 7. Priest
            var priest = state.Find("rwom.priest");
            if (priest != null)
            {
                cards.Add(BuildStandardMagicTrialCard("rwom.priest", priest, "TM_ProgressionPriest",
                    foundationOverrideKey: "TM_ProgressionPriestHealingTrial",
                    masteryOverrideKey: "TM_ProgressionPriestPurificationTrial",
                    ascensionKey: "TM_ProgressionAscensionRequirements",
                    includeAttunement: false,
                    foundationBars: null,
                    masteryBars: null));
                handledTrialClasses.Add("rwom.priest");
            }

            // 8. Necromancer
            var necro = state.Find("rwom.necromancer");
            if (necro != null)
            {
                float hrs = (necro.ServantControl?.ControlledTicks ?? 0) / 2500f;
                float reqHrs = ServantControlProgress.RequiredTicks / 2500f;
                cards.Add(BuildStandardMagicTrialCard("rwom.necromancer", necro, "TM_ProgressionNecromancer",
                    foundationOverrideKey: "TM_ProgressionNecromancerControlTrial",
                    masteryOverrideKey: "TM_ProgressionNecromancerDeathMarkTrial",
                    ascensionKey: "TM_ProgressionNecromancerAscensionRequirements",
                    includeAttunement: false,
                    foundationBars: new List<TrialBarData>
                    {
                        new TrialBarData
                        {
                            label = GrimoirePanelTr("TM_GrimoirePanel_ServantControlLabel", "Servant control"),
                            current = hrs,
                            target = reqHrs,
                            valueText = $"{hrs:0.0} / {reqHrs:0} h"
                        }
                    },
                    masteryBars: null));
                handledTrialClasses.Add("rwom.necromancer");
            }

            // 9. Fire
            var fire = state.Find("rwom.fire");
            if (fire != null)
            {
                cards.Add(BuildStandardMagicTrialCard("rwom.fire", fire, "TM_ProgressionFire",
                    foundationOverrideKey: "TM_ProgressionFireboltTrial",
                    masteryOverrideKey: "TM_ProgressionFireclawTrial",
                    ascensionKey: state.Find("rwom.ice")?.Stage != InitiationStage.Ascended ? "TM_ProgressionFireAscensionRequirements" : null,
                    includeAttunement: false,
                    foundationTrialIdOverride: FireboltDamageTrial.TrialId,
                    masteryTrialIdOverride: FireclawTrial.TrialId,
                    foundationBars: new List<TrialBarData>
                    {
                        new TrialBarData
                        {
                            label = "Firebolt",
                            current = fire.FireboltDamage,
                            target = 100f,
                            valueText = $"{fire.FireboltDamage:0.#} / 100"
                        }
                    },
                    masteryBars: null));
                handledTrialClasses.Add("rwom.fire");
            }

            // 10. Ice
            var ice = state.Find("rwom.ice");
            if (ice != null)
            {
                var bars = new List<TrialBarData>
                {
                    new TrialBarData { label = "Icebolt", current = ice.IceTrials.IceboltDamage, target = 20f, valueText = $"{ice.IceTrials.IceboltDamage:0.#} / 20" },
                    new TrialBarData { label = "Snowball", current = ice.IceTrials.SnowballVictims.Count, target = 2f, valueText = $"{ice.IceTrials.SnowballVictims.Count} / 2" }
                };
                cards.Add(BuildStandardMagicTrialCard("rwom.ice", ice, "TM_ProgressionIce",
                    ascensionKey: state.Find("rwom.fire")?.Stage != InitiationStage.Ascended ? "TM_ProgressionIceAscensionRequirements" : null,
                    includeAttunement: true,
                    foundationTrialIdOverride: IceTrials.FoundationTrialId,
                    masteryTrialIdOverride: IceTrials.MasteryTrialId,
                    foundationBars: bars,
                    masteryBars: bars));
                handledTrialClasses.Add("rwom.ice");
            }

            // 11. Lightning
            var lightning = state.Find("rwom.lightning");
            if (lightning != null)
            {
                var bars = new List<TrialBarData>
                {
                    new TrialBarData { label = "LightningBolt", current = lightning.LightningTrials.BoltDamage, target = 20f, valueText = $"{lightning.LightningTrials.BoltDamage:0.#} / 20" },
                    new TrialBarData { label = "LightningCloud", current = lightning.LightningTrials.CloudVictims.Count, target = 2f, valueText = $"{lightning.LightningTrials.CloudVictims.Count} / 2" }
                };
                cards.Add(BuildStandardMagicTrialCard("rwom.lightning", lightning, "TM_ProgressionLightning",
                    includeAttunement: true,
                    foundationTrialIdOverride: LightningTrials.FoundationTrialId,
                    masteryTrialIdOverride: LightningTrials.MasteryTrialId,
                    foundationBars: bars,
                    masteryBars: bars));
                handledTrialClasses.Add("rwom.lightning");
            }

            // 12. Arcanist
            var arcanist = state.Find("rwom.arcanist");
            if (arcanist != null)
            {
                cards.Add(BuildStandardMagicTrialCard("rwom.arcanist", arcanist, "TM_ProgressionArcanist",
                    includeAttunement: true,
                    foundationTrialIdOverride: ArcanistTrials.FoundationTrialId,
                    masteryTrialIdOverride: ArcanistTrials.MasteryTrialId,
                    foundationBars: new List<TrialBarData>
                    {
                        new TrialBarData { label = "MagicMissile", current = arcanist.ArcanistTrials.MissileDamage, target = 20f, valueText = $"{arcanist.ArcanistTrials.MissileDamage:0.#} / 20" }
                    },
                    masteryBars: null));
                handledTrialClasses.Add("rwom.arcanist");
            }

            // 13. Standard magic disciplines (including Summoner!)
            foreach (var classId in new[]
            {
                "rwom.paladin", "rwom.summoner", "rwom.druid", "rwom.bard", "rwom.warlock",
                "rwom.succubus", "rwom.geomancer", "rwom.technomancer", "rwom.bloodmage",
                "rwom.enchanter", "rwom.chronomancer", "rwom.brightmage", "rwom.shaman",
                "rwom.golemancer", "rwom.empath", WeatherMageProgression.Id
            })
            {
                var d = state.Find(classId);
                if (d == null) continue;
                string prefix = classId == WeatherMageProgression.Id ? "TM_ProgressionWeather"
                    : classId == "rwom.empath" ? "TM_ProgressionEmpath"
                    : classId == "rwom.golemancer" ? "TM_ProgressionGolemancer"
                    : classId == "rwom.shaman" ? "TM_ProgressionShaman"
                    : classId == "rwom.brightmage" ? "TM_ProgressionBrightmage"
                    : classId == "rwom.chronomancer" ? "TM_ProgressionChronomancer"
                    : classId == "rwom.enchanter" ? "TM_ProgressionEnchanter"
                    : classId == "rwom.bloodmage" ? "TM_ProgressionBloodMage"
                    : classId == "rwom.technomancer" ? "TM_ProgressionTechnomancer"
                    : classId == "rwom.geomancer" ? "TM_ProgressionGeomancer"
                    : classId == "rwom.warlock" ? "TM_ProgressionWarlock"
                    : classId == "rwom.succubus" ? "TM_ProgressionSuccubus"
                    : classId == "rwom.druid" ? "TM_ProgressionDruid"
                    : classId == "rwom.bard" ? "TM_ProgressionBard"
                    : classId == "rwom.paladin" ? "TM_ProgressionPaladin"
                    : "TM_ProgressionSummoner";

                List<TrialBarData> fBars = null;
                List<TrialBarData> mBars = null;
                if (classId == WeatherMageProgression.Id)
                {
                    int fDone = WeatherMageProgression.AbilityIds.Take(2).Count(d.CompletedTrials.Contains);
                    int mDone = WeatherMageProgression.AbilityIds.Skip(2).Take(2).Count(d.CompletedTrials.Contains);
                    fBars = new List<TrialBarData> { new TrialBarData { label = "Abilities", current = fDone, target = 2f, valueText = $"{fDone} / 2" } };
                    mBars = new List<TrialBarData> { new TrialBarData { label = "Abilities", current = mDone, target = 2f, valueText = $"{mDone} / 2" } };
                }
                else if (classId == "rwom.summoner")
                {
                    fBars = new List<TrialBarData>
                    {
                        new TrialBarData
                        {
                            label = GrimoirePanelTr("TM_GrimoirePanel_SummonsLabel", "Summons maintained"),
                            current = d.SummonerTrials.ControlledTicks,
                            target = 600f,
                            valueText = $"{d.SummonerTrials.ControlledTicks} / 600 ticks"
                        }
                    };
                }
                else if (classId == "rwom.brightmage")
                {
                    fBars = new List<TrialBarData> { new TrialBarData { label = "Light Lance", current = d.BrightmageTrials.LanceDamage, target = 20f, valueText = $"{d.BrightmageTrials.LanceDamage:0.#} / 20" } };
                }
                else if (classId == "rwom.shaman")
                {
                    fBars = new List<TrialBarData> { new TrialBarData { label = "Healing Totem", current = d.ShamanTrials.Healing, target = 8f, valueText = $"{d.ShamanTrials.Healing:0.#} / 8" } };
                }
                else if (classId == "rwom.bloodmage")
                {
                    mBars = new List<TrialBarData> { new TrialBarData { label = "Ignite Blood", current = d.BloodMageTrials.IgniteDamage, target = 20f, valueText = $"{d.BloodMageTrials.IgniteDamage:0.#} / 20" } };
                }

                cards.Add(BuildStandardMagicTrialCard(classId, d, prefix,
                    includeAttunement: true,
                    foundationBars: fBars,
                    masteryBars: mBars));
                handledTrialClasses.Add(classId);
            }

            // Fallback stage chip for any discipline not handled above
            foreach (var p in state.Disciplines.Where(d => d != null && !handledTrialClasses.Contains(d.ClassId)))
            {
                cards.Add(new DetailCardData
                {
                    title = ClassIdentity.DisciplineLabel(p.ClassId),
                    badgeText = ("TM_ProgressionStage_" + p.Stage).Translate().ToString(),
                    showBadge = true,
                    stageIndex = Mathf.Clamp((int)p.Stage, 0, 3),
                    accent = p.Stage >= InitiationStage.Ascended ? TrialAccentDone : TrialAccentInfo,
                    compact = true
                });
            }

            // Extra global progression hints (multiclass cap, hybrid, legacy choice, mastery, foundation books, last circle)
            var notes = new List<string>();
            if (state.Disciplines.Count > 1 && state.HasAscendedDiscipline && LanguageDatabase.activeLanguage != null && "TM_Multiclass_AscensionCapHint".CanTranslate())
                notes.Add("TM_Multiclass_AscensionCapHint".Translate().ToString());
            foreach (var available in ClassInitiation.FoundationProfiles.Where(p => state.CanChooseFoundation(p.profileId) || MulticlassSystem.CanUseCrossDomainMagicBookWithGift(pawn, p.profileId)))
                notes.Add("TM_ProgressionFoundationBook".Translate(ClassIdentity.DisciplineLabel(available.profileId), available.foundationBook.LabelCap).ToString());
            if (state.ElementalPair) notes.Add("TM_ElementalHybridAscension".Translate().ToString());
            if (state.NeedsLegacyElementChoice) notes.Add("TM_ImportedElementChoiceHint".Translate().ToString());
            var eligibleGroups = SpellMastery.GetEligibleChoiceGroups(pawn);
            for (int gi = 0; gi < eligibleGroups.Count; gi++)
            {
                var group = eligibleGroups[gi];
                if (group.Length == 0) continue;
                string sel = SpellMastery.GetSelectedMastery(pawn, group[0].Spell);
                if (!string.IsNullOrEmpty(sel))
                {
                    var active = group.FirstOrDefault(m => m.Id == sel);
                    if (active?.Ability != null)
                        notes.Add("TM_MasteryCurrent".Translate(active.Ability.LabelCap, ("TM_Mastery_" + active.Id).Translate()).ToString());
                }
            }
            if (eligibleGroups.Count > 0)
                notes.Add("TM_MasteryHint".Translate().ToString());
            if (state.Find(JobDriver_GladiatorInitiation.ClassId)?.Ultimate == GladiatorUltimate.LastCircle)
                notes.Add("TM_LastCircleDetails".Translate().ToString());
            if (notes.Count > 0)
            {
                cards.Add(new DetailCardData
                {
                    title = GrimoirePanelTr("TM_GrimoirePanel_Notes", "Notes & options"),
                    accent = TrialAccentMuted,
                    body = string.Join("\n\n", notes),
                    compact = true
                });
            }

            // Spirit rebirth / soul stone notes
            if (state.Find("rwom.necromancer")?.Stage == InitiationStage.Ascended)
            {
                cards.Add(new DetailCardData
                {
                    title = GrimoirePanelTr("TM_GrimoirePanel_SpiritRebirth", "Spirit rebirth"),
                    accent = TrialAccentInfo,
                    body = "TM_GrimoireRebirthCircle".Translate(SpiritRebirthRitualEligibility.MagicyteCost,
                        SpiritRebirthRitualEligibility.SilverCost, SpiritRebirthRitualEligibility.RitualTicks.ToStringTicksToPeriod()).ToString()
                });
            }
            bool occupied = SpiritRebirthState.TryGetPossessingSpirit(pawn, out var soul);
            Pawn spiritSubject = occupied ? soul : pawn;
            bool hasRebirthState = SpiritRebirthState.TryGet(spiritSubject, out var spirit);
            if (hasRebirthState || TM_Calc.IsPossessedByOrIsSpirit(pawn) || SpiritProgression.HasGrimoire(spiritSubject))
            {
                string sb = "TM_GrimoireSpiritBodyNote".Translate().ToString();
                if (hasRebirthState)
                {
                    sb += "\n" + "TM_GrimoireSpiritStone".Translate(SpiritRebirthState.RecoveryDurationTicks.ToStringTicksToPeriod());
                    if (spirit.RecoveryRequired && spirit.Form == SpiritRebirthForm.Possessed &&
                        spirit.RecoveryTicks < SpiritRebirthState.RecoveryDurationTicks)
                        sb += "\n" + "TM_SoulStoneRecoveryRemaining".Translate((SpiritRebirthState.RecoveryDurationTicks - spirit.RecoveryTicks).ToStringTicksToPeriod());
                }
                cards.Add(new DetailCardData
                {
                    title = GrimoirePanelTr("TM_GrimoirePanel_SoulStone", "Spirit / Soul Stone"),
                    accent = TrialAccentInfo,
                    body = sb
                });
            }

            return cards;
        }

        private DetailCardData BuildStandardMagicTrialCard(
            string classId,
            DisciplineProgress discipline,
            string keyPrefix,
            string foundationOverrideKey = null,
            string masteryOverrideKey = null,
            string ascensionKey = null,
            bool includeAttunement = true,
            string foundationTrialIdOverride = null,
            string masteryTrialIdOverride = null,
            List<TrialBarData> foundationBars = null,
            List<TrialBarData> masteryBars = null)
        {
            var profile = ClassIdentity.Profile(classId);
            var stage = discipline.Stage;
            var card = new DetailCardData
            {
                title = ClassIdentity.DisciplineLabel(classId),
                stageIndex = Mathf.Clamp((int)stage, 0, 3),
                showBadge = true
            };

            if (stage == InitiationStage.Foundation || stage == InitiationStage.Adept)
            {
                bool first = stage == InitiationStage.Foundation;
                string trialId = first
                    ? (foundationTrialIdOverride ?? profile?.adeptTrialId ?? (classId + ".foundation"))
                    : (masteryTrialIdOverride ?? profile?.masterTrialId ?? (classId + ".mastery"));
                bool done = discipline.CompletedTrials.Contains(trialId);
                card.isDone = done;
                card.accent = done ? TrialAccentDone : TrialAccentPending;
                card.badgeText = done
                    ? "✓ " + "TM_ProgressionTrialDone".Translate()
                    : "● " + GrimoirePanelTr("TM_GrimoirePanel_InProgress", "In progress");
                string trialKey = first
                    ? (foundationOverrideKey ?? (keyPrefix + "FoundationTrial"))
                    : (masteryOverrideKey ?? (keyPrefix + "MasteryTrial"));
                card.body = trialKey.Translate().ToString();
                var bars = first ? foundationBars : masteryBars;
                if (bars != null) card.bars.AddRange(bars);

                var book = first ? profile?.adeptBook : profile?.masterBook;
                if (book != null) card.nextStep = "TM_ProgressionNextBook".Translate(book.LabelCap).ToString();
                if (includeAttunement && !done)
                    card.altHint = (keyPrefix + "AttunementHint").Translate().ToString();
            }
            else if (stage == InitiationStage.Master)
            {
                card.accent = TrialAccentPending;
                card.badgeText = ("TM_ProgressionStage_" + stage).Translate().ToString();
                string aKey = ascensionKey ?? (keyPrefix + "AscensionRequirements");
                if (aKey != null && LanguageDatabase.activeLanguage != null && aKey.CanTranslate())
                    card.body = aKey.Translate().ToString();
            }
            else
            {
                card.isDone = true;
                card.accent = TrialAccentDone;
                card.badgeText = "✓ " + ("TM_ProgressionStage_" + stage).Translate();
                card.compact = true;
            }

            return card;
        }

        private DetailCardData BuildBladeCard(DisciplineProgress blade)
        {
            var card = new DetailCardData
            {
                title = ClassIdentity.DisciplineLabel(BladeCareer.Id),
                stageIndex = Mathf.Clamp((int)blade.Stage, 0, 3),
                showBadge = true
            };
            if (blade.Stage == InitiationStage.Foundation)
            {
                int passes = BladeCareer.Passes(pawn);
                int serviced = BladeCareer.Serviced(pawn);
                bool done = passes >= BladeCareer.RequiredPasses || serviced >= BladeCareer.RequiredWeapons;
                card.isDone = done;
                card.accent = done ? TrialAccentDone : TrialAccentPending;
                card.badgeText = done ? "✓ " + "TM_ProgressionTrialDone".Translate() : "● " + GrimoirePanelTr("TM_GrimoirePanel_InProgress", "In progress");
                card.body = "TM_BladeServiceHint".Translate(TorannMagicDefOf.TM_BladeSpin.LabelCap).ToString();
                card.bars.Add(new TrialBarData { label = "Passes", current = passes, target = BladeCareer.RequiredPasses, valueText = $"{passes} / {BladeCareer.RequiredPasses}" });
                card.bars.Add(new TrialBarData { label = "Weapons", current = serviced, target = BladeCareer.RequiredWeapons, valueText = $"{serviced} / {BladeCareer.RequiredWeapons}" });
            }
            else if (blade.Stage == InitiationStage.Adept)
            {
                int rep = BladeMastery.Replies(pawn);
                int res = BladeMastery.Rescues(pawn);
                bool done = rep >= BladeMastery.RequiredReplies || res >= BladeMastery.RequiredRescues;
                card.isDone = done;
                card.accent = done ? TrialAccentDone : TrialAccentPending;
                card.badgeText = done ? "✓ " + "TM_ProgressionTrialDone".Translate() : "● " + GrimoirePanelTr("TM_GrimoirePanel_InProgress", "In progress");
                card.body = "TM_BladeMasteryHint".Translate(TorannMagicDefOf.TM_SeismicSlash.LabelCap).ToString();
                card.bars.Add(new TrialBarData { label = "Replies", current = rep, target = BladeMastery.RequiredReplies, valueText = $"{rep} / {BladeMastery.RequiredReplies}" });
                card.bars.Add(new TrialBarData { label = "Rescues", current = res, target = BladeMastery.RequiredRescues, valueText = $"{res} / {BladeMastery.RequiredRescues}" });
            }
            else if (blade.Stage == InitiationStage.Master)
            {
                int routes = BladeAscension.Routes(pawn);
                int deliv = BladeAscension.Deliveries(pawn);
                card.accent = TrialAccentPending;
                card.badgeText = ("TM_ProgressionStage_" + blade.Stage).Translate().ToString();
                card.body = "TM_BladeMasteryLearned".Translate(TorannMagicDefOf.TM_SeismicSlash.LabelCap).ToString();
                card.bars.Add(new TrialBarData { label = "Routes", current = routes, target = BladeAscension.RequiredRoutes, valueText = $"{routes} / {BladeAscension.RequiredRoutes}" });
                card.bars.Add(new TrialBarData { label = "Deliveries", current = deliv, target = BladeAscension.RequiredDeliveries, valueText = $"{deliv} / {BladeAscension.RequiredDeliveries}" });
                card.altHint = "TM_BladeRouteHint".Translate() + "\n" + "TM_BladeSupplyHint".Translate();
            }
            else
            {
                card.isDone = true;
                card.accent = TrialAccentDone;
                card.badgeText = "✓ " + ("TM_ProgressionStage_" + blade.Stage).Translate();
                var ultimate = BladeAscension.HasForm(pawn) ? DefDatabase<TMAbilityDef>.GetNamedSilentFail("TM_BladeSevenSteps") : TorannMagicDefOf.TM_PhaseStrike;
                if (ultimate != null) card.body = "TM_BladeUltimateLearned".Translate(ultimate.LabelCap).ToString();
            }
            return card;
        }

        private DetailCardData BuildRangerCard(DisciplineProgress ranger)
        {
            var card = new DetailCardData
            {
                title = ClassIdentity.DisciplineLabel(RangerCareer.Id),
                stageIndex = Mathf.Clamp((int)ranger.Stage, 0, 3),
                showBadge = true
            };
            if (ranger.Stage == InitiationStage.Foundation)
            {
                int days = RangerCareer.Days(pawn);
                bool done = days >= RangerCareer.RequiredDays;
                card.isDone = done;
                card.accent = done ? TrialAccentDone : TrialAccentPending;
                card.badgeText = done ? "✓ " + "TM_ProgressionTrialDone".Translate() : "● " + GrimoirePanelTr("TM_GrimoirePanel_InProgress", "In progress");
                card.body = "TM_RangerCareHint".Translate(days).ToString();
                card.bars.Add(new TrialBarData { label = "Care days", current = days, target = RangerCareer.RequiredDays, valueText = $"{days} / {RangerCareer.RequiredDays}" });
            }
            else if (ranger.Stage == InitiationStage.Adept)
            {
                int traps = RangerMastery.Traps(pawn);
                int clears = RangerMastery.Clearances(pawn);
                bool done = traps >= RangerMastery.RequiredTraps || clears >= RangerMastery.RequiredClearances;
                card.isDone = done;
                card.accent = done ? TrialAccentDone : TrialAccentPending;
                card.badgeText = done ? "✓ " + "TM_ProgressionTrialDone".Translate() : "● " + GrimoirePanelTr("TM_GrimoirePanel_InProgress", "In progress");
                card.body = "TM_RangerFireHint".Translate().ToString();
                card.bars.Add(new TrialBarData { label = "Traps", current = traps, target = RangerMastery.RequiredTraps, valueText = $"{traps} / {RangerMastery.RequiredTraps}" });
                card.bars.Add(new TrialBarData { label = "Clearances", current = clears, target = RangerMastery.RequiredClearances, valueText = $"{clears} / {RangerMastery.RequiredClearances}" });
            }
            else if (ranger.Stage == InitiationStage.Master)
            {
                int retreats = RangerAscension.Retreats(pawn);
                int cares = RangerAscension.Cares(pawn);
                card.accent = TrialAccentPending;
                card.badgeText = ("TM_ProgressionStage_" + ranger.Stage).Translate().ToString();
                card.body = "TM_RangerWoundHint".Translate().ToString();
                card.bars.Add(new TrialBarData { label = "Retreats", current = retreats, target = RangerAscension.RequiredRetreats, valueText = $"{retreats} / {RangerAscension.RequiredRetreats}" });
                card.bars.Add(new TrialBarData { label = "Cares", current = cares, target = RangerAscension.RequiredCares, valueText = $"{cares} / {RangerAscension.RequiredCares}" });
            }
            else
            {
                card.isDone = true;
                card.accent = TrialAccentDone;
                card.badgeText = "✓ " + ("TM_ProgressionStage_" + ranger.Stage).Translate();
                var ultimate = RangerAscension.HasHunt(pawn) ? DefDatabase<TMAbilityDef>.GetNamedSilentFail("TM_RangerBreakthrough") : TorannMagicDefOf.TM_ArrowStorm;
                if (ultimate != null) card.body = "TM_RangerEarnedUltimate".Translate(ultimate.LabelCap).ToString();
            }
            return card;
        }

        private DetailCardData BuildSniperCard(ClassProgressionState state, DisciplineProgress sniper)
        {
            var card = new DetailCardData
            {
                title = ClassIdentity.DisciplineLabel(SniperFoundation.Id),
                stageIndex = Mathf.Clamp((int)sniper.Stage, 0, 3),
                showBadge = true
            };
            if (sniper.Stage == InitiationStage.Foundation)
            {
                card.accent = TrialAccentPending;
                card.badgeText = ("TM_ProgressionStage_" + sniper.Stage).Translate().ToString();
                card.body = "TM_SniperReconHint".Translate().ToString();
            }
            else if (sniper.Stage == InitiationStage.Adept)
            {
                int hits = SniperMastery.Hits(pawn);
                int shifts = SniperMastery.ResearchTicks(pawn) / SniperMastery.ShiftTicks;
                bool done = hits >= SniperMastery.RequiredHits && shifts >= SniperMastery.RequiredShifts;
                card.isDone = done;
                card.accent = done ? TrialAccentDone : TrialAccentPending;
                card.badgeText = done ? "✓ " + "TM_ProgressionTrialDone".Translate() : "● " + GrimoirePanelTr("TM_GrimoirePanel_InProgress", "In progress");
                card.body = "TM_SniperMasteryHint".Translate(TorannMagicDefOf.TM_DisablingShot.LabelCap).ToString();
                card.bars.Add(new TrialBarData { label = "Hits", current = hits, target = SniperMastery.RequiredHits, valueText = $"{hits} / {SniperMastery.RequiredHits}" });
                card.bars.Add(new TrialBarData { label = "Research shifts", current = shifts, target = SniperMastery.RequiredShifts, valueText = $"{shifts} / {SniperMastery.RequiredShifts}" });
            }
            else if (sniper.Stage == InitiationStage.Master && !state.HasAscendedDiscipline)
            {
                int rescues = SniperAscension.Rescues(pawn);
                int drills = SniperAscension.Drills(pawn);
                card.accent = TrialAccentPending;
                card.badgeText = ("TM_ProgressionStage_" + sniper.Stage).Translate().ToString();
                card.body = "TM_SniperMasteryLearned".Translate(TorannMagicDefOf.TM_DisablingShot.LabelCap).ToString();
                card.bars.Add(new TrialBarData { label = "Rescues", current = rescues, target = SniperAscension.RequiredRescues, valueText = $"{rescues} / {SniperAscension.RequiredRescues}" });
                card.bars.Add(new TrialBarData { label = "Drills", current = drills, target = SniperAscension.RequiredDrills, valueText = $"{drills} / {SniperAscension.RequiredDrills}" });
                card.altHint = "TM_SniperAscensionRescueHint".Translate() + "\n" + "TM_SniperAscensionDrillHint".Translate();
            }
            else
            {
                card.isDone = true;
                card.accent = TrialAccentDone;
                card.badgeText = "✓ " + ("TM_ProgressionStage_" + sniper.Stage).Translate();
                var ability = SniperAscension.HasOpening(pawn) ? DefDatabase<TMAbilityDef>.GetNamedSilentFail("TM_SniperSingleOpening") : TorannMagicDefOf.TM_ShadowSlayer;
                if (ability != null) card.body = "TM_SniperAscensionLearned".Translate(ability.LabelCap).ToString();
            }
            return card;
        }

        private long cachedDetailsKey = long.MinValue;
        private int cachedDetailsAmbientTick = -99999;
        private int cachedDetailsAmbientPawnId = -1;
        private float cachedDetailsTotalHeight;
        private List<DetailCardData> cachedDetailsCards;
        private List<TMAbilityDef> cachedDetailsReqs;
        private List<SpellMastery.Choice[]> cachedAetherGroups;
        private List<float[]> cachedAetherRowHeights;
        private List<string[]> cachedAetherRowLabels;
        private List<float> cachedAetherGroupOffsets;
        private List<float> cachedAetherGroupHeights;
        private float cachedAetherHeight;
        private float cachedAetherTopRowH;
        private string cachedAetherStatusLine;
        private Color cachedAetherDomColor;
        private bool cachedAetherOcActive;
        private string cachedAetherLockedText;
        private bool cachedShowAetherPanel;
        private string cachedProgRuleTitle;
        private string cachedAetherRuleTitle;
        private string cachedItemsRuleTitle;

        private void RefreshDetailsAmbientReadout(float width)
        {
            int curTick = SafeTickCount();
            int pid = pawn?.thingIDNumber ?? -1;
            if (cachedDetailsAmbientPawnId == pid && curTick - cachedDetailsAmbientTick >= 0 && curTick - cachedDetailsAmbientTick < 30 && !string.IsNullOrEmpty(cachedAetherStatusLine))
                return;
            cachedDetailsAmbientPawnId = pid;
            cachedDetailsAmbientTick = curTick;

            int densityPct = 0;
            int domSlot = AetherFlow.AetherAffinityCounters.SlotPure;
            if (pawn != null && pawn.Spawned && pawn.Map != null)
            {
                var flow = AetherFlow.MapComponent_AetherFlow.For(pawn.Map);
                if (flow != null)
                {
                    densityPct = Mathf.RoundToInt(flow.SampleCell(pawn.Position).Density * 100f);
                    domSlot = AetherFlow.AetherClassSynergy.ResolveDominantAmbientSlot(pawn.Map, pawn.Position, out _);
                }
            }
            var tag = (AetherFlow.AetherAffinityTag)domSlot;
            string domLabel = AetherFlow.AetherClassSynergy.GetTagLabel(tag);
            cachedAetherDomColor = AetherFlow.AetherClassSynergy.GetTagColor(tag);
            cachedAetherStatusLine = AetherFlow.AetherClassSynergy.Tr(
                "TM_GrimoireAetherStatus",
                "Local Aether: {0}% ({1})",
                densityPct, domLabel);
            float innerW = Mathf.Max(80f, width - 16f);
            float btnW = Mathf.Min(110f, innerW * 0.44f);
            float statusW = Mathf.Max(60f, innerW - btnW - 6f);
            Text.Font = GameFont.Tiny;
            cachedAetherTopRowH = Mathf.Max(cachedAetherTopRowH, Mathf.Max(22f, Text.CalcHeight(cachedAetherStatusLine, statusW) + 2f));
        }

        private void EnsureDetailsPanelCache(float width)
        {
            if (!ClassProgressionFeature.Enabled)
            {
                cachedDetailsTotalHeight = 0f;
                cachedDetailsCards = null;
                cachedDetailsReqs = null;
                cachedShowAetherPanel = false;
                return;
            }

            bool aetherOn = AetherFlow.AetherFlowToggleUtility.IsEnabled && pawn != null && (TM_Calc.IsMagicUser(pawn) || TM_Calc.IsMightUser(pawn));
            bool ocActive = aetherOn && AetherFlow.AetherClassSynergy.IsOverchannelActive(pawn);
            long key = (long)(width * 4f);
            unchecked
            {
                key = key * 31 + (pawn?.thingIDNumber ?? 0);
                key = key * 31 + filterEpoch;
                key = key * 31 + progressionRevision;
                key = key * 31 + SpellMastery.MasteryRevision;
                key = key * 31 + (selectedTreeMagicAbility?.shortHash ?? 0);
                key = key * 31 + (selectedTreeMightAbility?.shortHash ?? 0);
                key = key * 31 + (aetherOn ? 1 : 0);
                key = key * 31 + (ocActive ? 1 : 0);
                key = key * 31 + (DebugSettings.godMode ? 2 : 0);
                key = key * 31 + StringComparer.Ordinal.GetHashCode(LanguageDatabase.activeLanguage?.folderName ?? string.Empty);
            }
            if (cachedDetailsKey == key && cachedDetailsCards != null)
            {
                if (aetherOn) RefreshDetailsAmbientReadout(width);
                return;
            }

            cachedDetailsKey = key;
            cachedDetailsAmbientTick = -99999;
            cachedDetailsCards = BuildProgressionCards();
            cachedDetailsReqs = RequiredLearningItems();
            cachedShowAetherPanel = aetherOn;
            cachedProgRuleTitle = GrimoirePanelTr("TM_GrimoirePanel_Progression", "Progression");
            cachedAetherRuleTitle = GrimoirePanelTr("TM_GrimoirePanel_AetherMastery", "Aether & Mastery");
            cachedItemsRuleTitle = "TM_GrimoireLearningItems".Translate().ToString().TrimEnd(':');

            float y = 0f;
            if (cachedDetailsCards.Count > 0)
            {
                y = DrawSectionRule(width, y, cachedProgRuleTitle, null, draw: false);
                for (int i = 0; i < cachedDetailsCards.Count; i++)
                {
                    y = DrawDetailCard(cachedDetailsCards[i], width, y, draw: false);
                    y += 8f;
                }
            }

            if (aetherOn)
            {
                y += 2f;
                y = DrawSectionRule(width, y, cachedAetherRuleTitle, null, draw: false);
                PrepareAetherMasteryCache(width, ocActive);
                y += cachedAetherHeight + 8f;
            }

            y += 2f;
            y = DrawSectionRule(width, y, cachedItemsRuleTitle,
                cachedDetailsReqs.Count > 0 ? cachedDetailsReqs.Count.ToString() : null, draw: false);
            y = DrawLearningItemsCard(cachedDetailsReqs, width, y, draw: false);
            cachedDetailsTotalHeight = y + 10f;
        }

        private void PrepareAetherMasteryCache(float width, bool ocActive)
        {
            const float pad = 8f;
            const float rowH = 24f;
            const float gap = 4f;
            float innerW = Mathf.Max(80f, width - pad * 2f);

            var groups = SpellMastery.GetEligibleChoiceGroups(pawn);
            TMAbilityDef treeSel = selectedTreeMagicAbility ?? selectedTreeMightAbility;
            if (treeSel != null)
            {
                DisciplineDomain sDom = (selectedTreeMagicAbility != null && treeSel == selectedTreeMagicAbility)
                    ? DisciplineDomain.Magic
                    : DisciplineDomain.Might;
                var selChoices = SpellMastery.ChoicesForAbility(treeSel, sDom);
                if (selChoices.Length > 0 && SpellMastery.Eligible(pawn, selChoices[0], out _))
                {
                    string spellKey = selChoices[0].Spell;
                    if (!groups.Any(g => g.Length > 0 && g[0].Spell == spellKey))
                        groups.Insert(0, selChoices);
                }
            }

            cachedAetherOcActive = ocActive;
            cachedAetherTopRowH = 22f;
            RefreshDetailsAmbientReadout(width);
            float h = pad + cachedAetherTopRowH + 4f;

            var rowHeights = new List<float[]>(groups.Count);
            var rowLabels = new List<string[]>(groups.Count);
            var groupOffsets = new List<float>(groups.Count);
            var groupHeights = new List<float>(groups.Count);
            if (groups.Count > 0)
            {
                float textW = Mathf.Max(60f, innerW - 34f);
                Text.Font = GameFont.Tiny;
                for (int gi = 0; gi < groups.Count; gi++)
                {
                    var g = groups[gi];
                    var hs = new float[g.Length];
                    var ls = new string[g.Length];
                    float gStart = h;
                    h += 6f + 18f;
                    for (int ci = 0; ci < g.Length; ci++)
                    {
                        string text = ("TM_Mastery_" + g[ci].Id).Translate().ToString();
                        float ch = Mathf.Max(rowH, Text.CalcHeight(text, textW) + 8f);
                        hs[ci] = ch;
                        ls[ci] = text;
                        h += ch + gap;
                    }
                    groupOffsets.Add(gStart);
                    groupHeights.Add(h - gStart);
                    rowHeights.Add(hs);
                    rowLabels.Add(ls);
                }
                cachedAetherLockedText = null;
            }
            else
            {
                cachedAetherLockedText = GrimoirePanelTr("TM_GrimoireMasteryLocked", "Mastery branches (1 of 3) unlock at Master / Ascended stage.");
                h += 6f + Text.CalcHeight(cachedAetherLockedText, innerW) + 4f;
            }
            h += pad;

            cachedAetherGroups = groups;
            cachedAetherRowHeights = rowHeights;
            cachedAetherRowLabels = rowLabels;
            cachedAetherGroupOffsets = groupOffsets;
            cachedAetherGroupHeights = groupHeights;
            cachedAetherHeight = h;
        }

        private float DrawCachedDetailsPanel(float width, float startY)
        {
            if (!ClassProgressionFeature.Enabled || cachedDetailsCards == null) return startY;

            float y = startY;
            if (cachedDetailsCards.Count > 0)
            {
                y = DrawSectionRule(width, y, cachedProgRuleTitle, null, draw: true);
                for (int i = 0; i < cachedDetailsCards.Count; i++)
                {
                    y = DrawDetailCard(cachedDetailsCards[i], width, y, draw: true);
                    y += 8f;
                }
            }

            if (cachedShowAetherPanel)
            {
                y += 2f;
                y = DrawSectionRule(width, y, cachedAetherRuleTitle, null, draw: true);
                y = DrawCachedAetherMasteryPanel(width, y);
                y += 8f;
            }

            y += 2f;
            y = DrawSectionRule(width, y, cachedItemsRuleTitle,
                cachedDetailsReqs.Count > 0 ? cachedDetailsReqs.Count.ToString() : null, draw: true);
            y = DrawLearningItemsCard(cachedDetailsReqs, width, y, draw: true);
            return y + 10f;
        }

        private float DrawCachedAetherMasteryPanel(float width, float y)
        {
            const float pad = 8f;
            const float gap = 4f;
            float innerW = Mathf.Max(80f, width - pad * 2f);
            float h = cachedAetherHeight;

            Rect box = new Rect(0f, y, width, h);
            TMIsekaiUI.Panel(box);
            float cy = box.y + pad;

            float btnW = Mathf.Min(110f, innerW * 0.44f);
            float statusW = Mathf.Max(60f, innerW - btnW - 6f);
            float topRowH = cachedAetherTopRowH;
            Text.Font = GameFont.Tiny;
            Label(new Rect(box.x + pad, cy, statusW, topRowH), cachedAetherStatusLine, TextAnchor.MiddleLeft, cachedAetherDomColor);

            bool ocActive = cachedAetherOcActive;
            Rect ocRect = new Rect(box.xMax - pad - btnW, cy + (topRowH - 22f) * 0.5f, btnW, 22f);
            Widgets.DrawBoxSolid(ocRect, ocActive ? new Color(0.14f, 0.38f, 0.46f, 0.95f) : new Color(0.14f, 0.16f, 0.20f, 0.95f));
            GUI.color = ocActive ? new Color(0.35f, 0.90f, 1f, 0.95f) : TrialDividerColor;
            Widgets.DrawBox(ocRect, 1);
            GUI.color = Color.white;
            Label(ocRect,
                AetherFlow.AetherClassSynergy.Tr("TM_GrimoireOverchannelBtn", "Overchannel: {0}", ocActive ? "ON" : "OFF"),
                TextAnchor.MiddleCenter,
                ocActive ? Color.white : TrialSubtleText);
            if (Widgets.ButtonInvisible(ocRect))
            {
                AetherFlow.AetherClassSynergy.SetOverchannel(pawn, !ocActive);
                cachedDetailsKey = long.MinValue;
            }
            cy += topRowH + 4f;

            var groups = cachedAetherGroups;
            if (groups == null || groups.Count == 0)
            {
                cy += 6f;
                Text.Font = GameFont.Tiny;
                Label(new Rect(box.x + pad, cy, innerW, h - (cy - box.y) - pad), cachedAetherLockedText ?? string.Empty, TextAnchor.UpperLeft, TrialSubtleText);
                return y + h;
            }

            for (int gi = 0; gi < groups.Count; gi++)
            {
                float gY = box.y + cachedAetherGroupOffsets[gi];
                float gH = cachedAetherGroupHeights[gi];
                if (gY + gH < activeDetailsVisTop || gY > activeDetailsVisBottom)
                    continue;
                cy = gY;
                var g = groups[gi];
                var hs = cachedAetherRowHeights[gi];
                var ls = cachedAetherRowLabels[gi];
                cy += 6f;
                var first = g[0];
                string spellTitle = first.Ability != null ? first.Ability.LabelCap.ToString() : first.Spell;
                Widgets.DrawBoxSolid(new Rect(box.x + pad, cy, innerW, 1f), TrialDividerColor);
                cy += 2f;
                Text.Font = GameFont.Tiny;
                Label(new Rect(box.x + pad, cy, innerW, 16f), spellTitle, TextAnchor.MiddleLeft, TMIsekaiUI.LabelGold);
                cy += 16f;

                string activeId = SpellMastery.GetSelectedMastery(pawn, first.Spell);
                for (int ci = 0; ci < g.Length; ci++)
                {
                    var c = g[ci];
                    bool isCurrent = activeId == c.Id;
                    string label = ls[ci];
                    float ch = hs[ci];
                    Rect rr = new Rect(box.x + pad, cy, innerW, ch);
                    Color bg = isCurrent
                        ? new Color(0.12f, 0.30f, 0.34f, 0.95f)
                        : (c.IsAetherBranch ? new Color(0.12f, 0.16f, 0.24f, 0.88f) : new Color(0.10f, 0.11f, 0.14f, 0.85f));
                    Widgets.DrawBoxSolid(rr, bg);
                    Color border = isCurrent
                        ? new Color(0.35f, 0.92f, 1.00f, 0.95f)
                        : (c.IsAetherBranch ? new Color(0.35f, 0.72f, 0.95f, 0.55f) : TrialDividerColor);
                    Widgets.DrawBoxSolid(new Rect(rr.x, rr.y, 3f, rr.height), border);
                    bool hover = Mouse.IsOver(rr);
                    if (hover) Widgets.DrawHighlight(rr);
                    string mark = isCurrent ? "✓" : (c.IsAetherBranch ? "✦" : "•");
                    Label(new Rect(rr.x + 7f, rr.y, 16f, rr.height), mark, TextAnchor.MiddleCenter, isCurrent ? Color.white : border);
                    Label(new Rect(rr.x + 24f, rr.y + 3f, rr.width - 30f, rr.height - 6f), label, TextAnchor.MiddleLeft, isCurrent ? Color.white : new Color(0.86f, 0.89f, 0.92f));
                    if (hover)
                    {
                        string tip = label + "\n\n" + (isCurrent
                            ? AetherFlow.AetherClassSynergy.Tr("TM_SkillTree_MasteryActiveTip", "Currently active specialization.")
                            : (string.IsNullOrEmpty(activeId)
                                ? AetherFlow.AetherClassSynergy.Tr("TM_SkillTree_MasteryFreeTip", "Click to activate this specialization (first choice is free).")
                                : AetherFlow.AetherClassSynergy.Tr("TM_SkillTree_MasterySwapTip", "Click to change specialization via Magic Circle ritual ({0} Raw Magicyte).", c.Magicyte)));
                        TooltipHandler.TipRegion(rr, tip);
                    }
                    if (!isCurrent && Widgets.ButtonInvisible(rr))
                        SelectOrRitualMastery(pawn, c);
                    cy += ch + gap;
                }
            }
            return y + h;
        }

        private float DrawOrMeasureDetailsPanel(float width, float startY, bool draw)
        {
            if (!ClassProgressionFeature.Enabled) return startY;
            EnsureDetailsPanelCache(width);
            if (!draw) return startY + cachedDetailsTotalHeight;
            return DrawCachedDetailsPanel(width, startY);
        }

        private static float DrawSectionRule(float width, float y, string title, string countBadge, bool draw)
        {
            const float rowH = 22f;
            if (draw)
            {
                Text.Font = GameFont.Small;
                float badgeW = 0f;
                if (!string.IsNullOrEmpty(countBadge))
                {
                    badgeW = Mathf.Max(22f, Text.CalcSize(countBadge).x + 12f);
                    Rect br = new Rect(width - badgeW, y + 1f, badgeW, 18f);
                    Widgets.DrawBoxSolid(br, new Color(0.18f, 0.22f, 0.28f, 0.9f));
                    Widgets.DrawBoxSolid(new Rect(br.x, br.yMax - 1f, br.width, 1f), TMIsekaiUI.LabelGold * 0.6f);
                    Label(br, countBadge, TextAnchor.MiddleCenter, TMIsekaiUI.LabelGold);
                    badgeW += 6f;
                }
                Label(new Rect(0f, y, width - badgeW, rowH), title, TextAnchor.MiddleLeft, TMIsekaiUI.LabelGold);
                Widgets.DrawBoxSolid(new Rect(0f, y + rowH, width, 1f), TrialDividerColor);
            }
            return y + rowH + 6f;
        }

        private static void SelectOrRitualMastery(Pawn targetPawn, SpellMastery.Choice choice)
        {
            if (targetPawn == null || choice == null) return;
            string activeId = SpellMastery.GetSelectedMastery(targetPawn, choice.Spell);
            // First-time specialization choice is free right from the UI (no DevMode required, works on old saves too).
            if (Prefs.DevMode || string.IsNullOrEmpty(activeId))
            {
                SpellMastery.SetSelectedMastery(targetPawn, choice.Spell, choice.Id);
                SoundDefOf.Tick_High.PlayOneShotOnCamera();
                string chosen = AetherFlow.AetherClassSynergy.ShortMasteryLabel(choice.Id);
                string spellName = choice.Ability != null ? choice.Ability.LabelCap.ToString() : choice.Spell;
                Messages.Message(
                    AetherFlow.AetherClassSynergy.Tr("TM_SkillTree_MasteryChosenMsg", "{0}: specialization set to {1}.", spellName, chosen),
                    targetPawn,
                    MessageTypeDefOf.PositiveEvent,
                    false);
                return;
            }
            if (targetPawn.Spawned && targetPawn.Map != null)
            {
                var circle = targetPawn.Map.listerBuildings.AllBuildingsColonistOfClass<Building_TMMagicCircle>()
                    .FirstOrDefault(b => b != null && b.Spawned && !b.IsActive && !b.IsPending && b.MageList.Count == 0 && !b.IsForbidden(targetPawn));
                var order = circle != null ? SpellMasteryRitual.Order(targetPawn, circle, choice) : null;
                if (order != null)
                    targetPawn.jobs.TryTakeOrderedJob(order, Verse.AI.JobTag.Misc);
                else
                    Messages.Message("TM_MasteryRitualNeedCircle".Translate(choice.Magicyte), MessageTypeDefOf.RejectInput, false);
            }
        }

        private static float DrawDetailCard(DetailCardData card, float width, float y, bool draw)
        {
            const float padX = 10f;
            const float accentW = 3f;
            const float padTop = 7f;
            const float padBottom = 8f;
            float innerX = accentW + padX;
            float innerW = Mathf.Max(60f, width - innerX - 8f);

            float h = padTop;

            // Header row: title + optional status badge
            Text.Font = GameFont.Small;
            float badgeW = 0f;
            if (card.showBadge && !string.IsNullOrEmpty(card.badgeText))
            {
                Text.Font = GameFont.Tiny;
                badgeW = Mathf.Min(innerW * 0.56f, Text.CalcSize(card.badgeText).x + 14f);
                Text.Font = GameFont.Small;
            }
            float titleW = Mathf.Max(40f, innerW - (badgeW > 0f ? badgeW + 6f : 0f));
            float titleH = Mathf.Max(20f, Text.CalcHeight(card.title ?? "", titleW));
            float headerY = h;
            h += titleH + 2f;

            // Optional 4-stage pip meter (Foundation -> Adept -> Master -> Ascended)
            float pipsY = h;
            if (card.stageIndex >= 0) h += 10f;

            // Body text
            float bodyY = h;
            float bodyH = 0f;
            if (!string.IsNullOrEmpty(card.body))
            {
                Text.Font = GameFont.Tiny;
                bodyH = Text.CalcHeight(card.body, innerW);
                h += bodyH + 6f;
            }

            // Progress bars
            float barsY = h;
            float barBlockH = 0f;
            if (card.bars != null && card.bars.Count > 0)
            {
                foreach (var _ in card.bars)
                    barBlockH += 30f;
                h += barBlockH + 2f;
            }

            // Next step row (highlighted with divider)
            float nextY = h;
            float nextH = 0f;
            if (!string.IsNullOrEmpty(card.nextStep))
            {
                Text.Font = GameFont.Tiny;
                nextH = Text.CalcHeight(card.nextStep, innerW - 6f) + 6f;
                h += 1f + 5f + nextH + 4f;
            }

            // Peaceful alternative / secondary hint (muted box)
            float altY = h;
            float altH = 0f;
            if (!string.IsNullOrEmpty(card.altHint))
            {
                Text.Font = GameFont.Tiny;
                altH = Text.CalcHeight(card.altHint, innerW - 12f) + 10f;
                h += 4f + altH + 2f;
            }

            h += padBottom;

            if (draw)
            {
                Rect box = new Rect(0f, y, width, h);
                TMIsekaiUI.Panel(box);
                // Left status stripe
                Widgets.DrawBoxSolid(new Rect(box.x, box.y + 1f, accentW, box.height - 2f), card.accent);

                // Title
                Text.Font = GameFont.Small;
                Label(new Rect(box.x + innerX, box.y + headerY, titleW, titleH), card.title ?? "", TextAnchor.MiddleLeft, Color.white);

                // Status badge pill
                if (badgeW > 0f)
                {
                    Text.Font = GameFont.Tiny;
                    Rect br = new Rect(box.xMax - 8f - badgeW, box.y + headerY + 1f, badgeW, 18f);
                    Color pillBg = card.isDone ? TrialBadgeBgDone : TrialBadgeBgPending;
                    Widgets.DrawBoxSolid(br, card.stageIndex >= 0 && !card.isDone && card.accent == TrialAccentInfo
                        ? new Color(0.11f, 0.19f, 0.28f, 0.92f)
                        : pillBg);
                    Widgets.DrawBoxSolid(new Rect(br.x, br.yMax - 1f, br.width, 1f), card.accent * 0.85f);
                    Label(br, card.badgeText, TextAnchor.MiddleCenter, card.isDone ? new Color(0.55f, 0.95f, 0.68f) : (card.accent == TrialAccentPending ? TMIsekaiUI.LabelGold : new Color(0.70f, 0.86f, 1f)));
                }

                // 4-stage pip bar
                if (card.stageIndex >= 0)
                {
                    const int totalStages = 4;
                    float gap = 3f;
                    float segW = (innerW - gap * (totalStages - 1)) / totalStages;
                    for (int i = 0; i < totalStages; i++)
                    {
                        Rect seg = new Rect(box.x + innerX + i * (segW + gap), box.y + pipsY + 1f, segW, 4f);
                        bool filled = i <= card.stageIndex;
                        Color c = filled ? (card.stageIndex == 3 ? TrialAccentDone : TrialAccentInfo) : new Color(0.22f, 0.24f, 0.28f, 0.9f);
                        Widgets.DrawBoxSolid(seg, c);
                    }
                }

                // Body text
                if (bodyH > 0f)
                {
                    Text.Font = GameFont.Tiny;
                    Label(new Rect(box.x + innerX, box.y + bodyY, innerW, bodyH), card.body, TextAnchor.UpperLeft,
                        card.isDone ? TrialSubtleText : new Color(0.86f, 0.88f, 0.90f));
                }

                // Progress bars
                if (card.bars != null && card.bars.Count > 0)
                {
                    float by = box.y + barsY;
                    Text.Font = GameFont.Tiny;
                    foreach (var bar in card.bars)
                    {
                        float pct = card.isDone ? 1f : (bar.target <= 0f ? 0f : Mathf.Clamp01(bar.current / bar.target));
                        string rhs = card.isDone && bar.current < bar.target
                            ? GrimoirePanelTr("TM_GrimoirePanel_DoneAlt", "✓ Done (alt.)")
                            : bar.valueText;
                        float rhsW = Text.CalcSize(rhs).x + 4f;
                        Label(new Rect(box.x + innerX, by, Mathf.Max(40f, innerW - rhsW - 4f), 16f), bar.label, TextAnchor.MiddleLeft, Color.white);
                        Label(new Rect(box.x + innerX + innerW - rhsW, by, rhsW, 16f), rhs, TextAnchor.MiddleRight, card.isDone ? new Color(0.55f, 0.95f, 0.68f) : TMIsekaiUI.LabelGold);

                        Rect track = new Rect(box.x + innerX, by + 17f, innerW, 7f);
                        Widgets.DrawBoxSolid(track, BarBg);
                        if (pct > 0f)
                            Widgets.DrawBoxSolid(new Rect(track.x, track.y, track.width * pct, track.height),
                                card.isDone ? TrialAccentDone : TrialAccentPending);
                        by += 30f;
                    }
                }

                // Next step row
                if (nextH > 0f)
                {
                    float ny = box.y + nextY;
                    Widgets.DrawBoxSolid(new Rect(box.x + innerX, ny, innerW, 1f), TrialDividerColor);
                    ny += 5f;
                    Text.Font = GameFont.Tiny;
                    Label(new Rect(box.x + innerX, ny, innerW, nextH),
                        "▸ " + card.nextStep, TextAnchor.UpperLeft,
                        card.isDone ? new Color(0.65f, 0.98f, 0.72f) : TMIsekaiUI.LabelGold);
                }

                // Peaceful alternative note
                if (altH > 0f)
                {
                    Rect ar = new Rect(box.x + innerX, box.y + altY + 4f, innerW, altH);
                    Widgets.DrawBoxSolid(ar, TrialAltBg);
                    Widgets.DrawBoxSolid(new Rect(ar.x, ar.y, 2f, ar.height), TrialAccentMuted);
                    Text.Font = GameFont.Tiny;
                    Label(new Rect(ar.x + 7f, ar.y + 5f, ar.width - 12f, ar.height - 8f),
                        card.altHint, TextAnchor.UpperLeft, TrialSubtleText);
                }
            }

            return y + h;
        }

        private static float DrawLearningItemsCard(List<TMAbilityDef> requirements, float width, float y, bool draw)
        {
            const float pad = 8f;
            float innerW = Mathf.Max(60f, width - pad * 2f);
            Text.Font = GameFont.Tiny;

            if (requirements == null || requirements.Count == 0)
            {
                string empty = "TM_GrimoireNoLearningItems".Translate().ToString();
                float eh = Text.CalcHeight(empty, innerW) + pad * 2f;
                if (draw)
                {
                    Rect box = new Rect(0f, y, width, eh);
                    TMIsekaiUI.Panel(box);
                    Label(new Rect(box.x + pad, box.y + pad, innerW, eh - pad * 2f), empty, TextAnchor.MiddleLeft, TrialSubtleText);
                }
                return y + eh;
            }

            float totalH = pad;
            var rowHeights = new float[requirements.Count];
            for (int i = 0; i < requirements.Count; i++)
            {
                var ability = requirements[i];
                string scrollName = ability.learnItem != null
                    ? ability.learnItem.LabelCap.ToString()
                    : "TM_GrimoireScrollUnspecified".Translate().ToString();
                float h1 = Text.CalcHeight(ability.LabelCap.ToString(), innerW - 14f);
                float h2 = Text.CalcHeight(scrollName, innerW - 14f);
                rowHeights[i] = h1 + h2 + 6f;
                totalH += rowHeights[i] + (i < requirements.Count - 1 ? 6f : 0f);
            }
            totalH += pad;

            if (draw)
            {
                Rect box = new Rect(0f, y, width, totalH);
                TMIsekaiUI.Panel(box);
                float ry = box.y + pad;
                for (int i = 0; i < requirements.Count; i++)
                {
                    var ability = requirements[i];
                    string title = ability.LabelCap.ToString();
                    string scrollName = ability.learnItem != null
                        ? ability.learnItem.LabelCap.ToString()
                        : "TM_GrimoireScrollUnspecified".Translate().ToString();
                    float h1 = Text.CalcHeight(title, innerW - 14f);
                    float h2 = Text.CalcHeight(scrollName, innerW - 14f);
                    Widgets.DrawBoxSolid(new Rect(box.x + pad, ry + 5f, 4f, 4f), TrialAccentPending);
                    Label(new Rect(box.x + pad + 10f, ry, innerW - 10f, h1), title, TextAnchor.UpperLeft, Color.white);
                    Label(new Rect(box.x + pad + 10f, ry + h1 + 1f, innerW - 10f, h2), scrollName, TextAnchor.UpperLeft, TrialSubtleText);
                    ry += rowHeights[i];
                    if (i < requirements.Count - 1)
                    {
                        Widgets.DrawBoxSolid(new Rect(box.x + pad, ry + 2f, innerW, 1f), TrialDividerColor);
                        ry += 6f;
                    }
                }
            }

            return y + totalH;
        }

        private static string WandererStatusText(DisciplineProgress wanderer, Pawn pawn)
        {
            if (wanderer == null) return string.Empty;
            if (wanderer.IsCorpseChild) return "TM_CorpseChildDesc".Translate().ToString();
            if (wanderer.Lessons?.Remaining > 0) return "TM_WandererStatus_Lessons".Translate(wanderer.Lessons.Remaining).ToString();
            if (wanderer.Stage == InitiationStage.Foundation)
            {
                if (wanderer.CompletedTrials.Contains("rwom.wanderer.survey"))
                    return "TM_WandererStatus_SurveyDone".Translate().ToString();
                string baseText = "TM_WandererSurveyInfo".Translate().ToString();
                if (!JobDriver_WandererSurvey.Eligible(pawn))
                    baseText += "\n" + "TM_WandererStatus_Unavailable".Translate().ToString();
                return baseText;
            }
            if (wanderer.Stage == InitiationStage.Adept)
            {
                if (wanderer.CompletedTrials.Contains("rwom.wanderer.expedition"))
                    return "TM_WandererStatus_ExpeditionDone".Translate().ToString();
                string baseText = "TM_WandererStatus_ExpeditionPending".Translate().ToString();
                if (!JobDriver_WandererSurvey.Eligible(pawn))
                    baseText += "\n" + "TM_WandererStatus_Unavailable".Translate().ToString();
                return baseText;
            }
            return "TM_WandererStatus_Complete".Translate().ToString();
        }
    }
}
