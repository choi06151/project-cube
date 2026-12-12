using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Loot;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class WeaponCatalogTests
    {
        [Test]
        public void Catalog_HasFiftyFourWeaponsPlusBareHands()
        {
            Assert.AreEqual(54, WeaponCatalog.All.Count);
            Assert.AreEqual("W000", Weapon.BareHands.Id);
            Assert.IsNotNull(WeaponCatalog.ById("W001"));
            Assert.IsNotNull(WeaponCatalog.ById("W002"));
            Assert.IsNotNull(WeaponCatalog.ById("W054"));
            Assert.IsNull(WeaponCatalog.ById("W055"));
            Assert.AreEqual(WeaponAttackKind.Throw, WeaponCatalog.ById("W001").AttackKind);
            Assert.AreEqual(WeaponConsumeKind.SingleThrow, WeaponCatalog.ById("W001").ConsumeKind);
            Assert.AreEqual(WeaponConsumeKind.Returnable, WeaponCatalog.ById("W007").ConsumeKind);
        }

        // docs/design/군계별-주무기-개편안.md 의 표 순서(군계마다 일반·고급·영웅·전설·신화)대로 W010~W054 를 쓴다.
        [TestCase("W010", "보리 도리깨", "grass")]
        [TestCase("W014", "들판을 접는 가위", "grass")]
        [TestCase("W015", "옹이 손도끼", "forest")]
        [TestCase("W020", "눈삽 방패", "snow")]
        [TestCase("W025", "유빙 송곳", "ice")]
        [TestCase("W034", "칼데라의 심장추", "volcano")]
        [TestCase("W039", "거꾸로 뜨는 등대", "lake")]
        [TestCase("W040", "사암 절단도", "desert")]
        [TestCase("W046", "종지기 음차", "crystal")]
        [TestCase("W054", "균사 직조틀", "mushroom")]
        public void BiomeWeapons_FollowTheRevampTable(string id, string name, string biomeId)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            Assert.AreEqual(name, weapon.DisplayName);
            Assert.AreEqual(biomeId, weapon.BiomeId);
        }

        [Test]
        public void EveryWeapon_HasUniqueIdNameAndDescription_AndEachBiomeHasFive()
        {
            var ids = new HashSet<string>();
            var names = new HashSet<string>();
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                Assert.IsTrue(ids.Add(weapon.Id), weapon.Id);
                Assert.IsTrue(names.Add(weapon.DisplayName), weapon.DisplayName);
                StringAssert.DoesNotContain($"피해 {weapon.Damage}] {weapon.DisplayName}", WeaponCatalog.DescriptionOf(weapon), "설명이 빠진 무기");
                Assert.Greater(weapon.Range, 0f, weapon.Id);
                bool wears = weapon.ConsumeKind == WeaponConsumeKind.HitWear || weapon.ConsumeKind == WeaponConsumeKind.ShotWear;
                Assert.AreEqual(wears, weapon.MaxDurability > 0, weapon.Id);
            }

            foreach (string biomeId in new[] { "grass", "forest", "snow", "ice", "volcano", "lake", "desert", "crystal", "mushroom" })
            {
                Assert.AreEqual(14, WeaponCatalog.PoolForBiome(biomeId).Count, biomeId);
            }
        }

        [Test]
        public void SpawnPick_FollowsGradeWeights_MythicIsTheRarest()
        {
            List<Weapon> pool = WeaponCatalog.PoolForBiome("grass");
            int total = WeaponSpawnWeights.Total(pool);
            var counts = new Dictionary<string, int>();
            for (int roll = 0; roll < total; roll++)
            {
                string id = WeaponSpawnWeights.Pick(pool, roll).Id;
                counts[id] = counts.TryGetValue(id, out int n) ? n + 1 : 1;
            }

            Assert.AreEqual(pool.Count, counts.Count, "모든 무기가 나올 수 있다");
            Assert.Greater(counts["W010"], counts["W011"]);
            Assert.Greater(counts["W011"], counts["W012"]);
            Assert.Greater(counts["W012"], counts["W013"]);
            Assert.Greater(counts["W013"], counts["W014"]);
            Assert.Less(counts["W014"] * 100, total, "신화는 1% 미만");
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
