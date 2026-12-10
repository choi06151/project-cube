using System.Collections.Generic;
using CUBE.Inventory;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 상자 획득 규칙(docs/design/상자-획득-규칙.md): 상자 하나에서 아이템 하나, 보유한 것은 다시 나오지 않고,
    /// 상자가 놓인 군계 전용 풀과 공용 풀에서만 뽑으며, 같은 시드·상자는 항상 같은 결과.
    /// </summary>
    public class LootTests
    {
        private const string Grass = "grass";
        private const string Forest = "forest";

        private static ItemCatalog BuildCatalog(int perBiome = 20, int common = 100)
        {
            var items = new List<ItemDefinition>();
            foreach (string biome in new[] { Grass, Forest })
            {
                for (int i = 0; i < perBiome; i++)
                {
                    items.Add(new ItemDefinition($"{biome}-{i:000}", ItemPool.Biome, biome));
                }
            }

            for (int i = 0; i < common; i++)
            {
                items.Add(new ItemDefinition($"common-{i:000}", ItemPool.Common, null));
            }

            return new ItemCatalog(items);
        }

        private static string ChestId(int n)
        {
            return $"slot(1,0,2)#{n}";
        }

        [Test]
        public void Roll_SameSeedAndChest_GivesTheSameItem()
        {
            ItemCatalog catalog = BuildCatalog();
            var owned = new CollectedItems();

            for (int n = 0; n < 50; n++)
            {
                ItemDefinition a = LootRoller.Roll(catalog, 12345, ChestId(n), Grass, owned);
                ItemDefinition b = LootRoller.Roll(catalog, 12345, ChestId(n), Grass, owned);
                Assert.AreEqual(a.Id, b.Id, $"chest {n}");
            }
        }

        [Test]
        public void Roll_DifferentSeedsOrChests_ReachManyDifferentItems()
        {
            ItemCatalog catalog = BuildCatalog();
            var owned = new CollectedItems();
            var seen = new HashSet<string>();

            for (int n = 0; n < 400; n++)
            {
                seen.Add(LootRoller.Roll(catalog, 7, ChestId(n), Grass, owned).Id);
            }

            Assert.That(seen.Count, Is.GreaterThan(60));
        }

        [Test]
        public void Roll_NeverReturnsAnOwnedItem()
        {
            ItemCatalog catalog = BuildCatalog();
            var owned = new CollectedItems();
            for (int i = 0; i < 90; i++)
            {
                owned.Add($"common-{i:000}");
            }

            for (int i = 0; i < 10; i++)
            {
                owned.Add($"grass-{i:000}");
            }

            for (int n = 0; n < 500; n++)
            {
                ItemDefinition item = LootRoller.Roll(catalog, 99, ChestId(n), Grass, owned);
                Assert.IsFalse(owned.Contains(item.Id), $"chest {n} gave owned {item.Id}");
            }
        }

        [Test]
        public void Roll_OnlyGivesThisBiomesItemsOrCommonOnes()
        {
            ItemCatalog catalog = BuildCatalog();
            var owned = new CollectedItems();

            for (int n = 0; n < 600; n++)
            {
                ItemDefinition item = LootRoller.Roll(catalog, 4, ChestId(n), Grass, owned);
                bool ok = item.Pool == ItemPool.Common || item.BiomeId == Grass;
                Assert.IsTrue(ok, $"chest {n} gave {item.Id}");
            }
        }

        [Test]
        public void Roll_BiomeShare_IsAboutFortyPercent()
        {
            ItemCatalog catalog = BuildCatalog();
            var owned = new CollectedItems();
            int biome = 0;
            const int Trials = 4000;

            for (int n = 0; n < Trials; n++)
            {
                if (LootRoller.Roll(catalog, 2026, ChestId(n), Forest, owned).Pool == ItemPool.Biome)
                {
                    biome++;
                }
            }

            double share = biome * 100.0 / Trials;
            Assert.That(share, Is.InRange(36.0, 44.0), $"군계 전용 비율 {share:0.0}%");
        }

        [Test]
        public void Roll_EveryEligibleItem_CanAppear()
        {
            ItemCatalog catalog = BuildCatalog(perBiome: 6, common: 6);
            var owned = new CollectedItems();
            var seen = new HashSet<string>();

            for (int n = 0; n < 3000; n++)
            {
                seen.Add(LootRoller.Roll(catalog, 31, ChestId(n), Grass, owned).Id);
            }

            Assert.AreEqual(12, seen.Count, "이 군계 6종 + 공용 6종이 모두 나와야 한다");
        }

        [Test]
        public void Roll_WhenTheBiomePoolIsEmpty_FallsBackToCommon()
        {
            ItemCatalog catalog = BuildCatalog(perBiome: 3, common: 10);
            var owned = new CollectedItems();
            for (int i = 0; i < 3; i++)
            {
                owned.Add($"grass-{i:000}");
            }

            for (int n = 0; n < 200; n++)
            {
                ItemDefinition item = LootRoller.Roll(catalog, 5, ChestId(n), Grass, owned);
                Assert.AreEqual(ItemPool.Common, item.Pool);
            }
        }

        [Test]
        public void Roll_WhenCommonPoolIsEmpty_FallsBackToTheBiomePool()
        {
            ItemCatalog catalog = BuildCatalog(perBiome: 5, common: 4);
            var owned = new CollectedItems();
            for (int i = 0; i < 4; i++)
            {
                owned.Add($"common-{i:000}");
            }

            for (int n = 0; n < 200; n++)
            {
                ItemDefinition item = LootRoller.Roll(catalog, 5, ChestId(n), Grass, owned);
                Assert.AreEqual(Grass, item.BiomeId);
            }
        }

        [Test]
        public void Roll_WhenNothingIsLeft_ReturnsNull()
        {
            ItemCatalog catalog = BuildCatalog(perBiome: 2, common: 2);
            var owned = new CollectedItems();
            owned.Add("grass-000");
            owned.Add("grass-001");
            owned.Add("common-000");
            owned.Add("common-001");

            Assert.IsNull(LootRoller.Roll(catalog, 1, ChestId(0), Grass, owned));
        }

        [Test]
        public void Open_GivesOneItem_AndAddsItToTheInventory()
        {
            var inventory = new CollectedItems();
            var opener = new ChestOpener(BuildCatalog(), 12345, inventory);

            ChestOpenResult result = opener.Open(ChestId(1), Grass);

            Assert.AreEqual(ChestOpenStatus.Opened, result.Status);
            Assert.IsNotNull(result.Item);
            Assert.AreEqual(1, inventory.Count);
            Assert.IsTrue(inventory.Contains(result.Item.Id));
        }

        [Test]
        public void Open_SameChestTwice_GivesNothingTheSecondTime()
        {
            var inventory = new CollectedItems();
            var opener = new ChestOpener(BuildCatalog(), 12345, inventory);

            opener.Open(ChestId(1), Grass);
            ChestOpenResult second = opener.Open(ChestId(1), Grass);

            Assert.AreEqual(ChestOpenStatus.AlreadyOpened, second.Status);
            Assert.IsNull(second.Item);
            Assert.AreEqual(1, inventory.Count);
            Assert.IsTrue(opener.IsOpened(ChestId(1)));
        }

        [Test]
        public void Open_ManyChests_NeverGivesADuplicate()
        {
            var inventory = new CollectedItems();
            var opener = new ChestOpener(BuildCatalog(), 777, inventory);

            // 목록 전체가 140종(군계 20×2 + 공용 100)이라 그보다 적게 연다.
            for (int n = 0; n < 130; n++)
            {
                ChestOpenResult result = opener.Open(ChestId(n), n % 2 == 0 ? Grass : Forest);
                Assert.AreEqual(ChestOpenStatus.Opened, result.Status, $"chest {n}");
            }

            Assert.AreEqual(130, inventory.Count, "중복이 있으면 칸 수가 130보다 작다");
            for (int i = 0; i < inventory.Count; i++)
            {
                Assert.AreEqual(1, inventory[i].Count, inventory[i].Id);
            }
        }

        [Test]
        public void Open_WhenNothingIsLeft_ReportsExhausted_AndMarksTheChestOpened()
        {
            ItemCatalog catalog = BuildCatalog(perBiome: 1, common: 1);
            var inventory = new CollectedItems();
            inventory.Add("grass-000");
            inventory.Add("common-000");
            var opener = new ChestOpener(catalog, 1, inventory);

            ChestOpenResult result = opener.Open(ChestId(0), Grass);

            Assert.AreEqual(ChestOpenStatus.PoolExhausted, result.Status);
            Assert.IsNull(result.Item);
            Assert.AreEqual(ChestOpenStatus.AlreadyOpened, opener.Open(ChestId(0), Grass).Status);
        }

        [Test]
        public void Open_SameSeedAndOrder_GivesTheSameSequence()
        {
            var inventoryA = new CollectedItems();
            var inventoryB = new CollectedItems();
            var a = new ChestOpener(BuildCatalog(), 42, inventoryA);
            var b = new ChestOpener(BuildCatalog(), 42, inventoryB);

            for (int n = 0; n < 40; n++)
            {
                Assert.AreEqual(a.Open(ChestId(n), Grass).Item.Id, b.Open(ChestId(n), Grass).Item.Id, $"chest {n}");
            }
        }

        [Test]
        public void ChestCount_IsTargetPlusMinusThree_AndDeterministic()
        {
            var seen = new HashSet<int>();
            for (int seed = 0; seed < 600; seed++)
            {
                for (int slot = 0; slot < 27; slot++)
                {
                    int count = ChestCountPolicy.CountFor(seed, $"slot{slot}");
                    Assert.That(count, Is.InRange(ChestCountPolicy.Target - ChestCountPolicy.Tolerance, ChestCountPolicy.Target + ChestCountPolicy.Tolerance));
                    Assert.AreEqual(count, ChestCountPolicy.CountFor(seed, $"slot{slot}"));
                    seen.Add(count);
                }
            }

            Assert.AreEqual(7, ChestCountPolicy.Target);
            Assert.AreEqual(3, ChestCountPolicy.Tolerance);
            Assert.AreEqual(7, seen.Count, "4~10 일곱 값이 모두 나와야 한다");
        }

        [Test]
        public void CollectedItems_Contains_ReportsOwnedIds()
        {
            var items = new CollectedItems();
            items.Add("a");

            Assert.IsTrue(items.Contains("a"));
            Assert.IsFalse(items.Contains("b"));
        }
    }
}
