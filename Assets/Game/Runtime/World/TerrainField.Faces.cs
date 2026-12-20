using System;

namespace CUBE.World
{
    /// <summary>
    /// 면 단위 큰 지형(디렉터 결정 2026-12-11). 큰 면 하나가 하나의 풍경이고 슬롯은 그 조각이다.
    /// 모든 형태는 면 전체 좌표로만 정해지며 슬롯 번호를 읽지 않는다. 그래서 슬롯 경계에서 패턴이 초기화되지 않고,
    /// 층을 돌려도(원본 칸이 그대로라) 다시 만들어지지 않는다. 슬롯별 험함/완만함 성격만 그 위에 얹힌다.
    /// </summary>
    public sealed partial class TerrainField
    {
        // PROVISIONAL(확정 아님): 이 파일의 모양·개수·높이·폭은 모두 시험용 임시값이다. 높이 단위는 실제 크기(면 1188칸) 기준 칸.
        private const int SaltFacePlan = 60;
        private const double FullFaceCells = SlotScale.DefaultSlotCells * CubePlacement.AxisLength;
        private const double MinLandScale = 0.3;
        private const double Turn = Math.PI * 2.0;

        // 여러 겹 노이즈(마인크래프트식 지형의 뼈대): 겹마다 절반 크기로 두 배 촘촘하고, 격자가 비치지 않게 돌려 쌓는다.
        private const int SaltFaceNoise = 61;
        private const double FractalGain = 1.7;

        // 성격이 섞이는 폭과, 경계가 슬롯 선을 따라 곧게 보이지 않도록 흔드는 폭(슬롯 변에 대한 비율).
        private const double StyleBlendShare = 0.30;
        private const double StyleWarpShare = 0.12;

        // 호수: 면 하나에 큰 호수 하나 + 가운데 섬.
        private const double LakeRadius = 0.47;
        private const double LakeInnerLevel = 0.42;
        private const double LakeEdgeKeepOut = 0.13;
        private const double LakeEdgePush = 1.5;
        private const double LakeDepthSteps = 14.0;
        private const int LakeMaxDepth = 7;

        private const double CausewayWander = 0.05;

        private const int LavaRivers = 4;
        private const double CraterRadius = 0.055;
        private const double LavaPoolRadius = 0.038;
        private const double DuneCrests = 4.5;
        private const double DuneCrestShare = 0.72;
        private const double CrystalVeinFrequency = 2.4;
        private const double IceCrackFrequency = 3.6;

        private const int GradientCount = 32;
        private static readonly double[] GradientX = CreateGradients(0.0);
        private static readonly double[] GradientY = CreateGradients(1.0);

        private readonly FacePlan[] _facePlans = new FacePlan[FaceSlots.FaceCount];
        private readonly double _landScale;

        // 표면 점마다 한 번만 계산한다(0 = 계산 전). 구역은 값 + 1, 물은 LakeStateAt 의 상태 값.
        private readonly byte[] _zoneCache;
        private readonly byte[] _waterCache;

        private FacePlan CreateFacePlan(int face)
        {
            var plan = new FacePlan();
            for (int i = 0; i < plan.Random.Length; i++)
            {
                plan.Random[i] = Lattice(SaltFacePlan, face, i, 0) / (double)NoiseMax;
            }

            double angle = Lattice(SaltFacePlan, face, 0, 1) / (double)NoiseMax * Turn;
            plan.Cos = Math.Cos(angle);
            plan.Sin = Math.Sin(angle);
            return plan;
        }

        // 면 가운데가 원점인 면 좌표(-0.5 ~ 0.5). 면 축 순서는 FacePoint 와 같다.
        private void FacePosition(Int3 point, int face, out double s, out double t)
        {
            int axis = face / 2;
            s = ((Coordinate(point, (axis + 1) % 3) + 0.5) / WorldSize) - 0.5;
            t = ((Coordinate(point, (axis + 2) % 3) + 0.5) / WorldSize) - 0.5;
        }

        // 그 면 풍경의 방향으로 돌린 좌표까지 구한다. x 는 큰 지형이 뻗는 방향, y 는 가로지르는 방향이다.
        private FacePlan Oriented(Int3 point, int face, out double s, out double t, out double x, out double y)
        {
            FacePlan plan = _facePlans[face];
            FacePosition(point, face, out s, out t);
            x = plan.Along(s, t);
            y = plan.Across(s, t);
            return plan;
        }

