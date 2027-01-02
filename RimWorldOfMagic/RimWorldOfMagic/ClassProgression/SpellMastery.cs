using System;
using System.Collections.Generic;
using System.Linq;
using AbilityUser;
using Verse;

namespace TorannMagic.ClassProgression
{
    internal static class SpellMastery
    {
        internal enum MasteryBranch { Classic, Tactical, Aether }

        // The job choice numbers are serialized. Append new choices without renumbering.
        internal sealed class Choice
        {
            internal readonly int Number;
            internal readonly string Id, Spell, Scroll;
            internal readonly string ClassId;
            internal readonly string AbilityDefName;
            internal readonly float DamageFactor;
            internal readonly float RadiusFactor;
            internal readonly float ManaCostFactor;
            internal readonly float CooldownFactor;
            internal readonly float StaminaCostFactor;
            internal readonly DisciplineDomain Domain;
            internal readonly bool IsAetherBranch;
            internal readonly bool IsUniversal;
            internal readonly MasteryBranch Branch;
            // Data-driven runtime effects (executed directly by AetherClassSynergy.NotifyAbilityCast)
            internal readonly int AetherBurstSlot;
            internal readonly float AetherBurstAmount;
            internal readonly float AetherBurstStrength;
            internal readonly bool AetherAtCaster;
            internal readonly float AetherConsume;
            internal readonly float ManaRefundFlat;
            internal readonly float ManaRefundPct;
            internal readonly float StaminaRefund;
            internal readonly float LeyThreshold;
            internal readonly float LeyManaRefundPct;
            internal readonly float LeyStaminaRefund;

            internal int Magicyte => Scroll == null ? 200 : 100;

            internal Choice(
                int number,
                string id,
                string spell,
                string scroll,
                string classId = null,
                string abilityDefName = null,
                float damageFactor = 1f,
                float radiusFactor = 1f,
                float manaCostFactor = 1f,
                float cooldownFactor = 1f,
                float staminaCostFactor = 1f,
                DisciplineDomain domain = DisciplineDomain.Magic,
                bool isAetherBranch = false,
                bool isUniversal = false,
                MasteryBranch? branch = null,
                int aetherBurstSlot = -1,
                float aetherBurstAmount = 0f,
                float aetherBurstStrength = 0f,
                bool aetherAtCaster = false,
                float aetherConsume = 0f,
                float manaRefundFlat = 0f,
                float manaRefundPct = 0f,
                float staminaRefund = 0f,
                float leyThreshold = 0f,
                float leyManaRefundPct = 0f,
                float leyStaminaRefund = 0f)
            {
                Number = number;
                Id = id;
                Spell = spell;
                Scroll = scroll;
                ClassId = classId;
                AbilityDefName = abilityDefName;
                DamageFactor = damageFactor;
                RadiusFactor = radiusFactor;
                ManaCostFactor = manaCostFactor;
                CooldownFactor = cooldownFactor;
                StaminaCostFactor = staminaCostFactor;
                Domain = domain;
                IsAetherBranch = isAetherBranch;
                IsUniversal = isUniversal;
                Branch = branch ?? (isAetherBranch ? MasteryBranch.Aether : (damageFactor > 1f ? MasteryBranch.Classic : MasteryBranch.Tactical));
                AetherBurstSlot = aetherBurstSlot;
                AetherBurstAmount = aetherBurstAmount;
                AetherBurstStrength = aetherBurstStrength;
                AetherAtCaster = aetherAtCaster;
                AetherConsume = aetherConsume;
                ManaRefundFlat = manaRefundFlat;
                ManaRefundPct = manaRefundPct;
                StaminaRefund = staminaRefund;
                LeyThreshold = leyThreshold;
                LeyManaRefundPct = leyManaRefundPct;
                LeyStaminaRefund = leyStaminaRefund;
            }

            private TMAbilityDef cachedAbility;
            private int cachedDefCount = -1;
            private int cachedCustomPowerCount = -1;

            internal TMAbilityDef Ability
            {
                get
                {
                    if (Spell == "rwom.tm_fireball") return TorannMagicDefOf.TM_Fireball;
                    if (Spell == "rwom.tm_heal") return TorannMagicDefOf.TM_Heal;
                    if (string.IsNullOrEmpty(AbilityDefName)) return null;
                    int abCount = DefDatabase<TMAbilityDef>.DefCount;
                    int cpCount = DefDatabase<TM_CustomPowerDef>.DefCount;
                    if (cachedDefCount == abCount && cachedCustomPowerCount == cpCount)
                        return cachedAbility;
                    TMAbilityDef resolved = DefDatabase<TMAbilityDef>.GetNamedSilentFail(AbilityDefName);
                    if (resolved == null)
                        resolved = DefDatabase<TMAbilityDef>.GetNamedSilentFail(AbilityDefName + "B");
                    if (resolved == null)
                    {
                        var cp = DefDatabase<TM_CustomPowerDef>.GetNamedSilentFail(AbilityDefName);
                        if (cp?.customPower?.abilityDefs != null)
                        {
                            for (int i = 0; i < cp.customPower.abilityDefs.Count; i++)
                            {
                                if (cp.customPower.abilityDefs[i] is TMAbilityDef cand)
                                {
                                    resolved = cand;
                                    break;
                                }
                            }
                        }
                    }
                    cachedAbility = resolved;
                    cachedDefCount = abCount;
                    cachedCustomPowerCount = cpCount;
                    return resolved;
                }
            }
        }

