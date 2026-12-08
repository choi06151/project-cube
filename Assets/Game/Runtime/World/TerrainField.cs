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
        public const int MinRelief = 3;

        /// <summary>겉면 기복 깊이의 최댓값(칸).</summary>
        public const int MaxRelief = 10;

        // PROVISIONAL(확정 아님): 노이즈 격자 주기·동굴 굵기·기복 늘림 배율은 모두 시험용 임시값이다.
        private const int NoiseMax = 65535;
        private const int NoiseHalf = 32768;
        // 한 칸당 기복 변화 상한 ≈ 1.5 × 65535 / 주기 × 배율 × (MaxRelief + 1) / 65536 이 1 미만이어야 이웃 사이 단차가 1을 넘지 않는다.
        private const int ReliefPeriod = 22;
        private const int ReliefStretchTimes10 = 17;

        // 기복 기준점(NoiseHalf 보다 낮으면 평지가 더 많다).
        private const int ReliefCenter = 32768;
        private const int CavePeriodA = 10;
        private const int CavePeriodB = 14;
        private const int CaveHalfWidth = 7000;
        private const int SaltRelief = 1;
        private const int SaltCaveA = 2;
        private const int SaltCaveB = 3;
        private const int SaltMouth = 4;

        // 동굴 위에 남기는 지붕 두께(칸)와, 그 지붕을 뚫어 입구를 내는 구역의 노이즈 조건.
        private const int CaveRoof = 2;
        private const int MouthPeriod = 12;
        private const int MouthThreshold = 41000;

        // 특수 지형 "산": 바깥 슬롯 면 4개 중 약 1개에 상자 밖으로 솟은 봉우리가 있고, 그중 하나가 에베레스트다.
        // 크기는 슬롯 한 변 대비 백분율이라 슬롯 크기를 바꿔도 비율이 같다.
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        private const int SaltMountain = 5;
        private const int SaltEverest = 6;
        private const int SaltRidge = 7;
        private const int SaltCrag = 8;
        private const int RidgePeriod = 9;
        private const int CragPeriod = 4;
        private const int MountainOneIn = 4;
        private const int NormalHeightPercent = 26;
        private const int NormalRadiusPercent = 38;
        private const int EverestHeightPercent = 70;
        private const int EverestRadiusPercent = 44;

        private readonly int _seed;
        private readonly int _everestFace;
        private readonly int _everestI;
        private readonly int _everestJ;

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

            int bestScore = -1;
            for (int face = 0; face < 6; face++)
            {
                for (int i = 0; i < CubePlacement.AxisLength; i++)
                {
                    for (int j = 0; j < CubePlacement.AxisLength; j++)
                    {
                        int score = Lattice(SaltEverest, face, i, j);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            _everestFace = face;
                            _everestI = i;
                            _everestJ = j;
                        }
                    }
                }
            }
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

        /// <summary>그 칸 주변의 지면 깊이(<see cref="MinRelief"/> ~ <see cref="MaxRelief"/>). 깊이가 이 값보다 얕은 칸은 빈 공간이다.</summary>
        public int ReliefAt(Int3 cell)
        {
            // 노이즈 분포가 가운데로 몰리므로 가운데를 기준으로 늘려서 봉우리와 골짜기가 고르게 나오게 한다.
            int stretched = ((Noise(SaltRelief, ReliefPeriod, cell) - NoiseHalf) * ReliefStretchTimes10 / 10) + ReliefCenter;
            stretched = Math.Max(0, Math.Min(NoiseMax, stretched));
            // 높이가 클수록(기복 깊이가 작을수록) 봉우리다. 상자 겉 MinRelief 칸은 항상 비어 있어 윤곽이 상자가 아니라 지형이 된다.
            int levels = MaxRelief - MinRelief + 1;
            return MinRelief + (int)((long)(NoiseMax - stretched) * levels / (NoiseMax + 1));
        }

        /// <summary>원본 월드 칸이 고체인가. 월드 밖은 빈 공간이다.</summary>
        public bool IsSolid(Int3 cell)
        {
            if (!Contains(cell))
            {
                return IsSolidOutside(cell);
            }

            int depth = DepthOf(cell);

            // 겉에서 충분히 깊으면 기복·산의 영향이 없다: 동굴이 아니면 고체다.
            if (depth >= MaxRelief + CaveRoof)
            {
                return !IsCave(cell);
            }

            // 겉면 기복: 얕은 칸은 파여 있다(골짜기·평지). 산 밑은 지면이 상자 겉(깊이 0)을 넘어 솟는다.
            int surface = SurfaceDepth(cell);
            if (depth < surface)
            {
                return false;
            }

            if (!IsCave(cell))
            {
                return true;
            }

            // 동굴은 지붕(CaveRoof 칸)을 남기고 겉면 밑에만 뚫는다. 지붕을 뚫는 건 입구 구역뿐이라
            // 겉에서는 군데군데 입구만 보이고, 속은 방과 통로로 이어진다. 산 밑에서는 상자 겉 아래부터 센다.
            return depth < Math.Max(surface, 0) + CaveRoof && !IsMouthZone(cell);
        }

        /// <summary>산을 반영한 지면 깊이(상자 밖 칸도 읽는다). 이 값보다 얕은 칸은 공기, 같거나 깊으면 땅이다. 산 꼭대기는 음수.</summary>
        public int SurfaceDepthAt(Int3 cell)
        {
            if (Contains(cell))
            {
                return SurfaceDepth(cell);
            }

            if (!TryOutsideFace(cell, out int axis, out int side, out _))
            {
                return ReliefAt(ClampToWorld(cell));
            }

            Int3 onFace = ClampToWorld(cell);
            return MountainSurface(axis, side, Coordinate(onFace, (axis + 1) % 3), Coordinate(onFace, (axis + 2) % 3), ReliefAt(onFace));
        }

        /// <summary>상자 안의 칸이 산이 지면을 끌어올린 곳(산 발치 포함)인가.</summary>
        public bool IsMountainCell(Int3 cell)
        {
            return Contains(cell) && DepthOf(cell) < MaxRelief + CaveRoof && SurfaceDepth(cell) != ReliefAt(cell);
        }

        /// <summary>한 슬롯의 최대 산 높이(에베레스트)가 상자 밖으로 솟는 칸 수.</summary>
        public int EverestHeight => Math.Max(2, SlotSize * EverestHeightPercent / 100);

        /// <summary>상자 밖으로 솟은 칸을 확인해야 하는 최대 거리(칸).</summary>
        public int MaxProtrusion => EverestHeight + 1;

        /// <summary>
        /// 원본 슬롯의 바깥면 하나에 붙은 산이 상자 겉 위로 솟는 높이(칸). 산이 없거나 그 면이 바깥이 아니면 0.
        /// </summary>
        /// <param name="slotOrigin">원본 슬롯 위치(각 축 0 ~ 2).</param>
        /// <param name="normal">그 슬롯의 바깥면 법선(축 단위 벡터).</param>
        public int FaceMountainHeight(Int3 slotOrigin, Int3 normal)
        {
            int axis = normal.X != 0 ? 0 : normal.Y != 0 ? 1 : 2;
            int sign = axis == 0 ? normal.X : axis == 1 ? normal.Y : normal.Z;
            int side = sign > 0 ? 1 : 0;
            int onAxis = Coordinate(slotOrigin, axis);
            if (onAxis != (side == 1 ? CubePlacement.AxisLength - 1 : 0))
            {
                return 0;
            }

            return PatchHeight((axis * 2) + side, Coordinate(slotOrigin, (axis + 1) % 3), Coordinate(slotOrigin, (axis + 2) % 3));
        }

        private static int Coordinate(Int3 cell, int axis)
        {
            return axis == 0 ? cell.X : axis == 1 ? cell.Y : cell.Z;
        }

        private int PatchHeight(int face, int i, int j)
        {
            if (face == _everestFace && i == _everestI && j == _everestJ)
            {
                return EverestHeight;
            }

            return Lattice(SaltMountain, face, i, j) % MountainOneIn == 0 ? Math.Max(1, SlotSize * NormalHeightPercent / 100) : 0;
        }

        // 바깥면 칸이 속한 면(가장 가까운 면)과 그 면 위의 좌표 (u, v) = (axis+1, axis+2) 축 성분.
        private void FaceOf(Int3 cell, out int axis, out int side, out int u, out int v)
        {
            int last = WorldSize - 1;
            axis = 0;
            side = 0;
            int best = int.MaxValue;
            for (int a = 0; a < 3; a++)
            {
                int c = Coordinate(cell, a);
                int near = Math.Min(c, last - c);
                if (near < best)
                {
                    best = near;
                    axis = a;
                    side = c <= last - c ? 0 : 1;
                }
            }

            u = Coordinate(cell, (axis + 1) % 3);
            v = Coordinate(cell, (axis + 2) % 3);
        }

        // 산을 반영한 지면 깊이. 산이 없으면 기복(ReliefAt) 그대로, 산 한가운데는 -높이(상자 겉 위)까지 솟는다.
        private int SurfaceDepth(Int3 cell)
        {
            FaceOf(cell, out int axis, out int side, out int u, out int v);
            return MountainSurface(axis, side, u, v, ReliefAt(cell));
        }

        private int MountainSurface(int axis, int side, int u, int v, int relief)
        {
            int slot = SlotSize;
            int i = Math.Min(u / slot, CubePlacement.AxisLength - 1);
            int j = Math.Min(v / slot, CubePlacement.AxisLength - 1);
            int face = (axis * 2) + side;
            int height = PatchHeight(face, i, j);
            if (height == 0)
            {
                return relief;
            }

            bool everest = face == _everestFace && i == _everestI && j == _everestJ;
            double radius = slot * (everest ? EverestRadiusPercent : NormalRadiusPercent) / 100.0;
            double du = u - ((i * slot) + (slot / 2));
            double dv = v - ((j * slot) + (slot / 2));
            double distance = Math.Sqrt((du * du) + (dv * dv));
            if (distance >= radius)
            {
                return relief;
            }

            // 가운데에서 1, 가장자리에서 0. 봉우리 쪽이 가파르고 발치는 완만한 산 모양에 능선 노이즈를 얹는다(꼭대기에서는 0).
            double t = 1.0 - (distance / radius);
            double ridge = (Noise(SaltRidge, RidgePeriod, new Int3(u, v, face)) - NoiseHalf) / (double)NoiseHalf;
            double crag = (Noise(SaltCrag, CragPeriod, new Int3(u, v, face)) - NoiseHalf) / (double)NoiseHalf;
            ridge = (ridge + (0.6 * crag)) / 1.6;
            double f = (t * Math.Sqrt(t)) + (0.3 * t * (1.0 - t) * ridge);
            f = Math.Max(0.0, Math.Min(1.0, f));
            return relief - (int)Math.Round(f * (relief + height));
        }

        // 상자 밖 칸: 바깥면 하나에서만 벗어난 칸 중 산이 솟은 곳만 고체다.
        private bool IsSolidOutside(Int3 cell)
        {
            if (!TryOutsideFace(cell, out int axis, out int side, out int distance))
            {
                return false;
            }

            Int3 onFace = ClampToWorld(cell);
            int u = Coordinate(onFace, (axis + 1) % 3);
            int v = Coordinate(onFace, (axis + 2) % 3);
            int surface = MountainSurface(axis, side, u, v, ReliefAt(onFace));
            return -distance >= surface;
        }

        // 상자 밖으로 정확히 한 축만 벗어난 칸인가. distance 는 상자 겉(가장 바깥 칸)에서 바깥으로 떨어진 칸 수(1~).
        private bool TryOutsideFace(Int3 cell, out int axis, out int side, out int distance)
        {
            axis = 0;
            side = 0;
            distance = 0;
            int outside = 0;
            for (int a = 0; a < 3; a++)
            {
                int c = Coordinate(cell, a);
                if (c < 0)
                {
                    axis = a;
                    side = 0;
                    distance = -c;
                    outside++;
                }
                else if (c >= WorldSize)
                {
                    axis = a;
                    side = 1;
                    distance = c - (WorldSize - 1);
                    outside++;
                }
            }

            return outside == 1;
        }

        private Int3 ClampToWorld(Int3 cell)
        {
            int last = WorldSize - 1;
            return new Int3(Math.Max(0, Math.Min(last, cell.X)), Math.Max(0, Math.Min(last, cell.Y)), Math.Max(0, Math.Min(last, cell.Z)));
        }

        private bool IsMouthZone(Int3 cell)
        {
            return Noise(SaltMouth, MouthPeriod, cell) > MouthThreshold;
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
        /// 동굴을 무시한 지면(겉면 기복만)에서 월드 칸이 땅인가. faceDepth 는 그 바깥면에서 잰 깊이(모서리 칸도 면 기준으로 읽어 열 사이 단차를 막는다). 확대 화면의 지면 높이는 동굴 입구 구덩이가 아니라 이것을 읽는다.
        /// </summary>
        public bool IsGroundInWorld(CubePlacement placement, Int3 worldCell, int faceDepth)
        {
            Int3 source = SlotCellMapper.WorldCellToSourceCell(placement, worldCell, SlotSize);
            return Contains(source) && faceDepth >= ReliefAt(source);
        }

        /// <summary>
        /// 현재 배치에서 월드 칸이 고체인가. 지형이 슬롯과 함께 움직이므로 원본 칸으로 바꿔서 읽는다.
        /// </summary>
        public bool IsSolidInWorld(CubePlacement placement, Int3 worldCell)
        {
            if (Contains(worldCell))
            {
                return IsSolid(SlotCellMapper.WorldCellToSourceCell(placement, worldCell, SlotSize));
            }

            // 상자 밖(산): 가장 가까운 바깥 칸의 슬롯을 찾아, 월드의 바깥 방향을 그 슬롯의 원본 방향으로 되돌려 원본 칸에서 이어 읽는다.
            if (!TryOutsideFace(worldCell, out int axis, out int side, out int distance))
            {
                return false;
            }

            Int3 edge = ClampToWorld(worldCell);
            Int3 sourceEdge = SlotCellMapper.WorldCellToSourceCell(placement, edge, SlotSize);
            var slotPosition = new Int3(edge.X / SlotSize, edge.Y / SlotSize, edge.Z / SlotSize);
            SlotPose pose = placement.GetPose(placement.SlotIdAt(slotPosition));
            int sign = side == 1 ? 1 : -1;
            Int3 outward = axis == 0 ? new Int3(sign, 0, 0) : axis == 1 ? new Int3(0, sign, 0) : new Int3(0, 0, sign);
            Int3 sourceOutward = pose.Orientation.Inverse().Apply(outward);
            return IsSolid(new Int3(
                sourceEdge.X + (sourceOutward.X * distance),
                sourceEdge.Y + (sourceOutward.Y * distance),
                sourceEdge.Z + (sourceOutward.Z * distance)));
        }
    }
}
