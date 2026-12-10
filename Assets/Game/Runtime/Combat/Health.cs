using System;

namespace CUBE.Combat
{
    /// <summary>체력. 0 이 되면 사망이며 되살아나지 않는다.</summary>
    public sealed class Health
    {
        public Health(int max)
        {
            if (max <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(max));
            }

            Max = max;
            Current = max;
        }

        public int Max { get; }

        public int Current { get; private set; }

        public bool IsDead => Current == 0;

        /// <summary>피해를 적용했으면 true. 이미 죽었거나 0 이하 피해면 false.</summary>
        public bool TryDamage(int amount)
        {
            if (amount <= 0 || IsDead)
            {
                return false;
            }

            Current = Math.Max(0, Current - amount);
            return true;
        }

        /// <summary>잃은 체력을 회복한다. 이미 최대 체력이거나 죽었으면 false.</summary>
        public bool TryHeal(int amount)
        {
            if (amount <= 0 || IsDead || Current >= Max)
            {
                return false;
            }

            Current = Math.Min(Max, Current + amount);
            return true;
        }
    }
}
