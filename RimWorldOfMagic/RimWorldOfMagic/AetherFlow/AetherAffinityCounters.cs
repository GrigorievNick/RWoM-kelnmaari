using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace TorannMagic.AetherFlow
{
    /// <summary>
    /// Zero-allocation soft affinity counter triangle for Aether Realms, Bestiary, Bastion and Elemental Aether:
    ///   Anima  > Necrotic (1.35x / 0.75x)
    ///   Void   > Wild     (1.35x / 0.75x)
    ///   Wild   > Pure     (1.35x / 0.75x)
    ///   Might (physical) > Void (1.25x)
    /// No hard immunities — every build stays viable while rewarding counter-play.
    /// </summary>
    public static class AetherAffinityCounters
    {
        public const int SlotPure = -1;
        public const float AdvantageMultiplier = 1.35f;
        public const float DisadvantageMultiplier = 0.75f;
        public const float MightVsVoidMultiplier = 1.25f;

        public const int FavorableFeedbackCooldownTicks = 30;
        public const int ResistedFeedbackCooldownTicks = 45;
        private const int MaxFeedbackEntries = 256;

        private static readonly Dictionary<int, int> feedbackCooldowns = new Dictionary<int, int>(64);

        public static float EvaluateDamageMultiplier(int attackSlot, int targetSlot, bool isPhysicalMight)
        {
            if (isPhysicalMight)
            {
                return targetSlot == TMAetherImpurityRegistry.SlotVoidHaze ? MightVsVoidMultiplier : 1.0f;
            }

            switch (attackSlot)
            {
                case TMAetherImpurityRegistry.SlotAnimaGrace:
                    if (targetSlot == TMAetherImpurityRegistry.SlotNecrotic) return AdvantageMultiplier;
                    break;
                case TMAetherImpurityRegistry.SlotNecrotic:
                    if (targetSlot == TMAetherImpurityRegistry.SlotAnimaGrace) return DisadvantageMultiplier;
                    break;
                case TMAetherImpurityRegistry.SlotVoidHaze:
                    if (targetSlot == TMAetherImpurityRegistry.SlotWildSurge) return AdvantageMultiplier;
                    break;
                case TMAetherImpurityRegistry.SlotWildSurge:
                    if (targetSlot == TMAetherImpurityRegistry.SlotVoidHaze) return DisadvantageMultiplier;
                    if (targetSlot == SlotPure) return AdvantageMultiplier;
                    break;
                case SlotPure:
                    if (targetSlot == TMAetherImpurityRegistry.SlotWildSurge) return DisadvantageMultiplier;
                    break;
            }
            return 1.0f;
        }

        public static int ResolveAttackSlotFromDamage(DamageInfo dinfo, out bool isPhysicalMight)
        {
            isPhysicalMight = false;
            string dn = dinfo.Def?.defName;
            if (!string.IsNullOrEmpty(dn))
            {
                if (dn.IndexOf("Shadow", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Void", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Chaos", StringComparison.OrdinalIgnoreCase) >= 0)
                    return TMAetherImpurityRegistry.SlotVoidHaze;
                if (dn.IndexOf("Toxin", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Necro", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Decay", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Rot", StringComparison.OrdinalIgnoreCase) >= 0)
                    return TMAetherImpurityRegistry.SlotNecrotic;
                if (dn.IndexOf("Electr", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Lightning", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("EMP", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Wild", StringComparison.OrdinalIgnoreCase) >= 0)
                    return TMAetherImpurityRegistry.SlotWildSurge;
                if (dn.IndexOf("Holy", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Light", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Anima", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Purif", StringComparison.OrdinalIgnoreCase) >= 0)
                    return TMAetherImpurityRegistry.SlotAnimaGrace;
                if (dn.IndexOf("Arcane", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Frost", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Ice", StringComparison.OrdinalIgnoreCase) >= 0
                    || dn.IndexOf("Mana", StringComparison.OrdinalIgnoreCase) >= 0)
                    return SlotPure;
            }

            if (dinfo.Def != null && !dinfo.Def.isRanged && dinfo.Instigator is Pawn p)
            {
                try
                {
                    if (TM_Calc.IsMightUser(p) || !TM_Calc.IsMagicUser(p))
                        isPhysicalMight = true;
                }
                catch
                {
                    isPhysicalMight = true;
                }
                return SlotPure;
            }

            if (dinfo.Def != null && dinfo.Def.armorCategory != null && dinfo.Def.armorCategory.defName == "Sharp")
            {
                isPhysicalMight = true;
                return SlotPure;
            }

            return SlotPure;
        }

        public static Color ResolveSlotColor(int slot)
        {
            switch (slot)
            {
                case TMAetherImpurityRegistry.SlotAnimaGrace: return new Color(0.22f, 0.88f, 0.66f);
                case TMAetherImpurityRegistry.SlotWildSurge:  return new Color(0.76f, 0.34f, 1.00f);
                case TMAetherImpurityRegistry.SlotNecrotic:   return new Color(0.32f, 0.82f, 0.34f);
                case TMAetherImpurityRegistry.SlotVoidHaze:   return new Color(0.90f, 0.20f, 0.42f);
                default:                                      return new Color(0.30f, 0.78f, 1.00f);
            }
        }

        public static bool ShouldShowFeedback(int thingId, int nowTick, int cooldownTicks)
        {
            if (feedbackCooldowns.Count > MaxFeedbackEntries)
                feedbackCooldowns.Clear();

            if (feedbackCooldowns.TryGetValue(thingId, out int readyAt) && nowTick >= 0 && nowTick < readyAt)
                return false;

            feedbackCooldowns[thingId] = nowTick + Math.Max(1, cooldownTicks);
            return true;
        }

        public static void ClearFeedbackCache() => feedbackCooldowns.Clear();
    }
}
