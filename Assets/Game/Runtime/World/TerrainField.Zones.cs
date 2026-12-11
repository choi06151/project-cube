using System;

namespace CUBE.World
{
    /// <summary>군계별 지표 특수 구역 판정. 구역은 시드·좌표만으로 결정되고, 일부는 고도도 바꾼다(수레길 평탄화, 물틈·용암 홈 파임, 사암 기둥 솟음).</summary>
    public sealed partial class TerrainField
    {
        // PROVISIONAL(확정 아님): 구역용 소금·주기·폭은 모두 시험용 임시값이다.
        private const int SaltCartPath = 41;
        private const int SaltForestGrove = 42;
        private const int SaltSnowPath = 43;
        private const int SaltIceGapU = 44;
        private const int SaltIceGapV = 45;
        private const int SaltLavaGroove = 46;
        private const int SaltDesertMesa = 47;
        private const int SaltTallGrass = 48;

        private const int IceGapPeriodU = 44;
        private const int IceGapPeriodV = 56;
        private const int IceGapWidth = 3;
        private const int IceRimWidth = 2;
        private const double IceGapDrop = 3.5;
        private const double LavaGrooveDrop = 4.0;
        private const double MesaRise = 6.5;
        // 사암 메사 기슭을 가파르게 만든다(퍼진 언덕이 아니라 각진 기둥). 노이즈 임계 위로 짧은 구간에서 0 → 1. PROVISIONAL(확정 아님).
        private const double MesaNoiseStart = 46000.0;
        private const double MesaNoiseRamp = 600.0;
        private const double CartPathWeightOnZone = 0.5;
        private const double TallGrassWeightOnPatch = 0.5;

        // 호수 징검길: 깊은 물을 가로지르는 폭 CausewayWidth 의 여울 띠. 면 좌표 u·v 가 주기마다 나타나되 곧은 선이 아니라
        // 두 주기의 사인 곡선으로 굽이친다(자로 그은 직선 금지). 띠 안에서 징검돌과 얕은 물이 번갈아 나온다. PROVISIONAL(확정 아님).
        private const int CausewayPeriod = 72;
        private const int CausewayWidth = 4;
        private const double CausewayWobbleA = 5.0;
        private const double CausewayWobbleLengthA = 46.0;
        private const double CausewayWobbleB = 2.0;
        private const double CausewayWobbleLengthB = 17.0;
        private const int CausewayStonePeriod = 7;
        private const int CausewayStoneLength = 5;

        /// <summary>
        /// 원본 칸이 속한 군계의 지표 특수 구역. 상자 안쪽 칸은 큐브 중심에서 바깥 표면으로 비춘 점을 따른다.
        /// 군계 미적용(<c>biomes == null</c>)이면 <see cref="SurfaceZone.Plain"/>.
        /// </summary>
        public SurfaceZone ZoneAt(Int3 cell)
        {
            if (_biomes == null)
            {
                return SurfaceZone.Plain;
            }

            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            int face = SurfaceFaceOf(point);
            if (face < 0)
            {
                face = NearestFaceOf(point);
            }

            BiomeKind biome = BiomeAt(cell);
            switch (biome)
            {
                case BiomeKind.Grass:
                    return CartPathWeight(point) > CartPathWeightOnZone ? SurfaceZone.CartPath : SurfaceZone.Plain;

                case BiomeKind.Forest:
                    return Noise(SaltForestGrove, Math.Max(20, _featureScale / 4), point) < 26000 ? SurfaceZone.Clearing : SurfaceZone.Grove;

                case BiomeKind.Snow:
                    return Bump(Noise(SaltSnowPath, Math.Max(24, _featureScale * 3 / 5), point) - NoiseHalf, 5200) > 0.5 ? SurfaceZone.PackedSnow : SurfaceZone.DeepSnow;

                case BiomeKind.Ice:
                    return IceGapState(point, SlotIdOf(point, face), face) switch
                    {
                        1 => SurfaceZone.Crevasse,
                        2 => SurfaceZone.FrostRim,
                        _ => SurfaceZone.SmoothIce,
                    };

                case BiomeKind.Volcano:
                    return LavaGrooveWeight(point) > 0.5 ? SurfaceZone.LavaGroove : SurfaceZone.Basalt;

                case BiomeKind.Lake:
                {
                    int depth = WaterDepthAtSurface(point);
                    if (depth > 2 && IsCauseway(point, face))
                    {
                        return SurfaceZone.ShallowWater;
                    }

                    return depth <= 0 ? SurfaceZone.Shore : depth <= 2 ? SurfaceZone.ShallowWater : SurfaceZone.DeepWater;
                }

                case BiomeKind.Desert:
                    return DesertMesaWeight(point) > 0.15 ? SurfaceZone.Sandstone : DesertDuneFraction(point, SlotIdOf(point, face)) >= 0.72 ? SurfaceZone.DuneSlip : SurfaceZone.DuneWindward;

                case BiomeKind.Crystal:
                    return Bump(Noise(SaltCrystalVein, Math.Max(22, _featureScale * 2 / 5), point) - NoiseHalf, 5200) > 0.4 ? SurfaceZone.CrystalVein : SurfaceZone.HostRock;

                case BiomeKind.Mushroom:
                {
                    double raw = Signed(SaltMushroomShelf, Math.Max(24, _featureScale / 2), point) * 6.5;
                    double frac = (raw / 3.5) - Math.Floor(raw / 3.5);
                    return raw > 0.0 && frac < 0.42 ? SurfaceZone.CapShelf : SurfaceZone.MyceliumFloor;
                }

                default:
                    return SurfaceZone.Plain;
            }
        }

