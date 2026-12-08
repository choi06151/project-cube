using System;

namespace CUBE.World
{
    /// <summary>
    /// 시드로 만든 큐브 월드의 원본 3D 지형(개요 층). 원본 월드 칸 좌표(각 축 0 ~ 3×슬롯 크기-1)를 주면 고체인지 답한다.
    /// 큐브는 속이 찬 덩어리이고, 바깥 6면은 낮은 땅 위에 언덕과 산이 오르내리는 겉면 기복이 있으며(산 정상은 큐브 원래 겉면 높이까지 솟고
    /// 나머지는 깊이 파여 있다), 안쪽에는 겉면까지 이어지는 동굴이 뚫려 있다.
    /// 슬롯 경계를 모르는 하나의 연속 함수라서 최초 배치에서는 슬롯 이음매에 인공 단차가 없다.
    /// </summary>
    public sealed class TerrainField
    {
        /// <summary>겉면 기복 깊이의 최댓값(칸). 겉에서 이만큼까지 파여 있을 수 있다.</summary>
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        public const int MaxRelief = 8;

        // PROVISIONAL(확정 아님): 노이즈 격자 주기·동굴 굵기·산 높이·기울기 배율은 모두 시험용 임시값이다.
        private const int NoiseMax = 65535;
        private const int NoiseHalf = 32768;
        private const int NoiseScale = 65536;

        // 기복(겉면이 파인 깊이) = 낮은 땅 기준 깊이 + 작은 언덕 - 산이 끌어올린 높이.
        // 0 이하면 큐브 원래 겉면 높이 이상으로 솟은 봉우리이고, 음수의 크기가 겉면 위로 솟은 칸 수다(큐브 밖으로 튀어나온다).
        // 한 칸당 기복 변화 상한 = 1.5 × 언덕높이 / 언덕주기 + (1.5 / 산주기) × 산배율 × 산높이 이 1 미만이어야
        // 이웃 사이 기복 차가 1을 넘지 않는다(현재 값: 0.25 + 0.70 = 0.95).
        private const int LowlandReliefLevels = 6;
        private const int HillPeriod = 12;
        private const int HillLevels = 2;
        private const int MountainPeriod = 48;
        private const int MountainLevels = 14;

        // 산 노이즈가 이 값을 넘는 곳부터 땅이 올라가고, 배율(÷10)만큼 가파르게 오른다.
        private const int MountainCenter = 24000;
        private const int MountainGainTimes10 = 16;
        private const int CavePeriodA = 10;
        private const int CavePeriodB = 14;
        private const int CaveHalfWidth = 7000;
        private const int SaltRelief = 1;
        private const int SaltCaveA = 2;
        private const int SaltCaveB = 3;
        private const int SaltMountain = 4;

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
            int depth = Math.Max(0, Math.Min(((MaxRelief + 1) * NoiseScale) - 1, RawDepth(cell)));
            return depth / NoiseScale;
        }

        // 단위는 "깊이 한 칸 = NoiseScale". 낮은 땅 위에 언덕을 더하고, 산 노이즈가 높은 곳은 그만큼 덜 파이게 한다. 음수면 봉우리다.
        private int RawDepth(Int3 cell)
        {
            int hill = Noise(SaltRelief, HillPeriod, cell) * HillLevels;
            int mountain = Noise(SaltMountain, MountainPeriod, cell);
            int liftFraction = Math.Max(0, Math.Min(NoiseMax, (mountain - MountainCenter) * MountainGainTimes10 / 10));
            return (LowlandReliefLevels * NoiseScale) + hill - (liftFraction * MountainLevels);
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

            // 봉우리 발치는 동굴이 뚫려도 막아 둔다(공중에 뜬 봉우리를 막는다).
            return !IsCave(cell) || IsPeakFoot(cell);
        }

        /// <summary>큐브 겉면 위로 솟을 수 있는 봉우리 높이의 최댓값(칸).</summary>
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        public const int MaxProtrusion = 8;

