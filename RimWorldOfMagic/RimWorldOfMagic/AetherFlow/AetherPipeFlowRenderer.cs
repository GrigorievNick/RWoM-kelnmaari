using System;
using System.Collections.Generic;
using TorannMagic.Visuals;
using UnityEngine;
using Verse;

namespace TorannMagic.AetherFlow
{
    /// <summary>
    /// Batched GPU conduit flow renderer ("conveyor-style" fluid animation):
    /// packs all visible TM_AetherConduit segments on the map into ONE static Mesh
    /// rebuilt only when the pipe topology or network activity changes, then animates
    /// directional chevrons/pulses entirely on the GPU in TM_AetherConduit.frag.glsl
    /// (1 draw call for 1,000-5,000+ pipes, near-zero TPS/CPU impact).
    /// Hidden conduits (*_Hidden) are intentionally skipped.
    /// </summary>
    public sealed class AetherPipeFlowRenderer
    {
        private readonly Map map;
        private Mesh conduitMesh;
        private readonly List<Vector3> verts = new List<Vector3>(256);
        private readonly List<Vector2> uvs = new List<Vector2>(256);
        private readonly List<Color32> colors = new List<Color32>(256);
        private readonly List<int> tris = new List<int>(384);
        private readonly HashSet<IntVec3> visibleCells = new HashSet<IntVec3>();
        private int lastRebuildTick = -9999;
        private bool dirty = true;
        private int segmentCount;

        public int SegmentCount => segmentCount;

        public AetherPipeFlowRenderer(Map map)
        {
            this.map = map;
        }

        public void MarkDirty()
        {
            dirty = true;
        }

        public void Draw(MapComponent_AetherFlow flow)
        {
            if (flow == null || map == null) return;
            if (!TM_WaylithShaderEngine.UseGpuBuildingAndPipeVfx) return;
            Material mat = TM_WaylithShaderEngine.AetherConduitMat;
            if (mat == null) return;

            int now = Find.TickManager?.TicksGame ?? 0;
            if (dirty || now - lastRebuildTick >= 120 || now < lastRebuildTick)
            {
                RebuildMesh(flow);
                lastRebuildTick = now;
                dirty = false;
            }

            if (conduitMesh == null || segmentCount <= 0) return;

            var block = TM_WaylithShaderEngine.SharedBlock;
            block.Clear();
            block.SetVector(TM_WaylithShaderEngine.PropConduitParams,
                new Vector4(Time.realtimeSinceStartup, TM_WaylithShaderEngine.TierShaderValue, 1.0f, 0.85f));
            Graphics.DrawMesh(conduitMesh, Matrix4x4.identity, mat, 0, null, 0, block);
        }