        private static double Clamp01(double value)
        {
            return value < 0.0 ? 0.0 : value > 1.0 ? 1.0 : value;
        }

        private static double Ease(double value)
        {
            double t = Clamp01(value);
            return t * t * (3.0 - (2.0 * t));
        }

        // 거리 0에서 1, 거리 1 이상에서 0.
        private static double Bell(double distance)
        {
            double t = 1.0 - (distance * distance);
            return t <= 0.0 ? 0.0 : t * t;
        }

        private static double Distance(double x, double y)
        {
            return Math.Sqrt((x * x) + (y * y));
        }

        // 긴 바람받이 면과 짧은 미끄럼면을 가진 물결 한 주기(0 ~ 1 ~ 0).
        private static double DriftProfile(double fraction)
        {
            return fraction < DuneCrestShare ? Ease(fraction / DuneCrestShare) : Ease((1.0 - fraction) / (1.0 - DuneCrestShare));
        }

        // value 가 from 을 넘으면 width 안에서 1까지 솟는 절벽. width 가 좁을수록 블록 절벽처럼 깎아지른다.
        private static double Cliff(double value, double from, double width)
        {
            return Ease((value - from) / width);
        }

        // 면 좌표의 여러 겹 노이즈(-1 ~ 1). frequency 는 가장 큰 덩어리가 면 한 변에 들어가는 대략의 수다. layer 가 다르면 서로 무관한 무늬다.
        private double Fractal(int face, int layer, double frequency, int octaves, double s, double t)
        {
            double x = (s + 0.5) * frequency;
            double y = (t + 0.5) * frequency;
            double amplitude = 1.0;
            double sum = 0.0;
            double total = 0.0;
            for (int octave = 0; octave < octaves; octave++)
            {
                sum += amplitude * GradientNoise((face * 256) + (layer * 16) + octave, x, y);
                total += amplitude;
                amplitude *= 0.5;
                double turned = (x * 1.6) - (y * 1.2);
                y = (x * 1.2) + (y * 1.6) + 5.3;
                x = turned + 9.1;
            }

            return Math.Max(-1.0, Math.Min(1.0, sum / total * FractalGain));
        }

        private double GradientNoise(int channel, double x, double y)
        {
            int x0 = (int)Math.Floor(x);
            int y0 = (int)Math.Floor(y);
            double fx = x - x0;
            double fy = y - y0;
            double wx = fx * fx * fx * ((fx * ((fx * 6.0) - 15.0)) + 10.0);
            double wy = fy * fy * fy * ((fy * ((fy * 6.0) - 15.0)) + 10.0);
            double low = LerpDouble(GradientAt(channel, x0, y0, fx, fy), GradientAt(channel, x0 + 1, y0, fx - 1.0, fy), wx);
            double high = LerpDouble(GradientAt(channel, x0, y0 + 1, fx, fy - 1.0), GradientAt(channel, x0 + 1, y0 + 1, fx - 1.0, fy - 1.0), wx);
            return LerpDouble(low, high, wy) * 1.41;
        }

        private double GradientAt(int channel, int x, int y, double dx, double dy)
        {
            int pick = (Lattice(SaltFaceNoise, x, y, channel) >> 5) & (GradientCount - 1);
            return (GradientX[pick] * dx) + (GradientY[pick] * dy);
        }

        private static double[] CreateGradients(double quarter)
        {
            var values = new double[GradientCount];
            for (int i = 0; i < GradientCount; i++)
            {
                values[i] = Math.Cos((i * Turn / GradientCount) - (quarter * Turn / 4.0));
            }

            return values;
        }

