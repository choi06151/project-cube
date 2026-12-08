using System;

namespace CUBE.World
{
    /// <summary>
    /// 큐브의 한 바깥면을 바닥으로 보는 좌표계. 면 칸은 (u, h, v): u 오른쪽, h 면 법선 방향 높이, v 앞.
    /// h = <see cref="Size"/> - 1 이 가장 바깥 칸이다. 여섯 면 모두 같은 보행 계산을 쓰기 위한 변환이다.
    /// </summary>
    public sealed class FaceFrame
    {
        private FaceFrame(Int3 right, Int3 up, Int3 forward, int size)
        {
            Right = right;
            Up = up;
            Forward = forward;
            Size = size;
        }

        /// <summary>u 축의 월드 방향.</summary>
        public Int3 Right { get; }

        /// <summary>h 축의 월드 방향(면의 바깥 법선).</summary>
        public Int3 Up { get; }

        /// <summary>v 축의 월드 방향.</summary>
        public Int3 Forward { get; }

        /// <summary>월드 한 변의 칸 수.</summary>
        public int Size { get; }

        /// <summary>면의 바깥 법선(축 단위 벡터)으로 좌표계를 만든다.</summary>
        public static FaceFrame ForNormal(Int3 normal, int size)
        {
            if (Math.Abs(normal.X) + Math.Abs(normal.Y) + Math.Abs(normal.Z) != 1)
            {
                throw new ArgumentException($"{normal} 은 축 단위 벡터가 아니다.", nameof(normal));
            }

            if (size < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(size));
            }

            Int3 right = normal.X != 0 ? new Int3(0, -normal.X, 0) : new Int3(1, 0, 0);
            Int3 forward;
            if (normal.X != 0)
            {
                forward = new Int3(0, 0, 1);
            }
            else if (normal.Y != 0)
            {
                forward = new Int3(0, 0, normal.Y);
            }
            else
            {
                forward = new Int3(0, -normal.Z, 0);
            }

            return new FaceFrame(right, normal, forward, size);
        }

        /// <summary>면 칸 → 월드 칸.</summary>
        public Int3 ToWorldCell(Int3 faceCell)
        {
            // 큐브 중심을 원점으로 하는 정수 좌표를 쓰려고 2배 한다.
            int offset = Size - 1;
            int u = (2 * faceCell.X) - offset;
            int h = (2 * faceCell.Y) - offset;
            int v = (2 * faceCell.Z) - offset;
            return new Int3(
                ((Right.X * u) + (Up.X * h) + (Forward.X * v) + offset) / 2,
                ((Right.Y * u) + (Up.Y * h) + (Forward.Y * v) + offset) / 2,
                ((Right.Z * u) + (Up.Z * h) + (Forward.Z * v) + offset) / 2);
        }

        /// <summary>월드 칸 → 면 칸.</summary>
        public Int3 ToFaceCell(Int3 worldCell)
        {
            int offset = Size - 1;
            var centered = new Int3((2 * worldCell.X) - offset, (2 * worldCell.Y) - offset, (2 * worldCell.Z) - offset);
            return new Int3(
                (Dot(centered, Right) + offset) / 2,
                (Dot(centered, Up) + offset) / 2,
                (Dot(centered, Forward) + offset) / 2);
        }

        private static int Dot(Int3 a, Int3 b)
        {
            return (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);
        }
    }
}
