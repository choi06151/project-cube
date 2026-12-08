using System;

namespace CUBE.World
{
    /// <summary>
    /// 시드로 만든 큐브 월드의 원본 3D 지형(개요 층). 원본 월드 칸 좌표(각 축 0 ~ 3×슬롯 크기-1)를 주면 고체인지 답한다.
    /// 큐브는 속이 찬 덩어리이고, 바깥 6면은 노이즈로 오르내리는 겉면 기복이 있으며, 안쪽에는 겉면까지 이어지는 동굴이 뚫려 있다.
    /// 슬롯 경계를 모르는 하나의 연속 함수라서 최초 배치에서는 슬롯 이음매에 인공 단차가 없다.
    /// </summary>
    public sealed class TerrainField
    {
        /// <summary>겉면 기복 깊이의 최댓값(칸). 겉에서 이만큼까지 파여 있을 수 있다.</summary>
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        public const int MaxRelief = 4;

        // PROVISIONAL(확정 아님): 노이즈 격자 주기·동굴 굵기·기복 늘림 배율은 모두 시험용 임시값이다.
        private const int NoiseMax = 65535;
        private const int NoiseHalf = 32768;
        // 한 칸당 기복 변화 상한 ≈ 1.5 × 65535 / 주기 × 배율 × (MaxRelief + 1) / 65536 이 1 미만이어야 이웃 사이 단차가 1을 넘지 않는다.
        private const int ReliefPeriod = 14;
        private const int ReliefStretchTimes10 = 15;

        // 기복 기준점(NoiseHalf 보다 낮으면 평지가 더 많다).
        private const int ReliefCenter = 26000;
        private const int CavePeriodA = 10;
        private const int CavePeriodB = 14;
        private const int CaveHalfWidth = 7000;
        private const int SaltRelief = 1;
        private const int SaltCaveA = 2;
        private const int SaltCaveB = 3;

        private readonly int _seed;

        /// <param name="seed">월드 시드.</param>
        /// <param name="slotSize">슬롯 한 변의 칸 수. 1 이상.</param>
        public TerrainField(int seed, int slotSize)
        {
            if (slotSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotSize));
            }