        /// <summary>한 큰 면의 군계 풍경으로 본 고도. 큰 형태는 면 좌표로, 잔 기복은 원본 좌표 노이즈로 만든다.</summary>
        private double FaceElevation(Int3 point, int face, double ridgeRise, double valleyDrop, double hill, double rugged)
        {
            double land;
            double roughness;
            switch (_biomes.FaceBiomes[face])
            {
                case BiomeKind.Forest:
                    land = ForestLand(point, face);
                    roughness = 0.45;
                    break;
                case BiomeKind.Snow:
                    land = SnowLand(point, face);
                    roughness = 0.45;
                    break;
                case BiomeKind.Ice:
                    land = IceLand(point, face);
                    roughness = 0.20;
                    break;
                case BiomeKind.Volcano:
                    land = VolcanoLand(point, face, hill);
                    roughness = 0.75;
                    break;
                case BiomeKind.Lake:
                    land = LakeLand(point, face, out roughness);
                    break;
                case BiomeKind.Desert:
                    land = DesertLand(point, face);
                    roughness = 0.20;
                    break;
                case BiomeKind.Crystal:
                    land = CrystalLand(point, face);
                    roughness = 0.45;
                    break;
                case BiomeKind.Mushroom:
                    land = MushroomLand(point, face);
                    roughness = 0.20;
                    break;
                default:
                    land = GrassLand(point, face);
                    roughness = 0.05;
                    break;
            }

            double mix = rugged * roughness;
            if (mix <= 0.0)
            {
                return land;
            }

            // 험한 성격의 조각: 같은 큰 지형 위에 바위턱·절벽 단이 생긴다. 큰 지형 자체는 바뀌지 않는다.
            double crag = Signed(SaltRugged, _cragPeriod, point) * _featureScale * CragPercent / 100.0;
            double rough = land + (crag * 0.35) + hill + (ridgeRise * 0.15) - (valleyDrop * 0.20);
            return land + ((Terrace(rough, point) - land) * mix);
        }

        // 험한 성격의 비중(0 ~ 1). 성격은 슬롯 단위로 정해지지만, 바뀌는 선은 넓고 구불구불해 큰 지형 안에서 이어진다.
        private double StyleWeight(Int3 point)
        {
            double warp = StyleWarpShare * SlotSize;
            int period = Math.Max(12, SlotSize / 2);
            StyleAxis(point.X + (Signed(SaltRamp, period, point) * warp), out int x0, out int x1, out double wx);
            StyleAxis(point.Y + (Signed(SaltStyle, period, point) * warp), out int y0, out int y1, out double wy);
            StyleAxis(point.Z + (Signed(SaltMassif, period, point) * warp), out int z0, out int z1, out double wz);
            double near = LerpDouble(
                LerpDouble(Rugged(x0, y0, z0), Rugged(x1, y0, z0), wx),
                LerpDouble(Rugged(x0, y1, z0), Rugged(x1, y1, z0), wx),
                wy);
            double far = LerpDouble(
                LerpDouble(Rugged(x0, y0, z1), Rugged(x1, y0, z1), wx),
                LerpDouble(Rugged(x0, y1, z1), Rugged(x1, y1, z1), wx),
                wy);
            return LerpDouble(near, far, wz) / BlendOne;
        }

        private void StyleAxis(double coordinate, out int lower, out int upper, out double weight)
        {
            double band = StyleBlendShare * SlotSize;
            for (int border = 1; border < CubePlacement.AxisLength; border++)
            {
                double offset = coordinate + 0.5 - (border * SlotSize);
                if (Math.Abs(offset) < band)
                {
                    lower = border - 1;
                    upper = border;
                    weight = Ease((offset + band) / (2.0 * band));
                    return;
                }
            }

            lower = Math.Max(0, Math.Min((int)(coordinate / SlotSize), CubePlacement.AxisLength - 1));
            upper = lower;
            weight = 0.0;
        }

        // ---- 초원: 넓은 평지 + 갑자기 솟는 낮은 언덕 + 얕은 저지대, 그 사이를 굽이치는 수레길

        private double GrassLand(Int3 point, int face)
        {
            // 한쪽은 층진 언덕, 반대쪽은 탁 트인 평지로 기운다.
            Oriented(point, face, out double s, out double t, out double x, out _);
            double land = (Fractal(face, 0, 1.8, 5, s, t) * 0.8) + (x * 0.75);
            double hills = (Cliff(land, 0.00, 0.16) * 4.5) + (Cliff(land, 0.24, 0.16) * 3.5);
            double lowland = Cliff(-land, 0.14, 0.16) * 3.0;

            // 작은 둔덕은 큰 언덕 위의 질감으로만 남긴다.
            int patch = Noise(SaltGrassPatch, Math.Max(28, _featureScale * 7 / 10), point);
            double mound = Ease((patch - 42000) / 17000.0) * 1.5;
            return ((hills - lowland) * _landScale) + (mound * (1.0 - CartPathWeight(point, face)));
        }

