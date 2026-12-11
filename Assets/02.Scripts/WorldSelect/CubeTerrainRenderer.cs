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
        // 팔레트 번호. 풀 윗면은 지면 높이(골짜기 → 능선)로 나눠 멀리서도 지형의 흐름이 읽히게 한다.
        private const int ValleyGrass = 0;
        private const int PlainGrass = 1;
        private const int SlopeGrass = 2;
        private const int RidgeGrass = 3;
        private const int SoilColor = 4;
        private const int StoneColor = 5;
        private const int RockColor = 6;

        private const int SnowColor = 7;
        private const int MouthDark = 8;
        private const int MouthRing = 9;
        // 호수 수면(얕은 물·깊은 물)·물가 기슭 색(PROVISIONAL).
        private const int LakeShallowColor = 10;
        private const int LakeDeepColor = 11;
        private const int LakeShoreColor = 12;
        // 9군계 프로토타입: 군계당 4단 표면색(인덱스 13 ~ 48, 총 36개).
        private const int BiomeBase = 13;
        private const int TotalPaletteCount = BiomeBase + (BiomeMap.BiomeCount * 4);

        // 굴 입구 표시: 입구에서 이 칸 수 안은 어두운 구멍색, 그 바깥 이 칸 수까지는 주황 테두리. 멀리서도 입구가 보이게 한다. PROVISIONAL(확정 아님).
        private const int MouthDarkRadius = 8;
        private const int MouthRingRadius = 16;

        // 에베레스트 높이의 이 백분율보다 위는 눈 색. PROVISIONAL(확정 아님).
        private const int SnowLinePercent = 55;

        // 지면 아래 이 칸 수까지의 옆면은 흙, 더 깊으면 돌. PROVISIONAL(확정 아님).
        private const int SoilDepth = 3;

        // PROVISIONAL(확정 아님): 기본 10색 + 9군계×4단 색.
        private static readonly Color[] BasePalette =
        {
            new(0.30f, 0.55f, 0.42f),
            new(0.52f, 0.73f, 0.43f),
            new(0.69f, 0.82f, 0.48f),
            new(0.87f, 0.88f, 0.60f),
            new(0.62f, 0.48f, 0.33f),
            new(0.55f, 0.52f, 0.58f),
            new(0.74f, 0.71f, 0.76f),
            new(0.97f, 0.98f, 1.00f),
            new(0.14f, 0.08f, 0.22f),
            new(1.00f, 0.55f, 0.12f),
            new(0.42f, 0.80f, 0.84f),
            new(0.20f, 0.48f, 0.66f),
            new(0.78f, 0.75f, 0.60f),
        };

        private static readonly Int3[] Directions =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0),
            new Int3(0, 1, 0), new Int3(0, -1, 0),
            new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private readonly Material[] _normal = new Material[TotalPaletteCount];
        private readonly Material[] _highlighted = new Material[TotalPaletteCount];
        private readonly MeshRenderer[] _renderers = new MeshRenderer[CubePlacement.SlotCount];
        private readonly Mesh[] _meshes = new Mesh[CubePlacement.SlotCount];
        private readonly int[][] _usedColors = new int[CubePlacement.SlotCount][];
        private readonly Transform[] _slots;
        private readonly List<GameObject> _landmarks = new();

        public CubeTerrainRenderer(Transform[] slots)
        {
            _slots = slots;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            for (int i = 0; i < BasePalette.Length; i++)
            {
                _normal[i] = CreateMaterial(shader, BasePalette[i]);
                _highlighted[i] = CreateMaterial(shader, Color.Lerp(BasePalette[i], Color.white, 0.18f));
            }

            for (int b = 0; b < BiomeMap.BiomeCount; b++)
            {
                for (int t = 0; t < 4; t++)
                {
                    int idx = BiomeBase + (b * 4) + t;
                    Color c = BiomePalette.OverviewTier((BiomeKind)b, t);
                    _normal[idx] = CreateMaterial(shader, c);
                    _highlighted[idx] = CreateMaterial(shader, Color.Lerp(c, Color.white, 0.18f));
                }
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
        public void Build(TerrainField terrain, BiomeMap biomes = null, SignatureBuildingPlan buildings = null)
        {
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                BuildSlot(terrain, id, biomes);
            }

            BuildOverviewLandmarks(terrain, buildings);
        }

        private void BuildOverviewLandmarks(TerrainField terrain, SignatureBuildingPlan plan)
        {
            for (int i = 0; i < _landmarks.Count; i++)
            {
                if (_landmarks[i] != null)
                {
                    UnityEngine.Object.Destroy(_landmarks[i]);
                }
            }

            _landmarks.Clear();
            if (plan == null || _slots == null)
            {
                return;
            }

            int size = terrain.SlotSize;
            for (int i = 0; i < plan.Buildings.Count; i++)
            {
                SignatureBuildingSpot spot = plan.Buildings[i];
                Int3 origin = CubePlacement.OriginalPositionOf(spot.SlotId);
                float lx = ((spot.SourceCell.X - (origin.X * size) + 0.5f) / size) - 0.5f;
                float ly = ((spot.SourceCell.Y - (origin.Y * size) + 0.5f) / size) - 0.5f;
                float lz = ((spot.SourceCell.Z - (origin.Z * size) + 0.5f) / size) - 0.5f;

                // 큐브 월드 뷰에서 군계별 시그니처 건물 무리를 알아볼 수 있는 대표 큐브 실루엣(슬롯 자식 → 회전 동반).
                GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                marker.name = $"OverviewLandmark_{spot.Biome}";
                UnityEngine.Object.Destroy(marker.GetComponent<Collider>());
                marker.transform.SetParent(_slots[spot.SlotId], false);
                marker.transform.localPosition = new Vector3(lx, ly, lz);
                marker.transform.localScale = new Vector3(0.14f, 0.14f, 0.14f);
                marker.GetComponent<Renderer>().sharedMaterial = _highlighted[BiomeBase + ((int)spot.Biome * 4) + 3];
                _landmarks.Add(marker);
            }
        }

        /// <summary>슬롯의 지형 메시. 새 시드에서도 같은 객체를 다시 채운다.</summary>
        public Mesh MeshOf(int slotId)
        {
            return _meshes[slotId];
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

            for (int i = 0; i < TotalPaletteCount; i++)
            {
                UnityEngine.Object.Destroy(_normal[i]);
                UnityEngine.Object.Destroy(_highlighted[i]);
            }

            for (int i = 0; i < _landmarks.Count; i++)
            {
                if (_landmarks[i] != null)
                {
                    UnityEngine.Object.Destroy(_landmarks[i]);
                }
            }

            _landmarks.Clear();
        }

        private static Material CreateMaterial(Shader shader, Color color)
        {
            var material = new Material(shader);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0f);
            material.SetFloat("_Metallic", 0f);
            return material;
        }

        // 여기서 slotId 는 작은 큐브(셀) 번호다. 군계는 칸마다 그 칸이 속한 슬롯(큰 면에 노출된 작은 큐브 면)의 것을 읽는다:
        // 꼭짓점 큐브처럼 한 큐브에 면이 여럿이면 면마다 군계가 달라 한 메시 안에서 색이 갈린다.
        private void BuildSlot(TerrainField terrain, int slotId, BiomeMap biomes)
        {
            int size = terrain.SlotSize;
            int stride = SlotScale.OverviewSampleStride(size);
            int gridSize = size / stride;
            int sampleOffset = stride / 2;
            Int3 origin = CubePlacement.OriginalPositionOf(slotId);
            var first = new Int3(origin.X * size, origin.Y * size, origin.Z * size);

            // 지형이 솟은 바깥면 쪽으로 격자를 늘린다. 솟은 땅은 원본 지형의 일부라서 슬롯과 함께 움직인다.
            var low = new[] { 0, 0, 0 };
            var high = new[] { gridSize, gridSize, gridSize };
            foreach (Int3 direction in Directions)
            {
                int rise = terrain.FaceMountainHeight(origin, direction);
                if (rise == 0)
                {
                    continue;
                }

                int riseGrid = (rise + stride) / stride;
                int axis = direction.X != 0 ? 0 : direction.Y != 0 ? 1 : 2;
                if (direction.X + direction.Y + direction.Z > 0)
                {
                    high[axis] = gridSize + riseGrid + 1;
                }
                else
                {
                    low[axis] = -riseGrid - 1;
                }
            }

            int dimX = high[0] - low[0];
            int dimY = high[1] - low[1];
            int dimZ = high[2] - low[2];
            var solid = new bool[dimX * dimY * dimZ];
            for (int z = low[2]; z < high[2]; z++)
            {
                int cz = first.Z + (z * stride) + sampleOffset;
                for (int y = low[1]; y < high[1]; y++)
                {
                    int cy = first.Y + (y * stride) + sampleOffset;
                    int rowBase = dimX * ((y - low[1]) + (dimY * (z - low[2])));
                    for (int x = low[0]; x < high[0]; x++)
                    {
                        int cx = first.X + (x * stride) + sampleOffset;
                        solid[(x - low[0]) + rowBase] = terrain.IsSolid(new Int3(cx, cy, cz));
                    }
                }
            }

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>[TotalPaletteCount];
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
                        var worldCell = new Int3(
                            first.X + (x * stride) + sampleOffset,
                            first.Y + (y * stride) + sampleOffset,
                            first.Z + (z * stride) + sampleOffset);
                        BiomeKind biome = terrain.BiomeAt(worldCell, biomes);
                        foreach (Int3 direction in Directions)
                        {
                            Int3 next = local + direction;
                            bool inGrid = next.X >= low[0] && next.X < high[0] && next.Y >= low[1] && next.Y < high[1] && next.Z >= low[2] && next.Z < high[2];

                            // 격자(슬롯) 경계 면은 항상 만든다: 층을 돌리거나 벌렸을 때 구멍이 보이면 안 된다.
                            if (inGrid && solid[(next.X - low[0]) + (dimX * ((next.Y - low[1]) + (dimY * (next.Z - low[2]))))])
                            {
                                continue;
                            }

                            var nextWorldCell = new Int3(
                                first.X + (next.X * stride) + sampleOffset,
                                first.Y + (next.Y * stride) + sampleOffset,
                                first.Z + (next.Z * stride) + sampleOffset);

                            // 슬롯 경계 너머가 고체면 조립 상태에선 틈 안쪽에서만 보이는 면이다. 어두우면 지형을 따라 선이 그려져 보이므로 군계 기본색으로 둔다.
                            int faceColor = !inGrid && terrain.IsSolid(nextWorldCell)
                                ? SurfaceColorForBiome(biome, 1)
                                : ColorIndex(terrain, worldCell, direction, biome);
                            triangles[faceColor] ??= new List<int>();
                            AddFace(vertices, normals, triangles[faceColor], local, direction, gridSize);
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

        // 고체 칸의 드러난 면 하나의 색. 그 면이 바라보는 빈칸이 속한 큐브 면의 바깥쪽이 "위"다.
        private static int ColorIndex(TerrainField terrain, Int3 cell, Int3 direction, BiomeKind biome)
        {
            int mouth = MouthColor(terrain, cell);
            if (mouth >= 0)
            {
                return mouth;
            }

            int depth = terrain.DepthOf(cell);
            if (depth < -(terrain.EverestHeight * SnowLinePercent / 100))
            {
                return SnowColor; // 에베레스트 위쪽만 눈(보통 능선은 이 높이에 못 미친다)
            }

            int surface = terrain.SurfaceDepthAt(cell);
            int belowSurface = depth - surface;
            if (belowSurface > SoilDepth)
            {
                return StoneColor;
            }

            if (surface < -terrain.RockRise)
            {
                return RockColor;
            }

            // 전체 화면에서는 1칸 옆면이 화소보다 작아 흙색으로 칠하면 줄무늬가 된다. 맨 위 블록의 옆면은 군계 표면색으로 두고,
            // 두 칸 이상 드러난 곳(절벽·단면)만 흙으로 읽히게 한다. 확대 화면은 한 칸 옆면도 흙이다.
            if (belowSurface > 0 && !IsTop(terrain, cell + direction, direction))
            {
                return SoilColor;
            }

            int waterDepth = terrain.WaterDepthAt(cell);
            if (waterDepth > 0)
            {
                return waterDepth <= 2 ? LakeShallowColor : LakeDeepColor;
            }

            if (terrain.IsShoreAt(cell))
            {
                return LakeShoreColor;
            }

            int elevation = terrain.ElevationAt(cell);
            int step = Math.Max(1, Math.Min(terrain.SlotSize, SlotScale.BaselineSlotCells) / 22);
            if (elevation <= -step)
            {
                return SurfaceColorForBiome(biome, 0);
            }

            if (elevation <= step)
            {
                return SurfaceColorForBiome(biome, 1);
            }

            return SurfaceColorForBiome(biome, elevation <= step * 3 ? 2 : 3);
        }

        private static int SurfaceColorForBiome(BiomeKind biome, int tier)
        {
            return BiomeBase + ((int)biome * 4) + tier;
        }

        // 입구(9개 안팎) 가까이의 칸이면 구멍/테두리 색 번호, 아니면 -1.
        private static int MouthColor(TerrainField terrain, Int3 cell)
        {
            int best = int.MaxValue;
            foreach (Int3 entrance in terrain.CaveEntrances)
            {
                int dx = cell.X - entrance.X;
                int dy = cell.Y - entrance.Y;
                int dz = cell.Z - entrance.Z;
                best = Math.Min(best, (dx * dx) + (dy * dy) + (dz * dz));
            }

            if (best <= MouthDarkRadius * MouthDarkRadius)
            {
                return MouthDark;
            }

            return best <= MouthRingRadius * MouthRingRadius ? MouthRing : -1;
        }

        // 면이 향한 방향이 그 빈칸에서 가장 가까운 큐브 면의 바깥 방향인가(모서리처럼 거리가 같으면 윗면으로 본다).
        private static bool IsTop(TerrainField terrain, Int3 air, Int3 direction)
        {
            int last = terrain.WorldSize - 1;
            int x = Math.Min(air.X, last - air.X);
            int y = Math.Min(air.Y, last - air.Y);
            int z = Math.Min(air.Z, last - air.Z);
            int coordinate = direction.X != 0 ? air.X : direction.Y != 0 ? air.Y : air.Z;
            int ahead = direction.X + direction.Y + direction.Z > 0 ? last - coordinate : coordinate;
            return ahead <= Math.Min(x, Math.Min(y, z));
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
