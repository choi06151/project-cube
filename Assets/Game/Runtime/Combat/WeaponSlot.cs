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

        /// <summary>남은 내구도. 닳지 않는 무기(맨손·일회 투척·무마모 회수)는 0.</summary>
        public int Durability { get; private set; }

        /// <summary>HUD 내구도 막대 비율(0~1). 막대를 숨겨야 하는 무기는 음수.</summary>
        public float DurabilityFraction => Wears(Current)
            ? (float)Durability / Current.MaxDurability
            : -1f;

        /// <summary>감긴 줄돌처럼 회수형 무기가 날아가고 있어 다음 투척을 기다리는 중인가.</summary>
        public bool IsAwaitingReturn { get; private set; }

        /// <summary>무기 교체 시 증가하는 세대 번호. 교체 뒤 늦게 돌아온 회수형 무기가 현재 무기를 덮어쓰지 않게 막는다.</summary>
        public int ThrowGeneration { get; private set; }

        /// <summary>새 휘두름이 시작될 때 호출한다.</summary>
        public void BeginSwing()
        {
            _wornThisSwing = false;
        }

        /// <summary>이번 휘두름이 무언가를 맞혔다. 그 때문에 부러졌으면 true.</summary>
        public bool RegisterHit()
        {
            // 한 번 휘둘러 여럿을 맞혀도 1 만 닳는다. 헛스윙은 호출되지 않아 닳지 않는다.
            if (_wornThisSwing || Current.ConsumeKind != WeaponConsumeKind.HitWear || Current.MaxDurability <= 0)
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

        /// <summary>투척 무기를 던진다. 일회 투척과 마지막 발을 쏜 발사형은 즉시 맨손이 되고, 회수형은 돌아올 때까지 잠긴다.</summary>
        public bool TryConsumeThrow(out Weapon thrown, out int generation) => TryConsumeThrow(out thrown, out generation, false, false);

        /// <summary>
        /// 던진다. 진화한 무기는 손에 남거나(<paramref name="keepInHand"/>, 끝없이 나오는 돌) 회수형처럼 돌아올 때까지 기다린다(<paramref name="awaitReturn"/>).
        /// </summary>
        public bool TryConsumeThrow(out Weapon thrown, out int generation, bool keepInHand, bool awaitReturn)
        {
            thrown = null;
            generation = ThrowGeneration;
            if (Current.AttackKind != WeaponAttackKind.Throw || IsAwaitingReturn)
            {
                return false;
            }

            thrown = Current;
            if (keepInHand)
            {
                return true;
            }

            if (awaitReturn)
            {
                IsAwaitingReturn = true;
                return true;
            }

            if (Current.ConsumeKind == WeaponConsumeKind.HitWear)
            {
                // 거꾸로 뜨는 등대: 닻을 던지는 것은 공짜고 거둘 때 맞히면 닳는다(RegisterHit).
                return true;
            }

            if (Current.ConsumeKind == WeaponConsumeKind.ShotWear && --Durability > 0)
            {
                return true;
            }

            if (Current.ConsumeKind == WeaponConsumeKind.SingleThrow || Current.ConsumeKind == WeaponConsumeKind.ShotWear)
            {
                Current = Weapon.BareHands;
                Durability = 0;
                ThrowGeneration++;
                return true;
            }

            if (Current.ConsumeKind == WeaponConsumeKind.Returnable)
            {
                IsAwaitingReturn = true;
                generation = ThrowGeneration;
                return true;
            }

            return false;
        }

        /// <summary>회수형 무기가 손으로 돌아왔다. 그 사이 무기를 바꿨다면 무시한다.</summary>
        public void CompleteReturn(int generation)
        {
            if (generation == ThrowGeneration && IsAwaitingReturn)
            {
                IsAwaitingReturn = false;
            }
        }

        /// <summary>가까우면 든다. 들고 있던 무기는 <paramref name="dropped"/> 로 돌려줘 바닥에 놓게 한다(맨손이었으면 null).</summary>
        public bool TryPickUp(Weapon weapon, float distance, out Weapon dropped)
        {
            return TryPickUp(weapon, distance, -1, out dropped, out _);
        }

        /// <summary>잔여 내구도를 보존하며 무기를 교체한다.</summary>
        public bool TryPickUp(Weapon weapon, float distance, int incomingDurability, out Weapon dropped, out int droppedDurability)
        {
            dropped = null;
            droppedDurability = 0;
            if (weapon == null || distance > PickUpDistance)
            {
                return false;
            }

            if (IsArmed)
            {
                dropped = Current;
                droppedDurability = Durability;
            }

            Current = weapon;
            Durability = Wears(weapon)
                ? (incomingDurability > 0 && incomingDurability <= weapon.MaxDurability ? incomingDurability : weapon.MaxDurability)
                : 0;
            IsAwaitingReturn = false;
            ThrowGeneration++;
            _wornThisSwing = false;
            return true;
        }

        public void Clear()
        {
            Current = Weapon.BareHands;
            Durability = 0;
            IsAwaitingReturn = false;
            ThrowGeneration++;
        }

        private static bool Wears(Weapon weapon)
        {
            return weapon.MaxDurability > 0
                && (weapon.ConsumeKind == WeaponConsumeKind.HitWear || weapon.ConsumeKind == WeaponConsumeKind.ShotWear);
        }
    }
}