        // 수레길: 면을 가로지르는 본길과 양쪽으로 갈라지는 샛길 둘. 가운데 1, 길 가장자리 0.5.
        private double CartPathWeight(Int3 point, int face)
        {
            FacePlan plan = Oriented(point, face, out double s, out double t, out double x, out double y);
            double road = y + (0.20 * Fractal(face, 2, 2.0, 4, s, t)) + 0.04;
            double bend = x + (0.20 * Fractal(face, 3, 2.2, 4, s, t));
            double branch = road > 0.0 ? 0.10 + (plan.Random[5] * 0.12) : -0.10 - (plan.Random[6] * 0.14);
            return Math.Max(PathWeight(road, 6.5), PathWeight(bend - branch, 5.0));
        }

        private double PathWeight(double offset, double halfWidthCells)
        {
            return Clamp01(1.0 - (Math.Abs(offset) * WorldSize / (2.0 * halfWidthCells)));
        }

        // ---- 숲: 겹겹의 언덕과 층진 벼랑, 면을 관통하며 굽이치는 깊은 협곡

        private double ForestLand(Int3 point, int face)
        {
            FacePosition(point, face, out double s, out double t);
            double land = Fractal(face, 0, 2.4, 5, s, t);
            double hills = (Ease((land + 0.35) / 0.9) * 9.0) + (Cliff(land, 0.02, 0.10) * 4.0) + (Cliff(land, 0.28, 0.10) * 5.0);
            double gorge = Cliff(0.052 - Math.Abs(ForestGorge(point, face)), 0.0, 0.026);
            double rollA = Signed(SaltForestHillA, Math.Max(16, _featureScale / 3), point) * 2.2;
            double rollB = Signed(SaltForestHillB, Math.Max(12, _featureScale / 5), point) * 1.5;
            double ground = ((hills - 4.0) * _landScale) + rollA + rollB;
            return LerpDouble(ground, (-11.0 * _landScale) + (rollB * 0.4), gorge);
        }

        // 협곡 중심선까지의 부호 있는 거리(면 변 = 1).
        private double ForestGorge(Int3 point, int face)
        {
            Oriented(point, face, out double s, out double t, out _, out double y);
            return y + (0.24 * Fractal(face, 1, 2.0, 5, s, t));
        }

        // 공터: 협곡 바닥을 따라 이어지는 빈 띠와 수림 속 크고 작은 빈터.
        private bool IsForestGlade(Int3 point, int face)
        {
            if (Math.Abs(ForestGorge(point, face)) < 0.034)
            {
                return true;
            }

            FacePosition(point, face, out double s, out double t);
            return Fractal(face, 2, 4.5, 4, s, t) > 0.42;
        }

        // ---- 설원: 눈 덮인 평지에서 솟는 산맥과 뾰족한 능선

        private double SnowLand(Int3 point, int face)
        {
            SnowShape(point, face, out double mountain, out double crest);
            FacePosition(point, face, out double s, out double t);
            double drift = Signed(SaltSnowDrift, Math.Max(22, _featureScale / 2), point) * 1.4;
            double plain = 2.5 * Fractal(face, 2, 3.5, 3, s, t);
            return ((-5.0 + plain + (mountain * 9.0) + (mountain * crest * 26.0)) * _landScale) + drift;
        }

        // mountain: 산지의 비중(0 = 눈벌판, 1 = 산). crest: 능선에서 1로 날카롭게 솟는다.
        private void SnowShape(Int3 point, int face, out double mountain, out double crest)
        {
            FacePosition(point, face, out double s, out double t);
            mountain = Ease((Fractal(face, 0, 1.7, 4, s, t) + 0.10) / 0.45);
            double ridge = 1.0 - Math.Min(1.0, Math.Abs(Fractal(face, 1, 2.8, 5, s, t)) * 1.7);
            crest = ridge * ridge;
        }

