namespace CUBE.World
{
    /// <summary>수정 광맥 점등: 타격 지점에서 가까운 광맥 칸부터 차례로 켜진다. 순수 계산.</summary>
    public static class VeinChain
    {
        /// <summary>광맥 한 칸이 켜지는 간격(초 / 칸).</summary>
        public const float SecondsPerCell = 0.05f;

        /// <summary>타격 뒤 <paramref name="elapsed"/>초에 점등된 광맥 칸 수(거리 순서).</summary>
        public static int LitCount(int veinLength, float elapsed)
        {
            if (veinLength <= 0 || elapsed <= 0f)
            {
                return 0;
            }

            return System.Math.Min(veinLength, (int)(elapsed / SecondsPerCell));
        }

        /// <summary>벡터(dx, dz)를 법선(nx, nz, 단위 길이)이 있는 거울면에서 반사한 방향.</summary>
        public static (float X, float Z) Reflect(float dx, float dz, float nx, float nz)
        {
            float dot = (dx * nx) + (dz * nz);
            return (dx - (2f * dot * nx), dz - (2f * dot * nz));
        }
    }
}