        /// <summary>
        /// 초원 일반 바닥(<see cref="SurfaceZone.Plain"/>) 중 키 큰 풀 군락 패치 안인가. 수레길·다른 군계는 항상 false.
        /// 소형 적 은신(<see cref="GroundEffects.Evaluate"/> 의 <c>inTallGrass</c>)이 이 값을 읽는다.
        /// </summary>
        public bool IsTallGrassAt(Int3 cell)
        {
            if (_biomes == null || BiomeAt(cell) != BiomeKind.Grass || ZoneAt(cell) != SurfaceZone.Plain)
            {
                return false;
            }

            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            return TallGrassWeight(point) > TallGrassWeightOnPatch;
        }

        private double TallGrassWeight(Int3 point)
        {
            return Bump(Noise(SaltTallGrass, Math.Max(16, _featureScale / 5), point) - NoiseHalf, 9000);
        }

        /// <summary>원본 칸이 호수 깊은 물을 가로지르는 징검길(여울 띠)에 속하는가. 호수가 아니거나 깊은 물이 아니면 false.</summary>
        public bool IsCausewayAt(Int3 cell)
        {
            return CausewayState(cell) != 0;
        }

        /// <summary>징검길 안에서 징검돌이 놓인 칸인가(나머지는 얕은 여울). 뷰가 돌과 물색을 가르는 데 쓴다.</summary>
        public bool IsCausewayStoneAt(Int3 cell)
        {
            return CausewayState(cell) == 2;
        }

        // 0 = 징검길 아님, 1 = 얕은 여울, 2 = 징검돌.
        private int CausewayState(Int3 cell)
        {
            if (_biomes == null || BiomeAt(cell) != BiomeKind.Lake)
            {
                return 0;
            }

            Int3 point = Contains(cell) ? ProjectToSurface(cell) : ClampToWorld(cell);
            if (WaterDepthAtSurface(point) <= 2)
            {
                return 0;
            }

            int face = SurfaceFaceOf(point);
            if (face < 0)
            {
                face = NearestFaceOf(point);
            }

            return CausewayStateOn(point, face);
        }

        private static bool IsCauseway(Int3 point, int face)
        {
            return CausewayStateOn(point, face) != 0;
        }

        private static int CausewayStateOn(Int3 point, int face)
        {
            int along = face / 2;
            int u = Coordinate(point, along == 0 ? 1 : along == 1 ? 2 : 0);
            int v = Coordinate(point, along == 0 ? 2 : along == 1 ? 0 : 1);
            int state = 0;
            int acrossU = PositiveMod(u + CausewayWobble(v, 0), CausewayPeriod);
            if (acrossU < CausewayWidth)
            {
                state = Math.Max(state, CausewayStoneAt(v, acrossU));
            }

            int acrossV = PositiveMod(v + CausewayWobble(u, 1), CausewayPeriod);
            if (acrossV < CausewayWidth)
            {
                state = Math.Max(state, CausewayStoneAt(u, acrossV));
            }

            return state;
        }

        // 띠를 따라가는 좌표 t 와 띠 안 위치 across(0..폭-1): 가장자리는 모서리를 깎아 둥근 징검돌 모양을 만든다. 1 = 여울, 2 = 돌.
        private static int CausewayStoneAt(int t, int across)
        {
            int m = PositiveMod(t, CausewayStonePeriod);
            bool edge = across == 0 || across == CausewayWidth - 1;
            int first = edge ? 1 : 0;
            int length = edge ? CausewayStoneLength - 2 : CausewayStoneLength;
            return m >= first && m < first + length ? 2 : 1;
        }