        // 바람이 다진 단단한 눈: 산 능선 위와 벌판의 얼룩.
        private bool IsPackedSnow(Int3 point, int face)
        {
            SnowShape(point, face, out double mountain, out double crest);
            FacePosition(point, face, out double s, out double t);
            return (mountain * crest) > 0.42 || Fractal(face, 3, 4.0, 4, s, t) > 0.50;
        }

        // ---- 빙판: 얼어붙은 바다와 그 위로 절벽째 솟은 빙산·빙붕

        private double IceLand(Int3 point, int face)
        {
            FacePosition(point, face, out double s, out double t);
            double shelf = Fractal(face, 0, 2.1, 5, s, t);
            // 북극 해빙처럼 낮고 납작하게: 단차는 1~2칸 남짓(디렉터 요청 2026-12-20). PROVISIONAL(확정 아님).
            double land = -2.0 + (Cliff(shelf, 0.02, 0.05) * 1.5) + (Cliff(shelf, 0.24, 0.05) * 1.5) + (Cliff(shelf, 0.44, 0.08) * 2.5);
            double plate = Signed(SaltIcePlate, Math.Max(26, _featureScale * 3 / 5), point) * 0.8;
            return (land * _landScale) + plate;
        }

        // 빙판의 진짜 물(호수와 같은 상태 값: 1 마른 땅, 2 물가, 3+ = 2 + 수심). 가장 낮은 얼음 단(shelf 가 낮은 곳)이 물에 잠기고,
        // 면 가장자리 근처는 shelf 를 끌어올려 마른 땅으로 둔다(큐브 모서리·능선이 지형으로 이어지게). PROVISIONAL(확정 아님): 문턱·폭은 시험값이다.
        private int IceWaterStateAt(Int3 point, int face)
        {
            FacePosition(point, face, out double s, out double t);
            double shelf = Fractal(face, 0, 2.1, 5, s, t);
            double edge = 0.5 - Math.Max(Math.Abs(s), Math.Abs(t));
            shelf += Math.Max(0.0, IceEdgeDryWidth - edge) * IceEdgeDryPush;
            double depth = IceWaterShelf - shelf;
            if (depth <= -IceShoreWidth)
            {
                return LakeDryState;
            }

            if (depth <= 0.0)
            {
                return LakeShoreState;
            }

            return LakeShoreState + Math.Min(LakeMaxDepth, 1 + (int)Math.Floor(depth * IceDepthSteps));
        }

        // 빙판 수면 높이: 가장 낮은 얼음 단(-2 × 땅 배율) 보다 2.5칸 아래. 판보다 확실히 낮아 물이 파인 곳으로 읽힌다.
        private int IceWaterElevation => (int)Math.Round((-2.0 * _landScale) - 2.5);

        private bool IsIceFace(Int3 point)
        {
            int face = SurfaceFaceOf(point);
            return face >= 0 && _biomes.FaceBiomes[face] == BiomeKind.Ice;
        }

        // ---- 화산: 비대칭으로 무너진 큰 화산, 분화구에서 흘러내린 용암 강과 저지대의 용암 호수

        private double VolcanoLand(Int3 point, int face, double hill)
        {
            double distance = VolcanoDistance(point, face, out _, out _);
            FacePosition(point, face, out double s, out double t);
            double body = Clamp01(1.0 - ((distance + (0.16 * Fractal(face, 0, 2.6, 5, s, t))) / 0.56));
            double cone = -6.0 + (50.0 * Math.Pow(body, 1.9));
            double ledge = Cliff(Fractal(face, 1, 3.2, 5, s, t), 0.15, 0.07) * 6.0;
            double crater = 16.0 * Ease((CraterRadius - distance) / 0.022);
            return ((cone + ledge - crater) * _landScale) + (hill * 0.35) - (LavaGrooveWeight(point, face) * LavaGrooveDrop);
        }

        // 분화구 중심까지의 거리(면 변 = 1)와 중심에서 본 위치. 중심은 면 한가운데에서 비켜 있다.
        private double VolcanoDistance(Int3 point, int face, out double ds, out double dt)
        {
            FacePlan plan = _facePlans[face];
            FacePosition(point, face, out double s, out double t);
            double shift = 0.11 + (plan.Random[2] * 0.06);
            ds = s - (plan.Cos * shift);
            dt = t - (plan.Sin * shift);
            return Distance(ds, dt);
        }

