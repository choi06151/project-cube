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
    /// 9개 군계마다 시그니처 건물 1채를 시드로 결정 배치한다(docs/design/군계별-시그니처-건물.md).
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

            var chosen = new List<SignatureBuildingSpot>(BiomeMap.BiomeCount);
            var placedBiomes = new HashSet<BiomeKind>();
            int size = terrain.SlotSize;

            for (int slotId = 0; slotId < CubePlacement.SlotCount; slotId++)
            {
                if (slotId == CubePlacement.CoreSlotId)
                {
                    continue;
                }

                BiomeKind biome = biomes.OfSlot(slotId);
                if (!placedBiomes.Add(biome))
                {
                    continue;
                }

                Int3 origin = CubePlacement.OriginalPositionOf(slotId);
                Int3 surfaceCell = FindSlotSurfaceCenter(terrain, origin, size);
                chosen.Add(new SignatureBuildingSpot($"sig-{BiomeMap.IdOf(biome)}-{slotId}", biome, slotId, surfaceCell));
            }

            return new SignatureBuildingPlan(chosen);
        }

        private static Int3 FindSlotSurfaceCenter(TerrainField terrain, Int3 origin, int size)
        {
            int cx = (origin.X * size) + (size / 2);
            int cy = (origin.Y * size) + (size / 2);
            int cz = (origin.Z * size) + (size / 2);
            int max = terrain.WorldSize - 1;

            // 슬롯의 바깥면 중 하나를 선택해 그 중심 열의 표면 칸을 찾는다.
            if (origin.Y == 2 || origin.Y == 0)
            {
                int dir = origin.Y == 2 ? -1 : 1;
                int startY = origin.Y == 2 ? max : 0;
                for (int step = 0; step < size; step++)
                {
                    int y = startY + (dir * step);
                    int nextY = y + dir;
                    if (nextY >= 0 && nextY <= max && !terrain.IsSolid(new Int3(cx, y, cz)) && terrain.IsSolid(new Int3(cx, nextY, cz)))
                    {
                        return new Int3(cx, y, cz);
                    }
                }
            }
            else if (origin.X == 2 || origin.X == 0)
            {
                int dir = origin.X == 2 ? -1 : 1;
                int startX = origin.X == 2 ? max : 0;
                for (int step = 0; step < size; step++)
                {
                    int x = startX + (dir * step);
                    int nextX = x + dir;
                    if (nextX >= 0 && nextX <= max && !terrain.IsSolid(new Int3(x, cy, cz)) && terrain.IsSolid(new Int3(nextX, cy, cz)))
                    {
                        return new Int3(x, cy, cz);
                    }
                }
            }
            else
            {
                int dir = origin.Z == 2 ? -1 : 1;
                int startZ = origin.Z == 2 ? max : 0;
                for (int step = 0; step < size; step++)
                {
                    int z = startZ + (dir * step);
                    int nextZ = z + dir;
                    if (nextZ >= 0 && nextZ <= max && !terrain.IsSolid(new Int3(cx, cy, z)) && terrain.IsSolid(new Int3(cx, cy, nextZ)))
                    {
                        return new Int3(cx, cy, z);
                    }
                }
            }

            return new Int3(Math.Min(max, cx), Math.Min(max, cy), Math.Min(max, cz));
        }
    }
}