            _seed = seed;
            Seed = seed;
            SlotSize = slotSize;
            WorldSize = slotSize * CubePlacement.AxisLength;
        }

        /// <summary>월드 시드.</summary>
        public int Seed { get; }

        /// <summary>슬롯 한 변의 칸 수.</summary>
        public int SlotSize { get; }

        /// <summary>월드 한 변의 칸 수(슬롯 3개).</summary>
        public int WorldSize { get; }

        /// <summary>월드 안의 칸인가.</summary>
        public bool Contains(Int3 cell)
        {
            return (uint)cell.X < WorldSize && (uint)cell.Y < WorldSize && (uint)cell.Z < WorldSize;
        }

        /// <summary>가장 가까운 바깥면까지의 거리(칸). 가장 바깥 칸이 0이다.</summary>
        public int DepthOf(Int3 cell)
        {
            int last = WorldSize - 1;
            int depthX = Math.Min(cell.X, last - cell.X);
            int depthY = Math.Min(cell.Y, last - cell.Y);
            int depthZ = Math.Min(cell.Z, last - cell.Z);
            return Math.Min(depthX, Math.Min(depthY, depthZ));
        }

        /// <summary>그 칸 주변의 겉면 기복(0 ~ <see cref="MaxRelief"/>). 깊이가 이 값보다 얕은 칸은 파여 있다.</summary>
        public int ReliefAt(Int3 cell)
        {
            // 노이즈 분포가 가운데로 몰리므로 가운데를 기준으로 늘려서 0~MaxRelief 가 고르게 나오게 한다.
            int stretched = ((Noise(SaltRelief, ReliefPeriod, cell) - NoiseHalf) * ReliefStretchTimes10 / 10) + ReliefCenter;
            stretched = Math.Max(0, Math.Min(NoiseMax, stretched));
            return stretched * (MaxRelief + 1) / (NoiseMax + 1);
        }

        /// <summary>원본 월드 칸이 고체인가. 월드 밖은 빈 공간이다.</summary>
        public bool IsSolid(Int3 cell)
        {
            if (!Contains(cell))
            {
                return false;
            }

            // 겉면 기복: 얕은 칸은 파여 있다(골짜기·평지).
            if (DepthOf(cell) < ReliefAt(cell))
            {
                return false;
            }

            return !IsCave(cell);
        }

        // 두 노이즈의 등고면이 겹치는 곳이 구불구불한 통로가 된다. 겉면 기복 밑까지 이어지는 곳이 입구다.
        private bool IsCave(Int3 cell)
        {
            int a = Noise(SaltCaveA, CavePeriodA, cell);
            int b = Noise(SaltCaveB, CavePeriodB, cell);
            return Math.Abs(a - NoiseHalf) < CaveHalfWidth && Math.Abs(b - NoiseHalf) < CaveHalfWidth;
        }

        // 3차원 값 노이즈. 정수 고정소수점만 써서 플랫폼과 상관없이 결과가 비트 단위로 같다. 값은 0 ~ NoiseMax.
        private int Noise(int salt, int period, Int3 cell)
        {
            int cellX = cell.X / period;
            int cellY = cell.Y / period;
            int cellZ = cell.Z / period;
            long cubed = (long)period * period * period;
            long smoothX = Smooth(cell.X - (cellX * period), period);
            long smoothY = Smooth(cell.Y - (cellY * period), period);
            long smoothZ = Smooth(cell.Z - (cellZ * period), period);

            long x00 = Lerp(Lattice(salt, cellX, cellY, cellZ), Lattice(salt, cellX + 1, cellY, cellZ), smoothX, cubed);
            long x10 = Lerp(Lattice(salt, cellX, cellY + 1, cellZ), Lattice(salt, cellX + 1, cellY + 1, cellZ), smoothX, cubed);
            long x01 = Lerp(Lattice(salt, cellX, cellY, cellZ + 1), Lattice(salt, cellX + 1, cellY, cellZ + 1), smoothX, cubed);
            long x11 = Lerp(Lattice(salt, cellX, cellY + 1, cellZ + 1), Lattice(salt, cellX + 1, cellY + 1, cellZ + 1), smoothX, cubed);
            long y0 = Lerp(x00, x10, smoothY, cubed);
            long y1 = Lerp(x01, x11, smoothY, cubed);
            return (int)Lerp(y0, y1, smoothZ, cubed);
        }

        // t(0 ~ period-1)에 대한 부드러운 보간 가중치 t²(3·period - 2t). 최댓값이 period³ 이다.
        private static long Smooth(int t, int period)
        {
            return (long)t * t * ((3L * period) - (2L * t));
        }

        private static long Lerp(long a, long b, long weight, long cubed)
        {
            return a + (((b - a) * weight) / cubed);
        }

        // 격자점 해시 → 0 ~ NoiseMax. 시드·소금·좌표만 입력이라 결정적이다.
        private int Lattice(int salt, int x, int y, int z)
        {
            unchecked
            {
                uint hash = (uint)_seed ^ ((uint)salt * 0x27D4EB2Fu);
                hash ^= (uint)x * 0x9E3779B1u;
                hash = ((hash << 13) | (hash >> 19)) * 0x85EBCA6Bu;
                hash ^= (uint)y * 0xC2B2AE35u;
                hash = ((hash << 15) | (hash >> 17)) * 0x165667B1u;
                hash ^= (uint)z * 0xD3A2646Cu;
                hash ^= hash >> 16;
                hash *= 0x85EBCA6Bu;
                hash ^= hash >> 13;
                return (int)(hash & NoiseMax);
            }
        }

        /// <summary>
        /// 현재 배치에서 월드 칸이 고체인가. 지형이 슬롯과 함께 움직이므로 원본 칸으로 바꿔서 읽는다.
        /// </summary>
        public bool IsSolidInWorld(CubePlacement placement, Int3 worldCell)
        {
            return IsSolid(SlotCellMapper.WorldCellToSourceCell(placement, worldCell, SlotSize));
        }
    }
}
