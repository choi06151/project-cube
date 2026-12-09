using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 싸울 자리 찾기: 찾은 가운데는 시작점에서 가장 가깝고, 그 둘레 정사각형은 높이가 같으며 면 안에 들어와야 한다.
    /// </summary>
    public class FlatSpotFinderTests
    {
        private const int Width = 40;
        private const int Size = 6;

        [Test]
        public void FlatWorld_ReturnsTheStartItself()
        {
            Assert.That(FlatSpotFinder.TryFind((u, v) => 10, Width, 20, 20, Size, 30, out int u0, out int v0), Is.True);
            Assert.That((u0, v0), Is.EqualTo((20, 20)));
        }

        [Test]
        public void StartOnAHill_FindsTheNearestFlatSquare_WhoseCellsAllShareOneHeight()
        {
            // 시작점 둘레는 울퉁불퉁하고 오른쪽 아래(u>=26, v>=26)만 평지다.
            int Height(int u, int v) => u >= 26 && v >= 26 ? 7 : 3 + ((u * 7) + (v * 13)) % 5;
            Assert.That(FlatSpotFinder.TryFind(Height, Width, 10, 10, Size, 60, out int cu, out int cv), Is.True);

            int baseU = cu - (Size / 2);
            int baseV = cv - (Size / 2);
            Assert.That(baseU, Is.GreaterThanOrEqualTo(26));
            Assert.That(baseV, Is.GreaterThanOrEqualTo(26));
            for (int du = 0; du < Size; du++)
            {
                for (int dv = 0; dv < Size; dv++)
                {
                    Assert.That(Height(baseU + du, baseV + dv), Is.EqualTo(7));
                }
            }

            // 가장 가까운 자리: 평지의 맨 가장자리 정사각형이어야 한다.
            Assert.That((baseU, baseV), Is.EqualTo((26, 26)));
        }

        [Test]
        public void NoFlatSquareAnywhere_ReturnsFalse()
        {
            Assert.That(FlatSpotFinder.TryFind((u, v) => (u + v) % 2, Width, 20, 20, Size, 60, out _, out _), Is.False);
        }

        [Test]
        public void FlatSquareBeyondMaxDistance_IsNotReturned()
        {
            int Height(int u, int v) => u >= 30 && v >= 30 ? 7 : (u + v) % 2;
            Assert.That(FlatSpotFinder.TryFind(Height, Width, 5, 5, Size, 10, out _, out _), Is.False);
        }

        [Test]
        public void SquareNeverLeavesTheFace()
        {
            // 면 모서리(0, 0) 근처 평지: 정사각형이 면 밖으로 나가면 안 된다.
            Assert.That(FlatSpotFinder.TryFind((u, v) => 4, Width, 0, 0, Size, 30, out int cu, out int cv), Is.True);
            Assert.That(cu - (Size / 2), Is.GreaterThanOrEqualTo(0));
            Assert.That(cv - (Size / 2), Is.GreaterThanOrEqualTo(0));
            Assert.That(cu - (Size / 2) + Size, Is.LessThanOrEqualTo(Width));
        }
    }
}
