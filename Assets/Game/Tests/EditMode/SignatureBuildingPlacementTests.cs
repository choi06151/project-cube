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

        // 면 규모 지형에서는 슬롯 정중앙이 용암 못·물틈일 수 있다. 건물은 같은 슬롯의 가까운 마른 땅으로 비켜 앉는다.
        [TestCase(12345)]
        [TestCase(1)]
        [TestCase(777)]
        public void Buildings_StandOnDrySafeGround_InsideTheirSlot(int seed)
        {
            BiomeKind[][] sets =
            {
                new[] { BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake },
                new[] { BiomeKind.Desert, BiomeKind.Crystal, BiomeKind.Mushroom, BiomeKind.Grass, BiomeKind.Lake, BiomeKind.Forest },
            };
            foreach (BiomeKind[] set in sets)
            {
                BiomeMap biomes = BiomeMap.ForSeed(seed, set);
                var terrain = new TerrainField(seed, SlotScale.DefaultSlotCells, biomes);
                foreach (SignatureBuildingSpot spot in SignatureBuildingPlan.ForTerrain(terrain, biomes).Buildings)
                {
                    SurfaceZone zone = terrain.ZoneAt(spot.SourceCell);
                    GroundEffect effect = GroundEffects.Evaluate(zone, WeatherKind.Clear);
                    Assert.That(effect.Blocked || effect.BurnPerSecond > 0f || effect.Wet, Is.False, $"{spot.Biome}: the building stands on {zone}");
                    Assert.That(terrain.BiomeAt(spot.SourceCell), Is.EqualTo(spot.Biome));

                    Int3 slot = CubePlacement.OriginalPositionOf(spot.SlotId);
                    int size = terrain.SlotSize;
                    Assert.That(new Int3(spot.SourceCell.X / size, spot.SourceCell.Y / size, spot.SourceCell.Z / size), Is.EqualTo(slot));
                }
            }
        }
    }
}
