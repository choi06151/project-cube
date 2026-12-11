namespace CUBE.World
{
    /// <summary>말불버섯 포자 연막과 비 날씨 침강. 순수 계산.</summary>
    public static class SporeCloud
    {
        /// <summary>맑은 날 연막 반경(칸).</summary>
        public const float BaseRadius = 6f;

        /// <summary>날씨에 따른 연막 반경. 비에는 포자가 가라앉아 0.</summary>
        public static float Radius(WeatherKind weather)
        {
            return weather == WeatherKind.Rain ? 0f : BaseRadius;
        }

        /// <summary>연막이 시야를 가리는 정도(0 ~ 1): 중심에서 1, 가장자리 0.</summary>
        public static float Density(float distance, WeatherKind weather)
        {
            float radius = Radius(weather);
            return radius <= 0f ? 0f : System.Math.Max(0f, 1f - (distance / radius));
        }
    }
}