        private static int CausewayWobble(int t, int salt)
        {
            double phaseA = salt * 1.7;
            double phaseB = salt * 3.1;
            double value = (CausewayWobbleA * Math.Sin((t / CausewayWobbleLengthA * 2.0 * Math.PI) + phaseA))
                + (CausewayWobbleB * Math.Sin((t / CausewayWobbleLengthB * 2.0 * Math.PI) + phaseB));
            return (int)Math.Round(value);
        }

        private static int PositiveMod(int value, int modulus)
        {
            int result = value % modulus;
            return result < 0 ? result + modulus : result;
        }

        private int SlotIdOf(Int3 point, int face)
        {
            int cellId = CubePlacement.IdOf(new Int3(
                Math.Min(point.X / SlotSize, CubePlacement.AxisLength - 1),
                Math.Min(point.Y / SlotSize, CubePlacement.AxisLength - 1),
                Math.Min(point.Z / SlotSize, CubePlacement.AxisLength - 1)));
            return BiomeMap.SlotIdOfCellFace(cellId, face);
        }

        // 초원 수레길: 노이즈 등고선을 따라 슬롯을 가로지르는 띠(가운데 1, 가장자리 0).
        private double CartPathWeight(Int3 point)
        {
            return Bump(Noise(SaltCartPath, Math.Max(30, _featureScale * 3 / 4), point) - NoiseHalf, 3200);
        }

        private double LavaGrooveWeight(Int3 point)
        {
            return Bump(Noise(SaltLavaGroove, Math.Max(26, _featureScale * 2 / 5), point) - NoiseHalf, 8200);
        }

        // 사암 기둥(메사): 노이즈 높은 곳이 가파른 옆면과 평평한 윗면으로 솟는다(0 ~ 1).
        private double DesertMesaWeight(Int3 point)
        {
            int n = Noise(SaltDesertMesa, Math.Max(30, _featureScale * 3 / 5), point);
            return Math.Max(0.0, Math.Min(1.0, (n - MesaNoiseStart) / MesaNoiseRamp));
        }

        private double DesertDuneFraction(Int3 point, int slotId)
        {
            double slotSeedA = Lattice(SaltForestStyle, slotId, 0, 0) / (double)NoiseMax;
            double slotSeedB = Lattice(SaltForestStyle, slotId, 1, 0) / (double)NoiseMax;
            double angle = slotSeedA * Math.PI;
            double along = (point.X * Math.Cos(angle)) + (point.Z * Math.Sin(angle)) + (point.Y * 0.35);
            double period = 28.0 + (slotSeedB * 14.0);
            double phase = (along / period) + (Signed(SaltDesertWind, Math.Max(24, _featureScale / 2), point) * 0.45);
            return phase - Math.Floor(phase);
        }

        // 빙판의 직선 물틈: 면 좌표 u·v 축에 평행한 선. 노이즈가 낮은 곳에서는 끊겨 판이 이어진다. 0 = 판, 1 = 물틈, 2 = 눈가루 테두리.
        private int IceGapState(Int3 point, int slotId, int face)
        {
            int along = face / 2;
            int u = Coordinate(point, along == 0 ? 1 : along == 1 ? 2 : 0);
            int v = Coordinate(point, along == 0 ? 2 : along == 1 ? 0 : 1);
            int offsetU = Lattice(SaltIcePlate, slotId, 7, 0) % IceGapPeriodU;
            int offsetV = Lattice(SaltIcePlate, slotId, 8, 0) % IceGapPeriodV;
            bool gap = false;
            bool rim = false;
            if (Noise(SaltIceGapU, 30, point) > 24000)
            {
                int line = LineState((u + offsetU) % IceGapPeriodU, IceGapPeriodU);
                gap |= line == 1;
                rim |= line == 2;
            }

            if (Noise(SaltIceGapV, 30, point) > 24000)
            {
                int line = LineState((v + offsetV) % IceGapPeriodV, IceGapPeriodV);
                gap |= line == 1;
                rim |= line == 2;
            }

            return gap ? 1 : rim ? 2 : 0;
        }

        // 주기 안의 위치 m 이 선(0..폭-1)이면 1, 그 양옆 테두리면 2, 아니면 0. 물틈이 우선한다.
        private static int LineState(int m, int period)
        {
            if (m < IceGapWidth)
            {
                return 1;
            }

            return (m < IceGapWidth + IceRimWidth || m >= period - IceRimWidth) ? 2 : 0;
        }

        private double IceGapElevationDrop(Int3 point, int slotId, int face)
        {
            return IceGapState(point, slotId, face) == 1 ? IceGapDrop : 0.0;
        }
    }
}
