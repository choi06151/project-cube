using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Loot;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class NineBiomeExpansionTests
    {
        [Test]
        public void BiomeMap_DistributesAllNineBiomesAcross26OuterSlots()
        {
            BiomeMap map = BiomeMap.ForSeed(12345);
            var counts = new Dictionary<BiomeKind, int>();
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (id == CubePlacement.CoreSlotId)
                {
                    continue;
                }

                BiomeKind b = map.OfSlot(id);
                counts[b] = counts.TryGetValue(b, out int c) ? c + 1 : 1;
            }

            Assert.AreEqual(9, counts.Count);
            foreach (KeyValuePair<BiomeKind, int> pair in counts)
            {
                Assert.GreaterOrEqual(pair.Value, 2, $"Biome {pair.Key} should appear at least twice");
                Assert.LessOrEqual(pair.Value, 3, $"Biome {pair.Key} should appear at most 3 times");
            }

            Assert.AreEqual("ice", BiomeMap.IdOf(BiomeKind.Ice));
            Assert.AreEqual("volcano", BiomeMap.IdOf(BiomeKind.Volcano));
            Assert.AreEqual("lake", BiomeMap.IdOf(BiomeKind.Lake));
            Assert.AreEqual("desert", BiomeMap.IdOf(BiomeKind.Desert));
            Assert.AreEqual("crystal", BiomeMap.IdOf(BiomeKind.Crystal));
            Assert.AreEqual("mushroom", BiomeMap.IdOf(BiomeKind.Mushroom));
        }

        [Test]
        public void WeaponCatalog_HasAll27WeaponsAndLootCatalogHas280Items()
        {
            Assert.AreEqual(27, WeaponCatalog.All.Count);
            Assert.IsNotNull(WeaponCatalog.ById("W016"));
            Assert.IsNotNull(WeaponCatalog.ById("W027"));
            Assert.AreEqual("등갓 종자", WeaponCatalog.ById("W027").DisplayName);

            ItemCatalog catalog = ThreeBiomeCatalogData.Catalog;
            string[] allBiomes = { "grass", "forest", "snow", "ice", "volcano", "lake", "desert", "crystal", "mushroom" };
            foreach (string biomeId in allBiomes)
            {
                Assert.AreEqual(20, catalog.ForBiome(biomeId).Count, $"Biome {biomeId} should have 20 items");
            }

            Assert.AreEqual(100, catalog.Common.Count);
            Assert.AreEqual("버섯등 심장", ThreeBiomeCatalogData.NameOf("180"));
        }

        [Test]
        public void AllNineMinibosses_AndAllNineCoreBossPlates_Work()
        {
            MinibossKind[] allMinibosses =
            {
                MinibossKind.ScarecrowKing, MinibossKind.LoomSpider, MinibossKind.FrostWhale,
                MinibossKind.IcebreakerCroc, MinibossKind.TripodCauldron, MinibossKind.NetOctopus,
                MinibossKind.AwningCamel, MinibossKind.OffbeatBellkeeper, MinibossKind.CapDancer,
            };

            foreach (MinibossKind kind in allMinibosses)
            {
                var brain = new MinibossBrain(kind, default);
                brain.Summon();
                Assert.AreEqual(MinibossPhase.Telegraph, brain.Phase);
                Assert.Greater(brain.ActiveHazards.Count, 0);
                Assert.IsNotEmpty(brain.ResourceSlug);
                Assert.IsNotEmpty(brain.DisplayName);
            }

            BiomeKind[] sixNew =
            {
                BiomeKind.Ice, BiomeKind.Volcano,
                BiomeKind.Lake, BiomeKind.Desert,
                BiomeKind.Crystal, BiomeKind.Mushroom,
            };

            var boss = new CoreBossEncounter(sixNew, seed: 42);
            for (int i = 0; i < 30; i++)
            {
                boss.Tick(0.1f, new CombatVector(2f, 1f));
            }

            Assert.Greater(boss.ActiveHazards.Count, 0);
        }

        [Test]
        public void SignatureBuildings_AndCaveRoomThemes_AreDeterministicAndCoverAllBiomes()
        {
            var terrain = new TerrainField(12345, 40);
            BiomeMap biomes = BiomeMap.ForSeed(12345);
            SignatureBuildingPlan buildings = SignatureBuildingPlan.ForTerrain(terrain, biomes);
            SignatureBuildingPlan same = SignatureBuildingPlan.ForTerrain(terrain, biomes);

            Assert.AreEqual(9, buildings.Buildings.Count);
            Assert.AreEqual(buildings.Buildings[0].SourceCell, same.Buildings[0].SourceCell);
            Assert.AreEqual("풍차 마을", SignatureBuildingPlan.DisplayName(BiomeKind.Grass));
            Assert.AreEqual("포자 건조장", SignatureBuildingPlan.DisplayName(BiomeKind.Mushroom));

            CoreEntrancePlan core = CoreEntrancePlan.ForTerrain(terrain);
            CaveRoomThemePlan themes = CaveRoomThemePlan.ForTerrain(terrain, core);
            Assert.AreEqual(terrain.CaveRooms.Count, themes.RoomInfos.Count);
            Assert.Greater(themes.RoomInfos.Count, 0);
        }
    }
}
