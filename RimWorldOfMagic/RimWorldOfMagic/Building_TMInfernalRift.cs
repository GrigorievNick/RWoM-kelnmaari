using RimWorld;
using System.Collections.Generic;
using TorannMagic.Conditions;
using UnityEngine;
using Verse;

namespace TorannMagic
{
    [StaticConstructorOnStartup]
    public class Building_TMInfernalRift : Building
    {
        private static readonly Material SwirlMat = MaterialPool.MatFrom("Motes/rift_swirl1", false);
        private bool rewardDropped;
        private bool notifiedCollapse;

        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            if (dinfo.Amount > 0f && DemonWeaknessUtility.IsDemonWeaknessDamage(dinfo.Def))
            {
                dinfo.SetAmount(dinfo.Amount * DemonWeaknessUtility.WeaknessDamageMultiplier);
            }
            base.PreApplyDamage(ref dinfo, out absorbed);
        }

        public override string GetInspectString()
        {
            string baseText = base.GetInspectString();
            string tip = "TM_InfernalRift_Inspect".CanTranslate()
                ? "TM_InfernalRift_Inspect".Translate().ToString()
                : "Sustains the demon assault and firestorm. Destroy to weaken the demons and stop the storm. Vulnerable to light, holy, frost, and water magic.";
            return string.IsNullOrEmpty(baseText) ? tip : baseText + "\n" + tip;
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);
            if (Visuals.TM_WaylithShaderEngine.UseGpuBuildingAndPipeVfx)
            {
                Material gpuMat = Visuals.TM_WaylithShaderEngine.PortalRiftMat;
                if (gpuMat != null)
                {
                    var block = Visuals.TM_WaylithShaderEngine.SharedBlock;
                    block.Clear();
                    block.SetVector(Visuals.TM_WaylithShaderEngine.PropRiftParams, new Vector4(Time.realtimeSinceStartup, 3f, 1.15f, Visuals.TM_WaylithShaderEngine.TierShaderValue));
                    block.SetVector(Visuals.TM_WaylithShaderEngine.PropRiftColor, new Vector4(0.95f, 0.24f, 0.14f, 0.92f));
                    block.SetVector(Visuals.TM_WaylithShaderEngine.PropRiftGlow, new Vector4(1.00f, 0.80f, 0.34f, (this.thingIDNumber % 37) * 0.35f));
                    Graphics.DrawMesh(Visuals.TM_WaylithShaderEngine.UnitUvQuad, Matrix4x4.TRS(drawLoc + Altitudes.AltIncVect, Quaternion.identity, new Vector3(2.85f, 1f, 2.85f)), gpuMat, 0, null, 0, block);
                    return;
                }
            }
            if (SwirlMat == null) return;
            float angle = (Find.TickManager?.TicksGame ?? 0) * 1.4f;
            Matrix4x4 matrix = Matrix4x4.TRS(drawLoc + Altitudes.AltIncVect, Quaternion.AngleAxis(angle, Vector3.up), new Vector3(2.8f, 1f, 2.8f));
            Graphics.DrawMesh(MeshPool.plane10, matrix, SwirlMat, 0);
        }

        public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
        {
            Map map = this.Map;
            IntVec3 pos = this.Position;
            if (mode == DestroyMode.KillFinalize && map != null && !notifiedCollapse)
            {
                notifiedCollapse = true;
                DropCollapseRewards(map, pos);
                CollapseParentCondition(map, pos);
            }
            base.Destroy(mode);
        }

        private void DropCollapseRewards(Map map, IntVec3 pos)
        {
            if (rewardDropped || map == null) return;
            rewardDropped = true;

            TryDropStack(map, pos, TorannMagicDefOf.RawMagicyte, Rand.RangeInclusive(120, 200));
            TryDropStack(map, pos, DefDatabase<ThingDef>.GetNamedSilentFail("TM_Demonscale"), Rand.RangeInclusive(20, 40));
            TryDropStack(map, pos, DefDatabase<ThingDef>.GetNamedSilentFail("TM_Demonhide"), Rand.RangeInclusive(25, 45));
        }

        private static void TryDropStack(Map map, IntVec3 pos, ThingDef def, int count)
        {
            if (def == null || count <= 0 || map == null || !pos.InBounds(map)) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = count;
            GenPlace.TryPlaceThing(t, pos, map, ThingPlaceMode.Near);
        }

        private void CollapseParentCondition(Map map, IntVec3 pos)
        {
            if (map?.GameConditionManager == null) return;
            List<GameCondition> active = map.GameConditionManager.ActiveConditions;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (active[i] is GameCondition_DemonAssault assault && assault.MatchesRift(this))
                {
                    assault.NotifyRiftDestroyed();
                }
            }
            map.weatherManager?.eventHandler?.AddEvent(new TM_WeatherEvent_MeshFlash(map, pos, TM_MatPool.redLightning));
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref rewardDropped, "TM_infernalRiftRewardDropped", false);
            Scribe_Values.Look(ref notifiedCollapse, "TM_infernalRiftNotifiedCollapse", false);
        }
    }
}
