namespace CUBE.Combat
{
    /// <summary>플레이어의 주무기 칸. 맨손으로 시작하고 한 번에 하나만 든다.</summary>
    public sealed class WeaponSlot
    {
        // PROVISIONAL(확정 아님)
        public const float PickUpDistance = 1.2f;

        public Weapon Current { get; private set; } = Weapon.BareHands;

        public bool IsArmed => Current != Weapon.BareHands;

        /// <summary>가까우면 든다. 들고 있던 무기는 <paramref name="dropped"/> 로 돌려줘 바닥에 놓게 한다(맨손이었으면 null).</summary>
        public bool TryPickUp(Weapon weapon, float distance, out Weapon dropped)
        {
            dropped = null;
            if (weapon == null || distance > PickUpDistance)
            {
                return false;
            }

            dropped = IsArmed ? Current : null;
            Current = weapon;
            return true;
        }

        public void Clear()
        {
            Current = Weapon.BareHands;
        }
    }
}
