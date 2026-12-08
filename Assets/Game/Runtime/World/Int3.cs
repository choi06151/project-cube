using System;

namespace CUBE.World
{
    /// <summary>
    /// 정수 3차원 좌표. 슬롯 위치와 격자 칸 좌표에 쓴다. 엔진 타입에 의존하지 않는다.
    /// </summary>
    public readonly struct Int3 : IEquatable<Int3>
    {
        public Int3(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public int X { get; }

        public int Y { get; }

        public int Z { get; }

        /// <summary>지정한 축의 성분을 돌려준다.</summary>
        public int Get(Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                    return X;
                case Axis.Y:
                    return Y;
                default:
                    return Z;
            }
        }

        public static Int3 operator +(Int3 a, Int3 b)
        {
            return new Int3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Int3 operator -(Int3 a, Int3 b)
        {
            return new Int3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static bool operator ==(Int3 a, Int3 b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(Int3 a, Int3 b)
        {
            return !a.Equals(b);
        }

        public bool Equals(Int3 other)
        {
            return X == other.X && Y == other.Y && Z == other.Z;
        }

        public override bool Equals(object obj)
        {
            return obj is Int3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }
}