        internal static readonly Choice[] Choices =
        {
            // Original serialized choices 1..4 (NEVER renumber)
            new(1, "focus", "rwom.tm_fireball", null, "rwom.fire", "TM_Fireball", damageFactor: 1.25f),
            new(2, "reach", "rwom.tm_fireball", null, "rwom.fire", "TM_Fireball", radiusFactor: 1.25f),
            new(3, "depth", "rwom.tm_heal", "SpellOf_Heal", null, "TM_Heal", damageFactor: 1.25f),
            new(4, "breadth", "rwom.tm_heal", "SpellOf_Heal", null, "TM_Heal", radiusFactor: 1.25f, manaCostFactor: 0.85f),

            // Block 5 — SpellMastery 2.0 across 18 combat & specialized mages (5..40)
            new(5, "permafrost", "rwom.tm_blizzard", null, "rwom.ice", "TM_Blizzard", damageFactor: 1.25f),
            new(6, "whiteout", "rwom.tm_blizzard", null, "rwom.ice", "TM_Blizzard", radiusFactor: 1.30f, manaCostFactor: 0.80f),

            new(7, "arc_overload", "rwom.tm_lightningbolt", null, "rwom.lightning", "TM_LightningBolt", damageFactor: 1.25f),
            new(8, "storm_chain", "rwom.tm_lightningbolt", null, "rwom.lightning", "TM_LightningBolt", radiusFactor: 1.20f, cooldownFactor: 0.80f),

            new(9, "arcane_lance", "rwom.tm_magicmissile", null, "rwom.arcanist", "TM_MagicMissile", damageFactor: 1.30f),
            new(10, "astral_salvo", "rwom.tm_magicmissile", null, "rwom.arcanist", "TM_MagicMissile", manaCostFactor: 0.85f, cooldownFactor: 0.75f),

            new(11, "slag_shatter", "rwom.tm_meteor", null, "rwom.geomancer", "TM_Meteor", damageFactor: 1.35f, cooldownFactor: 0.85f),
            new(12, "ore_core", "rwom.tm_meteor", null, "rwom.geomancer", "TM_Meteor", manaCostFactor: 0.85f),

            new(13, "overclock_grid", "rwom.tm_technoturret", null, "rwom.technomancer", "TM_TechnoTurret", damageFactor: 1.25f, cooldownFactor: 0.85f),
            new(14, "fortified_shell", "rwom.tm_technoturret", null, "rwom.technomancer", "TM_TechnoTurret", manaCostFactor: 0.75f),

            new(15, "crimson_pyre", "rwom.tm_igniteblood", null, "rwom.bloodmage", "TM_IgniteBlood", damageFactor: 1.30f),
            new(16, "sanguine_siphon", "rwom.tm_igniteblood", null, "rwom.bloodmage", "TM_IgniteBlood", manaCostFactor: 0.85f, cooldownFactor: 0.85f),

            new(17, "soul_rend", "rwom.tm_deathbolt", null, "rwom.necromancer", "TM_DeathBolt", damageFactor: 1.30f),
            new(18, "grave_chill", "rwom.tm_deathbolt", null, "rwom.necromancer", "TM_DeathBolt", radiusFactor: 1.25f, manaCostFactor: 0.80f),

            new(19, "titan_binding", "rwom.tm_summonelemental", null, "rwom.summoner", "TM_SummonElemental", damageFactor: 1.25f),
            new(20, "planar_conduit", "rwom.tm_summonelemental", null, "rwom.summoner", "TM_SummonElemental", manaCostFactor: 0.75f, cooldownFactor: 0.80f),

            new(21, "ironthorn", "rwom.tm_briarpatch", null, "rwom.druid", "TM_BriarPatch", damageFactor: 1.30f),
            new(22, "verdant_bloom", "rwom.tm_briarpatch", null, "rwom.druid", "TM_BriarPatch", manaCostFactor: 0.80f, cooldownFactor: 0.80f),

            new(23, "spirit_surge", "rwom.tm_chainlightning", null, "rwom.shaman", "TM_ChainLightning", damageFactor: 1.25f),
            new(24, "totem_echo", "rwom.tm_chainlightning", null, "rwom.shaman", "TM_ChainLightning", manaCostFactor: 0.85f, cooldownFactor: 0.80f),

            new(25, "solar_lance", "rwom.tm_sunfire", null, "rwom.brightmage", "TM_Sunfire", damageFactor: 1.30f),
            new(26, "radiant_halo", "rwom.tm_sunfire", null, "rwom.brightmage", "TM_Sunfire", radiusFactor: 1.20f, manaCostFactor: 0.80f),

            new(27, "temporal_haste", "rwom.tm_acceleratetime", null, "rwom.chronomancer", "TM_AccelerateTime", cooldownFactor: 0.75f),
            new(28, "chrono_anchor", "rwom.tm_acceleratetime", null, "rwom.chronomancer", "TM_AccelerateTime", manaCostFactor: 0.75f),

            new(29, "abyssal_spike", "rwom.tm_shadowbolt", null, "rwom.warlock", "TM_ShadowBolt", damageFactor: 1.30f),
            new(30, "void_leech", "rwom.tm_shadowbolt", null, "rwom.warlock", "TM_ShadowBolt", manaCostFactor: 0.80f, cooldownFactor: 0.85f),

            new(31, "siren_pull", "rwom.tm_attraction", null, "rwom.succubus", "TM_Attraction", radiusFactor: 1.25f),
            new(32, "dread_charm", "rwom.tm_attraction", null, "rwom.succubus", "TM_Attraction", manaCostFactor: 0.80f, cooldownFactor: 0.75f),

            new(33, "entropy_surge", "rwom.tm_eyeofthestorm", null, "rwom.chaos", "TM_EyeOfTheStorm", damageFactor: 1.30f),
            new(34, "stabilized_flux", "rwom.tm_eyeofthestorm", null, "rwom.chaos", "TM_EyeOfTheStorm", manaCostFactor: 0.75f, cooldownFactor: 0.80f),

            new(35, "adamant_bastion", "rwom.tm_livingwall", null, "rwom.golemancer", "TM_LivingWall", damageFactor: 1.35f),
            new(36, "rune_artillery", "rwom.tm_livingwall", null, "rwom.golemancer", "TM_LivingWall", manaCostFactor: 0.85f, cooldownFactor: 0.80f),

            new(37, "sacred_purge", "rwom.tm_purify", null, "rwom.priest", "TM_Purify", radiusFactor: 1.25f),
            new(38, "gentle_grace", "rwom.tm_purify", null, "rwom.priest", "TM_Purify", manaCostFactor: 0.75f, cooldownFactor: 0.75f),

            new(39, "monsoon_blessing", "rwom.tm_weatherfertilerain", null, WeatherMageProgression.Id, "TM_WeatherFertileRain", radiusFactor: 1.25f),
            new(40, "tempest_fury", "rwom.tm_weatherfertilerain", null, WeatherMageProgression.Id, "TM_WeatherFertileRain", manaCostFactor: 0.80f, cooldownFactor: 0.80f),

            // Pick One of Three — Pilot Aether 3rd branches for Magic (41..43)
            new(41, "wild_ignition", "rwom.tm_fireball", null, "rwom.fire", "TM_Fireball", damageFactor: 1.15f, isAetherBranch: true),
            new(42, "anima_sanctuary", "rwom.tm_purify", null, "rwom.priest", "TM_Purify", cooldownFactor: 0.85f, isAetherBranch: true),
            new(43, "miasma_siphon", "rwom.tm_deathbolt", null, "rwom.necromancer", "TM_DeathBolt", damageFactor: 1.20f, isAetherBranch: true),

            // Pick One of Three — Pilot Martial Mastery for Might (44..52)
            new(44, "iron_tempest", "rwom.tm_whirlwind", null, "rwom.gladiator", "TM_Whirlwind", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(45, "arena_breaker", "rwom.tm_whirlwind", null, "rwom.gladiator", "TM_Whirlwind", cooldownFactor: 0.85f, staminaCostFactor: 0.80f, domain: DisciplineDomain.Might),
            new(46, "void_splitter", "rwom.tm_whirlwind", null, "rwom.gladiator", "TM_Whirlwind", staminaCostFactor: 0.90f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(47, "keen_edge", "rwom.tm_bladespin", null, "rwom.bladedancer", "TM_BladeSpin", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(48, "swift_steps", "rwom.tm_bladespin", null, "rwom.bladedancer", "TM_BladeSpin", cooldownFactor: 0.75f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(49, "gale_ribbon", "rwom.tm_bladespin", null, "rwom.bladedancer", "TM_BladeSpin", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(50, "heavy_slug", "rwom.tm_headshot", null, "rwom.sniper", "TM_Headshot", damageFactor: 1.30f, domain: DisciplineDomain.Might),
            new(51, "rapid_bolt", "rwom.tm_headshot", null, "rwom.sniper", "TM_Headshot", cooldownFactor: 0.75f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(52, "leyline_round", "rwom.tm_headshot", null, "rwom.sniper", "TM_Headshot", staminaCostFactor: 0.90f, domain: DisciplineDomain.Might, isAetherBranch: true),

            // Stage 2 completion — Aether 3rd branches for all remaining Magic classes & TM_Heal (53..69)
            new(53, "anima_surge", "rwom.tm_heal", "SpellOf_Heal", null, "TM_Heal", damageFactor: 1.15f, cooldownFactor: 0.90f, isAetherBranch: true),
            new(54, "void_frost", "rwom.tm_blizzard", null, "rwom.ice", "TM_Blizzard", manaCostFactor: 0.85f, isAetherBranch: true),
            new(55, "storm_catalyst", "rwom.tm_lightningbolt", null, "rwom.lightning", "TM_LightningBolt", damageFactor: 1.15f, isAetherBranch: true),
            new(56, "leyline_barrage", "rwom.tm_magicmissile", null, "rwom.arcanist", "TM_MagicMissile", cooldownFactor: 0.85f, isAetherBranch: true),
            new(57, "seismic_rift", "rwom.tm_meteor", null, "rwom.geomancer", "TM_Meteor", damageFactor: 1.15f, isAetherBranch: true),
            new(58, "aether_capacitor", "rwom.tm_technoturret", null, "rwom.technomancer", "TM_TechnoTurret", manaCostFactor: 0.80f, cooldownFactor: 0.85f, isAetherBranch: true),
            new(59, "necrotic_boil", "rwom.tm_igniteblood", null, "rwom.bloodmage", "TM_IgniteBlood", damageFactor: 1.15f, isAetherBranch: true),
            new(60, "rift_anchor", "rwom.tm_summonelemental", null, "rwom.summoner", "TM_SummonElemental", manaCostFactor: 0.85f, isAetherBranch: true),
            new(61, "verdant_ley", "rwom.tm_briarpatch", null, "rwom.druid", "TM_BriarPatch", cooldownFactor: 0.85f, isAetherBranch: true),
            new(62, "wild_conduit", "rwom.tm_chainlightning", null, "rwom.shaman", "TM_ChainLightning", cooldownFactor: 0.85f, isAetherBranch: true),
            new(63, "solar_sanctuary", "rwom.tm_sunfire", null, "rwom.brightmage", "TM_Sunfire", damageFactor: 1.15f, isAetherBranch: true),
            new(64, "void_dilation", "rwom.tm_acceleratetime", null, "rwom.chronomancer", "TM_AccelerateTime", cooldownFactor: 0.82f, isAetherBranch: true),
            new(65, "abyss_resonance", "rwom.tm_shadowbolt", null, "rwom.warlock", "TM_ShadowBolt", damageFactor: 1.15f, isAetherBranch: true),
            new(66, "void_beckon", "rwom.tm_attraction", null, "rwom.succubus", "TM_Attraction", manaCostFactor: 0.82f, isAetherBranch: true),
            new(67, "prismatic_flux", "rwom.tm_eyeofthestorm", null, "rwom.chaos", "TM_EyeOfTheStorm", cooldownFactor: 0.85f, isAetherBranch: true),
            new(68, "rune_conduit", "rwom.tm_livingwall", null, "rwom.golemancer", "TM_LivingWall", manaCostFactor: 0.85f, isAetherBranch: true),
            new(69, "anima_tempest", "rwom.tm_weatherfertilerain", null, WeatherMageProgression.Id, "TM_WeatherFertileRain", cooldownFactor: 0.85f, isAetherBranch: true),

            // Remaining 3 Magic classes — 3 branches each (70..78)
            new(70, "resonant_anthem", "rwom.tm_inspire", null, "rwom.bard", "TM_Inspire", cooldownFactor: 0.78f),
            new(71, "gentle_ballad", "rwom.tm_inspire", null, "rwom.bard", "TM_Inspire", manaCostFactor: 0.75f),
            new(72, "anima_chorus", "rwom.tm_inspire", null, "rwom.bard", "TM_Inspire", cooldownFactor: 0.85f, isAetherBranch: true),

            new(73, "wild_hex", "rwom.tm_polymorph", null, "rwom.enchanter", "TM_Polymorph", damageFactor: 1.25f),
            new(74, "deft_shift", "rwom.tm_polymorph", null, "rwom.enchanter", "TM_Polymorph", manaCostFactor: 0.85f, cooldownFactor: 0.78f),
            new(75, "void_transmute", "rwom.tm_polymorph", null, "rwom.enchanter", "TM_Polymorph", manaCostFactor: 0.85f, isAetherBranch: true),

            new(76, "ambush_blade", "rwom.tm_shadowwalk", null, "rwom.shadow", "TM_ShadowWalk", damageFactor: 1.25f),
            new(77, "ghost_step", "rwom.tm_shadowwalk", null, "rwom.shadow", "TM_ShadowWalk", manaCostFactor: 0.85f, cooldownFactor: 0.75f),
            new(78, "eclipse_veil", "rwom.tm_shadowwalk", null, "rwom.shadow", "TM_ShadowWalk", manaCostFactor: 0.85f, isAetherBranch: true),

            // All remaining 10 Might classes — 3 branches each (79..108)
            new(79, "barbed_volley", "rwom.tm_arrowstorm", null, "rwom.ranger", "TM_ArrowStorm", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(80, "swift_draw", "rwom.tm_arrowstorm", null, "rwom.ranger", "TM_ArrowStorm", cooldownFactor: 0.78f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(81, "gale_arrows", "rwom.tm_arrowstorm", null, "rwom.ranger", "TM_ArrowStorm", staminaCostFactor: 0.90f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(82, "iron_palm", "rwom.tm_dragonstrike", null, "rwom.monk", "TM_DragonStrike", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(83, "flowing_stance", "rwom.tm_dragonstrike", null, "rwom.monk", "TM_DragonStrike", cooldownFactor: 0.78f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(84, "chi_resonance", "rwom.tm_dragonstrike", null, "rwom.monk", "TM_DragonStrike", staminaCostFactor: 0.88f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(85, "mind_shatter", "rwom.tm_psionicblast", null, "rwom.psionic", "TM_PsionicBlast", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(86, "lucid_pulse", "rwom.tm_psionicblast", null, "rwom.psionic", "TM_PsionicBlast", cooldownFactor: 0.78f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(87, "void_surge", "rwom.tm_psionicblast", null, "rwom.psionic", "TM_PsionicBlast", staminaCostFactor: 0.90f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(88, "dread_impact", "rwom.tm_waveoffear", null, "rwom.deathknight", "TM_WaveOfFear", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(89, "relentless_march", "rwom.tm_waveoffear", null, "rwom.deathknight", "TM_WaveOfFear", cooldownFactor: 0.78f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(90, "grave_miasma", "rwom.tm_waveoffear", null, "rwom.deathknight", "TM_WaveOfFear", staminaCostFactor: 0.90f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(91, "potent_salve", "rwom.tm_soothingbalm", null, "rwom.apothecary", "TM_SoothingBalm", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(92, "brisk_triage", "rwom.tm_soothingbalm", null, "rwom.apothecary", "TM_SoothingBalm", cooldownFactor: 0.75f, staminaCostFactor: 0.80f, domain: DisciplineDomain.Might),
            new(93, "anima_poultice", "rwom.tm_soothingbalm", null, "rwom.apothecary", "TM_SoothingBalm", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(94, "lethal_backstab", "rwom.tm_shadowstrike", null, "rwom.shadowwalker", "TM_ShadowStrike", damageFactor: 1.30f, domain: DisciplineDomain.Might),
            new(95, "silent_step", "rwom.tm_shadowstrike", null, "rwom.shadowwalker", "TM_ShadowStrike", cooldownFactor: 0.75f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(96, "void_fang", "rwom.tm_shadowstrike", null, "rwom.shadowwalker", "TM_ShadowStrike", staminaCostFactor: 0.88f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(97, "iron_watch", "rwom.tm_stayalert", null, "rwom.commander", "TM_StayAlert", damageFactor: 1.20f, domain: DisciplineDomain.Might),
            new(98, "crisp_orders", "rwom.tm_stayalert", null, "rwom.commander", "TM_StayAlert", cooldownFactor: 0.75f, staminaCostFactor: 0.80f, domain: DisciplineDomain.Might),
            new(99, "ley_beacon", "rwom.tm_stayalert", null, "rwom.commander", "TM_StayAlert", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(100, "heavy_burst", "rwom.tm_suppressingfire", null, "rwom.supersoldier", "TM_SuppressingFire", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(101, "tactical_reload", "rwom.tm_suppressingfire", null, "rwom.supersoldier", "TM_SuppressingFire", cooldownFactor: 0.78f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(102, "plasma_jacket", "rwom.tm_suppressingfire", null, "rwom.supersoldier", "TM_SuppressingFire", staminaCostFactor: 0.90f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(103, "mirror_edge", "rwom.tm_reversal", null, "rwom.faceless", "TM_Reversal", damageFactor: 1.25f, domain: DisciplineDomain.Might),
            new(104, "quick_feint", "rwom.tm_reversal", null, "rwom.faceless", "TM_Reversal", cooldownFactor: 0.75f, staminaCostFactor: 0.85f, domain: DisciplineDomain.Might),
            new(105, "phase_echo", "rwom.tm_reversal", null, "rwom.faceless", "TM_Reversal", staminaCostFactor: 0.88f, domain: DisciplineDomain.Might, isAetherBranch: true),

            new(106, "focused_mind", "rwom.tm_meditate", null, "rwom.wanderer", "TM_Meditate", damageFactor: 1.20f, domain: DisciplineDomain.Might),
            new(107, "agile_breath", "rwom.tm_meditate", null, "rwom.wanderer", "TM_Meditate", cooldownFactor: 0.75f, staminaCostFactor: 0.80f, domain: DisciplineDomain.Might),
            new(108, "ley_meditation", "rwom.tm_meditate", null, "rwom.wanderer", "TM_Meditate", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isAetherBranch: true),

            // Batch 1 — Handcrafted mechanic-verified forks for Fire Mage (109..120) & Necromancer (121..144)
            new(109, "innerfire_ember", "rwom.tm_rayofhope", null, "rwom.fire", "TM_RayofHope", branch: MasteryBranch.Classic),
            new(110, "innerfire_frugal", "rwom.tm_rayofhope", null, "rwom.fire", "TM_RayofHope", branch: MasteryBranch.Tactical),
            new(111, "innerfire_ley", "rwom.tm_rayofhope", null, "rwom.fire", "TM_RayofHope", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(112, "firebolt_magma", "rwom.tm_firebolt", null, "rwom.fire", "TM_Firebolt", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(113, "firebolt_rapid", "rwom.tm_firebolt", null, "rwom.fire", "TM_Firebolt", manaCostFactor: 0.85f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(114, "firebolt_wild", "rwom.tm_firebolt", null, "rwom.fire", "TM_Firebolt", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(115, "fireclaw_searing", "rwom.tm_fireclaw", null, "rwom.fire", "TM_Fireclaw", damageFactor: 1.25f, branch: MasteryBranch.Classic),
            new(116, "fireclaw_reach", "rwom.tm_fireclaw", null, "rwom.fire", "TM_Fireclaw", radiusFactor: 1.25f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(117, "fireclaw_wild", "rwom.tm_fireclaw", null, "rwom.fire", "TM_Fireclaw", damageFactor: 1.12f, manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(118, "firestorm_cataclysm", "rwom.tm_firestorm", null, "rwom.fire", "TM_Firestorm", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(119, "firestorm_prolonged", "rwom.tm_firestorm", null, "rwom.fire", "TM_Firestorm", cooldownFactor: 0.82f, branch: MasteryBranch.Tactical),
            new(120, "firestorm_wild", "rwom.tm_firestorm", null, "rwom.fire", "TM_Firestorm", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(121, "raise_robust", "rwom.tm_raiseundead", null, "rwom.necromancer", "TM_RaiseUndead", branch: MasteryBranch.Classic),
            new(122, "raise_mass", "rwom.tm_raiseundead", null, "rwom.necromancer", "TM_RaiseUndead", radiusFactor: 1.35f, manaCostFactor: 0.80f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(123, "raise_miasma", "rwom.tm_raiseundead", null, "rwom.necromancer", "TM_RaiseUndead", manaCostFactor: 0.80f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(124, "dismiss_reclaim", "rwom.tm_dismissundead", null, "rwom.necromancer", "TM_DismissUndead", branch: MasteryBranch.Classic),
            new(125, "dismiss_swift", "rwom.tm_dismissundead", null, "rwom.necromancer", "TM_DismissUndead", radiusFactor: 1.50f, cooldownFactor: 0.60f, branch: MasteryBranch.Tactical),
            new(126, "dismiss_miasma", "rwom.tm_dismissundead", null, "rwom.necromancer", "TM_DismissUndead", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(127, "deathmark_doom", "rwom.tm_deathmark", null, "rwom.necromancer", "TM_DeathMark", branch: MasteryBranch.Classic),
            new(128, "deathmark_dread", "rwom.tm_deathmark", null, "rwom.necromancer", "TM_DeathMark", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(129, "deathmark_miasma", "rwom.tm_deathmark", null, "rwom.necromancer", "TM_DeathMark", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(130, "fog_agony", "rwom.tm_fogoftorment", null, "rwom.necromancer", "TM_FogOfTorment", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(131, "fog_lingering", "rwom.tm_fogoftorment", null, "rwom.necromancer", "TM_FogOfTorment", branch: MasteryBranch.Tactical),
            new(132, "fog_miasma", "rwom.tm_fogoftorment", null, "rwom.necromancer", "TM_FogOfTorment", radiusFactor: 1.20f, manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(133, "consume_feast", "rwom.tm_consumecorpse", null, "rwom.necromancer", "TM_ConsumeCorpse", damageFactor: 1.35f, branch: MasteryBranch.Classic),
            new(134, "consume_mend", "rwom.tm_consumecorpse", null, "rwom.necromancer", "TM_ConsumeCorpse", cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(135, "consume_miasma", "rwom.tm_consumecorpse", null, "rwom.necromancer", "TM_ConsumeCorpse", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(136, "massconsume_gorge", "rwom.tm_consumecorpse_mass", null, "rwom.necromancer", "TM_ConsumeCorpse_Mass", damageFactor: 1.20f, branch: MasteryBranch.Classic),
            new(137, "massconsume_sweep", "rwom.tm_consumecorpse_mass", null, "rwom.necromancer", "TM_ConsumeCorpse_Mass", radiusFactor: 1.35f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(138, "massconsume_miasma", "rwom.tm_consumecorpse_mass", null, "rwom.necromancer", "TM_ConsumeCorpse_Mass", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(139, "corpseexp_volatile", "rwom.tm_corpseexplosion", null, "rwom.necromancer", "TM_CorpseExplosion", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(140, "corpseexp_hairtrigger", "rwom.tm_corpseexplosion", null, "rwom.necromancer", "TM_CorpseExplosion", radiusFactor: 1.25f, branch: MasteryBranch.Tactical),
            new(141, "corpseexp_miasma", "rwom.tm_corpseexplosion", null, "rwom.necromancer", "TM_CorpseExplosion", damageFactor: 1.15f, manaCostFactor: 0.82f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(142, "lich_archmage", "rwom.tm_lichform", null, "rwom.necromancer", "TM_LichForm", branch: MasteryBranch.Classic),
            new(143, "lich_fleet", "rwom.tm_lichform", null, "rwom.necromancer", "TM_LichForm", branch: MasteryBranch.Tactical),
            new(144, "lich_miasma", "rwom.tm_lichform", null, "rwom.necromancer", "TM_LichForm", isAetherBranch: true, branch: MasteryBranch.Aether),

            // Batch 2 — Ice Mage (145..159), Lightning Mage (160..168), Arcanist (169..183)
            new(145, "soothe_balm", "rwom.tm_soothe", null, "rwom.ice", "TM_Soothe", branch: MasteryBranch.Classic),
            new(146, "soothe_calm", "rwom.tm_soothe", null, "rwom.ice", "TM_Soothe", branch: MasteryBranch.Tactical),
            new(147, "soothe_void", "rwom.tm_soothe", null, "rwom.ice", "TM_Soothe", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(148, "frostray_pierce", "rwom.tm_frostray", null, "rwom.ice", "TM_FrostRay", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(149, "frostray_snap", "rwom.tm_frostray", null, "rwom.ice", "TM_FrostRay", manaCostFactor: 0.85f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(150, "frostray_void", "rwom.tm_frostray", null, "rwom.ice", "TM_FrostRay", damageFactor: 1.15f, cooldownFactor: 0.90f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(151, "snowball_glacier", "rwom.tm_snowball", null, "rwom.ice", "TM_Snowball", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(152, "snowball_avalanche", "rwom.tm_snowball", null, "rwom.ice", "TM_Snowball", radiusFactor: 1.25f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(153, "snowball_void", "rwom.tm_snowball", null, "rwom.ice", "TM_Snowball", damageFactor: 1.15f, manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(154, "icebolt_razor", "rwom.tm_icebolt", null, "rwom.ice", "TM_Icebolt", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(155, "icebolt_shatter", "rwom.tm_icebolt", null, "rwom.ice", "TM_Icebolt", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(156, "icebolt_void", "rwom.tm_icebolt", null, "rwom.ice", "TM_Icebolt", damageFactor: 1.15f, manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(157, "rainmaker_monsoon", "rwom.tm_rainmaker", null, "rwom.ice", "TM_Rainmaker", branch: MasteryBranch.Classic),
            new(158, "rainmaker_swift", "rwom.tm_rainmaker", null, "rwom.ice", "TM_Rainmaker", manaCostFactor: 0.70f, cooldownFactor: 0.60f, branch: MasteryBranch.Tactical),
            new(159, "rainmaker_void", "rwom.tm_rainmaker", null, "rwom.ice", "TM_Rainmaker", cooldownFactor: 0.75f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(160, "amp_surge", "rwom.tm_amp", null, "rwom.lightning", "TM_AMP", cooldownFactor: 0.80f, branch: MasteryBranch.Classic),
            new(161, "amp_efficient", "rwom.tm_amp", null, "rwom.lightning", "TM_AMP", manaCostFactor: 0.70f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(162, "amp_wild", "rwom.tm_amp", null, "rwom.lightning", "TM_AMP", cooldownFactor: 0.80f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(163, "lcloud_voltage", "rwom.tm_lightningcloud", null, "rwom.lightning", "TM_LightningCloud", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(164, "lcloud_squall", "rwom.tm_lightningcloud", null, "rwom.lightning", "TM_LightningCloud", radiusFactor: 1.25f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(165, "lcloud_wild", "rwom.tm_lightningcloud", null, "rwom.lightning", "TM_LightningCloud", damageFactor: 1.15f, manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(166, "lstorm_cataclysm", "rwom.tm_lightningstorm", null, "rwom.lightning", "TM_LightningStorm", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(167, "lstorm_tempest", "rwom.tm_lightningstorm", null, "rwom.lightning", "TM_LightningStorm", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(168, "lstorm_wild", "rwom.tm_lightningstorm", null, "rwom.lightning", "TM_LightningStorm", damageFactor: 1.15f, manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(169, "shadow_pulse", "rwom.tm_shadow", null, "rwom.arcanist", "TM_Shadow", branch: MasteryBranch.Classic),
            new(170, "shadow_veil", "rwom.tm_shadow", null, "rwom.arcanist", "TM_Shadow", branch: MasteryBranch.Tactical),
            new(171, "shadow_ley", "rwom.tm_shadow", null, "rwom.arcanist", "TM_Shadow", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(172, "teleport_anchor", "rwom.tm_teleport", null, "rwom.arcanist", "TM_Teleport", branch: MasteryBranch.Classic),
            new(173, "teleport_swift", "rwom.tm_teleport", null, "rwom.arcanist", "TM_Teleport", manaCostFactor: 0.80f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(174, "teleport_ley", "rwom.tm_teleport", null, "rwom.arcanist", "TM_Teleport", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(175, "blink_shock", "rwom.tm_blink", null, "rwom.arcanist", "TM_Blink", branch: MasteryBranch.Classic),
            new(176, "blink_phase", "rwom.tm_blink", null, "rwom.arcanist", "TM_Blink", manaCostFactor: 0.80f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(177, "blink_void", "rwom.tm_blink", null, "rwom.arcanist", "TM_Blink", manaCostFactor: 0.85f, cooldownFactor: 0.80f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(178, "summon_snatch", "rwom.tm_summon", null, "rwom.arcanist", "TM_Summon", branch: MasteryBranch.Classic),
            new(179, "summon_rapid", "rwom.tm_summon", null, "rwom.arcanist", "TM_Summon", manaCostFactor: 0.80f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(180, "summon_ley", "rwom.tm_summon", null, "rwom.arcanist", "TM_Summon", manaCostFactor: 0.80f, cooldownFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(181, "fold_expanse", "rwom.tm_foldreality", null, "rwom.arcanist", "TM_FoldReality", radiusFactor: 1.35f, branch: MasteryBranch.Classic),
            new(182, "fold_haste", "rwom.tm_foldreality", null, "rwom.arcanist", "TM_FoldReality", manaCostFactor: 0.80f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(183, "fold_ley", "rwom.tm_foldreality", null, "rwom.arcanist", "TM_FoldReality", radiusFactor: 1.15f, manaCostFactor: 0.82f, isAetherBranch: true, branch: MasteryBranch.Aether),

            // Batch 3 — Geomancer (184..207), Technomancer (208..228), Blood Mage (229..243)
            new(184, "stoneskin_bastion", "rwom.tm_stoneskin", null, "rwom.geomancer", "TM_Stoneskin", branch: MasteryBranch.Classic),
            new(185, "stoneskin_wide", "rwom.tm_stoneskin", null, "rwom.geomancer", "TM_Stoneskin", manaCostFactor: 0.85f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(186, "stoneskin_ley", "rwom.tm_stoneskin", null, "rwom.geomancer", "TM_Stoneskin", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(187, "dispel_ward_refund", "rwom.tm_dispelstoneskin", null, "rwom.geomancer", "TM_DispelStoneskin", branch: MasteryBranch.Classic),
            new(188, "dispel_ward_swift", "rwom.tm_dispelstoneskin", null, "rwom.geomancer", "TM_DispelStoneskin", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(189, "dispel_ward_ley", "rwom.tm_dispelstoneskin", null, "rwom.geomancer", "TM_DispelStoneskin", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(190, "encase_granite", "rwom.tm_encase", null, "rwom.geomancer", "TM_Encase", branch: MasteryBranch.Classic),
            new(191, "encase_swift", "rwom.tm_encase", null, "rwom.geomancer", "TM_Encase", radiusFactor: 1.20f, manaCostFactor: 0.85f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(192, "encase_wild", "rwom.tm_encase", null, "rwom.geomancer", "TM_Encase", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(193, "sprites_delve", "rwom.tm_earthsprites", null, "rwom.geomancer", "TM_EarthSprites", branch: MasteryBranch.Classic),
            new(194, "sprites_frugal", "rwom.tm_earthsprites", null, "rwom.geomancer", "TM_EarthSprites", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(195, "sprites_ley", "rwom.tm_earthsprites", null, "rwom.geomancer", "TM_EarthSprites", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(196, "dismiss_sprites_refund", "rwom.tm_dismissearthsprites", null, "rwom.geomancer", "TM_DismissEarthSprites", branch: MasteryBranch.Classic),
            new(197, "dismiss_sprites_swift", "rwom.tm_dismissearthsprites", null, "rwom.geomancer", "TM_DismissEarthSprites", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(198, "dismiss_sprites_ley", "rwom.tm_dismissearthsprites", null, "rwom.geomancer", "TM_DismissEarthSprites", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(199, "hammer_colossus", "rwom.tm_earthernhammer", null, "rwom.geomancer", "TM_EarthernHammer", damageFactor: 1.20f, branch: MasteryBranch.Classic),
            new(200, "hammer_rapid", "rwom.tm_earthernhammer", null, "rwom.geomancer", "TM_EarthernHammer", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(201, "hammer_wild", "rwom.tm_earthernhammer", null, "rwom.geomancer", "TM_EarthernHammer", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(202, "sentinel_warden", "rwom.tm_sentinel", null, "rwom.geomancer", "TM_Sentinel", branch: MasteryBranch.Classic),
            new(203, "sentinel_legion", "rwom.tm_sentinel", null, "rwom.geomancer", "TM_Sentinel", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(204, "sentinel_ley", "rwom.tm_sentinel", null, "rwom.geomancer", "TM_Sentinel", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(205, "shatter_seismic", "rwom.tm_shattersentinel", null, "rwom.geomancer", "TM_ShatterSentinel", damageFactor: 1.35f, branch: MasteryBranch.Classic),
            new(206, "shatter_swift", "rwom.tm_shattersentinel", null, "rwom.geomancer", "TM_ShatterSentinel", cooldownFactor: 0.60f, branch: MasteryBranch.Tactical),
            new(207, "shatter_wild", "rwom.tm_shattersentinel", null, "rwom.geomancer", "TM_ShatterSentinel", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(208, "technobit_barrage", "rwom.tm_technobit", null, "rwom.technomancer", "TM_TechnoBit", branch: MasteryBranch.Classic),
            new(209, "technobit_engineer", "rwom.tm_technobit", null, "rwom.technomancer", "TM_TechnoBit", branch: MasteryBranch.Tactical),
            new(210, "technobit_ley", "rwom.tm_technobit", null, "rwom.technomancer", "TM_TechnoBit", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(211, "techwpn_overclock", "rwom.tm_technoweapon", null, "rwom.technomancer", "TM_TechnoWeapon", branch: MasteryBranch.Classic),
            new(212, "techwpn_frugal", "rwom.tm_technoweapon", null, "rwom.technomancer", "TM_TechnoWeapon", manaCostFactor: 0.75f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(213, "techwpn_wild", "rwom.tm_technoweapon", null, "rwom.technomancer", "TM_TechnoWeapon", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(214, "nanostim_surge", "rwom.tm_nanostimulant", null, "rwom.technomancer", "TM_NanoStimulant", branch: MasteryBranch.Classic),
            new(215, "nanostim_clean", "rwom.tm_nanostimulant", null, "rwom.technomancer", "TM_NanoStimulant", manaCostFactor: 0.85f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(216, "nanostim_anima", "rwom.tm_nanostimulant", null, "rwom.technomancer", "TM_NanoStimulant", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(217, "techshield_heavy", "rwom.tm_technoshield", null, "rwom.technomancer", "TM_TechnoShield", branch: MasteryBranch.Classic),
            new(218, "techshield_grid", "rwom.tm_technoshield", null, "rwom.technomancer", "TM_TechnoShield", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(219, "techshield_ley", "rwom.tm_technoshield", null, "rwom.technomancer", "TM_TechnoShield", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(220, "sabotage_overload", "rwom.tm_sabotage", null, "rwom.technomancer", "TM_Sabotage", damageFactor: 1.25f, branch: MasteryBranch.Classic),
            new(221, "sabotage_emp", "rwom.tm_sabotage", null, "rwom.technomancer", "TM_Sabotage", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(222, "sabotage_void", "rwom.tm_sabotage", null, "rwom.technomancer", "TM_Sabotage", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(223, "overdrive_turbo", "rwom.tm_overdrive", null, "rwom.technomancer", "TM_Overdrive", branch: MasteryBranch.Classic),
            new(224, "overdrive_safe", "rwom.tm_overdrive", null, "rwom.technomancer", "TM_Overdrive", manaCostFactor: 0.85f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(225, "overdrive_wild", "rwom.tm_overdrive", null, "rwom.technomancer", "TM_Overdrive", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(226, "orbital_annihilation", "rwom.tm_orbitalstrike", null, "rwom.technomancer", "TM_OrbitalStrike", damageFactor: 1.35f, branch: MasteryBranch.Classic),
            new(227, "orbital_lock", "rwom.tm_orbitalstrike", null, "rwom.technomancer", "TM_OrbitalStrike", manaCostFactor: 0.85f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(228, "orbital_void", "rwom.tm_orbitalstrike", null, "rwom.technomancer", "TM_OrbitalStrike", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(229, "bloodgift_potency", "rwom.tm_bloodgift", null, "rwom.bloodmage", "TM_BloodGift", branch: MasteryBranch.Classic),
            new(230, "bloodgift_harvest", "rwom.tm_bloodgift", null, "rwom.bloodmage", "TM_BloodGift", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(231, "bloodgift_miasma", "rwom.tm_bloodgift", null, "rwom.bloodmage", "TM_BloodGift", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(232, "bfb_drain", "rwom.tm_bloodforblood", null, "rwom.bloodmage", "TM_BloodForBlood", branch: MasteryBranch.Classic),
            new(233, "bfb_tether", "rwom.tm_bloodforblood", null, "rwom.bloodmage", "TM_BloodForBlood", cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(234, "bfb_miasma", "rwom.tm_bloodforblood", null, "rwom.bloodmage", "TM_BloodForBlood", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(235, "bloodshield_thick", "rwom.tm_bloodshield", null, "rwom.bloodmage", "TM_BloodShield", branch: MasteryBranch.Classic),
            new(236, "bloodshield_mend", "rwom.tm_bloodshield", null, "rwom.bloodmage", "TM_BloodShield", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(237, "bloodshield_miasma", "rwom.tm_bloodshield", null, "rwom.bloodmage", "TM_BloodShield", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(238, "rend_hemorrhage", "rwom.tm_rend", null, "rwom.bloodmage", "TM_Rend", damageFactor: 1.35f, branch: MasteryBranch.Classic),
            new(239, "rend_spray", "rwom.tm_rend", null, "rwom.bloodmage", "TM_Rend", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(240, "rend_miasma", "rwom.tm_rend", null, "rwom.bloodmage", "TM_Rend", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(241, "bloodmoon_frenzy", "rwom.tm_bloodmoon", null, "rwom.bloodmage", "TM_BloodMoon", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(242, "bloodmoon_eclipse", "rwom.tm_bloodmoon", null, "rwom.bloodmage", "TM_BloodMoon", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(243, "bloodmoon_miasma", "rwom.tm_bloodmoon", null, "rwom.bloodmage", "TM_BloodMoon", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            // Batch 4 — Summoner (244..258), Druid (259..276), Shaman (277..312)
            new(244, "minion_brood", "rwom.tm_summonminion", null, "rwom.summoner", "TM_SummonMinion", branch: MasteryBranch.Classic),
            new(245, "minion_eternal", "rwom.tm_summonminion", null, "rwom.summoner", "TM_SummonMinion", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(246, "minion_void", "rwom.tm_summonminion", null, "rwom.summoner", "TM_SummonMinion", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(247, "dismiss_minion_reclaim", "rwom.tm_dismissminion", null, "rwom.summoner", "TM_DismissMinion", branch: MasteryBranch.Classic),
            new(248, "dismiss_minion_purge", "rwom.tm_dismissminion", null, "rwom.summoner", "TM_DismissMinion", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(249, "dismiss_minion_void", "rwom.tm_dismissminion", null, "rwom.summoner", "TM_DismissMinion", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(250, "pylon_bastion", "rwom.tm_summonpylon", null, "rwom.summoner", "TM_SummonPylon", branch: MasteryBranch.Classic),
            new(251, "pylon_swift", "rwom.tm_summonpylon", null, "rwom.summoner", "TM_SummonPylon", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(252, "pylon_void", "rwom.tm_summonpylon", null, "rwom.summoner", "TM_SummonPylon", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(253, "mine_potent", "rwom.tm_summonexplosive", null, "rwom.summoner", "TM_SummonExplosive", branch: MasteryBranch.Classic),
            new(254, "mine_long", "rwom.tm_summonexplosive", null, "rwom.summoner", "TM_SummonExplosive", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(255, "mine_void", "rwom.tm_summonexplosive", null, "rwom.summoner", "TM_SummonExplosive", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(256, "poppi_swarm", "rwom.tm_summonpoppi", null, "rwom.summoner", "TM_SummonPoppi", branch: MasteryBranch.Classic),
            new(257, "poppi_volatile", "rwom.tm_summonpoppi", null, "rwom.summoner", "TM_SummonPoppi", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(258, "poppi_wild", "rwom.tm_summonpoppi", null, "rwom.summoner", "TM_SummonPoppi", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(259, "poison_venom", "rwom.tm_poison", null, "rwom.druid", "TM_Poison", damageFactor: 1.35f, branch: MasteryBranch.Classic),
            new(260, "poison_lingering", "rwom.tm_poison", null, "rwom.druid", "TM_Poison", cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(261, "poison_miasma", "rwom.tm_poison", null, "rwom.druid", "TM_Poison", damageFactor: 1.15f, manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(262, "beguile_domination", "rwom.tm_sootheanimal", null, "rwom.druid", "TM_SootheAnimal", branch: MasteryBranch.Classic),
            new(263, "beguile_calm", "rwom.tm_sootheanimal", null, "rwom.druid", "TM_SootheAnimal", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(264, "beguile_anima", "rwom.tm_sootheanimal", null, "rwom.druid", "TM_SootheAnimal", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(265, "regen_vital", "rwom.tm_regenerate", null, "rwom.druid", "TM_Regenerate", branch: MasteryBranch.Classic),
            new(266, "regen_rapid", "rwom.tm_regenerate", null, "rwom.druid", "TM_Regenerate", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(267, "regen_anima", "rwom.tm_regenerate", null, "rwom.druid", "TM_Regenerate", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(268, "cure_panacea", "rwom.tm_curedisease", null, "rwom.druid", "TM_CureDisease", branch: MasteryBranch.Classic),
            new(269, "cure_frugal", "rwom.tm_curedisease", null, "rwom.druid", "TM_CureDisease", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(270, "cure_anima", "rwom.tm_curedisease", null, "rwom.druid", "TM_CureDisease", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(271, "regrow_bounty", "rwom.tm_regrowlimb", null, "rwom.druid", "TM_RegrowLimb", branch: MasteryBranch.Classic),
            new(272, "regrow_swift", "rwom.tm_regrowlimb", null, "rwom.druid", "TM_RegrowLimb", manaCostFactor: 0.70f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(273, "regrow_anima", "rwom.tm_regrowlimb", null, "rwom.druid", "TM_RegrowLimb", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(274, "call_stampede", "rwom.tm_callanimalsskill", null, "rwom.druid", "TM_CallAnimalsSkill", branch: MasteryBranch.Classic),
            new(275, "call_swift", "rwom.tm_callanimalsskill", null, "rwom.druid", "TM_CallAnimalsSkill", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(276, "call_anima", "rwom.tm_callanimalsskill", null, "rwom.druid", "TM_CallAnimalsSkill", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(277, "toteml_volt", "rwom.tm_summontotemlightning", null, "rwom.shaman", "TM_SummonTotemLightning", branch: MasteryBranch.Classic),
            new(278, "toteml_endure", "rwom.tm_summontotemlightning", null, "rwom.shaman", "TM_SummonTotemLightning", manaCostFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(279, "toteml_wild", "rwom.tm_summontotemlightning", null, "rwom.shaman", "TM_SummonTotemLightning", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(280, "toteme_quake", "rwom.tm_summontotemearth", null, "rwom.shaman", "TM_SummonTotemEarth", branch: MasteryBranch.Classic),
            new(281, "toteme_endure", "rwom.tm_summontotemearth", null, "rwom.shaman", "TM_SummonTotemEarth", manaCostFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(282, "toteme_wild", "rwom.tm_summontotemearth", null, "rwom.shaman", "TM_SummonTotemEarth", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(283, "totemh_bloom", "rwom.tm_summontotemhealing", null, "rwom.shaman", "TM_SummonTotemHealing", branch: MasteryBranch.Classic),
            new(284, "totemh_endure", "rwom.tm_summontotemhealing", null, "rwom.shaman", "TM_SummonTotemHealing", manaCostFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(285, "totemh_anima", "rwom.tm_summontotemhealing", null, "rwom.shaman", "TM_SummonTotemHealing", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(286, "totems_master", "rwom.tm_totems", null, "rwom.shaman", "TM_Totems", branch: MasteryBranch.Classic),
            new(287, "totems_artisan", "rwom.tm_totems", null, "rwom.shaman", "TM_Totems", branch: MasteryBranch.Tactical),
            new(288, "totems_ley", "rwom.tm_totems", null, "rwom.shaman", "TM_Totems", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(289, "enrage_fury", "rwom.tm_enrage", null, "rwom.shaman", "TM_Enrage", branch: MasteryBranch.Classic),
            new(290, "enrage_calm", "rwom.tm_enrage", null, "rwom.shaman", "TM_Enrage", cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(291, "enrage_wild", "rwom.tm_enrage", null, "rwom.shaman", "TM_Enrage", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(292, "hex_potency", "rwom.tm_hex", null, "rwom.shaman", "TM_Hex", branch: MasteryBranch.Classic),
            new(293, "hex_frugal", "rwom.tm_hex", null, "rwom.shaman", "TM_Hex", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(294, "hex_void", "rwom.tm_hex", null, "rwom.shaman", "TM_Hex", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(295, "hexpain_agony", "rwom.tm_hex_pain", null, "rwom.shaman", "TM_Hex_Pain", damageFactor: 1.40f, branch: MasteryBranch.Classic),
            new(296, "hexpain_swift", "rwom.tm_hex_pain", null, "rwom.shaman", "TM_Hex_Pain", manaCostFactor: 0.70f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(297, "hexpain_void", "rwom.tm_hex_pain", null, "rwom.shaman", "TM_Hex_Pain", damageFactor: 1.20f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(298, "hexcrit_curse", "rwom.tm_hex_criticalfail", null, "rwom.shaman", "TM_Hex_CriticalFail", branch: MasteryBranch.Classic),
            new(299, "hexcrit_swift", "rwom.tm_hex_criticalfail", null, "rwom.shaman", "TM_Hex_CriticalFail", manaCostFactor: 0.70f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(300, "hexcrit_void", "rwom.tm_hex_criticalfail", null, "rwom.shaman", "TM_Hex_CriticalFail", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(301, "hexmind_break", "rwom.tm_hex_mentalassault", null, "rwom.shaman", "TM_Hex_MentalAssault", branch: MasteryBranch.Classic),
            new(302, "hexmind_swift", "rwom.tm_hex_mentalassault", null, "rwom.shaman", "TM_Hex_MentalAssault", manaCostFactor: 0.70f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(303, "hexmind_void", "rwom.tm_hex_mentalassault", null, "rwom.shaman", "TM_Hex_MentalAssault", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(304, "wolves_alpha", "rwom.tm_spiritwolves", null, "rwom.shaman", "TM_SpiritWolves", branch: MasteryBranch.Classic),
            new(305, "wolves_endure", "rwom.tm_spiritwolves", null, "rwom.shaman", "TM_SpiritWolves", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(306, "wolves_wild", "rwom.tm_spiritwolves", null, "rwom.shaman", "TM_SpiritWolves", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(307, "guardian_bond", "rwom.tm_guardianspirit", null, "rwom.shaman", "TM_GuardianSpirit", branch: MasteryBranch.Classic),
            new(308, "guardian_swift", "rwom.tm_guardianspirit", null, "rwom.shaman", "TM_GuardianSpirit", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(309, "guardian_anima", "rwom.tm_guardianspirit", null, "rwom.shaman", "TM_GuardianSpirit", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(310, "dismiss_guard_refund", "rwom.tm_dismissguardianspirit", null, "rwom.shaman", "TM_DismissGuardianSpirit", branch: MasteryBranch.Classic),
            new(311, "dismiss_guard_swift", "rwom.tm_dismissguardianspirit", null, "rwom.shaman", "TM_DismissGuardianSpirit", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(312, "dismiss_guard_anima", "rwom.tm_dismissguardianspirit", null, "rwom.shaman", "TM_DismissGuardianSpirit", isAetherBranch: true, branch: MasteryBranch.Aether),

            // Batch 5 — Brightmage (313..339), Chronomancer (340..357), Paladin (358..372), Priest (373..384)
            new(313, "lightlance_pierce", "rwom.tm_lightlance", null, "rwom.brightmage", "TM_LightLance", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(314, "lightlance_wide", "rwom.tm_lightlance", null, "rwom.brightmage", "TM_LightLance", radiusFactor: 1.25f, cooldownFactor: 0.85f, branch: MasteryBranch.Tactical),
            new(315, "lightlance_anima", "rwom.tm_lightlance", null, "rwom.brightmage", "TM_LightLance", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(316, "lightburst_flare", "rwom.tm_lightburst", null, "rwom.brightmage", "TM_LightBurst", damageFactor: 1.25f, branch: MasteryBranch.Classic),
            new(317, "lightburst_flurry", "rwom.tm_lightburst", null, "rwom.brightmage", "TM_LightBurst", manaCostFactor: 0.85f, branch: MasteryBranch.Tactical),
            new(318, "lightburst_anima", "rwom.tm_lightburst", null, "rwom.brightmage", "TM_LightBurst", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(319, "lightskip_nimble", "rwom.tm_lightskip", null, "rwom.brightmage", "TM_LightSkip", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Classic),
            new(320, "lightskip_swift", "rwom.tm_lightskip", null, "rwom.brightmage", "TM_LightSkip", cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(321, "lightskip_ley", "rwom.tm_lightskip", null, "rwom.brightmage", "TM_LightSkip", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(322, "lightskipmass_wide", "rwom.tm_lightskipmass", null, "rwom.brightmage", "TM_LightSkipMass", radiusFactor: 1.25f, branch: MasteryBranch.Classic),
            new(323, "lightskipmass_frugal", "rwom.tm_lightskipmass", null, "rwom.brightmage", "TM_LightSkipMass", manaCostFactor: 0.75f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(324, "lightskipmass_ley", "rwom.tm_lightskipmass", null, "rwom.brightmage", "TM_LightSkipMass", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(325, "lightskipglobal_wide", "rwom.tm_lightskipglobal", null, "rwom.brightmage", "TM_LightSkipGlobal", radiusFactor: 1.25f, branch: MasteryBranch.Classic),
            new(326, "lightskipglobal_frugal", "rwom.tm_lightskipglobal", null, "rwom.brightmage", "TM_LightSkipGlobal", manaCostFactor: 0.75f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(327, "lightskipglobal_ley", "rwom.tm_lightskipglobal", null, "rwom.brightmage", "TM_LightSkipGlobal", manaCostFactor: 0.85f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(328, "refraction_prism", "rwom.tm_refraction", null, "rwom.brightmage", "TM_Refraction", branch: MasteryBranch.Classic),
            new(329, "refraction_endure", "rwom.tm_refraction", null, "rwom.brightmage", "TM_Refraction", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(330, "refraction_anima", "rwom.tm_refraction", null, "rwom.brightmage", "TM_Refraction", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(331, "sol_radiant", "rwom.tm_spiritoflight", null, "rwom.brightmage", "TM_SpiritOfLight", branch: MasteryBranch.Classic),
            new(332, "sol_frugal", "rwom.tm_spiritoflight", null, "rwom.brightmage", "TM_SpiritOfLight", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(333, "sol_anima", "rwom.tm_spiritoflight", null, "rwom.brightmage", "TM_SpiritOfLight", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(334, "sol_light_beacon", "rwom.tm_sol_createlight", null, "rwom.brightmage", "TM_SoL_CreateLight", branch: MasteryBranch.Classic),
            new(335, "sol_light_swift", "rwom.tm_sol_createlight", null, "rwom.brightmage", "TM_SoL_CreateLight", cooldownFactor: 0.60f, branch: MasteryBranch.Tactical),
            new(336, "sol_light_anima", "rwom.tm_sol_createlight", null, "rwom.brightmage", "TM_SoL_CreateLight", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(337, "sol_eq_surge", "rwom.tm_sol_equalize", null, "rwom.brightmage", "TM_SoL_Equalize", branch: MasteryBranch.Classic),
            new(338, "sol_eq_swift", "rwom.tm_sol_equalize", null, "rwom.brightmage", "TM_SoL_Equalize", cooldownFactor: 0.65f, branch: MasteryBranch.Tactical),
            new(339, "sol_eq_anima", "rwom.tm_sol_equalize", null, "rwom.brightmage", "TM_SoL_Equalize", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(340, "prediction_sharp", "rwom.tm_prediction", null, "rwom.chronomancer", "TM_Prediction", branch: MasteryBranch.Classic),
            new(341, "prediction_frugal", "rwom.tm_prediction", null, "rwom.chronomancer", "TM_Prediction", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(342, "prediction_void", "rwom.tm_prediction", null, "rwom.chronomancer", "TM_Prediction", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(343, "alterfate_certain", "rwom.tm_alterfate", null, "rwom.chronomancer", "TM_AlterFate", branch: MasteryBranch.Classic),
            new(344, "alterfate_swift", "rwom.tm_alterfate", null, "rwom.chronomancer", "TM_AlterFate", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(345, "alterfate_void", "rwom.tm_alterfate", null, "rwom.chronomancer", "TM_AlterFate", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(346, "reversetime_restore", "rwom.tm_reversetime", null, "rwom.chronomancer", "TM_ReverseTime", branch: MasteryBranch.Classic),
            new(347, "reversetime_reach", "rwom.tm_reversetime", null, "rwom.chronomancer", "TM_ReverseTime", manaCostFactor: 0.85f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(348, "reversetime_void", "rwom.tm_reversetime", null, "rwom.chronomancer", "TM_ReverseTime", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(349, "stasis_deep", "rwom.tm_chronostaticfield", null, "rwom.chronomancer", "TM_ChronostaticField", branch: MasteryBranch.Classic),
            new(350, "stasis_wide", "rwom.tm_chronostaticfield", null, "rwom.chronomancer", "TM_ChronostaticField", radiusFactor: 1.25f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(351, "stasis_void", "rwom.tm_chronostaticfield", null, "rwom.chronomancer", "TM_ChronostaticField", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(352, "timemark_endure", "rwom.tm_timemark", null, "rwom.chronomancer", "TM_TimeMark", branch: MasteryBranch.Classic),
            new(353, "timemark_swift", "rwom.tm_timemark", null, "rwom.chronomancer", "TM_TimeMark", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(354, "timemark_void", "rwom.tm_timemark", null, "rwom.chronomancer", "TM_TimeMark", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(355, "recall_ward", "rwom.tm_recall", null, "rwom.chronomancer", "TM_Recall", branch: MasteryBranch.Classic),
            new(356, "recall_sanity", "rwom.tm_recall", null, "rwom.chronomancer", "TM_Recall", branch: MasteryBranch.Tactical),
            new(357, "recall_void", "rwom.tm_recall", null, "rwom.chronomancer", "TM_Recall", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(358, "pray_ardent", "rwom.tm_p_rayofhope", null, "rwom.paladin", "TM_P_RayofHope", branch: MasteryBranch.Classic),
            new(359, "pray_frugal", "rwom.tm_p_rayofhope", null, "rwom.paladin", "TM_P_RayofHope", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(360, "pray_anima", "rwom.tm_p_rayofhope", null, "rwom.paladin", "TM_P_RayofHope", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(361, "palshield_bulwark", "rwom.tm_shield", null, "rwom.paladin", "TM_Shield", branch: MasteryBranch.Classic),
            new(362, "palshield_endure", "rwom.tm_shield", null, "rwom.paladin", "TM_Shield", cooldownFactor: 0.85f, branch: MasteryBranch.Tactical),
            new(363, "palshield_anima", "rwom.tm_shield", null, "rwom.paladin", "TM_Shield", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(364, "valiant_impact", "rwom.tm_valiantcharge", null, "rwom.paladin", "TM_ValiantCharge", damageFactor: 1.25f, branch: MasteryBranch.Classic),
            new(365, "valiant_blitz", "rwom.tm_valiantcharge", null, "rwom.paladin", "TM_ValiantCharge", radiusFactor: 1.25f, cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(366, "valiant_anima", "rwom.tm_valiantcharge", null, "rwom.paladin", "TM_ValiantCharge", damageFactor: 1.12f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(367, "overwhelm_wrath", "rwom.tm_overwhelm", null, "rwom.paladin", "TM_Overwhelm", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(368, "overwhelm_ward", "rwom.tm_overwhelm", null, "rwom.paladin", "TM_Overwhelm", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(369, "overwhelm_anima", "rwom.tm_overwhelm", null, "rwom.paladin", "TM_Overwhelm", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(370, "holywrath_smite", "rwom.tm_holywrath", null, "rwom.paladin", "TM_HolyWrath", damageFactor: 1.30f, branch: MasteryBranch.Classic),
            new(371, "holywrath_grace", "rwom.tm_holywrath", null, "rwom.paladin", "TM_HolyWrath", branch: MasteryBranch.Tactical),
            new(372, "holywrath_anima", "rwom.tm_holywrath", null, "rwom.paladin", "TM_HolyWrath", damageFactor: 1.15f, isAetherBranch: true, branch: MasteryBranch.Aether),

            new(373, "advheal_potency", "rwom.tm_advancedheal", null, "rwom.priest", "TM_AdvancedHeal", branch: MasteryBranch.Classic),
            new(374, "advheal_triage", "rwom.tm_advancedheal", null, "rwom.priest", "TM_AdvancedHeal", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(375, "advheal_anima", "rwom.tm_advancedheal", null, "rwom.priest", "TM_AdvancedHeal", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(376, "healcircle_bloom", "rwom.tm_healingcircle", null, "rwom.priest", "TM_HealingCircle", branch: MasteryBranch.Classic),
            new(377, "healcircle_endure", "rwom.tm_healingcircle", null, "rwom.priest", "TM_HealingCircle", cooldownFactor: 0.85f, branch: MasteryBranch.Tactical),
            new(378, "healcircle_anima", "rwom.tm_healingcircle", null, "rwom.priest", "TM_HealingCircle", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(379, "bestow_vigour", "rwom.tm_bestowmight", null, "rwom.priest", "TM_BestowMight", branch: MasteryBranch.Classic),
            new(380, "bestow_swift", "rwom.tm_bestowmight", null, "rwom.priest", "TM_BestowMight", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(381, "bestow_anima", "rwom.tm_bestowmight", null, "rwom.priest", "TM_BestowMight", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(382, "resurrect_pure", "rwom.tm_resurrection", null, "rwom.priest", "TM_Resurrection", branch: MasteryBranch.Classic),
            new(383, "resurrect_swift", "rwom.tm_resurrection", null, "rwom.priest", "TM_Resurrection", cooldownFactor: 0.80f, branch: MasteryBranch.Tactical),
            new(384, "resurrect_anima", "rwom.tm_resurrection", null, "rwom.priest", "TM_Resurrection", isAetherBranch: true, branch: MasteryBranch.Aether),

            // Batch 6 — Bard (385..396), Enchanter (397..423), Shadow/Might (424..429), DemonKin (430..453),
            // Possessed (457..477), Golemancer (478..516), Empath (517..537), Elementals (538..543), Chaos (544..546), Weather (547..564)
            new(385, "bardtr_vigor", "rwom.tm_bardtraining", null, "rwom.bard", "TM_BardTraining", manaCostFactor: 0.80f, branch: MasteryBranch.Classic),
            new(386, "bardtr_tempo", "rwom.tm_bardtraining", null, "rwom.bard", "TM_BardTraining", cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(387, "bardtr_anima", "rwom.tm_bardtraining", null, "rwom.bard", "TM_BardTraining", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(388, "entertain_jubilant", "rwom.tm_entertain", null, "rwom.bard", "TM_Entertain", branch: MasteryBranch.Classic),
            new(389, "entertain_frugal", "rwom.tm_entertain", null, "rwom.bard", "TM_Entertain", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(390, "entertain_anima", "rwom.tm_entertain", null, "rwom.bard", "TM_Entertain", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(391, "lullaby_deep", "rwom.tm_lullaby", null, "rwom.bard", "TM_Lullaby", branch: MasteryBranch.Classic),
            new(392, "lullaby_soft", "rwom.tm_lullaby", null, "rwom.bard", "TM_Lullaby", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(393, "lullaby_anima", "rwom.tm_lullaby", null, "rwom.bard", "TM_Lullaby", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(394, "battlehymn_fervor", "rwom.tm_battlehymn", null, "rwom.bard", "TM_BattleHymn", branch: MasteryBranch.Classic),
            new(395, "battlehymn_frugal", "rwom.tm_battlehymn", null, "rwom.bard", "TM_BattleHymn", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(396, "battlehymn_anima", "rwom.tm_battlehymn", null, "rwom.bard", "TM_BattleHymn", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(397, "enchbody_fortify", "rwom.tm_enchantedbody", null, "rwom.enchanter", "TM_EnchantedBody", branch: MasteryBranch.Classic),
            new(398, "enchbody_swift", "rwom.tm_enchantedbody", null, "rwom.enchanter", "TM_EnchantedBody", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(399, "enchbody_ley", "rwom.tm_enchantedbody", null, "rwom.enchanter", "TM_EnchantedBody", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(400, "enchaura_radiant", "rwom.tm_enchantedaura", null, "rwom.enchanter", "TM_EnchantedAura", branch: MasteryBranch.Classic),
            new(401, "enchaura_swift", "rwom.tm_enchantedaura", null, "rwom.enchanter", "TM_EnchantedAura", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(402, "enchaura_ley", "rwom.tm_enchantedaura", null, "rwom.enchanter", "TM_EnchantedAura", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(403, "transmute_bounty", "rwom.tm_transmutate", null, "rwom.enchanter", "TM_Transmutate", branch: MasteryBranch.Classic),
            new(404, "transmute_swift", "rwom.tm_transmutate", null, "rwom.enchanter", "TM_Transmutate", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(405, "transmute_void", "rwom.tm_transmutate", null, "rwom.enchanter", "TM_Transmutate", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(406, "enchstone_craft", "rwom.tm_enchanterstone", null, "rwom.enchanter", "TM_EnchanterStone", manaCostFactor: 0.80f, branch: MasteryBranch.Classic),
            new(407, "enchstone_swift", "rwom.tm_enchanterstone", null, "rwom.enchanter", "TM_EnchanterStone", cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(408, "enchstone_ley", "rwom.tm_enchanterstone", null, "rwom.enchanter", "TM_EnchanterStone", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(409, "disstone_refund", "rwom.tm_dismissenchanterstones", null, "rwom.enchanter", "TM_DismissEnchanterStones", branch: MasteryBranch.Classic),
            new(410, "disstone_swift", "rwom.tm_dismissenchanterstones", null, "rwom.enchanter", "TM_DismissEnchanterStones", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(411, "disstone_ley", "rwom.tm_dismissenchanterstones", null, "rwom.enchanter", "TM_DismissEnchanterStones", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(412, "enchwpn_keen", "rwom.tm_enchantweapon", null, "rwom.enchanter", "TM_EnchantWeapon", branch: MasteryBranch.Classic),
            new(413, "enchwpn_frugal", "rwom.tm_enchantweapon", null, "rwom.enchanter", "TM_EnchantWeapon", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(414, "enchwpn_ley", "rwom.tm_enchantweapon", null, "rwom.enchanter", "TM_EnchantWeapon", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(415, "diswpn_refund", "rwom.tm_dispelenchantweapon", null, "rwom.enchanter", "TM_DispelEnchantWeapon", branch: MasteryBranch.Classic),
            new(416, "diswpn_swift", "rwom.tm_dispelenchantweapon", null, "rwom.enchanter", "TM_DispelEnchantWeapon", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(417, "diswpn_ley", "rwom.tm_dispelenchantweapon", null, "rwom.enchanter", "TM_DispelEnchantWeapon", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(418, "shape_endure", "rwom.tm_shapeshift", null, "rwom.enchanter", "TM_Shapeshift", branch: MasteryBranch.Classic),
            new(419, "shape_swift", "rwom.tm_shapeshift", null, "rwom.enchanter", "TM_Shapeshift", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(420, "shape_wild", "rwom.tm_shapeshift", null, "rwom.enchanter", "TM_Shapeshift", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(421, "shapedw_feral", "rwom.tm_shapeshiftdw", null, "rwom.enchanter", "TM_ShapeshiftDW", branch: MasteryBranch.Classic),
            new(422, "shapedw_swift", "rwom.tm_shapeshiftdw", null, "rwom.enchanter", "TM_ShapeshiftDW", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(423, "shapedw_wild", "rwom.tm_shapeshiftdw", null, "rwom.enchanter", "TM_ShapeshiftDW", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(424, "nightshade_venom", "rwom.tm_nightshade", null, "rwom.shadowwalker", "TM_Nightshade", damageFactor: 1.25f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(425, "nightshade_light", "rwom.tm_nightshade", null, "rwom.shadowwalker", "TM_Nightshade", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(426, "nightshade_miasma", "rwom.tm_nightshade", null, "rwom.shadowwalker", "TM_Nightshade", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(427, "veil_endure", "rwom.tm_veilofshadows", null, "rwom.shadowwalker", "TM_VeilOfShadows", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(428, "veil_wide", "rwom.tm_veilofshadows", null, "rwom.shadowwalker", "TM_VeilOfShadows", radiusFactor: 1.30f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(429, "veil_void", "rwom.tm_veilofshadows", null, "rwom.shadowwalker", "TM_VeilOfShadows", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(430, "soulbond_deep", "rwom.tm_soulbond", null, null, "TM_SoulBond", isUniversal: true, branch: MasteryBranch.Classic),
            new(431, "soulbond_frugal", "rwom.tm_soulbond", null, null, "TM_SoulBond", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(432, "soulbond_void", "rwom.tm_soulbond", null, null, "TM_SoulBond", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(433, "shadowcall_swift", "rwom.tm_shadowcall", null, null, "TM_ShadowCall", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Classic),
            new(434, "shadowcall_ward", "rwom.tm_shadowcall", null, null, "TM_ShadowCall", cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(435, "shadowcall_void", "rwom.tm_shadowcall", null, null, "TM_ShadowCall", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(436, "shadowstep_swift", "rwom.tm_shadowstep", null, null, "TM_ShadowStep", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Classic),
            new(437, "shadowstep_ward", "rwom.tm_shadowstep", null, null, "TM_ShadowStep", cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(438, "shadowstep_void", "rwom.tm_shadowstep", null, null, "TM_ShadowStep", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(439, "dominate_crush", "rwom.tm_dominate", null, null, "TM_Dominate", isUniversal: true, branch: MasteryBranch.Classic),
            new(440, "dominate_swift", "rwom.tm_dominate", null, null, "TM_Dominate", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(441, "dominate_void", "rwom.tm_dominate", null, null, "TM_Dominate", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(442, "repulsion_force", "rwom.tm_repulsion", null, null, "TM_Repulsion", damageFactor: 1.25f, isUniversal: true, branch: MasteryBranch.Classic),
            new(443, "repulsion_swift", "rwom.tm_repulsion", null, null, "TM_Repulsion", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(444, "repulsion_void", "rwom.tm_repulsion", null, null, "TM_Repulsion", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(445, "scorn_bulwark", "rwom.tm_scorn", null, null, "TM_Scorn", damageFactor: 1.25f, isUniversal: true, branch: MasteryBranch.Classic),
            new(446, "scorn_wide", "rwom.tm_scorn", null, null, "TM_Scorn", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(447, "scorn_void", "rwom.tm_scorn", null, null, "TM_Scorn", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(448, "psyshock_surge", "rwom.tm_psychicshock", null, null, "TM_PsychicShock", damageFactor: 1.30f, isUniversal: true, branch: MasteryBranch.Classic),
            new(449, "psyshock_wide", "rwom.tm_psychicshock", null, null, "TM_PsychicShock", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(450, "psyshock_void", "rwom.tm_psychicshock", null, null, "TM_PsychicShock", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(451, "summondemon_frugal", "rwom.tm_summondemon", null, null, "TM_SummonDemon", manaCostFactor: 0.75f, branch: MasteryBranch.Classic),
            new(452, "summondemon_swift", "rwom.tm_summondemon", null, null, "TM_SummonDemon", cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(453, "summondemon_void", "rwom.tm_summondemon", null, null, "TM_SummonDemon", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(454, "spposs_deep", "rwom.tm_spiritpossession", null, null, "TM_SpiritPossession", manaCostFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Classic),
            new(455, "spposs_swift", "rwom.tm_spiritpossession", null, null, "TM_SpiritPossession", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(456, "spposs_void", "rwom.tm_spiritpossession", null, null, "TM_SpiritPossession", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(457, "spdrain_frugal", "rwom.tm_spiritdrain", null, null, "TM_SpiritDrain", manaCostFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Classic),
            new(458, "spdrain_swift", "rwom.tm_spiritdrain", null, null, "TM_SpiritDrain", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(459, "spdrain_miasma", "rwom.tm_spiritdrain", null, null, "TM_SpiritDrain", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(460, "distort_potency", "rwom.tm_distortspirit", null, null, "TM_DistortSpirit", isUniversal: true, branch: MasteryBranch.Classic),
            new(461, "distort_wide", "rwom.tm_distortspirit", null, null, "TM_DistortSpirit", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(462, "distort_void", "rwom.tm_distortspirit", null, null, "TM_DistortSpirit", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(463, "spanimal_endure", "rwom.tm_summonspiritanimalmass", null, null, "TM_SummonSpiritAnimalMass", isUniversal: true, branch: MasteryBranch.Classic),
            new(464, "spanimal_swift", "rwom.tm_summonspiritanimalmass", null, null, "TM_SummonSpiritAnimalMass", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(465, "spanimal_anima", "rwom.tm_summonspiritanimalmass", null, null, "TM_SummonSpiritAnimalMass", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(466, "sprally_pack", "rwom.tm_spiritrally", null, null, "TM_SpiritRally", isUniversal: true, branch: MasteryBranch.Classic),
            new(467, "sprally_wide", "rwom.tm_spiritrally", null, null, "TM_SpiritRally", radiusFactor: 1.30f, cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(468, "sprally_miasma", "rwom.tm_spiritrally", null, null, "TM_SpiritRally", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(469, "spstorm_fury", "rwom.tm_spiritstorm", null, null, "TM_SpiritStorm", damageFactor: 1.30f, isUniversal: true, branch: MasteryBranch.Classic),
            new(470, "spstorm_endure", "rwom.tm_spiritstorm", null, null, "TM_SpiritStorm", cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(471, "spstorm_void", "rwom.tm_spiritstorm", null, null, "TM_SpiritStorm", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(472, "ctrlstorm_swift", "rwom.tm_controlspiritstorm", null, null, "TM_ControlSpiritStorm", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Classic),
            new(473, "ctrlstorm_frugal", "rwom.tm_controlspiritstorm", null, null, "TM_ControlSpiritStorm", manaCostFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(474, "ctrlstorm_void", "rwom.tm_controlspiritstorm", null, null, "TM_ControlSpiritStorm", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(475, "golemancy_frugal", "rwom.tm_golemancy", null, "rwom.golemancer", "TM_Golemancy", manaCostFactor: 0.75f, branch: MasteryBranch.Classic),
            new(476, "golemancy_swift", "rwom.tm_golemancy", null, "rwom.golemancer", "TM_Golemancy", cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(477, "golemancy_ley", "rwom.tm_golemancy", null, "rwom.golemancer", "TM_Golemancy", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(478, "runecarve_frugal", "rwom.tm_runecarving", null, "rwom.golemancer", "TM_RuneCarving", manaCostFactor: 0.75f, branch: MasteryBranch.Classic),
            new(479, "runecarve_swift", "rwom.tm_runecarving", null, "rwom.golemancer", "TM_RuneCarving", cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(480, "runecarve_ley", "rwom.tm_runecarving", null, "rwom.golemancer", "TM_RuneCarving", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(481, "branding_frugal", "rwom.tm_branding", null, "rwom.golemancer", "TM_Branding", manaCostFactor: 0.75f, branch: MasteryBranch.Classic),
            new(482, "branding_swift", "rwom.tm_branding", null, "rwom.golemancer", "TM_Branding", cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(483, "branding_ley", "rwom.tm_branding", null, "rwom.golemancer", "TM_Branding", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(484, "bsiphon_potency", "rwom.tm_siphonbrand", null, "rwom.golemancer", "TM_SiphonBrand", branch: MasteryBranch.Classic),
            new(485, "bsiphon_frugal", "rwom.tm_siphonbrand", null, "rwom.golemancer", "TM_SiphonBrand", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(486, "bsiphon_ley", "rwom.tm_siphonbrand", null, "rwom.golemancer", "TM_SiphonBrand", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(487, "bfitness_potency", "rwom.tm_fitnessbrand", null, "rwom.golemancer", "TM_FitnessBrand", branch: MasteryBranch.Classic),
            new(488, "bfitness_frugal", "rwom.tm_fitnessbrand", null, "rwom.golemancer", "TM_FitnessBrand", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(489, "bfitness_ley", "rwom.tm_fitnessbrand", null, "rwom.golemancer", "TM_FitnessBrand", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(490, "bemotion_potency", "rwom.tm_emotionbrand", null, "rwom.golemancer", "TM_EmotionBrand", branch: MasteryBranch.Classic),
            new(491, "bemotion_frugal", "rwom.tm_emotionbrand", null, "rwom.golemancer", "TM_EmotionBrand", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(492, "bemotion_ley", "rwom.tm_emotionbrand", null, "rwom.golemancer", "TM_EmotionBrand", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(493, "bvital_potency", "rwom.tm_vitalitybrand", null, "rwom.golemancer", "TM_VitalityBrand", branch: MasteryBranch.Classic),
            new(494, "bvital_frugal", "rwom.tm_vitalitybrand", null, "rwom.golemancer", "TM_VitalityBrand", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(495, "bvital_ley", "rwom.tm_vitalitybrand", null, "rwom.golemancer", "TM_VitalityBrand", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(496, "bprot_potency", "rwom.tm_protectionbrand", null, "rwom.golemancer", "TM_ProtectionBrand", branch: MasteryBranch.Classic),
            new(497, "bprot_frugal", "rwom.tm_protectionbrand", null, "rwom.golemancer", "TM_ProtectionBrand", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(498, "bprot_ley", "rwom.tm_protectionbrand", null, "rwom.golemancer", "TM_ProtectionBrand", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(499, "baware_potency", "rwom.tm_awarenessbrand", null, "rwom.golemancer", "TM_AwarenessBrand", branch: MasteryBranch.Classic),
            new(500, "baware_frugal", "rwom.tm_awarenessbrand", null, "rwom.golemancer", "TM_AwarenessBrand", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(501, "baware_ley", "rwom.tm_awarenessbrand", null, "rwom.golemancer", "TM_AwarenessBrand", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(502, "disbrand_refund", "rwom.tm_dispelbranding", null, "rwom.golemancer", "TM_DispelBranding", branch: MasteryBranch.Classic),
            new(503, "disbrand_swift", "rwom.tm_dispelbranding", null, "rwom.golemancer", "TM_DispelBranding", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(504, "disbrand_ley", "rwom.tm_dispelbranding", null, "rwom.golemancer", "TM_DispelBranding", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(505, "sigsurge_frugal", "rwom.tm_sigilsurge", null, "rwom.golemancer", "TM_SigilSurge", manaCostFactor: 0.75f, branch: MasteryBranch.Classic),
            new(506, "sigsurge_swift", "rwom.tm_sigilsurge", null, "rwom.golemancer", "TM_SigilSurge", cooldownFactor: 0.65f, branch: MasteryBranch.Tactical),
            new(507, "sigsurge_ley", "rwom.tm_sigilsurge", null, "rwom.golemancer", "TM_SigilSurge", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(508, "sigdrain_frugal", "rwom.tm_sigildrain", null, "rwom.golemancer", "TM_SigilDrain", manaCostFactor: 0.75f, branch: MasteryBranch.Classic),
            new(509, "sigdrain_swift", "rwom.tm_sigildrain", null, "rwom.golemancer", "TM_SigilDrain", cooldownFactor: 0.65f, branch: MasteryBranch.Tactical),
            new(510, "sigdrain_ley", "rwom.tm_sigildrain", null, "rwom.golemancer", "TM_SigilDrain", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(511, "diswall_refund", "rwom.tm_dispellivingwall", null, "rwom.golemancer", "TM_DispelLivingWall", branch: MasteryBranch.Classic),
            new(512, "diswall_swift", "rwom.tm_dispellivingwall", null, "rwom.golemancer", "TM_DispelLivingWall", cooldownFactor: 0.50f, branch: MasteryBranch.Tactical),
            new(513, "diswall_ley", "rwom.tm_dispellivingwall", null, "rwom.golemancer", "TM_DispelLivingWall", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(514, "empathy_calm", "rwom.tm_empathy", null, null, "TM_Empathy", manaCostFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Classic),
            new(515, "empathy_swift", "rwom.tm_empathy", null, null, "TM_Empathy", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(516, "empathy_anima", "rwom.tm_empathy", null, null, "TM_Empathy", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(517, "mindkill_dread", "rwom.tm_mindkiller", null, null, "TM_MindKiller", isUniversal: true, branch: MasteryBranch.Classic),
            new(518, "mindkill_wide", "rwom.tm_mindkiller", null, null, "TM_MindKiller", radiusFactor: 1.25f, cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(519, "mindkill_void", "rwom.tm_mindkiller", null, null, "TM_MindKiller", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(520, "suppaura_calm", "rwom.tm_suppressiveaura", null, null, "TM_SuppressiveAura", manaCostFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Classic),
            new(521, "suppaura_swift", "rwom.tm_suppressiveaura", null, null, "TM_SuppressiveAura", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(522, "suppaura_void", "rwom.tm_suppressiveaura", null, null, "TM_SuppressiveAura", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(523, "harvestp_frugal", "rwom.tm_harvestpassion", null, null, "TM_HarvestPassion", manaCostFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Classic),
            new(524, "harvestp_swift", "rwom.tm_harvestpassion", null, null, "TM_HarvestPassion", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(525, "harvestp_anima", "rwom.tm_harvestpassion", null, null, "TM_HarvestPassion", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(526, "incitep_frugal", "rwom.tm_incitepassion", null, null, "TM_IncitePassion", manaCostFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Classic),
            new(527, "incitep_swift", "rwom.tm_incitepassion", null, null, "TM_IncitePassion", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(528, "incitep_anima", "rwom.tm_incitepassion", null, null, "TM_IncitePassion", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(529, "symbiosis_bond", "rwom.tm_symbiosis", null, null, "TM_Symbiosis", isUniversal: true, branch: MasteryBranch.Classic),
            new(530, "symbiosis_swift", "rwom.tm_symbiosis", null, null, "TM_Symbiosis", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(531, "symbiosis_anima", "rwom.tm_symbiosis", null, null, "TM_Symbiosis", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(532, "fadeemo_gentle", "rwom.tm_fadeemotions", null, null, "TM_FadeEmotions", isUniversal: true, branch: MasteryBranch.Classic),
            new(533, "fadeemo_swift", "rwom.tm_fadeemotions", null, null, "TM_FadeEmotions", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(534, "fadeemo_void", "rwom.tm_fadeemotions", null, null, "TM_FadeEmotions", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(535, "elemice_razor", "rwom.tm_elemental_icebolt", null, null, "TM_Elemental_Icebolt", damageFactor: 1.25f, isUniversal: true, branch: MasteryBranch.Classic),
            new(536, "elemice_rapid", "rwom.tm_elemental_icebolt", null, null, "TM_Elemental_Icebolt", cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(537, "elemice_void", "rwom.tm_elemental_icebolt", null, null, "TM_Elemental_Icebolt", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(538, "elemfire_searing", "rwom.tm_elemental_firebolt", null, null, "TM_Elemental_Firebolt", damageFactor: 1.25f, isUniversal: true, branch: MasteryBranch.Classic),
            new(539, "elemfire_rapid", "rwom.tm_elemental_firebolt", null, null, "TM_Elemental_Firebolt", cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(540, "elemfire_wild", "rwom.tm_elemental_firebolt", null, null, "TM_Elemental_Firebolt", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(541, "chaos_surge", "rwom.tm_chaostradition", null, "rwom.chaos", "TM_ChaosTradition", branch: MasteryBranch.Classic),
            new(542, "chaos_swift", "rwom.tm_chaostradition", null, "rwom.chaos", "TM_ChaosTradition", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(543, "chaos_wild", "rwom.tm_chaostradition", null, "rwom.chaos", "TM_ChaosTradition", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(544, "wclear_tailwind", "rwom.tm_weatherclearskies", null, WeatherMageProgression.Id, "TM_WeatherClearSkies", branch: MasteryBranch.Classic),
            new(545, "wclear_swift", "rwom.tm_weatherclearskies", null, WeatherMageProgression.Id, "TM_WeatherClearSkies", manaCostFactor: 0.75f, cooldownFactor: 0.70f, branch: MasteryBranch.Tactical),
            new(546, "wclear_anima", "rwom.tm_weatherclearskies", null, WeatherMageProgression.Id, "TM_WeatherClearSkies", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(547, "wwarm_endure", "rwom.tm_weatherwarmfront", null, WeatherMageProgression.Id, "TM_WeatherWarmFront", branch: MasteryBranch.Classic),
            new(548, "wwarm_swift", "rwom.tm_weatherwarmfront", null, WeatherMageProgression.Id, "TM_WeatherWarmFront", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(549, "wwarm_wild", "rwom.tm_weatherwarmfront", null, WeatherMageProgression.Id, "TM_WeatherWarmFront", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(550, "wcool_endure", "rwom.tm_weathercoolfront", null, WeatherMageProgression.Id, "TM_WeatherCoolFront", branch: MasteryBranch.Classic),
            new(551, "wcool_swift", "rwom.tm_weathercoolfront", null, WeatherMageProgression.Id, "TM_WeatherCoolFront", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(552, "wcool_void", "rwom.tm_weathercoolfront", null, WeatherMageProgression.Id, "TM_WeatherCoolFront", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(553, "wfallout_purge", "rwom.tm_weatherdispersefallout", null, WeatherMageProgression.Id, "TM_WeatherDisperseFallout", branch: MasteryBranch.Classic),
            new(554, "wfallout_swift", "rwom.tm_weatherdispersefallout", null, WeatherMageProgression.Id, "TM_WeatherDisperseFallout", manaCostFactor: 0.75f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(555, "wfallout_anima", "rwom.tm_weatherdispersefallout", null, WeatherMageProgression.Id, "TM_WeatherDisperseFallout", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(556, "waurora_endure", "rwom.tm_weatheraurora", null, WeatherMageProgression.Id, "TM_WeatherAurora", branch: MasteryBranch.Classic),
            new(557, "waurora_swift", "rwom.tm_weatheraurora", null, WeatherMageProgression.Id, "TM_WeatherAurora", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(558, "waurora_anima", "rwom.tm_weatheraurora", null, WeatherMageProgression.Id, "TM_WeatherAurora", isAetherBranch: true, branch: MasteryBranch.Aether),

            new(559, "wsovereign_endure", "rwom.tm_weathersovereignsky", null, WeatherMageProgression.Id, "TM_WeatherSovereignSky", branch: MasteryBranch.Classic),
            new(560, "wsovereign_swift", "rwom.tm_weathersovereignsky", null, WeatherMageProgression.Id, "TM_WeatherSovereignSky", manaCostFactor: 0.80f, cooldownFactor: 0.75f, branch: MasteryBranch.Tactical),
            new(561, "wsovereign_anima", "rwom.tm_weathersovereignsky", null, WeatherMageProgression.Id, "TM_WeatherSovereignSky", isAetherBranch: true, branch: MasteryBranch.Aether),

            // Batch 7 — Might classes: Apothecary (562..585), Bladedancer (586..597), Commander (598..624),
            // DeathKnight (625..636), Faceless (637..651), FieldMedic (652..663), Gladiator (664..681),
            // Monk (682..702), Psionic (703..720), Ranger (721..738), Sniper (739..759), SuperSoldier (760..792),
            // Wanderer (793..798), Wayfarer (799..804)
            new(562, "herbalist_yield", "rwom.tm_herbalist", null, "rwom.apothecary", "TM_Herbalist", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(563, "herbalist_brisk", "rwom.tm_herbalist", null, "rwom.apothecary", "TM_Herbalist", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(564, "herbalist_anima", "rwom.tm_herbalist", null, "rwom.apothecary", "TM_Herbalist", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(565, "poisonflask_linger", "rwom.tm_poisonflask", null, "rwom.apothecary", "TM_PoisonFlask", damageFactor: 1.25f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(566, "poisonflask_wide", "rwom.tm_poisonflask", null, "rwom.apothecary", "TM_PoisonFlask", radiusFactor: 1.25f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(567, "poisonflask_miasma", "rwom.tm_poisonflask", null, "rwom.apothecary", "TM_PoisonFlask", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(568, "elixir_potent", "rwom.tm_elixir", null, "rwom.apothecary", "TM_Elixir", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(569, "elixir_brisk", "rwom.tm_elixir", null, "rwom.apothecary", "TM_Elixir", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(570, "elixir_anima", "rwom.tm_elixir", null, "rwom.apothecary", "TM_Elixir", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(571, "fireflask_wide", "rwom.tm_firesuppressionflask", null, "rwom.apothecary", "TM_FireSuppressionFlask", radiusFactor: 1.25f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(572, "fireflask_quick", "rwom.tm_firesuppressionflask", null, "rwom.apothecary", "TM_FireSuppressionFlask", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(573, "fireflask_anima", "rwom.tm_firesuppressionflask", null, "rwom.apothecary", "TM_FireSuppressionFlask", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(574, "clarity_lucid", "rwom.tm_herbalclarity", "SkillOf_HerbalClarity", "rwom.apothecary", "TM_HerbalClarity", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(575, "clarity_brisk", "rwom.tm_herbalclarity", "SkillOf_HerbalClarity", "rwom.apothecary", "TM_HerbalClarity", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(576, "clarity_ley", "rwom.tm_herbalclarity", "SkillOf_HerbalClarity", "rwom.apothecary", "TM_HerbalClarity", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(577, "bliss_serene", "rwom.tm_herbalbliss", "SkillOf_HerbalBliss", "rwom.apothecary", "TM_HerbalBliss", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(578, "bliss_brisk", "rwom.tm_herbalbliss", "SkillOf_HerbalBliss", "rwom.apothecary", "TM_HerbalBliss", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(579, "bliss_anima", "rwom.tm_herbalbliss", "SkillOf_HerbalBliss", "rwom.apothecary", "TM_HerbalBliss", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(580, "antitoxin_pure", "rwom.tm_apothecaryantitoxin", null, "rwom.apothecary", "TM_ApothecaryAntitoxin", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(581, "antitoxin_swift", "rwom.tm_apothecaryantitoxin", null, "rwom.apothecary", "TM_ApothecaryAntitoxin", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(582, "antitoxin_anima", "rwom.tm_apothecaryantitoxin", null, "rwom.apothecary", "TM_ApothecaryAntitoxin", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(583, "goldenhr_triage", "rwom.tm_apothecarygoldenhour", null, "rwom.apothecary", "TM_ApothecaryGoldenHour", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(584, "goldenhr_swift", "rwom.tm_apothecarygoldenhour", null, "rwom.apothecary", "TM_ApothecaryGoldenHour", cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(585, "goldenhr_anima", "rwom.tm_apothecarygoldenhour", null, "rwom.apothecary", "TM_ApothecaryGoldenHour", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(586, "bladefocus_edge", "rwom.tm_bladefocus", null, "rwom.bladedancer", "TM_BladeFocus", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(587, "bladefocus_swift", "rwom.tm_bladefocus", null, "rwom.bladedancer", "TM_BladeFocus", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(588, "bladefocus_gale", "rwom.tm_bladefocus", null, "rwom.bladedancer", "TM_BladeFocus", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(589, "bladeart_vigor", "rwom.tm_bladeart", null, "rwom.bladedancer", "TM_BladeArt", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(590, "bladeart_swift", "rwom.tm_bladeart", null, "rwom.bladedancer", "TM_BladeArt", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(591, "bladeart_gale", "rwom.tm_bladeart", null, "rwom.bladedancer", "TM_BladeArt", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(592, "seismic_rend", "rwom.tm_seismicslash", null, "rwom.bladedancer", "TM_SeismicSlash", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(593, "seismic_swift", "rwom.tm_seismicslash", null, "rwom.bladedancer", "TM_SeismicSlash", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(594, "seismic_gale", "rwom.tm_seismicslash", null, "rwom.bladedancer", "TM_SeismicSlash", damageFactor: 1.15f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(595, "phasestk_crit", "rwom.tm_phasestrike", null, "rwom.bladedancer", "TM_PhaseStrike", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(596, "phasestk_swift", "rwom.tm_phasestrike", null, "rwom.bladedancer", "TM_PhaseStrike", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(597, "phasestk_void", "rwom.tm_phasestrike", null, "rwom.bladedancer", "TM_PhaseStrike", damageFactor: 1.12f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(598, "prov_aura_firm", "rwom.tm_provisioneraura", null, "rwom.commander", "TM_ProvisionerAura", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(599, "prov_aura_swift", "rwom.tm_provisioneraura", null, "rwom.commander", "TM_ProvisionerAura", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(600, "prov_aura_anima", "rwom.tm_provisioneraura", null, "rwom.commander", "TM_ProvisionerAura", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(601, "task_aura_drive", "rwom.tm_taskmasteraura", null, "rwom.commander", "TM_TaskMasterAura", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(602, "task_aura_swift", "rwom.tm_taskmasteraura", null, "rwom.commander", "TM_TaskMasterAura", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(603, "task_aura_ley", "rwom.tm_taskmasteraura", null, "rwom.commander", "TM_TaskMasterAura", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(604, "cmd_aura_resolve", "rwom.tm_commanderaura", null, "rwom.commander", "TM_CommanderAura", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(605, "cmd_aura_swift", "rwom.tm_commanderaura", null, "rwom.commander", "TM_CommanderAura", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(606, "cmd_aura_anima", "rwom.tm_commanderaura", null, "rwom.commander", "TM_CommanderAura", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(607, "moveout_surge", "rwom.tm_moveout", null, "rwom.commander", "TM_MoveOut", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(608, "moveout_crisp", "rwom.tm_moveout", null, "rwom.commander", "TM_MoveOut", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(609, "moveout_gale", "rwom.tm_moveout", null, "rwom.commander", "TM_MoveOut", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(610, "htl_bulwark", "rwom.tm_holdtheline", null, "rwom.commander", "TM_HoldTheLine", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(611, "htl_crisp", "rwom.tm_holdtheline", null, "rwom.commander", "TM_HoldTheLine", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(612, "htl_ley", "rwom.tm_holdtheline", null, "rwom.commander", "TM_HoldTheLine", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(613, "workcrew_drive", "rwom.tm_commanderworkcrew", null, "rwom.commander", "TM_CommanderWorkCrew", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(614, "workcrew_crisp", "rwom.tm_commanderworkcrew", null, "rwom.commander", "TM_CommanderWorkCrew", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(615, "workcrew_ley", "rwom.tm_commanderworkcrew", null, "rwom.commander", "TM_CommanderWorkCrew", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(616, "rally_aegis", "rwom.tm_commanderrally", null, "rwom.commander", "TM_CommanderRally", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(617, "rally_crisp", "rwom.tm_commanderrally", null, "rwom.commander", "TM_CommanderRally", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(618, "rally_ley", "rwom.tm_commanderrally", null, "rwom.commander", "TM_CommanderRally", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(619, "opevac_shield", "rwom.tm_commanderoperationevac", null, "rwom.commander", "TM_CommanderOperationEvac", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(620, "opevac_swift", "rwom.tm_commanderoperationevac", null, "rwom.commander", "TM_CommanderOperationEvac", staminaCostFactor: 0.85f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(621, "opevac_ley", "rwom.tm_commanderoperationevac", null, "rwom.commander", "TM_CommanderOperationEvac", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(622, "opaid_long", "rwom.tm_commanderoperationaid", null, "rwom.commander", "TM_CommanderOperationAid", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(623, "opaid_swift", "rwom.tm_commanderoperationaid", null, "rwom.commander", "TM_CommanderOperationAid", staminaCostFactor: 0.85f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(624, "opaid_anima", "rwom.tm_commanderoperationaid", null, "rwom.commander", "TM_CommanderOperationAid", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(625, "shroud_malice", "rwom.tm_shroud", null, "rwom.deathknight", "TM_Shroud", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(626, "shroud_swift", "rwom.tm_shroud", null, "rwom.deathknight", "TM_Shroud", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(627, "shroud_miasma", "rwom.tm_shroud", null, "rwom.deathknight", "TM_Shroud", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(628, "spite_venom", "rwom.tm_spite", null, "rwom.deathknight", "TM_Spite", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(629, "spite_swift", "rwom.tm_spite", null, "rwom.deathknight", "TM_Spite", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(630, "spite_miasma", "rwom.tm_spite", null, "rwom.deathknight", "TM_Spite", damageFactor: 1.15f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(631, "lifesteal_siphon", "rwom.tm_lifesteal", null, "rwom.deathknight", "TM_LifeSteal", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(632, "lifesteal_swift", "rwom.tm_lifesteal", null, "rwom.deathknight", "TM_LifeSteal", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(633, "lifesteal_miasma", "rwom.tm_lifesteal", null, "rwom.deathknight", "TM_LifeSteal", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(634, "graveblade_rend", "rwom.tm_graveblade", null, "rwom.deathknight", "TM_GraveBlade", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(635, "graveblade_endure", "rwom.tm_graveblade", null, "rwom.deathknight", "TM_GraveBlade", staminaCostFactor: 0.80f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(636, "graveblade_miasma", "rwom.tm_graveblade", null, "rwom.deathknight", "TM_GraveBlade", damageFactor: 1.12f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(637, "disguise_deep", "rwom.tm_disguise", null, "rwom.faceless", "TM_Disguise", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(638, "disguise_swift", "rwom.tm_disguise", null, "rwom.faceless", "TM_Disguise", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(639, "disguise_void", "rwom.tm_disguise", null, "rwom.faceless", "TM_Disguise", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(640, "mimic_recall", "rwom.tm_mimic", null, "rwom.faceless", "TM_Mimic", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(641, "mimic_swift", "rwom.tm_mimic", null, "rwom.faceless", "TM_Mimic", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(642, "mimic_void", "rwom.tm_mimic", null, "rwom.faceless", "TM_Mimic", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(643, "transpose_guard", "rwom.tm_transpose", null, "rwom.faceless", "TM_Transpose", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(644, "transpose_swift", "rwom.tm_transpose", null, "rwom.faceless", "TM_Transpose", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(645, "transpose_void", "rwom.tm_transpose", null, "rwom.faceless", "TM_Transpose", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(646, "possess_long", "rwom.tm_possess", null, "rwom.faceless", "TM_Possess", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(647, "possess_swift", "rwom.tm_possess", null, "rwom.faceless", "TM_Possess", staminaCostFactor: 0.80f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(648, "possess_void", "rwom.tm_possess", null, "rwom.faceless", "TM_Possess", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(649, "faceecho_sharp", "rwom.tm_facelessecho", null, "rwom.faceless", "TM_FacelessEcho", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(650, "faceecho_swift", "rwom.tm_facelessecho", null, "rwom.faceless", "TM_FacelessEcho", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(651, "faceecho_void", "rwom.tm_facelessecho", null, "rwom.faceless", "TM_FacelessEcho", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(652, "medsup_yield", "rwom.tm_medicalsupply", null, "rwom.fieldmedic", "TM_MedicalSupply", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(653, "medsup_swift", "rwom.tm_medicalsupply", null, "rwom.fieldmedic", "TM_MedicalSupply", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(654, "medsup_anima", "rwom.tm_medicalsupply", null, "rwom.fieldmedic", "TM_MedicalSupply", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(655, "emerg_surge", "rwom.tm_emergency", null, "rwom.fieldmedic", "TM_Emergency", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(656, "emerg_swift", "rwom.tm_emergency", null, "rwom.fieldmedic", "TM_Emergency", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(657, "emerg_anima", "rwom.tm_emergency", null, "rwom.fieldmedic", "TM_Emergency", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(658, "medigel_potent", "rwom.tm_medigel", null, "rwom.fieldmedic", "TM_Medigel", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(659, "medigel_swift", "rwom.tm_medigel", null, "rwom.fieldmedic", "TM_Medigel", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(660, "medigel_anima", "rwom.tm_medigel", null, "rwom.fieldmedic", "TM_Medigel", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(661, "combatdrug_dose", "rwom.tm_combatdrugs", null, "rwom.fieldmedic", "TM_CombatDrugs", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(662, "combatdrug_extra", "rwom.tm_combatdrugs", null, "rwom.fieldmedic", "TM_CombatDrugs", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(663, "combatdrug_anima", "rwom.tm_combatdrugs", null, "rwom.fieldmedic", "TM_CombatDrugs", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(664, "sprint_surge", "rwom.tm_sprint", "SkillOf_Sprint", "rwom.gladiator", "TM_Sprint", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(665, "sprint_swift", "rwom.tm_sprint", "SkillOf_Sprint", "rwom.gladiator", "TM_Sprint", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(666, "sprint_gale", "rwom.tm_sprint", "SkillOf_Sprint", "rwom.gladiator", "TM_Sprint", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(667, "fortitude_iron", "rwom.tm_fortitude", null, "rwom.gladiator", "TM_Fortitude", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(668, "fortitude_swift", "rwom.tm_fortitude", null, "rwom.gladiator", "TM_Fortitude", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(669, "fortitude_ley", "rwom.tm_fortitude", null, "rwom.gladiator", "TM_Fortitude", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(670, "grapple_slam", "rwom.tm_grapple", null, "rwom.gladiator", "TM_Grapple", damageFactor: 1.50f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(671, "grapple_swift", "rwom.tm_grapple", null, "rwom.gladiator", "TM_Grapple", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(672, "grapple_void", "rwom.tm_grapple", null, "rwom.gladiator", "TM_Grapple", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(673, "cleave_brutal", "rwom.tm_cleave", null, "rwom.gladiator", "TM_Cleave", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(674, "cleave_swift", "rwom.tm_cleave", null, "rwom.gladiator", "TM_Cleave", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(675, "cleave_gale", "rwom.tm_cleave", null, "rwom.gladiator", "TM_Cleave", damageFactor: 1.12f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(676, "gladman_drive", "rwom.tm_gladiatormaneuver", null, "rwom.gladiator", "TM_GladiatorManeuver", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(677, "gladman_swift", "rwom.tm_gladiatormaneuver", null, "rwom.gladiator", "TM_GladiatorManeuver", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(678, "gladman_gale", "rwom.tm_gladiatormaneuver", null, "rwom.gladiator", "TM_GladiatorManeuver", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(679, "gladsweep_heavy", "rwom.tm_gladiatorsweep", null, "rwom.gladiator", "TM_GladiatorSweep", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(680, "gladsweep_swift", "rwom.tm_gladiatorsweep", null, "rwom.gladiator", "TM_GladiatorSweep", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(681, "gladsweep_gale", "rwom.tm_gladiatorsweep", null, "rwom.gladiator", "TM_GladiatorSweep", damageFactor: 1.15f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(682, "chi_focus", "rwom.tm_chi", null, "rwom.monk", "TM_Chi", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(683, "chi_swift", "rwom.tm_chi", null, "rwom.monk", "TM_Chi", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(684, "chi_anima", "rwom.tm_chi", null, "rwom.monk", "TM_Chi", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(685, "chiburst_burn", "rwom.tm_chiburst", null, "rwom.monk", "TM_ChiBurst", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(686, "chiburst_wide", "rwom.tm_chiburst", null, "rwom.monk", "TM_ChiBurst", radiusFactor: 1.25f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(687, "chiburst_void", "rwom.tm_chiburst", null, "rwom.monk", "TM_ChiBurst", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(688, "mob_temper", "rwom.tm_mindoverbody", null, "rwom.monk", "TM_MindOverBody", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(689, "mob_swift", "rwom.tm_mindoverbody", null, "rwom.monk", "TM_MindOverBody", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(690, "mob_anima", "rwom.tm_mindoverbody", null, "rwom.monk", "TM_MindOverBody", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(691, "tiger_feral", "rwom.tm_tigerstrike", null, "rwom.monk", "TM_TigerStrike", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(692, "tiger_flurry", "rwom.tm_tigerstrike", null, "rwom.monk", "TM_TigerStrike", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(693, "tiger_gale", "rwom.tm_tigerstrike", null, "rwom.monk", "TM_TigerStrike", damageFactor: 1.12f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(694, "thunderstk_arc", "rwom.tm_thunderstrike", null, "rwom.monk", "TM_ThunderStrike", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(695, "thunderstk_swift", "rwom.tm_thunderstrike", null, "rwom.monk", "TM_ThunderStrike", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(696, "thunderstk_wild", "rwom.tm_thunderstrike", null, "rwom.monk", "TM_ThunderStrike", damageFactor: 1.15f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(697, "palmseal_strike", "rwom.tm_monkpalmseal", null, "rwom.monk", "TM_MonkPalmSeal", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(698, "palmseal_swift", "rwom.tm_monkpalmseal", null, "rwom.monk", "TM_MonkPalmSeal", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(699, "palmseal_void", "rwom.tm_monkpalmseal", null, "rwom.monk", "TM_MonkPalmSeal", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(700, "meridian_surge", "rwom.tm_monksilentmeridian", null, "rwom.monk", "TM_MonkSilentMeridian", damageFactor: 1.35f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(701, "meridian_swift", "rwom.tm_monksilentmeridian", null, "rwom.monk", "TM_MonkSilentMeridian", cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(702, "meridian_void", "rwom.tm_monksilentmeridian", null, "rwom.monk", "TM_MonkSilentMeridian", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(703, "psiaug_focus", "rwom.tm_psionicaugmentation", null, "rwom.psionic", "TM_PsionicAugmentation", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(704, "psiaug_swift", "rwom.tm_psionicaugmentation", null, "rwom.psionic", "TM_PsionicAugmentation", cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(705, "psiaug_void", "rwom.tm_psionicaugmentation", null, "rwom.psionic", "TM_PsionicAugmentation", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(706, "psibar_solid", "rwom.tm_psionicbarrier", null, "rwom.psionic", "TM_PsionicBarrier", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(707, "psibar_swift", "rwom.tm_psionicbarrier", null, "rwom.psionic", "TM_PsionicBarrier", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(708, "psibar_void", "rwom.tm_psionicbarrier", null, "rwom.psionic", "TM_PsionicBarrier", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(709, "psibarp_solid", "rwom.tm_psionicbarrier_projected", null, "rwom.psionic", "TM_PsionicBarrier_Projected", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(710, "psibarp_swift", "rwom.tm_psionicbarrier_projected", null, "rwom.psionic", "TM_PsionicBarrier_Projected", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(711, "psibarp_void", "rwom.tm_psionicbarrier_projected", null, "rwom.psionic", "TM_PsionicBarrier_Projected", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(712, "psidash_impact", "rwom.tm_psionicdash", null, "rwom.psionic", "TM_PsionicDash", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(713, "psidash_swift", "rwom.tm_psionicdash", null, "rwom.psionic", "TM_PsionicDash", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(714, "psidash_void", "rwom.tm_psionicdash", null, "rwom.psionic", "TM_PsionicDash", damageFactor: 1.12f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(715, "psistorm_surge", "rwom.tm_psionicstorm", null, "rwom.psionic", "TM_PsionicStorm", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(716, "psistorm_swift", "rwom.tm_psionicstorm", null, "rwom.psionic", "TM_PsionicStorm", staminaCostFactor: 0.80f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(717, "psistorm_void", "rwom.tm_psionicstorm", null, "rwom.psionic", "TM_PsionicStorm", damageFactor: 1.15f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(718, "crucible_crush", "rwom.tm_psionickineticcrucible", null, "rwom.psionic", "TM_PsionicKineticCrucible", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(719, "crucible_ward", "rwom.tm_psionickineticcrucible", null, "rwom.psionic", "TM_PsionicKineticCrucible", cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(720, "crucible_void", "rwom.tm_psionickineticcrucible", null, "rwom.psionic", "TM_PsionicKineticCrucible", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(721, "rangertr_keen", "rwom.tm_rangertraining", null, "rwom.ranger", "TM_RangerTraining", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(722, "rangertr_swift", "rwom.tm_rangertraining", null, "rwom.ranger", "TM_RangerTraining", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(723, "rangertr_gale", "rwom.tm_rangertraining", null, "rwom.ranger", "TM_RangerTraining", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(724, "bowtr_draw", "rwom.tm_bowtraining", null, "rwom.ranger", "TM_BowTraining", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(725, "bowtr_swift", "rwom.tm_bowtraining", null, "rwom.ranger", "TM_BowTraining", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(726, "bowtr_gale", "rwom.tm_bowtraining", null, "rwom.ranger", "TM_BowTraining", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(727, "ptrap_potent", "rwom.tm_poisontrap", null, "rwom.ranger", "TM_PoisonTrap", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(728, "ptrap_swift", "rwom.tm_poisontrap", null, "rwom.ranger", "TM_PoisonTrap", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(729, "ptrap_miasma", "rwom.tm_poisontrap", null, "rwom.ranger", "TM_PoisonTrap", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(730, "afriend_bond", "rwom.tm_animalfriend", null, "rwom.ranger", "TM_AnimalFriend", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(731, "afriend_swift", "rwom.tm_animalfriend", null, "rwom.ranger", "TM_AnimalFriend", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(732, "afriend_anima", "rwom.tm_animalfriend", null, "rwom.ranger", "TM_AnimalFriend", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(733, "rbreak_heavy", "rwom.tm_rangerbreakthrough", null, "rwom.ranger", "TM_RangerBreakthrough", damageFactor: 1.25f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(734, "rbreak_swift", "rwom.tm_rangerbreakthrough", null, "rwom.ranger", "TM_RangerBreakthrough", cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(735, "rbreak_gale", "rwom.tm_rangerbreakthrough", null, "rwom.ranger", "TM_RangerBreakthrough", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(736, "safetrail_long", "rwom.tm_rangersafetrail", null, "rwom.ranger", "TM_RangerSafeTrail", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(737, "safetrail_swift", "rwom.tm_rangersafetrail", null, "rwom.ranger", "TM_RangerSafeTrail", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(738, "safetrail_gale", "rwom.tm_rangersafetrail", null, "rwom.ranger", "TM_RangerSafeTrail", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(739, "sniperfocus_aim", "rwom.tm_sniperfocus", null, "rwom.sniper", "TM_SniperFocus", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(740, "sniperfocus_swift", "rwom.tm_sniperfocus", null, "rwom.sniper", "TM_SniperFocus", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(741, "sniperfocus_ley", "rwom.tm_sniperfocus", null, "rwom.sniper", "TM_SniperFocus", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(742, "disshot_shock", "rwom.tm_disablingshot", null, "rwom.sniper", "TM_DisablingShot", damageFactor: 1.40f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(743, "disshot_swift", "rwom.tm_disablingshot", null, "rwom.sniper", "TM_DisablingShot", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(744, "disshot_void", "rwom.tm_disablingshot", null, "rwom.sniper", "TM_DisablingShot", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(745, "antiarmor_pierce", "rwom.tm_antiarmor", null, "rwom.sniper", "TM_AntiArmor", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(746, "antiarmor_swift", "rwom.tm_antiarmor", null, "rwom.sniper", "TM_AntiArmor", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(747, "antiarmor_ley", "rwom.tm_antiarmor", null, "rwom.sniper", "TM_AntiArmor", damageFactor: 1.15f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(748, "sslc_endure", "rwom.tm_shadowslayer", null, "rwom.sniper", "TM_ShadowSlayer", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(749, "sslc_swift", "rwom.tm_shadowslayer", null, "rwom.sniper", "TM_ShadowSlayer", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(750, "sslc_void", "rwom.tm_shadowslayer", null, "rwom.sniper", "TM_ShadowSlayer", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(751, "frac_deep", "rwom.tm_sniperarmorfracture", null, "rwom.sniper", "TM_SniperArmorFracture", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(752, "frac_swift", "rwom.tm_sniperarmorfracture", null, "rwom.sniper", "TM_SniperArmorFracture", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(753, "frac_ley", "rwom.tm_sniperarmorfracture", null, "rwom.sniper", "TM_SniperArmorFracture", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(754, "aimed_heavy", "rwom.tm_sniperaimedshot", null, "rwom.sniper", "TM_SniperAimedShot", damageFactor: 1.25f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(755, "aimed_swift", "rwom.tm_sniperaimedshot", null, "rwom.sniper", "TM_SniperAimedShot", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(756, "aimed_ley", "rwom.tm_sniperaimedshot", null, "rwom.sniper", "TM_SniperAimedShot", damageFactor: 1.12f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(757, "open_lethal", "rwom.tm_snipersingleopening", null, "rwom.sniper", "TM_SniperSingleOpening", damageFactor: 1.25f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(758, "open_swift", "rwom.tm_snipersingleopening", null, "rwom.sniper", "TM_SniperSingleOpening", cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(759, "open_ley", "rwom.tm_snipersingleopening", null, "rwom.sniper", "TM_SniperSingleOpening", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(760, "pistolsp_snap", "rwom.tm_pistolspec", null, "rwom.supersoldier", "TM_PistolSpec", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(761, "pistolsp_swift", "rwom.tm_pistolspec", null, "rwom.supersoldier", "TM_PistolSpec", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(762, "pistolsp_ley", "rwom.tm_pistolspec", null, "rwom.supersoldier", "TM_PistolSpec", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(763, "pwhip_bruise", "rwom.tm_pistolwhip", null, "rwom.supersoldier", "TM_PistolWhip", damageFactor: 1.35f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(764, "pwhip_swift", "rwom.tm_pistolwhip", null, "rwom.supersoldier", "TM_PistolWhip", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(765, "pwhip_void", "rwom.tm_pistolwhip", null, "rwom.supersoldier", "TM_PistolWhip", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(766, "riflesp_steady", "rwom.tm_riflespec", null, "rwom.supersoldier", "TM_RifleSpec", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(767, "riflesp_swift", "rwom.tm_riflespec", null, "rwom.supersoldier", "TM_RifleSpec", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(768, "riflesp_ley", "rwom.tm_riflespec", null, "rwom.supersoldier", "TM_RifleSpec", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(769, "mk203_blast", "rwom.tm_mk203gl", null, "rwom.supersoldier", "TM_Mk203GL", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(770, "mk203_swift", "rwom.tm_mk203gl", null, "rwom.supersoldier", "TM_Mk203GL", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(771, "mk203_wild", "rwom.tm_mk203gl", null, "rwom.supersoldier", "TM_Mk203GL", damageFactor: 1.12f, domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(772, "shotgunsp_choke", "rwom.tm_shotgunspec", null, "rwom.supersoldier", "TM_ShotgunSpec", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(773, "shotgunsp_swift", "rwom.tm_shotgunspec", null, "rwom.supersoldier", "TM_ShotgunSpec", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(774, "shotgunsp_ley", "rwom.tm_shotgunspec", null, "rwom.supersoldier", "TM_ShotgunSpec", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(775, "buckshot_dense", "rwom.tm_buckshot", null, "rwom.supersoldier", "TM_Buckshot", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(776, "buckshot_swift", "rwom.tm_buckshot", null, "rwom.supersoldier", "TM_Buckshot", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(777, "buckshot_wild", "rwom.tm_buckshot", null, "rwom.supersoldier", "TM_Buckshot", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(778, "breach_heavy", "rwom.tm_breachingcharge", null, "rwom.supersoldier", "TM_BreachingCharge", damageFactor: 1.35f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(779, "breach_swift", "rwom.tm_breachingcharge", null, "rwom.supersoldier", "TM_BreachingCharge", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(780, "breach_wild", "rwom.tm_breachingcharge", null, "rwom.supersoldier", "TM_BreachingCharge", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(781, "cqc_brutal", "rwom.tm_cqc", null, "rwom.supersoldier", "TM_CQC", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(782, "cqc_swift", "rwom.tm_cqc", null, "rwom.supersoldier", "TM_CQC", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(783, "cqc_void", "rwom.tm_cqc", null, "rwom.supersoldier", "TM_CQC", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(784, "firstaid_deep", "rwom.tm_firstaid", null, "rwom.supersoldier", "TM_FirstAid", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(785, "firstaid_swift", "rwom.tm_firstaid", null, "rwom.supersoldier", "TM_FirstAid", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(786, "firstaid_anima", "rwom.tm_firstaid", null, "rwom.supersoldier", "TM_FirstAid", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(787, "mortar_salvo", "rwom.tm_60mmmortar", null, "rwom.supersoldier", "TM_60mmMortar", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(788, "mortar_swift", "rwom.tm_60mmmortar", null, "rwom.supersoldier", "TM_60mmMortar", cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(789, "mortar_wild", "rwom.tm_60mmmortar", null, "rwom.supersoldier", "TM_60mmMortar", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(790, "fdress_sterile", "rwom.tm_supersoldierfielddressing", null, "rwom.supersoldier", "TM_SuperSoldierFieldDressing", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(791, "fdress_swift", "rwom.tm_supersoldierfielddressing", null, "rwom.supersoldier", "TM_SuperSoldierFieldDressing", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(792, "fdress_anima", "rwom.tm_supersoldierfielddressing", null, "rwom.supersoldier", "TM_SuperSoldierFieldDressing", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(793, "wcraft_savvy", "rwom.tm_wanderercraft", null, "rwom.wanderer", "TM_WandererCraft", manaCostFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Classic),
            new(794, "wcraft_swift", "rwom.tm_wanderercraft", null, "rwom.wanderer", "TM_WandererCraft", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(795, "wcraft_ley", "rwom.tm_wanderercraft", null, "rwom.wanderer", "TM_WandererCraft", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(796, "cantrip_potent", "rwom.tm_cantrips", null, "rwom.wanderer", "TM_Cantrips", manaCostFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Classic),
            new(797, "cantrip_swift", "rwom.tm_cantrips", null, "rwom.wanderer", "TM_Cantrips", cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(798, "cantrip_ley", "rwom.tm_cantrips", null, "rwom.wanderer", "TM_Cantrips", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(799, "wfcraft_grit", "rwom.tm_wayfarercraft", null, "rwom.wayfarer", "TM_WayfarerCraft", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(800, "wfcraft_swift", "rwom.tm_wayfarercraft", null, "rwom.wayfarer", "TM_WayfarerCraft", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(801, "wfcraft_gale", "rwom.tm_wayfarercraft", null, "rwom.wayfarer", "TM_WayfarerCraft", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(802, "ftrain_drill", "rwom.tm_fieldtraining", null, "rwom.wayfarer", "TM_FieldTraining", staminaCostFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(803, "ftrain_swift", "rwom.tm_fieldtraining", null, "rwom.wayfarer", "TM_FieldTraining", cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(804, "ftrain_gale", "rwom.tm_fieldtraining", null, "rwom.wayfarer", "TM_FieldTraining", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            // Batch 8: Artifacts, Blade Career, StandaloneWithSkills, Sustained, Brands, Standalone & Dismiss (805..990)
            new(805, "convict_surge", "rwom.tm_artifact_conviction", null, null, "TM_Artifact_Conviction", isUniversal: true, branch: MasteryBranch.Classic),
            new(806, "convict_swift", "rwom.tm_artifact_conviction", null, null, "TM_Artifact_Conviction", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(807, "convict_anima", "rwom.tm_artifact_conviction", null, null, "TM_Artifact_Conviction", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(808, "wfury_deep", "rwom.tm_weapon_wintersfury", null, null, "TM_Weapon_WintersFury", isUniversal: true, branch: MasteryBranch.Classic),
            new(809, "wfury_swift", "rwom.tm_weapon_wintersfury", null, null, "TM_Weapon_WintersFury", cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(810, "wfury_ley", "rwom.tm_weapon_wintersfury", null, null, "TM_Weapon_WintersFury", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(811, "bpass_keen", "rwom.tm_bladepassage", null, null, "TM_BladePassage", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(812, "bpass_swift", "rwom.tm_bladepassage", null, null, "TM_BladePassage", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(813, "bpass_gale", "rwom.tm_bladepassage", null, null, "TM_BladePassage", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(814, "b7s_keen", "rwom.tm_bladesevensteps", null, null, "TM_BladeSevenSteps", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(815, "b7s_swift", "rwom.tm_bladesevensteps", null, null, "TM_BladeSevenSteps", staminaCostFactor: 0.85f, cooldownFactor: 0.80f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(816, "b7s_gale", "rwom.tm_bladesevensteps", null, null, "TM_BladeSevenSteps", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(817, "expl_nova", "rwom.tm_explosion", null, null, "TM_Explosion", damageFactor: 1.25f, isUniversal: true, branch: MasteryBranch.Classic),
            new(818, "expl_swift", "rwom.tm_explosion", null, null, "TM_Explosion", cooldownFactor: 0.80f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(819, "expl_wild", "rwom.tm_explosion", null, null, "TM_Explosion", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(820, "taunt_loud", "rwom.tm_taunt", null, null, "TM_Taunt", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(821, "taunt_swift", "rwom.tm_taunt", null, null, "TM_Taunt", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(822, "taunt_void", "rwom.tm_taunt", null, null, "TM_Taunt", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(823, "shieldo_bastion", "rwom.tm_shieldother", null, null, "TM_ShieldOther", isUniversal: true, branch: MasteryBranch.Classic),
            new(824, "shieldo_swift", "rwom.tm_shieldother", null, null, "TM_ShieldOther", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(825, "shieldo_anima", "rwom.tm_shieldother", null, null, "TM_ShieldOther", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(826, "grepair_frugal", "rwom.tm_gearrepair", null, null, "TM_GearRepair", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(827, "grepair_swift", "rwom.tm_gearrepair", null, null, "TM_GearRepair", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(828, "grepair_anima", "rwom.tm_gearrepair", null, null, "TM_GearRepair", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(829, "inheal_frugal", "rwom.tm_innerhealing", null, null, "TM_InnerHealing", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(830, "inheal_swift", "rwom.tm_innerhealing", null, null, "TM_InnerHealing", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(831, "inheal_anima", "rwom.tm_innerhealing", null, null, "TM_InnerHealing", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(832, "hblow_frugal", "rwom.tm_heavyblow", null, null, "TM_HeavyBlow", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(833, "hblow_swift", "rwom.tm_heavyblow", null, null, "TM_HeavyBlow", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(834, "hblow_gale", "rwom.tm_heavyblow", null, null, "TM_HeavyBlow", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(835, "sback_frugal", "rwom.tm_strongback", null, null, "TM_StrongBack", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(836, "sback_swift", "rwom.tm_strongback", null, null, "TM_StrongBack", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(837, "sback_ley", "rwom.tm_strongback", null, null, "TM_StrongBack", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(838, "tskin_frugal", "rwom.tm_thickskin", null, null, "TM_ThickSkin", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(839, "tskin_swift", "rwom.tm_thickskin", null, null, "TM_ThickSkin", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(840, "tskin_void", "rwom.tm_thickskin", null, null, "TM_ThickSkin", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(841, "ffocus_frugal", "rwom.tm_fightersfocus", null, null, "TM_FightersFocus", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(842, "ffocus_swift", "rwom.tm_fightersfocus", null, null, "TM_FightersFocus", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(843, "ffocus_void", "rwom.tm_fightersfocus", null, null, "TM_FightersFocus", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(844, "bfury_frugal", "rwom.tm_burningfury", null, null, "TM_BurningFury", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(845, "bfury_swift", "rwom.tm_burningfury", null, null, "TM_BurningFury", cooldownFactor: 0.60f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(846, "bfury_wild", "rwom.tm_burningfury", null, null, "TM_BurningFury", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(847, "mbrand_frugal", "rwom.tm_meleebrand", null, "rwom.golemancer", "TM_MeleeBrand", isUniversal: true, branch: MasteryBranch.Classic),
            new(848, "mbrand_swift", "rwom.tm_meleebrand", null, "rwom.golemancer", "TM_MeleeBrand", manaCostFactor: 0.80f, cooldownFactor: 0.60f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(849, "mbrand_ley", "rwom.tm_meleebrand", null, "rwom.golemancer", "TM_MeleeBrand", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(850, "abrand_frugal", "rwom.tm_arcanebrand", null, "rwom.golemancer", "TM_ArcaneBrand", isUniversal: true, branch: MasteryBranch.Classic),
            new(851, "abrand_swift", "rwom.tm_arcanebrand", null, "rwom.golemancer", "TM_ArcaneBrand", manaCostFactor: 0.80f, cooldownFactor: 0.60f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(852, "abrand_ley", "rwom.tm_arcanebrand", null, "rwom.golemancer", "TM_ArcaneBrand", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(853, "heater_def", "rwom.tm_heater", null, null, "TM_Heater", isUniversal: true, branch: MasteryBranch.Classic),
            new(854, "heater_swift", "rwom.tm_heater", null, null, "TM_Heater", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(855, "heater_wild", "rwom.tm_heater", null, null, "TM_Heater", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(856, "disheat_refund", "rwom.tm_dismissheater", null, null, "TM_DismissHeater", isUniversal: true, branch: MasteryBranch.Classic),
            new(857, "disheat_swift", "rwom.tm_dismissheater", null, null, "TM_DismissHeater", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(858, "disheat_wild", "rwom.tm_dismissheater", null, null, "TM_DismissHeater", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(859, "cooler_def", "rwom.tm_cooler", null, null, "TM_Cooler", isUniversal: true, branch: MasteryBranch.Classic),
            new(860, "cooler_swift", "rwom.tm_cooler", null, null, "TM_Cooler", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(861, "cooler_anima", "rwom.tm_cooler", null, null, "TM_Cooler", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(862, "discool_refund", "rwom.tm_dismisscooler", null, null, "TM_DismissCooler", isUniversal: true, branch: MasteryBranch.Classic),
            new(863, "discool_swift", "rwom.tm_dismisscooler", null, null, "TM_DismissCooler", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(864, "discool_anima", "rwom.tm_dismisscooler", null, null, "TM_DismissCooler", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(865, "abreeze_strong", "rwom.tm_aetherbreeze", null, null, "TM_AetherBreeze", isUniversal: true, branch: MasteryBranch.Classic),
            new(866, "abreeze_swift", "rwom.tm_aetherbreeze", null, null, "TM_AetherBreeze", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(867, "abreeze_ley", "rwom.tm_aetherbreeze", null, null, "TM_AetherBreeze", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(868, "disbreeze_refund", "rwom.tm_dismissaetherbreeze", null, null, "TM_DismissAetherBreeze", isUniversal: true, branch: MasteryBranch.Classic),
            new(869, "disbreeze_swift", "rwom.tm_dismissaetherbreeze", null, null, "TM_DismissAetherBreeze", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(870, "disbreeze_ley", "rwom.tm_dismissaetherbreeze", null, null, "TM_DismissAetherBreeze", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(871, "pnode_surge", "rwom.tm_powernode", null, null, "TM_PowerNode", isUniversal: true, branch: MasteryBranch.Classic),
            new(872, "pnode_swift", "rwom.tm_powernode", null, null, "TM_PowerNode", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(873, "pnode_wild", "rwom.tm_powernode", null, null, "TM_PowerNode", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(874, "disnode_refund", "rwom.tm_dismisspowernode", null, null, "TM_DismissPowerNode", isUniversal: true, branch: MasteryBranch.Classic),
            new(875, "disnode_swift", "rwom.tm_dismisspowernode", null, null, "TM_DismissPowerNode", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(876, "disnode_wild", "rwom.tm_dismisspowernode", null, null, "TM_DismissPowerNode", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(877, "sunlight_wide", "rwom.tm_sunlight", null, null, "TM_Sunlight", isUniversal: true, branch: MasteryBranch.Classic),
            new(878, "sunlight_swift", "rwom.tm_sunlight", null, null, "TM_Sunlight", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(879, "sunlight_anima", "rwom.tm_sunlight", null, null, "TM_Sunlight", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(880, "dissun_refund", "rwom.tm_dismisssunlight", null, null, "TM_DismissSunlight", isUniversal: true, branch: MasteryBranch.Classic),
            new(881, "dissun_swift", "rwom.tm_dismisssunlight", null, null, "TM_DismissSunlight", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(882, "dissun_anima", "rwom.tm_dismisssunlight", null, null, "TM_DismissSunlight", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(883, "dryg_wide", "rwom.tm_dryground", null, null, "TM_DryGround", isUniversal: true, branch: MasteryBranch.Classic),
            new(884, "dryg_swift", "rwom.tm_dryground", null, null, "TM_DryGround", manaCostFactor: 0.75f, cooldownFactor: 0.65f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(885, "dryg_wild", "rwom.tm_dryground", null, null, "TM_DryGround", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(886, "wetg_wide", "rwom.tm_wetground", null, null, "TM_WetGround", isUniversal: true, branch: MasteryBranch.Classic),
            new(887, "wetg_swift", "rwom.tm_wetground", null, null, "TM_WetGround", manaCostFactor: 0.75f, cooldownFactor: 0.65f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(888, "wetg_anima", "rwom.tm_wetground", null, null, "TM_WetGround", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(889, "chbat_surge", "rwom.tm_chargebattery", null, null, "TM_ChargeBattery", isUniversal: true, branch: MasteryBranch.Classic),
            new(890, "chbat_swift", "rwom.tm_chargebattery", null, null, "TM_ChargeBattery", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(891, "chbat_wild", "rwom.tm_chargebattery", null, null, "TM_ChargeBattery", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(892, "smoke_wide", "rwom.tm_smokecloud", null, null, "TM_SmokeCloud", isUniversal: true, branch: MasteryBranch.Classic),
            new(893, "smoke_swift", "rwom.tm_smokecloud", null, null, "TM_SmokeCloud", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(894, "smoke_void", "rwom.tm_smokecloud", null, null, "TM_SmokeCloud", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(895, "ext_wide", "rwom.tm_extinguish", null, null, "TM_Extinguish", isUniversal: true, branch: MasteryBranch.Classic),
            new(896, "ext_swift", "rwom.tm_extinguish", null, null, "TM_Extinguish", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(897, "ext_anima", "rwom.tm_extinguish", null, null, "TM_Extinguish", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(898, "emp_surge", "rwom.tm_emp", null, null, "TM_EMP", isUniversal: true, branch: MasteryBranch.Classic),
            new(899, "emp_swift", "rwom.tm_emp", null, null, "TM_EMP", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(900, "emp_wild", "rwom.tm_emp", null, null, "TM_EMP", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(901, "xmana_generous", "rwom.tm_transfermana", null, null, "TM_TransferMana", isUniversal: true, branch: MasteryBranch.Classic),
            new(902, "xmana_swift", "rwom.tm_transfermana", null, null, "TM_TransferMana", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(903, "xmana_ley", "rwom.tm_transfermana", null, null, "TM_TransferMana", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(904, "smana_deep", "rwom.tm_siphonmana", null, null, "TM_SiphonMana", isUniversal: true, branch: MasteryBranch.Classic),
            new(905, "smana_swift", "rwom.tm_siphonmana", null, null, "TM_SiphonMana", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(906, "smana_void", "rwom.tm_siphonmana", null, null, "TM_SiphonMana", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(907, "mshield_frugal", "rwom.tm_manashield", null, null, "TM_ManaShield", isUniversal: true, branch: MasteryBranch.Classic),
            new(908, "mshield_swift", "rwom.tm_manashield", null, null, "TM_ManaShield", cooldownFactor: 0.60f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(909, "mshield_anima", "rwom.tm_manashield", null, null, "TM_ManaShield", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(910, "abarrier_fort", "rwom.tm_arcanebarrier", null, null, "TM_ArcaneBarrier", isUniversal: true, branch: MasteryBranch.Classic),
            new(911, "abarrier_swift", "rwom.tm_arcanebarrier", null, null, "TM_ArcaneBarrier", cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(912, "abarrier_ley", "rwom.tm_arcanebarrier", null, null, "TM_ArcaneBarrier", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(913, "flight_frugal", "rwom.tm_flight", null, null, "TM_Flight", isUniversal: true, branch: MasteryBranch.Classic),
            new(914, "flight_swift", "rwom.tm_flight", null, null, "TM_Flight", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(915, "flight_wild", "rwom.tm_flight", null, null, "TM_Flight", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(916, "flands_wide", "rwom.tm_fertilelands", null, null, "TM_FertileLands", isUniversal: true, branch: MasteryBranch.Classic),
            new(917, "flands_swift", "rwom.tm_fertilelands", null, null, "TM_FertileLands", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(918, "flands_anima", "rwom.tm_fertilelands", null, null, "TM_FertileLands", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(919, "disflands_refund", "rwom.tm_dismissfertilelands", null, null, "TM_DismissFertileLands", isUniversal: true, branch: MasteryBranch.Classic),
            new(920, "disflands_swift", "rwom.tm_dismissfertilelands", null, null, "TM_DismissFertileLands", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(921, "disflands_anima", "rwom.tm_dismissfertilelands", null, null, "TM_DismissFertileLands", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(922, "smend_fast", "rwom.tm_spellmending", null, null, "TM_SpellMending", isUniversal: true, branch: MasteryBranch.Classic),
            new(923, "smend_swift", "rwom.tm_spellmending", null, null, "TM_SpellMending", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(924, "smend_ley", "rwom.tm_spellmending", null, null, "TM_SpellMending", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(925, "caut_clean", "rwom.tm_cauterizewound", null, null, "TM_CauterizeWound", isUniversal: true, branch: MasteryBranch.Classic),
            new(926, "caut_swift", "rwom.tm_cauterizewound", null, null, "TM_CauterizeWound", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(927, "caut_wild", "rwom.tm_cauterizewound", null, null, "TM_CauterizeWound", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(928, "teachm_fast", "rwom.tm_teachmagic", null, null, "TM_TeachMagic", isUniversal: true, branch: MasteryBranch.Classic),
            new(929, "teachm_swift", "rwom.tm_teachmagic", null, null, "TM_TeachMagic", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(930, "teachm_anima", "rwom.tm_teachmagic", null, null, "TM_TeachMagic", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(931, "teachf_fast", "rwom.tm_teachmight", null, null, "TM_TeachMight", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(932, "teachf_swift", "rwom.tm_teachmight", null, null, "TM_TeachMight", staminaCostFactor: 0.80f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(933, "teachf_gale", "rwom.tm_teachmight", null, null, "TM_TeachMight", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(934, "blur_frugal", "rwom.tm_blur", null, null, "TM_Blur", isUniversal: true, branch: MasteryBranch.Classic),
            new(935, "blur_swift", "rwom.tm_blur", null, null, "TM_Blur", cooldownFactor: 0.60f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(936, "blur_void", "rwom.tm_blur", null, null, "TM_Blur", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(937, "bmind_deep", "rwom.tm_blankmind", null, null, "TM_BlankMind", isUniversal: true, branch: MasteryBranch.Classic),
            new(938, "bmind_swift", "rwom.tm_blankmind", null, null, "TM_BlankMind", manaCostFactor: 0.80f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(939, "bmind_void", "rwom.tm_blankmind", null, null, "TM_BlankMind", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(940, "ddevil_frugal", "rwom.tm_dirtdevil", null, null, "TM_DirtDevil", isUniversal: true, branch: MasteryBranch.Classic),
            new(941, "ddevil_swift", "rwom.tm_dirtdevil", null, null, "TM_DirtDevil", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(942, "ddevil_wild", "rwom.tm_dirtdevil", null, null, "TM_DirtDevil", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(943, "mreprog_sure", "rwom.tm_mechanitereprogramming", null, null, "TM_MechaniteReprogramming", isUniversal: true, branch: MasteryBranch.Classic),
            new(944, "mreprog_swift", "rwom.tm_mechanitereprogramming", null, null, "TM_MechaniteReprogramming", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(945, "mreprog_anima", "rwom.tm_mechanitereprogramming", null, null, "TM_MechaniteReprogramming", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(946, "abolt_heavy", "rwom.tm_arcanebolt", null, null, "TM_ArcaneBolt", damageFactor: 1.30f, isUniversal: true, branch: MasteryBranch.Classic),
            new(947, "abolt_swift", "rwom.tm_arcanebolt", null, null, "TM_ArcaneBolt", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(948, "abolt_ley", "rwom.tm_arcanebolt", null, null, "TM_ArcaneBolt", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(949, "tknife_keen", "rwom.tm_throwingknife", null, null, "TM_ThrowingKnife", damageFactor: 1.30f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(950, "tknife_swift", "rwom.tm_throwingknife", null, null, "TM_ThrowingKnife", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(951, "tknife_void", "rwom.tm_throwingknife", null, null, "TM_ThrowingKnife", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(952, "pommel_heavy", "rwom.tm_pommelstrike", null, null, "TM_PommelStrike", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(953, "pommel_swift", "rwom.tm_pommelstrike", null, null, "TM_PommelStrike", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(954, "pommel_gale", "rwom.tm_pommelstrike", null, null, "TM_PommelStrike", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(955, "ltrap_surge", "rwom.tm_lightningtrap", null, null, "TM_LightningTrap", isUniversal: true, branch: MasteryBranch.Classic),
            new(956, "ltrap_swift", "rwom.tm_lightningtrap", null, null, "TM_LightningTrap", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(957, "ltrap_wild", "rwom.tm_lightningtrap", null, null, "TM_LightningTrap", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(958, "disltrap_refund", "rwom.tm_dismisslightningtrap", null, null, "TM_DismissLightningTrap", isUniversal: true, branch: MasteryBranch.Classic),
            new(959, "disltrap_swift", "rwom.tm_dismisslightningtrap", null, null, "TM_DismissLightningTrap", cooldownFactor: 0.50f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(960, "disltrap_wild", "rwom.tm_dismisslightningtrap", null, null, "TM_DismissLightningTrap", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(961, "invis_long", "rwom.tm_invisibility", null, null, "TM_Invisibility", isUniversal: true, branch: MasteryBranch.Classic),
            new(962, "invis_swift", "rwom.tm_invisibility", null, null, "TM_Invisibility", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(963, "invis_void", "rwom.tm_invisibility", null, null, "TM_Invisibility", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(964, "mlight_frugal", "rwom.tm_magelight", null, null, "TM_MageLight", isUniversal: true, branch: MasteryBranch.Classic),
            new(965, "mlight_swift", "rwom.tm_magelight", null, null, "TM_MageLight", cooldownFactor: 0.60f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(966, "mlight_anima", "rwom.tm_magelight", null, null, "TM_MageLight", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(967, "legion_frugal", "rwom.tm_legion", null, null, "TM_Legion", domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(968, "legion_swift", "rwom.tm_legion", null, null, "TM_Legion", staminaCostFactor: 0.75f, cooldownFactor: 0.70f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(969, "legion_wild", "rwom.tm_legion", null, null, "TM_Legion", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(970, "tstk_keen", "rwom.tm_tempeststrike", null, null, "TM_TempestStrike", damageFactor: 1.25f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Classic),
            new(971, "tstk_swift", "rwom.tm_tempeststrike", null, null, "TM_TempestStrike", staminaCostFactor: 0.75f, cooldownFactor: 0.75f, domain: DisciplineDomain.Might, isUniversal: true, branch: MasteryBranch.Tactical),
            new(972, "tstk_gale", "rwom.tm_tempeststrike", null, null, "TM_TempestStrike", domain: DisciplineDomain.Might, isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(973, "ignite_scorch", "rwom.tm_ignite", null, null, "TM_Ignite", isUniversal: true, branch: MasteryBranch.Classic),
            new(974, "ignite_swift", "rwom.tm_ignite", null, null, "TM_Ignite", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(975, "ignite_wild", "rwom.tm_ignite", null, null, "TM_Ignite", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(976, "sfreeze_chill", "rwom.tm_snapfreeze", null, null, "TM_SnapFreeze", isUniversal: true, branch: MasteryBranch.Classic),
            new(977, "sfreeze_swift", "rwom.tm_snapfreeze", null, null, "TM_SnapFreeze", manaCostFactor: 0.75f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(978, "sfreeze_anima", "rwom.tm_snapfreeze", null, null, "TM_SnapFreeze", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(979, "discord_frugal", "rwom.tm_discord", null, null, "TM_Discord", isUniversal: true, branch: MasteryBranch.Classic),
            new(980, "discord_swift", "rwom.tm_discord", null, null, "TM_Discord", manaCostFactor: 0.80f, cooldownFactor: 0.70f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(981, "discord_void", "rwom.tm_discord", null, null, "TM_Discord", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(982, "mward_frugal", "rwom.tm_magicwardrobe", null, null, "TM_MagicWardrobe", isUniversal: true, branch: MasteryBranch.Classic),
            new(983, "mward_swift", "rwom.tm_magicwardrobe", null, null, "TM_MagicWardrobe", manaCostFactor: 0.75f, cooldownFactor: 0.65f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(984, "mward_anima", "rwom.tm_magicwardrobe", null, null, "TM_MagicWardrobe", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(985, "hshield_long", "rwom.tm_heatshield", null, null, "TM_HeatShield", isUniversal: true, branch: MasteryBranch.Classic),
            new(986, "hshield_swift", "rwom.tm_heatshield", null, null, "TM_HeatShield", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(987, "hshield_anima", "rwom.tm_heatshield", null, null, "TM_HeatShield", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            new(988, "astorm_long", "rwom.tm_alterstorm", null, null, "TM_AlterStorm", isUniversal: true, branch: MasteryBranch.Classic),
            new(989, "astorm_swift", "rwom.tm_alterstorm", null, null, "TM_AlterStorm", manaCostFactor: 0.75f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(990, "astorm_wild", "rwom.tm_alterstorm", null, null, "TM_AlterStorm", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether),

            // Odyssey DLC shared spells (991..996)
            new(991, "bseal_frugal", "rwom.tm_breachseal", null, null, "TM_BreachSeal", manaRefundPct: 0.25f, isUniversal: true, branch: MasteryBranch.Classic),
            new(992, "bseal_swift", "rwom.tm_breachseal", null, null, "TM_BreachSeal", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(993, "bseal_anima", "rwom.tm_breachseal", null, null, "TM_BreachSeal", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.60f, aetherBurstStrength: 0.68f),

            new(994, "eshell_frugal", "rwom.tm_ethershell", null, null, "TM_EtherShell", manaRefundPct: 0.25f, isUniversal: true, branch: MasteryBranch.Classic),
            new(995, "eshell_swift", "rwom.tm_ethershell", null, null, "TM_EtherShell", manaCostFactor: 0.78f, cooldownFactor: 0.75f, isUniversal: true, branch: MasteryBranch.Tactical),
            new(996, "eshell_ley", "rwom.tm_ethershell", null, null, "TM_EtherShell", isAetherBranch: true, isUniversal: true, branch: MasteryBranch.Aether, aetherBurstSlot: 2, aetherBurstAmount: 0.55f, aetherBurstStrength: 0.66f, leyThreshold: 0.60f, leyManaRefundPct: 0.25f)
        };

        private static List<MagicPower> ClassPowerList(MagicData data, string classId)
        {
            if (data == null || string.IsNullOrEmpty(classId)) return null;
            switch (classId)
            {
                case "rwom.fire": return data.MagicPowersIF;
                case "rwom.ice": return data.MagicPowersHoF;
                case "rwom.lightning": return data.MagicPowersSB;
                case "rwom.arcanist": return data.MagicPowersA;
                case "rwom.geomancer": return data.MagicPowersG;
                case "rwom.technomancer": return data.MagicPowersT;
                case "rwom.bloodmage": return data.MagicPowersBM;
                case "rwom.necromancer": return data.MagicPowersN;
                case "rwom.summoner": return data.MagicPowersS;
                case "rwom.druid": return data.MagicPowersD;
                case "rwom.shaman": return data.MagicPowersShaman;
                case "rwom.brightmage": return data.MagicPowersBrightmage;
                case "rwom.chronomancer": return data.MagicPowersC;
                case "rwom.warlock": return data.MagicPowersWD;
                case "rwom.succubus": return data.MagicPowersSD;
                case "rwom.chaos": return data.MagicPowersCM;
                case "rwom.golemancer": return data.MagicPowersGolemancer;
                case "rwom.priest": return data.MagicPowersPR;
                case "rwom.paladin": return data.MagicPowersP;
                case "rwom.weather": return data.MagicPowersWeather;
                case "rwom.bard": return data.MagicPowersB;
                case "rwom.enchanter": return data.MagicPowersE;
                case "rwom.shadow": return data.MagicPowersShadow;
                default: return null;
            }
        }

        private static bool MatchesAbilityFamily(MagicPower power, TMAbilityDef target)
        {
            if (power == null || !power.learned || target == null || power.TMabilityDefs == null) return false;
            if (power.TMabilityDefs.Contains(target)) return true;
            string root = target.defName;
            return !string.IsNullOrEmpty(root)
                && power.TMabilityDefs.Any(a => a?.defName != null
                    && (a.defName == root || a.defName.StartsWith(root + "_", StringComparison.Ordinal)));
        }

        private static Dictionary<string, string> customPowerRootMap;
        private static int customPowerDefCount = -1;

        private static string ResolveCustomPowerRoot(string abilityDefName)
        {
            if (string.IsNullOrEmpty(abilityDefName)) return null;
            var allCustom = DefDatabase<TM_CustomPowerDef>.AllDefsListForReading;
            int count = allCustom?.Count ?? 0;
            if (customPowerRootMap == null || customPowerDefCount != count)
            {
                var map = new Dictionary<string, string>(StringComparer.Ordinal);
                if (allCustom != null)
                {
                    for (int i = 0; i < allCustom.Count; i++)
                    {
                        var cp = allCustom[i];
                        var list = cp?.customPower?.abilityDefs;
                        if (string.IsNullOrEmpty(cp?.defName) || list == null) continue;
                        for (int j = 0; j < list.Count; j++)
                        {
                            var ad = list[j];
                            if (!string.IsNullOrEmpty(ad?.defName) && !map.ContainsKey(ad.defName))
                                map[ad.defName] = cp.defName;
                        }
                    }
                }
                customPowerRootMap = map;
                customPowerDefCount = count;
            }
            return customPowerRootMap.TryGetValue(abilityDefName, out var root) ? root : null;
        }

        private static bool AbilityInRootFamily(string candidateDefName, string choiceRoot)
        {
            if (string.IsNullOrEmpty(candidateDefName) || string.IsNullOrEmpty(choiceRoot)) return false;
            if (string.Equals(candidateDefName, choiceRoot, StringComparison.Ordinal)) return true;
            if (candidateDefName.StartsWith(choiceRoot + "_", StringComparison.Ordinal)) return true;
            if (string.Equals(candidateDefName, choiceRoot + "B", StringComparison.Ordinal)) return true;
            string resolved = ResolveCustomPowerRoot(candidateDefName);
            return !string.IsNullOrEmpty(resolved) && string.Equals(resolved, choiceRoot, StringComparison.Ordinal);
        }

        private static readonly string[] RankSuffixes = { "_III", "_II", "_I" };

        private static string RootDefName(TMAbilityDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.defName)) return null;
            string dn = def.defName;
            string customRoot = ResolveCustomPowerRoot(dn);
            if (!string.IsNullOrEmpty(customRoot)) return customRoot;
            for (int i = 0; i < RankSuffixes.Length; i++)
            {
                string suf = RankSuffixes[i];
                if (dn.EndsWith(suf, StringComparison.Ordinal))
                    return dn.Substring(0, dn.Length - suf.Length);
            }
            return dn;
        }

        internal static int MasteryRevision;

        private static Choice[] allChoicesCache;
        private static Dictionary<int, Choice> byNumberCache;
        private static Dictionary<string, Choice[]> byRootCache;
        private static Dictionary<string, Choice> bySpellAndIdCache;
        private static Dictionary<string, Choice[][]> byClassSpellGroupsCache;
        private static HashSet<string> mightSpellIdsCache;

        private static void EnsureCaches()
        {
            if (allChoicesCache != null) return;
            var kure = KureSpellMastery.Choices ?? Array.Empty<Choice>();
            var all = new Choice[Choices.Length + kure.Length];
            Array.Copy(Choices, 0, all, 0, Choices.Length);
            if (kure.Length > 0) Array.Copy(kure, 0, all, Choices.Length, kure.Length);

            var numMap = new Dictionary<int, Choice>(all.Length);
            var rootGroups = new Dictionary<string, List<Choice>>(StringComparer.Ordinal);
            var spellGroups = new Dictionary<string, List<Choice>>(StringComparer.Ordinal);
            var spellIdMap = new Dictionary<string, Choice>(all.Length, StringComparer.OrdinalIgnoreCase);
            var mightIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < all.Length; i++)
            {
                var c = all[i];
                if (c == null) continue;
                numMap[c.Number] = c;
                if (!string.IsNullOrEmpty(c.AbilityDefName))
                {
                    if (!rootGroups.TryGetValue(c.AbilityDefName, out var list))
                    {
                        list = new List<Choice>(3);
                        rootGroups[c.AbilityDefName] = list;
                    }
                    list.Add(c);
                }
                if (!string.IsNullOrEmpty(c.Spell))
                {
                    if (!spellGroups.TryGetValue(c.Spell, out var sg))
                    {
                        sg = new List<Choice>(3);
                        spellGroups[c.Spell] = sg;
                    }
                    sg.Add(c);
                    if (!string.IsNullOrEmpty(c.Id))
                        spellIdMap[c.Spell + "|" + c.Id] = c;
                    if (c.Domain == DisciplineDomain.Might)
                        mightIds.Add(c.Spell);
                }
            }

            var rootMap = new Dictionary<string, Choice[]>(rootGroups.Count, StringComparer.Ordinal);
            foreach (var kv in rootGroups) rootMap[kv.Key] = kv.Value.ToArray();

            var classGroupsBuilder = new Dictionary<string, List<Choice[]>>(StringComparer.Ordinal);
            foreach (var kv in spellGroups)
            {
                var arr = kv.Value.ToArray();
                string cid = arr[0].ClassId;
                if (string.IsNullOrEmpty(cid)) continue;
                if (!classGroupsBuilder.TryGetValue(cid, out var list))
                {
                    list = new List<Choice[]>();
                    classGroupsBuilder[cid] = list;
                }
                list.Add(arr);
            }
            var classMap = new Dictionary<string, Choice[][]>(classGroupsBuilder.Count, StringComparer.Ordinal);
            foreach (var kv in classGroupsBuilder) classMap[kv.Key] = kv.Value.ToArray();

            byNumberCache = numMap;
            byRootCache = rootMap;
            bySpellAndIdCache = spellIdMap;
            byClassSpellGroupsCache = classMap;
            mightSpellIdsCache = mightIds;
            allChoicesCache = all;
        }

        internal static Choice[][] ChoiceGroupsForClass(string classId, DisciplineDomain domain)
        {
            if (string.IsNullOrEmpty(classId)) return Array.Empty<Choice[]>();
            EnsureCaches();
            if (!byClassSpellGroupsCache.TryGetValue(classId, out var groups))
                return Array.Empty<Choice[]>();
            return groups;
        }

        /// <summary>
        /// Fast O(pawn learned powers) lookup of eligible mastery choice groups across
        /// both core RWoM/Odyssey and all Kure classes, replacing full 996/3000-item UI scans.
        /// </summary>
        internal static List<Choice[]> GetEligibleChoiceGroups(Pawn pawn, DisciplineDomain? domainFilter = null)
        {
            var result = new List<Choice[]>();
            if (pawn == null) return result;
            EnsureCaches();
            var seenSpells = new HashSet<string>(StringComparer.Ordinal);

            void TryAddForDef(TMAbilityDef def, DisciplineDomain dom)
            {
                if (def == null) return;
                var choices = ChoicesForAbility(def, dom);
                if (choices.Length == 0) return;
                var first = choices[0];
                if (domainFilter.HasValue && first.Domain != domainFilter.Value) return;
                if (string.IsNullOrEmpty(first.Spell) || seenSpells.Contains(first.Spell)) return;
                if (!Eligible(pawn, first, out _)) return;
                seenSpells.Add(first.Spell);
                result.Add(choices);
            }

            if (!domainFilter.HasValue || domainFilter.Value == DisciplineDomain.Magic)
            {
                var mg = pawn.GetCompAbilityUserMagic();
                var md = mg?.ExistingMagicData;
                if (md != null)
                {
                    if (mg.spell_Heal && TorannMagicDefOf.TM_Heal != null)
                        TryAddForDef(TorannMagicDefOf.TM_Heal, DisciplineDomain.Magic);
                    var powers = md.AllMagicPowers;
                    for (int i = 0; i < powers.Count; i++)
                    {
                        var p = powers[i];
                        if (p == null || !p.learned) continue;
                        if (p.abilityDef is TMAbilityDef ab)
                            TryAddForDef(ab, DisciplineDomain.Magic);
                        else if (p.TMabilityDefs != null && p.TMabilityDefs.Count > 0 && p.TMabilityDefs[0] is TMAbilityDef ab0)
                            TryAddForDef(ab0, DisciplineDomain.Magic);
                    }
                }
            }

            if (!domainFilter.HasValue || domainFilter.Value == DisciplineDomain.Might)
            {
                var mc = pawn.GetCompAbilityUserMight();
                var md = mc?.ExistingMightData;
                if (md != null)
                {
                    var powers = md.AllMightPowers;
                    for (int i = 0; i < powers.Count; i++)
                    {
                        var p = powers[i];
                        if (p == null || !p.learned) continue;
                        if (p.abilityDef is TMAbilityDef ab)
                            TryAddForDef(ab, DisciplineDomain.Might);
                        else if (p.TMabilityDefs != null && p.TMabilityDefs.Count > 0 && p.TMabilityDefs[0] is TMAbilityDef ab0)
                            TryAddForDef(ab0, DisciplineDomain.Might);
                    }
                }
            }

            return result;
        }

        internal static Choice[] AllChoices
        {
            get { EnsureCaches(); return allChoicesCache; }
        }

        internal static Choice FindByNumber(int number)
        {
            if (number <= 0) return null;
            EnsureCaches();
            return byNumberCache.TryGetValue(number, out var c) ? c : null;
        }

        internal static Choice FindBySpellAndId(string spellId, string choiceId)
        {
            if (string.IsNullOrEmpty(spellId) || string.IsNullOrEmpty(choiceId)) return null;
            EnsureCaches();
            return bySpellAndIdCache.TryGetValue(spellId + "|" + choiceId, out var c) ? c : null;
        }

        internal static Choice[] ChoicesForAbility(TMAbilityDef def, DisciplineDomain domain)
        {
            if (def == null || string.IsNullOrEmpty(def.defName)) return Array.Empty<Choice>();
            EnsureCaches();
            if (byRootCache.TryGetValue(def.defName, out var exact)) return exact;
            string root = RootDefName(def);
            if (string.IsNullOrEmpty(root)) return Array.Empty<Choice>();
            return byRootCache.TryGetValue(root, out var arr) ? arr : Array.Empty<Choice>();
        }

        internal static string GetSelectedMastery(Pawn pawn, string spellId)
        {
            if (pawn == null || string.IsNullOrEmpty(spellId)) return null;
            if (ClassIdentity.TryGetState(pawn, out var state))
                return state.Mastery(spellId);
            return pawn.GetCompAbilityUserMagic()?.GetLegacyMastery(spellId)
                ?? pawn.GetCompAbilityUserMight()?.GetLegacyMastery(spellId);
        }

        internal static void SetSelectedMastery(Pawn pawn, string spellId, string choiceId)
        {
            if (pawn == null || string.IsNullOrEmpty(spellId)) return;
            MasteryRevision++;
            if (ClassIdentity.TryGetState(pawn, out var state))
            {
                state.SetMastery(spellId, choiceId);
                return;
            }
            EnsureCaches();
            bool isMight = mightSpellIdsCache.Contains(spellId);
            if (isMight)
            {
                var mc = pawn.GetCompAbilityUserMight();
                if (mc != null) { mc.SetLegacyMastery(spellId, choiceId); return; }
            }
            var mg = pawn.GetCompAbilityUserMagic();
            if (mg != null) mg.SetLegacyMastery(spellId, choiceId);
            else pawn.GetCompAbilityUserMight()?.SetLegacyMastery(spellId, choiceId);
        }

        internal static bool Eligible(Pawn pawn, Choice choice, out ClassProgressionState state)
        {
            state = null;
            var ability = choice?.Ability;
            if (pawn == null || ability == null) return false;

            bool hasProgState = ClassIdentity.TryGetState(pawn, out state);
            bool isLegacyPawn = !hasProgState || ClassInitiation.HasLegacyClass(pawn);

            if (choice.IsUniversal)
            {
                string choiceRoot = choice.AbilityDefName ?? ability.defName;
                if (choice.Domain == DisciplineDomain.Might)
                {
                    var mc = pawn.GetCompAbilityUserMight();
                    var md = mc?.ExistingMightData;
                    if (md == null) return false;
                    bool ownsM = md.AllMightPowers.Any(p => p?.learned == true && p.TMabilityDefs != null
                        && p.TMabilityDefs.Any(a => AbilityInRootFamily(a?.defName, choiceRoot)));
                    if (!ownsM) return false;
                    if (isLegacyPawn) return md.MightUserLevel >= 10 || DebugSettings.godMode;
                    return state.Disciplines.Any(d => d != null && (d.Domain & DisciplineDomain.Might) != 0
                        && (d.Stage == InitiationStage.Master || d.Stage == InitiationStage.Ascended)) || DebugSettings.godMode;
                }
                else
                {
                    var mg = pawn.GetCompAbilityUserMagic();
                    var md = mg?.ExistingMagicData;
                    if (md == null) return false;
                    bool ownsG = md.AllMagicPowers.Any(p => p?.learned == true && p.TMabilityDefs != null
                        && p.TMabilityDefs.Any(a => AbilityInRootFamily(a?.defName, choiceRoot)));
                    if (!ownsG) return false;
                    if (isLegacyPawn) return md.MagicUserLevel >= 10 || DebugSettings.godMode;
                    return state.Disciplines.Any(d => d != null && (d.Domain & DisciplineDomain.Magic) != 0
                        && (d.Stage == InitiationStage.Master || d.Stage == InitiationStage.Ascended)) || DebugSettings.godMode;
                }
            }

            if (choice.Domain == DisciplineDomain.Might)
            {
                var mightComp = pawn.GetCompAbilityUserMight();
                var mightData = mightComp?.ExistingMightData;
                if (mightData == null) return false;

                bool ownsMightAbility = mightData.AllMightPowers.Any(p => p?.learned == true && p.TMabilityDefs != null
                    && p.TMabilityDefs.Any(a => a?.defName != null
                        && (a.defName == ability.defName || a.defName.StartsWith(ability.defName + "_", StringComparison.Ordinal))));
                if (!ownsMightAbility) return false;

                if (isLegacyPawn)
                    return mightData.MightUserLevel >= 10 || DebugSettings.godMode;

                var mDisc = state.Find(choice.ClassId);
                return mDisc != null && mDisc.Domain == DisciplineDomain.Might
                    && (mDisc.Stage == InitiationStage.Master || mDisc.Stage == InitiationStage.Ascended);
            }

            var comp = pawn.GetCompAbilityUserMagic();
            var data = comp?.ExistingMagicData;
            if (data == null) return false;

            if (isLegacyPawn)
            {
                if (data.MagicUserLevel < 10 && !DebugSettings.godMode) return false;
                if (ability == TorannMagicDefOf.TM_Heal)
                    return comp.spell_Heal || data.AllMagicPowers.Any(p => MatchesAbilityFamily(p, ability));
                if (string.IsNullOrEmpty(choice.ClassId)) return false;
                if (choice.ClassId == "rwom.chaos")
                    return data.AllMagicPowers.Any(p => MatchesAbilityFamily(p, ability));
                var legacyPowers = ClassPowerList(data, choice.ClassId);
                return (legacyPowers != null && legacyPowers.Any(p => MatchesAbilityFamily(p, ability)))
                    || data.AllMagicPowers.Any(p => MatchesAbilityFamily(p, ability));
            }

            if (!state.Disciplines.Any(d => d?.Domain == DisciplineDomain.Magic
                && (d.Stage == InitiationStage.Master || d.Stage == InitiationStage.Ascended))) return false;
            if (choice.ClassId != "rwom.chaos" && state.Find("rwom.chaos")?.Chaos?.Contains(choice.Spell) == true) return false;

            if (ability == TorannMagicDefOf.TM_Heal)
                return comp.spell_Heal || (ClassIdentity.IsPaladin(pawn) && data.MagicPowersP.Any(p => p.learned && p.TMabilityDefs.Contains(ability)));
            if (ability == TorannMagicDefOf.TM_Fireball)
                return ClassIdentity.IsFireMage(pawn) && data.MagicPowersIF.Any(p => p.learned && p.TMabilityDefs.Contains(ability));

            if (string.IsNullOrEmpty(choice.ClassId)) return false;
            var discipline = state.Find(choice.ClassId);
            if (choice.ClassId == "rwom.chaos" && choice.AbilityDefName == "TM_EyeOfTheStorm"
                && (discipline == null || (discipline.Stage != InitiationStage.Master && discipline.Stage != InitiationStage.Ascended)))
            {
                var sbDisc = state.Find("rwom.lightning");
                if (sbDisc != null && sbDisc.Domain == DisciplineDomain.Magic
                    && (sbDisc.Stage == InitiationStage.Master || sbDisc.Stage == InitiationStage.Ascended)
                    && data.MagicPowersSB.Any(p => MatchesAbilityFamily(p, ability)))
                    return true;
            }
            if (discipline == null || discipline.Domain != DisciplineDomain.Magic
                || (discipline.Stage != InitiationStage.Master && discipline.Stage != InitiationStage.Ascended))
                return false;

            if (choice.ClassId == "rwom.chaos")
                return data.AllMagicPowers.Any(p => MatchesAbilityFamily(p, ability));

            var powers = ClassPowerList(data, choice.ClassId);
            return powers != null && powers.Any(p => MatchesAbilityFamily(p, ability));
        }

        private static bool MatchesChoiceAbility(Choice choice, TMAbilityDef def)
        {
            if (choice == null || def == null) return false;
            var baseDef = choice.Ability;
            if (baseDef == null) return false;
            if (baseDef == def) return true;
            return !string.IsNullOrEmpty(baseDef.defName)
                && def.defName != null
                && def.defName.StartsWith(baseDef.defName + "_", StringComparison.Ordinal);
        }

        internal static string Active(Pawn pawn, PawnAbility owner)
        {
            if (pawn == null || owner?.Pawn != pawn || !(owner.AbilityUser is CompAbilityUserMagic magic)) return null;
            var tdef = owner.Def as TMAbilityDef;
            var choices = ChoicesForAbility(tdef, DisciplineDomain.Magic);
            if (choices.Length == 0) return null;
            var selected = GetSelectedMastery(pawn, choices[0].Spell);
            if (string.IsNullOrEmpty(selected)) return null;
            var choice = FindBySpellAndId(choices[0].Spell, selected);
            return choice != null && magic.AbilityData.Powers.Any(a => ReferenceEquals(a, owner))
                && Eligible(pawn, choice, out _) ? selected : null;
        }

        internal static Choice ActiveChoiceForDef(Pawn pawn, TMAbilityDef def)
        {
            if (pawn == null || def == null) return null;
            var choices = ChoicesForAbility(def, DisciplineDomain.Magic);
            if (choices.Length == 0) return null;
            string spellId = choices[0].Spell;
            string selectedId = GetSelectedMastery(pawn, spellId);
            if (string.IsNullOrEmpty(selectedId)) return null;
            Choice active = FindBySpellAndId(spellId, selectedId);
            return active != null && Eligible(pawn, active, out _) ? active : null;
        }

        internal static string ActiveChoiceIdFor(Pawn pawn, string spellId)
            => GetSelectedMastery(pawn, spellId);

        internal static string ActiveIdForDefName(Pawn pawn, string rootDefName)
        {
            if (pawn == null || string.IsNullOrEmpty(rootDefName)) return null;
            var def = DefDatabase<TMAbilityDef>.GetNamedSilentFail(rootDefName);
            return def != null ? ActiveChoiceForDef(pawn, def)?.Id : null;
        }

        internal static bool OwnsAbility(Pawn pawn, TMAbilityDef ability, DisciplineDomain domain)
        {
            if (pawn == null || ability == null) return false;
            string root = RootDefName(ability);
            if (string.IsNullOrEmpty(root)) return false;
            if (domain == DisciplineDomain.Might)
            {
                var md = pawn.GetCompAbilityUserMight()?.ExistingMightData;
                return md != null && md.AllMightPowers.Any(p => p?.learned == true && p.TMabilityDefs != null
                    && p.TMabilityDefs.Any(a => AbilityInRootFamily(a?.defName, root)));
            }
            var mg = pawn.GetCompAbilityUserMagic();
            var data = mg?.ExistingMagicData;
            if (data == null) return false;
            if (root == "TM_Heal" && mg.spell_Heal) return true;
            return data.AllMagicPowers.Any(p => p?.learned == true && p.TMabilityDefs != null
                && p.TMabilityDefs.Any(a => AbilityInRootFamily(a?.defName, root)));
        }

        internal static float GetStaminaCostFactor(Pawn pawn, TMAbilityDef def)
            => ActiveChoiceForDef(pawn, def)?.StaminaCostFactor ?? 1f;

        internal static float GetManaCostFactor(Pawn pawn, TMAbilityDef def)
            => ActiveChoiceForDef(pawn, def)?.ManaCostFactor ?? 1f;

        internal static float GetCooldownFactor(Pawn pawn, PawnAbility ability)
        {
            if (pawn == null || ability == null) return 1f;
            var tdef = ability.Def as TMAbilityDef;
            if (tdef == null) return 1f;
            Choice active = ActiveChoiceForDef(pawn, tdef);
            return active?.CooldownFactor ?? 1f;
        }

        internal static float GetDamageFactor(Pawn pawn, TMAbilityDef def)
            => ActiveChoiceForDef(pawn, def)?.DamageFactor ?? 1f;

        internal static float GetRadiusFactor(Pawn pawn, TMAbilityDef def)
            => ActiveChoiceForDef(pawn, def)?.RadiusFactor ?? 1f;
    }
}