        // 용암: 분화구 웅덩이 + 비탈을 굽이쳐 내려가는 강 몇 줄기 + 낮은 땅에 고인 호수. 가운데 1, 가장자리 0.5.
        private double LavaGrooveWeight(Int3 point, int face)
        {
            FacePlan plan = _facePlans[face];
            double distance = VolcanoDistance(point, face, out double ds, out double dt);
            FacePosition(point, face, out double s, out double t);
            double pool = distance + (0.012 * Fractal(face, 8, 12.0, 2, s, t));
            if (pool < LavaPoolRadius)
            {
                return 1.0;
            }

            double lake = distance < 0.24 ? 0.0 : Clamp01(0.5 + ((-Fractal(face, 2, 3.6, 5, s, t) - 0.46) * 12.0));
            double best = lake;
            double angle = plan.Random[3] * Turn;
            for (int k = 0; k < LavaRivers; k++)
            {
                // 강끼리 간격·길이·굽이가 모두 달라 방사형 무늬로 보이지 않는다.
                angle += (0.14 + (plan.Random[30 + k] * 0.22)) * Turn;
                double along = (ds * Math.Cos(angle)) + (dt * Math.Sin(angle));
                double end = 0.16 + (plan.Random[20 + k] * 0.42);
                if (along <= 0.0 || along > end)
                {
                    continue;
                }

                double across = (dt * Math.Cos(angle)) - (ds * Math.Sin(angle));
                double bend = 0.30 * Math.Min(1.0, along / 0.16) * Fractal(face, 3 + k, 3.0, 4, s, t);
                double halfWidth = (4.0 + (along * 22.0 * _landScale)) * Ease((end - along) / 0.05);
                if (halfWidth > 1.0)
                {
                    best = Math.Max(best, Clamp01(1.5 - (Math.Abs(across + bend) * WorldSize / (halfWidth * 1.5))));
                }
            }

            return best;
        }

        // ---- 호수: 여러 슬롯에 걸친 큰 호수 하나, 가운데 섬, 한쪽이 높은 호안

        private double LakeLand(Int3 point, int face, out double roughness)
        {
            double radial = LakeRadial(point, face);
            if (radial < 1.0)
            {
                roughness = 0.0;
                return LakeWaterElevation;
            }

            FacePlan plan = Oriented(point, face, out double s, out double t, out _, out double y);
            double rise = Ease((radial - 1.0) / 0.40);
            double bank = Signed(SaltLakeBank, Math.Max(16, _featureScale / 3), point) * 1.6;

            // 한쪽 호안은 언덕이 감싸고 반대쪽은 낮은 들이다.
            double backing = Ease(0.5 + (y * 1.1));
            double hills = (2.0 + (9.0 * backing) + (9.0 * Cliff(Fractal(face, 2, 2.6, 5, s, t), 0.0, 0.14))) * _landScale;
            roughness = 0.40 * rise;
            return LakeWaterElevation + 1.0 + (rise * (1.5 + Math.Max(0.0, hills) + bank));
        }

        // 수면 경계까지의 정규화 거리(1 미만 = 물, 1 ~ LakeShoreEnd = 물가 모래, 그 밖 = 주변 땅).
        private double LakeRadial(Int3 point, int face)
        {
            FacePlan plan = Oriented(point, face, out double s, out double t, out double x, out double y);
            double stretch = 1.04 + (plan.Random[3] * 0.10);
            double radial = Distance((x - ((plan.Random[2] - 0.5) * 0.05)) / stretch, (y + 0.02) * stretch) / LakeRadius;

            // 안쪽도 물 깊이가 얕게 시작해, 노이즈가 세면 육지가 호수 한복판까지 파고든다(반도·큰 섬).
            radial = LakeInnerLevel + ((1.0 - LakeInnerLevel) * radial * radial);

            // 큰 만·곶에서 작은 굴곡까지 한 노이즈로 호안을 휜다.
            radial += (0.62 * Fractal(face, 0, 2.8, 5, s, t)) + (0.26 * Fractal(face, 4, 7.5, 4, s, t));

            // 물이 큐브 모서리의 둥근 띠로 넘치지 않게 면 가장자리(슬롯 가장자리가 아니다)에서만 민다. 4제곱 거리라 구석도 둥글다.
            double edge = 0.5 - Math.Pow(Math.Pow(s, 4) + Math.Pow(t, 4), 0.25);
            double crowd = Clamp01((LakeEdgeKeepOut - edge) / LakeEdgeKeepOut);
            radial += crowd * crowd * LakeEdgePush;

            // 면 가운데 슬롯에도 설 땅·굴 입구·건물 자리가 있도록 큰 섬 하나를 두고, 나머지 물에는 작은 섬이 드문드문 솟는다.
            double islandRadius = 0.070 * (1.0 + (0.45 * Fractal(face, 1, 8.0, 3, s, t)));
            double island = 1.0 + ((1.0 - (Distance(s, t) / islandRadius)) * 0.55);
            double islet = 1.0 + ((Fractal(face, 3, 6.5, 3, s, t) - 0.66) * 2.0);
            return Math.Max(radial, Math.Max(island, islet));
        }