        /// <summary>
        /// 겉면 칸(깊이 0) 위로 솟은 봉우리 높이(칸). 솟지 않으면 0. 큐브 모서리에서 멀어질수록만 솟을 수 있어서(모서리에서 0)
        /// 봉우리는 항상 한 면 위에만 있고, 이웃 열과의 높이 차는 1 이하다.
        /// </summary>
        /// <param name="surfaceCell">큐브 안의 가장 바깥 칸.</param>
        /// <param name="outward">그 면의 바깥 법선(축 단위 벡터).</param>
        public int ProtrusionAt(Int3 surfaceCell, Int3 outward)
        {
            int raw = RawDepth(surfaceCell);
            if (raw >= 0)
            {
                return 0;
            }

            int height = (-raw + NoiseScale - 1) / NoiseScale;
            int last = WorldSize - 1;
            int edge = int.MaxValue;
            if (outward.X == 0)
            {
                edge = Math.Min(edge, Math.Min(surfaceCell.X, last - surfaceCell.X));
            }

            if (outward.Y == 0)
            {
                edge = Math.Min(edge, Math.Min(surfaceCell.Y, last - surfaceCell.Y));
            }

            if (outward.Z == 0)
            {
                edge = Math.Min(edge, Math.Min(surfaceCell.Z, last - surfaceCell.Z));
            }

            return Math.Min(height, Math.Min(MaxProtrusion, edge));
        }

        /// <summary>
        /// 큐브 밖(정확히 한 축만 바깥, <see cref="MaxProtrusion"/> 이내)까지 포함해 원본 칸이 고체인가. 큐브 밖의 고체는 봉우리뿐이다.
        /// </summary>
        public bool IsSolidExtended(Int3 sourceCell)
        {
            if (Contains(sourceCell))
            {
                return IsSolid(sourceCell);
            }

            int last = WorldSize - 1;
            int outAxes = 0;
            int beyond = 0;
            int outwardX = 0;
            int outwardY = 0;
            int outwardZ = 0;
            CheckAxis(sourceCell.X, last, ref outAxes, ref beyond, ref outwardX);
            CheckAxis(sourceCell.Y, last, ref outAxes, ref beyond, ref outwardY);
            CheckAxis(sourceCell.Z, last, ref outAxes, ref beyond, ref outwardZ);
            if (outAxes != 1 || beyond > MaxProtrusion)
            {
                return false;
            }

            var surface = new Int3(Math.Max(0, Math.Min(last, sourceCell.X)), Math.Max(0, Math.Min(last, sourceCell.Y)), Math.Max(0, Math.Min(last, sourceCell.Z)));
            return beyond <= ProtrusionAt(surface, new Int3(outwardX, outwardY, outwardZ));
        }

        /// <summary>
        /// 현재 배치에서 큐브 밖까지 포함해 월드 칸이 고체인가. 봉우리는 자기 슬롯과 함께 움직이고,
        /// 층을 돌려도 큐브 윤곽이 그대로라 어느 배치에서도 큐브 바깥쪽으로 향한다.
        /// </summary>
        public bool IsSolidInWorldExtended(CubePlacement placement, Int3 worldCell)
        {
            if (Contains(worldCell))
            {
                return IsSolidInWorld(placement, worldCell);
            }

            return IsSolidExtended(SlotCellMapper.WorldCellToSourceCellExtended(placement, worldCell, SlotSize));
        }

        private static void CheckAxis(int value, int last, ref int outAxes, ref int beyond, ref int outward)
        {
            if (value < 0)
            {
                outAxes++;
                beyond = -value;
                outward = -1;
            }
            else if (value > last)
            {
                outAxes++;
                beyond = value - last;
                outward = 1;
            }
        }

        // 가장 바깥 칸이면서 그 면 위로 봉우리가 솟은 칸.
        private bool IsPeakFoot(Int3 cell)
        {
            int last = WorldSize - 1;
            if (cell.X == 0 || cell.X == last)
            {
                return ProtrusionAt(cell, new Int3(cell.X == 0 ? -1 : 1, 0, 0)) > 0;
            }

            if (cell.Y == 0 || cell.Y == last)
            {
                return ProtrusionAt(cell, new Int3(0, cell.Y == 0 ? -1 : 1, 0)) > 0;
            }

            if (cell.Z == 0 || cell.Z == last)
            {
                return ProtrusionAt(cell, new Int3(0, 0, cell.Z == 0 ? -1 : 1)) > 0;
            }

            return false;
        }

        /// <summary>
        /// 현재 배치에서 월드 칸 주변의 겉면 기복. 지형이 슬롯과 함께 움직이므로 원본 칸으로 바꿔서 읽는다.
        /// 확대 화면의 지면 높이는 이 값 하나로 정한다(이웃 칸 기복 차가 1 이하라 면 가장자리·동굴 입구에서도 절벽이 생기지 않는다).
        /// </summary>
        public int ReliefAtInWorld(CubePlacement placement, Int3 worldCell)
        {
            return ReliefAt(SlotCellMapper.WorldCellToSourceCell(placement, worldCell, SlotSize));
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
