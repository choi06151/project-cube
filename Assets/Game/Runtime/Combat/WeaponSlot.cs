namespace CUBE.Combat
{
    /// <summary>플레이어의 주무기 칸. 맨손으로 시작하고 한 번에 하나만 든다.</summary>
    public sealed class WeaponSlot
    {
        // PROVISIONAL(확정 아님)
        public const float PickUpDistance = 1.2f;

        private bool _wornThisSwing;

        public Weapon Current { get; private set; } = Weapon.BareHands;

        public bool IsArmed => Current != Weapon.BareHands;

        /// <summary>남은 내구도. 닳지 않는 무기(맨손)는 0.</summary>
        public int Durability { get; private set; }

        /// <summary>새 휘두름이 시작될 때 호출한다.</summary>
        public void BeginSwing()
        {
            _wornThisSwing = false;
        }

        /// <summary>이번 휘두름이 무언가를 맞혔다. 그 때문에 부러졌으면 true.</summary>
        public bool RegisterHit()
        {
            // 한 번 휘둘러 여럿을 맞혀도 1 만 닳는다. 헛스윙은 호출되지 않아 닳지 않는다.
            if (_wornThisSwing || Current.MaxDurability <= 0)
            {
                return false;
            }

            _wornThisSwing = true;
            if (--Durability > 0)
            {
                return false;
            }

            Current = Weapon.BareHands;
            return true;
        }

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
            Durability = weapon.MaxDurability;
            _wornThisSwing = false;
            return true;
        }

        public void Clear()
        {
            Current = Weapon.BareHands;
            Durability = 0;
        }
    }
}
