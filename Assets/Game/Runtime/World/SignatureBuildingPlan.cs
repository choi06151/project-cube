using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>군계별 시그니처 건물 1채의 배치 정보(원본 지형 좌표 기준 → 층 회전 시 슬롯과 함께 이동).</summary>
    public readonly struct SignatureBuildingSpot
    {
        public SignatureBuildingSpot(string id, BiomeKind biome, int slotId, Int3 sourceCell)
        {
            Id = id;
            Biome = biome;
            SlotId = slotId;
            SourceCell = sourceCell;
        }

        public string Id { get; }

        public BiomeKind Biome { get; }

        public int SlotId { get; }

        public Int3 SourceCell { get; }
    }

    /// <summary>
    /// 한 판에 쓰이는 군계(6종)마다 시그니처 건물 1채를 시드로 결정 배치한다(docs/design/군계별-시그니처-건물.md).
    /// 큐브 월드 뷰에서는 대표 실루엣으로 보이고, 탐험 뷰에서는 우회·탐험 가능한 구조물로 나타난다.
    /// </summary>
    public sealed class SignatureBuildingPlan
    {
        private readonly List<SignatureBuildingSpot> _buildings;

        private SignatureBuildingPlan(List<SignatureBuildingSpot> buildings)
        {
            _buildings = buildings;
        }

        public IReadOnlyList<SignatureBuildingSpot> Buildings => _buildings;

        public static string DisplayName(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => "수관 다리집",
                BiomeKind.Snow => "이글루 숙영지",
                BiomeKind.Ice => "유빙 나루",
                BiomeKind.Volcano => "현무암 제련소",
                BiomeKind.Lake => "말뚝 어촌",
                BiomeKind.Desert => "대상 우물역",
                BiomeKind.Crystal => "공명 종탑",
                BiomeKind.Mushroom => "포자 건조장",
                _ => "풍차 마을",
            };
        }

        // PROVISIONAL(확정 아님): 건물 자리를 찾는 격자 간격(슬롯 변의 1/이 값)·최대 고리 수·발밑 허용 높이 차(칸).
        private const int SearchSteps = 44;
        private const int SearchRings = 18;
        private const int FlatSpan = 3;

        public static SignatureBuildingPlan ForTerrain(TerrainField terrain, BiomeMap biomes)
        {
            if (terrain == null)
            {
                throw new ArgumentNullException(nameof(terrain));
            }

            if (biomes == null)
            {
                throw new ArgumentNullException(nameof(biomes));
            }

            var chosen = new List<SignatureBuildingSpot>(BiomeMap.BiomesPerRun);
            int size = terrain.SlotSize;

            // 군계마다 슬롯(노출 면)을 안쪽부터 고른다: 큰 면 중앙(작은 큐브가 면 1개 노출) → 모서리 변 가운데(2개) → 꼭짓점(3개).
            // 큐브 뷰에서 꼭짓점·모서리에 걸리면 건물이 옆으로 잘려 작게 읽히기 때문이다. 같은 순위면 슬롯 번호가 앞선 쪽이다.
            // 건물은 그 슬롯이 속한 작은 큐브(spot.SlotId = 작은 큐브 번호)의 자식이라 층 회전 때 슬롯과 함께 움직인다.
            var bestSlot = new Dictionary<BiomeKind, int>();
            var order = new List<BiomeKind>();
            for (int faceSlotId = 0; faceSlotId < FaceSlots.Count; faceSlotId++)
            {
                BiomeKind biome = biomes.OfFaceSlot(faceSlotId);
                if (!bestSlot.TryGetValue(biome, out int current))
                {
                    bestSlot[biome] = faceSlotId;
                    order.Add(biome);
                }
                else if (FaceSlots.ExposedCount(FaceSlots.CellOf(faceSlotId)) < FaceSlots.ExposedCount(FaceSlots.CellOf(current)))
                {
                    bestSlot[biome] = faceSlotId;
                }
            }

            foreach (BiomeKind biome in order)
            {
                int faceSlotId = bestSlot[biome];
                Int3 cell = FaceSlots.CellOf(faceSlotId);
                int cellId = CubePlacement.IdOf(cell);
                Int3 surfaceCell = FindSlotSurface(terrain, cell, FaceSlots.FaceOf(faceSlotId), size);
                chosen.Add(new SignatureBuildingSpot($"sig-{BiomeMap.IdOf(biome)}-{cellId}", biome, cellId, surfaceCell));
            }

            return new SignatureBuildingPlan(chosen);
        }

        // 슬롯 중심에서 가까운 순서로 훑어 건물이 앉을 마르고 평평한 자리를 찾는다. 평평한 곳이 없으면 안전하기만 한 가장 가까운 자리, 그것도 없으면 중심이다.
        private static Int3 FindSlotSurface(TerrainField terrain, Int3 cell, int face, int size)
        {
            Int3 center = SurfaceAt(terrain, cell, face, size, 0, 0);
            int step = Math.Max(1, size / SearchSteps);
            Int3? fallback = null;
            for (int ring = 0; ring <= SearchRings; ring++)
            {
                for (int i = -ring; i <= ring; i++)
                {
                    for (int j = -ring; j <= ring; j++)
                    {
                        if (Math.Max(Math.Abs(i), Math.Abs(j)) != ring)
                        {
                            continue;
                        }

                        Int3 here = SurfaceAt(terrain, cell, face, size, i * step, j * step);
                        if (!IsSafe(terrain, here))
                        {
                            continue;
                        }

                        fallback ??= here;
                        if (IsFlat(terrain, cell, face, size, i * step, j * step, step))
                        {
                            return here;
                        }
                    }
                }
            }

            return fallback ?? center;
        }

        private static bool IsSafe(TerrainField terrain, Int3 cell)
        {
            GroundEffect effect = GroundEffects.Evaluate(terrain.ZoneAt(cell), WeatherKind.Clear);
            return !effect.Blocked && !effect.Wet && effect.BurnPerSecond <= 0f;
        }

        private static bool IsFlat(TerrainField terrain, Int3 cell, int face, int size, int du, int dv, int reach)
        {
            int lowest = int.MaxValue;
            int highest = int.MinValue;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    Int3 here = SurfaceAt(terrain, cell, face, size, du + (i * reach), dv + (j * reach));
                    if (!IsSafe(terrain, here))
                    {
                        return false;
                    }

                    int elevation = terrain.ElevationAt(here);
                    lowest = Math.Min(lowest, elevation);
                    highest = Math.Max(highest, elevation);
                }
            }

            return highest - lowest <= FlatSpan;
        }

        // 슬롯(작은 큐브 cell 의 face 쪽 노출 면) 중심에서 (du, dv) 떨어진 열을 바깥부터 안쪽으로 훑어 첫 표면 칸을 찾는다.
        private static Int3 SurfaceAt(TerrainField terrain, Int3 cell, int face, int size, int du, int dv)
        {
            int cx = (cell.X * size) + (size / 2) + (face / 2 == 1 ? dv : face / 2 == 2 ? du : 0);
            int cy = (cell.Y * size) + (size / 2) + (face / 2 == 0 ? du : face / 2 == 2 ? dv : 0);
            int cz = (cell.Z * size) + (size / 2) + (face / 2 == 0 ? dv : face / 2 == 1 ? du : 0);
            int max = terrain.WorldSize - 1;
            Int3 normal = FaceSlots.Normal(face);
            int dir = -(normal.X + normal.Y + normal.Z);
            int axis = face / 2;
            int start = (face % 2) == 1 ? max : 0;
            for (int step = 0; step < size; step++)
            {
                int along = start + (dir * step);
                int next = along + dir;
                Int3 here = axis == 0 ? new Int3(along, cy, cz) : axis == 1 ? new Int3(cx, along, cz) : new Int3(cx, cy, along);
                Int3 below = axis == 0 ? new Int3(next, cy, cz) : axis == 1 ? new Int3(cx, next, cz) : new Int3(cx, cy, next);
                if (next >= 0 && next <= max && !terrain.IsSolid(here) && terrain.IsSolid(below))
                {
                    return here;
                }
            }

            return new Int3(Math.Min(max, cx), Math.Min(max, cy), Math.Min(max, cz));
        }
    }
}
