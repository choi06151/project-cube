using System;

namespace CUBE.World
{
    /// <summary>떨어진 높이에 따른 피해. 높이는 블록 수, <c>scale</c> 은 블록이 잘아진 비율(실제 높이 = 블록 / scale)이다.</summary>
    public static class FallDamage
    {
        // PROVISIONAL(확정 아님): 이 실제 높이까지는 피해가 없고, 넘으면 1, 이후 UnitsPerDamage 마다 1씩 는다.
        public const int SafeUnits = 4;
        public const int UnitsPerDamage = 4;

        /// <summary>떨어진 블록 수 <paramref name="dropBlocks"/> 에 대한 피해(하트 수).</summary>
        public static int ForDrop(int dropBlocks, int scale)
        {
            if (scale < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(scale));
            }

            int units = dropBlocks / scale;
            if (units <= SafeUnits)
            {
                return 0;
            }

            return 1 + ((units - SafeUnits - 1) / UnitsPerDamage);
        }
    }
}
