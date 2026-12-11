using System;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 등급선 1도트 규칙(docs/design/아이템-등장-등급-외곽선.md): 바깥과 이어진 투명 칸 중 불투명 칸의 상하좌우에 닿은 칸만 칠한다.
    /// 결과는 사방 1칸 여백을 더한 크기다. 비트맵은 아래 줄부터 가로로 채운다.
    /// </summary>
    public sealed class GradeOutlineMaskTests
    {
        private static bool[] Parse(params string[] rowsTopFirst)
        {
            int height = rowsTopFirst.Length;
            int width = rowsTopFirst[0].Length;
            var mask = new bool[width * height];
            for (int row = 0; row < height; row++)
            {
                int y = height - 1 - row;
                for (int x = 0; x < width; x++)
                {
                    mask[(y * width) + x] = rowsTopFirst[row][x] == '#';
                }
            }

            return mask;
        }

        private static string[] Render(bool[] outline, bool[] opaque, int width, int height)
        {
            int paddedWidth = width + 2;
            int paddedHeight = height + 2;
            var rows = new string[paddedHeight];
            for (int row = 0; row < paddedHeight; row++)
            {
                int y = paddedHeight - 1 - row;
                var chars = new char[paddedWidth];
                for (int x = 0; x < paddedWidth; x++)
                {
                    bool body = x >= 1 && x <= width && y >= 1 && y <= height && opaque[((y - 1) * width) + (x - 1)];
                    chars[x] = body ? '#' : outline[(y * paddedWidth) + x] ? 'o' : '.';
                }

                rows[row] = new string(chars);
            }

            return rows;
        }

        [Test]
        public void SinglePixel_GetsFourSides_NotCorners()
        {
            bool[] opaque = Parse("#");
            bool[] outline = GradeOutlineMask.Build(opaque, 1, 1);
            Assert.That(Render(outline, opaque, 1, 1), Is.EqualTo(new[]
            {
                ".o.",
                "o#o",
                ".o.",
            }));
        }

        [Test]
        public void EnclosedHole_KeepsTheArtwork()
        {
            bool[] opaque = Parse(
                "###",
                "#.#",
                "###");
            bool[] outline = GradeOutlineMask.Build(opaque, 3, 3);
            Assert.That(Render(outline, opaque, 3, 3), Is.EqualTo(new[]
            {
                ".ooo.",
                "o###o",
                "o#.#o",
                "o###o",
                ".ooo.",
            }));
        }

        [Test]
        public void NotchOpenToOutside_IsOutlined()
        {
            bool[] opaque = Parse(
                "#.#",
                "#.#",
                "###");
            bool[] outline = GradeOutlineMask.Build(opaque, 3, 3);
            Assert.That(Render(outline, opaque, 3, 3), Is.EqualTo(new[]
            {
                ".o.o.",
                "o#o#o",
                "o#o#o",
                "o###o",
                ".ooo.",
            }));
        }

        [Test]
        public void BladeTouchingTheFrameEdge_IsNotClipped()
        {
            bool[] opaque = Parse("##");
            bool[] outline = GradeOutlineMask.Build(opaque, 2, 1);
            Assert.That(Render(outline, opaque, 2, 1), Is.EqualTo(new[]
            {
                ".oo.",
                "o##o",
                ".oo.",
            }));
        }

        [Test]
        public void ThinDiagonalHandle_OutlinesBothSides_WithoutFillingTheGap()
        {
            bool[] opaque = Parse(
                "..#",
                ".#.",
                "#..");
            bool[] outline = GradeOutlineMask.Build(opaque, 3, 3);
            Assert.That(Render(outline, opaque, 3, 3), Is.EqualTo(new[]
            {
                "...o.",
                "..o#o",
                ".o#o.",
                "o#o..",
                ".o...",
            }));
        }

        [Test]
        public void EmptyImage_HasNoOutline()
        {
            bool[] outline = GradeOutlineMask.Build(new bool[4], 2, 2);
            Assert.That(Array.IndexOf(outline, true), Is.EqualTo(-1));
            Assert.That(outline.Length, Is.EqualTo(16));
        }

        [Test]
        public void WrongSize_Throws()
        {
            Assert.Throws<ArgumentException>(() => GradeOutlineMask.Build(new bool[3], 2, 2));
            Assert.Throws<ArgumentNullException>(() => GradeOutlineMask.Build(null, 2, 2));
        }
    }
}
