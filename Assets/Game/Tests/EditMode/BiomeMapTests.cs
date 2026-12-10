using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class BiomeMapTests
    {
        [Test]
        public void ForSeed_IsDeterministic_AndBalancesThreeBiomesAcross26OuterSlots()
        {
            BiomeMap first = BiomeMap.ForSeed(12345);
            BiomeMap second = BiomeMap.ForSeed(12345);

            var counts = new int[BiomeMap.BiomeCount];
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (id == CubePlacement.CoreSlotId)
                {
                    Assert.IsFalse(first.TryGetSlotBiome(id, out _));
                    continue;
                }

                Assert.IsTrue(first.TryGetSlotBiome(id, out BiomeKind biome));
                Assert.AreEqual(biome, second.OfSlot(id));
                counts[(int)biome]++;
            }

            int total = 0;
            for (int i = 0; i < counts.Length; i++)
            {
                Assert.GreaterOrEqual(counts[i], 2);
                Assert.LessOrEqual(counts[i], 3);
                total += counts[i];
            }

            Assert.AreEqual(26, total);
        }

        [Test]
        public void Biomes_MoveWithSlotsOnRotation_AndRestore()
        {
            BiomeMap biomes = BiomeMap.ForSeed(777);
            CubePlacement placement = CubePlacement.CreateInitial();
            var targetCell = new Int3(2, 2, 1);
            int originalSlotId = placement.SlotIdAt(targetCell);
            BiomeKind originalBiome = biomes.AtWorldCell(placement, targetCell);

            placement = placement.RotateLayer(Axis.Y, 2, 1);
            int movedSlotId = placement.SlotIdAt(targetCell);
            Assert.AreNotEqual(originalSlotId, movedSlotId);
            Assert.AreEqual(biomes.OfSlot(movedSlotId), biomes.AtWorldCell(placement, targetCell));
            Assert.AreEqual(originalBiome, biomes.OfSlot(originalSlotId));

            placement = placement.RotateLayer(Axis.Y, 2, -1);
            Assert.AreEqual(originalSlotId, placement.SlotIdAt(targetCell));
            Assert.AreEqual(originalBiome, biomes.AtWorldCell(placement, targetCell));
        }

        [Test]
        public void CoreAdjacentBiomes_ReflectCurrentSixNeighbors()
        {
            BiomeMap biomes = BiomeMap.ForSeed(42);
            CubePlacement placement = CubePlacement.CreateInitial();

            Int3[] offsets =
            {
                new Int3(2, 1, 1), // +X
                new Int3(0, 1, 1), // -X
                new Int3(1, 1, 2), // +Z
                new Int3(1, 1, 0), // -Z
                new Int3(1, 2, 1), // +Y
                new Int3(1, 0, 1), // -Y
            };

            BiomeKind[] initial = biomes.CoreAdjacentBiomes(placement);
            Assert.AreEqual(6, initial.Length);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(biomes.AtWorldCell(placement, offsets[i]), initial[i]);
            }

            placement = placement.RotateLayer(Axis.Y, 1, 1);
            placement = placement.RotateLayer(Axis.X, 1, 1);
            BiomeKind[] rotated = biomes.CoreAdjacentBiomes(placement);
            for (int i = 0; i < 6; i++)
            {
                Assert.AreEqual(biomes.AtWorldCell(placement, offsets[i]), rotated[i]);
            }
        }

        [Test]
        public void IdAndDisplayName_CoverAllThreeBiomes()
        {
            Assert.AreEqual("grass", BiomeMap.IdOf(BiomeKind.Grass));
            Assert.AreEqual("forest", BiomeMap.IdOf(BiomeKind.Forest));
            Assert.AreEqual("snow", BiomeMap.IdOf(BiomeKind.Snow));
            Assert.AreEqual("초원", BiomeMap.DisplayName(BiomeKind.Grass));
            Assert.AreEqual("숲", BiomeMap.DisplayName(BiomeKind.Forest));
            Assert.AreEqual("설원", BiomeMap.DisplayName(BiomeKind.Snow));
        }
    }
}
