using System;

namespace CUBE.Loot
{
    /// <summary>
    /// 등급선 1도트가 들어갈 칸 계산. 그림 밖과 이어진 투명 칸 중 불투명 칸의 상하좌우에 닿은 칸만 고른다.
    /// 고리 안쪽처럼 막힌 구멍은 원화를 그대로 둔다. 프레임 끝의 선이 잘리지 않게 결과는 사방 1칸 여백을 더한 크기다.
    /// </summary>
    public static class GradeOutlineMask
    {
        /// <summary>
        /// <paramref name="opaque"/>(가로 <paramref name="width"/> × 세로 <paramref name="height"/>, 한 줄씩 이어 붙임)에서
        /// (width+2)×(height+2) 크기의 선 칸 표시를 만든다. 원본 (x, y) 는 결과의 (x+1, y+1) 이다.
        /// </summary>
        public static bool[] Build(bool[] opaque, int width, int height)
        {
            if (opaque == null)
            {
                throw new ArgumentNullException(nameof(opaque));
            }

            if (width <= 0 || height <= 0 || opaque.Length != width * height)
            {
                throw new ArgumentException("mask size does not match width × height", nameof(opaque));
            }

            int paddedWidth = width + 2;
            int paddedHeight = height + 2;
            int count = paddedWidth * paddedHeight;
            var solid = new bool[count];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    solid[((y + 1) * paddedWidth) + x + 1] = opaque[(y * width) + x];
                }
            }

            // 여백 칸은 모두 투명하고 서로 이어져 있으므로 (0,0) 하나에서 바깥 영역 전체를 채울 수 있다.
            var outside = new bool[count];
            var stack = new int[count];
            int top = 0;
            outside[0] = true;
            stack[top++] = 0;
            while (top > 0)
            {
                int index = stack[--top];
                int x = index % paddedWidth;
                int y = index / paddedWidth;
                top = Visit(x - 1, y, paddedWidth, paddedHeight, solid, outside, stack, top);
                top = Visit(x + 1, y, paddedWidth, paddedHeight, solid, outside, stack, top);
                top = Visit(x, y - 1, paddedWidth, paddedHeight, solid, outside, stack, top);
                top = Visit(x, y + 1, paddedWidth, paddedHeight, solid, outside, stack, top);
            }

            var outline = new bool[count];
            for (int y = 0; y < paddedHeight; y++)
            {
                for (int x = 0; x < paddedWidth; x++)
                {
                    int index = (y * paddedWidth) + x;
                    if (!outside[index])
                    {
                        continue;
                    }

                    outline[index] = IsSolid(x - 1, y, paddedWidth, paddedHeight, solid)
                        || IsSolid(x + 1, y, paddedWidth, paddedHeight, solid)
                        || IsSolid(x, y - 1, paddedWidth, paddedHeight, solid)
                        || IsSolid(x, y + 1, paddedWidth, paddedHeight, solid);
                }
            }

            return outline;
        }

        private static int Visit(int x, int y, int width, int height, bool[] solid, bool[] outside, int[] stack, int top)
        {
            if (x < 0 || y < 0 || x >= width || y >= height)
            {
                return top;
            }

            int index = (y * width) + x;
            if (solid[index] || outside[index])
            {
                return top;
            }

            outside[index] = true;
            stack[top] = index;
            return top + 1;
        }

        private static bool IsSolid(int x, int y, int width, int height, bool[] solid)
        {
            return x >= 0 && y >= 0 && x < width && y < height && solid[(y * width) + x];
        }
    }
}
