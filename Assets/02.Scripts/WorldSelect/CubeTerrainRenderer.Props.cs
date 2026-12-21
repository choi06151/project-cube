using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    // 큐브 전체 뷰의 군계별 대형 상징물과 시그니처 건물을 슬롯 메시에 복셀로 얹는다.
    // 상징물은 슬롯 메시의 일부라서 층을 돌리면 슬롯과 함께 움직이고, 하이라이트도 지형과 함께 바뀐다.
    public sealed partial class CubeTerrainRenderer
    {
        // 큐브 바깥 면 가장자리에서 이 칸 수 안쪽에는 상징물을 두지 않는다(이웃 면의 상징물과 겹치지 않게). PROVISIONAL(확정 아님).
        // 2026-12-13 큐브 전체 화면 3차: 격자가 슬롯당 33 칸이 되어 칸 단위 거리를 반으로 줄였다(월드 거리는 같다).
        private const int PropEdgeMargin = 4;

        // 건물 가까이(칸)에는 일반 상징물을 두지 않는다.
        private const int BuildingClearRadius = 8;

        // 상징물 후보 격자 한 칸(격자 칸 수). 숲(가장 촘촘한 군계)의 간격이다.
        private const int Bucket = 4;

        // 숲·버섯 숲 군락: 나무·버섯끼리 최소 간격(격자 칸), 무리 노이즈 주기, 빈터 문턱, 톤 노이즈 주기. PROVISIONAL(확정 아님).
        private const int ForestTreeSpacing = 4;
        private const int MushroomSpacing = 6;
        private const float ForestClumpScale = 0.13f;
        private const float ForestClearing = 0.38f;
        private const float ForestToneScale = 0.07f;

        // 상징물 높이 음영의 밑동 밝기와 복셀별 밝기 폭. PROVISIONAL(확정 아님).
        private const float PropShadeBase = 0.72f;
        private const float PropJitter = 0.12f;

        private void AddProps(
            TerrainField terrain,
            BiomeMap biomes,
            SignatureBuildingPlan buildings,
            int slotId,
            bool[] solid,
            int[] low,
            int[] high,
            int stride,
            int gridSize,
            List<Vector3> vertices,
            List<Vector3> normals,
            List<Color> colors,
            List<int>[] triangles,
            List<MoteSeed> motes)
        {
            int terrainVertexCount = vertices.Count;
            var contacts = new List<ContactDisc>();
            Int3 origin = CubePlacement.OriginalPositionOf(slotId);
            int size = terrain.SlotSize;
            var first = new Int3(origin.X * size, origin.Y * size, origin.Z * size);
            int sampleOffset = stride / 2;

            for (int dirIndex = 0; dirIndex < Directions.Length; dirIndex++)
            {
                Int3 d = Directions[dirIndex];
                int axis = d.X != 0 ? 0 : d.Y != 0 ? 1 : 2;
                int sign = d.X + d.Y + d.Z;
                int originAxis = axis == 0 ? origin.X : axis == 1 ? origin.Y : origin.Z;
                bool exposed = sign > 0 ? originAxis == CubePlacement.AxisLength - 1 : originAxis == 0;
                if (!exposed)
                {
                    continue;
                }

                int t1 = axis == 0 ? 1 : 0;
                int t2 = axis == 2 ? 1 : 2;
                int[,] top = TopHeights(solid, low, high, axis, sign, t1, t2, gridSize);
                var placed = new List<Vector2Int>();

                // 시그니처 건물: 이 슬롯에 속한 건물 중 이 면에 놓이는 것.
                if (buildings != null)
                {
                    for (int i = 0; i < buildings.Buildings.Count; i++)
                    {
                        SignatureBuildingSpot spot = buildings.Buildings[i];
                        if (spot.SlotId != slotId || DominantFace(terrain, spot.SourceCell) != dirIndex)
                        {
                            continue;
                        }

                        int p = Mathf.Clamp((Component(spot.SourceCell, t1) - Component(first, t1)) / stride, 0, gridSize - 1);
                        int q = Mathf.Clamp((Component(spot.SourceCell, t2) - Component(first, t2)) / stride, 0, gridSize - 1);
                        if (top[p, q] == int.MinValue)
                        {
                            continue;
                        }

                        EmitShape(OverviewProps.Signature(spot.Biome), axis, sign, t1, t2, p + 0.5f, q + 0.5f, top[p, q], gridSize, vertices, normals, colors, triangles, true, contacts);
                        placed.Add(new Vector2Int(p, q));
                    }
                }

                PlaceBiomeProps(terrain, biomes, slotId, dirIndex, axis, sign, t1, t2, top, first, stride, sampleOffset, gridSize, placed, placed.Count, vertices, normals, colors, triangles, contacts);
                AddMotes(terrain, biomes, slotId, dirIndex, axis, sign, t1, t2, top, first, stride, sampleOffset, gridSize, motes);
            }

            ApplyContactShade(vertices, normals, colors, terrainVertexCount, contacts, gridSize);
        }

        // 소품 발치 접촉 그늘의 모양·세기. PROVISIONAL(확정 아님).
        private const float ContactMargin = 2.0f;
        private const float ContactStrengthProp = 0.58f;
        private const float ContactStrengthTree = 0.52f;

        private readonly struct ContactDisc
        {
            public ContactDisc(Vector3 center, int axis, int sign, float radius, float strength)
            {
                Center = center;
                Axis = axis;
                Sign = sign;
                Radius = radius;
                Strength = strength;
            }

            public Vector3 Center { get; }

            public int Axis { get; }

            public int Sign { get; }

            public float Radius { get; }

            public float Strength { get; }
        }

        // 지면 정점(처음 terrainCount 개) 중 소품과 같은 평면·같은 방향의 것을, 소품 중심에서 멀수록 덜 어둡게 곱한다. 겹치면 더 어두운 쪽만 쓴다.
        private static void ApplyContactShade(List<Vector3> vertices, List<Vector3> normals, List<Color> colors, int terrainCount, List<ContactDisc> contacts, int gridSize)
        {
            if (contacts.Count == 0)
            {
                return;
            }

            float planeTolerance = 0.5f / gridSize;
            for (int i = 0; i < terrainCount; i++)
            {
                Vector3 position = vertices[i];
                Vector3 normal = normals[i];
                float dark = 0f;
                for (int c = 0; c < contacts.Count; c++)
                {
                    ContactDisc disc = contacts[c];
                    float facing = disc.Axis == 0 ? normal.x : disc.Axis == 1 ? normal.y : normal.z;
                    if (facing * disc.Sign < 0.9f)
                    {
                        continue;
                    }

                    Vector3 offset = position - disc.Center;
                    float height = disc.Axis == 0 ? offset.x : disc.Axis == 1 ? offset.y : offset.z;
                    if (Math.Abs(height) > planeTolerance)
                    {
                        continue;
                    }

                    float distance = Mathf.Sqrt(offset.sqrMagnitude - (height * height));
                    if (distance >= disc.Radius)
                    {
                        continue;
                    }

                    float f = 1f - (distance / disc.Radius);
                    dark = Math.Max(dark, disc.Strength * f * f * (3f - (2f * f)));
                }

                if (dark > 0f)
                {
                    Color color = colors[i];
                    float multiply = 1f - dark;
                    colors[i] = new Color(color.r * multiply, color.g * multiply, color.b * multiply, color.a);
                }
            }
        }

        private void PlaceBiomeProps(
            TerrainField terrain,
            BiomeMap biomes,
            int slotId,
            int dirIndex,
            int axis,
            int sign,
            int t1,
            int t2,
            int[,] top,
            Int3 first,
            int stride,
            int sampleOffset,
            int gridSize,
            List<Vector2Int> placed,
            int buildingCount,
            List<Vector3> vertices,
            List<Vector3> normals,
            List<Color> colors,
            List<int>[] triangles,
            List<ContactDisc> contacts)
        {
            // 군계에 따라 버킷(상징물 사이 간격, 격자 칸)이 다르다. 한 면 슬롯 안에서 군계는 하나지만 꼭짓점·모서리 큐브는 면마다 다르다.
            for (int pass = 0; pass < 1; pass++)
            {
                for (int bu = 0; bu * Bucket < gridSize; bu++)
                {
                    for (int bv = 0; bv * Bucket < gridSize; bv++)
                    {
                        // 가장 촘촘한 군계(숲)를 기준 격자로 쓰고, 성긴 군계는 격자를 건너뛰어 간격을 넓힌다.
                        int pa = (bu * Bucket) + (Bucket / 2);
                        int qa = (bv * Bucket) + (Bucket / 2);
                        if (pa < PropEdgeMargin || qa < PropEdgeMargin || pa >= gridSize - PropEdgeMargin || qa >= gridSize - PropEdgeMargin)
                        {
                            continue;
                        }

                        uint h = Hash(terrain.Seed, slotId, dirIndex, bu, bv);
                        int p = pa + (int)(h % 3u) - 1;
                        int q = qa + (int)((h >> 5) % 3u) - 1;
                        if (p < PropEdgeMargin || q < PropEdgeMargin || p >= gridSize - PropEdgeMargin || q >= gridSize - PropEdgeMargin)
                        {
                            continue;
                        }

                        int a = top[p, q];
                        if (a == int.MinValue || !IsGentle(top, p, q, gridSize))
                        {
                            continue;
                        }

                        Int3 worldCell = WorldCellOf(first, stride, sampleOffset, axis, t1, t2, a, p, q);
                        BiomeKind biome = terrain.BiomeAt(worldCell, biomes);
                        SurfaceZone zone = terrain.ZoneAt(worldCell);
                        if (!BiomeSpacing(biome, bu, bv, h, zone, out int spacing, out float chance))
                        {
                            continue;
                        }

                        // 간격: 기준 격자의 spacing/8 칸마다 하나만 후보로 삼는다(spacing 은 기준 격자 8 단위로 적은 값).
                        int step = Math.Max(1, spacing / 8);
                        if ((bu % step) != 0 || (bv % step) != 0)
                        {
                            continue;
                        }

                        float variant = ((h >> 20) % 1000u) / 1000f;
                        int tone = 0;
                        int treeSpacing = BuildingClearRadius;
                        if (biome == BiomeKind.Forest || biome == BiomeKind.Mushroom)
                        {
                            // 격자에서 더 흩뜨리고, 낮은 주파수 노이즈로 빽빽한 무리와 빈터·가장자리 덤불을 만든다.
                            p = Mathf.Clamp(p + (int)((h >> 3) % 3u) - 1, PropEdgeMargin, gridSize - PropEdgeMargin - 1);
                            q = Mathf.Clamp(q + (int)((h >> 8) % 3u) - 1, PropEdgeMargin, gridSize - PropEdgeMargin - 1);
                            if (top[p, q] == int.MinValue || !IsGentle(top, p, q, gridSize))
                            {
                                continue;
                            }

                            a = top[p, q];
                            float offset = Hash(terrain.Seed, slotId, dirIndex, 0, 0) % 997u;
                            float clump = Mathf.PerlinNoise((p * ForestClumpScale) + offset, q * ForestClumpScale);
                            if (clump < ForestClearing)
                            {
                                chance *= 0.2f;
                                variant *= 0.29f;
                            }
                            else if (clump < ForestClearing + 0.08f)
                            {
                                variant *= 0.58f;
                            }

                            float shade = Mathf.PerlinNoise((p * ForestToneScale) - offset, (q * ForestToneScale) + 31.7f);
                            tone = shade > 0.58f ? 1 : shade < 0.4f ? 2 : 0;
                            treeSpacing = biome == BiomeKind.Forest ? ForestTreeSpacing : MushroomSpacing;
                        }

                        if (((h >> 10) % 1000u) / 1000f > chance)
                        {
                            continue;
                        }

                        if (NearAny(placed, buildingCount, p, q, treeSpacing))
                        {
                            continue;
                        }

                        OverviewProps.Shape shape = ShapeFor(biome, zone, variant, tone);
                        if (shape == null)
                        {
                            continue;
                        }

                        // 나무(초원·숲·설원)는 접지 그림자만 다르다. 구름은 나무를 포함한 모든 소품을 덮는다(디렉터 요청 2026-12-21).
                        bool isTree = biome == BiomeKind.Grass || biome == BiomeKind.Forest || biome == BiomeKind.Snow;
                        EmitShape(shape, axis, sign, t1, t2, p + 0.5f, q + 0.5f, a, gridSize, vertices, normals, colors, triangles, isTree, contacts);
                        placed.Add(new Vector2Int(p, q));
                    }
                }
            }
        }

        // 군계·구역별 상징물 간격(격자 칸, 8의 배수)과 놓일 확률. 상징물이 없는 군계/구역이면 false.
        private static bool BiomeSpacing(BiomeKind biome, int bu, int bv, uint hash, SurfaceZone zone, out int spacing, out float chance)
        {
            spacing = 8;
            chance = 0f;
            switch (biome)
            {
                case BiomeKind.Grass:
                    // 2026-12-13 큐브 전체 화면 3차: 넓은 초록 평면이 밋밋해 드문드문 작은 나무를 둔다. PROVISIONAL(확정 아님).
                    chance = 0.35f;
                    spacing = 16;
                    break;
                case BiomeKind.Forest:
                    chance = zone == SurfaceZone.Grove ? 0.92f : 0f;
                    spacing = 8;
                    break;
                case BiomeKind.Snow:
                    chance = zone == SurfaceZone.PackedSnow ? 0f : 0.55f;
                    spacing = 16;
                    break;
                case BiomeKind.Ice:
                    chance = zone == SurfaceZone.SmoothIce ? 0.55f : 0f;
                    spacing = 24;
                    break;
                case BiomeKind.Volcano:
                    // 면 하나가 큰 화산 하나이므로 작은 분화구는 드물게만 둔다.
                    chance = zone == SurfaceZone.LavaGroove ? 0f : 0.12f;
                    spacing = 24;
                    break;
                case BiomeKind.Desert:
                    chance = zone == SurfaceZone.Sandstone ? 0.85f : 0.3f;
                    spacing = zone == SurfaceZone.Sandstone ? 16 : 16;
                    break;
                case BiomeKind.Crystal:
                    chance = zone == SurfaceZone.CrystalVein ? 0.95f : 0.28f;
                    spacing = 16;
                    break;
                case BiomeKind.Mushroom:
                    chance = zone == SurfaceZone.CapShelf ? 0.4f : 0.82f;
                    spacing = 8;
                    break;
            }

            return chance > 0f;
        }

        private static OverviewProps.Shape ShapeFor(BiomeKind biome, SurfaceZone zone, float variant, int tone)
        {
            return biome switch
            {
                BiomeKind.Grass => OverviewProps.MeadowTree(variant),
                BiomeKind.Forest => OverviewProps.ForestCanopy(variant, tone),
                BiomeKind.Snow => OverviewProps.SnowPine(variant),
                BiomeKind.Ice => OverviewProps.IceBergs(variant),
                BiomeKind.Volcano => OverviewProps.CraterCone(variant),
                BiomeKind.Desert => zone == SurfaceZone.Sandstone ? OverviewProps.MesaPillar(variant) : OverviewProps.Cactus(variant),
                BiomeKind.Crystal => OverviewProps.CrystalCluster(variant),
                BiomeKind.Mushroom => OverviewProps.MushroomShelves(variant),
                _ => null,
            };
        }

        // 지면이 너무 가파르면(바위 절벽·계곡 벽) 상징물을 두지 않는다.
        private static bool IsGentle(int[,] top, int p, int q, int gridSize)
        {
            int center = top[p, q];
            for (int o = -2; o <= 2; o += 4)
            {
                int a = top[Math.Clamp(p + o, 0, gridSize - 1), q];
                int b = top[p, Math.Clamp(q + o, 0, gridSize - 1)];
                if (a == int.MinValue || b == int.MinValue || Math.Abs(a - center) > 1 || Math.Abs(b - center) > 1)
                {
                    return false;
                }
            }

            return true;
        }

        // 앞의 buildingCount 개는 시그니처 건물이라 넓게 비우고, 나머지 소품끼리는 propSpacing 만큼만 띄운다.
        private static bool NearAny(List<Vector2Int> placed, int buildingCount, int p, int q, int propSpacing)
        {
            for (int i = 0; i < placed.Count; i++)
            {
                int dp = placed[i].x - p;
                int dq = placed[i].y - q;
                int radius = i < buildingCount ? BuildingClearRadius : propSpacing;
                if ((dp * dp) + (dq * dq) < radius * radius)
                {
                    return true;
                }
            }

            return false;
        }

        // 격자 단면의 바깥쪽에서 안쪽으로 훑어 처음 만나는 고체 칸의 축 번호(없으면 int.MinValue).
        private static int[,] TopHeights(bool[] solid, int[] low, int[] high, int axis, int sign, int t1, int t2, int gridSize)
        {
            int dimX = high[0] - low[0];
            int dimY = high[1] - low[1];
            var result = new int[gridSize, gridSize];
            var c = new int[3];
            for (int p = 0; p < gridSize; p++)
            {
                for (int q = 0; q < gridSize; q++)
                {
                    result[p, q] = int.MinValue;
                    c[t1] = p;
                    c[t2] = q;
                    int start = sign > 0 ? high[axis] - 1 : low[axis];
                    int end = sign > 0 ? low[axis] - 1 : high[axis];
                    for (int a = start; a != end; a -= sign)
                    {
                        c[axis] = a;
                        if (solid[(c[0] - low[0]) + (dimX * ((c[1] - low[1]) + (dimY * (c[2] - low[2]))))])
                        {
                            result[p, q] = a;
                            break;
                        }
                    }
                }
            }

            return result;
        }

        // 건물이 놓이는 큰 면: 원본 지형 칸이 큐브 중심에서 가장 멀리 벗어난 축과 부호. Directions 배열의 번호를 돌려준다.
        private static int DominantFace(TerrainField terrain, Int3 cell)
        {
            float center = (terrain.WorldSize - 1) * 0.5f;
            float dx = cell.X - center;
            float dy = cell.Y - center;
            float dz = cell.Z - center;
            float ax = Math.Abs(dx);
            float ay = Math.Abs(dy);
            float az = Math.Abs(dz);
            if (ax >= ay && ax >= az)
            {
                return dx >= 0f ? 0 : 1;
            }

            return ay >= az ? (dy >= 0f ? 2 : 3) : (dz >= 0f ? 4 : 5);
        }

        private static int Component(Int3 v, int axis)
        {
            return axis == 0 ? v.X : axis == 1 ? v.Y : v.Z;
        }

        private static Int3 WorldCellOf(Int3 first, int stride, int sampleOffset, int axis, int t1, int t2, int a, int p, int q)
        {
            int cx = axis == 0 ? a : t1 == 0 ? p : q;
            int cy = axis == 1 ? a : t1 == 1 ? p : q;
            int cz = axis == 2 ? a : t1 == 2 ? p : q;
            return new Int3(
                first.X + (cx * stride) + sampleOffset,
                first.Y + (cy * stride) + sampleOffset,
                first.Z + (cz * stride) + sampleOffset);
        }

        private static uint Hash(int seed, int slotId, int dirIndex, int bu, int bv)
        {
            unchecked
            {
                uint h = (uint)seed * 2654435761u;
                h ^= (uint)(slotId + 1) * 40503u;
                h = (h << 13) | (h >> 19);
                h ^= (uint)(dirIndex + 3) * 69069u;
                h *= 2246822519u;
                h ^= (uint)(bu + 11) * 3266489917u;
                h = (h << 11) | (h >> 21);
                h ^= (uint)(bv + 17) * 668265263u;
                h *= 374761393u;
                h ^= h >> 15;
                return h;
            }
        }

        // 도형 복셀을 큰 면에 놓는다. top 은 지면 고체 칸의 축 번호이고, 복셀 (u, v, 0)이 그 바로 위에 선다.
        private void EmitShape(
            OverviewProps.Shape shape,
            int axis,
            int sign,
            int t1,
            int t2,
            float centerP,
            float centerQ,
            int top,
            int gridSize,
            List<Vector3> vertices,
            List<Vector3> normals,
            List<Color> colors,
            List<int>[] triangles,
            bool isTree,
            List<ContactDisc> contacts)
        {
            // 알파 1 = 구름이 덮는 소품 표시(발광 번짐은 1 미만이라 겹치지 않는다).
            const float coverMark = 1f;
            float cells = shape.CellsPerVoxel;
            float plane = sign > 0 ? top + 1f : top;
            int tallest = 1;
            float reach = 0f;
            foreach (KeyValuePair<int, PropColor> voxel in shape.Voxels)
            {
                OverviewProps.Shape.Unpack(voxel.Key, out int fu, out int fv, out int voxelHeight);
                tallest = Math.Max(tallest, voxelHeight);
                reach = Math.Max(reach, Math.Max(Math.Abs(fu), Math.Abs(fv)));
            }

            // 접촉 그늘: 소품 발치 지면을 부드럽게 어둡힌다(정점색으로 굽는다).
            float along0 = plane;
            var contactCell = new Vector3(
                axis == 0 ? along0 : t1 == 0 ? centerP : centerQ,
                axis == 1 ? along0 : t1 == 1 ? centerP : centerQ,
                axis == 2 ? along0 : t1 == 2 ? centerP : centerQ);
            contacts.Add(new ContactDisc(
                (contactCell / gridSize) - (Vector3.one * 0.5f),
                axis,
                sign,
                ((reach + ContactMargin) * cells) / gridSize,
                isTree ? ContactStrengthTree : ContactStrengthProp));

            foreach (KeyValuePair<int, PropColor> voxel in shape.Voxels)
            {
                OverviewProps.Shape.Unpack(voxel.Key, out int u, out int v, out int h);
                int paletteIndex = PropBase + (int)voxel.Value;

                // 상징물 음영: 밑동은 어둡고 위로 갈수록 밝다. 복셀마다 밝기 폭을 줘 단색 덩어리로 보이지 않게 한다. PROVISIONAL(확정 아님).
                float rise = PropShadeBase + ((1f - PropShadeBase) * Mathf.Clamp01(h / (float)tallest));
                float jitter = 1f - (PropJitter * 0.5f) + (PropJitter * (((u * 73) ^ (v * 151) ^ (h * 37) ^ top) & 255) / 255f);
                for (int face = 0; face < 6; face++)
                {
                    int du = face == 0 ? 1 : face == 1 ? -1 : 0;
                    int dv = face == 2 ? 1 : face == 3 ? -1 : 0;
                    int dh = face == 4 ? 1 : face == 5 ? -1 : 0;
                    if (shape.Has(u + du, v + dv, h + dh))
                    {
                        continue;
                    }

                    float along = plane + (sign * (h + 0.5f) * cells);
                    float sideP = centerP + (u * cells);
                    float sideQ = centerQ + (v * cells);
                    var boxCenter = new Vector3(
                        axis == 0 ? along : t1 == 0 ? sideP : sideQ,
                        axis == 1 ? along : t1 == 1 ? sideP : sideQ,
                        axis == 2 ? along : t1 == 2 ? sideP : sideQ);
                    var normalVector = new Int3(
                        axis == 0 ? sign * dh : t1 == 0 ? du : dv,
                        axis == 1 ? sign * dh : t1 == 1 ? du : dv,
                        axis == 2 ? sign * dh : t1 == 2 ? du : dv);
                    triangles[paletteIndex] ??= new List<int>();
                    AddBoxFace(
                        vertices,
                        normals,
                        triangles[paletteIndex],
                        boxCenter,
                        cells * 0.5f,
                        normalVector,
                        gridSize);
                    float shade = rise * jitter * (dh < 0 ? 0.7f : 1f);
                    for (int i = 0; i < 4; i++)
                    {
                        colors.Add(new Color(shade, shade, shade, coverMark));
                    }
                }
            }
        }

        private static void AddBoxFace(List<Vector3> vertices, List<Vector3> normals, List<int> triangles, Vector3 boxCenter, float half, Int3 direction, int size)
        {
            var normal = new Vector3(direction.X, direction.Y, direction.Z);
            Vector3 side = direction.Y != 0 ? Vector3.right : Vector3.up;
            Vector3 other = Vector3.Cross(normal, side);
            Vector3 center = boxCenter + (normal * half);

            int start = vertices.Count;
            AddVertex(vertices, normals, center - (side * half) - (other * half), normal, size);
            AddVertex(vertices, normals, center + (side * half) - (other * half), normal, size);
            AddVertex(vertices, normals, center + (side * half) + (other * half), normal, size);
            AddVertex(vertices, normals, center - (side * half) + (other * half), normal, size);
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
            triangles.Add(start);
            triangles.Add(start + 2);
            triangles.Add(start + 3);
        }
    }
}
