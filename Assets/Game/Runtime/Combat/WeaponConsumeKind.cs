namespace CUBE.Combat
{
    /// <summary>주무기의 소모 규칙(docs/design/주무기-도감.md).</summary>
    public enum WeaponConsumeKind
    {
        /// <summary>소모 없음(맨손).</summary>
        None = 0,

        /// <summary>적중 마모: 한 동작에 여럿 맞혀도 1만 닳고, 헛스윙은 닳지 않는다.</summary>
        HitWear = 1,

        /// <summary>일회 투척: 손을 떠나는 순간 소비되어 맨손으로 돌아간다.</summary>
        SingleThrow = 2,

        /// <summary>무마모·회수: 던진 물체가 돌아와야 다시 던진다(감긴 줄돌).</summary>
        Returnable = 3,

        /// <summary>발사 마모: 활·총처럼 손에 남고, 빗나가도 한 발마다 1 닳는다.</summary>
        ShotWear = 4,
    }
}
