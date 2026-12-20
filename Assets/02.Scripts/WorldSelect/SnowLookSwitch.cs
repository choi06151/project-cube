namespace CUBE.WorldSelect
{
    /// <summary>
    /// 설원 군계 퀄리티 업(2026-12-20) 전후 비교 스위치. 켜면 설원 바닥에 눈더미·바람 쓸린 가루눈·드러난 언 흙 지대와 반짝임을 쓴다.
    /// 끄면 이전 모습이다. 디렉터가 채택하면 스위치째 제거한다. PROVISIONAL(확정 아님).
    /// </summary>
    public static class SnowLookSwitch
    {
        /// <summary>설원 퀄리티 업을 쓸지. 기본 켬.</summary>
        public static bool Enabled { get; set; } = true;
    }
}
