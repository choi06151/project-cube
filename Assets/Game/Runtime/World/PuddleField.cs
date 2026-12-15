using System;

namespace CUBE.World
{
    /// <summary>
    /// 비 웅덩이 칸 판정. 셰이더(<c>VoxelDioramaGraytail.shader</c> 의 <c>PuddleAt</c>)와 같은 노이즈·문턱을 그대로 옮겨,
    /// 화면에 보이는 웅덩이와 발밑 판정이 같은 칸을 가리키게 한다. 셰이더를 고치면 여기도 같이 고친다.
    /// 부동소수 오차로 경계 칸이 한 칸 어긋날 수 있다(게임 규칙상 허용).
    /// </summary>
    public static class PuddleField
    {
        /// <summary>흠뻑 젖었을 때(젖음 1) 웅덩이가 되는 노이즈 문턱. 셰이더의 0.23 과 같다.</summary>
        public const float MaxCut = 0.23f;

        /// <summary>
        /// 면 평면 좌표 (<paramref name="u"/>, <paramref name="v"/>) 의 칸이 웅덩이인가.
        /// </summary>
        /// <param name="u">면 오른쪽 축 좌표(월드).</param>
        /// <param name="v">면 앞쪽 축 좌표(월드).</param>
        /// <param name="cellStep">칸 크기(셰이더 <c>_VoxelStep</c>).</param>
        /// <param name="wetness">전역 젖음 0~1.</param>
        public static bool Contains(float u, float v, float cellStep, float wetness)
        {
            float wet = Math.Min(1f, Math.Max(0f, wetness));
            if (wet <= 0.001f || cellStep <= 0.0001f)
            {
                return false;
            }

            float cut = MaxCut * wet;
            float cx = (MathF.Floor(u / cellStep) + 0.5f) * cellStep;
            float cz = (MathF.Floor(v / cellStep) + 0.5f) * cellStep;
            float noise = (ValueNoise((cx * 0.12f) + 19.1f, (cz * 0.12f) + 19.1f) * 0.7f)
                + (ValueNoise((cx * 0.41f) + 2.9f, (cz * 0.41f) + 2.9f) * 0.3f);
            return noise <= cut;
        }

        private static float Frac(float x)
        {
            return x - MathF.Floor(x);
        }

        // 셰이더 GtHash21.
        private static float Hash(float x, float y)
        {
            float px = Frac(x * 123.34f);
            float py = Frac(y * 456.21f);
            float d = (px * (px + 45.32f)) + (py * (py + 45.32f));
            px += d;
            py += d;
            return Frac(px * py);
        }

        // 셰이더 GtValueNoise.
        private static float ValueNoise(float x, float y)
        {
            float ix = MathF.Floor(x);
            float iy = MathF.Floor(y);
            float fx = x - ix;
            float fy = y - iy;
            fx = fx * fx * (3f - (2f * fx));
            fy = fy * fy * (3f - (2f * fy));
            float a = Hash(ix, iy);
            float b = Hash(ix + 1f, iy);
            float c = Hash(ix, iy + 1f);
            float d = Hash(ix + 1f, iy + 1f);
            float top = a + ((b - a) * fx);
            float bottom = c + ((d - c) * fx);
            return top + ((bottom - top) * fy);
        }
    }
}
