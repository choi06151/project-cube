using System;
using System.Collections.Generic;
using System.Linq;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>지형이 슬롯(노출 면)의 군계를 읽는지, 면이 다른 군계끼리 만나는 큐브 모서리에 인공 단차가 없는지.</summary>
    public sealed class FaceSlotTerrainTests
    {
        private static readonly BiomeKind[] Six =
        {
            BiomeKind.Grass, BiomeKind.Lake, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Desert, BiomeKind.Volcano,
        };

        [Test]
        public void BiomeAt_ReadsTheSlotOfTheFaceTheCellLiesOn()
        {
            BiomeMap biomes = BiomeMap.ForSeed(12345);
            var terrain = new TerrainField(12345, SlotScale.DefaultSlotCells, biomes);
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                Int3 cell = SlotCenterSurfaceCell(terrain, id);
                Assert.AreEqual(biomes.OfFaceSlot(id), terrain.BiomeAt(cell), $"slot {id}");
            }
        }

        [Test]
        public void BiomeAt_CornerCube_ThreeFacesGiveThreeDifferentBiomes()
        {
            BiomeMap biomes = BiomeMap.ForSeed(99);
            var terrain = new TerrainField(99, SlotScale.DefaultSlotCells, biomes);
            var corner = new Int3(2, 2, 2);
            var seen = new HashSet<BiomeKind>();
            foreach (int face in new[] { 1, 3, 5 })
            {
                int id = FaceSlots.IdOf(corner, face);
                BiomeKind biome = terrain.BiomeAt(SlotCenterSurfaceCell(terrain, id));
                Assert.AreEqual(biomes.FaceBiomes[face], biome);
                seen.Add(biome);
            }

            Assert.AreEqual(3, seen.Count);
        }

        [Test]
        public void WithoutBiomes_BiomeAtIsGrass()
        {
            var terrain = new TerrainField(5, 40);
            Assert.AreEqual(BiomeKind.Grass, terrain.BiomeAt(new Int3(10, 119, 10)));
        }

        [Test]
        public void Water_OnlyAppearsOnTheLakeFace()
        {
            foreach (int seed in new[] { 12345, 7, 31337 })
            {
                BiomeMap biomes = BiomeMap.ForSeed(seed, Six);
                var terrain = new TerrainField(seed, SlotScale.DefaultSlotCells, biomes);
                int lakeFace = Array.IndexOf(biomes.FaceBiomes.ToArray(), BiomeKind.Lake);
                int waterOnLake = 0;
                for (int face = 0; face < 6; face++)
                {
                    FaceFrame frame = FaceFrame.ForNormal(FaceSlots.Normal(face), terrain.WorldSize);
                    for (int u = 0; u < terrain.WorldSize; u += 12)
                    {
                        for (int v = 0; v < terrain.WorldSize; v += 12)
                        {
                            Int3 cell = frame.ToWorldCell(new Int3(u, terrain.WorldSize - 1, v));
                            bool water = terrain.IsWaterAt(cell);
                            if (face == lakeFace)
                            {
                                waterOnLake += water ? 1 : 0;
                            }
                            else if (biomes.FaceBiomes[face] == BiomeKind.Grass || biomes.FaceBiomes[face] == BiomeKind.Forest)
                            {
                                // 초원·숲에는 작은 얕은 연못만 있다(디렉터 결정 2026-12-12).
                                Assert.That(terrain.WaterDepthAt(cell), Is.LessThanOrEqualTo(2), $"seed {seed}: 면 {face} 연못이 깊다 ({u},{v})");
                            }
                            else
                            {
                                Assert.IsFalse(water, $"seed {seed}: 호수·연못이 아닌 면 {face} 에 물이 있다 ({u},{v})");
                            }
                        }
                    }
                }

                Assert.Greater(waterOnLake, 0, $"seed {seed}: 호수 면에 물이 없다");
            }
        }

        [Test]
        public void CubeEdges_BetweenFacesOfDifferentBiomes_HaveNoArtificialStep()
        {
            int steps = 0;
            int samples = 0;
            foreach (int seed in new[] { 12345, 7, 31337, 2026 })
            {
                BiomeMap biomes = BiomeMap.ForSeed(seed, Six);
                var terrain = new TerrainField(seed, SlotScale.DefaultSlotCells, biomes);
                int last = terrain.WorldSize - 1;

                // 서로 수직인 두 큰 면이 만나는 12개 모서리: 모서리에서 한 칸 안쪽 양쪽 면의 지면 높이 차.
                for (int a = 0; a < 3; a++)
                {
                    int b = (a + 1) % 3;
                    int along = (a + 2) % 3;
                    foreach (int sa in new[] { 0, last })
                    {
                        foreach (int sb in new[] { 0, last })
                        {
                            int inA = sa == 0 ? 1 : last - 1;
                            int inB = sb == 0 ? 1 : last - 1;
                            for (int t = 8; t < last - 8; t += 6)
                            {
                                int[] p1 = new int[3];
                                int[] p2 = new int[3];
                                p1[a] = sa; p1[b] = inB; p1[along] = t;
                                p2[a] = inA; p2[b] = sb; p2[along] = t;
                                int r1 = terrain.ElevationAt(new Int3(p1[0], p1[1], p1[2]));
                                int r2 = terrain.ElevationAt(new Int3(p2[0], p2[1], p2[2]));
                                steps += Math.Abs(r1 - r2) >= 3 ? 1 : 0;
                                samples++;
                            }
                        }
                    }
                }
            }

            Assert.That(steps / (double)samples, Is.LessThanOrEqualTo(0.05), $"모서리 단차 {steps}/{samples}");
        }

        private static Int3 SlotCenterSurfaceCell(TerrainField terrain, int faceSlotId)
        {
            Int3 cell = FaceSlots.CellOf(faceSlotId);
            int face = FaceSlots.FaceOf(faceSlotId);
            FaceFrame frame = FaceFrame.ForNormal(FaceSlots.Normal(face), terrain.WorldSize);
            int size = terrain.SlotSize;
            int u0 = SlotOrigin(cell, frame.Right) * size;
            int v0 = SlotOrigin(cell, frame.Forward) * size;
            return frame.ToWorldCell(new Int3(u0 + (size / 2), terrain.WorldSize - 1, v0 + (size / 2)));
        }

        private static int SlotOrigin(Int3 cell, Int3 axis)
        {
            int dot = (cell.X * axis.X) + (cell.Y * axis.Y) + (cell.Z * axis.Z);
            return axis.X + axis.Y + axis.Z > 0 ? dot : 2 + dot;
        }
    }
}
