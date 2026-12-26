using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic.Odyssey
{
    internal static class MagicalGravEngineCompatibility
    {
        internal const string MagicExtenderDefName = "TM_MagicalGravExtender";

        internal static bool IsSupportFacilityDef(ThingDef def)
        {
            List<StatModifier> offsets = def?.GetCompProperties<CompProperties_GravshipFacility>()?.statOffsets;
            if (offsets == null) return false;
            for (int i = 0; i < offsets.Count; i++)
            {
                if (offsets[i].stat == StatDefOf.SubstructureSupport && offsets[i].value != 0f)
                    return true;
            }
            return false;
        }

        internal static bool IsEngineCompatibleWithFacilityDef(ThingDef facilityDef, Building_GravEngine engine)
        {
            if (engine == null || !engine.Spawned) return false;
            bool magicEngine = engine is Building_MagicalGravEngine;
            bool magicExtender = facilityDef?.defName == MagicExtenderDefName;
            if (magicExtender) return magicEngine;
            if (IsSupportFacilityDef(facilityDef)) return !magicEngine;
            return true;
        }

        internal static bool HasCompatibleEngineInRange(ThingDef facilityDef, IntVec3 loc, Map map, float maxDistance)
        {
            if (facilityDef == null || map == null) return false;
            bool magicExtender = facilityDef.defName == MagicExtenderDefName;

            if (!magicExtender && ThingDefOf.GravEngine != null)
            {
                List<Thing> vanillaEngines = map.listerThings?.ThingsOfDef(ThingDefOf.GravEngine);
                if (vanillaEngines != null)
                {
                    for (int i = 0; i < vanillaEngines.Count; i++)
                    {
                        if (vanillaEngines[i] is Building_GravEngine engine
                            && IsEngineCompatibleWithFacilityDef(facilityDef, engine)
                            && loc.InHorDistOf(engine.Position, maxDistance))
                            return true;
                    }
                }
            }

            IEnumerable<Building_GravEngine> colonistEngines = map.listerBuildings?.AllBuildingsColonistOfClass<Building_GravEngine>();
            if (colonistEngines != null)
            {
                foreach (Building_GravEngine engine in colonistEngines)
                {
                    if (engine is Building_MagicalGravEngine
                        && IsEngineCompatibleWithFacilityDef(facilityDef, engine)
                        && loc.InHorDistOf(engine.Position, maxDistance))
                        return true;
                }
            }
            return false;
        }
    }

    [HarmonyPatch]
    public static class MagicalGravEngineFacilityPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(CompAffectedByFacilities), nameof(CompAffectedByFacilities.CanLinkTo));
            yield return AccessTools.Method(typeof(CompAffectedByFacilities), nameof(CompAffectedByFacilities.IsFacilityActive));
        }
        // Check activity as well as linking: old saves and optional mods can supply links directly.
        public static bool Prefix(CompAffectedByFacilities __instance, Thing facility, ref bool __result)
        {
            bool magicExtender = facility?.def?.defName == "TM_MagicalGravExtender";
            bool magicEngine = __instance.parent is Building_MagicalGravEngine;
            bool supportFacility = facility?.TryGetComp<CompFacility>()?.Props.statOffsets?
                .Any(s => s.stat == StatDefOf.SubstructureSupport && s.value != 0f) == true;
            if ((magicExtender && !magicEngine) || (magicEngine && supportFacility && !magicExtender))
            {
                __result = false;
                return false;
            }
            return true;
        }
    }
}

namespace TorannMagic.Odyssey
{
    [HarmonyPatch(typeof(RimWorld.GravshipUtility), nameof(RimWorld.GravshipUtility.GetPlayerGravEngine_NewTemp))]
    public static class MagicalGravEngineMapLookupPatch
    {
        public static void Postfix(Map map, ref Building_GravEngine __result)
        {
            if (__result is Building_MagicalGravEngine && __result.Faction?.IsPlayer != true) __result = null;
            if (__result != null || !ModsConfig.OdysseyActive || map == null) return;
            __result = Building_MagicalGravEngine.FindPlayerEngineOnMap(map);
        }
    }

    [HarmonyPatch(typeof(RimWorld.GravshipUtility), nameof(RimWorld.GravshipUtility.PlayerHasGravEngine), new System.Type[0])]
    public static class MagicalGravEngineWorldLookupPatch
    {
        public static void Postfix(ref bool __result)
        {
            if (__result || !ModsConfig.OdysseyActive) return;
            __result = Building_MagicalGravEngine.PlayerHasWorldEngine();
        }
    }
}

