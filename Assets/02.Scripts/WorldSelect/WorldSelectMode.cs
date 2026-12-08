namespace CUBE.WorldSelect
{
    /// <summary>월드 선택 장면의 화면 단계.</summary>
    public enum WorldSelectMode
    {
        /// <summary>큐브 전체를 보며 층을 돌린다.</summary>
        Overview,

        /// <summary>슬롯으로 확대하는 중.</summary>
        ZoomingIn,

        /// <summary>슬롯 안(상세 지면)을 걷는 중.</summary>
        InSlot,

        /// <summary>큐브로 돌아가는 중.</summary>
        ZoomingOut,
    }
}
