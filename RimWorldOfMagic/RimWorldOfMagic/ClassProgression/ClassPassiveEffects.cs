using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace TorannMagic.ClassProgression
{
    public static class ClassPassiveEffects
    {
        internal static IEnumerable<TraitDef> EnchantmentSources(Pawn pawn)
        {
            var list = new List<TraitDef>(8);
            FillEnchantmentSources(pawn, list);
            return list;
        }

        internal static void FillEnchantmentSources(Pawn pawn, List<TraitDef> target)
        {
            target.Clear();
            var allTraits = pawn.story.traits.allTraits;
            for (int i = 0; i < allTraits.Count; i++)
            {
                var trait = allTraits[i];
                if (!trait.Suppressed) target.Add(trait.def);
            }
            if (SpiritRebirthTraitEffects.HostEnchantment(pawn) is TraitDef possessed) target.Add(possessed);
            if (SpiritRebirthBodyEffects.SuppressFormerBodyEffects(pawn)) return;
            foreach (var source in DisciplineTraitEffects.AdditionalSources(pawn)) target.Add(source);
            var empath = Empath(pawn);
            if (empath != null) target.Add(empath);
            var golemancer = Golemancer(pawn);
            if (golemancer != null) target.Add(golemancer);
            var weather = Weather(pawn);
            if (weather != null) target.Add(weather);
        }

        private static bool HasTrait(Pawn pawn, TraitDef def)
        {
            if (def == null) return false;
            var traits = pawn?.story?.traits?.allTraits;
            if (traits == null) return false;
            for (int i = 0; i < traits.Count; i++)
            {
                if (traits[i].def == def) return true;
            }
            return false;
        }

        private static TraitDef ResolveMageDisciplineTrait(Pawn pawn, DisciplineProgress path, string classId, TraitDef expectedTrait)
        {
            if (path == null || expectedTrait == null || path.Domain != DisciplineDomain.Magic
                || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended)
                return null;
            var profile = ClassIdentity.Profile(classId);
            if (profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != expectedTrait)
                return null;
            // Even a suppressed legacy trait must not acquire a second owner here.
            if (HasTrait(pawn, expectedTrait))
                return null;
            return expectedTrait;
        }

        private static TraitDef Priest(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state)
                || (state.Vocation & Vocation.Mage) == 0) return null;
            return Priest(pawn, state.Find("rwom.priest"));
        }

        private static TraitDef Priest(Pawn pawn, DisciplineProgress path)
        {
            if (path == null || path.Domain != DisciplineDomain.Magic
                || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended)
                return null;
            var profile = ClassIdentity.Profile("rwom.priest");
            if (profile?.domain != DisciplineDomain.Magic || profile.legacyTrait?.defName != "Priest")
                return null;
            // Even a suppressed legacy trait must not acquire a second owner here.
            if (HasTrait(pawn, profile.legacyTrait)) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Weather(Pawn pawn, DisciplineProgress path)
        {
            if (path == null || path.Domain != DisciplineDomain.Magic
                || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended)
                return null;
            var profile = ClassIdentity.Profile(WeatherMageProgression.Id);
            var weatherTrait = profile?.legacyTrait;
            if (weatherTrait == null || weatherTrait.defName != "TM_WeatherMage" || profile.domain != DisciplineDomain.Magic)
                return null;
            if (HasTrait(pawn, weatherTrait)) return null;
            return weatherTrait;
        }

        public static float StatOffset(Pawn pawn, StatDef stat)
        {
            if (pawn == null || stat == null) return 0f;
            if (SpiritRebirthBodyEffects.SuppressFormerBodyEffects(pawn))
                return SpiritRebirthTraitEffects.FreeSpiritOffset(pawn, stat);

            if (!ClassIdentity.TryGetState(pawn, out var state))
            {
                // Classic / non-progression pawns: only portable Ranger passive or Spirit-possessed Ranger/Blade paths can apply.
                if (pawn.RaceProps?.Humanlike != true && SpiritSkillProjection.Source(pawn) == null) return 0f;
                return RangerFoundation.Offset(pawn, stat) + BladeFoundation.Offset(pawn, stat);
            }

            float total = DisciplineTraitEffects.AdditionalStatOffset(pawn, state, stat);

            total += RangerFoundation.Offset(pawn, stat) + BladeFoundation.Offset(pawn, stat) + SniperFoundation.Offset(pawn, stat);

            if ((state.Vocation & Vocation.Mage) != 0)
            {
                total += Offset(Demon(pawn), stat);
                var disciplines = state.Disciplines;
                for (int i = 0; i < disciplines.Count; i++)
                {
                    var d = disciplines[i];
                    if (d == null || d.Domain != DisciplineDomain.Magic) continue;
                    switch (d.ClassId)
                    {
                        case "rwom.priest": total += Offset(Priest(pawn, d), stat); break;
                        case "rwom.necromancer":
                            total += Offset(Necromancer(pawn, d), stat) + Offset(Lich(pawn), stat);
                            break;
                        case "rwom.fire": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.fire", TorannMagicDefOf.InnerFire), stat); break;
                        case "rwom.ice": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.ice", TorannMagicDefOf.HeartOfFrost), stat); break;
                        case "rwom.lightning": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.lightning", TorannMagicDefOf.StormBorn), stat); break;
                        case "rwom.arcanist": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.arcanist", TorannMagicDefOf.Arcanist), stat); break;
                        case "rwom.paladin": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.paladin", TorannMagicDefOf.Paladin), stat); break;
                        case "rwom.summoner": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.summoner", TorannMagicDefOf.Summoner), stat); break;
                        case "rwom.druid": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.druid", TorannMagicDefOf.Druid), stat); break;
                        case "rwom.technomancer": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.technomancer", TorannMagicDefOf.Technomancer), stat); break;
                        case "rwom.geomancer": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.geomancer", TorannMagicDefOf.Geomancer), stat); break;
                        case "rwom.bloodmage": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.bloodmage", TorannMagicDefOf.BloodMage), stat); break;
                        case "rwom.enchanter": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.enchanter", TorannMagicDefOf.Enchanter), stat); break;
                        case "rwom.chronomancer": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.chronomancer", TorannMagicDefOf.Chronomancer), stat); break;
                        case "rwom.brightmage": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.brightmage", TorannMagicDefOf.TM_Brightmage), stat); break;
                        case "rwom.chaos": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.chaos", TorannMagicDefOf.ChaosMage), stat); break;
                        case "rwom.golemancer": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.golemancer", TorannMagicDefOf.TM_Golemancer), stat); break;
                        case "rwom.empath": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.empath", TorannMagicDefOf.TM_Empath), stat); break;
                        case "rwom.shaman": total += Offset(ResolveMageDisciplineTrait(pawn, d, "rwom.shaman", TorannMagicDefOf.TM_Shaman), stat); break;
                        case "rwom.weather": total += Offset(Weather(pawn, d), stat); break;
                        case "rwom.bard":
                            var bardOffsets = DisciplineTraitEffects.SafeDegreeData(ResolveMageDisciplineTrait(pawn, d, "rwom.bard", TorannMagicDefOf.TM_Bard), BardDegree(pawn))?.statOffsets;
                            if (bardOffsets != null)
                            {
                                for (int k = 0; k < bardOffsets.Count; k++)
                                    if (bardOffsets[k]?.stat == stat)
                                        total += bardOffsets[k].value;
                            }
                            break;
                    }
                }
            }
            return total;
        }

        private static TraitDef Fire(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.fire");
            var profile = ClassIdentity.Profile("rwom.fire");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.InnerFire
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.InnerFire) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Ice(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.ice");
            var profile = ClassIdentity.Profile("rwom.ice");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.HeartOfFrost
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.HeartOfFrost) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Lightning(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.lightning");
            var profile = ClassIdentity.Profile("rwom.lightning");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.StormBorn
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.StormBorn) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Arcanist(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.arcanist");
            var profile = ClassIdentity.Profile("rwom.arcanist");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Arcanist
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Arcanist) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Paladin(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.paladin");
            var profile = ClassIdentity.Profile("rwom.paladin");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Paladin
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Paladin) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Summoner(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.summoner");
            var profile = ClassIdentity.Profile("rwom.summoner");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Summoner
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Summoner) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Druid(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.druid");
            var profile = ClassIdentity.Profile("rwom.druid");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Druid
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Druid) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Technomancer(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.technomancer");
            var profile = ClassIdentity.Profile("rwom.technomancer");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Technomancer
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Technomancer) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Geomancer(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.geomancer");
            var profile = ClassIdentity.Profile("rwom.geomancer");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Geomancer
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Geomancer) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef BloodMage(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.bloodmage");
            var profile = ClassIdentity.Profile("rwom.bloodmage");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.BloodMage
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.BloodMage) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Enchanter(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.enchanter");
            var profile = ClassIdentity.Profile("rwom.enchanter");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Enchanter
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Enchanter) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Chronomancer(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.chronomancer");
            var profile = ClassIdentity.Profile("rwom.chronomancer");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.Chronomancer
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.Chronomancer) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Chaos(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.chaos");
            var profile = ClassIdentity.Profile("rwom.chaos");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.ChaosMage
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.ChaosMage) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Brightmage(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.brightmage");
            var profile = ClassIdentity.Profile("rwom.brightmage");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.TM_Brightmage
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.TM_Brightmage) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Golemancer(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.golemancer");
            var profile = ClassIdentity.Profile("rwom.golemancer");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.TM_Golemancer
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.TM_Golemancer) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Empath(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.empath");
            var profile = ClassIdentity.Profile("rwom.empath");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.TM_Empath
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.TM_Empath) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Shaman(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.shaman");
            var profile = ClassIdentity.Profile("rwom.shaman");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.TM_Shaman
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.TM_Shaman) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Weather(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find(WeatherMageProgression.Id);
            var profile = ClassIdentity.Profile(WeatherMageProgression.Id);
            var weatherTrait = DefDatabase<TraitDef>.GetNamedSilentFail("TM_WeatherMage");
            if (weatherTrait == null || path?.Domain != DisciplineDomain.Magic
                || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != weatherTrait
                || pawn.story?.traits?.allTraits.Any(t => t.def == weatherTrait) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Bard(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state) || (state.Vocation & Vocation.Mage) == 0) return null;
            var path = state.Find("rwom.bard");
            var profile = ClassIdentity.Profile("rwom.bard");
            if (path?.Domain != DisciplineDomain.Magic || path.Stage < InitiationStage.Foundation || path.Stage > InitiationStage.Ascended
                || profile?.domain != DisciplineDomain.Magic || profile.legacyTrait != TorannMagicDefOf.TM_Bard
                || pawn.story?.traits?.allTraits.Any(t => t.def == TorannMagicDefOf.TM_Bard) == true) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Demon(Pawn pawn)
        {
            if (!ClassIdentity.TryGetDemonBranch(pawn, out bool warlock)) return null;
            var trait = warlock ? TorannMagicDefOf.Warlock : TorannMagicDefOf.Succubus;
            var profile = ClassIdentity.Profile(warlock ? "rwom.warlock" : "rwom.succubus");
            return profile?.legacyTrait == trait && !HasTrait(pawn, trait) ? trait : null;
        }

        public static int BardDegree(Pawn pawn)
            => DisciplineTraitEffects.TrainingDegree(pawn,TorannMagicDefOf.TM_Bard,
                pawn?.GetCompAbilityUserMagic()?.ExistingMagicData?.MagicPowerSkill_BardTraining?.FirstOrDefault(x => x.label == "TM_BardTraining_pwr")?.level ?? 0);

        private static float Offset(TraitDef trait, StatDef stat)
        {
            var offsets = DisciplineTraitEffects.SafeDegreeData(trait)?.statOffsets;
            if (offsets == null) return 0f;
            float sum = 0f;
            for (int i = 0; i < offsets.Count; i++)
            {
                if (offsets[i]?.stat == stat)
                    sum += offsets[i].value;
            }
            return sum;
        }

        private static TraitDef Necromancer(Pawn pawn, DisciplineProgress path)
        {
            if (path == null || !ClassIdentity.IsNecromancer(pawn) || ClassIdentity.IsLich(pawn)) return null;
            var profile = ClassIdentity.Profile("rwom.necromancer");
            if (profile?.domain != DisciplineDomain.Magic || profile.legacyTrait?.defName != "Necromancer") return null;
            // Existing Necromancer or transformed Lich traits remain the native stat owner.
            if (HasTrait(pawn, profile.legacyTrait) || HasTrait(pawn, TorannMagicDefOf.Lich)) return null;
            return profile.legacyTrait;
        }

        private static TraitDef Necromancer(Pawn pawn)
        {
            if (!ClassIdentity.TryGetState(pawn, out var state)) return null;
            return Necromancer(pawn, state.Find("rwom.necromancer"));
        }

        public static WorkTags DisabledWork(Pawn pawn)
        {
            if (!ClassProgressionFeature.Enabled
                || pawn == null
                || !ClassIdentity.TryGetState(pawn, out var state)
                || SpiritRebirthBodyEffects.SuppressFormerBodyEffects(pawn))
                return WorkTags.None;
            WorkTags lichTags = CombatClassModernization.IsLichMortalGuiseActive(pawn)
                ? WorkTags.None
                : (Lich(pawn)?.disabledWorkTags ?? WorkTags.None);
            return DisciplineTraitEffects.AdditionalDisabledWorkTags(pawn, state)
                | (Fire(pawn)?.disabledWorkTags ?? WorkTags.None)
                | (Priest(pawn)?.disabledWorkTags ?? WorkTags.None)
                | lichTags
                | (Bard(pawn)?.disabledWorkTags ?? WorkTags.None);
        }

        internal static float DegreeStatOffset(TraitDef trait, int degree, StatDef stat)
        {
            var degrees = trait?.degreeDatas;
            if (degrees == null || stat == null) return 0f;
            for (int i = 0; i < degrees.Count; i++)
            {
                var d = degrees[i];
                if (d == null || d.degree != degree) continue;
                var offsets = d.statOffsets;
                if (offsets == null) return 0f;
                for (int k = 0; k < offsets.Count; k++)
                    if (offsets[k]?.stat == stat) return offsets[k].value;
                return 0f;
            }
            return 0f;
        }

        private static bool HasTraitDef(Pawn pawn, TraitDef def)
        {
            var allTraits = pawn?.story?.traits?.allTraits;
            if (allTraits == null || def == null) return false;
            for (int i = 0; i < allTraits.Count; i++)
                if (allTraits[i].def == def) return true;
            return false;
        }

        private static float GetStatFactor(List<StatModifier> list, StatDef stat)
        {
            if (list == null || stat == null) return 1f;
            for (int i = 0; i < list.Count; i++)
                if (list[i]?.stat == stat) return list[i].value;
            return 1f;
        }

        public static TraitDef Lich(Pawn pawn)
        {
            if (SpiritRebirthBodyEffects.SuppressFormerBodyEffects(pawn)) return null;
            if (!ClassIdentity.TryGetState(pawn, out _) || !ClassIdentity.IsLich(pawn)) return null;
            // Suppressed native traits still own their effects; never revive or double them.
            if (HasTraitDef(pawn, TorannMagicDefOf.Lich)) return null;
            return TorannMagicDefOf.Lich;
        }

        public static float StatFactor(Pawn pawn, StatDef stat)
            => SpiritRebirthBodyEffects.SuppressFormerBodyEffects(pawn) ? 1f
                : (stat == StatDefOf.MoveSpeed ? RangerSafeTrails.Speed(pawn) : 1f) * (stat == StatDefOf.MoveSpeed && JobDriver_BladeSevenSteps.Exhausted(pawn) ? .8f
                : stat == StatDefOf.MoveSpeed && pawn?.jobs?.curDriver is JobDriver_RangerBreakthrough hunt && hunt.Active ? .8f
                : RangerFoundation.Factor(pawn,stat)
                    * GetStatFactor(DisciplineTraitEffects.SafeDegreeData(Lich(pawn))?.statFactors, stat)
                    * DisciplineTraitEffects.CustomDisciplineFactor(pawn, stat));
    }

    [HarmonyPatch(typeof(Pawn_StoryTracker), nameof(Pawn_StoryTracker.DisabledWorkTagsBackstoryAndTraits), MethodType.Getter)]
    public static class ClassPassiveWorkPatch
    {
        public static void Postfix(Pawn ___pawn, ref WorkTags __result)
        {
            __result |= ClassPassiveEffects.DisabledWork(___pawn);
            if (___pawn != null && TorannMagicDefOf.Lich != null
                && CombatClassModernization.IsLichMortalGuiseActive(___pawn)
                && ___pawn.story?.traits?.HasTrait(TorannMagicDefOf.Lich) == true)
            {
                WorkTags retained = WorkTags.None;
                if (___pawn.story.Childhood != null) retained |= ___pawn.story.Childhood.workDisables;
                if (___pawn.story.Adulthood != null) retained |= ___pawn.story.Adulthood.workDisables;
                foreach (Trait tr in ___pawn.story.traits.allTraits)
                {
                    if (tr != null && !tr.Suppressed && tr.def != TorannMagicDefOf.Lich)
                        retained |= tr.def.disabledWorkTags;
                }
                __result = (__result & ~TorannMagicDefOf.Lich.disabledWorkTags) | retained;
            }
        }
    }

    [HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetValueUnfinalized))]
    public static class ClassPassiveStatPatch
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            var offset = AccessTools.Method(typeof(Trait), nameof(Trait.OffsetOfStat));
            var health = AccessTools.Field(typeof(Pawn), nameof(Pawn.health));
            var set = AccessTools.Field(typeof(Pawn_HealthTracker), nameof(Pawn_HealthTracker.hediffSet));
            var hediffs = AccessTools.Field(typeof(HediffSet), nameof(HediffSet.hediffs));
            var calls = Enumerable.Range(0, System.Math.Max(0, code.Count - 2)).Where(i => code[i].Calls(offset)
                && code[i + 1].opcode == OpCodes.Add && code[i + 2].IsStloc()).ToList();
            var anchors = Enumerable.Range(0, System.Math.Max(0, code.Count - 2)).Where(i => code[i].LoadsField(health)
                && code[i + 1].LoadsField(set) && code[i + 2].LoadsField(hediffs)).ToList();
            if (calls.Count != 1 || anchors.Count != 1 || anchors[0] <= calls[0])
            {
                Log.Warning("[RWoM] Priest progression stat offsets disabled: native trait-offset stage was not uniquely recognized.");
                return code;
            }
            var store = code[calls[0] + 2];
            CodeInstruction load;
            if (store.opcode == OpCodes.Stloc_0) load = new CodeInstruction(OpCodes.Ldloc_0);
            else if (store.opcode == OpCodes.Stloc_1) load = new CodeInstruction(OpCodes.Ldloc_1);
            else if (store.opcode == OpCodes.Stloc_2) load = new CodeInstruction(OpCodes.Ldloc_2);
            else if (store.opcode == OpCodes.Stloc_3) load = new CodeInstruction(OpCodes.Ldloc_3);
            else load = new CodeInstruction(store.opcode == OpCodes.Stloc_S ? OpCodes.Ldloc_S : OpCodes.Ldloc, store.operand);
            // Pawn is already on the stack. Preserve it for the native health read,
            // and add to the same accumulator before ANY trait/hediff multipliers.
            var injected = new List<CodeInstruction> {
                new CodeInstruction(OpCodes.Dup), new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(StatWorker), "stat")),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ClassPassiveEffects), nameof(ClassPassiveEffects.StatOffset))),
                load, new CodeInstruction(OpCodes.Add), new CodeInstruction(store.opcode, store.operand)
            };
            injected[0].labels.AddRange(code[anchors[0]].labels);
            code[anchors[0]].labels.Clear();
            injected[0].blocks.AddRange(code[anchors[0]].blocks);
            code[anchors[0]].blocks.Clear();
            code.InsertRange(anchors[0], injected);
            return code;
        }
    }
}
