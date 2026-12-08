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

        // 슬롯 사이 이음매(레퍼런스 큐브의 홈) 색: 팔레트 마지막 칸.
        private const int SeamColor = 12;
        private const int SnowColor = 13;

        // 에베레스트 높이의 이 백분율보다 위는 눈 색. PROVISIONAL(확정 아님).
        private const int SnowLinePercent = 55;

        // PROVISIONAL(확정 아님): 깊이로 고르는 파스텔 시험 색. 순서: 봉우리 바위, 풀, 흙, 깊은 돌 × 명도 3.
        private static readonly Color[] Palette =
        {
            new(0.82f, 0.80f, 0.88f), new(0.78f, 0.77f, 0.86f), new(0.86f, 0.84f, 0.92f),
            new(0.66f, 0.84f, 0.52f), new(0.60f, 0.80f, 0.50f), new(0.70f, 0.86f, 0.56f),
            new(0.80f, 0.66f, 0.52f), new(0.75f, 0.61f, 0.48f), new(0.84f, 0.70f, 0.56f),
            new(0.50f, 0.45f, 0.58f), new(0.46f, 0.41f, 0.54f), new(0.54f, 0.49f, 0.62f),
            new(0.34f, 0.27f, 0.30f),
            new(0.97f, 0.98f, 1.00f),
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

            // 산이 있는 바깥면 쪽으로 격자를 늘린다. 산은 슬롯 원본 면에 붙어 있어서 슬롯과 함께 움직인다.
            var low = new[] { 0, 0, 0 };
            var high = new[] { size, size, size };
            foreach (Int3 direction in Directions)
            {
                if (terrain.FaceMountainHeight(origin, direction) == 0)
                {
                    continue;
                }

                int axis = direction.X != 0 ? 0 : direction.Y != 0 ? 1 : 2;
                if (direction.X + direction.Y + direction.Z > 0)
                {
                    high[axis] = size + terrain.MaxProtrusion;
                }
                else
                {
                    low[axis] = -terrain.MaxProtrusion;
                }
            }

            int dimX = high[0] - low[0];
            int dimY = high[1] - low[1];
            int dimZ = high[2] - low[2];
            var solid = new bool[dimX * dimY * dimZ];
            for (int z = low[2]; z < high[2]; z++)
            {
                for (int y = low[1]; y < high[1]; y++)
                {
                    for (int x = low[0]; x < high[0]; x++)
                    {
                        solid[(x - low[0]) + (dimX * ((y - low[1]) + (dimY * (z - low[2]))))] = terrain.IsSolid(first + new Int3(x, y, z));
                    }
                }
            }

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>[Palette.Length];
            for (int z = low[2]; z < high[2]; z++)
            {
                for (int y = low[1]; y < high[1]; y++)
                {
                    for (int x = low[0]; x < high[0]; x++)
                    {
                        if (!solid[(x - low[0]) + (dimX * ((y - low[1]) + (dimY * (z - low[2]))))])
                        {
                            continue;
                        }

                        var local = new Int3(x, y, z);
                        int color = -1; // 보이는 면이 있을 때만 계산한다(속 채운 칸이 대부분이라 로딩이 크게 줄어든다).
                        foreach (Int3 direction in Directions)
                        {
                            Int3 next = local + direction;
                            bool inGrid = next.X >= low[0] && next.X < high[0] && next.Y >= low[1] && next.Y < high[1] && next.Z >= low[2] && next.Z < high[2];

                            // 격자(슬롯) 경계 면은 항상 만든다: 층을 돌리거나 벌렸을 때 구멍이 보이면 안 된다.
                            if (inGrid && solid[(next.X - low[0]) + (dimX * ((next.Y - low[1]) + (dimY * (next.Z - low[2]))))])
                            {
                                continue;
                            }

                            // 슬롯 경계 너머가 고체면 조립 상태에선 안 보이는 면이다: 슬롯 사이 홈에서만 보이므로 이음매 색.
                            if (color < 0)
                            {
                                color = ColorIndex(terrain, first + local);
                            }

                            int faceColor = !inGrid && terrain.IsSolid(first + next) ? SeamColor : color;
                            triangles[faceColor] ??= new List<int>();
                            AddFace(vertices, normals, triangles[faceColor], local, direction, size);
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

        private static int ColorIndex(TerrainField terrain, Int3 cell)
        {
            // 지면(윗면) 아래로 몇 칸인가로 색을 나눈다. 지면 높이가 칸마다 달라서 상자 겉 기준이 아니다. 산은 지면이 상자 겉 위로 솟는다.
            int depth = terrain.DepthOf(cell);
            int surface = terrain.SurfaceDepthAt(cell);
            if (depth < -(terrain.EverestHeight * SnowLinePercent / 100))
            {
                return SnowColor; // 에베레스트 위쪽만 눈(보통 산은 이 높이에 못 미친다)
            }

            int belowSurface = depth - surface;
            // 팔레트 순서: 0 봉우리 바위, 1 풀, 2 흙, 3 깊은 돌. 지면 두 겹이 풀, 산·높은 봉우리 꼭대기는 바위.
            int kind;
            if (belowSurface <= 1)
            {
                kind = surface <= TerrainField.MinRelief ? 0 : 1;
            }
            else
            {
                kind = belowSurface <= 4 ? 2 : 3;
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
