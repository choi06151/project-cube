namespace CUBE.Loot
{
    /// <summary>현재 주무기 ID에 등급을 붙일 수 있는지. 등급이 없으면 등급선을 그리지 않는다.</summary>
    public enum WeaponGradeStatus
    {
        /// <summary>맨손이거나 목록에 없는 ID.</summary>
        NotAWeapon,

        /// <summary>개편 54종과 같은 무기로 확인되어 등급이 있다.</summary>
        Assigned,

        /// <summary>공용 9종: 개편안에 등급이 정해지지 않았다.</summary>
        CommonUndecided,

        /// <summary>기존 군계 무기 중 개편 54종과 같은 무기로 확인되지 않은 것(구 ID 미매핑).</summary>
        Unmapped,
    }
}
