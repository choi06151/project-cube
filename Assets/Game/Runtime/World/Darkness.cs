using System;

namespace CUBE.World
{
    /// <summary>
    /// 장소의 밝기와 어둠 판정(PRD 2026-12-14: 일반 적은 어두운 장소에서만 새로 등장한다).
    /// 어둠 기준은 미정이며 아래 값은 시험값이다.
    /// </summary>
    public static class Darkness
    {
        // PROVISIONAL(확정 아님): 이 밝기 미만이면 어둡다.
        public const float DarkThreshold = 0.35f;

        // PROVISIONAL(확정 아님): 장소별 하늘빛 투과율과 동굴 밝기.
        private const float LightCanopyTransmit = 0.7f;
        private const float DenseCanopyTransmit = 0.25f;
        private const float CaveLight = 0.05f;

        /// <summary>하늘빛(0~1)과 장소 가림으로 정한 밝기(0~1).</summary>
        public static float LightAt(float daylight, PlaceCover cover)
        {
            float sky = Math.Clamp(daylight, 0f, 1f);
            switch (cover)
            {
                case PlaceCover.Cave:
                    return CaveLight;
                case PlaceCover.DenseCanopy:
                    return sky * DenseCanopyTransmit;
                case PlaceCover.LightCanopy:
                    return sky * LightCanopyTransmit;
                default:
                    return sky;
            }
        }

        /// <summary>어두운 장소인가(일반 적 자연 생성 후보).</summary>
        public static bool IsDark(float daylight, PlaceCover cover) => LightAt(daylight, cover) < DarkThreshold;
    }
}
