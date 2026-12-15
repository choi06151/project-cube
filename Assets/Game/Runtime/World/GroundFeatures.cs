using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>화면 규모 지형물의 종류.</summary>
    public enum GroundFeatureKind
    {
        /// <summary>없음.</summary>
        None = 0,

        /// <summary>돌출 암반: 깎아지른 옆면과 평평한 윗면, 한쪽에 1블록씩 오르는 경사 통로.</summary>
        Outcrop = 1,

        /// <summary>바위 능선: 길게 솟은 벽. 군데군데 낮게 갈라진 틈(통로)이 있다.</summary>
        Ridge = 2,

        /// <summary>움푹한 분지: 깎아지른 벽과 한쪽 경사 입구.</summary>
        Basin = 3,

        /// <summary>도랑: 굽이진 좁은 골. 양 끝과 한 곳의 건널목이 경사다.</summary>
        Ditch = 4,
    }

    /// <summary>한 지형물의 배치(중심·크기·모양 값). 열 높이는 <see cref="GroundFeatures.OffsetAt"/> 이 읽는다.</summary>
    public sealed class GroundFeature
    {
        internal GroundFeature(GroundFeatureKind kind, float centerU, float centerV, float radius, float angle, float length, float width, int height, uint salt)
        {
            Kind = kind;
            CenterU = centerU;
            CenterV = centerV;
            Radius = radius;
            Angle = angle;
            Length = length;
            Width = width;
            Height = height;
            Salt = salt;
        }

        /// <summary>종류.</summary>
        public GroundFeatureKind Kind { get; }

        /// <summary>중심 열 (면 좌표, 블록).</summary>
        public float CenterU { get; }

        /// <summary>중심 열 (면 좌표, 블록).</summary>
        public float CenterV { get; }

        /// <summary>이 지형물이 차지하는 둘레 반지름(블록). 서로 겹치지 않게 놓는 기준이다.</summary>
        public float Radius { get; }

        internal float Angle { get; }

        internal float Length { get; }

        internal float Width { get; }

        internal int Height { get; }

        internal uint Salt { get; }

        /// <summary>경사 통로·건널목·틈 자리 등 종류별 보조 값(0~1 두 개).</summary>
        internal float PassA { get; set; }

        internal float PassB { get; set; }

        internal float Phase { get; set; }

        internal float Amplitude { get; set; }

        internal float Wavelength { get; set; }
    }

    /// <summary>
    /// 화면 규모 지형물(돌출 암반·바위 능선·분지·도랑). 원본 지형 데이터는 바꾸지 않고 읽는 높이에 더할 블록 수만 정한다
    /// (<see cref="DetailSurface.HeightFilter"/>). 디렉터 요청(2026-12-14): 카메라 거리에서 평지로 읽히는 문제를 줄이려
    /// 계단이 아니라 높이 차 2 이상의 절벽 면을 만든다. 그래도 길은 막지 않는다: 지형물마다 1블록씩 오르는 경사
    /// (암반 통로·능선 틈·분지 입구·도랑 끝과 건널목)가 있어 걸어서 모든 열에 닿는다.
    /// PROVISIONAL(확정 아님): 크기·높이·확률·군계 비중은 모두 시험값이다.
    /// </summary>
    public sealed class GroundFeatures
    {
        /// <summary>읽는 높이에 더할 수 있는 가장 낮은 값(블록).</summary>
        public const int MinOffset = -4;

        /// <summary>읽는 높이에 더할 수 있는 가장 높은 값(블록).</summary>
        public const int MaxOffset = 10;

        /// <summary>면 가장자리에서 이만큼(열) 안쪽에는 지형물을 놓지 않는다(둥근 모서리 띠·이웃 면 전환 구간).</summary>
        public const int EdgeMargin = 70;

        /// <summary>지형물 후보를 한 칸씩 정하는 격자 크기(열).</summary>
        public const int CellSize = 64;
        private const int CellInset = 12;
        private const int SampleStride = 3;
        private const int MaxGroundSpread = 3;

        private readonly uint _seed;
        private readonly int _width;
        private readonly Func<int, int, BiomeKind> _biomeAt;
        private readonly Func<int, int, bool> _blocked;
        private readonly Func<int, int, int> _groundAt;
        private readonly Dictionary<long, GroundFeature> _plans = new();
        private readonly Dictionary<long, bool> _accepted = new();

        /// <param name="seed">면마다 다른 배치가 나오도록 면 정보를 섞은 시드.</param>
        /// <param name="width">면 한 변의 블록 수.</param>
        /// <param name="biomeAt">열의 군계(종류 비중을 정한다).</param>
        /// <param name="blocked">지형물을 놓지 말아야 하는 열(물·물가·굴 입구·특수 구역·건물 자리 등).</param>
        /// <param name="groundAt">지형물을 얹기 전 열의 지면 높이(없으면 0 이하). 고르지 않은 곳은 건너뛴다.</param>
        public GroundFeatures(int seed, int width, Func<int, int, BiomeKind> biomeAt, Func<int, int, bool> blocked, Func<int, int, int> groundAt)
        {
            _seed = unchecked((uint)seed * 0x9E3779B1u) ^ 0x3C6EF372u;
            _width = width;
            _biomeAt = biomeAt ?? throw new ArgumentNullException(nameof(biomeAt));
            _blocked = blocked ?? throw new ArgumentNullException(nameof(blocked));
            _groundAt = groundAt ?? throw new ArgumentNullException(nameof(groundAt));
        }

        /// <summary>
        /// 군계별 한 칸(64열 네모)에 지형물이 생길 확률을 종류별로 나눈 값. 합이 칸당 확률이다. 빙판은 매끈하게 두려 적다.
        /// </summary>
        public static void WeightsFor(BiomeKind biome, out float outcrop, out float ridge, out float basin, out float ditch)
        {
            switch (biome)
            {
                case BiomeKind.Volcano: outcrop = 0.22f; ridge = 0.16f; basin = 0.06f; ditch = 0.10f; break;
                case BiomeKind.Desert: outcrop = 0.20f; ridge = 0.16f; basin = 0.12f; ditch = 0.08f; break;
                case BiomeKind.Crystal: outcrop = 0.22f; ridge = 0.14f; basin = 0.08f; ditch = 0.05f; break;
                case BiomeKind.Snow: outcrop = 0.16f; ridge = 0.16f; basin = 0.10f; ditch = 0.05f; break;
                case BiomeKind.Grass: outcrop = 0.15f; ridge = 0.10f; basin = 0.12f; ditch = 0.07f; break;
                case BiomeKind.Forest: outcrop = 0.12f; ridge = 0.08f; basin = 0.10f; ditch = 0.08f; break;
                case BiomeKind.Mushroom: outcrop = 0.12f; ridge = 0.07f; basin = 0.14f; ditch = 0.06f; break;
                case BiomeKind.Lake: outcrop = 0.10f; ridge = 0.05f; basin = 0.04f; ditch = 0.06f; break;
                case BiomeKind.Ice: outcrop = 0.07f; ridge = 0.04f; basin = 0.05f; ditch = 0.0f; break;
                default: outcrop = 0.12f; ridge = 0.08f; basin = 0.08f; ditch = 0.05f; break;
            }
        }

        /// <summary>열 (u, v) 에 더할 높이(블록, <see cref="MinOffset"/>~<see cref="MaxOffset"/>). 지형물 밖은 0.</summary>
        public int OffsetAt(int u, int v)
        {
            if (u < EdgeMargin || v < EdgeMargin || u >= _width - EdgeMargin || v >= _width - EdgeMargin)
            {
                return 0;
            }

            int cu = FloorDiv(u, CellSize);
            int cv = FloorDiv(v, CellSize);
            int best = 0;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    GroundFeature feature = Accepted(cu + i, cv + j);
                    if (feature == null)
                    {
                        continue;
                    }

                    float du = u + 0.5f - feature.CenterU;
                    float dv = v + 0.5f - feature.CenterV;
                    if ((du * du) + (dv * dv) > feature.Radius * feature.Radius)
                    {
                        continue;
                    }

                    int offset = OffsetOf(feature, du, dv);
                    if (Math.Abs(offset) > Math.Abs(best))
                    {
                        best = offset;
                    }
                }
            }

            return best;
        }

        /// <summary>사각형 안에 중심이 있는 놓인 지형물 목록(지도 표시·검사용).</summary>
        public IReadOnlyList<GroundFeature> AcceptedFeatures(int u0, int v0, int rectWidth, int rectHeight)
        {
            var list = new List<GroundFeature>();
            int cu0 = FloorDiv(u0, CellSize);
            int cv0 = FloorDiv(v0, CellSize);
            int cu1 = FloorDiv(u0 + rectWidth - 1, CellSize);
            int cv1 = FloorDiv(v0 + rectHeight - 1, CellSize);
            for (int cu = cu0; cu <= cu1; cu++)
            {
                for (int cv = cv0; cv <= cv1; cv++)
                {
                    GroundFeature feature = Accepted(cu, cv);
                    if (feature != null && feature.CenterU >= u0 && feature.CenterU < u0 + rectWidth && feature.CenterV >= v0 && feature.CenterV < v0 + rectHeight)
                    {
                        list.Add(feature);
                    }
                }
            }

            return list;
        }

        // ---- 배치

        private GroundFeature Accepted(int cu, int cv)
        {
            long key = Key(cu, cv);
            if (!_accepted.TryGetValue(key, out bool ok))
            {
                GroundFeature feature = Plan(cu, cv);
                ok = feature != null && Fits(feature, cu, cv);
                _accepted[key] = ok;
            }

            return ok ? Plan(cu, cv) : null;
        }

        private GroundFeature Plan(int cu, int cv)
        {
            long key = Key(cu, cv);
            if (_plans.TryGetValue(key, out GroundFeature cached))
            {
                return cached;
            }

            GroundFeature plan = MakePlan(cu, cv);
            _plans[key] = plan;
            return plan;
        }

        private GroundFeature MakePlan(int cu, int cv)
        {
            float centerU = (cu * CellSize) + CellInset + (Unit(cu, cv, 1) * (CellSize - (2 * CellInset)));
            float centerV = (cv * CellSize) + CellInset + (Unit(cu, cv, 2) * (CellSize - (2 * CellInset)));
            if (centerU < 0f || centerV < 0f || centerU >= _width || centerV >= _width)
            {
                return null;
            }

            WeightsFor(_biomeAt((int)centerU, (int)centerV), out float outcrop, out float ridge, out float basin, out float ditch);
            float roll = Unit(cu, cv, 0);
            float angle = Unit(cu, cv, 3) * (float)(Math.PI * 2.0);
            uint salt = Hash(cu, cv, 99);
            float r4 = Unit(cu, cv, 4);
            float r5 = Unit(cu, cv, 5);
            float r6 = Unit(cu, cv, 6);
            float r7 = Unit(cu, cv, 7);

            if (roll < outcrop)
            {
                float a = 8f + (r4 * 6f);
                float b = 6f + (r5 * 4f);
                int height = 6 + (int)Math.Floor(r6 * 4.999f);
                float radius = Math.Max(1.15f * Math.Max(a, b), a + ((height - 1) / 0.85f) + 3f) + 1f;
                return new GroundFeature(GroundFeatureKind.Outcrop, centerU, centerV, radius, angle, a, b, height, salt);
            }

            roll -= outcrop;
            if (roll < ridge)
            {
                float half = 18f + (r4 * 12f);
                float wide = 3f + (r5 * 2f);
                int height = 5 + (int)Math.Floor(r6 * 2.999f);
                var feature = new GroundFeature(GroundFeatureKind.Ridge, centerU, centerV, half + 4f, angle, half, wide, height, salt)
                {
                    PassA = (r7 * 1.2f) - 0.6f,
                    PassB = half >= 25f ? ((r7 * 1.2f) - 0.6f >= 0f ? -0.55f : 0.55f) : 9f,
                };
                return feature;
            }

            roll -= ridge;
            if (roll < basin)
            {
                float major = 9f + (r4 * 7f);
                float minor = major * (0.8f + (r5 * 0.2f));
                int depth = 3 + (int)Math.Floor(r6 * 1.999f);
                return new GroundFeature(GroundFeatureKind.Basin, centerU, centerV, (1.15f * major) + 1f, angle, major, minor, depth, salt)
                {
                    PassA = Unit(cu, cv, 8) * (float)(Math.PI * 2.0) - (float)Math.PI,
                };
            }

            roll -= basin;
            if (roll < ditch)
            {
                float half = 22f + (r4 * 14f);
                float wide = 2.2f + (r5 * 0.9f);
                float amplitude = 4f + (r6 * 2f);
                return new GroundFeature(GroundFeatureKind.Ditch, centerU, centerV, half + 5f, angle, half, wide, 3, salt)
                {
                    Amplitude = amplitude,
                    Wavelength = 40f + (r7 * 16f),
                    Phase = Unit(cu, cv, 8) * (float)(Math.PI * 2.0),
                    PassA = (Unit(cu, cv, 9) * 1.2f) - 0.6f,
                };
            }

            return null;
        }

        // 놓을 수 있는가: 면 안쪽·이웃 지형물과 겹치지 않음·막힌 열 없음·바닥이 고름.
        private bool Fits(GroundFeature feature, int cu, int cv)
        {
            if (feature.CenterU - feature.Radius < EdgeMargin || feature.CenterV - feature.Radius < EdgeMargin
                || feature.CenterU + feature.Radius > _width - EdgeMargin - 1 || feature.CenterV + feature.Radius > _width - EdgeMargin - 1)
            {
                return false;
            }

            uint mine = Hash(cu, cv, 77);
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        continue;
                    }

                    GroundFeature other = Plan(cu + i, cv + j);
                    if (other == null)
                    {
                        continue;
                    }

                    float du = other.CenterU - feature.CenterU;
                    float dv = other.CenterV - feature.CenterV;
                    float reach = other.Radius + feature.Radius + 1f;
                    // 우선순위가 높은 이웃이 실제로 놓일 때만 양보한다(해시가 엄격히 커지므로 재귀는 끝난다).
                    if (((du * du) + (dv * dv) < reach * reach) && Hash(cu + i, cv + j, 77) > mine
                        && Accepted(cu + i, cv + j) != null)
                    {
                        return false;
                    }
                }
            }

            int centerU = (int)feature.CenterU;
            int centerV = (int)feature.CenterV;
            int reachCells = (int)Math.Ceiling(feature.Radius) + 4;
            int low = int.MaxValue;
            int high = int.MinValue;
            for (int du = -reachCells; du <= reachCells; du += SampleStride)
            {
                for (int dv = -reachCells; dv <= reachCells; dv += SampleStride)
                {
                    if ((du * du) + (dv * dv) > reachCells * reachCells)
                    {
                        continue;
                    }

                    int u = centerU + du;
                    int v = centerV + dv;
                    if (_blocked(u, v))
                    {
                        return false;
                    }

                    int ground = _groundAt(u, v);
                    if (ground <= 0)
                    {
                        return false;
                    }

                    low = Math.Min(low, ground);
                    high = Math.Max(high, ground);
                }
            }

            return high - low <= MaxGroundSpread;
        }

        // ---- 모양

        private static int OffsetOf(GroundFeature f, float du, float dv)
        {
            float cos = (float)Math.Cos(f.Angle);
            float sin = (float)Math.Sin(f.Angle);
            float a = (du * cos) + (dv * sin);
            float b = (-du * sin) + (dv * cos);
            switch (f.Kind)
            {
                case GroundFeatureKind.Outcrop: return OutcropAt(f, a, b);
                case GroundFeatureKind.Ridge: return RidgeAt(f, a, b);
                case GroundFeatureKind.Basin: return BasinAt(f, a, b);
                case GroundFeatureKind.Ditch: return DitchAt(f, a, b);
                default: return 0;
            }
        }

        private static int OutcropAt(GroundFeature f, float a, float b)
        {
            int top = f.Height;
            float ex = a / f.Length;
            float ey = b / f.Width;
            float r = (float)Math.Sqrt((ex * ex) + (ey * ey));
            if (a < 0f && Math.Abs(b) <= 2.5f)
            {
                // 통로: 암반 뒤쪽 가장자리 바깥으로 1블록씩 내려간다. 몸을 가르지 않고 이어 붙여 외딴 조각이 생기지 않는다.
                if (r < 1f)
                {
                    return r > 0.78f || Noise(f.Salt ^ 0x77u, a / 5f, b / 5f) > 0.82f ? top - 1 : top;
                }

                return Math.Max(0, (top - 1) - (int)Math.Floor((r - 1f) * f.Length * 0.85f));
            }

            // 경계 흔들림의 기울기가 반지름 방향 기울기(1/장축)보다 작아야 경계가 한 덩어리로 이어져 외딴 조각이 생기지 않는다.
            float d = r + (0.12f * Warp(f.Salt, a / 10f, b / 10f));
            if (d >= 1f)
            {
                return 0;
            }

            bool shelf = d > 0.78f || Noise(f.Salt ^ 0x77u, a / 5f, b / 5f) > 0.82f;
            return shelf ? top - 1 : top;
        }

        private static int RidgeAt(GroundFeature f, float a, float b)
        {
            float end = f.Length - Math.Abs(a);
            if (end < 0f)
            {
                return 0;
            }

            float half = f.Width * (0.75f + (0.5f * Noise(f.Salt, a / 8f, 3.1f)));
            float across = Math.Abs(b);
            if (across > half + 1.5f)
            {
                return 0;
            }

            int h = Math.Min(f.Height, (int)Math.Floor(end));
            h = Math.Min(h, PassHeight(f, a, f.Length * f.PassA));
            if (f.PassB < 5f)
            {
                h = Math.Min(h, PassHeight(f, a, f.Length * f.PassB));
            }

            if (h <= 0)
            {
                return 0;
            }

            if (across > half)
            {
                return 1;
            }

            return h >= 3 && Noise(f.Salt ^ 0x31u, a / 6f, b / 6f) > 0.85f ? h - 1 : h;
        }

        // 틈: 중심에서 ±2열은 바닥까지 갈라지고 그 밖은 1블록씩 높아진다.
        private static int PassHeight(GroundFeature f, float a, float center)
        {
            return Math.Max(0, (int)Math.Floor(Math.Abs(a - center)) - 2);
        }

        private static int BasinAt(GroundFeature f, float a, float b)
        {
            float ex = a / f.Length;
            float ey = b / f.Width;
            float d = (float)Math.Sqrt((ex * ex) + (ey * ey)) + (0.12f * Warp(f.Salt, a / 14f, b / 14f));
            if (d >= 1f)
            {
                return 0;
            }

            float turn = (float)Math.Atan2(ey, ex) - f.PassA;
            while (turn > Math.PI)
            {
                turn -= (float)(Math.PI * 2.0);
            }

            while (turn < -Math.PI)
            {
                turn += (float)(Math.PI * 2.0);
            }

            if (Math.Abs(turn) < 0.38f)
            {
                // 입구: 테두리에서 안쪽으로 2열에 1블록씩 깊어진다.
                return -Math.Min(f.Height, (int)Math.Floor((1f - d) * f.Length * 0.5f));
            }

            bool uneven = d < 0.45f && Noise(f.Salt ^ 0x55u, a / 5f, b / 5f) > 0.8f;
            return uneven ? -(f.Height - 1) : -f.Height;
        }

        private static int DitchAt(GroundFeature f, float a, float b)
        {
            float end = f.Length - Math.Abs(a);
            if (end < 0f)
            {
                return 0;
            }

            float centre = f.Amplitude * (float)Math.Sin((a * (Math.PI * 2.0) / f.Wavelength) + f.Phase);
            float half = f.Width * (0.85f + (0.3f * Noise(f.Salt, a / 10f, 1.7f)));
            if (Math.Abs(b - centre) > half)
            {
                return 0;
            }

            // 건널목: 가운데 근처 한 곳은 ±1열만 바닥이고 그 밖은 1블록씩 깊어진다.
            int crossing = Math.Max(0, (int)Math.Floor(Math.Abs(a - (f.Length * f.PassA))) - 1);
            return -Math.Min(Math.Min(f.Height, (int)Math.Floor(end)), crossing);
        }

        // ---- 무늬

        private static float Warp(uint salt, float x, float y)
        {
            return (Noise(salt, x, y) - 0.5f) * 2f;
        }

        // 격자 값 노이즈(0~1), 부드러운 보간.
        private static float Noise(uint salt, float x, float y)
        {
            int x0 = (int)Math.Floor(x);
            int y0 = (int)Math.Floor(y);
            float tx = Smooth(x - x0);
            float ty = Smooth(y - y0);
            float a = Lattice(salt, x0, y0);
            float b = Lattice(salt, x0 + 1, y0);
            float c = Lattice(salt, x0, y0 + 1);
            float e = Lattice(salt, x0 + 1, y0 + 1);
            float near = a + ((b - a) * tx);
            float far = c + ((e - c) * tx);
            return near + ((far - near) * ty);
        }

        private static float Lattice(uint salt, int x, int y)
        {
            unchecked
            {
                uint h = salt;
                h ^= (uint)x * 0x27D4EB2Du;
                h = (h ^ (h >> 15)) * 0x85EBCA6Bu;
                h ^= (uint)y * 0x165667B1u;
                h = (h ^ (h >> 13)) * 0xC2B2AE35u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }

        private static float Smooth(float t)
        {
            return t * t * (3f - (2f * t));
        }

        private float Unit(int cu, int cv, int channel)
        {
            return (Hash(cu, cv, channel) & 0xFFFFFF) / 16777215f;
        }

        private uint Hash(int cu, int cv, int channel)
        {
            unchecked
            {
                uint h = _seed ^ ((uint)channel * 0x9E3779B1u);
                h ^= (uint)cu * 0x27D4EB2Du;
                h = (h ^ (h >> 15)) * 0x85EBCA6Bu;
                h ^= (uint)cv * 0x165667B1u;
                h = (h ^ (h >> 13)) * 0xC2B2AE35u;
                return h ^ (h >> 16);
            }
        }

        private static long Key(int cu, int cv)
        {
            return ((long)cu << 32) | (uint)cv;
        }

        private static int FloorDiv(int value, int divisor)
        {
            int q = value / divisor;
            return (value % divisor != 0 && (value < 0)) ? q - 1 : q;
        }
    }
}
