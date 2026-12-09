using System;
using CUBE.Player;

namespace CUBE.Combat
{
    /// <summary>지면 방향을 아이소메트릭 화면의 4방향으로 바꾼다(2D 외형용). 판정에는 쓰지 않는다.</summary>
    public static class ScreenFacing
    {
        // PROVISIONAL(확정 아님): 대각선 근처에서 그림이 깜빡이지 않게 두는 여유.
        private const float Hysteresis = 0.1f;
        private const float Diagonal = 0.70710677f;

        public static PlayerFacing Choose(CombatVector direction, PlayerFacing previous)
        {
            CombatVector unit = direction.Normalized;
            if (unit.Length <= 0f)
            {
                return previous;
            }

            float right = (unit.X - unit.Z) * Diagonal;
            float up = (unit.X + unit.Z) * Diagonal;
            PlayerFacing horizontal = right >= 0f ? PlayerFacing.East : PlayerFacing.West;
            PlayerFacing vertical = up >= 0f ? PlayerFacing.North : PlayerFacing.South;
            float difference = Math.Abs(right) - Math.Abs(up);
            if (Math.Abs(difference) <= Hysteresis && (previous == horizontal || previous == vertical))
            {
                return previous;
            }

            return difference >= 0f ? horizontal : vertical;
        }
    }
}