namespace TorannMagic.Odyssey
{
    [HarmonyPatch(typeof(CompGravshipFacility), nameof(CompGravshipFacility.CanBeActive), MethodType.Getter)]
    public static class MagicalGravEngineFacilityActivityPatch
    {
        public static void Postfix(CompGravshipFacility __instance, ref bool __result)
        {
            if (!__result || __instance.Props.statOffsets?.Any(s => s.stat == StatDefOf.SubstructureSupport && s.value != 0f) != true) return;
            bool magicExtender = __instance.parent.def.defName == "TM_MagicalGravExtender";
            if (__instance.engine != null)
            {
                if ((__instance.engine is Building_MagicalGravEngine) != magicExtender) __result = false;
                return;
            }
            // Native footprint validity asks CanBeActive even before a facility has a link.
            // Only a compatible nearby hull may activate that footprint.
            __result = __instance.parent.Map.listerBuildings.AllBuildingsColonistOfClass<Building_GravEngine>()
                .Any(engine => (engine is Building_MagicalGravEngine) == magicExtender &&
                    __instance.parent.Position.InHorDistOf(engine.Position, __instance.Props.maxDistance) &&
                    (__instance.Props.onlyRequiresLooseConnection ? engine.LooselyConnectedToGravEngine(__instance.parent) : engine.OnValidSubstructure(__instance.parent)));
        }
    }

    [HarmonyPatch(typeof(SubstructureGrid), nameof(SubstructureGrid.DrawSubstructureFootprint))]
    public static class MagicalGravEngineFootprintPatch
    {
        private static int lastFrame = -1;
        private static Map lastMap;
        private static readonly List<IntVec3> tmpEngineCells = new List<IntVec3>();
        private static readonly HashSet<IntVec3> tmpEngineCellsSet = new HashSet<IntVec3>();
        private static readonly List<IntVec3> tmpFootprintCells = new List<IntVec3>();
        private static readonly HashSet<IntVec3> tmpFootprintCellsSet = new HashSet<IntVec3>();

        public static void Postfix(List<IntVec3> extraCells, Thing thingToExclude)
        {
            if (!ModsConfig.OdysseyActive) return;
            Map map = Find.CurrentMap;
            if (map == null) return;
            int frame = Time.frameCount;
            if (frame == lastFrame && map == lastMap) return;
            lastFrame = frame;
            lastMap = map;

            bool drewAny = false;
            IEnumerable<Building_GravEngine> engines = map.listerBuildings?.AllBuildingsColonistOfClass<Building_GravEngine>();
            if (engines != null)
            {
                foreach (Building_GravEngine engine in engines)
                {
                    if (engine is not Building_MagicalGravEngine magic || !magic.Spawned)
                        continue;
                    drewAny = true;

                    tmpEngineCells.Clear();
                    tmpEngineCellsSet.Clear();
                    tmpFootprintCells.Clear();
                    tmpFootprintCellsSet.Clear();

                    if (magic != thingToExclude)
                    {
                        CompSubstructureFootprint footprint = magic.TryGetComp<CompSubstructureFootprint>();
                        if (footprint != null)
                        {
                            foreach (IntVec3 c in GenRadial.RadialCellsAround(magic.Position, footprint.Props.radius, useCenter: true))
                            {
                                if (c.InBounds(map) && !c.Fogged(map) && tmpEngineCellsSet.Add(c))
                                    tmpEngineCells.Add(c);
                            }
                            GenDraw.DrawFieldEdges(tmpEngineCells, GravshipUtility.ConnectedSubstructureColor);
                        }
                    }

                    CompAffectedByFacilities affected = magic.AffectedByFacilities;
                    if (affected != null)
                    {
                        List<Thing> linked = affected.LinkedFacilitiesListForReading;
                        for (int j = 0; j < linked.Count; j++)
                        {
                            Thing fac = linked[j];
                            if (fac == null || fac == thingToExclude || !fac.TryGetComp(out CompSubstructureFootprint comp) || !comp.Valid)
                                continue;
                            foreach (IntVec3 c in GenRadial.RadialCellsAround(fac.Position, comp.Props.radius, useCenter: true))
                            {
                                if (c.InBounds(map) && !c.Fogged(map) && !tmpEngineCellsSet.Contains(c) && tmpFootprintCellsSet.Add(c))
                                    tmpFootprintCells.Add(c);
                            }
                        }
                    }

                    if (extraCells != null)
                    {
                        for (int j = 0; j < extraCells.Count; j++)
                        {
                            IntVec3 c = extraCells[j];
                            if (c.InBounds(map) && !c.Fogged(map) && !tmpEngineCellsSet.Contains(c) && tmpFootprintCellsSet.Add(c))
                                tmpFootprintCells.Add(c);
                        }
                    }

                    if (tmpFootprintCells.Count > 0)
                        GenDraw.DrawFieldEdges(tmpFootprintCells, GravshipUtility.ConnectedSubstructureColor, null, tmpEngineCellsSet);
                }
            }

            if (!drewAny && extraCells != null && extraCells.Count > 0)
            {
                bool hasVanillaEngine = ThingDefOf.GravEngine != null
                    && (map.listerThings?.ThingsOfDef(ThingDefOf.GravEngine)?.Count ?? 0) > 0;
                if (!hasVanillaEngine)
                    GenDraw.DrawFieldEdges(extraCells, GravshipUtility.ConnectedSubstructureColor);
            }
        }
    }

