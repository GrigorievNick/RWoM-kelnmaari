using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic.AetherFlow
{
    /// <summary>
    /// XML-extensible definition for a magical miasma / essence dissolved in and transported by
    /// the local 1:1 viscous Aether flow and planetary Leyline currents.
    /// </summary>
    public class TMAetherImpurityDef : Def
    {
        /// <summary>
        /// Fast solver channel slot (0..3 for the four core channels:
        /// 0 = Necrotic Miasma, 1 = Wild Surge, 2 = Anima Grace, 3 = Void Haze).
        /// Addon defs with slotIndex &lt; 0 or &gt;= 4 are dynamically assigned slots 4, 5, 6, ...
        /// </summary>
        public int slotIndex = -1;

        /// <summary>
        /// Optional crystal ThingDef defName produced when CompAetherCrystallizer condenses this impurity.
        /// </summary>
        public string crystalDefName;

        /// <summary>
        /// Multiplier applied to decayPerStep when the cell is roofed (default 0.35 preserves core miasma behavior;
        /// elemental ethers typically use 1.0 so they disperse quickly indoors once their source is removed).
        /// </summary>
        public float indoorDecayScale = 0.35f;

        /// <summary>
        /// Optional colorblind-safe overlay/streamline colors for dynamic addon channels.
        /// </summary>
        public bool hasColorblindColors = false;
        public Color colorblindOverlayColor = new Color(0.55f, 0.78f, 0.95f, 0.65f);
        public Color colorblindStreamlineColor = new Color(0.75f, 0.92f, 1.00f, 0.88f);

        public Color overlayColor = new Color(0.55f, 0.85f, 0.95f, 0.65f);
        public Color streamlineColor = new Color(0.75f, 0.92f, 1.00f, 0.85f);

        /// <summary>
        /// Optional opposing TMAetherImpurityDef defName that mutually annihilates on contact
        /// (e.g. TM_Impurity_AnimaGrace &lt;-&gt; TM_Impurity_NecroticMiasma).
        /// </summary>
        public string annihilatesWithDefName;
        public float annihilationRate = 0.42f;

        /// <summary>Natural dissipation per fluid step (0..1).</summary>
        public float decayPerStep = 0.004f;

        /// <summary>Relative syrupy drag multiplier (1.0 = standard viscous aether).</summary>
        public float viscosityFactor = 1.0f;

        /// <summary>Whether Aether Grate filters block this impurity while letting pure mana pass.</summary>
        public bool harmfulFilterable = true;

        /// <summary>Minimum cell concentration (0..1) required before pawn exposure effects trigger.</summary>
        public float minExposureDensity = 0.20f;
        public float severityPerInterval = 0.045f;

        public HediffDef livingExposureHediff;
        public HediffDef undeadExposureHediff;

        /// <summary>Direct spell/ability damage offset at 100% impurity concentration.</summary>
        public float arcaneDmgBonusAtFull = 0f;

        /// <summary>Direct mana regeneration multiplier offset at 100% impurity concentration.</summary>
        public float manaRegenBonusAtFull = 0f;

        /// <summary>True if this impurity heals undead pawns instead of harming them.</summary>
        public bool healsUndead = false;

        /// <summary>True if this impurity accelerates nearby plant growth and natural wound healing.</summary>
        public bool blessesNatureAndHealing = false;

        /// <summary>True if this impurity aggravates Mana Allergy and triggers Arcane Overload faster.</summary>
        public bool volatileOverload = false;

        /// <summary>True if this impurity empowers Blood / Warlock / Shadow / Chaos disciplines.</summary>
        public bool empowersDarkDisciplines = false;
    }

    public static class TMAetherImpurityRegistry
    {
        public const int CoreChannelCount = 4;
        public const int SlotNecrotic = 0;
        public const int SlotWildSurge = 1;
        public const int SlotAnimaGrace = 2;
        public const int SlotVoidHaze = 3;

        private static readonly List<TMAetherImpurityDef> slotsList = new List<TMAetherImpurityDef>(8);
        private static readonly Dictionary<string, int> slotByDefName = new Dictionary<string, int>(StringComparer.Ordinal);
        private static readonly List<TMAetherImpurityDef> manualDynamicDefs = new List<TMAetherImpurityDef>();
        private static int[] annihilatesWithSlot = new int[CoreChannelCount];
        private static float[] annihilationRates = new float[CoreChannelCount];
        private static bool initialized;
        private static bool hasLoadedDefs;

        public static int ChannelCount
        {
            get
            {
                EnsureInitialized();
                return slotsList.Count;
            }
        }

        public static int DynamicChannelCount
        {
            get
            {
                EnsureInitialized();
                return Mathf.Max(0, slotsList.Count - CoreChannelCount);
            }
        }

        private static bool IsCoreDefName(string defName)
        {
            return defName == "TM_Impurity_NecroticMiasma"
                || defName == "TM_Impurity_WildSurge"
                || defName == "TM_Impurity_AnimaGrace"
                || defName == "TM_Impurity_VoidHaze";
        }

        public static void EnsureInitialized()
        {
            var list = DefDatabase<TMAetherImpurityDef>.AllDefsListForReading;
            bool defsAvailable = list != null && list.Count > 0;
            if (initialized && slotsList.Count >= CoreChannelCount && (hasLoadedDefs || !defsAvailable))
                return;

            slotsList.Clear();
            slotByDefName.Clear();
            for (int i = 0; i < CoreChannelCount; i++)
                slotsList.Add(null);

            var extras = new List<TMAetherImpurityDef>();
            if (defsAvailable)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var d = list[i];
                    if (d == null) continue;
                    if (d.slotIndex >= 0 && d.slotIndex < CoreChannelCount && (IsCoreDefName(d.defName) || slotsList[d.slotIndex] == null))
                    {
                        if (slotsList[d.slotIndex] == null || IsCoreDefName(d.defName))
                            slotsList[d.slotIndex] = d;
                    }
                    else
                    {
                        extras.Add(d);
                    }
                }
            }

            // Headless test fallbacks when XML Defs have not been loaded into DefDatabase yet
            slotsList[SlotNecrotic] ??= new TMAetherImpurityDef
            {
                defName = "TM_Impurity_NecroticMiasma",
                label = "necrotic miasma",
                slotIndex = SlotNecrotic,
                crystalDefName = "TM_ManaCrystal_Necrotic",
                overlayColor = new Color(0.26f, 0.82f, 0.52f, 0.65f),
                streamlineColor = new Color(0.42f, 0.95f, 0.64f, 0.88f),
                annihilatesWithDefName = "TM_Impurity_AnimaGrace",
                harmfulFilterable = true,
                healsUndead = true,
                decayPerStep = 0.00045f
            };
            slotsList[SlotWildSurge] ??= new TMAetherImpurityDef
            {
                defName = "TM_Impurity_WildSurge",
                label = "wild aether",
                slotIndex = SlotWildSurge,
                crystalDefName = "TM_ManaCrystal_Wild",
                overlayColor = new Color(0.82f, 0.32f, 1.00f, 0.68f),
                streamlineColor = new Color(0.92f, 0.56f, 1.00f, 0.92f),
                harmfulFilterable = true,
                volatileOverload = true,
                arcaneDmgBonusAtFull = 0.35f,
                manaRegenBonusAtFull = 0.25f,
                decayPerStep = 0.00060f
            };
            slotsList[SlotAnimaGrace] ??= new TMAetherImpurityDef
            {
                defName = "TM_Impurity_AnimaGrace",
                label = "anima grace",
                slotIndex = SlotAnimaGrace,
                crystalDefName = "TM_ManaCrystal_Anima",
                overlayColor = new Color(0.35f, 0.92f, 0.84f, 0.60f),
                streamlineColor = new Color(0.62f, 1.00f, 0.92f, 0.90f),
                annihilatesWithDefName = "TM_Impurity_NecroticMiasma",
                harmfulFilterable = false,
                blessesNatureAndHealing = true,
                manaRegenBonusAtFull = 0.20f,
                decayPerStep = 0.00050f
            };
            slotsList[SlotVoidHaze] ??= new TMAetherImpurityDef
            {
                defName = "TM_Impurity_VoidHaze",
                label = "void haze",
                slotIndex = SlotVoidHaze,
                crystalDefName = "TM_ManaCrystal_Void",
                overlayColor = new Color(0.80f, 0.18f, 0.32f, 0.66f),
                streamlineColor = new Color(0.96f, 0.34f, 0.48f, 0.90f),
                harmfulFilterable = true,
                empowersDarkDisciplines = true,
                arcaneDmgBonusAtFull = 0.25f,
                decayPerStep = 0.00048f
            };

            // Include any programmatically registered dynamic defs (e.g. headless regression tests)
            for (int i = 0; i < manualDynamicDefs.Count; i++)
            {
                var md = manualDynamicDefs[i];
                if (md != null && !string.IsNullOrEmpty(md.defName) && !extras.Exists(e => e.defName == md.defName))
                    extras.Add(md);
            }

            // Sort dynamic addon defs deterministically so slot indices stay stable across runs
            extras.Sort((a, b) =>
            {
                int ka = a.slotIndex >= CoreChannelCount ? a.slotIndex : int.MaxValue;
                int kb = b.slotIndex >= CoreChannelCount ? b.slotIndex : int.MaxValue;
                int cmp = ka.CompareTo(kb);
                if (cmp != 0) return cmp;
                return string.Compare(a.defName, b.defName, StringComparison.Ordinal);
            });

            for (int i = 0; i < CoreChannelCount; i++)
            {
                var d = slotsList[i];
                if (d != null && !string.IsNullOrEmpty(d.defName))
                    slotByDefName[d.defName] = i;
            }

            for (int i = 0; i < extras.Count; i++)
            {
                var d = extras[i];
                if (d == null || string.IsNullOrEmpty(d.defName) || slotByDefName.ContainsKey(d.defName))
                    continue;
                int assigned = slotsList.Count;
                slotsList.Add(d);
                slotByDefName[d.defName] = assigned;
            }

            RebuildAnnihilationTable();
            hasLoadedDefs = defsAvailable;
            initialized = true;
        }

        private static void RebuildAnnihilationTable()
        {
            int count = slotsList.Count;
            annihilatesWithSlot = new int[count];
            annihilationRates = new float[count];
            for (int i = 0; i < count; i++)
            {
                annihilatesWithSlot[i] = -1;
                annihilationRates[i] = 0f;
            }
            for (int i = 0; i < count; i++)
            {
                var d = slotsList[i];
                if (d == null || string.IsNullOrEmpty(d.annihilatesWithDefName)) continue;
                if (slotByDefName.TryGetValue(d.annihilatesWithDefName, out int opp) && opp != i)
                {
                    annihilatesWithSlot[i] = opp;
                    annihilationRates[i] = Mathf.Clamp01(d.annihilationRate);
                }
            }
        }

        /// <summary>
        /// Programmatically registers a dynamic impurity def (primarily for headless tests without XML loading).
        /// </summary>
        public static int RegisterDynamicDef(TMAetherImpurityDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.defName)) return -1;
            if (!manualDynamicDefs.Exists(d => d.defName == def.defName))
                manualDynamicDefs.Add(def);
            initialized = false;
            EnsureInitialized();
            return GetSlotIndex(def.defName);
        }

        public static void ClearManualDynamicDefsForTesting()
        {
            manualDynamicDefs.Clear();
            ResetCache();
        }

        public static void ResetCache()
        {
            initialized = false;
            hasLoadedDefs = false;
            slotsList.Clear();
            slotByDefName.Clear();
        }

        public static TMAetherImpurityDef GetSlot(int slot)
        {
            EnsureInitialized();
            return (uint)slot < (uint)slotsList.Count ? slotsList[slot] : null;
        }

        public static int GetSlotIndex(string defName)
        {
            if (string.IsNullOrEmpty(defName)) return -1;
            EnsureInitialized();
            return slotByDefName.TryGetValue(defName, out int slot) ? slot : -1;
        }

        public static string GetDefName(int slot)
        {
            return GetSlot(slot)?.defName;
        }

        public static int GetAnnihilationPartner(int slot, out float rate)
        {
            EnsureInitialized();
            if ((uint)slot < (uint)annihilatesWithSlot.Length)
            {
                rate = annihilationRates[slot];
                return annihilatesWithSlot[slot];
            }
            rate = 0f;
            return -1;
        }

        public static bool UseColorblindPalette =>
            ModOptions.Settings.Instance != null && ModOptions.Settings.Instance.aetherColorblindPalette;

        /// <summary>
        /// Returns the overlay tint for an impurity slot, switching to Okabe-Ito colorblind-safe hues
        /// (Vermilion-Orange Necrotic, Indigo-Violet Wild Surge, Ice-White Sky Anima, Amber-Ochre Void)
        /// when Colorblind Mode is enabled.
        /// </summary>
        public static Color GetEffectiveOverlayColor(int slot, bool? colorblindOverride = null)
        {
            bool cb = colorblindOverride ?? UseColorblindPalette;
            if (cb)
            {
                switch (slot)
                {
                    case SlotNecrotic: return new Color(0.92f, 0.42f, 0.02f, 0.74f);   // Okabe-Ito Vermilion-Orange (L=0.50, B=0.02)
                    case SlotWildSurge: return new Color(0.72f, 0.44f, 0.98f, 0.74f);  // High-Blue Periwinkle-Violet (L=0.54, B=0.98)
                    case SlotAnimaGrace: return new Color(0.52f, 0.92f, 1.00f, 0.70f); // Brilliant Ice-White Sky (L=0.84, B=1.00)
                    case SlotVoidHaze: return new Color(0.20f, 0.15f, 0.34f, 0.80f);   // Deep Obsidian-Slate Void (L=0.17, B=0.34)
                    default:
                        var d = GetSlot(slot);
                        if (d != null && d.hasColorblindColors) return d.colorblindOverlayColor;
                        if (d != null) return d.overlayColor;
                        return new Color(0.55f, 0.78f, 0.95f, 0.65f);
                }
            }
            return GetSlot(slot)?.overlayColor ?? new Color(0.55f, 0.85f, 0.95f, 0.65f);
        }

        public static Color GetEffectiveStreamlineColor(int slot, bool? colorblindOverride = null)
        {
            bool cb = colorblindOverride ?? UseColorblindPalette;
            if (cb)
            {
                switch (slot)
                {
                    case SlotNecrotic: return new Color(1.00f, 0.54f, 0.06f, 0.95f);   // Bright Vermilion-Orange
                    case SlotWildSurge: return new Color(0.80f, 0.58f, 1.00f, 0.95f);  // Bright Periwinkle-Violet
                    case SlotAnimaGrace: return new Color(0.82f, 0.98f, 1.00f, 0.95f); // Brilliant Ice-White Sky
                    case SlotVoidHaze: return new Color(0.76f, 0.78f, 0.90f, 0.95f);   // Crisp Silver-Slate Void
                    default:
                        var d = GetSlot(slot);
                        if (d != null && d.hasColorblindColors) return d.colorblindStreamlineColor;
                        if (d != null) return d.streamlineColor;
                        return new Color(0.75f, 0.92f, 1.00f, 0.88f);
                }
            }
            return GetSlot(slot)?.streamlineColor ?? new Color(0.75f, 0.92f, 1.00f, 0.88f);
        }
    }
}
