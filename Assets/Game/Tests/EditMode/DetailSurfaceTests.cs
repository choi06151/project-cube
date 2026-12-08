using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 확대 화면의 상세 지면(<see cref="DetailSurface"/>): 슬롯 하나를 걸어서 약 1분인 크기이고,
    /// 큐브 지형의 높낮이를 따르며, 최초 배치에서는 어디서도 두 칸 이상의 인공 단차가 없다.
    /// </summary>
    public class DetailSurfaceTests
    {
        private const int Seed = 12345;
        private const int SlotCells = 16;
        private const float WalkBlocksPerSecond = 5f;

        private static readonly Int3 Top = new Int3(0, 1, 0);

        [Test]
        public void SlotWidth_TakesAboutOneMinuteToCross()
        {
            DetailSurface surface = Create(Seed, CubePlacement.CreateInitial(), Top);

            float seconds = surface.SlotWidth / WalkBlocksPerSecond;
            Assert.That(seconds, Is.InRange(55f, 65f));
            Assert.AreEqual(surface.SlotWidth * CubePlacement.AxisLength, surface.Width);
        }

        [Test]
        public void HeightAt_SameInputs_GiveSameHeights()
        {
            DetailSurface a = Create(Seed, CubePlacement.CreateInitial(), Top);
            DetailSurface b = Create(Seed, CubePlacement.CreateInitial(), Top);
            Assert.Greater(a.Width, 0);

            for (int u = 0; u < a.Width; u += 7)
            {
                for (int v = 0; v < a.Width; v += 7)
                {
                    Assert.AreEqual(a.HeightAt(u, v), b.HeightAt(u, v), $"({u},{v})");
                }
            }
        }

        [TestCase(0, 1, 0)]
        [TestCase(0, 0, -1)]
        [TestCase(-1, 0, 0)]
        public void InitialPlacement_NeighbourColumns_NeverDifferByMoreThanOne(int x, int y, int z)
        {
            DetailSurface surface = Create(Seed, CubePlacement.CreateInitial(), new Int3(x, y, z));
            Assert.Greater(surface.Width, 0);

            for (int u = 1; u < surface.Width; u++)
            {
                for (int v = 1; v < surface.Width; v++)
                {
                    int height = surface.HeightAt(u, v);
                    if (Math.Abs(height - surface.HeightAt(u - 1, v)) > 1 || Math.Abs(height - surface.HeightAt(u, v - 1)) > 1)
                    {
                        Assert.Fail($"단차가 1보다 크다: ({u},{v})");
                    }
                }
            }
        }

        [Test]
        public void HeightAt_FollowsTheCubeTerrain_AlsoAfterRotation()
        {
            CubePlacement rotated = CubePlacement.CreateInitial().RotateLayer(Axis.Y, 2, 1).RotateLayer(Axis.X, 0, -1);
            var terrain = new TerrainField(Seed, SlotCells);
            var surface = new DetailSurface(terrain, rotated, Top);
            FaceFrame frame = FaceFrame.ForNormal(Top, terrain.WorldSize);
            int perCell = surface.Width / terrain.WorldSize;
            bool sawDifferentHeights = false;
            int first = surface.HeightAt(perCell / 2, perCell / 2);

            for (int u = 0; u < terrain.WorldSize; u++)
            {
                for (int v = 0; v < terrain.WorldSize; v++)
                {
                    int depth = 0;
                    while (depth < TerrainField.MaxRelief
                        && !terrain.IsSolidInWorld(rotated, frame.ToWorldCell(new Int3(u, terrain.WorldSize - 1 - depth, v))))
                    {
                        depth++;
                    }

                    int expected = DetailSurface.BaseHeight + ((TerrainField.MaxRelief - depth) * DetailSurface.BlocksPerLevel);
                    int actual = surface.HeightAt((u * perCell) + (perCell / 2), (v * perCell) + (perCell / 2));

                    // 평지에는 한 칸짜리 둔덕이 있을 수 있다.
                    Assert.That(actual, Is.InRange(expected, expected + 1), $"칸 ({u},{v}) 깊이 {depth}");
                    sawDifferentHeights |= Math.Abs(actual - first) > 1;
                }
            }

            Assert.IsTrue(sawDifferentHeights, "지면이 전부 평평하다");
        }

        [Test]
        public void SourceColumn_MovesWithItsSlot()
        {
            CubePlacement initial = CubePlacement.CreateInitial();
            CubePlacement turned = initial.RotateLayer(Axis.Y, 2, 1);
            var terrain = new TerrainField(Seed, SlotCells);
            var before = new DetailSurface(terrain, initial, Top);
            var after = new DetailSurface(terrain, turned, Top);
            Assert.Greater(before.Width, 0);

            // 윗층을 90° 돌리면 면 위의 점 (u, v) 는 중심 기준 90° 돌아간 점으로 간다.
            int last = before.Width - 1;
            for (int u = 3; u < before.Width; u += 101)
            {
                for (int v = 5; v < before.Width; v += 97)
                {
                    Int3 source = before.SourceColumn(u, v);
                    bool found = after.SourceColumn(v, last - u) == source || after.SourceColumn(last - v, u) == source;
                    Assert.IsTrue(found, $"({u},{v})");
                }
            }
        }

        private static DetailSurface Create(int seed, CubePlacement placement, Int3 normal)
        {
            return new DetailSurface(new TerrainField(seed, SlotCells), placement, normal);
        }
    }
}
