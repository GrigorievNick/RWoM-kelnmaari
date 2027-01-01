using System;
using System.Collections.Generic;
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
                            attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(galeMastery ? 0.05f : 0.03f);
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
                        attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.04f);
                        flow.InjectAetherAt(attacker.Position, 0.16f, TMAetherImpurityRegistry.SlotAnimaGrace, 0.25f);
                        triggerPositiveMote = true;
                    }
                }
                else if (isMelee && HasTraitName(attacker, "DeathKnight"))
                {
                    if (attSample.Impurity0 >= 0.08f && canSpark)
                    {
                        stamp.LastMightSparkTick = now;
                        attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.03f);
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
                        attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(chiRes ? 0.05f : 0.025f);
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
                    attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.03f);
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
                    attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.03f);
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
                    attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.03f);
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
                        attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.03f);
                        triggerPositiveMote = true;
                    }
                    else if (cTag == AetherAffinityTag.Anima && attSample.Impurity2 >= 0.08f)
                    {
                        stamp.LastMightSparkTick = now;
                        attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.03f);
                        triggerPositiveMote = true;
                    }
                    else if (cTag == AetherAffinityTag.Necrotic && attSample.Impurity0 >= 0.08f)
                    {
                        stamp.LastMightSparkTick = now;
                        attacker.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.03f);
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

        private static string ActiveMasteryId(Pawn pawn, string spellId)
        {
            if (pawn == null || string.IsNullOrEmpty(spellId)) return null;
            string selected = SpellMastery.GetSelectedMastery(pawn, spellId);
            if (string.IsNullOrEmpty(selected)) return null;
            for (int i = 0; i < SpellMastery.Choices.Length; i++)
            {
                var c = SpellMastery.Choices[i];
                if (c.Spell == spellId && c.Id == selected)
                    return SpellMastery.Eligible(pawn, c, out _) ? selected : null;
            }
            return null;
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
            if (active == null || !active.IsAetherBranch) return;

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
                case "anima_chorus": burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.60f; burstStrength = 0.70f; burstAtCaster = true; break;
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
                case "uni_aether":
                {
                    AetherAffinityTag uTag = ResolveTagForAbility(def, caster);
                    if (uTag == AetherAffinityTag.Wild) { burstSlot = TMAetherImpurityRegistry.SlotWildSurge; burstAmount = 0.55f; burstStrength = 0.68f; }
                    else if (uTag == AetherAffinityTag.Anima) { burstSlot = TMAetherImpurityRegistry.SlotAnimaGrace; burstAmount = 0.55f; burstStrength = 0.68f; }
                    else if (uTag == AetherAffinityTag.Necrotic) { burstSlot = TMAetherImpurityRegistry.SlotNecrotic; burstAmount = 0.55f; burstStrength = 0.68f; }
                    else if (uTag == AetherAffinityTag.Void) { burstSlot = TMAetherImpurityRegistry.SlotVoidHaze; burstAmount = 0.55f; burstStrength = 0.68f; }
                    else if (uTag == AetherAffinityTag.Physical) { consumeAtCaster = 0.25f; if (casterSample.Density >= 0.60f) staminaRefund = 0.03f; }
                    else { if (casterSample.Density >= 0.60f) manaRefundPct = 0.12f; }
                    break;
                }
            }

            IntVec3 effectCell = burstAtCaster ? caster.Position : cell;
            if (burstSlot >= 0 && burstAmount > 0f)
                flow.InjectAetherAt(effectCell, burstAmount, burstSlot, burstStrength);
            if (consumeAtCaster > 0f)
                flow.TryConsumeAetherAt(caster.Position, consumeAtCaster);
            if (manaRefundPct > 0f)
                caster.GetCompAbilityUserMagic()?.Mana?.GainNeed(def.manaCost * manaRefundPct);
            if (staminaRefund > 0f)
                caster.GetCompAbilityUserMight()?.Stamina?.GainNeed(staminaRefund);

            if (AetherTacticalCombatUtility.CanEmitLiveMapVisuals(caster.Map))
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

                    foreach (var choice in SpellMastery.Choices)
                    {
                        var localChoice = choice;
                        TMAbilityDef ab = localChoice.Ability;
                        if (ab == null) continue;
                        if (localChoice.Domain == DisciplineDomain.Magic && !TM_Calc.IsMagicUser(pawn)) continue;
                        if (localChoice.Domain == DisciplineDomain.Might && !TM_Calc.IsMightUser(pawn)) continue;
                        bool current = SpellMastery.GetSelectedMastery(pawn, localChoice.Spell) == localChoice.Id;
                        string lbl = $"[Dev] {ab.LabelCap}: {Tr("TM_Mastery_" + localChoice.Id, localChoice.Id)}" + (current ? " ✓" : "");
                        yield return new FloatMenuOption(lbl, () => SpellMastery.SetSelectedMastery(pawn, localChoice.Spell, localChoice.Id));
                    }
                }
            }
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
