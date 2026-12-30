using System;
using System.Collections.Generic;
using RimWorld;
using TorannMagic.TMDefs;
using UnityEngine;
using Verse;

namespace TorannMagic.ColonyAtlas
{
    [StaticConstructorOnStartup]
    public static class TM_BiomeAndIdeologyDefSync
    {
        private static readonly string[] MageNullifiedThoughts =
        {
            "TM_KilledMage_Abhorrent_Social",
            "TM_KilledMage_Abhorrent_Mood",
            "TM_KilledMage_Know_Abhorrent_Mood",
            "TM_MagicUse_Abhorrent_Social",
            "TM_MagicUse_Know_Abhorrent_Mood",
            "TM_MagesInColony_Abhorrent_Mood",
            "TM_MagesInColonySlave_Abhorrent_Mood",
            "TM_IsMage_Abhorrent_Social",
            "TM_MagesInColony_Disapprove_Mood",
            "TM_IsMage_Disapprove_Social",
            "TM_MagicUse_Venerated_Social"
        };

        static TM_BiomeAndIdeologyDefSync()
        {
            try
            {
                SyncVegetatedBiomesForTreeOfKnowledge();
                SyncCustomMageIdeologyNullifiers();
            }
            catch (Exception ex)
            {
                Log.Warning("[RWoM] TM_BiomeAndIdeologyDefSync encountered an error: " + ex);
            }
        }

        public static int SyncVegetatedBiomesForTreeOfKnowledge(IEnumerable<BiomeDef> biomes = null, ThingDef treeDef = null)
        {
            ThingDef tree = treeDef ?? DefDatabase<ThingDef>.GetNamedSilentFail("TM_TreeOfKnowledge");
            if (tree == null) return 0;

            IEnumerable<BiomeDef> list = biomes ?? DefDatabase<BiomeDef>.AllDefsListForReading;
            int added = 0;
            foreach (BiomeDef biome in list)
            {
                if (biome == null || !biome.implemented || !biome.canBuildBase || biome.impassable || biome.inVacuum)
                {
                    continue;
                }
                if (biome.plantDensity < 0.25f || biome.wildPlants == null || biome.wildPlants.Count == 0)
                {
                    continue;
                }
                bool alreadyPresent = false;
                bool hasAnyTreeOrTallPlant = false;
                for (int i = 0; i < biome.wildPlants.Count; i++)
                {
                    BiomePlantRecord rec = biome.wildPlants[i];
                    if (rec?.plant == null) continue;
                    if (rec.plant == tree)
                    {
                        alreadyPresent = true;
                        break;
                    }
                    if (rec.plant.plant != null && (rec.plant.plant.IsTree || biome.plantDensity >= 0.4f))
                    {
                        hasAnyTreeOrTallPlant = true;
                    }
                }
                if (alreadyPresent || !hasAnyTreeOrTallPlant)
                {
                    continue;
                }
                float commonality = Mathf.Clamp(biome.plantDensity * 0.015f, 0.004f, 0.012f);
                biome.wildPlants.Add(new BiomePlantRecord
                {
                    plant = tree,
                    commonality = commonality
                });
                added++;
            }
            return added;
        }

        public static int SyncCustomMageIdeologyNullifiers()
        {
            return SyncCustomMageIdeologyNullifiers(null, null);
        }

