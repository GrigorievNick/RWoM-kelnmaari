using System;
using System.Collections.Generic;
using System.Linq;
using AbilityUser;
using Verse;

namespace TorannMagic.ClassProgression
{
    internal static class SpellMastery
    {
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
                bool isUniversal = false)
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
            }

            internal TMAbilityDef Ability
            {
                get
                {
                    if (Spell == "rwom.tm_fireball") return TorannMagicDefOf.TM_Fireball;
                    if (Spell == "rwom.tm_heal") return TorannMagicDefOf.TM_Heal;
                    return !string.IsNullOrEmpty(AbilityDefName)
                        ? DefDatabase<TMAbilityDef>.GetNamedSilentFail(AbilityDefName)
                        : null;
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
            new(108, "ley_meditation", "rwom.tm_meditate", null, "rwom.wanderer", "TM_Meditate", staminaCostFactor: 0.85f, domain: DisciplineDomain.Might, isAetherBranch: true)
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

        private static int cachedDefCount = -1;
        private static readonly Dictionary<string, Choice[]> universalByAbility = new Dictionary<string, Choice[]>(StringComparer.Ordinal);
        private static readonly Dictionary<int, Choice> universalByNumber = new Dictionary<int, Choice>();

        private static string RootDefName(TMAbilityDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.defName)) return null;
            string dn = def.defName;
            foreach (string suf in new[] { "_III", "_II", "_I" })
            {
                if (dn.EndsWith(suf, StringComparison.Ordinal))
                    return dn.Substring(0, dn.Length - suf.Length);
            }
            return dn;
        }

        private static void EnsureUniversalCache()
        {
            var all = DefDatabase<TMAbilityDef>.AllDefsListForReading;
            int count = all?.Count ?? 0;
            if (count == cachedDefCount && universalByAbility.Count > 0) return;

            cachedDefCount = count;
            universalByAbility.Clear();
            universalByNumber.Clear();
            if (all == null || count == 0) return;

            var roots = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < count; i++)
            {
                var d = all[i];
                string r = RootDefName(d);
                if (string.IsNullOrEmpty(r) || !seen.Add(r)) continue;
                roots.Add(r);
            }
            roots.Sort(StringComparer.Ordinal);

            for (int i = 0; i < roots.Count; i++)
            {
                string root = roots[i];
                // Skip abilities that already have handcrafted choices
                if (Choices.Any(c => string.Equals(c.AbilityDefName, root, StringComparison.OrdinalIgnoreCase)))
                    continue;
                if (root == "TM_ChaosTradition") continue;

                var def = DefDatabase<TMAbilityDef>.GetNamedSilentFail(root);
                if (def == null) continue;
                bool isMight = def.staminaCost > 0f && def.manaCost <= 0f;
                DisciplineDomain dom = isMight ? DisciplineDomain.Might : DisciplineDomain.Magic;
                string spellKey = "rwom." + root.ToLowerInvariant();
                int baseNum = 10000 + i * 3;

                var trio = new[]
                {
                    new Choice(baseNum, "uni_power", spellKey, null, null, root,
                        damageFactor: 1.25f, domain: dom, isUniversal: true),
                    new Choice(baseNum + 1, "uni_tempo", spellKey, null, null, root,
                        manaCostFactor: isMight ? 1f : 0.85f,
                        staminaCostFactor: isMight ? 0.85f : 1f,
                        cooldownFactor: 0.80f,
                        domain: dom, isUniversal: true),
                    new Choice(baseNum + 2, "uni_aether", spellKey, null, null, root,
                        damageFactor: 1.12f,
                        manaCostFactor: isMight ? 1f : 0.90f,
                        staminaCostFactor: isMight ? 0.90f : 1f,
                        domain: dom, isAetherBranch: true, isUniversal: true)
                };
                universalByAbility[root] = trio;
                for (int b = 0; b < 3; b++) universalByNumber[trio[b].Number] = trio[b];
            }
        }

        internal static Choice FindByNumber(int number)
        {
            if (number <= 0) return null;
            var hc = Choices.FirstOrDefault(c => c.Number == number);
            if (hc != null) return hc;
            EnsureUniversalCache();
            return universalByNumber.TryGetValue(number, out var uni) ? uni : null;
        }

        internal static Choice[] ChoicesForAbility(TMAbilityDef def, DisciplineDomain domain)
        {
            string root = RootDefName(def);
            if (string.IsNullOrEmpty(root)) return Array.Empty<Choice>();

            var handcrafted = Choices
                .Where(c => string.Equals(c.AbilityDefName, root, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (handcrafted.Length > 0) return handcrafted;

            if (root == "TM_ChaosTradition") return Array.Empty<Choice>();
            EnsureUniversalCache();
            if (universalByAbility.TryGetValue(root, out var trio)) return trio;

            // Runtime safety fallback for late/synthetic defs
            string spellKey = "rwom." + root.ToLowerInvariant();
            bool isMight = domain == DisciplineDomain.Might;
            return new[]
            {
                new Choice(0, "uni_power", spellKey, null, null, root, damageFactor: 1.25f, domain: domain, isUniversal: true),
                new Choice(0, "uni_tempo", spellKey, null, null, root, manaCostFactor: isMight ? 1f : 0.85f, staminaCostFactor: isMight ? 0.85f : 1f, cooldownFactor: 0.80f, domain: domain, isUniversal: true),
                new Choice(0, "uni_aether", spellKey, null, null, root, damageFactor: 1.12f, manaCostFactor: isMight ? 1f : 0.90f, staminaCostFactor: isMight ? 0.90f : 1f, domain: domain, isAetherBranch: true, isUniversal: true)
            };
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
            if (ClassIdentity.TryGetState(pawn, out var state))
            {
                state.SetMastery(spellId, choiceId);
                return;
            }
            bool isMight = Choices.Any(c => c.Spell == spellId && c.Domain == DisciplineDomain.Might);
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
                if (choice.Domain == DisciplineDomain.Might)
                {
                    var mc = pawn.GetCompAbilityUserMight();
                    var md = mc?.ExistingMightData;
                    if (md == null) return false;
                    bool ownsM = md.AllMightPowers.Any(p => p?.learned == true && p.TMabilityDefs != null
                        && p.TMabilityDefs.Any(a => a?.defName != null
                            && (a.defName == ability.defName || a.defName.StartsWith(ability.defName + "_", StringComparison.Ordinal))));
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
                    bool ownsG = md.AllMagicPowers.Any(p => MatchesAbilityFamily(p, ability));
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
            var choice = Choices.FirstOrDefault(c => MatchesChoiceAbility(c, tdef));
            var selected = GetSelectedMastery(pawn, choice?.Spell);
            return selected != null && magic.AbilityData.Powers.Any(a => ReferenceEquals(a, owner))
                && Eligible(pawn, choice, out _) ? selected : null;
        }

        internal static Choice ActiveChoiceForDef(Pawn pawn, TMAbilityDef def)
        {
            if (pawn == null || def == null) return null;
            Choice firstMatch = Choices.FirstOrDefault(c => MatchesChoiceAbility(c, def));
            if (firstMatch != null)
            {
                string selectedId = GetSelectedMastery(pawn, firstMatch.Spell);
                if (string.IsNullOrEmpty(selectedId)) return null;
                Choice active = Choices.FirstOrDefault(c => c.Spell == firstMatch.Spell && c.Id == selectedId);
                return active != null && Eligible(pawn, active, out _) ? active : null;
            }

            // Universal fallback for every other Magic/Might/scroll/Kure ability
            string root = RootDefName(def);
            if (string.IsNullOrEmpty(root) || root == "TM_ChaosTradition") return null;
            string spellKey = "rwom." + root.ToLowerInvariant();
            string uniId = GetSelectedMastery(pawn, spellKey);
            if (string.IsNullOrEmpty(uniId)) return null;
            DisciplineDomain dom = def.staminaCost > 0f && def.manaCost <= 0f ? DisciplineDomain.Might : DisciplineDomain.Magic;
            var trio = ChoicesForAbility(def, dom);
            Choice uniActive = trio.FirstOrDefault(c => c.Id == uniId);
            return uniActive != null && Eligible(pawn, uniActive, out _) ? uniActive : null;
        }

        internal static string ActiveChoiceIdFor(Pawn pawn, string spellId)
            => GetSelectedMastery(pawn, spellId);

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
