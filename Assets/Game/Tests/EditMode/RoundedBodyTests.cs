using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 둥근 모서리(디렉터 결정 2026-12-09): 큐브 몸체의 모서리·꼭짓점이 반지름 <see cref="TerrainField.EdgeRadius"/> 로 둥글다.
    /// 면 가운데의 깊이는 그대로(가장 가까운 면까지 거리)이고, 모서리 쪽은 둥근 상자 기준 거리다.
    /// </summary>
    public class RoundedBodyTests
    {
        private const int Slot = 132;

        private static TerrainField Field => new TerrainField(12345, Slot);

        [Test]
        public void EdgeRadius_IsTheReliefDepthPlusFifteenPercentOfASlot()
        {
            // 몸체 반지름 = 최대 지면 깊이 + 보이는 반지름(슬롯의 15%). 지면 깊이만큼 안쪽으로 깎인 면도 그 반지름으로 둥글어야 한다.
            Assert.AreEqual(Field.MaxRelief + 19, Field.EdgeRadius);
            Assert.GreaterOrEqual(new TerrainField(1, 3).EdgeRadius, 1);
        }

        [Test]
        public void FaceInterior_DepthIsDistanceToTheNearestFace()
        {
            TerrainField f = Field;
            int last = f.WorldSize - 1;
            int mid = f.WorldSize / 2;
            Assert.AreEqual(0, f.DepthOf(new Int3(mid, last, mid)));
            Assert.AreEqual(5, f.DepthOf(new Int3(mid, last - 5, mid)));
            Assert.AreEqual(7, f.DepthOf(new Int3(7, mid, mid)));
            // 모서리 띠(반지름) 바깥은 정사각형 깊이 그대로.
            int e = f.EdgeRadius;
            Assert.AreEqual(3, f.DepthOf(new Int3(last - e, last - 3, mid)));
        }

        [Test]
        public void EdgeLineCell_IsOutsideTheRoundedBody()
        {
            TerrainField f = Field;
            int last = f.WorldSize - 1;
            int mid = f.WorldSize / 2;
            int depth = f.DepthOf(new Int3(last, last, mid));
            Assert.Less(depth, -f.EdgeRadius * 3 / 10, $"모서리 선 위 칸의 깊이 {depth}");
        }

        [Test]
        public void CornerCell_IsFurtherOutsideThanAnEdgeCell()
        {
            TerrainField f = Field;
            int last = f.WorldSize - 1;
            int mid = f.WorldSize / 2;
            Assert.Less(f.DepthOf(new Int3(last, last, last)), f.DepthOf(new Int3(last, last, mid)));
        }

        [Test]
        public void TopLayer_ClimbsDownTheArcMonotonically_TowardTheEdge()
        {
            TerrainField f = Field;
            int last = f.WorldSize - 1;
            int mid = f.WorldSize / 2;
            int previous = int.MaxValue;
            for (int e = f.EdgeRadius + 2; e >= 0; e--)
            {
                int depth = f.DepthOf(new Int3(last - e, last, mid));
                Assert.LessOrEqual(depth, previous, $"모서리까지 {e}칸");
                previous = depth;
            }
        }

        [Test]
        public void Depth_IsSymmetric_AcrossTheThreeAxes()
        {
            TerrainField f = Field;
            int last = f.WorldSize - 1;
            foreach (int a in new[] { 0, 3, 11, 25 })
            {
                foreach (int b in new[] { 0, 4, 12 })
                {
                    int expected = f.DepthOf(new Int3(last - a, last - b, 70));
                    Assert.AreEqual(expected, f.DepthOf(new Int3(last - b, last - a, 70)), $"x<->y {a},{b}");
                    Assert.AreEqual(expected, f.DepthOf(new Int3(a, b, 70)), $"반대편 {a},{b}");
                    Assert.AreEqual(expected, f.DepthOf(new Int3(70, last - a, last - b)), $"축 바꿈 {a},{b}");
                }
            }
        }

        [Test]
        public void Depth_ChangesByAtMostOnePerStep_NoCliffsFromTheRounding()
        {
            TerrainField f = Field;
            int last = f.WorldSize - 1;
            int mid = f.WorldSize / 2;
            for (int a = 0; a <= f.EdgeRadius + 3; a++)
            {
                for (int b = 0; b <= f.EdgeRadius + 3; b++)
                {
                    int here = f.DepthOf(new Int3(last - a, last - b, mid));
                    Assert.LessOrEqual(Math.Abs(here - f.DepthOf(new Int3(last - a - 1, last - b, mid))), 1, $"({a},{b}) x");
                    Assert.LessOrEqual(Math.Abs(here - f.DepthOf(new Int3(last - a, last - b - 1, mid))), 1, $"({a},{b}) y");
                }
            }
        }
    }
}
