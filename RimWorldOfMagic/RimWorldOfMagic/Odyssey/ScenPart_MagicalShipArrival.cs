using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using RimWorld.SketchGen;
using Verse;

namespace TorannMagic.Odyssey
{
    // Native arrival owns placement, starting pawns/items, home area and activation.
    public class ScenPart_MagicalShipArrival : ScenPart_PlayerPawnsArriveMethod
    {
        public bool includeReservoir;
        [ThreadStatic] internal static ScenPart_MagicalShipArrival active;
        [ThreadStatic] internal static HashSet<IntVec3> intendedSubstructure;
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref includeReservoir, "includeReservoir");
        }
        public override void GenerateIntoMap(Map map)
        {
            var previous = active;
            var previousCells = intendedSubstructure;
            var existing = new HashSet<Thing>(map.listerThings.AllThings);
            var placedCells = new HashSet<IntVec3>();
            active = this;
            intendedSubstructure = placedCells;
            try
            {
                base.GenerateIntoMap(map);
                var newEngines = new List<Building_GravEngine>();
                var newThrusters = new List<ThingWithComps>();
                var newShipThings = new List<Thing>();
                foreach (Thing thing in map.listerThings.AllThings)
                {
                    if (existing.Contains(thing)) continue;
                    if (thing.def.defName == "TM_MagicalGravEngine" || thing.def.defName == "TM_MagofuelReservoir")
                    {
                        var fuel = thing.TryGetComp<CompRefuelable>();
                        if (fuel != null && fuel.Fuel > 100f) fuel.ConsumeFuel(fuel.Fuel - 100f);
                    }
                    if (thing is Building_GravEngine engine && thing.def.defName == "TM_MagicalGravEngine")
                        newEngines.Add(engine);
                    else if (thing is ThingWithComps twc && thing.def.defName == "TM_SmallMagicalThruster")
                        newThrusters.Add(twc);

                    if (thing.def == ThingDefOf.GravshipHull || thing.def == ThingDefOf.Door || thing.def == ThingDefOf.PilotConsole
                        || thing.def.defName == "TM_MagicalGravEngine" || thing.def.defName == "TM_SmallMagicalThruster"
                        || thing.def.defName == "TM_ManaBeacon" || thing.def.defName == "TM_MagofuelReservoir")
                        newShipThings.Add(thing);
                }

                if (newEngines.Count > 0 && map.terrainGrid != null)
                {
                    EnsureStarterSubstructure(map, newShipThings, placedCells);
                    ClearStarterThrusterExhaust(map, newThrusters);
                    foreach (var engine in newEngines)
                    {
                        engine.ForceSubstructureDirty();
                        _ = engine.ValidSubstructure;
                    }
                }
            }
            finally
            {
                active = previous;
                intendedSubstructure = previousCells;
            }
        }

        internal static void EnsureFoundation(TerrainGrid grid, IntVec3 cell, TerrainDef foundation)
        {
            if (grid == null || foundation == null) return;
            for (int i = 0; i < 4 && grid.TempTerrainAt(cell) != null; i++)
                grid.RemoveTempTerrain(cell, false);
            for (int i = 0; i < 8 && grid.UnderTerrainAt(cell) != null; i++)
                grid.RemoveTopLayer(cell, false);
            TerrainDef existing = grid.FoundationAt(cell);
            if (existing != null && existing != foundation)
                grid.RemoveFoundation(cell, false);
            if (grid.FoundationAt(cell) != foundation)
                grid.SetFoundation(cell, foundation);
        }

        private static void EnsureStarterSubstructure(Map map, List<Thing> shipThings, HashSet<IntVec3> placedCells)
        {
            TerrainDef sub = TerrainDefOf.Substructure;
            if (sub == null) return;
            var grid = map.terrainGrid;
            foreach (var cell in placedCells)
            {
                if (cell.InBounds(map) && grid.FoundationAt(cell) != sub)
                    EnsureFoundation(grid, cell, sub);
            }
            foreach (var thing in shipThings)
            {
                foreach (var cell in thing.OccupiedRect())
                {
                    if (cell.InBounds(map) && grid.FoundationAt(cell) != sub)
                        EnsureFoundation(grid, cell, sub);
                }
            }
        }

        private static void ClearStarterThrusterExhaust(Map map, List<ThingWithComps> thrusters)
        {
            if (thrusters.Count == 0) return;
            var exhaust = new List<IntVec3>();
            foreach (var thruster in thrusters)
            {
                var comp = thruster.GetComp<CompGravshipThruster>();
                if (comp?.Props == null) continue;
                exhaust.Clear();
                comp.Props.GetExclusionZone(thruster.Position, thruster.Rotation, ref exhaust);
                foreach (var cell in exhaust)
                {
                    if (!cell.InBounds(map)) continue;
                    var edifice = cell.GetEdifice(map);
                    if (edifice != null && !edifice.Destroyed)
                        edifice.Destroy(DestroyMode.Vanish);
                    if (map.roofGrid?.Roofed(cell) == true)
                        map.roofGrid.SetRoof(cell, null);
                }
                foreach (var cell in GenAdj.CellsAdjacentAlongEdge(thruster.Position, thruster.Rotation, thruster.def.size, thruster.Rotation.Opposite.AsInt))
                {
                    if (!cell.InBounds(map)) continue;
                    if (map.roofGrid?.Roofed(cell) == true)
                        map.roofGrid.SetRoof(cell, null);
                }
                comp.PostSpawnSetup(false);
            }
        }
    }

    [HarmonyPatch(typeof(SketchGen), nameof(SketchGen.Generate))]
    public static class MagicalStarterShipSketchPatch
    {
        public static void Prefix(ref SketchResolverDef root, ref SketchResolveParams parms)
        {
            if (ScenPart_MagicalShipArrival.active == null || root != SketchResolverDefOf.Gravship) return;
            root = DefDatabase<SketchResolverDef>.GetNamed("TM_MagicalStarterShip");
            parms.SetCustom("TM_StarterReservoir", ScenPart_MagicalShipArrival.active.includeReservoir);
        }
    }

    public class SketchResolver_MagicalStarterShip : SketchResolver
    {
        protected override bool CanResolveInt(SketchResolveParams parms) => parms.sketch != null;
        protected override void ResolveInt(SketchResolveParams parms)
        {
            parms.sketch.Merge(Build(parms.GetCustom<bool>("TM_StarterReservoir")));
        }
        public static Sketch Build(bool includeReservoir)
        {
            var sketch = new Sketch();
            // Bow at east; two stern pods exhaust west, outside the hull.
            for (int z = 0; z <= 8; z++)
                for (int x = 0; x <= 10; x++)
                {
                    if ((x == 0 || x == 10) && (z == 0 || z == 8)) continue;
                    var cell = new IntVec3(x, 0, z);
                    sketch.AddTerrain(TerrainDefOf.Substructure, cell);
                    bool pod = x == 0 && (z == 2 || z == 6);
                    if (!pod && (x == 0 || x == 10 || z == 0 || z == 8))
                        sketch.AddThing(x == 5 && (z == 0 || z == 8) ? ThingDefOf.Door : ThingDefOf.GravshipHull, cell, Rot4.North, ThingDefOf.Steel);
                }
            // Native substructure placement requires a spawned engine footprint first.
            // Match the vanilla gravship resolver's engine-before-terrain ordering.
            sketch.AddThing(DefDatabase<ThingDef>.GetNamed("TM_MagicalGravEngine"),
                new IntVec3(7, 0, 4), Rot4.West, spawnOrder: Sketch.SpawnOrder_BeforeTerrain);
            Add("TM_SmallMagicalThruster", 0, 2, Rot4.East);
            Add("TM_SmallMagicalThruster", 0, 6, Rot4.East);
            Add("TM_ManaBeacon", 3, 2, Rot4.North);
            Add("TM_ManaBeacon", 5, 6, Rot4.North);
            sketch.AddThing(ThingDefOf.PilotConsole, new IntVec3(4, 0, 4), Rot4.East);
            foreach (int z in new[] { 1, 3, 5, 7 })
                sketch.AddThing(ThingDefOf.Shelf, new IntVec3(2, 0, z), Rot4.North, ThingDefOf.Steel);
            sketch.AddThing(ThingDefOf.Shelf, new IntVec3(5, 0, 1), Rot4.North, ThingDefOf.Steel);
            sketch.AddThing(ThingDefOf.Shelf, new IntVec3(7, 0, 7), Rot4.North, ThingDefOf.Steel);
            // Core faces west so its charging cell is east, clear of the pilot console.
            // Leave the tank's western charging cell open too.
            if (includeReservoir) Add("TM_MagofuelReservoir", 8, 2, Rot4.East);
            return sketch;
            void Add(string name, int x, int z, Rot4 rot) => sketch.AddThing(DefDatabase<ThingDef>.GetNamed(name), new IntVec3(x, 0, z), rot);
        }
    }

    [HarmonyPatch(typeof(SketchTerrain), nameof(SketchTerrain.Spawn))]
    internal static class MagicalShipFoundationPlacement
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            => instructions.MethodReplacer(AccessTools.Method(typeof(TerrainGrid),nameof(TerrainGrid.SetFoundation)),
                AccessTools.Method(typeof(MagicalShipFoundationPlacement),nameof(Place)));

        private static void Place(TerrainGrid grid, IntVec3 cell, TerrainDef foundation)
        {
            // RimWorld 1.7 rejects foundations on a removable floor (e.g. a
            // generated ruin). Only clear it when the scenario actually places
            // a hull cell after the native sketch's collision checks.
            if (ScenPart_MagicalShipArrival.active != null && foundation == TerrainDefOf.Substructure)
            {
                ScenPart_MagicalShipArrival.intendedSubstructure?.Add(cell);
                ScenPart_MagicalShipArrival.EnsureFoundation(grid, cell, foundation);
                return;
            }
            grid.SetFoundation(cell, foundation);
        }
    }
}
