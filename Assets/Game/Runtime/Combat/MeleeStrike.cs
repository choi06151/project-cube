using System;

namespace CUBE.Combat
{
    /// <summary>플레이어 근접 공격 한 번의 타격 시점과 범위(전투 시험용).</summary>
    public sealed class MeleeStrike
    {
        private bool _struck;

        /// <summary>이번 프레임에 타격을 적용해야 하면 true. 휘두르기 한 번에 한 번만 true 다.</summary>
        public bool Update(bool swinging, int frame, int strikeFrame)
        {
            if (!swinging)
            {
                _struck = false;
                return false;
            }

            if (_struck || frame < strikeFrame)
            {
                return false;
            }

            _struck = true;
            return true;
        }

        /// <summary>대상 원이 부채꼴(거리·반각) 안에 있는가.</summary>
        public static bool InArc(
            CombatVector origin, CombatVector facing, float range, float halfAngleDegrees, CombatVector target, float targetRadius)
        {
            CombatVector to = target - origin;
            float distance = to.Length;
            if (distance - targetRadius > range)
            {
                return false;
            }

            return distance <= targetRadius
                || CombatVector.Dot(to.Normalized, facing.Normalized) >= (float)Math.Cos(halfAngleDegrees * Math.PI / 180.0);
        }
    }
}
