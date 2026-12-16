using System.Collections.Generic;
using CUBE.Inventory;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 군계 시너지의 근거(디렉터 결정 2026-12-16, 롤체 특성 방식): 같은 군계 아이템을 서로 다른 종류로 모을수록 단계가 오른다.
    /// 시너지 이름은 군계 이름이고, 같은 아이템을 겹쳐 먹어도 한 번만 센다. 단계 숫자는 시험값이다.
    /// </summary>
    public sealed class BiomeSynergyTests
    {
        private static readonly Dictionary<string, string> BiomeOf = new()
        {
            ["forest-01"] = "forest",
            ["forest-02"] = "forest",
            ["forest-03"] = "forest",
            ["forest-04"] = "forest",
            ["volcano-01"] = "volcano",
            ["volcano-02"] = "volcano",
            ["common-001"] = null,
        };

        private static string Lookup(string id) => BiomeOf.TryGetValue(id, out string biome) ? biome : null;

        private static CollectedItems Items(params string[] ids)
        {
            var items = new CollectedItems();
            foreach (string id in ids)
            {
                items.Add(id);
            }

            return items;
        }

        [Test]
        public void TierOf_FollowsThresholds()
        {
            Assert.AreEqual(0, BiomeSynergy.TierOf(0));
            Assert.AreEqual(0, BiomeSynergy.TierOf(1));
            Assert.AreEqual(1, BiomeSynergy.TierOf(2));
            Assert.AreEqual(1, BiomeSynergy.TierOf(3));
            Assert.AreEqual(2, BiomeSynergy.TierOf(4));
            Assert.AreEqual(2, BiomeSynergy.TierOf(5));
            Assert.AreEqual(3, BiomeSynergy.TierOf(6));
            Assert.AreEqual(3, BiomeSynergy.TierOf(20));
        }

        [Test]
        public void NextThreshold_IsTheNextTierOrZeroAtTop()
        {
            Assert.AreEqual(2, BiomeSynergy.NextThreshold(0));
            Assert.AreEqual(2, BiomeSynergy.NextThreshold(1));
            Assert.AreEqual(4, BiomeSynergy.NextThreshold(2));
            Assert.AreEqual(6, BiomeSynergy.NextThreshold(4));
            Assert.AreEqual(0, BiomeSynergy.NextThreshold(6));
            Assert.AreEqual(0, BiomeSynergy.NextThreshold(9));
        }

        [Test]
        public void Standing_CountsOnlyThatBiomesItems()
        {
            IReadOnlyList<BiomeSynergyEntry> standing = BiomeSynergy.Standing(Items("forest-01", "volcano-01", "forest-02"), Lookup);

            Assert.AreEqual(2, standing.Count);
            BiomeSynergyEntry forest = standing[0];
            Assert.AreEqual("forest", forest.BiomeId);
            Assert.AreEqual(2, forest.Count);
            Assert.AreEqual(1, forest.Tier);
            Assert.AreEqual(4, forest.Next);
            Assert.AreEqual("volcano", standing[1].BiomeId);
            Assert.AreEqual(1, standing[1].Count);
            Assert.AreEqual(0, standing[1].Tier);
            Assert.AreEqual(2, standing[1].Next);
        }

        [Test]
        public void Standing_CountsEachItemOnce_EvenWhenStacked()
        {
            var items = new CollectedItems();
            items.Add("forest-01", 5);

            IReadOnlyList<BiomeSynergyEntry> standing = BiomeSynergy.Standing(items, Lookup);

            Assert.AreEqual(1, standing.Count);
            Assert.AreEqual(1, standing[0].Count);
        }

        [Test]
        public void Standing_IgnoresCommonAndUnknownItems()
        {
            IReadOnlyList<BiomeSynergyEntry> standing = BiomeSynergy.Standing(Items("common-001", "zzz-999"), Lookup);
            Assert.AreEqual(0, standing.Count);
        }

        [Test]
        public void Standing_SortsByCountThenFirstAcquired()
        {
            IReadOnlyList<BiomeSynergyEntry> standing = BiomeSynergy.Standing(
                Items("volcano-01", "forest-01", "forest-02", "forest-03"),
                Lookup);

            Assert.AreEqual("forest", standing[0].BiomeId);
            Assert.AreEqual(3, standing[0].Count);
            Assert.AreEqual("volcano", standing[1].BiomeId);

            IReadOnlyList<BiomeSynergyEntry> tie = BiomeSynergy.Standing(Items("volcano-01", "forest-01"), Lookup);
            Assert.AreEqual("volcano", tie[0].BiomeId);
            Assert.AreEqual("forest", tie[1].BiomeId);
        }

        [Test]
        public void Standing_EmptyOrNullItems_IsEmpty()
        {
            Assert.AreEqual(0, BiomeSynergy.Standing(new CollectedItems(), Lookup).Count);
            Assert.AreEqual(0, BiomeSynergy.Standing(null, Lookup).Count);
        }

        [Test]
        public void ItemsOf_ListsThatBiomesItemsInAcquiredOrder()
        {
            IReadOnlyList<string> ids = BiomeSynergy.ItemsOf("forest", Items("forest-02", "volcano-01", "forest-01"), Lookup);
            CollectionAssert.AreEqual(new[] { "forest-02", "forest-01" }, ids);
        }
    }
}
