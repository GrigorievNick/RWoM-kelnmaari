using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using TorannMagic.ClassProgression;
using UnityEngine;
using Verse;

namespace TorannMagic.AetherFlow
{
    public enum AetherAffinityTag
    {
        Pure = -1,
        Necrotic = 0,
        Wild = 1,
        Anima = 2,
        Void = 3,
        Physical = 10
    }

    /// <summary>
    /// Connects RWoM's class/skill layer with AetherFlow using three game-mechanics pillars:
    /// 1) Synergy: affinity tags on every class/ability wired into AetherAffinityCounters + unique Might reactions.
    /// 2) One Resource, Two Uses: opt-in Aether Overchannel toggle (default OFF) for both Mages and Might users.
    /// 3) Pick One of Three: Aether-bound 3rd mastery branches for pilot Magic &amp; Might classes (in SpellMastery).
    /// </summary>
    public static class AetherClassSynergy
    {
        private sealed class PawnReactionStamp
        {
            public int LastMightSparkTick = -9999;
            public int LastOverchannelMoteTick = -9999;
            public int LastCastTick = -9999;
            public TMAbilityDef LastCastDef;
        }

        private static readonly ConditionalWeakTable<Pawn, PawnReactionStamp> Stamps =
            new ConditionalWeakTable<Pawn, PawnReactionStamp>();

        private static HediffDef cachedOverloadDef;

        private static HediffDef OverloadDef =>
            cachedOverloadDef ??= DefDatabase<HediffDef>.GetNamedSilentFail("TM_AetherOverloadHD");

        public static string Tr(string key, string fallback, params NamedArgument[] args)
        {
            if (LanguageDatabase.activeLanguage != null && key.CanTranslate())
                return args != null && args.Length > 0 ? key.Translate(args).Resolve() : key.TranslateSimple();
            if (args != null && args.Length > 0)
            {
                object[] raw = new object[args.Length];
                for (int i = 0; i < args.Length; i++) raw[i] = args[i].arg;
                try { return string.Format(fallback, raw); } catch { return fallback; }
            }
            return fallback;
        }

        // ==================== 1. OVERCHANNEL STATE (Default OFF) ====================

        public static bool CanUseOverchannel(Pawn pawn)
        {
            if (!AetherFlowToggleUtility.IsEnabled || pawn == null || pawn.Dead) return false;
            return TM_Calc.IsMagicUser(pawn) || TM_Calc.IsMightUser(pawn);
        }

        public static bool IsOverchannelActive(Pawn pawn)
        {
            if (!AetherFlowToggleUtility.IsEnabled || pawn == null || pawn.Dead) return false;
            var magic = pawn.GetCompAbilityUserMagic();
            if (magic != null && magic.aetherOverchannel) return true;
            var might = pawn.GetCompAbilityUserMight();
            if (might != null && might.aetherOverchannel) return true;
            return false;
        }

        public static void SetOverchannel(Pawn pawn, bool enabled)
        {
            if (pawn == null) return;
            var magic = pawn.GetCompAbilityUserMagic();
            if (magic != null) magic.aetherOverchannel = enabled;
            var might = pawn.GetCompAbilityUserMight();
            if (might != null) might.aetherOverchannel = enabled;
            if (enabled && pawn.Spawned && pawn.Map != null && AetherTacticalCombatUtility.CanEmitLiveMapVisuals(pawn.Map))
            {
                MoteMaker.ThrowText(
                    AetherTacticalCombatUtility.SafePawnVisualPos(pawn) + new Vector3(0f, 0f, 0.55f),
                    pawn.Map,
                    Tr("TM_Mote_OverchannelOn", "Aether Overchannel"),
                    new Color(0.32f, 0.90f, 1.00f),
                    2.0f);
            }
        }

        public static float GetOverchannelManaCostFactor(Pawn caster)
        {
            if (!IsOverchannelActive(caster) || !caster.Spawned || caster.Map == null) return 1f;
            var flow = MapComponent_AetherFlow.For(caster.Map);
            if (flow == null) return 1f;
            LocalAetherCellSample s = flow.SampleCell(caster.Position);
            if (s.Density < 0.35f) return 1f; // Safe fallback inside vacuum pockets
            return 0.70f;
        }

        public static float GetOverchannelStaminaCostFactor(Pawn fighter)
        {
            if (!IsOverchannelActive(fighter) || !fighter.Spawned || fighter.Map == null) return 1f;
            var flow = MapComponent_AetherFlow.For(fighter.Map);
            if (flow == null) return 1f;
            LocalAetherCellSample s = flow.SampleCell(fighter.Position);
            if (s.Density < 0.55f) return 1f;
            return 0.80f;
        }

        public static float GetOverchannelSpellPowerOffset(Pawn caster)
        {
            if (!IsOverchannelActive(caster) || !caster.Spawned || caster.Map == null) return 0f;
            var flow = MapComponent_AetherFlow.For(caster.Map);
            if (flow == null) return 0f;
            return flow.SampleCell(caster.Position).Density >= 0.35f ? 0.20f : 0f;
        }

        // ==================== 2. AFFINITY TAGS & REACTIONS ====================

