using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
#if RW17
using Unity.Collections;
using UnityEngine.Rendering;
#endif

namespace TorannMagic.Visuals
{
    /// <summary>
    /// Interleaved Position + Color32 + UV0 vertex layout matching Waylith TM_WorldSpace.vert.glsl
    /// (locations 0, 2, 3) and standard RimWorld transparent shaders.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TM_PosColorUvVertex
    {
        public Vector3 Position; // 12 bytes
        public Color32 Color;    //  4 bytes
        public Vector2 Uv0;      //  8 bytes

        public TM_PosColorUvVertex(Vector3 position, Color32 color, Vector2 uv0)
        {
            Position = position;
            Color = color;
            Uv0 = uv0;
        }
    }

    /// <summary>
    /// Single-upload dynamic mesh writer targeting Waylith's WritableMeshData API on RimWorld 1.7.
    /// Avoids the UnityEngine.Mesh compat layer's per-setter EnsureCompatCacheLoaded() + Array.Clone()
    /// and uploads Position, Color32, UV0, indices, submesh descriptor, and bounds in ONE pass.
    /// </summary>
    internal static class TM_DynamicMeshWriter
    {
#if RW17
        private static readonly VertexAttributeDescriptor[] PosColorUvLayout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
        };
#endif

        public static void ApplyPosColorUvQuads(
            Mesh mesh,
            List<TM_PosColorUvVertex> vertices,
            int quadCount,
            Bounds bounds)
        {
            if (mesh == null) return;
            int vertCount = quadCount * 4;
            if (quadCount <= 0 || vertices == null || vertices.Count < vertCount)
            {
                mesh.Clear();
                return;
            }

#if RW17
            int indexCount = quadCount * 6;
            Mesh.MeshDataArray dataArray = Mesh.AllocateWritableMeshData(1);
            try
            {
                Mesh.MeshData data = dataArray[0];
                data.SetVertexBufferParams(vertCount, PosColorUvLayout);
                NativeArray<TM_PosColorUvVertex> dstVerts = data.GetVertexData<TM_PosColorUvVertex>(0);
                ReadOnlySpan<TM_PosColorUvVertex> srcSpan = CollectionsMarshal.AsSpan(vertices).Slice(0, vertCount);
                for (int i = 0; i < vertCount; i++)
                {
                    dstVerts[i] = srcSpan[i];
                }

                data.SetIndexBufferParams(indexCount, vertCount > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16);
                if (vertCount > 65535)
                {
                    NativeArray<int> dstIdx = data.GetIndexData<int>();
                    for (int q = 0; q < quadCount; q++)
                    {
                        int v = q << 2;
                        int t = q * 6;
                        dstIdx[t] = v;
                        dstIdx[t + 1] = v + 1;
                        dstIdx[t + 2] = v + 2;
                        dstIdx[t + 3] = v;
                        dstIdx[t + 4] = v + 2;
                        dstIdx[t + 5] = v + 3;
                    }
                }
                else
                {
                    NativeArray<ushort> dstIdx = data.GetIndexData<ushort>();
                    for (int q = 0; q < quadCount; q++)
                    {
                        ushort v = (ushort)(q << 2);
                        int t = q * 6;
                        dstIdx[t] = v;
                        dstIdx[t + 1] = (ushort)(v + 1);
                        dstIdx[t + 2] = (ushort)(v + 2);
                        dstIdx[t + 3] = v;
                        dstIdx[t + 4] = (ushort)(v + 2);
                        dstIdx[t + 5] = (ushort)(v + 3);
                    }
                }

                data.subMeshCount = 1;
                data.SetSubMesh(0, new SubMeshDescriptor(0, indexCount, MeshTopology.Triangles)
                {
                    bounds = bounds
                });
                Mesh.ApplyAndDisposeWritableMeshData(dataArray, mesh);
                mesh.bounds = bounds;
                return;
            }
            catch
            {
                dataArray.Dispose();
                throw;
            }
#else
            var pos = new Vector3[vertCount];
            var col = new Color32[vertCount];
            var uv = new Vector2[vertCount];
            var tris = new int[quadCount * 6];
            for (int i = 0; i < vertCount; i++)
            {
                TM_PosColorUvVertex vx = vertices[i];
                pos[i] = vx.Position;
                col[i] = vx.Color;
                uv[i] = vx.Uv0;
            }
            for (int q = 0; q < quadCount; q++)
            {
                int v = q << 2;
                int t = q * 6;
                tris[t] = v;
                tris[t + 1] = v + 1;
                tris[t + 2] = v + 2;
                tris[t + 3] = v;
                tris[t + 4] = v + 2;
                tris[t + 5] = v + 3;
            }
            mesh.Clear();
            mesh.vertices = pos;
            mesh.colors32 = col;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.bounds = bounds;
#endif
        }
    }
}
