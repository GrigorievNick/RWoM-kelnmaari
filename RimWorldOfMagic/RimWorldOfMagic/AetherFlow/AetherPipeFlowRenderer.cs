using System.Collections.Generic;
using TorannMagic.Visuals;
using UnityEngine;
using Verse;

namespace TorannMagic.AetherFlow
{
    /// <summary>
    /// Batched GPU conduit flow renderer ("conveyor-style" fluid animation):
    /// packs all visible TM_AetherConduit segments on the map into ONE static Mesh
    /// via Waylith WritableMeshData (single upload, zero Array.Clone), rebuilt ONLY
    /// when the event-maintained pipe topology, fog reveal state, or pump/crystallizer
    /// activity signature actually changes. Directional chevrons animate 100% on the GPU
    /// in TM_AetherConduit.frag.glsl (1 draw call for 1,000-5,000+ pipes, near-zero CPU).
    /// Hidden conduits (*_Hidden) are intentionally skipped.
    /// </summary>
    public sealed class AetherPipeFlowRenderer
    {
        private const int FogRecheckIntervalTicks = 240;

        private readonly Map map;
        private Mesh conduitMesh;
        private readonly List<TM_PosColorUvVertex> verts = new List<TM_PosColorUvVertex>(256);
        private readonly HashSet<IntVec3> visibleCells = new HashSet<IntVec3>();
        private readonly List<IntVec3> foggedConduitCells = new List<IntVec3>();
        private readonly Dictionary<IntVec3, int> cellFlowDist = new Dictionary<IntVec3, int>();
        private readonly Queue<IntVec3> bfsQueue = new Queue<IntVec3>();
        private readonly HashSet<AetherPipeNetwork> seededNets = new HashSet<AetherPipeNetwork>();
        private bool dirty = true;
        private bool hasBuiltOnce;
        private int lastStateSignature;
        private int lastFogCheckTick = -9999;
        private int segmentCount;
        private Bounds meshBounds;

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

