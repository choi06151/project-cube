using System.Collections.Generic;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 개편 도감(docs/design/누적-아이템-도감-개편.md 180종, 공용-누적-아이템-도감-개편.md 100종)으로 카탈로그를 교체했는지 본다.
    /// 기대값은 두 문서의 표에서 옮겼다.
    /// </summary>
    public sealed class ItemRosterTests
    {
        private static readonly string[] Biomes = { "grass", "forest", "snow", "ice", "volcano", "lake", "desert", "crystal", "mushroom" };

        [Test]
        public void Catalog_Holds180BiomeItemsAnd100Common_FromTheNewBooks()
        {
            ItemCatalog catalog = ThreeBiomeCatalogData.Catalog;
            Assert.That(catalog.All.Count, Is.EqualTo(280));
            foreach (string biome in Biomes)
            {
                Assert.That(catalog.ForBiome(biome).Count, Is.EqualTo(20), biome);
            }

            Assert.That(catalog.Common.Count, Is.EqualTo(100));
            Assert.That(catalog.Find("001"), Is.Null, "옛 도감 번호는 더 나오지 않는다");
        }

        [Test]
        public void EveryBiome_Has5Common6Rare5Epic3Legendary1Mythic_AndCommonPool25_30_25_15_5()
        {
            foreach (string biome in Biomes)
            {
                CollectionAssert.AreEqual(new[] { 5, 6, 5, 3, 1 }, GradeCounts(ThreeBiomeCatalogData.Catalog.ForBiome(biome)), biome);
            }

            CollectionAssert.AreEqual(new[] { 25, 30, 25, 15, 5 }, GradeCounts(ThreeBiomeCatalogData.Catalog.Common));
        }

        [TestCase("grass-01", "초원-01", "네잎클로버", ItemGrade.Common, ItemFamily.Pilgrim)]
        [TestCase("grass-04", "초원-04", "농부의 숫돌", ItemGrade.Common, ItemFamily.Strike)]
        [TestCase("grass-17", "초원-17", "폭풍의 눈", ItemGrade.Legendary, ItemFamily.Impact)]
        [TestCase("grass-20", "초원-20", "해시계 왕관", ItemGrade.Mythic, ItemFamily.Lantern)]
        [TestCase("common-001", "G001", "새총 고무줄", ItemGrade.Common, ItemFamily.Ballistic)]
        [TestCase("common-010", "G010", "유성우 성도", ItemGrade.Mythic, ItemFamily.Ballistic)]
        [TestCase("common-011", "G011", "가죽 손목띠", ItemGrade.Common, ItemFamily.Strike)]
        public void Entry_FollowsTheBook(string id, string bookNumber, string name, ItemGrade grade, ItemFamily firstFamily)
        {
            Assert.That(ThreeBiomeCatalogData.BookNumberOf(id), Is.EqualTo(bookNumber));
            Assert.That(ThreeBiomeCatalogData.NameOf(id), Is.EqualTo(name));
            Assert.That(ItemGradeCatalog.TryGetItemGrade(id, out ItemGrade actual), Is.True);
            Assert.That(actual, Is.EqualTo(grade));
            Assert.That(ThreeBiomeCatalogData.FamiliesOf(id)[0], Is.EqualTo(firstFamily));
        }

        [Test]
        public void MultiFamilyItem_KeepsTheBookOrder()
        {
            CollectionAssert.AreEqual(new[] { ItemFamily.Impact, ItemFamily.Ballistic }, ThreeBiomeCatalogData.FamiliesOf("grass-17"));
        }

        [Test]
        public void Description_IsTheBookEffectText()
        {
            Assert.That(ThreeBiomeCatalogData.DescriptionOf("grass-04"), Is.EqualTo("근접 피해 +10%."));
            Assert.That(ThreeBiomeCatalogData.DescriptionOf("common-001"), Is.EqualTo("투척 사거리와 속도 +25%."));
        }

        [Test]
        public void CommonPool_HasTenItemsPerFamily()
        {
            var counts = new Dictionary<ItemFamily, int>();
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.Common)
            {
                ItemFamily family = ThreeBiomeCatalogData.FamiliesOf(item.Id)[0];
                counts[family] = counts.TryGetValue(family, out int n) ? n + 1 : 1;
            }

            Assert.That(counts.Count, Is.EqualTo(10));
            foreach (int count in counts.Values)
            {
                Assert.That(count, Is.EqualTo(10));
            }
        }

        private static int[] GradeCounts(IReadOnlyList<ItemDefinition> items)
        {
            var counts = new int[5];
            foreach (ItemDefinition item in items)
            {
                Assert.That(ItemGradeCatalog.TryGetItemGrade(item.Id, out ItemGrade grade), Is.True, item.Id);
                counts[(int)grade]++;
            }

            return counts;
        }
    }
}
