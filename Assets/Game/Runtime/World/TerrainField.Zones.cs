using System;

namespace CUBE.World
{
    /// <summary>군계별 지표 특수 구역 판정. 구역은 시드·좌표만으로 결정되고, 일부는 고도도 바꾼다(수레길 평탄화, 물틈·용암 홈 파임, 사암 기둥 솟음).</summary>
    public sealed partial class TerrainField
    {
        // PROVISIONAL(확정 아님): 구역용 소금·주기·폭은 모두 시험용 임시값이다.
        private const int SaltTallGrass = 48;

        // 빙판 물: shelf 노이즈가 IceWaterShelf 아래인 곳이 물, 그 위 IceShoreWidth 띠가 물가(서리 테두리). 수심은 문턱 아래 깊이 × IceDepthSteps.
        private const double IceWaterShelf = 0.10;
        private const double IceShoreWidth = 0.03;
        private const double IceDepthSteps = 14.0;
        private const double IceEdgeDryWidth = 0.10;
        private const double IceEdgeDryPush = 8.0;
        private const double LavaGrooveDrop = 5.0;
        private const double MesaRise = 6.5;
        // 사암 메사 기슭이 솟는 폭(칸). 짧을수록 각진 기둥이다. PROVISIONAL(확정 아님).
        private const double MesaCliffCells = 3.0;

        private const double CartPathWeightOnZone = 0.5;
        private const double TallGrassWeightOnPatch = 0.5;

        // 호수 징검길: 깊은 물을 가로지르는 폭 CausewayWidth 의 여울 띠(지나는 자리는 CausewayStateOn). 곧은 선이 아니라
        // 두 주기의 사인 곡선으로 굽이친다(자로 그은 직선 금지). 띠 안에서 징검돌과 얕은 물이 번갈아 나온다. PROVISIONAL(확정 아님).
        private const int CausewayWidth = 5;
        private const double CausewayWobbleA = 6.0;
        private const double CausewayWobbleLengthA = 36.0;
        private const double CausewayWobbleB = 1.2;
        private const double CausewayWobbleLengthB = 27.0;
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

            int index = SurfaceIndex(point);
            if (index < 0)
            {
                return ComputeZone(point, face);
            }

            if (_zoneCache[index] == 0)
            {
                _zoneCache[index] = (byte)((int)ComputeZone(point, face) + 1);
            }

            return (SurfaceZone)(_zoneCache[index] - 1);
        }

        // 구역은 고도를 만든 것과 같은 면 풍경 함수에서 읽어, 큰 지형과 구역(길·용암·광맥·갓)이 항상 맞물린다.
        private SurfaceZone ComputeZone(Int3 point, int face)
        {
            switch (_biomes.FaceBiomes[face])
            {
                case BiomeKind.Grass:
                    if (WaterDepthAtSurface(point) > 0)
                    {
                        return SurfaceZone.ShallowWater;
                    }

                    return CartPathWeight(point, face) > CartPathWeightOnZone ? SurfaceZone.CartPath : SurfaceZone.Plain;

                case BiomeKind.Forest:
                    if (WaterDepthAtSurface(point) > 0)
                    {
                        return SurfaceZone.ShallowWater;
                    }

                    return IsForestGlade(point, face) ? SurfaceZone.Clearing : SurfaceZone.Grove;

                case BiomeKind.Snow:
                    return IsPackedSnow(point, face) ? SurfaceZone.PackedSnow : SurfaceZone.DeepSnow;

                case BiomeKind.Ice:
                {
                    int iceDepth = WaterDepthAtSurface(point);
                    return iceDepth > 2 ? SurfaceZone.DeepWater
                        : iceDepth > 0 ? SurfaceZone.ShallowWater
                        : LakeStateAt(point) == LakeShoreState ? SurfaceZone.FrostRim
                        : SurfaceZone.SmoothIce;
                }

                case BiomeKind.Volcano:
                    return LavaGrooveWeight(point, face) > 0.5 ? SurfaceZone.LavaGroove : SurfaceZone.Basalt;

                case BiomeKind.Lake:
                {
                    int depth = WaterDepthAtSurface(point);
                    if (depth > 2 && CausewayStateOn(point, face) != 0)
                    {
                        return SurfaceZone.ShallowWater;
                    }

                    return depth <= 0 ? SurfaceZone.Shore : depth <= 2 ? SurfaceZone.ShallowWater : SurfaceZone.DeepWater;
                }

                case BiomeKind.Desert:
                    return DesertMesaWeight(point, face, out _) > 0.15 ? SurfaceZone.Sandstone
                        : IsDuneSlip(point, face) ? SurfaceZone.DuneSlip
                        : SurfaceZone.DuneWindward;

                case BiomeKind.Crystal:
                    return CrystalVeinWeight(point, face) > 0.4 ? SurfaceZone.CrystalVein : SurfaceZone.HostRock;

                case BiomeKind.Mushroom:
                    return MushroomCap(point, face, out _) > 0.6 ? SurfaceZone.CapShelf : SurfaceZone.MyceliumFloor;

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

        // 띠를 따라가는 좌표 t 와 띠 안 위치 across(0..폭-1): 가장자리는 모서리를 깎아 둥근 징검돌 모양을 만든다. 1 = 여울, 2 = 돌.
        private static int CausewayStoneAt(int t, int across)
        {
            int m = PositiveMod(t, CausewayStonePeriod);
            bool edge = across == 0 || across == CausewayWidth - 1;
            int first = edge ? 1 : 0;
            int length = edge ? CausewayStoneLength - 2 : CausewayStoneLength;
            return m >= first && m < first + length ? 2 : 1;
        }

        private static double CausewayWobble(double t, int salt)
        {
            double phaseA = salt * 1.7;
            double phaseB = salt * 3.1;
            return (CausewayWobbleA * Math.Sin((t / CausewayWobbleLengthA * 2.0 * Math.PI) + phaseA))
                + (CausewayWobbleB * Math.Sin((t / CausewayWobbleLengthB * 2.0 * Math.PI) + phaseB));
        }

        private static int PositiveMod(int value, int modulus)
        {
            int result = value % modulus;
            return result < 0 ? result + modulus : result;
        }
    }
}
