using System;

namespace CUBE.World
{
    /// <summary>
    /// 시드 기반으로 26개 탐험 슬롯에 전체 9군계를 균형 배정한다(8개 군계 각 3슬롯 + 1개 군계 2슬롯 = 26슬롯).
    /// 군계는 원본 슬롯 ID에 묶이므로 층을 회전하면 슬롯과 함께 이동한다.
    /// </summary>
    public sealed class BiomeMap
    {
        public const int BiomeCount = 9;

        private static readonly Int3[] CoreNeighborCells =
        {
            new Int3(2, 1, 1), // +X
            new Int3(0, 1, 1), // -X
            new Int3(1, 1, 2), // +Z
            new Int3(1, 1, 0), // -Z
            new Int3(1, 2, 1), // +Y
            new Int3(1, 0, 1), // -Y
        };

        private readonly BiomeKind[] _slotBiomes;

        private BiomeMap(int seed, BiomeKind[] slotBiomes)
        {
            Seed = seed;
            _slotBiomes = slotBiomes;
        }

        /// <summary>이 군계 배정을 만든 월드 시드.</summary>
        public int Seed { get; }

        /// <summary>시드로 26개 바깥 슬롯의 9군계 배정을 생성한다.</summary>
        public static BiomeMap ForSeed(int seed)
        {
            var outerSlots = new int[CubePlacement.SlotCount - 1];
            int cursor = 0;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (id != CubePlacement.CoreSlotId)
                {
                    outerSlots[cursor++] = id;
                }
            }

            uint state = (uint)seed ^ 0x517CC1B7u;
            if (state == 0u)
            {
                state = 0x9E3779B9u;
            }

            for (int i = outerSlots.Length - 1; i > 0; i--)
            {
                state = NextUint(state);
                int j = (int)(state % (uint)(i + 1));
                (outerSlots[i], outerSlots[j]) = (outerSlots[j], outerSlots[i]);
            }

            // 9군계를 26개 슬롯에 고르게 분배(i % 9 → 8개 군계 3슬롯, 1개 군계 2슬롯).
            var biomes = new BiomeKind[CubePlacement.SlotCount];
            biomes[CubePlacement.CoreSlotId] = BiomeKind.Grass;
            for (int i = 0; i < outerSlots.Length; i++)
            {
                biomes[outerSlots[i]] = (BiomeKind)(i % BiomeCount);
            }

            return new BiomeMap(seed, biomes);
        }

        /// <summary>원본 슬롯 ID의 군계를 돌려준다. 코어 슬롯은 <c>false</c>를 반환한다.</summary>
        public bool TryGetSlotBiome(int slotId, out BiomeKind biome)
        {
            if ((uint)slotId >= CubePlacement.SlotCount || slotId == CubePlacement.CoreSlotId)
            {
                biome = BiomeKind.Grass;
                return false;
            }

            biome = _slotBiomes[slotId];
            return true;
        }

        /// <summary>원본 슬롯 ID의 군계를 돌려준다. 층 회전과 무관하게 슬롯 고유 값이다.</summary>
        public BiomeKind OfSlot(int slotId)
        {
            if ((uint)slotId >= CubePlacement.SlotCount)
            {
                throw new ArgumentOutOfRangeException(nameof(slotId));
            }

            return _slotBiomes[slotId];
        }

        /// <summary>현재 배치에서 월드 격자 위치(0..2)에 놓인 슬롯의 군계를 돌려준다.</summary>
        public BiomeKind AtWorldCell(CubePlacement placement, Int3 worldGridCell)
        {
            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            int slotId = placement.SlotIdAt(worldGridCell);
            return OfSlot(slotId);
        }

        /// <summary>
        /// 현재 배치에서 중앙 코어(1,1,1)와 면을 공유하는 6개 이웃 슬롯의 군계를 [+X, -X, +Z, -Z, +Y, -Y] 순서로 돌려준다.
        /// </summary>
        public BiomeKind[] CoreAdjacentBiomes(CubePlacement placement)
        {
            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            var result = new BiomeKind[CoreNeighborCells.Length];
            for (int i = 0; i < CoreNeighborCells.Length; i++)
            {
                result[i] = AtWorldCell(placement, CoreNeighborCells[i]);
            }

            return result;
        }

        /// <summary>상자·아이템 카탈로그에서 쓰는 군계 식별 문자열.</summary>
        public static string IdOf(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => "forest",
                BiomeKind.Snow => "snow",
                BiomeKind.Ice => "ice",
                BiomeKind.Volcano => "volcano",
                BiomeKind.Lake => "lake",
                BiomeKind.Desert => "desert",
                BiomeKind.Crystal => "crystal",
                BiomeKind.Mushroom => "mushroom",
                _ => "grass",
            };
        }

        /// <summary>HUD 표기용 한글 군계 이름.</summary>
        public static string DisplayName(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => "숲",
                BiomeKind.Snow => "설원",
                BiomeKind.Ice => "빙판",
                BiomeKind.Volcano => "화산",
                BiomeKind.Lake => "호수",
                BiomeKind.Desert => "사막",
                BiomeKind.Crystal => "수정 지대",
                BiomeKind.Mushroom => "버섯 숲",
                _ => "초원",
            };
        }

        private static uint NextUint(uint x)
        {
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            return x;
        }
    }
}
