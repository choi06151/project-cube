using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 원본 지형을 슬롯별 메시로 만든다. 메시는 슬롯의 원본 칸을 슬롯 로컬 좌표(한 변 1)에 놓은 것이라,
    /// 슬롯 Transform 을 옮기고 돌리면 지형이 함께 움직인다. 층을 돌릴 때 다시 만들지 않는다.
    /// </summary>
    public sealed class CubeTerrainRenderer : IDisposable
    {
        private const int ShadeCount = 3;

        // PROVISIONAL(확정 아님): 깊이로 고르는 파스텔 시험 색. 순서: 봉우리 바위, 풀, 흙, 깊은 돌 × 명도 3.
        private static readonly Color[] Palette =
        {
            new(0.82f, 0.80f, 0.88f), new(0.78f, 0.77f, 0.86f), new(0.86f, 0.84f, 0.92f),
            new(0.66f, 0.84f, 0.52f), new(0.60f, 0.80f, 0.50f), new(0.70f, 0.86f, 0.56f),
            new(0.80f, 0.66f, 0.52f), new(0.75f, 0.61f, 0.48f), new(0.84f, 0.70f, 0.56f),
            new(0.50f, 0.45f, 0.58f), new(0.46f, 0.41f, 0.54f), new(0.54f, 0.49f, 0.62f),
        };

        private static readonly Int3[] Directions =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0),
            new Int3(0, 1, 0), new Int3(0, -1, 0),
            new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private readonly Material[] _normal = new Material[Palette.Length];
        private readonly Material[] _highlighted = new Material[Palette.Length];
        private readonly MeshRenderer[] _renderers = new MeshRenderer[CubePlacement.SlotCount];
        private readonly Mesh[] _meshes = new Mesh[CubePlacement.SlotCount];
        private readonly int[][] _usedColors = new int[CubePlacement.SlotCount][];

        public CubeTerrainRenderer(Transform[] slots)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            for (int i = 0; i < Palette.Length; i++)
            {
                _normal[i] = CreateMaterial(shader, Palette[i]);
                _highlighted[i] = CreateMaterial(shader, Color.Lerp(Palette[i], Color.white, 0.18f));
            }

            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                var child = new GameObject("Terrain");
                child.transform.SetParent(slots[id], false);
                _meshes[id] = new Mesh { name = $"SlotTerrain {id}", indexFormat = IndexFormat.UInt32 };
                child.AddComponent<MeshFilter>().sharedMesh = _meshes[id];
                _renderers[id] = child.AddComponent<MeshRenderer>();
            }
        }

        /// <summary>지형을 바꾼다(새 시드).</summary>
        public void Build(TerrainField terrain)
        {
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                BuildSlot(terrain, id);
            }
        }

        public void SetHighlighted(int slotId, bool highlighted)
        {
            Material[] source = highlighted ? _highlighted : _normal;
            var materials = new Material[_usedColors[slotId].Length];
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = source[_usedColors[slotId][i]];
            }

            _renderers[slotId].sharedMaterials = materials;
        }

        public void Dispose()
        {
            foreach (Mesh mesh in _meshes)
            {
                UnityEngine.Object.Destroy(mesh);
            }

            for (int i = 0; i < Palette.Length; i++)
            {
                UnityEngine.Object.Destroy(_normal[i]);
                UnityEngine.Object.Destroy(_highlighted[i]);
            }
        }

        private static Material CreateMaterial(Shader shader, Color color)
        {
            var material = new Material(shader);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0f);
            material.SetFloat("_Metallic", 0f);
            return material;
        }

        private void BuildSlot(TerrainField terrain, int slotId)
        {
            int size = terrain.SlotSize;
            Int3 origin = CubePlacement.OriginalPositionOf(slotId);
            var first = new Int3(origin.X * size, origin.Y * size, origin.Z * size);

            // 슬롯 상자 밖으로 봉우리가 솟을 수 있어서 격자를 사방 margin 칸씩 넓힌다. 인덱스 = 지역 좌표 + margin.
            int margin = TerrainField.MaxProtrusion;
            int span = size + (2 * margin);
            var solid = new bool[span * span * span];
            for (int z = -margin; z < size + margin; z++)
            {
                for (int y = -margin; y < size + margin; y++)
                {
                    for (int x = -margin; x < size + margin; x++)
                    {
                        solid[GridIndex(x, y, z, margin, span)] = IsSlotCellSolid(terrain, first, new Int3(x, y, z), size);
                    }
                }
            }

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>[Palette.Length];
            for (int z = -margin; z < size + margin; z++)
            {
                for (int y = -margin; y < size + margin; y++)
                {
                    for (int x = -margin; x < size + margin; x++)
                    {
                        if (!solid[GridIndex(x, y, z, margin, span)])
                        {
                            continue;
                        }

                        var local = new Int3(x, y, z);
                        int color = ColorIndex(terrain, first + local);
                        foreach (Int3 direction in Directions)
                        {
                            Int3 next = local + direction;
                            bool insideGrid = next.X >= -margin && next.X < size + margin
                                && next.Y >= -margin && next.Y < size + margin
                                && next.Z >= -margin && next.Z < size + margin;

                            // 슬롯 경계 면은 항상 만든다: 층을 돌리거나 벌렸을 때 구멍이 보이면 안 된다.
                            // (이웃 슬롯 칸은 이 격자에서 비어 있으므로 경계 면이 만들어진다.)
                            if (insideGrid && solid[GridIndex(next.X, next.Y, next.Z, margin, span)])
                            {
                                continue;
                            }

                            triangles[color] ??= new List<int>();
                            AddFace(vertices, normals, triangles[color], local, direction, size);
                        }
                    }
                }
            }

            Mesh mesh = _meshes[slotId];
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);

            var used = new List<int>();
            for (int i = 0; i < triangles.Length; i++)
            {
                if (triangles[i] != null)
                {
                    used.Add(i);
                }
            }

            mesh.subMeshCount = used.Count;
            for (int i = 0; i < used.Count; i++)
            {
                mesh.SetTriangles(triangles[used[i]], i);
            }

            mesh.RecalculateBounds();
            _usedColors[slotId] = used.ToArray();
            SetHighlighted(slotId, false);
        }

        private static int GridIndex(int x, int y, int z, int margin, int span)
        {
            return (x + margin) + (span * ((y + margin) + (span * (z + margin))));
        }

        // 슬롯 상자 안 칸은 원본 지형 그대로, 상자 밖 칸은 이 슬롯의 봉우리일 때만 고체다
        // (정확히 한 축만 상자 밖이고 그 칸이 원본 큐브 밖일 때). 그 밖의 상자 밖 칸은 이웃 슬롯의 것이라 비워 둔다.
        private static bool IsSlotCellSolid(TerrainField terrain, Int3 first, Int3 local, int size)
        {
            int outside = 0;
            outside += (uint)local.X >= size ? 1 : 0;
            outside += (uint)local.Y >= size ? 1 : 0;
            outside += (uint)local.Z >= size ? 1 : 0;
            Int3 source = first + local;
            if (outside == 0)
            {
                return terrain.IsSolid(source);
            }

            return outside == 1 && !terrain.Contains(source) && terrain.IsSolidExtended(source);
        }

        private static int ColorIndex(TerrainField terrain, Int3 cell)
        {
            int depth = terrain.DepthOf(cell);
            int kind;
            if (depth <= 0)
            {
                kind = 0;
            }
            else if (depth <= TerrainField.MaxRelief)
            {
                kind = 1;
            }
            else
            {
                kind = depth <= TerrainField.MaxRelief + 3 ? 2 : 3;
            }

            int shade = ((cell.X * 73856093) ^ (cell.Y * 19349663) ^ (cell.Z * 83492791)) & 0x7fffffff;
            return (kind * ShadeCount) + (shade % ShadeCount);
        }

        private static void AddFace(List<Vector3> vertices, List<Vector3> normals, List<int> triangles, Int3 local, Int3 direction, int size)
        {
            var normal = new Vector3(direction.X, direction.Y, direction.Z);
            Vector3 side = direction.Y != 0 ? Vector3.right : Vector3.up;
            Vector3 other = Vector3.Cross(normal, side);
            Vector3 center = new Vector3(local.X + 0.5f, local.Y + 0.5f, local.Z + 0.5f) + (normal * 0.5f);

            int start = vertices.Count;
            AddVertex(vertices, normals, center - (side * 0.5f) - (other * 0.5f), normal, size);
            AddVertex(vertices, normals, center + (side * 0.5f) - (other * 0.5f), normal, size);
            AddVertex(vertices, normals, center + (side * 0.5f) + (other * 0.5f), normal, size);
            AddVertex(vertices, normals, center - (side * 0.5f) + (other * 0.5f), normal, size);

            // Unity 는 시계 방향이 앞면이다.
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
            triangles.Add(start);
            triangles.Add(start + 2);
            triangles.Add(start + 3);
        }

        private static void AddVertex(List<Vector3> vertices, List<Vector3> normals, Vector3 cellPoint, Vector3 normal, int size)
        {
            vertices.Add((cellPoint / size) - (Vector3.one * 0.5f));
            normals.Add(normal);
        }
    }
}
