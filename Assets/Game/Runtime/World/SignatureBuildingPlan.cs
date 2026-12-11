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
            var placedBiomes = new HashSet<BiomeKind>();
            int size = terrain.SlotSize;

            // 슬롯(노출 면) 번호 순으로 훑어 그 판에 쓰이는 군계마다 첫 슬롯의 면 중심에 건물을 둔다.
            // 건물은 그 슬롯이 속한 작은 큐브(spot.SlotId = 작은 큐브 번호)의 자식이라 층 회전 때 슬롯과 함께 움직인다.
            for (int faceSlotId = 0; faceSlotId < FaceSlots.Count; faceSlotId++)
            {
                BiomeKind biome = biomes.OfFaceSlot(faceSlotId);
                if (!placedBiomes.Add(biome))
                {
                    continue;
                }

                Int3 cell = FaceSlots.CellOf(faceSlotId);
                int cellId = CubePlacement.IdOf(cell);
                Int3 surfaceCell = FindSlotSurfaceCenter(terrain, cell, FaceSlots.FaceOf(faceSlotId), size);
                chosen.Add(new SignatureBuildingSpot($"sig-{BiomeMap.IdOf(biome)}-{cellId}", biome, cellId, surfaceCell));
            }

            return new SignatureBuildingPlan(chosen);
        }

        // 슬롯(작은 큐브 cell 의 face 쪽 노출 면) 중심 열에서 바깥부터 안쪽으로 훑어 첫 표면 칸을 찾는다.
        private static Int3 FindSlotSurfaceCenter(TerrainField terrain, Int3 cell, int face, int size)
        {
            int cx = (cell.X * size) + (size / 2);
            int cy = (cell.Y * size) + (size / 2);
            int cz = (cell.Z * size) + (size / 2);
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
