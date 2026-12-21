using System;

namespace CUBE.Player
{
    /// <summary>화면 기준 8방향. 0 = 오른쪽이고 반시계로 45도씩 간다.</summary>
    public static class EightWay
    {
        public const int Count = 8;

        private const float Epsilon = 0.00001f;
        private const float Diagonal = 0.70710678f;

        /// <summary>(<paramref name="x"/>, <paramref name="y"/>) 에 가장 가까운 방향. 방향이 없으면 <paramref name="fallback"/>.</summary>
        public static int Index(float x, float y, int fallback)
        {
            if ((x * x) + (y * y) <= Epsilon)
            {
                return fallback;
            }

            int step = (int)Math.Round(Math.Atan2(y, x) / (Math.PI / 4.0));
            return (step + Count) % Count;
        }

        /// <summary>방향의 길이 1 벡터.</summary>
        public static (float X, float Y) Vector(int index)
        {
            return (((index % Count) + Count) % Count) switch
            {
                0 => (1f, 0f),
                1 => (Diagonal, Diagonal),
                2 => (0f, 1f),
                3 => (-Diagonal, Diagonal),
                4 => (-1f, 0f),
                5 => (-Diagonal, -Diagonal),
                6 => (0f, -1f),
                _ => (Diagonal, -Diagonal),
            };
        }

        /// <summary>4방향 몸 그림에서 쓸 방향. 대각선은 옆모습을 쓴다.</summary>
        public static PlayerFacing BodyFacing(int index)
        {
            (float x, float y) = Vector(index);
            if (Math.Abs(x) > 0.1f)
            {
                return x > 0f ? PlayerFacing.East : PlayerFacing.West;
            }

            return y > 0f ? PlayerFacing.North : PlayerFacing.South;
        }
    }
}