        public static int SyncCustomMageIdeologyNullifiers(IEnumerable<TM_CustomClass> customClasses, IEnumerable<ThoughtDef> thoughts)
        {
            if (thoughts == null && !ModsConfig.IdeologyActive) return 0;

            IEnumerable<TM_CustomClass> sourceClasses = customClasses
                ?? DefDatabase<TM_CustomClassDef>.GetNamedSilentFail("TM_CustomClasses")?.customClasses
                ?? TM_ClassUtility.CustomClasses;

            List<KeyValuePair<TraitDef, int>> extraMageTraits = new List<KeyValuePair<TraitDef, int>>();
            if (sourceClasses != null)
            {
                foreach (TM_CustomClass cc in sourceClasses)
                {
                    if (cc == null || !cc.isMage || cc.classTrait == null) continue;
                    if (!TryResolveTraitDegree(cc.classTrait, cc.traitDegree, out int resolvedDegree)) continue;
                    var entry = new KeyValuePair<TraitDef, int>(cc.classTrait, resolvedDegree);
                    if (!extraMageTraits.Contains(entry))
                    {
                        extraMageTraits.Add(entry);
                    }
                }
            }

            List<ThoughtDef> targetThoughts = new List<ThoughtDef>();
            if (thoughts != null)
            {
                foreach (ThoughtDef thought in thoughts)
                {
                    if (thought != null) targetThoughts.Add(thought);
                }
            }
            else
            {
                for (int i = 0; i < MageNullifiedThoughts.Length; i++)
                {
                    ThoughtDef thought = DefDatabase<ThoughtDef>.GetNamedSilentFail(MageNullifiedThoughts[i]);
                    if (thought != null) targetThoughts.Add(thought);
                }
            }

            int updated = 0;
            for (int i = 0; i < targetThoughts.Count; i++)
            {
                ThoughtDef thought = targetThoughts[i];
                updated += NormalizeDegreeLessNullifyingTraits(thought);

                for (int j = 0; j < extraMageTraits.Count; j++)
                {
                    TraitDef trait = extraMageTraits[j].Key;
                    int degree = extraMageTraits[j].Value;

                    // Precept.GetTip() resolves TraitDef.DataAtDegree(req.degree.GetValueOrDefault()).
                    // ThoughtDef.nullifyingTraits produces TraitRequirement entries with degree == null,
                    // which causes DataAtDegree(0) errors for traits lacking degree 0 (e.g. Kure degree-4 classes).
                    if (degree == 0 && HasDegree(trait, 0))
                    {
                        if (thought.nullifyingTraits == null)
                        {
                            thought.nullifyingTraits = new List<TraitDef>();
                        }
                        if (!thought.nullifyingTraits.Contains(trait))
                        {
                            thought.nullifyingTraits.Add(trait);
                            updated++;
                        }
                    }
                    else if (AddNullifyingTraitDegree(thought, trait, degree))
                    {
                        updated++;
                    }
                }
            }
            return updated;
        }

        private static bool HasDegree(TraitDef trait, int degree)
        {
            if (trait?.degreeDatas == null) return false;
            for (int i = 0; i < trait.degreeDatas.Count; i++)
            {
                TraitDegreeData dd = trait.degreeDatas[i];
                if (dd != null && dd.degree == degree)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool TryResolveTraitDegree(TraitDef trait, int requestedDegree, out int resolvedDegree)
        {
            resolvedDegree = 0;
            if (trait?.degreeDatas == null || trait.degreeDatas.Count == 0) return false;
            if (HasDegree(trait, requestedDegree))
            {
                resolvedDegree = requestedDegree;
                return true;
            }
            for (int i = 0; i < trait.degreeDatas.Count; i++)
            {
                TraitDegreeData dd = trait.degreeDatas[i];
                if (dd != null)
                {
                    resolvedDegree = dd.degree;
                    return true;
                }
            }
            return false;
        }

        private static bool AddNullifyingTraitDegree(ThoughtDef thought, TraitDef trait, int degree)
        {
            if (thought == null || trait == null) return false;
            if (thought.nullifyingTraitDegrees == null)
            {
                thought.nullifyingTraitDegrees = new List<TraitRequirement>();
            }
            for (int i = 0; i < thought.nullifyingTraitDegrees.Count; i++)
            {
                TraitRequirement existing = thought.nullifyingTraitDegrees[i];
                if (existing != null && existing.def == trait && existing.degree == degree)
                {
                    return false;
                }
            }
            thought.nullifyingTraitDegrees.Add(new TraitRequirement
            {
                def = trait,
                degree = degree
            });
            return true;
        }

        private static int NormalizeDegreeLessNullifyingTraits(ThoughtDef thought)
        {
            if (thought?.nullifyingTraits == null || thought.nullifyingTraits.Count == 0) return 0;
            int updated = 0;
            for (int i = thought.nullifyingTraits.Count - 1; i >= 0; i--)
            {
                TraitDef existing = thought.nullifyingTraits[i];
                if (existing?.degreeDatas == null || existing.degreeDatas.Count == 0 || HasDegree(existing, 0))
                {
                    continue;
                }
                thought.nullifyingTraits.RemoveAt(i);
                for (int d = 0; d < existing.degreeDatas.Count; d++)
                {
                    TraitDegreeData dd = existing.degreeDatas[d];
                    if (dd != null && AddNullifyingTraitDegree(thought, existing, dd.degree))
                    {
                        updated++;
                    }
                }
            }
            return updated;
        }
    }
}
