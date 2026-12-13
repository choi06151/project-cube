namespace CUBE.Combat
{
    /// <summary>일반 적에 덧씌우는 변이(docs/design/적-도감-개편.md "변이 · 10종").</summary>
    public enum EnemyMutation
    {
        None,

        /// <summary>불타는.</summary>
        Burning,

        /// <summary>얼어붙은.</summary>
        Frozen,

        /// <summary>맹독.</summary>
        Toxic,

        /// <summary>번개.</summary>
        Lightning,

        /// <summary>거대: 체력이 훨씬 많고 밀리지 않는다.</summary>
        Giant,

        /// <summary>분열.</summary>
        Splitting,

        /// <summary>쾌속: 이동과 공격이 빠르고 체력은 적다.</summary>
        Swift,

        /// <summary>방패: 보호막 한 겹.</summary>
        Shielded,

        /// <summary>치유.</summary>
        Healing,

        /// <summary>그림자.</summary>
        Shadow,
    }
}
