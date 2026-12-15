namespace CUBE.Combat
{
    /// <summary>주무기의 던지는 방식(docs/design/주무기-도감.md). 내구도·소모는 없다(2026-12-15 폐기).</summary>
    public enum WeaponConsumeKind
    {
        /// <summary>근접 무기와 맨손.</summary>
        None = 0,

        /// <summary>투척: 던져도 손에 남는다.</summary>
        Thrown = 2,

        /// <summary>회수: 던진 물체가 돌아와야 다시 던진다(감긴 줄돌).</summary>
        Returnable = 3,

        /// <summary>발사: 활·총처럼 손에 남고 화살처럼 난다.</summary>
        Launched = 4,
    }
}
