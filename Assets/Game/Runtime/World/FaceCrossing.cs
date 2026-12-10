using System;

namespace CUBE.World
{
    /// <summary>
    /// 면 가장자리에서 옆면으로 걸어 넘어갈 때의 계산 결과: 새 면의 법선, 새 면에서 서는 자리(면 좌표 u·v, 해상도 배율이 곱해진 블록 단위),
    /// 그리고 걷던 방향을 화면에서 그대로 이어 가려면 카메라 방위각에 더할 각도.
    /// </summary>
    public readonly struct FaceCrossing
    {
        private FaceCrossing(Int3 newNormal, float u, float v, float headingDelta)
        {
            NewNormal = newNormal;
            U = u;
            V = v;
            HeadingDelta = headingDelta;
        }

        /// <summary>새로 서는 면의 바깥 법선.</summary>
        public Int3 NewNormal { get; }

        /// <summary>새 면에서의 u(블록).</summary>
        public float U { get; }

        /// <summary>새 면에서의 v(블록).</summary>
        public float V { get; }

        /// <summary>카메라 방위각(도)에 더할 값. 걷던 방향이 화면에서 같은 쪽을 가리키게 한다.</summary>
        public float HeadingDelta { get; }

        /// <summary>플레이어 중심이 실제 면 경계에 닿았는지 판정한다. 넓은 선행 로딩 띠는 전환 판정에 쓰지 않는다.</summary>
        public static bool IsAtBoundary(FaceFrame from, Int3 direction, float u, float v, float width, float tolerance)
        {
            if (from == null)
            {
                throw new ArgumentNullException(nameof(from));
            }

            if (Math.Abs(direction.X) + Math.Abs(direction.Y) + Math.Abs(direction.Z) != 1 || Dot(direction, from.Up) != 0)
            {
                throw new ArgumentException($"{direction} 은 {from.Up} 면에서 넘어갈 수 있는 방향이 아니다.", nameof(direction));
            }

            if (width <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            if (tolerance < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(tolerance));
            }

            float distance = Dot(direction, from.Right) > 0
                ? width - u
                : Dot(direction, from.Right) < 0
                    ? u
                    : Dot(direction, from.Forward) > 0 ? width - v : v;
            return distance <= tolerance;
        }

        /// <summary>
        /// <paramref name="from"/> 면의 (u, v) 에서 월드 방향 <paramref name="direction"/> 의 모서리를 넘는 계획을 만든다.
        /// </summary>
        /// <param name="direction">넘어가는 월드 축 단위 방향. 현재 면의 법선과 수직이어야 한다.</param>
        /// <param name="width">면 한 변의 블록 수(해상도 배율 포함).</param>
        /// <param name="inset">새 면에서 모서리로부터 안쪽으로 떨어져 서는 블록 수.</param>
        public static FaceCrossing Plan(FaceFrame from, Int3 direction, float u, float v, int width, float inset)
        {
            if (from == null)
            {
                throw new ArgumentNullException(nameof(from));
            }

            if (Math.Abs(direction.X) + Math.Abs(direction.Y) + Math.Abs(direction.Z) != 1 || Dot(direction, from.Up) != 0)
            {
                throw new ArgumentException($"{direction} 은 {from.Up} 면에서 넘어갈 수 있는 방향이 아니다.", nameof(direction));
            }

            FaceFrame to = FaceFrame.ForNormal(direction, from.Size);
            float half = width * 0.5f;
            Int3 edge = Cross(from.Up, direction);
            float distanceFromEdge = Dot(direction, from.Right) != 0
                ? (Dot(direction, from.Right) > 0 ? width - u : u)
                : (Dot(direction, from.Forward) > 0 ? width - v : v);
            distanceFromEdge = Math.Max(distanceFromEdge, inset);
            float alongEdge = (Dot(edge, from.Right) * (u - half))
                + (Dot(edge, from.Forward) * (v - half));

            // 두 면의 평면 좌표를 접힌 큐브의 같은 둥근 모서리 점에 대응시킨다.
            float x = (edge.X * alongEdge) + (direction.X * half) + (from.Up.X * (half - distanceFromEdge));
            float y = (edge.Y * alongEdge) + (direction.Y * half) + (from.Up.Y * (half - distanceFromEdge));
            float z = (edge.Z * alongEdge) + (direction.Z * half) + (from.Up.Z * (half - distanceFromEdge));

            float newU = Dot(to.Right, x, y, z) + half;
            float newV = Dot(to.Forward, x, y, z) + half;

            // 걷는 방향: 이전 면의 (u, v) 평면에서의 direction, 새 면의 (u, v) 평면에서의 "옛 면에서 멀어지는" 방향.
            float oldHeading = Heading(Dot(direction, from.Right), Dot(direction, from.Forward));
            float newHeading = Heading(-Dot(from.Up, to.Right), -Dot(from.Up, to.Forward));
            return new FaceCrossing(direction, newU, newV, WrapDegrees(newHeading - oldHeading));
        }

        private static int Dot(Int3 a, Int3 b)
        {
            return (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);
        }

        private static Int3 Cross(Int3 left, Int3 right)
        {
            return new Int3(
                (left.Y * right.Z) - (left.Z * right.Y),
                (left.Z * right.X) - (left.X * right.Z),
                (left.X * right.Y) - (left.Y * right.X));
        }

        private static float Dot(Int3 a, float x, float y, float z)
        {
            return (a.X * x) + (a.Y * y) + (a.Z * z);
        }

        // +v 에서 +u 쪽으로 잰 각도(도). 카메라 방위각과 같은 방향이다.
        private static float Heading(float u, float v)
        {
            return (float)(Math.Atan2(u, v) * 180.0 / Math.PI);
        }

        private static float WrapDegrees(float degrees)
        {
            while (degrees > 180f)
            {
                degrees -= 360f;
            }

            while (degrees <= -180f)
            {
                degrees += 360f;
            }

            return degrees;
        }
    }
}
