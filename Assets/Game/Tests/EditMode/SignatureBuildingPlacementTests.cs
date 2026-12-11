using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>시그니처 건물은 꼭짓점·모서리 슬롯보다 각 큰 면의 안쪽(중앙) 슬롯을 우선해 큐브 뷰에서 잘 보이게 한다.</summary>
    public class SignatureBuildingPlacementTests
    {
        [TestCase(12345)]
        [TestCase(1)]
        [TestCase(777)]
        [TestCase(31415)]
        [TestCase(99)]
        public void Buildings_PreferTheCenterSlotOfTheirBigFace_OverCornersAndEdges(int seed)
        {
            var terrain = new TerrainField(seed, 40);
            BiomeMap biomes = BiomeMap.ForSeed(seed);
            SignatureBuildingPlan plan = SignatureBuildingPlan.ForTerrain(terrain, biomes);

            Assert.That(plan.Buildings.Count, Is.EqualTo(BiomeMap.BiomesPerRun));
            foreach (SignatureBuildingSpot spot in plan.Buildings)
            {
                int bestRank = int.MaxValue;
                for (int slot = 0; slot < FaceSlots.Count; slot++)
                {
                    if (biomes.OfFaceSlot(slot) == spot.Biome)
                    {
                        bestRank = System.Math.Min(bestRank, FaceSlots.ExposedCount(FaceSlots.CellOf(slot)));
                    }
                }

                int chosenRank = FaceSlots.ExposedCount(CubePlacement.OriginalPositionOf(spot.SlotId));
                Assert.That(chosenRank, Is.EqualTo(bestRank), $"{spot.Biome}: a slot with exposed count {bestRank} exists, but the building sits on one with {chosenRank}");
                Assert.That(chosenRank, Is.EqualTo(1), $"{spot.Biome}: a whole big face of one biome has a center slot");
            }
        }
    }
}
