using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class DetailSurfaceColumnScanTests
    {
        private static readonly Int3[] Faces =
        {
            new(0, 1, 0), new(0, -1, 0), new(1, 0, 0), new(-1, 0, 0), new(0, 0, 1), new(0, 0, -1),
        };

        private static CubePlacement RotatedPlacement()
        {
            CubePlacement placement = CubePlacement.CreateInitial();
            placement = placement.RotateLayer(Axis.Y, 2, 1);
            return placement.RotateLayer(Axis.X, 0, -1);
        }

        private static int FullScanHeight(TerrainField terrain, CubePlacement placement, FaceFrame frame, int u, int v)
        {
            for (int h = terrain.WorldSize + terrain.MaxProtrusion - 1; h >= 0; h--)
            {
                if (terrain.IsSolidInWorld(placement, frame.ToWorldCell(new Int3(u, h, v))))
                {
                    return h + 1;
                }
            }

            return 0;
        }

        [Test]
        public void ColumnHeights_MatchFullScan_OnEveryFaceIncludingEdges()
        {
            int[] seeds = { 12345, 777, 20261215 };
            foreach (int seed in seeds)
            {
                var terrain = new TerrainField(seed, 16);
                foreach (CubePlacement placement in new[] { CubePlacement.CreateInitial(), RotatedPlacement() })
                {
                    foreach (Int3 face in Faces)
                    {
                        var surface = new DetailSurface(terrain, placement, face, 1);
                        FaceFrame frame = FaceFrame.ForNormal(face, terrain.WorldSize);
                        int last = terrain.WorldSize - 1;
                        for (int u = 0; u < terrain.WorldSize; u += 3)
                        {
                            for (int v = 0; v < terrain.WorldSize; v += 3)
                            {
                                AssertColumn(surface, terrain, placement, frame, u, v, seed, face);
                            }
                        }

                        // 모서리·꼭짓점 열은 3칸 간격에서 빠지므로 따로 확인한다.
                        foreach (int u in new[] { 0, 1, last - 1, last })
                        {
                            foreach (int v in new[] { 0, 1, last - 1, last })
                            {
                                AssertColumn(surface, terrain, placement, frame, u, v, seed, face);
                            }
                        }
                    }
                }
            }
        }

        [Test]
        public void ColumnScan_ProbesFarFewerCellsThanFullScan()
        {
            var terrain = new TerrainField(12345, 16);
            var surface = new DetailSurface(terrain, CubePlacement.CreateInitial(), new Int3(0, 1, 0), 1);
            int columns = 0;
            for (int u = 0; u < terrain.WorldSize; u += 4)
            {
                for (int v = 0; v < terrain.WorldSize; v += 4)
                {
                    surface.HeightAt(u, v);
                    columns++;
                }
            }

            long fullScanProbes = (long)columns * (terrain.WorldSize + terrain.MaxProtrusion);
            Assert.Less(surface.CoarseProbeCount * 2, fullScanProbes, $"probes={surface.CoarseProbeCount} fullScan={fullScanProbes}");
        }

        private static void AssertColumn(DetailSurface surface, TerrainField terrain, CubePlacement placement, FaceFrame frame, int u, int v, int seed, Int3 face)
        {
            int expected = FullScanHeight(terrain, placement, frame, u, v);
            Assert.AreEqual(expected, surface.HeightAt(u, v), $"seed={seed} face=({face.X},{face.Y},{face.Z}) u={u} v={v}");
        }
    }
}
