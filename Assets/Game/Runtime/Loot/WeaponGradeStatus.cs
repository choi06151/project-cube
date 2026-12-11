namespace CUBE.Loot
{
    /// <summary>현재 주무기 ID에 등급을 붙일 수 있는지. 등급이 없으면 등급선을 그리지 않는다.</summary>
    public enum WeaponGradeStatus
    {
        /// <summary>맨손이거나 목록에 없는 ID.</summary>
        NotAWeapon,

        /// <summary>군계 전용 무기라 개편안 표의 등급이 있다.</summary>
        Assigned,

        /// <summary>공용 9종: 개편안에 등급이 정해지지 않았다.</summary>
        CommonUndecided,
    }
}