        // 물가 모래의 바깥 끝. 노이즈로 넓이가 달라져 어떤 곳은 넓은 모래톱이고 어떤 곳은 풀밭이 바로 물에 닿는다.
        private double LakeShoreEnd(Int3 point, int face)
        {
            FacePosition(point, face, out double s, out double t);
            return 1.015 + (0.16 * Ease((Fractal(face, 7, 5.0, 3, s, t) + 0.15) / 0.7));
        }

        // 징검길: 섬을 지나 호수를 가로지르는 굽은 모래톱 둘. 0 = 아님, 1 = 얕은 여울, 2 = 징검돌.
        private int CausewayStateOn(Int3 point, int face)
        {
            FacePlan plan = _facePlans[face];
            FacePosition(point, face, out double s, out double t);
            double tilt = (plan.Random[11] - 0.5) * 0.20;
            double a = ((s * Math.Cos(tilt)) + (t * Math.Sin(tilt))) * WorldSize;
            double b = ((t * Math.Cos(tilt)) - (s * Math.Sin(tilt))) * WorldSize;

            // 잔 굽이 위에 크게 휘는 흐름을 얹어 물결무늬 자처럼 보이지 않게 한다. 섬에서 만나도록 가운데에서는 휘지 않는다.
            double wander = CausewayWander * WorldSize * Ease(Distance(s, t) / 0.2);
            double driftA = wander * Fractal(face, 5, 3.0, 2, a / WorldSize, 0.0);
            double driftB = wander * Fractal(face, 6, 3.0, 2, b / WorldSize, 0.0);
            return Math.Max(CausewayOn(a, b - driftA - CausewayWobble(a, 0)), CausewayOn(b, a - driftB - CausewayWobble(b, 1)));
        }

        private static int CausewayOn(double along, double offset)
        {
            int across = (int)Math.Floor(offset + (CausewayWidth / 2.0));
            return across < 0 || across >= CausewayWidth ? 0 : CausewayStoneAt((int)Math.Floor(along), across);
        }

        // ---- 사막: 모래 평원과 낮은 사구 무리, 층층이 깎인 붉은 메사 고원

        private double DesertLand(Int3 point, int face)
        {
            FacePosition(point, face, out double s, out double t);
            double dune = DriftProfile(DesertDuneFraction(point, face)) * 7.0 * DesertDuneField(point, face);
            double swell = 4.5 * Fractal(face, 3, 1.8, 4, s, t);
            double mesa = DesertMesaWeight(point, face, out double height);
            return ((dune + swell - 3.0) * _landScale) + (mesa * height);
        }

        // 사구가 쌓인 정도(0 = 평평한 모래벌, 1 = 사구 바다).
        private double DesertDuneField(Int3 point, int face)
        {
            FacePosition(point, face, out double s, out double t);
            return Ease((Fractal(face, 1, 2.0, 4, s, t) + 0.30) / 0.50);
        }

        private double DesertDuneFraction(Int3 point, int face)
        {
            Oriented(point, face, out double s, out double t, out _, out double y);
            double phase = (y * DuneCrests) + (1.15 * Fractal(face, 0, 2.4, 4, s, t));
            return phase - Math.Floor(phase);
        }

