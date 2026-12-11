using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 한 판의 군계 배정. 확정 기획: 사용 가능한 군계 후보에서 서로 다른 6종을 시드로 뽑아 큰 면 여섯에 한 군계씩 배정하고,
    /// 각 면의 슬롯(노출 면) 9개를 그 군계로 채워 완성 상태를 만든다. 군계는 슬롯 고유 값이라 층 회전으로 바뀌지 않는다.
    /// 섞인 시작 배치는 <see cref="RunLayout"/> 이 만든다.
    /// </summary>
    public sealed class BiomeMap
    {
        /// <summary>후보로 구현된 군계 종류 수(<see cref="BiomeKind"/> 전체). 한 판에는 <see cref="BiomesPerRun"/> 종만 쓴다.</summary>
        public const int BiomeCount = 9;

        /// <summary>한 판에 쓰는 군계 종류 수(큰 면 수).</summary>
        public const int BiomesPerRun = FaceSlots.FaceCount;

        private static readonly BiomeKind[] AllCandidates =
        {
            BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano,
            BiomeKind.Lake, BiomeKind.Desert, BiomeKind.Crystal, BiomeKind.Mushroom,
        };

        // 현재 배치의 월드 칸 + 바깥 방향으로 코어 인접 6슬롯을 [+X, -X, +Z, -Z, +Y, -Y] 순서로 읽는다.
        private static readonly (Int3 Cell, int Face)[] CoreNeighborSlots =
        {
            (new Int3(2, 1, 1), 1),
            (new Int3(0, 1, 1), 0),
            (new Int3(1, 1, 2), 5),
            (new Int3(1, 1, 0), 4),
            (new Int3(1, 2, 1), 3),
            (new Int3(1, 0, 1), 2),
        };

        private readonly BiomeKind[] _faceBiomes;
        private readonly BiomeKind[] _slotBiomes;

        private BiomeMap(int seed, BiomeKind[] faceBiomes)
        {
            Seed = seed;
            _faceBiomes = faceBiomes;
            _slotBiomes = new BiomeKind[FaceSlots.Count];
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                _slotBiomes[id] = faceBiomes[FaceSlots.FaceOf(id)];
            }
        }

        /// <summary>이 군계 배정을 만든 월드 시드.</summary>
        public int Seed { get; }

        /// <summary>사용 가능한 군계 후보 전체(현재 구현된 9종).</summary>
        public static IReadOnlyList<BiomeKind> DefaultCandidates => AllCandidates;

        /// <summary>완성 상태에서 각 큰 면(<see cref="FaceSlots"/> 면 번호)에 배정된 군계.</summary>
        public IReadOnlyList<BiomeKind> FaceBiomes => _faceBiomes;

        /// <summary>구현된 모든 군계를 후보로 6종을 뽑는다.</summary>
        public static BiomeMap ForSeed(int seed)
        {
            return ForSeed(seed, AllCandidates);
        }

        /// <summary>
        /// 시드와 후보로 슬롯 군계 배정을 만든다. 같은 시드·후보면 결과가 같다.
        /// 서로 다른 후보가 6종 미만이면 중복으로 채우지 않고 <see cref="InsufficientBiomeCandidatesException"/> 을 던진다.
        /// </summary>
        public static BiomeMap ForSeed(int seed, IReadOnlyList<BiomeKind> candidates)
        {
            if (candidates == null)
            {
                throw new ArgumentNullException(nameof(candidates));
            }

            var distinct = new List<BiomeKind>(candidates.Count);
            foreach (BiomeKind biome in candidates)
            {
                if (!distinct.Contains(biome))
                {
                    distinct.Add(biome);
                }
            }

            if (distinct.Count < BiomesPerRun)
            {
                throw new InsufficientBiomeCandidatesException(distinct.Count, BiomesPerRun);
            }

            uint state = (uint)seed ^ 0x517CC1B7u;
            if (state == 0u)
            {
                state = 0x9E3779B9u;
            }

            for (int i = distinct.Count - 1; i > 0; i--)
            {
                state = NextUint(state);
                int j = (int)(state % (uint)(i + 1));
                (distinct[i], distinct[j]) = (distinct[j], distinct[i]);
            }

            var faceBiomes = new BiomeKind[BiomesPerRun];
            for (int face = 0; face < BiomesPerRun; face++)
            {
                faceBiomes[face] = distinct[face];
            }

            return new BiomeMap(seed, faceBiomes);
        }

        /// <summary>슬롯(노출 면 번호 0~53)의 군계. 층을 돌려도 슬롯 고유 값이다.</summary>
        public BiomeKind OfFaceSlot(int faceSlotId)
        {
            if ((uint)faceSlotId >= FaceSlots.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(faceSlotId));
            }

            return _slotBiomes[faceSlotId];
        }

        /// <summary>
        /// 최초(원본 지형) 기준으로 작은 큐브 cellId 의 face 쪽 슬롯 군계. 그 면이 안쪽이면 같은 방향의 가장 바깥 칸 슬롯을 읽는다.
        /// 지형은 원본 좌표에서 만들어지므로 지형 생성·색칠이 이 값을 쓴다.
        /// </summary>
        public BiomeKind OfCellFace(int cellId, int face)
        {
            return OfFaceSlot(SlotIdOfCellFace(cellId, face));
        }

        /// <summary><see cref="OfCellFace"/> 가 읽는 슬롯 번호. 안쪽 면이면 같은 방향의 가장 바깥 칸 슬롯이다.</summary>
        public static int SlotIdOfCellFace(int cellId, int face)
        {
            Int3 cell = CubePlacement.OriginalPositionOf(cellId);
            int axis = face / 2;
            int edge = (face % 2) == 1 ? CubePlacement.AxisLength - 1 : 0;
            Int3 outer = axis == 0 ? new Int3(edge, cell.Y, cell.Z) : axis == 1 ? new Int3(cell.X, edge, cell.Z) : new Int3(cell.X, cell.Y, edge);
            return FaceSlots.IdOf(outer, face);
        }

        /// <summary>현재 배치에서 칸 position 의 큐브가 worldFace 쪽으로 내놓은 슬롯의 군계. 화면이 지금 바깥 면에서 읽는 값이다.</summary>
        public BiomeKind AtWorldFace(CubePlacement placement, Int3 position, int worldFace)
        {
            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            return OfFaceSlot(placement.FaceSlotIdAt(position, worldFace));
        }

        /// <summary>현재 바깥 면 worldFace 에 보이는 슬롯 9개의 군계(면 안 칸 순서).</summary>
        public BiomeKind[] BiomesOnWorldFace(CubePlacement placement, int worldFace)
        {
            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            int axis = worldFace / 2;
            int edge = (worldFace % 2) == 1 ? CubePlacement.AxisLength - 1 : 0;
            var result = new BiomeKind[FaceSlots.PerFace];
            int next = 0;
            for (int a = 0; a < CubePlacement.AxisLength; a++)
            {
                for (int b = 0; b < CubePlacement.AxisLength; b++)
                {
                    Int3 position = axis == 0 ? new Int3(edge, a, b) : axis == 1 ? new Int3(a, edge, b) : new Int3(a, b, edge);
                    result[next++] = AtWorldFace(placement, position, worldFace);
                }
            }

            return result;
        }

        /// <summary>
        /// 현재 배치에서 큰 면 가운데(코어와 면을 공유하는 6칸)에 놓인 슬롯의 군계를 [+X, -X, +Z, -Z, +Y, -Y] 순서로 돌려준다.
        /// 큰 면 가운데 작은 큐브는 슬롯이 하나뿐이라 값이 하나로 정해진다.
        /// </summary>
        public BiomeKind[] CoreAdjacentBiomes(CubePlacement placement)
        {
            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            var result = new BiomeKind[CoreNeighborSlots.Length];
            for (int i = 0; i < CoreNeighborSlots.Length; i++)
            {
                result[i] = AtWorldFace(placement, CoreNeighborSlots[i].Cell, CoreNeighborSlots[i].Face);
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