            bool needsRebuild = dirty || !hasBuiltOnce;
            if (!needsRebuild)
            {
                int sig = ComputeStateSignature(flow);
                if (sig != lastStateSignature)
                {
                    needsRebuild = true;
                }
                else if (foggedConduitCells.Count > 0)
                {
                    int now = Find.TickManager?.TicksGame ?? 0;
                    if (now - lastFogCheckTick >= FogRecheckIntervalTicks || now < lastFogCheckTick)
                    {
                        lastFogCheckTick = now;
                        FogGrid fog = map.fogGrid;
                        if (fog != null)
                        {
                            for (int i = 0; i < foggedConduitCells.Count; i++)
                            {
                                if (!fog.IsFogged(foggedConduitCells[i]))
                                {
                                    needsRebuild = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            if (needsRebuild)
            {
                RebuildMesh(flow);
                lastStateSignature = ComputeStateSignature(flow);
                lastFogCheckTick = Find.TickManager?.TicksGame ?? 0;
                dirty = false;
                hasBuiltOnce = true;
            }

            if (conduitMesh == null || segmentCount <= 0) return;

            var block = TM_WaylithShaderEngine.SharedBlock;
            block.Clear();
            block.SetVector(TM_WaylithShaderEngine.PropConduitParams,
                new Vector4(Time.realtimeSinceStartup, TM_WaylithShaderEngine.TierShaderValue, 1.0f, 0.85f));
            Graphics.DrawMesh(conduitMesh, Matrix4x4.identity, mat, 0, null, 0, block);
        }

        private static int ComputeStateSignature(MapComponent_AetherFlow flow)
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + flow.PipeNetworksVersion;
                hash = hash * 31 + flow.VisibleAetherConduits.Count;

                foreach (CompAetherPump pump in flow.AetherPumps)
                {
                    if (pump == null) continue;
                    bool flowing = pump.IsActive && !pump.IsStandbyIdle && pump.LastPipedModeActive && pump.LastStepTransferred > 0.001f;
                    hash = hash * 31 + (flowing ? 1 : 0);
                    if (flowing)
                    {
                        hash = hash * 31 + pump.LastTransferredSlot + 3;
                        hash = hash * 31 + (int)pump.SelectedFluid;
                        hash = hash * 31 + (pump.SelectedFluidDefName != null ? pump.SelectedFluidDefName.GetHashCode() : 0);
                    }
                }

                foreach (CompAetherCrystallizer cr in flow.AetherCrystallizers)
                {
                    if (cr == null) continue;
                    bool active = cr.IsActive && cr.ActiveBatchSlot >= 0;
                    hash = hash * 31 + (active ? cr.ActiveBatchSlot + 2 : 0);
                }

                return hash;
            }
        }

        private void ComputeNetworkFlowDistances(MapComponent_AetherFlow flow)
        {
            cellFlowDist.Clear();
            seededNets.Clear();
            bfsQueue.Clear();

            foreach (CompAetherPump pump in flow.AetherPumps)
            {
                if (pump?.parent == null || !pump.parent.Spawned || !pump.IsActive || pump.IsStandbyIdle
                    || !pump.LastPipedModeActive || pump.LastStepTransferred <= 0.001f)
                {
                    continue;
                }
                AetherPipeNetwork net = flow.GetPipeNetworkFor(pump.parent);
                if (net == null || net.ConduitCells.Count == 0) continue;

                seededNets.Add(net);
                CellRect rect = pump.parent.OccupiedRect();
                for (int z = rect.minZ; z <= rect.maxZ; z++)
                {
                    for (int x = rect.minX; x <= rect.maxX; x++)
                    {
                        IntVec3 pc = new IntVec3(x, 0, z);
                        if (net.ConduitCells.Contains(pc) && !cellFlowDist.ContainsKey(pc))
                        {
                            cellFlowDist[pc] = 0;
                            bfsQueue.Enqueue(pc);
                        }
                        foreach (IntVec3 adj in GenAdj.CardinalDirections)
                        {
                            IntVec3 nc = pc + adj;
                            if (net.ConduitCells.Contains(nc) && !cellFlowDist.ContainsKey(nc))
                            {
                                cellFlowDist[nc] = 0;
                                bfsQueue.Enqueue(nc);
                            }
                        }
                    }
                }
            }

            while (bfsQueue.Count > 0)
            {
                IntVec3 cur = bfsQueue.Dequeue();
                int nextDist = cellFlowDist[cur] + 1;
                AetherPipeNetwork net = flow.GetPipeNetworkAt(cur);
                if (net == null) continue;
                foreach (IntVec3 adj in GenAdj.CardinalDirections)
                {
                    IntVec3 nc = cur + adj;
                    if (net.ConduitCells.Contains(nc) && !cellFlowDist.ContainsKey(nc))
                    {
                        cellFlowDist[nc] = nextDist;
                        bfsQueue.Enqueue(nc);
                    }
                }
            }
        }

        private void RebuildMesh(MapComponent_AetherFlow flow)
        {
            verts.Clear();
            visibleCells.Clear();
            foggedConduitCells.Clear();
            segmentCount = 0;

            HashSet<Thing> visibleConduits = flow.VisibleAetherConduits;
            if (visibleConduits == null || visibleConduits.Count == 0)
            {
                if (conduitMesh != null) conduitMesh.Clear();
                return;
            }

            foreach (Thing t in visibleConduits)
            {
                if (t == null || !t.Spawned || t.Destroyed || t.Map != map) continue;
                visibleCells.Add(t.Position);
            }

            if (visibleCells.Count == 0)
            {
                if (conduitMesh != null) conduitMesh.Clear();
                return;
            }

            // Compute exact BFS distances from active flowing pumps so chevrons march away from pumps toward consumers.
            ComputeNetworkFlowDistances(flow);

            float y = AltitudeLayer.FloorEmplacement.AltitudeFor() + 0.015f;
            const float halfW = 0.11f;
            FogGrid fog = map.fogGrid;
            float minX = float.PositiveInfinity;
            float minZ = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float maxZ = float.NegativeInfinity;

            foreach (IntVec3 c in visibleCells)
            {
                if (fog != null && fog.IsFogged(c))
                {
                    foggedConduitCells.Add(c);
                    continue;
                }

                // O(1) dictionary lookup into cached pipe network map
                float activity = 0.20f;
                Color fluidCol = new Color(0.28f, 0.88f, 1.00f);
                AetherPipeNetwork net = flow.GetPipeNetworkAt(c);
                if (net != null)
                {
                    bool anyActive = false;
                    for (int p = 0; p < net.Pumps.Count; p++)
                    {
                        CompAetherPump pump = net.Pumps[p];
                        if (pump != null && pump.IsActive && !pump.IsStandbyIdle && pump.LastPipedModeActive && pump.LastStepTransferred > 0.001f)
                        {
                            anyActive = true;
                            if (pump.LastTransferredSlot >= -1)
                            {
                                fluidCol = AetherFluidUtility.GetFluidColor(pump.LastTransferredSlot);
                            }
                            else if (!string.IsNullOrEmpty(pump.SelectedFluidDefName))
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
                            CompAetherCrystallizer cr = net.Crystallizers[k];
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
                IntVec3 cE = c + IntVec3.East;
                IntVec3 cN = c + IntVec3.North;
                bool hasE = visibleCells.Contains(cE);
                bool hasN = visibleCells.Contains(cN);
                bool hasW = visibleCells.Contains(c + IntVec3.West);
                bool hasS = visibleCells.Contains(c + IntVec3.South);
                int distC = -1;
                if (net != null && seededNets.Contains(net) && cellFlowDist.TryGetValue(c, out int foundDist))
                    distC = foundDist;

                // Emit one segment per East/North pair so shared links are never doubled;
                // orient endpoints along increasing BFS distance from active pumps so chevrons match flow direction.
                // Modulo 50 keeps exact phase continuity with TM_AetherConduit.frag.glsl (50 * 1.8 = 90.0 integer cycles).
                if (hasE)
                {
                    if (distC >= 0 && cellFlowDist.TryGetValue(cE, out int distE) && flow.GetPipeNetworkAt(cE) == net)
                    {
                        if (distE < distC)
                            AddSegment(cx + 1.0f, cz, cx, cz, y, halfW, distE % 50, c32, ref minX, ref minZ, ref maxX, ref maxZ);
                        else
                            AddSegment(cx, cz, cx + 1.0f, cz, y, halfW, distC % 50, c32, ref minX, ref minZ, ref maxX, ref maxZ);
                    }
                    else
                    {
                        AddSegment(cx, cz, cx + 1.0f, cz, y, halfW, (c.x & 7) * 0.5f, c32, ref minX, ref minZ, ref maxX, ref maxZ);
                    }
                }
                if (hasN)
                {
                    if (distC >= 0 && cellFlowDist.TryGetValue(cN, out int distN) && flow.GetPipeNetworkAt(cN) == net)
                    {
                        if (distN < distC)
                            AddSegment(cx, cz + 1.0f, cx, cz, y, halfW, distN % 50, c32, ref minX, ref minZ, ref maxX, ref maxZ);
                        else
                            AddSegment(cx, cz, cx, cz + 1.0f, y, halfW, distC % 50, c32, ref minX, ref minZ, ref maxX, ref maxZ);
                    }
                    else
                    {
                        AddSegment(cx, cz, cx, cz + 1.0f, y, halfW, (c.z & 7) * 0.5f, c32, ref minX, ref minZ, ref maxX, ref maxZ);
                    }
                }
                if (!hasE && !hasN && !hasW && !hasS)
                    AddSegment(cx - 0.25f, cz, cx + 0.25f, cz, y, halfW, 0f, c32, ref minX, ref minZ, ref maxX, ref maxZ);
            }

            if (segmentCount == 0)
            {
                if (conduitMesh != null) conduitMesh.Clear();
                return;
            }

            if (conduitMesh == null)
                conduitMesh = new Mesh { name = "TM_AetherConduitFlowBatch" };

            meshBounds = new Bounds(
                new Vector3((minX + maxX) * 0.5f, y, (minZ + maxZ) * 0.5f),
                new Vector3(Mathf.Max(0.5f, maxX - minX), 0.2f, Mathf.Max(0.5f, maxZ - minZ)));

            TM_DynamicMeshWriter.ApplyPosColorUvQuads(conduitMesh, verts, segmentCount, meshBounds);
        }

        private void AddSegment(
            float x0, float z0, float x1, float z1, float y, float halfW, float uBase, Color32 col,
            ref float minX, ref float minZ, ref float maxX, ref float maxZ)
        {
            float dx = x1 - x0;
            float dz = z1 - z0;
            float len = Mathf.Sqrt(dx * dx + dz * dz);
            if (len < 0.001f) return;
            float nx = (-dz / len) * halfW;
            float nz = (dx / len) * halfW;

            float ax = x0 - nx, az = z0 - nz;
            float bx = x0 + nx, bz = z0 + nz;
            float cx = x1 + nx, cz = z1 + nz;
            float dxp = x1 - nx, dzp = z1 - nz;

            if (ax < minX) minX = ax; if (ax > maxX) maxX = ax;
            if (bx < minX) minX = bx; if (bx > maxX) maxX = bx;
            if (cx < minX) minX = cx; if (cx > maxX) maxX = cx;
            if (dxp < minX) minX = dxp; if (dxp > maxX) maxX = dxp;
            if (az < minZ) minZ = az; if (az > maxZ) maxZ = az;
            if (bz < minZ) minZ = bz; if (bz > maxZ) maxZ = bz;
            if (cz < minZ) minZ = cz; if (cz > maxZ) maxZ = cz;
            if (dzp < minZ) minZ = dzp; if (dzp > maxZ) maxZ = dzp;

            verts.Add(new TM_PosColorUvVertex(new Vector3(ax, y, az), col, new Vector2(uBase, 0f)));
            verts.Add(new TM_PosColorUvVertex(new Vector3(bx, y, bz), col, new Vector2(uBase, 1f)));
            verts.Add(new TM_PosColorUvVertex(new Vector3(cx, y, cz), col, new Vector2(uBase + len, 1f)));
            verts.Add(new TM_PosColorUvVertex(new Vector3(dxp, y, dzp), col, new Vector2(uBase + len, 0f)));
            segmentCount++;
        }
    }
}
