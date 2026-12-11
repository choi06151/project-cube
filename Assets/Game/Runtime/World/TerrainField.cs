using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 시드로 만든 큐브 월드의 원본 3D 지형(개요 층). 원본 월드 칸 좌표(각 축 0 ~ 3×슬롯 크기-1)를 주면 고체인지 답한다.
    /// 큐브는 속이 찬 덩어리이고, 바깥 6면에는 평지와 긴 능선·골짜기가 있으며(능선은 상자 겉 위로 솟는다), 안쪽에는 겉면까지 이어지는 동굴이 뚫려 있다.
    /// 슬롯 경계를 모르는 하나의 연속 함수라서 최초 배치에서는 슬롯 이음매에 인공 단차가 없다.
    /// </summary>
    public sealed partial class TerrainField
    {
        /// <summary>상자 겉의 여백(칸). 지면이 이보다 바깥(얕은 쪽)이면 산이다.</summary>
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        public const int MinRelief = 3;

        /// <summary>호수 수면의 기준 고도(평지 0 기준 -2칸 아래). PROVISIONAL(확정 아님).</summary>
        public const int LakeWaterElevation = -2;

        // PROVISIONAL(확정 아님): 몸체 모서리의 둥근 정도(슬롯 한 변에 대한 백분율). 디렉터 요청 2026-12-09(동물의 숲처럼 둥근 모서리, 약 20m).
        private const int EdgeRoundPercent = 15;

        // PROVISIONAL(확정 아님): 노이즈 격자 주기·동굴 굵기·지형 수치는 모두 시험용 임시값이다.
        private const int NoiseMax = 65535;
        private const int NoiseHalf = 32768;
        private const int ReliefCacheOffset = 10000;

        // 큰 형태: 노이즈의 가운데 등고선이 긴 능선이 되고, 그 한쪽 옆 등고선이 골짜기가 된다. 나머지는 평지다.
        private const int SaltRidge = 1;
        private const int SaltRidgeDetail = 7;
        private const int SaltMassif = 8;
        private const int SaltHill = 9;
        private const int RidgeHalfWidth = 4500;
        private const int ValleyOffset = 8500;
        private const int ValleyHalfWidth = 5500;

        // 아래는 슬롯 한 변에 대한 백분율이다.
        private const int RidgeHeightPercent = 30;
        private const int ValleyDepthPercent = 11;
        private const int HillPercent = 5;
        private const int CragPercent = 18;
        private const int TerracePercent = 9;
        private const int MaxRidgeRisePercent = 34;
        private const int RockRisePercent = 18;

        // 완만한 성격은 능선을 낮춰 한 칸씩 오르게 한다.
        private const double GentleRidgeScale = 0.4;

        // 험한 성격: 높이를 단으로 나눠 절벽을 만들고, 비탈 구역에서는 원래 경사를 남긴다.
        private const int SaltRugged = 10;
        private const int SaltRamp = 11;
        private const int SaltStyle = 12;
        private const int RampThreshold = 33000;
        private const int RampFade = 8000;

        // 슬롯 경계 양쪽으로 성격이 섞이는 폭(슬롯 변의 1/4).
        private const int BlendDivisor = 4;
        private const int BlendOne = 1024;

        /// <summary>동굴 위에 남기는 지붕 두께(칸). 입구 경사만 이 지붕을 뚫는다.</summary>
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        public const int CaveRoofCells = 2;

        private const int CaveRoof = CaveRoofCells;

        // 싸움터: 바깥 슬롯 면을 2×2 로 나눈 칸마다 가운데에 빈터를 둔다. 칸 안에서 끝나므로 슬롯 경계를 넘지 않는다.
        // PROVISIONAL(확정 아님): 아래는 칸 반 변에 대한 백분율과, 빈터가 평평하게 누르는 높낮이(슬롯 변 백분율)다.
        private const int ArenasPerSlot = 2;
        private const int ArenaFlatPercent = 38;
        private const int ArenaEdgePercent = 60;
        private const int ArenaSquashPercent = 3;

        // 에베레스트: 원본 바깥 슬롯 하나의 능선 위에 솟는 최고봉.
        // PROVISIONAL(확정 아님): 시험용 임시값이다.
        private const int SaltEverest = 6;
        private const int SaltPeakCrag = 5;
        private const int EverestHeightPercent = 70;
        private const int EverestRadiusPercent = 55;

        // 군계별 지형 생성용 소금·임시 수치(PROVISIONAL: 확정 아님).
        private const int SaltGrassPatch = 21;
        private const int SaltGrassMound = 22;
        private const int SaltForestStyle = 23;
        private const int SaltForestHillA = 24;
        private const int SaltForestHillB = 25;
        private const int SaltLakeCenter = 26;
        private const int SaltLakeWarpA = 27;
        private const int SaltLakeWarpB = 28;
        private const int SaltLakeBank = 29;
        private const int SaltDesertWind = 30;
        private const int SaltSnowDrift = 31;
        private const int SaltIcePlate = 32;
        private const int SaltCrystalVein = 33;
        private const int SaltMushroomShelf = 34;

        private readonly int _seed;
        private readonly int _featureScale;
        private readonly BiomeMap _biomes;
        private readonly Int3 _everestPeak;
        private readonly bool[] _rugged;
        private readonly int[] _faceRise = new int[6 * CubePlacement.AxisLength * CubePlacement.AxisLength];
        private readonly int _baseDepth;
        private readonly int _ridgePeriod;
        private readonly int _massifPeriod;
        private readonly int _hillPeriod;
        private readonly int _cragPeriod;
        private readonly int _rampPeriod;
        private readonly bool _everestReady;
        private CaveNetwork _caves;

        // 바깥 표면 점마다 계산한 지면 깊이(0 = 아직 계산 전).
        private readonly int[] _reliefCache;

        /// <param name="seed">월드 시드.</param>
        /// <param name="slotSize">슬롯 한 변의 칸 수. 1 이상.</param>
        public TerrainField(int seed, int slotSize)
            : this(seed, slotSize, null)
        {
        }

        /// <param name="seed">월드 시드.</param>
        /// <param name="slotSize">슬롯 한 변의 칸 수. 1 이상.</param>
        /// <param name="biomes">군계 배정. null 이면 군계 구분 없는 기본 지형을 생성한다.</param>
        public TerrainField(int seed, int slotSize, BiomeMap biomes)
        {
            if (slotSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotSize));
            }

            _seed = seed;
            _biomes = biomes;
            Seed = seed;
            SlotSize = slotSize;
            WorldSize = slotSize * CubePlacement.AxisLength;
            // 슬롯이 기준선(132)보다 넓어져도 언덕·능선·모서리 곡률의 실제 체감 크기는 기준선 스케일을 유지한다.
            _featureScale = Math.Min(slotSize, SlotScale.BaselineSlotCells);
            int valley = Math.Max(3, _featureScale * ValleyDepthPercent / 100);
            _baseDepth = MinRelief + valley + 1;
            MaxRelief = _baseDepth + valley;
            _ridgePeriod = Math.Max(24, _featureScale * 2);
            _massifPeriod = Math.Max(20, _featureScale * 5 / 4);
            _hillPeriod = Math.Max(11, _featureScale / 3);
            _cragPeriod = Math.Max(14, _featureScale * 35 / 100);
            _rampPeriod = Math.Max(12, _featureScale * 3 / 10);
            _reliefCache = new int[6 * WorldSize * WorldSize];
            _rugged = ChooseRuggedSlots();
            for (int i = 0; i < _faceRise.Length; i++)
            {
                _faceRise[i] = -1;
            }

            _everestPeak = ChooseEverestPeak();
            _everestReady = true;
        }

        /// <summary>군계 배정(null 이면 군계 미적용).</summary>
        public BiomeMap Biomes => _biomes;

        /// <summary>월드 시드.</summary>
        public int Seed { get; }

        /// <summary>슬롯 한 변의 칸 수.</summary>
        public int SlotSize { get; }

        /// <summary>월드 한 변의 칸 수(슬롯 3개).</summary>
        public int WorldSize { get; }

        /// <summary>겉면 기복 깊이의 최댓값(칸).</summary>
        public int MaxRelief { get; }

        /// <summary>원본 슬롯의 지형 성격. 지형이 슬롯과 함께 움직이므로 최초 위치로 묻는다.</summary>
        public SlotTerrainStyle StyleOfSlot(Int3 originalSlot)
        {
            return _rugged[CubePlacement.IdOf(originalSlot)] ? SlotTerrainStyle.Rugged : SlotTerrainStyle.Gentle;
        }

        /// <summary>월드 안의 칸인가.</summary>
        public bool Contains(Int3 cell)
        {
            return (uint)cell.X < WorldSize && (uint)cell.Y < WorldSize && (uint)cell.Z < WorldSize;
        }

        /// <summary>
        /// 모서리·꼭짓점이 둥글어지는 몸체 반지름(칸) = 최대 지면 깊이 + 보이는 반지름(슬롯 한 변의 <see cref="EdgeRoundPercent"/>%, 최소 1).
        /// 깊이 r 인 등고면의 반지름이 EdgeRadius - r 이라서, 지면이 깊어도 보이는 곡률이 남도록 깊이만큼 더한다.
        /// </summary>
        public int EdgeRadius => MaxRelief + Math.Max(1, _featureScale * EdgeRoundPercent / 100);

        /// <summary>
        /// 둥근 상자 바깥 표면까지의 깊이(칸). 가장 바깥 면 칸이 0이고, 면 가운데는 가장 가까운 면까지의 거리와 같다.
        /// 모서리·꼭짓점 쪽은 반지름 <see cref="EdgeRadius"/> 로 둥글어서 모서리 선 위의 칸은 음수(몸체 밖)다.
        /// </summary>
        public int DepthOf(Int3 cell)
        {
            // 좌표를 2배한 정수로 계산해 축을 바꾸거나 뒤집어도 결과가 정확히 같다.
            int last = WorldSize - 1;
            long inner2 = last - (2L * EdgeRadius);
            long qx = Math.Abs((2L * cell.X) - last) - inner2;
            long qy = Math.Abs((2L * cell.Y) - last) - inner2;
            long qz = Math.Abs((2L * cell.Z) - last) - inner2;
            long ox = Math.Max(qx, 0);
            long oy = Math.Max(qy, 0);
            long oz = Math.Max(qz, 0);
            long outside2 = (ox * ox) + (oy * oy) + (oz * oz);
            double sdf = outside2 > 0 ? Math.Sqrt(outside2) / 2.0 : Math.Max(qx, Math.Max(qy, qz)) / 2.0;
            return (int)Math.Round(EdgeRadius - sdf, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 그 칸 주변의 지면 깊이. 깊이(<see cref="DepthOf"/>)가 이 값보다 얕은 칸은 빈 공간이다.
        /// <see cref="MaxRelief"/>(골짜기 바닥) 이하이고, 상자 겉 위로 솟은 능선은 음수다.
        /// </summary>
        public int ReliefAt(Int3 cell)
        {
            // 상자 안은 큐브 중심에서 바깥 표면으로 비춘 점, 상자 밖은 가장 가까운 표면 점에서 읽는다.
            // 깊이 방향으로 값이 거의 같아 땅이 공중에 뜨지 않고, 면 모서리를 넘어도 값이 이어진다.
            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            int index = SurfaceIndex(point);
            if (index < 0 || !_everestReady)
            {
                return ComputeRelief(point);
            }

            if (_reliefCache[index] == 0)
            {
                _reliefCache[index] = ComputeRelief(point) + ReliefCacheOffset;
            }

            return _reliefCache[index] - ReliefCacheOffset;
        }

        /// <summary>평지를 0으로 본 지면 높이(칸). 능선은 양수, 골짜기는 음수다.</summary>
        public int ElevationAt(Int3 cell)
        {
            return _baseDepth - ReliefAt(cell);
        }

        /// <summary>지면이 상자 겉 위로 이 칸 수보다 높이 솟으면 풀 대신 바위다.</summary>
        public int RockRise => Math.Max(2, _featureScale * RockRisePercent / 100);

        private int ComputeRelief(Int3 point)
        {
            if (_biomes != null && WaterDepthAtSurface(point) > 0)
            {
                int waterSurface = _baseDepth - LakeWaterElevation;
                return _everestReady ? RaiseEverest(point, waterSurface) : waterSurface;
            }

            double elevation = ElevationOf(point);
            if (_biomes == null)
            {
                elevation = FlattenArena(point, elevation);
            }

            int surface = _baseDepth - (int)Math.Round(elevation);
            surface = Math.Max(-(_featureScale * MaxRidgeRisePercent / 100), Math.Min(MaxRelief, surface));
            return _everestReady ? RaiseEverest(point, surface) : surface;
        }

        /// <summary>
        /// 원본 칸이 속한 슬롯(큰 면에 노출된 작은 큐브 면)의 군계. 상자 안쪽 칸은 큐브 중심에서 바깥 표면으로 비춘 면의 슬롯을 따른다.
        /// 군계 미적용(<c>biomes == null</c>)이면 초원.
        /// </summary>
        public BiomeKind BiomeAt(Int3 cell)
        {
            return BiomeAt(cell, _biomes);
        }

        /// <summary><see cref="BiomeAt(Int3)"/> 와 같되 군계 배정을 직접 받는다.</summary>
        public BiomeKind BiomeAt(Int3 cell, BiomeMap biomes)
        {
            if (biomes == null)
            {
                return BiomeKind.Grass;
            }

            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            int face = SurfaceFaceOf(point);
            if (face < 0)
            {
                face = NearestFaceOf(point);
            }

            int cellId = CubePlacement.IdOf(new Int3(
                Math.Min(Coordinate(point, 0) / SlotSize, CubePlacement.AxisLength - 1),
                Math.Min(Coordinate(point, 1) / SlotSize, CubePlacement.AxisLength - 1),
                Math.Min(Coordinate(point, 2) / SlotSize, CubePlacement.AxisLength - 1)));
            return biomes.OfCellFace(cellId, face);
        }

        /// <summary>원본 칸의 호수 수심(0 = 마른 땅, 1~2 = 얕은 물가, 3+ = 깊은 수면). 군계 미적용 시 항상 0.</summary>
        public int WaterDepthAt(Int3 cell)
        {
            if (_biomes == null)
            {
                return 0;
            }

            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            return WaterDepthAtSurface(point);
        }

        /// <summary>원본 칸이 호수의 이어진 수면 위인가.</summary>
        public bool IsWaterAt(Int3 cell)
        {
            return WaterDepthAt(cell) > 0;
        }

        /// <summary>원본 칸이 호수 수면 바로 바깥의 물가(기슭) 띠인가.</summary>
        public bool IsShoreAt(Int3 cell)
        {
            if (_biomes == null)
            {
                return false;
            }

            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            double radial = LakeRadialNormalized(point, out bool isLakeSlot);
            return isLakeSlot && radial >= 1.0 && radial < 1.14;
        }

        private int WaterDepthAtSurface(Int3 point)
        {
            double radial = LakeRadialNormalized(point, out bool isLakeSlot);
            if (!isLakeSlot || radial >= 1.0)
            {
                return 0;
            }

            return 1 + (int)Math.Floor((1.0 - radial) * 6.0);
        }

        // 호수 슬롯 안에서 수면 분지까지의 정규화 거리(1 미만 = 수면, 1.0~1.14 = 물가 기슭, 그 밖 = 주변 지형).
        private double LakeRadialNormalized(Int3 point, out bool isLakeSlot)
        {
            isLakeSlot = false;
            if (_biomes == null)
            {
                return 2.0;
            }

            int sx = Math.Min(point.X / SlotSize, CubePlacement.AxisLength - 1);
            int sy = Math.Min(point.Y / SlotSize, CubePlacement.AxisLength - 1);
            int sz = Math.Min(point.Z / SlotSize, CubePlacement.AxisLength - 1);
            int slotId = CubePlacement.IdOf(new Int3(sx, sy, sz));
            int face = SurfaceFaceOf(point);
            if (face < 0 || slotId == CubePlacement.CoreSlotId || _biomes.OfCellFace(slotId, face) != BiomeKind.Lake)
            {
                return 2.0;
            }

            isLakeSlot = true;
            int along = face / 2;
            int uAxis = along == 0 ? 1 : along == 1 ? 2 : 0;
            int vAxis = along == 0 ? 2 : along == 1 ? 0 : 1;
            double localU = (Coordinate(point, uAxis) % SlotSize) / (double)SlotSize;
            double localV = (Coordinate(point, vAxis) % SlotSize) / (double)SlotSize;

            // 시드와 슬롯별로 호수 중심·크기·타원 비율을 다르게 정한다.
            double offsetU = (Lattice(SaltLakeCenter, slotId, face, 0) / (double)NoiseMax - 0.5) * 0.14;
            double offsetV = (Lattice(SaltLakeCenter, slotId, face, 1) / (double)NoiseMax - 0.5) * 0.14;
            double baseRadius = 0.45 + ((Lattice(SaltLakeCenter, slotId, face, 2) / (double)NoiseMax) * 0.05);
            double aspect = 0.78 + ((Lattice(SaltLakeCenter, slotId, face, 3) / (double)NoiseMax) * 0.44);

            double du = (localU - (0.5 + offsetU)) / (baseRadius * aspect);
            double dv = (localV - (0.5 + offsetV)) / (baseRadius / aspect);
            double dist = Math.Sqrt((du * du) + (dv * dv));

            // 2옥타브 노이즈로 만·곶이 있는 자연스러운 물가 윤곽을 만든다.
            int warpPeriodA = Math.Max(16, _featureScale * 2 / 3);
            int warpPeriodB = Math.Max(10, _featureScale / 3);
            double warp = (Signed(SaltLakeWarpA, warpPeriodA, point) * 0.26)
                + (Signed(SaltLakeWarpB, warpPeriodB, point) * 0.14);
            double radial = dist + warp;

            // 슬롯 가장자리(외곽 10%)에서는 수면이 경계를 끊지 않도록 안전하게 바깥으로 밀어낸다.
            double edgeDist = Math.Min(Math.Min(localU, 1.0 - localU), Math.Min(localV, 1.0 - localV));
            if (edgeDist < 0.07)
            {
                radial += (0.07 - edgeDist) * 10.0;
            }

            return radial;
        }

        private int SurfaceFaceOf(Int3 point)
        {
            for (int axis = 0; axis < 3; axis++)
            {
                int c = Coordinate(point, axis);
                if (c == 0)
                {
                    return axis * 2;
                }

                if (c == WorldSize - 1)
                {
                    return (axis * 2) + 1;
                }
            }

            return -1;
        }

        // 슬롯 경계를 모르는 큰 형태(능선·골짜기·언덕)에 슬롯의 성격(완만/험함)과 군계 특성을 입힌다.
        private double ElevationOf(Int3 point)
        {
            int field = ((Noise(SaltRidge, _ridgePeriod, point) * 2) + Noise(SaltRidgeDetail, _ridgePeriod / 2, point)) / 3;
            double ridge = Bump(field - NoiseHalf, RidgeHalfWidth);
            double valley = Bump(field - NoiseHalf - ValleyOffset, ValleyHalfWidth);

            // 능선을 따라 봉우리와 안부가 번갈아 나오게 높이를 바꾼다.
            double crest = _featureScale * RidgeHeightPercent / 100.0 * (0.75 + (0.6 * Signed(SaltMassif, _massifPeriod, point)));
            double depth = Math.Max(3, _featureScale * ValleyDepthPercent / 100);
            double hill = Signed(SaltHill, _hillPeriod, point) * _featureScale * HillPercent / 100.0;

            int weight = RuggedWeight(point);
            double rugged = (double)weight / BlendOne;

            if (_biomes == null)
            {
                double gentle = (ridge * crest * GentleRidgeScale) - (valley * depth * 0.9) + (hill * 0.5);
                if (weight == 0)
                {
                    return gentle;
                }

                double rough = (ridge * crest) - (valley * depth) + hill + (Signed(SaltRugged, _cragPeriod, point) * _featureScale * CragPercent / 100.0);
                return gentle + ((Terrace(rough, point) - gentle) * rugged);
            }

            return BlendedBiomeElevation(point, ridge * crest, valley * depth, hill, rugged);
        }

        // 군계는 슬롯(작은 큐브의 노출 면) 고유 값이라 점이 놓인 큰 면의 슬롯 군계를 읽는다.
        // 큰 면 모서리 가까이에서는 옆 큰 면 슬롯의 군계 고도와 섞어, 두 면의 군계가 달라도 모서리에 인공 단차가 없게 한다.
        private double BlendedBiomeElevation(Int3 point, double ridgeRise, double valleyDrop, double hill, double rugged)
        {
            int ownFace = SurfaceFaceOf(point);
            if (ownFace < 0)
            {
                ownFace = NearestFaceOf(point);
            }

            int band = Math.Max(1, _featureScale / BlendDivisor);
            double sum = 0.0;
            double weightSum = 0.0;
            for (int axis = 0; axis < 3; axis++)
            {
                int c = Coordinate(point, axis);
                int fromLow = c;
                int fromHigh = WorldSize - 1 - c;
                int face = (axis * 2) + (fromLow <= fromHigh ? 0 : 1);
                int distance = Math.Min(fromLow, fromHigh);
                double weight;
                if (face == ownFace)
                {
                    weight = 1.0;
                }
                else if (distance < band)
                {
                    weight = (band - distance) / (double)band;
                }
                else
                {
                    continue;
                }

                sum += weight * FaceBlendedElevation(point, face, ridgeRise, valleyDrop, hill, rugged);
                weightSum += weight;
            }

            return sum / weightSum;
        }

        private int NearestFaceOf(Int3 point)
        {
            int best = 0;
            int bestDistance = int.MaxValue;
            for (int axis = 0; axis < 3; axis++)
            {
                int c = Coordinate(point, axis);
                int low = c;
                int high = WorldSize - 1 - c;
                if (low < bestDistance)
                {
                    bestDistance = low;
                    best = axis * 2;
                }

                if (high < bestDistance)
                {
                    bestDistance = high;
                    best = (axis * 2) + 1;
                }
            }

            return best;
        }

        // 한 큰 면의 슬롯 군계로 본 고도. 슬롯 경계 띠에서는 이웃 슬롯과 부드럽게 섞어 최초 배치에 인공 단차가 없도록 한다.
        private double FaceBlendedElevation(Int3 point, int face, double ridgeRise, double valleyDrop, double hill, double rugged)
        {
            BlendAxis(point.X, out int x0, out int x1, out int wx);
            BlendAxis(point.Y, out int y0, out int y1, out int wy);
            BlendAxis(point.Z, out int z0, out int z1, out int wz);
            if (wx == 0 && wy == 0 && wz == 0)
            {
                return SlotBiomeElevation(point, face, x0, y0, z0, ridgeRise, valleyDrop, hill, rugged);
            }

            double tx = (double)wx / BlendOne;
            double ty = (double)wy / BlendOne;
            double tz = (double)wz / BlendOne;

            double c000 = SlotBiomeElevation(point, face, x0, y0, z0, ridgeRise, valleyDrop, hill, rugged);
            double c100 = x1 == x0 ? c000 : SlotBiomeElevation(point, face, x1, y0, z0, ridgeRise, valleyDrop, hill, rugged);
            double c010 = y1 == y0 ? c000 : SlotBiomeElevation(point, face, x0, y1, z0, ridgeRise, valleyDrop, hill, rugged);
            double c110 = (x1 == x0 && y1 == y0) ? c000 : SlotBiomeElevation(point, face, x1, y1, z0, ridgeRise, valleyDrop, hill, rugged);

            double near = LerpDouble(LerpDouble(c000, c100, tx), LerpDouble(c010, c110, tx), ty);
            if (z1 == z0)
            {
                return near;
            }

            double c001 = SlotBiomeElevation(point, face, x0, y0, z1, ridgeRise, valleyDrop, hill, rugged);
            double c101 = x1 == x0 ? c001 : SlotBiomeElevation(point, face, x1, y0, z1, ridgeRise, valleyDrop, hill, rugged);
            double c011 = y1 == y0 ? c001 : SlotBiomeElevation(point, face, x0, y1, z1, ridgeRise, valleyDrop, hill, rugged);
            double c111 = (x1 == x0 && y1 == y0) ? c001 : SlotBiomeElevation(point, face, x1, y1, z1, ridgeRise, valleyDrop, hill, rugged);
            double far = LerpDouble(LerpDouble(c001, c101, tx), LerpDouble(c011, c111, tx), ty);
            return LerpDouble(near, far, tz);
        }

        private double SlotBiomeElevation(Int3 point, int face, int sx, int sy, int sz, double ridgeRise, double valleyDrop, double hill, double rugged)
        {
            int cellId = CubePlacement.IdOf(new Int3(sx, sy, sz));
            int slotId = BiomeMap.SlotIdOfCellFace(cellId, face);
            BiomeKind biome = _biomes.OfFaceSlot(slotId);
            double slotSeedA = Lattice(SaltForestStyle, slotId, 0, 0) / (double)NoiseMax;
            double slotSeedB = Lattice(SaltForestStyle, slotId, 1, 0) / (double)NoiseMax;

            switch (biome)
            {
                case BiomeKind.Grass:
                {
                    // 초원·평야: 대체로 잔잔하고 긴 평탄 구간이 이어지며, 가끔 부드러운 낮은 언덕이 솟는다. PROVISIONAL.
                    int patchPeriod = Math.Max(28, _featureScale * 7 / 10);
                    int patch = Noise(SaltGrassPatch, patchPeriod, point);
                    double mound = 0.0;
                    if (patch > 39500)
                    {
                        double t = Math.Min(1.0, (patch - 39500) / 17000.0);
                        double smooth = t * t * (3.0 - (2.0 * t));
                        double shape = 0.72 + (0.28 * Signed(SaltGrassMound, Math.Max(18, _featureScale / 3), point));
                        mound = smooth * 5.2 * shape;
                    }

                    double gentleRidge = ridgeRise * 0.06;
                    // 수레길 띠는 둔덕을 눌러 평평하게 다진다. PROVISIONAL.
                    return (mound * (1.0 - CartPathWeight(point))) + gentleRidge;
                }

                case BiomeKind.Lake:
                {
                    // 호수: 이어진 수면과 알아보기 쉬운 물가. 시드에 따라 주변 기슭의 높낮이와 굴곡이 달라진다. PROVISIONAL.
                    double radial = LakeRadialNormalized(point, out bool isLake);
                    if (isLake && radial < 1.0)
                    {
                        return LakeWaterElevation;
                    }

                    double bankScale = 0.5 + (slotSeedA * 0.9);
                    double bankNoise = Signed(SaltLakeBank, Math.Max(16, _featureScale / 3), point);
                    double outside = Math.Max(0.0, radial - 1.0);
                    double shoreRise = Math.Min(1.0, outside / 0.35);
                    double smoothRise = shoreRise * shoreRise * (3.0 - (2.0 * shoreRise));
                    double baseBank = (LakeWaterElevation + 1.0) + (smoothRise * (2.5 + (bankScale * 3.0) + (bankNoise * 2.5)));
                    double extra = (ridgeRise * 0.20 * bankScale) - (valleyDrop * 0.10);
                    return rugged > 0.0 ? baseBank + ((Terrace(baseBank + extra, point) - baseBank) * rugged * 0.55) : baseBank + (extra * 0.5);
                }

                case BiomeKind.Forest:
                {
                    // 숲: 완만한 언덕이 자주 나타나며, 시드/슬롯에 따라 평탄한 숲과 기복이 큰 숲이 모두 나온다. PROVISIONAL.
                    double undulation = 0.42 + (slotSeedA * 0.88);
                    double rollA = Signed(SaltForestHillA, Math.Max(16, _featureScale / 3), point) * 5.6 * undulation;
                    double rollB = Signed(SaltForestHillB, Math.Max(12, _featureScale / 5), point) * 2.4 * undulation;
                    double gentle = (ridgeRise * 0.24 * undulation) - (valleyDrop * 0.25 * undulation) + rollA + rollB;
                    if (rugged <= 0.0)
                    {
                        return gentle;
                    }

                    double rough = gentle + (Signed(SaltRugged, _cragPeriod, point) * _featureScale * 0.06 * undulation);
                    return gentle + ((Terrace(rough, point) - gentle) * rugged * 0.45);
                }

                case BiomeKind.Snow:
                {
                    // 설원: 둥글게 쌓인 눈 언덕과 완만한 바람 주름(외관 도감 기반). PROVISIONAL.
                    double driftScale = 0.55 + (slotSeedA * 0.70);
                    double drift = Signed(SaltSnowDrift, Math.Max(22, _featureScale / 2), point) * 6.0 * driftScale;
                    double gentle = (ridgeRise * 0.36 * driftScale) - (valleyDrop * 0.30) + drift;
                    return rugged > 0.0 ? gentle + ((Terrace(gentle + (hill * 0.6), point) - gentle) * rugged * 0.5) : gentle;
                }

                case BiomeKind.Ice:
                {
                    // 빙판: 넓적한 얼음판들이 낮은 각도로 겹친 평탄한 단차(외관 도감 기반). PROVISIONAL.
                    double raw = (Signed(SaltIcePlate, Math.Max(26, _featureScale * 3 / 5), point) * 5.5) + (ridgeRise * 0.16);
                    double step = 3.0;
                    double level = Math.Floor(raw / step);
                    double frac = (raw / step) - level;
                    double edge = Math.Max(0.0, Math.Min(1.0, (frac - 0.72) / 0.28));
                    double shelf = (level + edge) * step;
                    return shelf + ((slotSeedB - 0.5) * 1.5) - IceGapElevationDrop(point, slotId, face);
                }

                case BiomeKind.Volcano:
                {
                    // 화산: 굵은 용암 주름, 깊은 홈과 각진 현무암 선반(외관 도감 기반). PROVISIONAL.
                    double intensity = 0.80 + (slotSeedA * 0.50);
                    double rough = (ridgeRise * 0.95 * intensity) - (valleyDrop * 1.05 * intensity)
                        + (hill * 1.1)
                        + (Signed(SaltRugged, _cragPeriod, point) * _featureScale * CragPercent / 100.0 * intensity);
                    return Terrace(rough, point) - (LavaGrooveWeight(point) * LavaGrooveDrop);
                }

                case BiomeKind.Desert:
                {
                    // 사막: 바람 방향을 따라 엇갈리는 긴 사구(외관 도감 기반). PROVISIONAL.
                    double angle = slotSeedA * Math.PI;
                    double cos = Math.Cos(angle);
                    double sin = Math.Sin(angle);
                    double along = (point.X * cos) + (point.Z * sin) + (point.Y * 0.35);
                    double period = 28.0 + (slotSeedB * 14.0);
                    double phase = (along / period) + (Signed(SaltDesertWind, Math.Max(24, _featureScale / 2), point) * 0.45);
                    double frac = phase - Math.Floor(phase);
                    // 긴 바람받이 면(0..0.72)과 짧은 미끄럼면(0.72..1.0)
                    double dune = frac < 0.72 ? frac / 0.72 : (1.0 - frac) / 0.28;
                    double height = (dune - 0.45) * (4.8 + (slotSeedB * 2.8));
                    return height + (ridgeRise * 0.20) - (valleyDrop * 0.15) + (DesertMesaWeight(point) * MesaRise);
                }

                case BiomeKind.Crystal:
                {
                    // 수정 지대: 넓은 돌바닥 사이로 광맥을 따라 솟는 뾰족한 결정 능선(외관 도감 기반). PROVISIONAL.
                    int vein = Noise(SaltCrystalVein, Math.Max(22, _featureScale * 2 / 5), point);
                    double spike = Bump(vein - NoiseHalf, 5200) * (7.5 + (slotSeedA * 5.0));
                    double floor = Signed(SaltHill, _hillPeriod, point) * 1.4;
                    return floor + spike + (ridgeRise * 0.25);
                }

                case BiomeKind.Mushroom:
                {
                    // 버섯 숲: 넓은 갓처럼 겹치는 완만한 단구 선반과 오목한 바닥(외관 도감 기반). PROVISIONAL.
                    double raw = (Signed(SaltMushroomShelf, Math.Max(24, _featureScale / 2), point) * 6.5) + (hill * 0.5) + (ridgeRise * 0.22);
                    double step = 3.5;
                    double level = Math.Floor(raw / step);
                    double frac = (raw / step) - level;
                    double ramp = Math.Max(0.0, Math.Min(1.0, (frac - 0.42) / 0.22));
                    return (level + ramp) * step;
                }

                default:
                    return (ridgeRise * GentleRidgeScale) - (valleyDrop * 0.9) + (hill * 0.5);
            }
        }

        private static double LerpDouble(double a, double b, double t)
        {
            return a + ((b - a) * t);
        }

        // 빈터 안에서는 가운데 높이와 비슷한 기복을 평평하게 누른다. 차이가 큰 능선·골짜기는 남는다.
        private double FlattenArena(Int3 point, double elevation)
        {
            double weight = ArenaWeight(point, out Int3 center);
            if (weight <= 0.0)
            {
                return elevation;
            }

            double floor = Math.Round(ElevationOf(center));
            double limit = _featureScale * ArenaSquashPercent / 100.0;
            double difference = elevation - floor;
            double size = Math.Abs(difference);
            double kept = Math.Max(0.0, size - limit);
            double flattened = floor + (Math.Sign(difference) * kept);
            return elevation + ((flattened - elevation) * weight);
        }

        // 표면 점이 속한 빈터의 가운데와 눌리는 정도(1 = 빈터 안, 0 = 밖).
        private double ArenaWeight(Int3 point, out Int3 center)
        {
            center = point;
            int cell = _featureScale / ArenasPerSlot;
            if (cell < 8)
            {
                return 0.0;
            }

            int face = -1;
            for (int axis = 0; axis < 3 && face < 0; axis++)
            {
                int c = Coordinate(point, axis);
                face = c == 0 ? axis * 2 : c == WorldSize - 1 ? (axis * 2) + 1 : -1;
            }

            if (face < 0)
            {
                return 0.0;
            }

            // FacePoint 의 (u, v) 는 면 축에 따라 순서가 다르다.
            int along = face / 2;
            int u = Coordinate(point, along == 0 ? 1 : along == 1 ? 2 : 0);
            int v = Coordinate(point, along == 0 ? 2 : along == 1 ? 0 : 1);
            int centerU = (Math.Min(u / cell, (WorldSize / cell) - 1) * cell) + (cell / 2);
            int centerV = (Math.Min(v / cell, (WorldSize / cell) - 1) * cell) + (cell / 2);
            center = FacePoint(face, centerU, centerV);

            double half = cell / 2.0;
            double distance = Math.Max(Math.Abs(u + 0.5 - centerU), Math.Abs(v + 0.5 - centerV));
            double flat = half * ArenaFlatPercent / 100.0;
            double edge = half * ArenaEdgePercent / 100.0;
            return Math.Max(0.0, Math.Min(1.0, (flat + edge - distance) / edge));
        }

        // 평평한 단과 그 사이의 좁은 오르막(절벽). 비탈 구역에서는 원래 경사를 남겨 길이 된다.
        private double Terrace(double elevation, Int3 point)
        {
            double step = Math.Max(3, _featureScale * TerracePercent / 100);
            double level = Math.Floor(elevation / step);
            double rise = Math.Max(0.0, Math.Min(1.0, ((elevation / step) - level - 0.38) / 0.24));
            double terraced = (level + rise) * step;
            double ramp = Math.Max(0, Math.Min(RampFade, Noise(SaltRamp, _rampPeriod, point) - RampThreshold)) / (double)RampFade;
            return terraced + ((elevation - terraced) * ramp);
        }

        private double Signed(int salt, int period, Int3 point)
        {
            return (Noise(salt, period, point) - NoiseHalf) / (double)NoiseHalf;
        }

        // 가운데에서 1, halfWidth 밖에서 0 인 부드러운 봉우리 모양.
        private static double Bump(int offset, int halfWidth)
        {
            double t = 1.0 - (Math.Abs(offset) / (double)halfWidth);
            return t <= 0.0 ? 0.0 : t * t * (3.0 - (2.0 * t));
        }

        private int RaiseEverest(Int3 point, int surface)
        {
            double radius = _featureScale * EverestRadiusPercent / 100.0;
            double dx = point.X - _everestPeak.X;
            double dy = point.Y - _everestPeak.Y;
            double dz = point.Z - _everestPeak.Z;
            double distance = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            if (distance >= radius)
            {
                return surface;
            }

            // 꼭대기에서 1, 가장자리에서 0. 능선 노이즈는 꼭대기에서 사라져 높이가 정확히 유지된다.
            double t = 1.0 - (distance / radius);
            double f = (t * Math.Sqrt(t)) + (0.3 * t * (1.0 - t) * Signed(SaltPeakCrag, Math.Max(4, _featureScale / 10), point));
            f = Math.Max(0.0, Math.Min(1.0, f));
            return surface + (int)Math.Round((-EverestHeight - surface) * f);
        }

        // 시드가 고른 바깥 슬롯 면의 가운데 부근에서 가장 높은 능선 점.
        private Int3 ChooseEverestPeak()
        {
            int bestScore = -1;
            int face = 0;
            int i = 0;
            int j = 0;
            for (int f = 0; f < 6; f++)
            {
                for (int a = 0; a < CubePlacement.AxisLength; a++)
                {
                    for (int b = 0; b < CubePlacement.AxisLength; b++)
                    {
                        // 호수 슬롯 한가운데에 봉우리를 세우면 수면이 솟으므로 후보에서 뺀다.
                        Int3 slotCenter = FacePoint(f, (a * SlotSize) + (SlotSize / 2), (b * SlotSize) + (SlotSize / 2));
                        if (BiomeAt(slotCenter) == BiomeKind.Lake)
                        {
                            continue;
                        }

                        int score = Lattice(SaltEverest, f, a, b);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            face = f;
                            i = a;
                            j = b;
                        }
                    }
                }
            }

            Int3 peak = default;
            double highest = double.MinValue;
            int step = Math.Max(1, SlotSize / 16);
            for (int u = (i * SlotSize) + (SlotSize / 4); u <= (i * SlotSize) + (SlotSize * 3 / 4); u += step)
            {
                for (int v = (j * SlotSize) + (SlotSize / 4); v <= (j * SlotSize) + (SlotSize * 3 / 4); v += step)
                {
                    Int3 point = FacePoint(face, u, v);
                    if (DepthOf(point) < 0)
                    {
                        continue;
                    }

                    double elevation = ElevationOf(point);
                    if (elevation > highest)
                    {
                        highest = elevation;
                        peak = point;
                    }
                }
            }

            return peak;
        }

        // 면 번호(축*2 + 방향)와 그 면의 좌표 (axis+1, axis+2 축)로 표면 칸을 만든다.
        private Int3 FacePoint(int face, int u, int v)
        {
            int axis = face / 2;
            int along = (face % 2) == 0 ? 0 : WorldSize - 1;
            return axis == 0 ? new Int3(along, u, v) : axis == 1 ? new Int3(v, along, u) : new Int3(u, v, along);
        }

        private Int3 ProjectToSurface(Int3 cell)
        {
            int last = WorldSize - 1;
            int x = (2 * cell.X) - last;
            int y = (2 * cell.Y) - last;
            int z = (2 * cell.Z) - last;
            int reach = Math.Max(Math.Abs(x), Math.Max(Math.Abs(y), Math.Abs(z)));
            if (reach == 0)
            {
                return cell;
            }

            return new Int3(
                (int)((((long)x * last / reach) + last) / 2),
                (int)((((long)y * last / reach) + last) / 2),
                (int)((((long)z * last / reach) + last) / 2));
        }

        private int SurfaceIndex(Int3 point)
        {
            for (int axis = 0; axis < 3; axis++)
            {
                int c = Coordinate(point, axis);
                if (c == 0 || c == WorldSize - 1)
                {
                    int face = (axis * 2) + (c == 0 ? 0 : 1);
                    return (((face * WorldSize) + Coordinate(point, (axis + 1) % 3)) * WorldSize) + Coordinate(point, (axis + 2) % 3);
                }
            }

            return -1;
        }

        // 험한 성격의 비중(0 ~ BlendOne). 슬롯 안쪽은 그 슬롯의 값이고 경계 띠에서만 이웃과 섞인다.
        private int RuggedWeight(Int3 point)
        {
            BlendAxis(point.X, out int x0, out int x1, out int wx);
            BlendAxis(point.Y, out int y0, out int y1, out int wy);
            BlendAxis(point.Z, out int z0, out int z1, out int wz);
            int near = Mix(Mix(Rugged(x0, y0, z0), Rugged(x1, y0, z0), wx), Mix(Rugged(x0, y1, z0), Rugged(x1, y1, z0), wx), wy);
            int far = Mix(Mix(Rugged(x0, y0, z1), Rugged(x1, y0, z1), wx), Mix(Rugged(x0, y1, z1), Rugged(x1, y1, z1), wx), wy);
            return Mix(near, far, wz);
        }

        private void BlendAxis(int coordinate, out int lower, out int upper, out int weight)
        {
            int band = Math.Max(1, _featureScale / BlendDivisor);
            for (int border = 1; border < CubePlacement.AxisLength; border++)
            {
                int offset = (2 * coordinate) + 1 - (2 * border * SlotSize);
                if (Math.Abs(offset) < 2 * band)
                {
                    long t = (long)(offset + (2 * band)) * BlendOne / (4 * band);
                    lower = border - 1;
                    upper = border;
                    weight = (int)(t * t * ((3 * BlendOne) - (2 * t)) / ((long)BlendOne * BlendOne));
                    return;
                }
            }

            lower = Math.Min(coordinate / SlotSize, CubePlacement.AxisLength - 1);
            upper = lower;
            weight = 0;
        }

        private static int Mix(int a, int b, int weight)
        {
            return a + ((b - a) * weight / BlendOne);
        }

        private int Rugged(int x, int y, int z)
        {
            // 코어 칸은 겉면이 없어서 성격이 쓰이지 않는다.
            return _rugged[CubePlacement.IdOf(new Int3(x, y, z))] ? BlendOne : 0;
        }

        // 바깥 슬롯 26개 중 절반을 험하게 고른다. 어느 면이든 한 가지 성격만 나오면 다시 고른다.
        private bool[] ChooseRuggedSlots()
        {
            for (int attempt = 0; ; attempt++)
            {
                var order = new int[CubePlacement.SlotCount - 1];
                var scores = new int[order.Length];
                int count = 0;
                for (int id = 0; id < CubePlacement.SlotCount; id++)
                {
                    if (!CubePlacement.IsCoreSlot(id))
                    {
                        order[count] = id;
                        scores[count] = (Lattice(SaltStyle, id, attempt, 0) << 5) | id;
                        count++;
                    }
                }

                Array.Sort(scores, order);
                var rugged = new bool[CubePlacement.SlotCount];
                for (int i = 0; i < order.Length / 2; i++)
                {
                    rugged[order[i]] = true;
                }

                if (EveryFaceIsMixed(rugged))
                {
                    return rugged;
                }
            }
        }

        private static bool EveryFaceIsMixed(bool[] rugged)
        {
            for (int axis = 0; axis < 3; axis++)
            {
                for (int side = 0; side < CubePlacement.AxisLength; side += CubePlacement.AxisLength - 1)
                {
                    int count = 0;
                    for (int id = 0; id < CubePlacement.SlotCount; id++)
                    {
                        count += Coordinate(CubePlacement.OriginalPositionOf(id), axis) == side && rugged[id] ? 1 : 0;
                    }

                    if (count == 0 || count == CubePlacement.AxisLength * CubePlacement.AxisLength)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>원본 칸이 고체인가. 상자 밖은 능선·산이 솟은 곳만 고체다.</summary>
        public bool IsSolid(Int3 cell)
        {
            int depth = DepthOf(cell);
            if (depth < -MaxProtrusion)
            {
                return false;
            }

            // 겉에서 충분히 깊으면 지면 모양의 영향이 없다: 동굴 망이 판 곳만 빈 곳이다.
            if (depth >= MaxRelief + CaveRoof)
            {
                return !Caves.IsOpen(cell);
            }

            int surface = ReliefAt(cell);
            if (depth < surface)
            {
                return false;
            }

            // 동굴은 상자 안에서만 판다(상자 밖으로 솟은 부분은 속이 차 있다). 산 밑에서는 상자 겉 아래 지붕을 남긴다.
            if (depth < 0 || (surface < 0 && depth < CaveRoof))
            {
                return true;
            }

            // 굴 망은 지붕을 남기고 깊은 곳에만 있고, 겉으로 나오는 건 입구 경사뿐이다.
            return !Caves.IsOpen(cell);
        }

        /// <summary>
        /// 지하 동굴 망(처음 부를 때 한 번 만든다). 항상 하나로 이어져 있고 막힌 주머니가 없다.
        /// </summary>
        public CaveNetwork Caves => _caves ??= new CaveNetwork(_seed, WorldSize, SlotSize, MaxRelief + CaveRoof, ReliefAt, DepthOf, WaterDepthAt);

        /// <summary>던전으로 쓸 지하 방 목록.</summary>
        public IReadOnlyList<CaveRoom> CaveRooms => Caves.Rooms;

        /// <summary>겉에서 굴로 들어가는 모든 입구의 끝 칸(개미굴 입구가 먼저, 자연 동굴 입구가 뒤. 면마다 여럿).</summary>
        public IReadOnlyList<Int3> CaveEntrances => Caves.Entrances;

        /// <summary>개미굴의 큰 입구만(순서가 <see cref="CaveRoom.ColonyId"/> 와 같다). 큐브 전체 화면은 이것만 표시한다.</summary>
        public IReadOnlyList<Int3> ColonyEntrances => Caves.ColonyEntrances;

        /// <summary>개미굴과 별개인 자연 동굴(작은 입구 + 얕은 동굴 층).</summary>
        public IReadOnlyList<NaturalCave> NaturalCaves => Caves.NaturalCaves;

        /// <summary>그 칸의 굴 종류(통로·방). 굴이 아니면 <see cref="CaveKind.None"/>.</summary>
        public CaveKind CaveKindAt(Int3 cell)
        {
            return Caves.KindAt(cell);
        }

        /// <summary>지면 깊이(상자 밖 칸도 읽는다). 이 값보다 얕은 칸은 공기, 같거나 깊으면 땅이다. 산 꼭대기는 음수.</summary>
        public int SurfaceDepthAt(Int3 cell)
        {
            return ReliefAt(cell);
        }

        /// <summary>상자 안의 칸이 산이 지면을 상자 여백까지 끌어올린 곳인가.</summary>
        public bool IsMountainCell(Int3 cell)
        {
            return Contains(cell) && DepthOf(cell) < MaxRelief + CaveRoof && ReliefAt(cell) < MinRelief;
        }

        /// <summary>한 슬롯의 최대 산 높이(에베레스트)가 상자 밖으로 솟는 칸 수.</summary>
        public int EverestHeight => Math.Max(2, _featureScale * EverestHeightPercent / 100);

        /// <summary>상자 밖으로 솟은 칸을 확인해야 하는 최대 거리(칸).</summary>
        public int MaxProtrusion => EverestHeight + 1;

        /// <summary>에베레스트 꼭대기 바로 아래의 원본 표면 칸.</summary>
        public Int3 EverestPeak => _everestPeak;

        /// <summary>
        /// 원본 슬롯의 바깥면 하나에서 지형이 상자 겉 위로 가장 높이 솟은 칸 수. 솟은 곳이 없거나 그 면이 바깥이 아니면 0.
        /// </summary>
        /// <param name="slotOrigin">원본 슬롯 위치(각 축 0 ~ 2).</param>
        /// <param name="normal">그 슬롯의 바깥면 법선(축 단위 벡터).</param>
        public int FaceMountainHeight(Int3 slotOrigin, Int3 normal)
        {
            int axis = normal.X != 0 ? 0 : normal.Y != 0 ? 1 : 2;
            int sign = axis == 0 ? normal.X : axis == 1 ? normal.Y : normal.Z;
            int side = sign > 0 ? 1 : 0;
            if (Coordinate(slotOrigin, axis) != (side == 1 ? CubePlacement.AxisLength - 1 : 0))
            {
                return 0;
            }

            int i = Coordinate(slotOrigin, (axis + 1) % 3);
            int j = Coordinate(slotOrigin, (axis + 2) % 3);
            int face = (axis * 2) + side;
            int index = (((face * CubePlacement.AxisLength) + i) * CubePlacement.AxisLength) + j;
            if (_faceRise[index] < 0)
            {
                int rise = 0;
                int step = Math.Max(1, SlotSize / SlotScale.BaselineSlotCells);
                int bestU = i * SlotSize;
                int bestV = j * SlotSize;
                for (int u = i * SlotSize; u < (i + 1) * SlotSize; u += step)
                {
                    for (int v = j * SlotSize; v < (j + 1) * SlotSize; v += step)
                    {
                        Int3 point = FacePoint(face, u, v);
                        if (DepthOf(point) == 0)
                        {
                            int candidate = -ReliefAt(point);
                            if (candidate > rise)
                            {
                                rise = candidate;
                                bestU = u;
                                bestV = v;
                            }
                        }
                    }
                }

                if (step > 1 && rise > 0)
                {
                    int minU = Math.Max(i * SlotSize, bestU - step);
                    int maxU = Math.Min(((i + 1) * SlotSize) - 1, bestU + step);
                    int minV = Math.Max(j * SlotSize, bestV - step);
                    int maxV = Math.Min(((j + 1) * SlotSize) - 1, bestV + step);
                    for (int u = minU; u <= maxU; u++)
                    {
                        for (int v = minV; v <= maxV; v++)
                        {
                            Int3 point = FacePoint(face, u, v);
                            if (DepthOf(point) == 0)
                            {
                                rise = Math.Max(rise, -ReliefAt(point));
                            }
                        }
                    }
                }

                _faceRise[index] = rise;
            }

            return _faceRise[index];
        }

        private static int Coordinate(Int3 cell, int axis)
        {
            return axis == 0 ? cell.X : axis == 1 ? cell.Y : cell.Z;
        }

        private Int3 ClampToWorld(Int3 cell)
        {
            int last = WorldSize - 1;
            return new Int3(Math.Max(0, Math.Min(last, cell.X)), Math.Max(0, Math.Min(last, cell.Y)), Math.Max(0, Math.Min(last, cell.Z)));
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

            // 상자 밖(산): 가장 가까운 상자 칸의 슬롯을 찾아, 바깥으로 벗어난 만큼을 그 슬롯의 원본 방향으로 되돌려 이어 읽는다.
            Int3 edge = ClampToWorld(worldCell);
            Int3 sourceEdge = SlotCellMapper.WorldCellToSourceCell(placement, edge, SlotSize);
            var slotPosition = new Int3(edge.X / SlotSize, edge.Y / SlotSize, edge.Z / SlotSize);
            SlotPose pose = placement.GetPose(placement.SlotIdAt(slotPosition));
            Int3 offset = pose.Orientation.Inverse().Apply(worldCell - edge);
            return IsSolid(sourceEdge + offset);
        }
    }
}
