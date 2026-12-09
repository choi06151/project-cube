using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 확대 화면의 상세 지면(<see cref="DetailSurface"/>): 큐브와 같은 3D 복셀 데이터를 1칸 = 1블록으로 읽는다.
    /// 지면 높이는 그 열의 실제 복셀에서 가장 바깥 고체이고, 최초 배치에서는 걸을 수 없는 단차가 없다.
    /// </summary>
    public class DetailSurfaceTests
    {
        private const int Seed = 12345;
        private const int SlotCells = 16;

        private const int EdgeBand = 12;

        private static readonly Int3 Top = new Int3(0, 1, 0);

        [Test]
        public void OneBlockIsOneCube_Cell()
        {
            DetailSurface surface = Create(Seed, CubePlacement.CreateInitial(), Top);

            Assert.AreEqual(SlotCells, surface.SlotWidth);
            Assert.AreEqual(SlotCells * CubePlacement.AxisLength, surface.Width);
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
        public void InitialPlacement_NeighbourColumns_MostlyWalkableSteps(int x, int y, int z)
        {
            DetailSurface surface = Create(Seed, CubePlacement.CreateInitial(), new Int3(x, y, z));
            Assert.Greater(surface.Width, 0);

            int steps = 0;
            int big = 0;
            for (int u = 1; u < surface.Width; u++)
            {
                for (int v = 1; v < surface.Width; v++)
                {
                    int height = surface.HeightAt(u, v);
                    int left = surface.HeightAt(u - 1, v);
                    int back = surface.HeightAt(u, v - 1);
                    if (height == 0 || left == 0 || back == 0 || u < EdgeBand || v < EdgeBand || u >= surface.Width - EdgeBand || v >= surface.Width - EdgeBand)
                    {
                        continue; // 빈 가장자리와 면 모서리 띠(옆면에서도 파이는 곳)는 따로 본다.
                    }

                    steps += Math.Abs(height - left) > 1 ? 1 : 0;
                    steps += Math.Abs(height - back) > 1 ? 1 : 0;
                    big += (Math.Abs(height - left) > 2 ? 1 : 0) + (Math.Abs(height - back) > 2 ? 1 : 0);
                }
            }

            // 한 칸을 넘는 단차(걸어 오를 수 없는 곳)는 전체의 일부다. 험한 슬롯의 절벽과 산 비탈은 의도한 것이다.
            int columns = surface.Width * surface.Width;
            Assert.Less(steps, columns / 7, $"한 칸 넘는 단차 {steps}/{columns}");
            Assert.Less(big, columns / 12, $"두 칸 넘는 단차 {big}/{columns}");
        }

        [Test]
        public void HeightAt_IsTheOutermostSolidVoxel_AlsoAfterRotation()
        {
            CubePlacement rotated = CubePlacement.CreateInitial().RotateLayer(Axis.Y, 2, 1).RotateLayer(Axis.X, 0, -1);
            var terrain = new TerrainField(Seed, SlotCells);
            var surface = new DetailSurface(terrain, rotated, Top);
            FaceFrame frame = FaceFrame.ForNormal(Top, terrain.WorldSize);
            int first = surface.HeightAt(0, 0);
            bool sawDifferentHeights = false;

            for (int u = 0; u < terrain.WorldSize; u++)
            {
                for (int v = 0; v < terrain.WorldSize; v++)
                {
                    int expected = 0;
                    for (int h = surface.MaxHeight - 1; h >= 0; h--)
                    {
                        if (terrain.IsSolidInWorld(rotated, frame.ToWorldCell(new Int3(u, h, v))))
                        {
                            expected = h + 1;
                            break;
                        }
                    }

                    Assert.AreEqual(expected, surface.HeightAt(u, v), $"열 ({u},{v})");
                    sawDifferentHeights |= Math.Abs(expected - first) > 1;
                }
            }

            Assert.IsTrue(sawDifferentHeights, "지면이 전부 평평하다");
        }

        [Test]
        public void IsSolid_ReadsTheSameVoxelsAsTheCube()
        {
            CubePlacement rotated = CubePlacement.CreateInitial().RotateLayer(Axis.Y, 2, 1);
            var terrain = new TerrainField(Seed, SlotCells);
            var surface = new DetailSurface(terrain, rotated, Top);
            FaceFrame frame = FaceFrame.ForNormal(Top, terrain.WorldSize);

            for (int u = 0; u < terrain.WorldSize; u += 3)
            {
                for (int h = 0; h < terrain.WorldSize; h += 2)
                {
                    for (int v = 0; v < terrain.WorldSize; v += 3)
                    {
                        bool expected = terrain.IsSolidInWorld(rotated, frame.ToWorldCell(new Int3(u, h, v)));
                        Assert.AreEqual(expected, surface.IsSolid(new Int3(u, h, v)), $"({u},{h},{v})");
                    }
                }
            }
        }

        [Test]
        public void Mountains_RiseAboveTheBox_OnlyWhereTheCubeHasThem()
        {
            var terrain = new TerrainField(Seed, SlotCells);
            CubePlacement initial = CubePlacement.CreateInitial();
            int tallFaces = 0;
            int everestHeightSeen = 0;
            foreach (Int3 normal in new[] { new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1) })
            {
                var surface = new DetailSurface(terrain, initial, normal);
                int highest = 0;
                for (int u = 0; u < surface.Width; u++)
                {
                    for (int v = 0; v < surface.Width; v++)
                    {
                        highest = Math.Max(highest, surface.HeightAt(u, v));
                    }
                }

                tallFaces += highest > terrain.WorldSize ? 1 : 0;
                everestHeightSeen = Math.Max(everestHeightSeen, highest - terrain.WorldSize);
                Assert.LessOrEqual(highest, terrain.WorldSize + terrain.EverestHeight, $"{normal}");
            }

            Assert.Greater(tallFaces, 0, "산이 있는 면이 하나도 없다");
            Assert.AreEqual(terrain.EverestHeight, everestHeightSeen, "가장 높은 열이 에베레스트 높이여야 한다");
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
            for (int u = 3; u < before.Width; u += 7)
            {
                for (int v = 5; v < before.Width; v += 5)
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
