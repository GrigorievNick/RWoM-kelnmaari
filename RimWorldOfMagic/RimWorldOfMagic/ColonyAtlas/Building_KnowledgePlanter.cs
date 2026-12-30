using System.Collections.Generic;
using RimWorld;
using TorannMagic.AetherFlow;
using Verse;

namespace TorannMagic.ColonyAtlas
{
    /// <summary>
    /// Insulated 2x2 arcane stone-and-magicyte planter basin allowing Trees of Knowledge
    /// (and Frost Trees of Knowledge) to be cultivated on Sea Ice, Ice Sheets, deserts,
    /// and orbital Odyssey gravships. Works with Raw Magicyte or Wood fuel even when
    /// Aether Flow is disabled; when Aether Flow is enabled and fueled, gently stabilizes
    /// local root Aether density so sheltered trees do not wither from neighboring drain.
    /// </summary>
    public sealed class Building_KnowledgePlanter : Building_PlantGrower, IPlantToGrowSettable
    {
        public const string DefName = "TM_KnowledgePlanter";
        private const float StabilizedDensityFloor = 0.65f;
        private const float AetherTopUpPerRareTick = 0.045f;

        private CompRefuelable refuelComp;
        private CompFlickable flickComp;
        private bool allowSow = true;

        public bool AllowSow
        {
            get => allowSow;
            set => allowSow = value;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref allowSow, "allowSow", true);
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            refuelComp = GetComp<CompRefuelable>();
            flickComp = GetComp<CompFlickable>();
            // Clear wild ground clutter only on fresh placement; never touch plants during save load.
            if (!respawningAfterLoad)
            {
                ClearForeignGroundPlants(map);
            }
        }

        bool IPlantToGrowSettable.CanAcceptSowNow() => allowSow && base.CanAcceptSowNow();

        public new bool CanAcceptSowNow() => allowSow && base.CanAcceptSowNow();

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos())
            {
                yield return g;
            }
            yield return new Command_Toggle
            {
                defaultLabel = "CommandAllowSow".Translate(),
                defaultDesc = "CommandAllowSowDesc".Translate(),
                hotKey = KeyBindingDefOf.Command_ItemForbid,
                icon = TexCommand.ForbidOff,
                isActive = () => allowSow,
                toggleAction = () => allowSow = !allowSow
            };
        }

        private void ClearForeignGroundPlants(Map map)
        {
            if (map?.thingGrid == null)
                return;
            string sowTag = def?.building?.sowTag;
            var toDestroy = new System.Collections.Generic.List<Plant>();
            foreach (IntVec3 cell in this.OccupiedRect())
            {
                if (!cell.InBounds(map))
                    continue;
                var things = map.thingGrid.ThingsListAt(cell);
                for (int i = 0; i < things.Count; i++)
                {
                    if (things[i] is not Plant plant || plant.Destroyed)
                        continue;
                    var props = plant.def?.plant;
                    if (props == null || props.IsTree)
                        continue;
                    if (!string.IsNullOrEmpty(sowTag) && props.sowTags != null && props.sowTags.Contains(sowTag))
                        continue;
                    toDestroy.Add(plant);
                }
            }
            for (int i = 0; i < toDestroy.Count; i++)
            {
                if (!toDestroy[i].Destroyed)
                    toDestroy[i].Destroy(DestroyMode.Vanish);
            }
        }

        public bool IsThermalAndArcaneActive =>
            Spawned && (flickComp == null || flickComp.SwitchIsOn) && (refuelComp == null || refuelComp.HasFuel);

        protected override void Tick()
        {
            base.Tick();
            if (!this.IsHashIntervalTick(250))
                return;
            StabilizeLocalAether();
        }

        public override void TickRare()
        {
            base.TickRare();
            StabilizeLocalAether();
        }

        private void StabilizeLocalAether()
        {
            if (!IsThermalAndArcaneActive || Map == null)
                return;

            if (AetherFlowToggleUtility.IsEnabled)
            {
                var flow = MapComponent_AetherFlow.For(Map);
                var solver = flow?.Solver;
                if (solver != null && solver.InBounds(Position.x, Position.z))
                {
                    int idx = solver.CellToIndex(Position.x, Position.z);
                    float cur = solver.ReadDensity[idx];
                    if (cur < StabilizedDensityFloor)
                    {
                        solver.AddDensityImmediate(idx, UnityEngine.Mathf.Min(AetherTopUpPerRareTick, StabilizedDensityFloor - cur));
                    }
                }
            }
        }
    }
}