        private void RebuildMesh(MapComponent_AetherFlow flow)
        {
            verts.Clear();
            uvs.Clear();
            colors.Clear();
            tris.Clear();
            visibleCells.Clear();
            segmentCount = 0;

            var conduits = map.listerBuildings?.allBuildingsColonist;
            if (conduits == null || conduits.Count == 0) return;

            // Collect ONLY non-hidden visible Aether conduits
            for (int i = 0; i < conduits.Count; i++)
            {
                Building b = conduits[i];
                if (b == null || !b.Spawned || b.def == null) continue;
                string dn = b.def.defName;
                if (dn == null || dn.IndexOf("AetherConduit", StringComparison.Ordinal) < 0) continue;
                if (dn.IndexOf("Hidden", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                visibleCells.Add(b.Position);
            }

            if (visibleCells.Count == 0) return;

            float y = AltitudeLayer.FloorEmplacement.AltitudeFor() + 0.015f;
            const float halfW = 0.11f;
            var fog = map.fogGrid;

            foreach (IntVec3 c in visibleCells)
            {
                if (fog != null && fog.IsFogged(c)) continue;

                // Resolve fluid tint & activity from connected pipe network (lightweight, runs only on rebuild)
                float activity = 0.20f;
                Color fluidCol = new Color(0.28f, 0.88f, 1.00f);
                var net = flow.GetPipeNetworkAt(c);
                if (net != null)
                {
                    bool anyActive = false;
                    for (int p = 0; p < net.Pumps.Count; p++)
                    {
                        var pump = net.Pumps[p];
                        if (pump != null && pump.IsActive && !pump.IsStandbyIdle && pump.LastStepTransferred > 0.001f)
                        {
                            anyActive = true;
                            if (!string.IsNullOrEmpty(pump.SelectedFluidDefName))
                            {
                                int s = TMAetherImpurityRegistry.GetSlotIndex(pump.SelectedFluidDefName);
                                if (s >= 0) fluidCol = AetherFluidUtility.GetFluidColor(s);
                            }
                            else
                            {
                                int s = AetherFluidUtility.SpecificImpuritySlot(pump.SelectedFluid);
                                if (s >= 0) fluidCol = AetherFluidUtility.GetFluidColor(s);
                            }
                            break;
                        }
                    }
                    if (!anyActive && net.Crystallizers.Count > 0)
                    {
                        for (int k = 0; k < net.Crystallizers.Count; k++)
                        {
                            var cr = net.Crystallizers[k];
                            if (cr != null && cr.IsActive && cr.ActiveBatchSlot >= 0)
                            {
                                fluidCol = AetherFluidUtility.GetFluidColor(cr.ActiveBatchSlot);
                                anyActive = true;
                                break;
                            }
                        }
                    }
                    activity = anyActive ? 0.95f : 0.22f;
                }

                Color32 c32 = new Color32(
                    (byte)Mathf.Clamp(Mathf.RoundToInt(fluidCol.r * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(fluidCol.g * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(fluidCol.b * 255f), 0, 255),
                    (byte)Mathf.Clamp(Mathf.RoundToInt(activity * 255f), 0, 255));

                float cx = c.x + 0.5f;
                float cz = c.z + 0.5f;
                bool hasE = visibleCells.Contains(c + IntVec3.East);
                bool hasN = visibleCells.Contains(c + IntVec3.North);
                bool hasW = visibleCells.Contains(c + IntVec3.West);
                bool hasS = visibleCells.Contains(c + IntVec3.South);

                // Emit one segment per East/North pair so shared links are never doubled
                if (hasE)
                    AddSegment(cx, cz, cx + 1.0f, cz, y, halfW, (c.x & 7) * 0.5f, c32);
                if (hasN)
                    AddSegment(cx, cz, cx, cz + 1.0f, y, halfW, (c.z & 7) * 0.5f, c32);
                if (!hasE && !hasN && !hasW && !hasS)
                    AddSegment(cx - 0.25f, cz, cx + 0.25f, cz, y, halfW, 0f, c32);
            }

            if (segmentCount == 0) return;

            if (conduitMesh == null)
                conduitMesh = new Mesh { name = "TM_AetherConduitFlowBatch" };
            else
                conduitMesh.Clear();

            conduitMesh.SetVertices(verts);
            conduitMesh.SetUVs(0, uvs);
            conduitMesh.SetColors(colors);
            conduitMesh.SetTriangles(tris, 0);
            conduitMesh.RecalculateBounds();
        }

        private void AddSegment(float x0, float z0, float x1, float z1, float y, float halfW, float uBase, Color32 col)
        {
            float dx = x1 - x0;
            float dz = z1 - z0;
            float len = Mathf.Sqrt(dx * dx + dz * dz);
            if (len < 0.001f) return;
            float nx = (-dz / len) * halfW;
            float nz = (dx / len) * halfW;

            int v = verts.Count;
            verts.Add(new Vector3(x0 - nx, y, z0 - nz));
            verts.Add(new Vector3(x0 + nx, y, z0 + nz));
            verts.Add(new Vector3(x1 + nx, y, z1 + nz));
            verts.Add(new Vector3(x1 - nx, y, z1 - nz));

            uvs.Add(new Vector2(uBase, 0f));
            uvs.Add(new Vector2(uBase, 1f));
            uvs.Add(new Vector2(uBase + len, 1f));
            uvs.Add(new Vector2(uBase + len, 0f));

            colors.Add(col);
            colors.Add(col);
            colors.Add(col);
            colors.Add(col);

            tris.Add(v);
            tris.Add(v + 1);
            tris.Add(v + 2);
            tris.Add(v);
            tris.Add(v + 2);
            tris.Add(v + 3);
            segmentCount++;
        }
    }
}