    [HarmonyPatch(typeof(SubstructureGrid), nameof(SubstructureGrid.DrawSubstructureCountOnGUI))]
    public static class MagicalGravEngineSubstructureCountPatch
    {
        private static int lastFrame = -1;
        private static Map lastMap;

        public static void Postfix()
        {
            if (!ModsConfig.OdysseyActive) return;
            Map map = Find.CurrentMap;
            if (map == null) return;
            int frame = Time.frameCount;
            if (frame == lastFrame && map == lastMap) return;
            lastFrame = frame;
            lastMap = map;

            IEnumerable<Building_GravEngine> engines = map.listerBuildings?.AllBuildingsColonistOfClass<Building_GravEngine>();
            if (engines == null) return;
            foreach (Building_GravEngine engine in engines)
            {
                if (engine is not Building_MagicalGravEngine magic || !magic.Spawned)
                    continue;
                int count = magic.AllConnectedSubstructure.Count;
                float support = magic.GetStatValue(StatDefOf.SubstructureSupport);
                Widgets.DrawStringOnMap(magic.DrawPos.MapToUIPosition(), $"{count}/{support}", Color.white);
            }
        }
    }

    [HarmonyPatch(typeof(PlaceWorker_InRangeOfGravEngine), nameof(PlaceWorker_InRangeOfGravEngine.AllowsPlacing))]
    public static class MagicalGravEnginePlacementRangePatch
    {
        public static bool Prefix(BuildableDef checkingDef, IntVec3 loc, Map map, ref AcceptanceReport __result)
        {
            if (!ModsConfig.OdysseyActive || map == null || checkingDef is not ThingDef thingDef)
                return true;

            CompProperties_GravshipFacility props = thingDef.GetCompProperties<CompProperties_GravshipFacility>();
            if (props == null)
                return true;

            bool magicExtender = thingDef.defName == MagicalGravEngineCompatibility.MagicExtenderDefName;
            // Ordinary support extenders keep vanilla's exact GravEngine-only check.
            if (!magicExtender && MagicalGravEngineCompatibility.IsSupportFacilityDef(thingDef))
                return true;

            if (MagicalGravEngineCompatibility.HasCompatibleEngineInRange(thingDef, loc, map, props.maxDistance))
            {
                __result = AcceptanceReport.WasAccepted;
                return false;
            }

            __result = "MessageMustBePlacedInRangeOfGravEngine".Translate();
            return false;
        }
    }

    [HarmonyPatch(typeof(PlaceWorker_InRangeOfGravEngine), nameof(PlaceWorker_InRangeOfGravEngine.DrawGhost))]
    public static class MagicalGravEnginePlacementGhostPatch
    {
        public static bool Prefix(ThingDef def, IntVec3 center)
        {
            if (!ModsConfig.OdysseyActive || def == null) return true;
            if (def.defName != MagicalGravEngineCompatibility.MagicExtenderDefName) return true;

            Map map = Find.CurrentMap;
            CompProperties_GravshipFacility props = def.GetCompProperties<CompProperties_GravshipFacility>();
            if (map == null || props == null) return false;

            IEnumerable<Building_GravEngine> engines = map.listerBuildings?.AllBuildingsColonistOfClass<Building_GravEngine>();
            if (engines != null)
            {
                Vector3 from = center.ToVector3Shifted();
                foreach (Building_GravEngine engine in engines)
                {
                    if (engine is Building_MagicalGravEngine magic && magic.Spawned)
                    {
                        SimpleColor color = center.InHorDistOf(magic.Position, props.maxDistance) ? SimpleColor.Green : SimpleColor.Red;
                        GenDraw.DrawLineBetween(from, magic.TrueCenter(), color);
                    }
                }
            }
            return false;
        }

        public static void Postfix(ThingDef def, IntVec3 center)
        {
            if (!ModsConfig.OdysseyActive || def == null) return;
            if (def.defName == MagicalGravEngineCompatibility.MagicExtenderDefName) return;
            if (MagicalGravEngineCompatibility.IsSupportFacilityDef(def)) return;

            Map map = Find.CurrentMap;
            CompProperties_GravshipFacility props = def.GetCompProperties<CompProperties_GravshipFacility>();
            if (map == null || props == null) return;

            IEnumerable<Building_GravEngine> engines = map.listerBuildings?.AllBuildingsColonistOfClass<Building_GravEngine>();
            if (engines == null) return;

            Vector3 from = center.ToVector3Shifted();
            foreach (Building_GravEngine engine in engines)
            {
                if (engine is Building_MagicalGravEngine magic && magic.Spawned)
                {
                    SimpleColor color = center.InHorDistOf(magic.Position, props.maxDistance) ? SimpleColor.Green : SimpleColor.Red;
                    GenDraw.DrawLineBetween(from, magic.TrueCenter(), color);
                }
            }
        }
    }
}