        public static AetherAffinityTag ResolveTagForAbility(TMAbilityDef def, Pawn pawn = null)
        {
            if (def == null)
                return pawn != null && TM_Calc.IsMightUser(pawn) && !TM_Calc.IsMagicUser(pawn)
                    ? AetherAffinityTag.Physical
                    : AetherAffinityTag.Pure;

            string dn = def.defName ?? string.Empty;

            // Explicit overrides for pilot abilities
            if (dn.StartsWith("TM_Fire", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Lightning", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_ChainLightning", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Thunder", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Weather", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_EyeOfTheStorm", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_BladeSpin", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Tempest", StringComparison.OrdinalIgnoreCase))
                return AetherAffinityTag.Wild;

            if (dn.StartsWith("TM_Heal", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Purify", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Cure", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Holy", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Sun", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Light", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_ShieldOther", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Apothecary", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Soothing", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Commander", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_BattleHymn", StringComparison.OrdinalIgnoreCase))
                return AetherAffinityTag.Anima;

            if (dn.StartsWith("TM_Death", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Raise", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_ConsumeCorpse", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Lich", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_FogOfTorment", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Decay", StringComparison.OrdinalIgnoreCase))
                return AetherAffinityTag.Necrotic;

            if (dn.StartsWith("TM_Shadow", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Chaos", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Attraction", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Mind", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Hex", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Discord", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Veil", StringComparison.OrdinalIgnoreCase))
                return AetherAffinityTag.Void;

            if (dn.StartsWith("TM_Whirlwind", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Cleave", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Grapple", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Headshot", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_DisablingShot", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_AntiArmor", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Sniper", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Ranger", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Buckshot", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Mk203", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Suppressing", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_Pommel", StringComparison.OrdinalIgnoreCase)
                || dn.StartsWith("TM_HeavyBlow", StringComparison.OrdinalIgnoreCase))
                return AetherAffinityTag.Physical;

            if (def.staminaCost > 0f && def.manaCost <= 0f)
                return AetherAffinityTag.Physical;

            // Universal fallback for Kure / third-party TM_CustomClass abilities (keyword match on defName)
            if (ContainsAny(dn, "Fire", "Flame", "Burn", "Thunder", "Lightning", "Storm", "Wind", "Gale", "Tempest", "Spark", "Plasma", "Volt", "Pyro", "Inferno", "Blaze", "Shock"))
                return AetherAffinityTag.Wild;
            if (ContainsAny(dn, "Heal", "Cure", "Purif", "Holy", "Light", "Solar", "Sun", "Cleric", "Grace", "Bless", "Sanct", "Anima", "Arbor", "Verdant", "Nature", "Bloom", "Reviv", "Mend", "Restore"))
                return AetherAffinityTag.Anima;
            if (ContainsAny(dn, "Death", "Necro", "Reaper", "Plague", "Rot", "Toxin", "Poison", "Blight", "Decay", "Grave", "Miasma", "Corpse", "Blood", "Bone", "SoulDrain", "Wither", "Lich"))
                return AetherAffinityTag.Necrotic;
            if (ContainsAny(dn, "Shadow", "Void", "Dusk", "Chaos", "Abyss", "Dark", "Hex", "Curse", "Mind", "Psi", "Harbinger", "Dread", "Null", "Eclipse", "Entropy", "Terror", "Warp"))
                return AetherAffinityTag.Void;

            // Fall back to pawn's custom class trait name (e.g. Kure's TM_Plaguedoctor, TM_Cleric, TM_Thunderblessed, TM_Duskbringer)
            if (pawn != null)
            {
                AetherAffinityTag? classTag = ResolveTagFromCustomClass(pawn);
                if (classTag.HasValue) return classTag.Value;
            }

            return AetherAffinityTag.Pure;
        }

        private static bool ContainsAny(string text, params string[] tokens)
        {
            if (string.IsNullOrEmpty(text)) return false;
            for (int i = 0; i < tokens.Length; i++)
            {
                if (text.IndexOf(tokens[i], StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private static AetherAffinityTag? ResolveTagFromCustomClass(Pawn pawn)
        {
            var traits = pawn?.story?.traits?.allTraits;
            if (traits == null) return null;
            for (int i = 0; i < traits.Count; i++)
            {
                var td = traits[i]?.def;
                if (td == null || traits[i].Suppressed) continue;
                string tn = td.defName ?? string.Empty;
                if (ContainsAny(tn, "Thunder", "Lightning", "Storm", "Flame", "Pyro", "Fire", "Tempest", "Wind", "Gale", "Wild", "Berserker"))
                    return AetherAffinityTag.Wild;
                if (ContainsAny(tn, "Cleric", "Priest", "Paladin", "Arbor", "Druid", "Bright", "Light", "Solar", "Oracle", "Keeper", "Apothecary", "Anima"))
                    return AetherAffinityTag.Anima;
                if (ContainsAny(tn, "Necro", "Reaper", "Plague", "Death", "Blight", "Blood", "Scion", "Grave"))
                    return AetherAffinityTag.Necrotic;
                if (ContainsAny(tn, "Shadow", "Void", "Dusk", "Chaos", "Warlock", "Succubus", "Harbinger", "Hex", "BlackMage", "Spellthief"))
                    return AetherAffinityTag.Void;
            }
            return null;
        }

        public static int TagToSlot(AetherAffinityTag tag)
        {
            return tag == AetherAffinityTag.Physical ? AetherAffinityCounters.SlotPure : (int)tag;
        }

        public static string GetTagLabel(AetherAffinityTag tag)
        {
            return tag switch
            {
                AetherAffinityTag.Anima => Tr("TM_AetherTag_Anima", "Anima"),
                AetherAffinityTag.Wild => Tr("TM_AetherTag_Wild", "Wild"),
                AetherAffinityTag.Necrotic => Tr("TM_AetherTag_Necrotic", "Necrotic"),
                AetherAffinityTag.Void => Tr("TM_AetherTag_Void", "Void"),
                AetherAffinityTag.Physical => Tr("TM_AetherTag_Physical", "Physical"),
                _ => Tr("TM_AetherTag_Pure", "Pure")
            };
        }

        public static Color GetTagColor(AetherAffinityTag tag)
        {
            return tag == AetherAffinityTag.Physical
                ? new Color(0.92f, 0.78f, 0.44f)
                : AetherAffinityCounters.ResolveSlotColor((int)tag);
        }

        private static string GetTagReactionShort(AetherAffinityTag tag)
        {
            return tag switch
            {
                AetherAffinityTag.Anima => Tr("TM_AetherTagReact_Anima", "+35% vs Necrotic; boosted in Anima"),
                AetherAffinityTag.Wild => Tr("TM_AetherTagReact_Wild", "+35% vs Pure; boosted in Wild"),
                AetherAffinityTag.Necrotic => Tr("TM_AetherTagReact_Necrotic", "Thrives in Necrotic; weak vs Anima"),
                AetherAffinityTag.Void => Tr("TM_AetherTagReact_Void", "+35% vs Wild; weaker vs Physical"),
                AetherAffinityTag.Physical => Tr("TM_AetherTagReact_Physical", "+25% vs Void; disperses Aether on hit"),
                _ => Tr("TM_AetherTagReact_Pure", "Balanced; boosted on Leylines")
            };
        }

        public static int ResolveDominantAmbientSlot(Map map, IntVec3 cell, out float strength)
        {
            strength = 0f;
            if (map == null || !cell.InBounds(map)) return AetherAffinityCounters.SlotPure;
            var flow = MapComponent_AetherFlow.For(map);
            if (flow == null) return AetherAffinityCounters.SlotPure;
            LocalAetherCellSample s = flow.SampleCell(cell);
            if (s.Density < 0.15f) return AetherAffinityCounters.SlotPure;

            int bestSlot = AetherAffinityCounters.SlotPure;
            float best = 0.08f;
            if (s.Impurity0 > best) { best = s.Impurity0; bestSlot = TMAetherImpurityRegistry.SlotNecrotic; }
            if (s.Impurity1 > best) { best = s.Impurity1; bestSlot = TMAetherImpurityRegistry.SlotWildSurge; }
            if (s.Impurity2 > best) { best = s.Impurity2; bestSlot = TMAetherImpurityRegistry.SlotAnimaGrace; }
            if (s.Impurity3 > best) { best = s.Impurity3; bestSlot = TMAetherImpurityRegistry.SlotVoidHaze; }
            strength = bestSlot >= 0 ? best : s.Density;
            return bestSlot;
        }

        /// <summary>
        /// Applies AetherAffinityCounters, class-specific Might reactions, and Overchannel bonus on hit.
        /// Called once inside AetherCombat_PawnPreApplyDamage_Patch.
        /// </summary>
        public static void ApplyCombatSynergyDamage(Pawn attacker, Pawn victim, ref DamageInfo dinfo)
        {
            if (!AetherFlowToggleUtility.IsEnabled || attacker == null || victim == null || attacker == victim)
                return;
            if (dinfo.Amount <= 0f || !victim.Spawned || victim.Map == null || !attacker.Spawned || attacker.Map == null)
                return;

            bool isMight = TM_Calc.IsMightUser(attacker);
            bool isMagic = TM_Calc.IsMagicUser(attacker);
            if (!isMight && !isMagic) return;

            var flow = MapComponent_AetherFlow.For(victim.Map);
            if (flow == null) return;

            int attackSlot = AetherAffinityCounters.ResolveAttackSlotFromDamage(dinfo, out bool isPhysicalMight);
            int targetSlot = ResolveDominantAmbientSlot(victim.Map, victim.Position, out _);

            float mult = 1f;
            bool triggerPositiveMote = false;
            bool triggerResistMote = false;

            // 1. Connect the existing AetherAffinityCounters soft triangle to main RWoM combat!
            if (targetSlot != AetherAffinityCounters.SlotPure || isPhysicalMight)
            {
                float triMult = AetherAffinityCounters.EvaluateDamageMultiplier(attackSlot, targetSlot, isPhysicalMight);
                if (!Mathf.Approximately(triMult, 1f))
                {
                    mult *= Mathf.Clamp(triMult, 0.80f, 1.35f);
                    if (triMult > 1.05f) triggerPositiveMote = true;
                    else if (triMult < 0.95f) triggerResistMote = true;
                }
            }

            LocalAetherCellSample attSample = flow.SampleCell(attacker.Position);
            bool overchannel = IsOverchannelActive(attacker);
            bool isMelee = (dinfo.Weapon != null && dinfo.Weapon.IsMeleeWeapon)
                || dinfo.WeaponBodyPartGroup != null
                || (dinfo.Def != null && !dinfo.Def.isRanged && !dinfo.Def.isExplosive && attacker.Position.AdjacentTo8WayOrInside(victim.Position));
            bool isRanged = !isMelee && dinfo.Def != null && dinfo.Def.isRanged;

            // 2. Overchannel ("One Resource, Two Uses") offensive payoff + overload cost
            if (overchannel)
            {
                if (isMight && attSample.Density >= 0.55f)
                {
                    mult *= 1.18f;
                    triggerPositiveMote = true;
                    if (isMelee)
                        flow.TryConsumeAetherAt(attacker.Position, 0.14f);
                    if (OverloadDef != null && Rand.Chance(0.28f))
                        AetherTacticalCombatUtility.AddOrAdjustHediffSafe(attacker, OverloadDef, 0.04f);
                }
            }

            // 3. Universal SpellMastery DamageFactor fallback for spells/strikes not self-handled (Fireball/Meteor/Heal handle themselves)
            var attStamp = Stamps.GetValue(attacker, _ => new PawnReactionStamp());
            int curTick = Find.TickManager?.TicksGame ?? 0;
            if (attStamp.LastCastDef != null && curTick - attStamp.LastCastTick <= 75)
            {
                string ldn = attStamp.LastCastDef.defName ?? string.Empty;
                if (!ldn.StartsWith("TM_Fireball", StringComparison.Ordinal)
                    && !ldn.StartsWith("TM_Meteor", StringComparison.Ordinal)
                    && !ldn.StartsWith("TM_Heal", StringComparison.Ordinal))
                {
                    float masteryDmg = SpellMastery.GetDamageFactor(attacker, attStamp.LastCastDef);
                    if (!Mathf.Approximately(masteryDmg, 1f))
                        mult *= Mathf.Clamp(masteryDmg, 0.8f, 1.5f);
                }
            }

            // 4. Unique Might-class Aether reactions (all native Might classes + Kure/custom fallback)
            if (isMight)
            {
                int now = curTick;
                var stamp = attStamp;
                bool canSpark = now - stamp.LastMightSparkTick >= 60;

                if (isMelee && HasTraitName(attacker, "Gladiator"))
                {
                    bool voidMastery = ActiveMasteryId(attacker, "rwom.tm_whirlwind") == "void_splitter";
                    if (targetSlot == TMAetherImpurityRegistry.SlotVoidHaze || voidMastery)
                    {
                        mult *= voidMastery ? 1.25f : 1.15f;
                        triggerPositiveMote = true;
                        flow.TryConsumeAetherAt(victim.Position, voidMastery ? 0.55f : 0.30f);
                    }
                }
                else if (isMelee && (HasTraitName(attacker, "Bladedancer") || HasTraitName(attacker, "TM_Bladedancer")))
                {
                    if (attSample.Impurity1 >= 0.08f)
                    {
                        bool galeMastery = ActiveMasteryId(attacker, "rwom.tm_bladespin") == "gale_ribbon";
                        mult *= galeMastery ? 1.22f : 1.14f;
                        triggerPositiveMote = true;
                        if (canSpark)
                        {
                            stamp.LastMightSparkTick = now;
                            RefundStamina(attacker, galeMastery ? 0.05f : 0.03f);
                        }
                    }
                }
                else if (isRanged && (HasTraitName(attacker, "TM_Sniper") || HasTraitName(attacker, "Sniper")))
                {
                    bool denseOrWild = attSample.Density >= 1.20f || attSample.Impurity1 >= 0.06f;
                    if (denseOrWild)
                    {
                        bool leyMastery = ActiveMasteryId(attacker, "rwom.tm_headshot") == "leyline_round";
                        mult *= leyMastery ? 1.30f : 1.15f;
                        triggerPositiveMote = true;
                        if (leyMastery)
                            flow.TryConsumeAetherAt(attacker.Position, 0.20f);
                    }
                }
                else if (isRanged && (HasTraitName(attacker, "Ranger") || HasTraitName(attacker, "TM_Ranger")))
                {
                    if (attSample.Impurity1 >= 0.06f || attSample.Impurity2 >= 0.06f)
                    {
                        bool galeArrows = ActiveMasteryId(attacker, "rwom.tm_arrowstorm") == "gale_arrows";
                        mult *= galeArrows ? 1.22f : 1.12f;
                        triggerPositiveMote = true;
                    }
                }
                else if (isMelee && HasTraitName(attacker, "Paladin"))
                {
                    if (attSample.Impurity2 >= 0.08f && canSpark)
                    {
                        stamp.LastMightSparkTick = now;
                        RefundStamina(attacker, 0.04f);
                        flow.InjectAetherAt(attacker.Position, 0.16f, TMAetherImpurityRegistry.SlotAnimaGrace, 0.25f);
                        triggerPositiveMote = true;
                    }
                }
                else if (isMelee && HasTraitName(attacker, "DeathKnight"))
                {
                    if (attSample.Impurity0 >= 0.08f && canSpark)
                    {
                        stamp.LastMightSparkTick = now;
                        RefundStamina(attacker, 0.03f);
                        flow.InjectAetherAt(victim.Position, 0.18f, TMAetherImpurityRegistry.SlotNecrotic, 0.30f);
                        triggerPositiveMote = true;
                    }
                }
                else if (isMelee && HasTraitName(attacker, "TM_Monk"))
                {
                    if (attSample.Density >= 0.70f && canSpark)
                    {
                        stamp.LastMightSparkTick = now;
                        bool chiRes = ActiveMasteryId(attacker, "rwom.tm_dragonstrike") == "chi_resonance";
                        mult *= chiRes ? 1.20f : 1.10f;
                        RefundStamina(attacker, chiRes ? 0.05f : 0.025f);
                        triggerPositiveMote = true;
                    }
                }
                else if (HasTraitName(attacker, "TM_Psionic"))
                {
                    if (attSample.Impurity3 >= 0.06f && canSpark)
                    {
                        stamp.LastMightSparkTick = now;
                        bool voidSurge = ActiveMasteryId(attacker, "rwom.tm_psionicblast") == "void_surge";
                        mult *= voidSurge ? 1.24f : 1.14f;
                        triggerPositiveMote = true;
                    }
                }
                else if (isMelee && (HasTraitName(attacker, "TM_TheShadow") || HasTraitName(attacker, "Shadow")))
                {
                    if ((attSample.Impurity3 >= 0.06f || targetSlot == TMAetherImpurityRegistry.SlotVoidHaze) && canSpark)
                    {
                        stamp.LastMightSparkTick = now;
                        bool voidFang = ActiveMasteryId(attacker, "rwom.tm_shadowstrike") == "void_fang";
                        mult *= voidFang ? 1.25f : 1.14f;
                        flow.InjectAetherAt(victim.Position, 0.16f, TMAetherImpurityRegistry.SlotVoidHaze, 0.25f);
                        triggerPositiveMote = true;
                    }
                }
                else if (HasTraitName(attacker, "TM_Apothecary") && canSpark && attSample.Impurity2 >= 0.06f)
                {
                    stamp.LastMightSparkTick = now;
                    RefundStamina(attacker, 0.03f);
                    flow.InjectAetherAt(attacker.Position, 0.15f, TMAetherImpurityRegistry.SlotAnimaGrace, 0.25f);
                    triggerPositiveMote = true;
                }
                else if (isRanged && HasTraitName(attacker, "TM_SuperSoldier") && canSpark && attSample.Density >= 0.90f)
                {
                    stamp.LastMightSparkTick = now;
                    bool plasma = ActiveMasteryId(attacker, "rwom.tm_suppressingfire") == "plasma_jacket";
                    mult *= plasma ? 1.22f : 1.12f;
                    flow.TryConsumeAetherAt(attacker.Position, 0.12f);
                    triggerPositiveMote = true;
                }
                else if (HasTraitName(attacker, "TM_Commander") && canSpark && attSample.Density >= 0.80f)
                {
                    stamp.LastMightSparkTick = now;
                    RefundStamina(attacker, 0.03f);
                    triggerPositiveMote = true;
                }
                else if (HasTraitName(attacker, "Faceless") && canSpark && targetSlot != AetherAffinityCounters.SlotPure)
                {
                    stamp.LastMightSparkTick = now;
                    mult *= ActiveMasteryId(attacker, "rwom.tm_reversal") == "phase_echo" ? 1.20f : 1.10f;
                    triggerPositiveMote = true;
                }
                else if (HasTraitName(attacker, "TM_Wayfarer") && canSpark && attSample.Density >= 0.70f)
                {
                    stamp.LastMightSparkTick = now;
                    RefundStamina(attacker, 0.03f);
                    triggerPositiveMote = true;
                }
                else if (isMelee && canSpark)
                {
                    // Generic tag-based fallback for Kure / addon Might classes (e.g. Spellbreaker, Berserker, Reaper, Cleric/Keeper hybrids)
                    AetherAffinityTag? cTag = ResolveTagFromCustomClass(attacker);
                    if (cTag == AetherAffinityTag.Wild && attSample.Impurity1 >= 0.08f)
                    {
                        stamp.LastMightSparkTick = now;
                        mult *= 1.12f;
                        RefundStamina(attacker, 0.03f);
                        triggerPositiveMote = true;
                    }
                    else if (cTag == AetherAffinityTag.Anima && attSample.Impurity2 >= 0.08f)
                    {
                        stamp.LastMightSparkTick = now;
                        RefundStamina(attacker, 0.03f);
                        triggerPositiveMote = true;
                    }
                    else if (cTag == AetherAffinityTag.Necrotic && attSample.Impurity0 >= 0.08f)
                    {
                        stamp.LastMightSparkTick = now;
                        RefundStamina(attacker, 0.03f);
                        flow.InjectAetherAt(victim.Position, 0.14f, TMAetherImpurityRegistry.SlotNecrotic, 0.25f);
                        triggerPositiveMote = true;
                    }
                    else if (cTag == AetherAffinityTag.Void && targetSlot == TMAetherImpurityRegistry.SlotWildSurge)
                    {
                        stamp.LastMightSparkTick = now;
                        mult *= 1.15f;
                        triggerPositiveMote = true;
                    }
                }
            }

            if (!Mathf.Approximately(mult, 1f))
                dinfo.SetAmount(dinfo.Amount * Mathf.Clamp(mult, 0.75f, 1.60f));

            if (AetherTacticalCombatUtility.CanEmitLiveMapVisuals(victim.Map))
            {
                int now = Find.TickManager?.TicksGame ?? 0;
                if (triggerPositiveMote && AetherAffinityCounters.ShouldShowFeedback(victim.thingIDNumber, now, AetherAffinityCounters.FavorableFeedbackCooldownTicks))
                {
                    MoteMaker.ThrowText(
                        AetherTacticalCombatUtility.SafePawnVisualPos(victim) + new Vector3(0f, 0f, 0.65f),
                        victim.Map,
                        Tr("TM_Mote_AetherSynergy", "Resonance!"),
                        AetherAffinityCounters.ResolveSlotColor(attackSlot),
                        1.6f);
                }
                else if (triggerResistMote && AetherAffinityCounters.ShouldShowFeedback(victim.thingIDNumber, now, AetherAffinityCounters.ResistedFeedbackCooldownTicks))
                {
                    MoteMaker.ThrowText(
                        AetherTacticalCombatUtility.SafePawnVisualPos(victim) + new Vector3(0f, 0f, 0.65f),
                        victim.Map,
                        Tr("TM_Mote_AetherResisted", "Dampened"),
                        new Color(0.75f, 0.78f, 0.85f),
                        1.4f);
                }
            }
        }

        private static void RefundMana(Pawn pawn, float amount)
        {
            if (pawn == null || amount <= 0f) return;
            var mana = pawn.GetCompAbilityUserMagic()?.Mana;
            if (mana == null) return;
            float cap = Mathf.Max(mana.CurLevel, mana.MaxLevel);
            mana.CurLevel = Mathf.Min(cap, mana.CurLevel + amount);
        }

        private static void RefundStamina(Pawn pawn, float amount)
        {
            if (pawn == null || amount <= 0f) return;
            var stam = pawn.GetCompAbilityUserMight()?.Stamina;
            if (stam == null) return;
            float cap = Mathf.Max(stam.CurLevel, stam.MaxLevel);
            stam.CurLevel = Mathf.Min(cap, stam.CurLevel + amount);
        }

        private static string ActiveMasteryId(Pawn pawn, string spellId)
        {
            if (pawn == null || string.IsNullOrEmpty(spellId)) return null;
            string selected = SpellMastery.GetSelectedMastery(pawn, spellId);
            if (string.IsNullOrEmpty(selected)) return null;
            var c = SpellMastery.FindBySpellAndId(spellId, selected);
            return c != null && SpellMastery.Eligible(pawn, c, out _) ? selected : null;
        }

        // ==================== 3. ABILITY CAST MASTERY + OVERCHANNEL HOOKS ====================

        public static void NotifyAbilityCast(Pawn caster, TMAbilityDef def, IntVec3 targetCell, bool isMight)
        {
            if (!AetherFlowToggleUtility.IsEnabled || caster == null || !caster.Spawned || caster.Map == null || def == null)
                return;

            var flow = MapComponent_AetherFlow.For(caster.Map);
            if (flow == null) return;

            var castStamp = Stamps.GetValue(caster, _ => new PawnReactionStamp());
            castStamp.LastCastDef = def;
            castStamp.LastCastTick = Find.TickManager?.TicksGame ?? 0;

            IntVec3 cell = targetCell.IsValid && targetCell.InBounds(caster.Map) ? targetCell : caster.Position;
            LocalAetherCellSample casterSample = flow.SampleCell(caster.Position);
            bool overchannel = IsOverchannelActive(caster);

            if (overchannel)
            {
                float extraDrain = isMight ? 0.18f : 0.28f;
                flow.TryConsumeAetherAt(caster.Position, extraDrain);
                if (OverloadDef != null)
                {
                    float severity = casterSample.Density < 0.50f ? 0.09f : 0.045f;
                    AetherTacticalCombatUtility.AddOrAdjustHediffSafe(caster, OverloadDef, severity);
                }
                if (AetherTacticalCombatUtility.CanEmitLiveMapVisuals(caster.Map))
                {
                    int now = castStamp.LastCastTick;
                    if (now - castStamp.LastOverchannelMoteTick >= 90)
                    {
                        castStamp.LastOverchannelMoteTick = now;
                        MoteMaker.ThrowText(
                            AetherTacticalCombatUtility.SafePawnVisualPos(caster) + new Vector3(0f, 0f, 0.60f),
                            caster.Map,
                            Tr("TM_Mote_OverchannelOn", "Aether Overchannel"),
                            new Color(0.32f, 0.90f, 1.00f),
                            1.5f);
                    }
                }
            }

            // All Aether 3rd-branch mastery cast effects (verified via Eligible so tooltip & cast never desync)
            SpellMastery.Choice active = SpellMastery.ActiveChoiceForDef(caster, def);
            if (active != null && (active.Id == "palshield_bulwark" || active.Id == "bestow_vigour" || active.Id == "resonant_anthem" || active.Id == "gentle_ballad"))
            {
                if (active.Id == "palshield_bulwark")
                    HealthUtility.AdjustSeverity(caster, TorannMagicDefOf.TM_HediffShield, 0.20f);
                else if (active.Id == "bestow_vigour")
                {
                    Pawn tPawn = cell.GetFirstPawn(caster.Map) ?? caster;
                    if (tPawn.needs?.rest != null) tPawn.needs.rest.CurLevel += 0.15f;
                    if (tPawn.needs?.food != null) tPawn.needs.food.CurLevel += 0.10f;
                }
                else if (active.Id == "resonant_anthem")
                {
                    Pawn tPawn = cell.GetFirstPawn(caster.Map) ?? caster;
                    if (tPawn.needs?.joy != null) tPawn.needs.joy.CurLevel += 0.10f;
                    if (tPawn.needs?.rest != null) tPawn.needs.rest.CurLevel += 0.06f;
                }
                else if (active.Id == "gentle_ballad")
                {
                    Pawn tPawn = cell.GetFirstPawn(caster.Map) ?? caster;
                    tPawn.health?.hediffSet?.hediffs?.OfType<Hediff_Injury>().FirstOrDefault(h => h.CanHealNaturally())?.Heal(2f);
                }
                return;
            }
            bool hasDataEffect = active != null && (
                active.AetherBurstSlot >= 0 ||
                active.AetherConsume > 0f ||
                active.ManaRefundPct > 0f ||
                active.ManaRefundFlat > 0f ||
                active.StaminaRefund > 0f ||
                active.LeyThreshold > 0f);
            if (active == null || (!active.IsAetherBranch && !hasDataEffect)) return;

            int burstSlot = -1;
            float burstAmount = 0f;
            float burstStrength = 0.60f;
            bool burstAtCaster = false;
            float manaRefundPct = 0f;
            float staminaRefund = 0f;
            float consumeAtCaster = 0f;

            switch (active.Id)
            {
                case "wild_ignition": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "anima_sanctuary": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.70f; burstStrength = 0.80f; break;
                case "miasma_siphon": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.35f; burstStrength = 0.45f; if (casterSample.Impurity0 >= 0.06f) manaRefundPct = 0.15f; break;
                case "anima_surge": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "void_frost": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "storm_catalyst": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.72f; break;
                case "leyline_barrage": if (casterSample.Density >= 0.80f) manaRefundPct = 0.15f; break;
                case "seismic_rift": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.75f; burstStrength = 0.75f; break;
                case "aether_capacitor": consumeAtCaster = 0.25f; manaRefundPct = 0.10f; break;
                case "necrotic_boil": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "rift_anchor": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.62f; break;
                case "verdant_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "wild_conduit": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "solar_sanctuary": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.65f; burstStrength = 0.75f; break;
                case "void_dilation": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.65f; break;
                case "abyss_resonance": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "void_beckon": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "prismatic_flux": burstSlot = (castStamp.LastCastTick / 60) % 4; burstAmount = 0.70f; burstStrength = 0.78f; break;
                case "rune_conduit": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "anima_tempest": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.80f; burstStrength = 0.75f; break;
                case "anima_chorus": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.70f; burstAtCaster = true; if (casterSample.Density >= 0.85f) manaRefundPct = 0.06f; break;
                case "void_transmute": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "eclipse_veil": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "void_splitter": consumeAtCaster = 0.45f; break;
                case "gale_ribbon": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "leyline_round": consumeAtCaster = 0.20f; break;
                case "gale_arrows": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; break;
                case "chi_resonance": if (casterSample.Density >= 0.70f) staminaRefund = 0.04f; break;
                case "void_surge": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.60f; break;
                case "grave_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "anima_poultice": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.68f; break;
                case "void_fang": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.40f; burstStrength = 0.60f; break;
                case "ley_beacon": if (casterSample.Density >= 0.70f) staminaRefund = 0.03f; break;
                case "plasma_jacket": consumeAtCaster = 0.18f; break;
                case "phase_echo": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.40f; burstStrength = 0.55f; burstAtCaster = true; break;
                case "ley_meditation": if (casterSample.Density >= 0.60f) staminaRefund = 0.05f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.35f; burstStrength = 0.50f; burstAtCaster = true; break;
                case "firebolt_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "fireclaw_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "firestorm_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.85f; burstStrength = 0.78f; break;
                case "raise_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.65f; burstStrength = 0.70f; break;
                case "deathmark_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "fog_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.80f; burstStrength = 0.75f; break;
                case "consume_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.55f; burstStrength = 0.68f; burstAtCaster = true; break;
                case "massconsume_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.75f; burstStrength = 0.74f; break;
                case "corpseexp_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.70f; burstStrength = 0.75f; break;
                case "innerfire_ley":
                case "dismiss_miasma":
                case "lich_miasma":
                case "soothe_void":
                case "shadow_ley":
                    return;
                case "frostray_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.65f; break;
                case "snowball_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "icebolt_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.64f; break;
                case "rainmaker_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "amp_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.68f; burstAtCaster = true; if (casterSample.Impurity1 >= 0.05f) manaRefundPct = 0.15f; break;
                case "lcloud_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.75f; burstStrength = 0.74f; break;
                case "lstorm_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.85f; burstStrength = 0.78f; break;
                case "teleport_ley": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "blink_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "summon_ley": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "fold_ley": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.75f; burstStrength = 0.74f; burstAtCaster = true; break;
                case "stoneskin_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "dispel_ward_ley":
                case "dismiss_sprites_ley":
                case "shatter_wild":
                case "technobit_ley":
                    return;
                case "encase_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.70f; break;
                case "sprites_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "hammer_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "sentinel_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.60f; break;
                case "techwpn_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "nanostim_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "techshield_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "sabotage_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "overdrive_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "orbital_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.80f; burstStrength = 0.76f; break;
                case "bloodgift_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.55f; burstStrength = 0.68f; burstAtCaster = true; break;
                case "bfb_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "bloodshield_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "rend_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "bloodmoon_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.85f; burstStrength = 0.78f; break;
                case "minion_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "dismiss_minion_void":
                case "totems_ley":
                    return;
                case "pylon_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.65f; break;
                case "mine_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "poppi_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.70f; break;
                case "poison_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "beguile_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.65f; break;
                case "regen_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "cure_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "regrow_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "call_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.65f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "toteml_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "toteme_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "totemh_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "enrage_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "hex_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "hexpain_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "hexcrit_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "hexmind_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "wolves_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "guardian_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "dismiss_guard_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "lightlance_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "lightburst_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "lightskip_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "lightskipmass_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "lightskipglobal_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.70f; burstStrength = 0.74f; burstAtCaster = true; break;
                case "refraction_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "sol_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "sol_light_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "sol_eq_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; if (casterSample.Density >= 0.80f) manaRefundPct = 0.08f; break;
                case "prediction_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "alterfate_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.65f; burstStrength = 0.72f; burstAtCaster = true; break;
                case "reversetime_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "stasis_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.70f; burstStrength = 0.75f; break;
                case "timemark_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "recall_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.70f; burstAtCaster = true; if (casterSample.Density >= 0.80f) manaRefundPct = 0.10f; break;
                case "pray_anima": return;
                case "palshield_anima":
                    burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; burstAtCaster = true;
                    if (casterSample.Density >= 0.80f)
                        caster.health?.hediffSet?.hediffs?.OfType<Hediff_Injury>().FirstOrDefault(h => h.CanHealNaturally())?.Heal(4f);
                    break;
                case "valiant_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.70f; if (casterSample.Density >= 0.80f) manaRefundPct = 0.08f; break;
                case "overwhelm_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.65f; burstStrength = 0.72f; burstAtCaster = true; break;
                case "holywrath_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.80f; burstStrength = 0.78f; break;
                case "advheal_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "healcircle_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.75f; burstStrength = 0.75f; break;
                case "bestow_anima":
                    burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f;
                    if (flow.SampleCell(cell).Density >= 0.80f)
                        cell.GetFirstPawn(caster.Map)?.health?.hediffSet?.hediffs?.OfType<Hediff_Injury>().FirstOrDefault(h => h.CanHealNaturally())?.Heal(5f);
                    break;
                case "resurrect_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.90f; burstStrength = 0.82f; break;
                case "bardtr_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "entertain_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "lullaby_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "battlehymn_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "enchbody_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "enchaura_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "transmute_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "enchstone_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "disstone_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "enchwpn_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "diswpn_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "shape_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.68f; burstAtCaster = true; break;
                case "shapedw_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "nightshade_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "veil_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "soulbond_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "shadowcall_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "shadowstep_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "dominate_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "repulsion_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "scorn_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "psyshock_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "summondemon_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.85f; burstStrength = 0.80f; break;
                case "spposs_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "spdrain_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "distort_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "spanimal_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.65f; burstStrength = 0.70f; break;
                case "sprally_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.65f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "spstorm_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.75f; burstStrength = 0.75f; break;
                case "ctrlstorm_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "golemancy_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "runecarve_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "branding_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "bsiphon_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "bfitness_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "bemotion_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "bvital_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "bprot_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "baware_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "disbrand_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "sigsurge_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "sigdrain_ley": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "diswall_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "empathy_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "mindkill_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.65f; burstStrength = 0.72f; burstAtCaster = true; break;
                case "suppaura_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "harvestp_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "incitep_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "symbiosis_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "fadeemo_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "elemice_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "elemfire_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "chaos_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.72f; burstAtCaster = true; break;
                case "wclear_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.68f; burstAtCaster = true; break;
                case "wwarm_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "wcool_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.65f; burstStrength = 0.70f; burstAtCaster = true; break;
                case "wfallout_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.70f; burstStrength = 0.74f; burstAtCaster = true; break;
                case "waurora_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.75f; burstStrength = 0.76f; burstAtCaster = true; break;
                case "wsovereign_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.90f; burstStrength = 0.82f; burstAtCaster = true; break;

                // Batch 7 — Might classes: Apothecary, Bladedancer, Commander, DeathKnight, Faceless, FieldMedic, Gladiator, Monk, Psionic, Ranger, Sniper, SuperSoldier, Wanderer, Wayfarer
                case "herbalist_yield":
                    HealthUtility.AdjustSeverity(caster, TorannMagicDefOf.TM_ApothecaryHerbsHD, 5f);
                    break;
                case "herbalist_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "poisonflask_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.60f; burstStrength = 0.70f; break;
                case "elixir_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "fireflask_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "clarity_lucid":
                    RefundMana(caster, 0.10f);
                    break;
                case "clarity_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "bliss_serene":
                    RefundStamina(caster, 0.08f);
                    break;
                case "bliss_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "antitoxin_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "goldenhr_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.75f; burstStrength = 0.75f; burstAtCaster = true; break;

                case "bladefocus_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; burstAtCaster = true; break;
                case "bladeart_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; burstAtCaster = true; break;
                case "seismic_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "phasestk_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; break;

                case "prov_aura_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "task_aura_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.05f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "cmd_aura_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "moveout_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "htl_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.06f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "workcrew_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.05f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; break;
                case "rally_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.06f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "opevac_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.08f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "opaid_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.70f; burstStrength = 0.74f; break;

                case "shroud_malice":
                    HealthUtility.AdjustSeverity(caster, TorannMagicDefOf.TM_HateHD, 8f);
                    break;
                case "shroud_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "spite_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "lifesteal_siphon":
                    HealthUtility.AdjustSeverity(caster, TorannMagicDefOf.TM_HateHD, 6f);
                    break;
                case "lifesteal_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.50f; burstStrength = 0.65f; burstAtCaster = true; break;
                case "graveblade_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.65f; burstStrength = 0.72f; break;

                case "disguise_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; burstAtCaster = true; break;
                case "mimic_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "transpose_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "possess_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.70f; burstStrength = 0.74f; break;
                case "faceecho_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.65f; break;

                case "medsup_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "emerg_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "medigel_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "combatdrug_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;

                case "sprint_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; burstAtCaster = true; break;
                case "fortitude_iron": staminaRefund = 0.05f; break;
                case "fortitude_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.06f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "grapple_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "cleave_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "gladman_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "gladsweep_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; break;

                case "chi_focus":
                    HealthUtility.AdjustSeverity(caster, TorannMagicDefOf.TM_ChiHD, 8f);
                    break;
                case "chi_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "chiburst_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "mob_temper":
                    HealthUtility.AdjustSeverity(caster, TorannMagicDefOf.TM_ChiHD, 6f);
                    break;
                case "mob_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "tiger_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "thunderstk_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "palmseal_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "meridian_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.75f; burstStrength = 0.76f; burstAtCaster = true; break;

                case "psiaug_focus":
                    HealthUtility.AdjustSeverity(caster, TorannMagicDefOf.TM_PsionicHD, 8f);
                    break;
                case "psiaug_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "psibar_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "psibarp_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "psidash_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "psistorm_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.70f; burstStrength = 0.74f; break;
                case "crucible_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.70f; burstStrength = 0.74f; break;

                case "rangertr_keen": staminaRefund = 0.04f; break;
                case "rangertr_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; burstAtCaster = true; break;
                case "bowtr_draw": staminaRefund = 0.04f; break;
                case "bowtr_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; burstAtCaster = true; break;
                case "ptrap_miasma": burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.50f; burstStrength = 0.65f; break;
                case "afriend_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "rbreak_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "safetrail_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; break;

                case "sniperfocus_aim": staminaRefund = 0.04f; break;
                case "sniperfocus_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.05f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "disshot_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "antiarmor_ley": consumeAtCaster = 0.20f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "sslc_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; burstAtCaster = true; break;
                case "frac_ley": consumeAtCaster = 0.18f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "aimed_ley": consumeAtCaster = 0.18f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; break;
                case "open_ley": consumeAtCaster = 0.25f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.70f; break;

                case "pistolsp_snap": staminaRefund = 0.04f; break;
                case "pistolsp_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.05f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "pwhip_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "riflesp_steady": staminaRefund = 0.04f; break;
                case "riflesp_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.05f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "mk203_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.65f; burstStrength = 0.72f; break;
                case "shotgunsp_choke": staminaRefund = 0.04f; break;
                case "shotgunsp_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.05f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "buckshot_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.68f; break;
                case "breach_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.70f; burstStrength = 0.74f; break;
                case "cqc_brutal": staminaRefund = 0.05f; break;
                case "cqc_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "firstaid_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "mortar_salvo": staminaRefund = 0.08f; break;
                case "mortar_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.70f; burstStrength = 0.74f; burstAtCaster = true; break;
                case "fdress_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;

                case "wcraft_ley": if (casterSample.Density >= 0.65f) manaRefundPct = 0.25f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "cantrip_ley": if (casterSample.Density >= 0.65f) manaRefundPct = 0.25f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "wfcraft_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "ftrain_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;

                // Batch 8: Artifacts, Blade Career, StandaloneWithSkills, Sustained, Weather Mage, Brands, Standalone & Dismiss
                case "convict_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.85f; burstStrength = 0.78f; break;
                case "wfury_ley": consumeAtCaster = 0.25f; burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.90f; burstStrength = 0.82f; burstAtCaster = true; break;
                case "bpass_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "b7s_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.80f; burstStrength = 0.76f; burstAtCaster = true; break;

                case "expl_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 1.10f; burstStrength = 0.88f; break;
                case "taunt_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "shieldo_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; break;

                case "grepair_frugal": staminaRefund = 0.05f; break;
                case "grepair_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "inheal_frugal": staminaRefund = 0.05f; break;
                case "inheal_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "hblow_frugal": staminaRefund = 0.06f; break;
                case "hblow_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "sback_frugal": staminaRefund = 0.05f; break;
                case "sback_ley": if (casterSample.Density >= 0.65f) staminaRefund = 0.06f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "tskin_frugal": staminaRefund = 0.06f; break;
                case "tskin_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "ffocus_frugal": staminaRefund = 0.05f; break;
                case "ffocus_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "bfury_frugal": staminaRefund = 0.08f; break;
                case "bfury_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.70f; burstAtCaster = true; break;

                case "mbrand_frugal": RefundMana(caster, 0.04f); break;
                case "mbrand_ley": consumeAtCaster = 0.12f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.60f; burstAtCaster = true; break;
                case "abrand_frugal": RefundMana(caster, 0.04f); break;
                case "abrand_ley": consumeAtCaster = 0.12f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.60f; burstAtCaster = true; break;

                case "heater_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "cooler_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "abreeze_ley": consumeAtCaster = 0.15f; burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "pnode_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "sunlight_wide": RefundMana(caster, 0.06f); break;
                case "sunlight_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "dryg_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.62f; break;
                case "wetg_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.62f; break;
                case "chbat_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; break;
                case "smoke_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "ext_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "emp_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "xmana_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "smana_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "mshield_frugal": RefundMana(caster, 0.05f); break;
                case "mshield_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "abarrier_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "flight_frugal": RefundMana(caster, 0.04f); break;
                case "flight_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "flands_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "smend_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "caut_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; break;
                case "teachm_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "teachf_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "blur_frugal": RefundMana(caster, 0.04f); break;
                case "blur_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.62f; burstAtCaster = true; break;
                case "bmind_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.60f; burstStrength = 0.68f; break;
                case "ddevil_frugal": RefundMana(caster, 0.06f); break;
                case "ddevil_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "mreprog_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.50f; burstStrength = 0.64f; break;
                case "abolt_ley": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "tknife_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.45f; burstStrength = 0.60f; break;
                case "pommel_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.45f; burstStrength = 0.60f; break;
                case "ltrap_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "invis_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; burstAtCaster = true; break;
                case "mlight_frugal": RefundMana(caster, 0.04f); break;
                case "mlight_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "legion_frugal": staminaRefund = 0.08f; break;
                case "legion_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.50f; burstStrength = 0.64f; burstAtCaster = true; break;
                case "tstk_gale": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "ignite_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "sfreeze_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "discord_frugal": RefundMana(caster, 0.05f); break;
                case "discord_void": burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "mward_frugal": RefundMana(caster, 0.05f); break;
                case "mward_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.40f; burstStrength = 0.58f; burstAtCaster = true; break;
                case "hshield_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.66f; break;
                case "astorm_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.70f; burstStrength = 0.72f; burstAtCaster = true; break;

                case "disheat_refund": RefundMana(caster, 0.04f); break;
                case "disheat_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.35f; burstStrength = 0.55f; burstAtCaster = true; break;
                case "discool_refund": RefundMana(caster, 0.04f); break;
                case "discool_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.35f; burstStrength = 0.55f; burstAtCaster = true; break;
                case "disbreeze_refund": RefundMana(caster, 0.04f); break;
                case "disbreeze_ley": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.35f; burstStrength = 0.55f; burstAtCaster = true; break;
                case "disnode_refund": RefundMana(caster, 0.04f); break;
                case "disnode_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.35f; burstStrength = 0.55f; burstAtCaster = true; break;
                case "dissun_refund": RefundMana(caster, 0.04f); break;
                case "dissun_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.35f; burstStrength = 0.55f; burstAtCaster = true; break;
                case "disflands_refund": RefundMana(caster, 0.04f); break;
                case "disflands_anima": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.35f; burstStrength = 0.55f; burstAtCaster = true; break;
                case "disltrap_refund": RefundMana(caster, 0.04f); break;
                case "disltrap_wild": burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.35f; burstStrength = 0.55f; burstAtCaster = true; break;
            }

            // Data-driven runtime execution for Kure (and any future data-driven) mastery choices
            if (burstSlot < 0 && active.AetherBurstSlot >= 0 && active.AetherBurstAmount > 0f)
            {
                burstSlot = active.AetherBurstSlot;
                burstAmount = active.AetherBurstAmount;
                burstStrength = active.AetherBurstStrength;
                burstAtCaster = active.AetherAtCaster;
            }
            if (active.AetherConsume > 0f)
                consumeAtCaster = Mathf.Max(consumeAtCaster, active.AetherConsume);
            if (active.ManaRefundPct > 0f)
                manaRefundPct = Mathf.Max(manaRefundPct, active.ManaRefundPct);
            if (active.StaminaRefund > 0f)
                staminaRefund = Mathf.Max(staminaRefund, active.StaminaRefund);
            if (active.ManaRefundFlat > 0f)
                RefundMana(caster, active.ManaRefundFlat);
            if (active.LeyThreshold > 0f && casterSample.Density >= active.LeyThreshold)
            {
                if (active.LeyManaRefundPct > 0f)
                    manaRefundPct = Mathf.Max(manaRefundPct, active.LeyManaRefundPct);
                if (active.LeyStaminaRefund > 0f)
                    staminaRefund = Mathf.Max(staminaRefund, active.LeyStaminaRefund);
            }

            IntVec3 effectCell = burstAtCaster ? caster.Position : cell;
            if (burstSlot >= 0 && burstAmount > 0f)
                flow.InjectAetherAt(effectCell, burstAmount, burstSlot, burstStrength);
            if (consumeAtCaster > 0f)
                flow.TryConsumeAetherAt(caster.Position, consumeAtCaster);
            if (manaRefundPct > 0f)
                RefundMana(caster, def.manaCost * manaRefundPct);
            if (staminaRefund > 0f)
                RefundStamina(caster, staminaRefund);

            if (active.IsAetherBranch && AetherTacticalCombatUtility.CanEmitLiveMapVisuals(caster.Map))
            {
                Color fxColor = burstSlot >= 0 ? AetherAffinityCounters.ResolveSlotColor(burstSlot) : new Color(0.45f, 0.90f, 1.00f);
                Vector3 fxPos = effectCell.ToVector3Shifted();
                FleckMaker.ThrowMicroSparks(fxPos, caster.Map);
                MoteMaker.ThrowText(fxPos + new Vector3(0f, 0f, 0.45f), caster.Map, ShortMasteryLabel(active.Id) + "!", fxColor, 1.7f);
            }
        }

        public static string ShortMasteryLabel(string choiceId)
        {
            if (string.IsNullOrEmpty(choiceId)) return string.Empty;
            string full = Tr("TM_Mastery_" + choiceId, choiceId.Replace('_', ' '));
            int paren = full.IndexOf(" (", StringComparison.Ordinal);
            return paren > 0 ? full.Substring(0, paren).Trim() : full;
        }

        // ==================== 4. TOOLTIP / INSPECT HELPER ====================

        public static string BuildTooltipLine(Pawn pawn, TMAbilityDef def, bool isMight)
        {
            if (!AetherFlowToggleUtility.IsEnabled || def == null) return string.Empty;
            AetherAffinityTag tag = ResolveTagForAbility(def, pawn);
            string tagName = GetTagLabel(tag);
            string hex = ColorUtility.ToHtmlStringRGB(GetTagColor(tag));
            string line = Tr("TM_AetherTag_Tooltip", "<color=#{0}>Aether Tag: {1}</color> — {2}", hex, tagName, GetTagReactionShort(tag));

            if (pawn != null)
            {
                SpellMastery.Choice active = SpellMastery.ActiveChoiceForDef(pawn, def);
                if (active != null)
                    line += "\n" + Tr("TM_AetherMastery_Tooltip", "Mastery: {0}", Tr("TM_Mastery_" + active.Id, active.Id));
            }
            return line;
        }

        private static bool HasTraitName(Pawn pawn, string traitDefName)
        {
            var traits = pawn?.story?.traits?.allTraits;
            if (traits == null) return false;
            for (int i = 0; i < traits.Count; i++)
            {
                var td = traits[i]?.def;
                if (td != null && string.Equals(td.defName, traitDefName, StringComparison.OrdinalIgnoreCase) && !traits[i].Suppressed)
                    return true;
            }
            return false;
        }

        // ==================== 5. GIZMO TOGGLE + DEV QUICK MASTERY MENU ====================

        public sealed class Command_AetherOverchannel : Command_Toggle
        {
            private readonly Pawn pawn;

            public Command_AetherOverchannel(Pawn pawn)
            {
                this.pawn = pawn;
                int pct = 0;
                if (pawn.Spawned && pawn.Map != null)
                {
                    var flow = MapComponent_AetherFlow.For(pawn.Map);
                    if (flow != null)
                        pct = Mathf.RoundToInt(flow.SampleCell(pawn.Position).Density * 100f);
                }
                defaultLabel = Tr("TM_Overchannel_Label", "Aether Overchannel ({0}%)", pct);
                bool isMage = TM_Calc.IsMagicUser(pawn);
                defaultDesc = isMage
                    ? Tr("TM_Overchannel_DescMage", "Draw ambient Aether to cast faster and harder: -30% personal Mana cost and +20% spell power (when local density >= 35%), at the cost of deeper Aether suction and slight Arcane Overload buildup.")
                    : Tr("TM_Overchannel_DescMight", "Channel ambient Aether into combat strikes: -20% Stamina cost, +18% damage, and stronger Aether Cleave (when local density >= 55%), at the cost of local Aether drain and slight Arcane Overload buildup.");
                icon = TexCommand.DesirePower;
                isActive = () => IsOverchannelActive(pawn);
                toggleAction = () => SetOverchannel(pawn, !IsOverchannelActive(pawn));
            }

            public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions
            {
                get
                {
                    if (!Prefs.DevMode || pawn == null)
                        yield break;

                    foreach (var choice in SpellMastery.AllChoices)
                    {
                        var localChoice = choice;
                        TMAbilityDef ab = localChoice.Ability;
                        if (ab == null) continue;
                        if (!SpellMastery.OwnsAbility(pawn, ab, localChoice.Domain)) continue;
                        bool current = SpellMastery.GetSelectedMastery(pawn, localChoice.Spell) == localChoice.Id;
                        string lbl = $"[Dev] {ab.LabelCap}: {Tr("TM_Mastery_" + localChoice.Id, localChoice.Id)}" + (current ? " ✓" : "");
                        yield return new FloatMenuOption(lbl, () => SpellMastery.SetSelectedMastery(pawn, localChoice.Spell, localChoice.Id));
                    }
                }
            }
        }

        internal static void ApplyKureExplosionRadius(Thing instigator, ref float radius)
        {
            if (radius <= 0f || !(instigator is Pawn caster) || !AetherFlowToggleUtility.IsEnabled)
                return;
            if (!Stamps.TryGetValue(caster, out var stamp) || stamp.LastCastDef == null)
                return;
            int curTick = Find.TickManager?.TicksGame ?? 0;
            if (curTick - stamp.LastCastTick > 180)
                return;
            var active = SpellMastery.ActiveChoiceForDef(caster, stamp.LastCastDef);
            if (active == null || active.Number < KureSpellMastery.BaseNumber)
                return;
            if (!Mathf.Approximately(active.RadiusFactor, 1f))
                radius = Mathf.Clamp(radius * active.RadiusFactor, 0.5f, 25f);
        }
    }

    [HarmonyPatch]
    public static class Patch_GenExplosion_DoExplosion_KureMasteryRadius
    {
        public static System.Reflection.MethodBase TargetMethod()
        {
            foreach (var m in AccessTools.GetDeclaredMethods(typeof(GenExplosion)))
            {
                if (m.Name != nameof(GenExplosion.DoExplosion)) continue;
                var ps = m.GetParameters();
                if (ps.Length >= 5 && ps[2].ParameterType == typeof(float) && ps[4].ParameterType == typeof(Thing))
                    return m;
            }
            return null;
        }

        public static void Prefix(ref float radius, Thing instigator)
        {
            AetherClassSynergy.ApplyKureExplosionRadius(instigator, ref radius);
        }
    }

    [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetGizmos))]
    public static class Patch_Pawn_GetGizmos_AetherOverchannel
    {
        public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> values, Pawn __instance)
        {
            if (values != null)
            {
                foreach (Gizmo g in values)
                    yield return g;
            }

            if (__instance != null
                && __instance.IsColonistPlayerControlled
                && __instance.Spawned
                && AetherClassSynergy.CanUseOverchannel(__instance))
            {
                yield return new AetherClassSynergy.Command_AetherOverchannel(__instance);
            }
        }
    }
}
