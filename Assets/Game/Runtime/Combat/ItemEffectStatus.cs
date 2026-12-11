namespace CUBE.Combat
{
    /// <summary>카탈로그 항목의 효과가 실제 전투에서 어디까지 작동하는가.</summary>
    public enum ItemEffectStatus
    {
        /// <summary>효과 미구현: 획득·보유만 된다.</summary>
        NotImplemented = 0,

        /// <summary>연결 미확인: 값은 계산되지만 전투에서 그 값을 쓰는 곳이 없다.</summary>
        NotConnected = 1,

        /// <summary>실제 조건을 충족하면 발동한다.</summary>
        Implemented = 2,
    }
}
