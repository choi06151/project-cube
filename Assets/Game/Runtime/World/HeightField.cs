using System;

namespace CUBE.World
{
    /// <summary>
    /// 2D 격자에 저장한 높이 값. 엔진에 의존하지 않는 순수 데이터다.
    /// </summary>
    public sealed class HeightField
    {
        private readonly float[] _heights;

        /// <summary>
        /// 지정한 크기의 빈(0) 높이장을 만든다.
        /// </summary>
        /// <param name="width">X 방향 셀 수. 1 이상.</param>
        /// <param name="depth">Z 방향 셀 수. 1 이상.</param>
        public HeightField(int width, int depth)
        {
            if (width < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            if (depth < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(depth));
            }

            Width = width;
            Depth = depth;
            _heights = new float[width * depth];
        }

        /// <summary>X 방향 셀 수.</summary>
        public int Width { get; }

        /// <summary>Z 방향 셀 수.</summary>
        public int Depth { get; }

        /// <summary>(x, z) 셀의 높이. 읽기는 공개, 쓰기는 어셈블리 안에서만 한다.</summary>
        public float this[int x, int z]
        {
            get => _heights[IndexOf(x, z)];
            internal set => _heights[IndexOf(x, z)] = value;
        }

        private int IndexOf(int x, int z)
        {
            if ((uint)x >= (uint)Width)
            {
                throw new ArgumentOutOfRangeException(nameof(x));
            }

            if ((uint)z >= (uint)Depth)
            {
                throw new ArgumentOutOfRangeException(nameof(z));
            }

            return (z * Width) + x;
        }
    }
}
