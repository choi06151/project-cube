using System;

namespace CUBE.World
{
    /// <summary>
    /// 넓은 평지에 1블록 둔덕·움푹을 얹는 지면 높낮이. 원본 지형 데이터는 바꾸지 않고 읽는 높이만 거른다(<see cref="DetailSurface.HeightFilter"/>).
    /// 디렉터 결정(2026-12-12): 높낮이는 1블록까지(걸어서 넘는 높이)라 길을 막지 않는다.
    /// 규칙: ① 둔덕(+1)과 움푹(-1)은 서로 맞닿지 않는다 ② 원래 높이가 둘레 3×3 에서 모두 같은 평지 열만 바꾼다(기존 단차는 그대로)
    /// ③ 둘레에 같은 종류가 2칸 이상 있어야 남겨 점처럼 흩어지지 않는다.
    /// </summary>
    public sealed class GroundRelief
    {
        // PROVISIONAL(확정 아님): 덩어리 크기(블록)와 둔덕·움푹 문턱. 0.5 근처가 평지다. 2026-12-14 배경 품질로 둔덕·움푹을 조금 늘렸다(0.63/0.35 → 0.60/0.37).
        private const float LargeCell = 11f;
        private const float SmallCell = 4.5f;
        private const float SmallWeight = 0.35f;
        private const float BumpCut = 0.59f;
        private const float DipCut = 0.39f;

        private readonly uint _seed;

        /// <param name="seed">면마다 다른 무늬가 나오도록 면 정보를 섞은 시드.</param>
        public GroundRelief(int seed)
        {
            _seed = unchecked((uint)seed * 0x9E3779B1u) ^ 0x5BD1E995u;
        }

        /// <summary>열 (u, v) 의 높낮이(-1 움푹, 0 평지, +1 둔덕). 원래 지형과 무관한 무늬 값이다.</summary>
        public int OffsetAt(int u, int v)
        {
            int kind = RawKind(u, v);
            if (kind == 0 || SameKindNeighbours(u, v, kind) < 2)
            {
                return 0;
            }

            if (kind < 0)
            {
                // 둔덕이 될 수 있는 칸 옆의 움푹은 지운다(둔덕→움푹 2블록 단차 방지).
                for (int du = -1; du <= 1; du++)
                {
                    for (int dv = -1; dv <= 1; dv++)
                    {
                        if (RawKind(u + du, v + dv) > 0)
                        {
                            return 0;
                        }
                    }
                }
            }

            return kind;
        }

        /// <summary>
        /// 원래 높이 <paramref name="raw"/> 에 높낮이를 얹은 높이. 지면이 없거나 제외된 열, 둘레 3×3 의 원래 높이가 고르지 않은 열은 그대로다.
        /// </summary>
        /// <param name="rawAt">이웃 열의 원래 높이.</param>
        /// <param name="excluded">높낮이를 넣지 않을 열(물가·모서리 띠·굴 입구·건물 자리 등).</param>
        public int Apply(int u, int v, int raw, Func<int, int, int> rawAt, Func<int, int, bool> excluded)
        {
            if (raw <= 0 || excluded(u, v))
            {
                return raw;
            }

            int offset = OffsetAt(u, v);
            if (offset == 0)
            {
                return raw;
            }

            for (int du = -1; du <= 1; du++)
            {
                for (int dv = -1; dv <= 1; dv++)
                {
                    if ((du != 0 || dv != 0) && rawAt(u + du, v + dv) != raw)
                    {
                        return raw;
                    }
                }
            }

            return raw + offset;
        }

        private int SameKindNeighbours(int u, int v, int kind)
        {
            int same = 0;
            same += RawKind(u + 1, v) == kind ? 1 : 0;
            same += RawKind(u - 1, v) == kind ? 1 : 0;
            same += RawKind(u, v + 1) == kind ? 1 : 0;
            same += RawKind(u, v - 1) == kind ? 1 : 0;
            return same;
        }

        private int RawKind(int u, int v)
        {
            float n = (Noise(u / LargeCell, v / LargeCell, 0u) * (1f - SmallWeight)) + (Noise(u / SmallCell, v / SmallCell, 0x68E31DA4u) * SmallWeight);
            return n > BumpCut ? 1 : n < DipCut ? -1 : 0;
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
            float d = Lattice(x0 + 1, y0 + 1, salt);
            float near = a + ((b - a) * tx);
            float far = c + ((d - c) * tx);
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
