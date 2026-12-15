namespace CUBE.Combat
{
    /// <summary>플레이어의 주무기 칸. 맨손으로 시작하고 한 번에 하나만 든다. 무기는 닳지 않는다(내구도 폐기 2026-12-15).</summary>
    public sealed class WeaponSlot
    {
        // PROVISIONAL(확정 아님)
        public const float PickUpDistance = 1.2f;

        public Weapon Current { get; private set; } = Weapon.BareHands;

        public bool IsArmed => Current != Weapon.BareHands;

        /// <summary>감긴 줄돌처럼 회수형 무기가 날아가고 있어 다음 투척을 기다리는 중인가.</summary>
        public bool IsAwaitingReturn { get; private set; }

        /// <summary>무기 교체 시 증가하는 세대 번호. 교체 뒤 늦게 돌아온 회수형 무기가 현재 무기를 덮어쓰지 않게 막는다.</summary>
        public int ThrowGeneration { get; private set; }

        /// <summary>투척 무기를 던진다. 회수형은 돌아올 때까지 잠기고, 나머지는 손에 남는다.</summary>
        public bool TryConsumeThrow(out Weapon thrown, out int generation) => TryConsumeThrow(out thrown, out generation, false, false);

        /// <summary>
        /// 던진다. 진화한 무기는 회수형처럼 돌아올 때까지 기다리거나(<paramref name="awaitReturn"/>) 손에 남는다.
        /// <paramref name="keepInHand"/> 는 기존 호출과 맞추려고 남겨 둔 값이다(회수형이 아니면 어차피 손에 남는다).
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

            if (awaitReturn || Current.ConsumeKind == WeaponConsumeKind.Returnable)
            {
                IsAwaitingReturn = true;
            }

            return true;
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
            dropped = null;
            if (weapon == null || distance > PickUpDistance)
            {
                return false;
            }

            if (IsArmed)
            {
                dropped = Current;
            }

            Current = weapon;
            IsAwaitingReturn = false;
            ThrowGeneration++;
            return true;
        }

        public void Clear()
        {
            Current = Weapon.BareHands;
            IsAwaitingReturn = false;
            ThrowGeneration++;
        }
    }
}
