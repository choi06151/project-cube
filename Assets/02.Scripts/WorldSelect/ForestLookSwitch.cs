namespace CUBE.WorldSelect
{
    /// <summary>
    /// 숲 군계 퀄리티 업(2026-12-20) 전후 비교 스위치. 켜면 숲 나무를 층층 수관·다양한 수형으로, 숲 바닥에 잎 사이 빛 얼룩을 쓴다.
    /// 끄면 이전 모습이다(나무는 다시 입장해야 반영). 디렉터가 채택하면 스위치째 제거한다. PROVISIONAL(확정 아님).
    /// </summary>
    public static class ForestLookSwitch
    {
        /// <summary>숲 퀄리티 업을 쓸지. 기본 켬.</summary>
        public static bool Enabled { get; set; } = true;
    }
}
