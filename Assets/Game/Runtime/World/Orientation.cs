using System;

namespace CUBE.World
{
    /// <summary>
    /// 슬롯의 방향. 90° 단위 회전만 표현하는 3×3 정수 행렬이다(가능한 값은 24가지).
    /// 행렬은 슬롯 중심을 원점으로 한 좌표를 변환한다.
    /// </summary>
    public readonly struct Orientation : IEquatable<Orientation>
    {
        private readonly int _m00;
        private readonly int _m01;
        private readonly int _m02;
        private readonly int _m10;
        private readonly int _m11;
        private readonly int _m12;
        private readonly int _m20;
        private readonly int _m21;
        private readonly int _m22;

        private Orientation(int m00, int m01, int m02, int m10, int m11, int m12, int m20, int m21, int m22)
        {
            _m00 = m00;
            _m01 = m01;
            _m02 = m02;
            _m10 = m10;
            _m11 = m11;
            _m12 = m12;
            _m20 = m20;
            _m21 = m21;
            _m22 = m22;
        }

        /// <summary>회전하지 않은 방향.</summary>
        public static Orientation Identity { get; } = new Orientation(1, 0, 0, 0, 1, 0, 0, 0, 1);

        /// <summary>
        /// 지정한 축을 기준으로 90° × quarterTurns 만큼 돌린 방향. 음수는 반대 방향이다.
        /// </summary>
        public static Orientation Rotation(Axis axis, int quarterTurns)
        {
            // 오른손 법칙 기준 +90°. X: y→z, Y: z→x, Z: x→y.
            Orientation quarter;
            switch (axis)
            {
                case Axis.X:
                    quarter = new Orientation(1, 0, 0, 0, 0, -1, 0, 1, 0);
                    break;
                case Axis.Y:
                    quarter = new Orientation(0, 0, 1, 0, 1, 0, -1, 0, 0);
                    break;
                default:
                    quarter = new Orientation(0, -1, 0, 1, 0, 0, 0, 0, 1);
                    break;
            }

            int turns = ((quarterTurns % 4) + 4) % 4;
            Orientation result = Identity;
            for (int i = 0; i < turns; i++)
            {
                result = result.Then(quarter);
            }

            return result;
        }

        /// <summary>
        /// 이 방향을 적용한 다음 next 를 적용한 합성 방향.
        /// </summary>
        public Orientation Then(Orientation next)
        {
            return new Orientation(
                (next._m00 * _m00) + (next._m01 * _m10) + (next._m02 * _m20),
                (next._m00 * _m01) + (next._m01 * _m11) + (next._m02 * _m21),
                (next._m00 * _m02) + (next._m01 * _m12) + (next._m02 * _m22),
                (next._m10 * _m00) + (next._m11 * _m10) + (next._m12 * _m20),
                (next._m10 * _m01) + (next._m11 * _m11) + (next._m12 * _m21),
                (next._m10 * _m02) + (next._m11 * _m12) + (next._m12 * _m22),
                (next._m20 * _m00) + (next._m21 * _m10) + (next._m22 * _m20),
                (next._m20 * _m01) + (next._m21 * _m11) + (next._m22 * _m21),
                (next._m20 * _m02) + (next._m21 * _m12) + (next._m22 * _m22));
        }

        /// <summary>
        /// 되돌리는 방향. 회전 행렬이므로 전치와 같다.
        /// </summary>
        public Orientation Inverse()
        {
            return new Orientation(_m00, _m10, _m20, _m01, _m11, _m21, _m02, _m12, _m22);
        }

        /// <summary>
        /// 중심 기준 좌표 v 에 이 방향을 적용한다.
        /// </summary>
        public Int3 Apply(Int3 v)
        {
            return new Int3(
                (_m00 * v.X) + (_m01 * v.Y) + (_m02 * v.Z),
                (_m10 * v.X) + (_m11 * v.Y) + (_m12 * v.Z),
                (_m20 * v.X) + (_m21 * v.Y) + (_m22 * v.Z));
        }

        public static bool operator ==(Orientation a, Orientation b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(Orientation a, Orientation b)
        {
            return !a.Equals(b);
        }

        public bool Equals(Orientation other)
        {
            return _m00 == other._m00 && _m01 == other._m01 && _m02 == other._m02
                && _m10 == other._m10 && _m11 == other._m11 && _m12 == other._m12
                && _m20 == other._m20 && _m21 == other._m21 && _m22 == other._m22;
        }

        public override bool Equals(object obj)
        {
            return obj is Orientation other && Equals(other);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(_m00);
            hash.Add(_m01);
            hash.Add(_m02);
            hash.Add(_m10);
            hash.Add(_m11);
            hash.Add(_m12);
            hash.Add(_m20);
            hash.Add(_m21);
            hash.Add(_m22);
            return hash.ToHashCode();
        }
    }
}
