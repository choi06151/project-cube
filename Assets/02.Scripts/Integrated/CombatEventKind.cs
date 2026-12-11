namespace CUBE.Integrated
{
    /// <summary>전투에서 실제로 일어난 일의 종류.</summary>
    public enum CombatEventKind
    {
        /// <summary>플레이어 공격이 적에게 적중.</summary>
        Hit,

        /// <summary>누적 아이템 효과 발동.</summary>
        Item,

        /// <summary>플레이어 체력 변화.</summary>
        Player,

        /// <summary>줍기·장착·소모·획득.</summary>
        Gear,

        /// <summary>작업장 조작(소환·재시작 등).</summary>
        Workshop,
    }
}
