using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class DetailSurfaceLazyTests
    {
        [Test]
        public void LazyHeights_MatchFullScanAcrossRotatedSeeds()
        {
            int[] seeds = { 12345, 777 };
            foreach (int seed in seeds)
            {
                var terrain = new TerrainField(seed, 16);
                CubePlacement placement = CubePlacement.CreateInitial();
                placement = placement.RotateLayer(Axis.Y, 2, 1);
                placement = placement.RotateLayer(Axis.X, 0, -1);

                var face = new Int3(0, 1, 0);
                var coarseSurface = new DetailSurface(terrain, placement, face, 1);
                var fineSurface = new DetailSurface(terrain, placement, face, 2);
                FaceFrame frame = FaceFrame.ForNormal(face, terrain.WorldSize);
                int coarseMax = terrain.WorldSize + terrain.MaxProtrusion;

                for (int u = 0; u < terrain.WorldSize; u += 5)
                {
                    for (int v = 0; v < terrain.WorldSize; v += 5)
                    {
                        int expected = 0;
                        for (int h = coarseMax - 1; h >= 0; h--)
                        {
                            Int3 world = frame.ToWorldCell(new Int3(u, h, v));
                            if (terrain.IsSolidInWorld(placement, world))
                            {
                                expected = h + 1;
                                break;
                            }
                        }

                        Assert.AreEqual(expected, coarseSurface.HeightAt(u, v), $"seed={seed} u={u} v={v}");
                        int fineHeight = fineSurface.HeightAt(u * 2, v * 2);
                        Assert.GreaterOrEqual(fineHeight, 0);
                        if (expected > 0)
                        {
                            Assert.IsFalse(coarseSurface.IsSolid(new Int3(u, expected, v)));
                        }
                    }
                }
            }
        }
    }
}