        private bool IsDuneSlip(Int3 point, int face)
        {
            return DesertDuneFraction(point, face) >= DuneCrestShare && DesertDuneField(point, face) > 0.35;
        }

        // 메사: 노이즈 덩어리의 문턱을 넘는 곳마다 절벽째 솟는 불규칙한 고원. 안쪽으로 갈수록 한 층씩 더 높다.
        private double DesertMesaWeight(Int3 point, int face, out double height)
        {
            FacePlan plan = Oriented(point, face, out double s, out double t, out double x, out _);
            double side = plan.Random[13] < 0.5 ? -0.5 : 0.5;
            double mass = Fractal(face, 2, 2.8, 5, s, t) + (x * side);
            height = MesaRise + (((Cliff(mass, 0.44, 0.035) * 7.0) + (Cliff(mass, 0.58, 0.035) * 7.0)) * _landScale);
            return Clamp01((mass - 0.30) * WorldSize / (MesaCliffCells * 9.0));
        }

        // ---- 수정 지대: 바위 고원과 꺼진 분지, 그 사이를 그물처럼 달리는 광맥 능선

        private double CrystalLand(Int3 point, int face)
        {
            double vein = CrystalVeinWeight(point, face);
            FacePosition(point, face, out double s, out double t);
            double rock = Fractal(face, 0, 2.0, 5, s, t);
            double plateau = (Cliff(rock, 0.04, 0.07) * 6.0) + (Cliff(rock, 0.28, 0.07) * 6.0) - (Cliff(-rock, 0.12, 0.10) * 8.0);

            // 결정은 매끈한 벽이 아니라 높이가 들쭉날쭉한 기둥 무더기로 솟는다.
            double spire = 5.0 + (11.0 * Clamp01(0.5 + Fractal(face, 2, 16.0, 2, s, t)));
            double floor = Signed(SaltHill, _hillPeriod, point) * 0.9;
            return ((plateau + (vein * spire)) * _landScale) + (vein * 2.0) + floor;
        }

        // 광맥: 노이즈의 0 등고선을 따라 달리다 끊기는 띠. 가운데 1, 가장자리 0.
        private double CrystalVeinWeight(Int3 point, int face)
        {
            FacePosition(point, face, out double s, out double t);
            double cells = Math.Abs(Fractal(face, 1, CrystalVeinFrequency, 4, s, t)) * WorldSize / (CrystalVeinFrequency * 3.0);
            double halfWidth = (6.0 + (15.0 * _landScale)) * Ease((Fractal(face, 3, 3.5, 3, s, t) + 0.35) / 0.45);
            return halfWidth < 1.0 ? 0.0 : Ease(1.0 - (cells / halfWidth));
        }

        // ---- 버섯 숲: 균사 저지대 위로 층층이 겹친 갓 선반 고원

        private double MushroomLand(Int3 point, int face)
        {
            double cap = MushroomCap(point, face, out double shelf);
            FacePosition(point, face, out double s, out double t);
            double upper = (Cliff(shelf, 0.20, 0.045) * 6.0) + (Cliff(shelf, 0.40, 0.045) * 7.0);
            double floor = 3.0 * Fractal(face, 1, 3.5, 3, s, t);
            double bumps = Signed(SaltMushroomShelf, Math.Max(24, _featureScale / 2), point) * 1.2;
            return ((floor - 6.0 + (Ease(cap) * 7.0) + upper) * _landScale) + bumps;
        }

        // 갓 선반의 비중(가장자리 0 → 안쪽 1). shelf 는 위층이 갈리는 노이즈 값이다.
        private double MushroomCap(Int3 point, int face, out double shelf)
        {
            FacePosition(point, face, out double s, out double t);
            shelf = Fractal(face, 0, 2.3, 4, s, t);
            return Clamp01(shelf / 0.05);
        }

        // 한 면의 풍경을 정하는 시드 값. 슬롯과 무관하다.
        private sealed class FacePlan
        {
            public double Cos { get; set; }

            public double Sin { get; set; }

            public double[] Random { get; } = new double[64];

            public double Along(double s, double t)
            {
                return (s * Cos) + (t * Sin);
            }

            public double Across(double s, double t)
            {
                return (t * Cos) - (s * Sin);
            }
        }
    }
}
