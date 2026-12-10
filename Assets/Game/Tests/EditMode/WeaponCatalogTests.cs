using CUBE.Combat;
using CUBE.Loot;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class WeaponCatalogTests
    {
        [Test]
        public void ThreeBiomeCatalog_HasFifteenWeaponsPlusBareHands()
        {
            Assert.AreEqual(27, WeaponCatalog.All.Count);
            Assert.AreEqual("W000", Weapon.BareHands.Id);
            Assert.IsNotNull(WeaponCatalog.ById("W001"));
            Assert.IsNotNull(WeaponCatalog.ById("W002"));
            Assert.IsNotNull(WeaponCatalog.ById("W015"));
            Assert.IsNotNull(WeaponCatalog.ById("W027"));
            Assert.AreEqual(WeaponAttackKind.Throw, WeaponCatalog.ById("W001").AttackKind);
            Assert.AreEqual(WeaponConsumeKind.SingleThrow, WeaponCatalog.ById("W001").ConsumeKind);
            Assert.AreEqual(WeaponConsumeKind.Returnable, WeaponCatalog.ById("W007").ConsumeKind);
            Assert.AreEqual(WeaponEffectKind.Pull, WeaponCatalog.ById("W012").EffectKind);
            Assert.AreEqual(WeaponEffectKind.WetSplash, WeaponCatalog.ById("W015").EffectKind);
        }

        [Test]
        public void ThreeBiomeLootCatalog_Has160UniqueItemsAcrossThreeBiomesAndCommon()
        {
            ItemCatalog catalog = ThreeBiomeCatalogData.Catalog;
            Assert.AreEqual(20, catalog.ForBiome("grass").Count);
            Assert.AreEqual(20, catalog.ForBiome("forest").Count);
            Assert.AreEqual(20, catalog.ForBiome("snow").Count);
            Assert.AreEqual(100, catalog.Common.Count);
            Assert.AreEqual("고무 심장", ThreeBiomeCatalogData.NameOf("001"));
            Assert.AreEqual("관통 영수증", ThreeBiomeCatalogData.NameOf("G001"));
        }

        [Test]
        public void PlanWithBiomes_AssignsSlotBiomeToEveryChest()
        {
            var terrain = new TerrainField(12345, 40);
            BiomeMap biomes = BiomeMap.ForSeed(12345);
            var spots = ChestPlanner.Plan(terrain, biomes);
            Assert.Greater(spots.Count, 0);
            foreach (ChestSpot spot in spots)
            {
                Assert.IsNotEmpty(spot.BiomeId);
                Assert.AreEqual(20, ThreeBiomeCatalogData.Catalog.ForBiome(spot.BiomeId).Count);
            }
        }
    }
}
