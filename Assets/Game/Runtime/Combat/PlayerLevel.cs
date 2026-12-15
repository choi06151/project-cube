using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 플레이어 레벨. 누적 획득 경험치로 정해진다(강화로 경험치를 써도 내려가지 않는다).
    /// PROVISIONAL(확정 아님): 레벨 규칙이 정해지지 않아 HUD 표시용으로 둔 임시 곡선이다. 레벨이 스탯을 바꾸지는 않는다.
    /// </summary>
    public static class PlayerLevel
    {
        // PROVISIONAL(확정 아님): 레벨 L 에 도달하는 누적 경험치 = 5 * (L-1) * L / 2 (2→5, 3→15, 4→30).
        private const int StepUnit = 5;

        /// <summary>그 레벨에 도달하는 누적 경험치(1레벨은 0).</summary>
        public static int TotalForLevel(int level)
        {
            int l = Math.Max(1, level);
            return StepUnit * (l - 1) * l / 2;
        }

        /// <summary>누적 경험치의 레벨(1부터).</summary>
        public static int LevelFor(int totalEarned)
        {
            int level = 1;
            while (totalEarned >= TotalForLevel(level + 1))
            {
                level++;
            }

            return level;
        }

        /// <summary>현재 레벨 안에서 다음 레벨까지의 진행(0~1).</summary>
        public static float Progress(int totalEarned)
        {
            int level = LevelFor(totalEarned);
            int start = TotalForLevel(level);
            int span = TotalForLevel(level + 1) - start;
            return Math.Clamp((totalEarned - start) / (float)span, 0f, 1f);
        }
    }
}
