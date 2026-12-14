using System;

namespace CUBE.World
{
    /// <summary>
    /// 넓은 평지에 얹는 중간 스케일 완만한 오르내림(둔덕·언덕·움푹, 몇 블록 높이). 원본 지형은 바꾸지 않고 읽는 높이만 더한다
    /// (<see cref="DetailSurface.HeightFilter"/>). 인접한 두 열의 높이 차가 1블록을 넘지 않아 걸어서 오를 수 있다(<see cref="FaceWalker"/> 의 오르기 한계).
    /// 규칙: ① 원래 지형의 단차 칸·물·굴 입구·모서리 띠처럼 "멈춤" 칸에서는 0 이고, 멈춤 칸에서 멀어질수록 서서히 커진다.
    /// ② 무늬는 열 좌표의 부드러운 노이즈라 이웃 열끼리 이어진다. PROVISIONAL(확정 아님): 크기·높이는 시험값이다.
    /// </summary>
    public sealed class GroundSwell
    {
        /// <summary>최대 높이(블록). 군계별 배율을 곱한다.</summary>
        public const float Amplitude = 7f;

        /// <summary>멈춤 칸에서 이만큼(열) 떨어지면 높낮이가 다 자란다.</summary>
        public const int Ramp = 24;

        // PROVISIONAL(확정 아님): 큰 덩어리와 중간 덩어리 크기(열)·비중.
        private const float LargeCell = 26f;
        private const float MediumCell = 14f;
        private const float MediumWeight = 0.3f;
        private const float Gain = 2.6f;

        private readonly uint _seed;

        /// <param name="seed">면마다 다른 무늬가 나오도록 면 정보를 섞은 시드.</param>
        public GroundSwell(int seed)
        {
            _seed = unchecked((uint)seed * 0x9E3779B1u) ^ 0x2C1B3C6Du;
        }

        /// <summary>열 (u, v) 의 무늬 값(-1~1). 원래 지형과 무관하다.</summary>
        public float FieldAt(int u, int v)
        {
            float n = (Noise(u / LargeCell, v / LargeCell, 0u) * (1f - MediumWeight)) + (Noise(u / MediumCell, v / MediumCell, 0x68E31DA4u) * MediumWeight);
            return Math.Max(-1f, Math.Min(1f, (n - 0.5f) * Gain));
        }

        /// <summary>
        /// 열의 높이에 더할 블록 수. <paramref name="distanceToStop"/> 은 가장 가까운 멈춤 칸까지의 거리(열, 멈춤 칸 자신은 0),
        /// <paramref name="scale"/> 은 군계 배율이다.
        /// </summary>
        public int OffsetAt(int u, int v, int distanceToStop, float scale)
        {
            float grow = Math.Max(0f, Math.Min(1f, (distanceToStop - 1) / (float)(Ramp - 1)));
            return (int)Math.Round(Amplitude * scale * FieldAt(u, v) * grow, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 멈춤 칸(true)까지의 체비쇼프 거리(8방향 한 걸음 = 1)를 구한다. <paramref name="cap"/> 이상은 cap 으로 자른다.
        /// 값은 <paramref name="width"/> × <paramref name="height"/> 격자를 u 가 바깥, v 가 안쪽인 한 줄로 편 순서다.
        /// </summary>
        public static int[] StopDistances(bool[] stop, int width, int height, int cap)
        {
            var d = new int[width * height];
            for (int i = 0; i < d.Length; i++)
            {
                d[i] = stop[i] ? 0 : cap;
            }

            // 앞으로 한 번, 뒤로 한 번 훑는 체비쇼프 거리 변환(이웃 8칸, 한 걸음 = 1).
            for (int u = 0; u < width; u++)
            {
                for (int v = 0; v < height; v++)
                {
                    int best = d[(u * height) + v];
                    best = Math.Min(best, Neighbour(d, u - 1, v - 1, width, height, cap) + 1);
                    best = Math.Min(best, Neighbour(d, u - 1, v, width, height, cap) + 1);
                    best = Math.Min(best, Neighbour(d, u - 1, v + 1, width, height, cap) + 1);
                    best = Math.Min(best, Neighbour(d, u, v - 1, width, height, cap) + 1);
                    d[(u * height) + v] = best;
                }
            }

            for (int u = width - 1; u >= 0; u--)
            {
                for (int v = height - 1; v >= 0; v--)
                {
                    int best = d[(u * height) + v];
                    best = Math.Min(best, Neighbour(d, u + 1, v + 1, width, height, cap) + 1);
                    best = Math.Min(best, Neighbour(d, u + 1, v, width, height, cap) + 1);
                    best = Math.Min(best, Neighbour(d, u + 1, v - 1, width, height, cap) + 1);
                    best = Math.Min(best, Neighbour(d, u, v + 1, width, height, cap) + 1);
                    d[(u * height) + v] = Math.Min(best, cap);
                }
            }

            return d;
        }

        private static int Neighbour(int[] d, int u, int v, int width, int height, int cap)
        {
            return u < 0 || v < 0 || u >= width || v >= height ? cap : d[(u * height) + v];
        }

        // 격자 값 노이즈(0~1), 부드러운 보간.
        private float Noise(float x, float y, uint salt)
        {
            int x0 = (int)Math.Floor(x);
            int y0 = (int)Math.Floor(y);
            float tx = Smooth(x - x0);
            float ty = Smooth(y - y0);
            float a = Lattice(x0, y0, salt);
            float b = Lattice(x0 + 1, y0, salt);
            float c = Lattice(x0, y0 + 1, salt);
            float e = Lattice(x0 + 1, y0 + 1, salt);
            float near = a + ((b - a) * tx);
            float far = c + ((e - c) * tx);
            return near + ((far - near) * ty);
        }

        private float Lattice(int x, int y, uint salt)
        {
            unchecked
            {
                uint h = _seed ^ salt;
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
    }
}
