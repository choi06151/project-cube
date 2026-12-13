using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Inventory;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>주무기 개편 도감 54종(docs/design/주무기-도감-개편.md)이 카탈로그와 진화·각성 규칙에 그대로 들어갔는지.</summary>
    public sealed class WeaponRosterTests
    {
        [Test]
        public void Catalog_Has54Weapons_WithBookNamesInOrder()
        {
            Assert.AreEqual(54, WeaponCatalog.All.Count);
            for (int i = 0; i < 54; i++)
            {
                Weapon weapon = WeaponCatalog.All[i];
                Assert.AreEqual($"W{i + 1:000}", weapon.Id);
                Assert.AreEqual(WeaponEvolution.BookNameOf(weapon.Id), weapon.DisplayName, weapon.Id);
            }
        }

        [TestCase("W001", "돌", "common")]
        [TestCase("W004", "냄비 뚜껑", "common")]
        [TestCase("W010", "양치기 지팡이", "grass")]
        [TestCase("W014", "태양의 대검", "grass")]
        [TestCase("W017", "사냥꾼의 장궁", "forest")]
        [TestCase("W024", "겨울왕의 깃발창", "snow")]
        [TestCase("W029", "빙룡창", "ice")]
        [TestCase("W034", "용암 대검", "volcano")]
        [TestCase("W039", "바다를 부르는 닻", "lake")]
        [TestCase("W044", "시간을 베는 언월도", "desert")]
        [TestCase("W049", "성좌의 지팡이", "crystal")]
        [TestCase("W054", "대균류의 낫", "mushroom")]
        public void Catalog_UsesRedesignedNamesAndBiomes(string id, string name, string biome)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            Assert.AreEqual(name, weapon.DisplayName);
            Assert.AreEqual(biome, weapon.BiomeId);
        }

        [TestCase("W001", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow)]
        [TestCase("W002", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear)]
        [TestCase("W011", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable)]
        [TestCase("W017", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear)]
        [TestCase("W026", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable)]
        [TestCase("W036", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable)]
        [TestCase("W045", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear)]
        public void Catalog_AttackAndConsumeKind_FollowBookType(string id, WeaponAttackKind attack, WeaponConsumeKind consume)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            Assert.AreEqual(attack, weapon.AttackKind);
            Assert.AreEqual(consume, weapon.ConsumeKind);
        }

        [Test]
        public void EveryWeapon_ConsumeKind_MatchesBookType()
        {
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                WeaponConsumeKind expected = WeaponEvolution.BookKindOf(weapon.Id) switch
                {
                    WeaponBookKind.ThrowOnce => WeaponConsumeKind.SingleThrow,
                    WeaponBookKind.ThrowReturn => WeaponConsumeKind.Returnable,
                    WeaponBookKind.Shot => WeaponConsumeKind.ShotWear,
                    _ => WeaponConsumeKind.HitWear,
                };
                Assert.AreEqual(expected, weapon.ConsumeKind, weapon.Id);
            }
        }

        [TestCase("W001", ItemFamily.Ballistic)]
        [TestCase("W010", ItemFamily.Bind)]
        [TestCase("W014", ItemFamily.Lantern)]
        [TestCase("W027", ItemFamily.Glide)]
        [TestCase("W054", ItemFamily.Hunt)]
        public void Weapon_HasBookFamily(string id, ItemFamily family)
        {
            Assert.AreEqual(family, WeaponCatalog.ById(id).Family);
        }

        [Test]
        public void Description_IsBookAttackText_WithTypeTag()
        {
            string text = WeaponCatalog.DescriptionOf(WeaponCatalog.ById("W010"));
            StringAssert.Contains("굽은 머리로 적을 걸어 내 앞으로 당긴다.", text);
            StringAssert.StartsWith("[근접", text);
            StringAssert.StartsWith("[발사", WeaponCatalog.DescriptionOf(WeaponCatalog.ById("W017")));
            StringAssert.StartsWith("[회수 투척", WeaponCatalog.DescriptionOf(WeaponCatalog.ById("W011")));
        }

        [Test]
        public void EveryWeapon_HasThreeKnownKeys_FirstIsEvolutionKey()
        {
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                IReadOnlyList<string> keys = WeaponEvolution.KeysOf(weapon.Id);
                Assert.AreEqual(3, keys.Count, weapon.Id);
                foreach (string key in keys)
                {
                    Assert.IsNotEmpty(ThreeBiomeCatalogData.BookNumberOf(key), $"{weapon.Id} 열쇠 {key}");
                }

                Assert.IsNotEmpty(WeaponEvolution.EvolvedNameOf(weapon.Id), weapon.Id);
                Assert.IsNotEmpty(WeaponEvolution.AwakenedNameOf(weapon.Id), weapon.Id);
            }
        }

        [Test]
        public void Keys_ComeFromBookNumbers()
        {
            CollectionAssert.AreEqual(new[] { "common-002", "volcano-02", "common-005" }, WeaponEvolution.KeysOf("W001"));
            CollectionAssert.AreEqual(new[] { "grass-07", "forest-08", "common-034" }, WeaponEvolution.KeysOf("W010"));
            Assert.AreEqual("목동왕의 지팡이", WeaponEvolution.EvolvedNameOf("W010"));
            Assert.AreEqual("별몰이 지팡이", WeaponEvolution.AwakenedNameOf("W010"));
        }

        // ── 진화·각성 조건 ──

        [Test]
        public void NoItems_IsBase()
        {
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W010", new CollectedItems()));
        }

        [Test]
        public void KeyAndThreeFamilyItems_Evolves()
        {
            // 양치기 지팡이: 열쇠 양치기 종(grass-07) + 포박 계열 3개.
            var items = new CollectedItems();
            items.Add("grass-07");
            AddFamily(items, ItemFamily.Bind, 3, exclude: "grass-07");
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W010", items));
        }

        [Test]
        public void KeyWithTwoFamilyItems_StaysBase()
        {
            var items = new CollectedItems();
            items.Add("grass-07");
            AddFamily(items, ItemFamily.Bind, 2, exclude: "grass-07");
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W010", items));
        }

        [Test]
        public void ThreeFamilyItemsWithoutKey_StaysBase()
        {
            var items = new CollectedItems();
            AddFamily(items, ItemFamily.Bind, 5, exclude: "grass-07");
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W010", items));
        }

        [Test]
        public void KeyItself_DoesNotCountAsFamilyItem()
        {
            // 돌의 열쇠 납 구슬(G002)은 그 자체가 탄도 계열이다. 열쇠를 여러 개 모아도 계열 3개로 치지 않는다.
            var items = new CollectedItems();
            items.Add("common-002", 4);
            AddFamily(items, ItemFamily.Ballistic, 2, exclude: "common-002");
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W001", items));
        }

        [Test]
        public void StackedFamilyItem_CountsEachCopy()
        {
            var items = new CollectedItems();
            items.Add("grass-07");
            string bindItem = FirstOfFamily(ItemFamily.Bind, exclude: "grass-07");
            items.Add(bindItem, 3);
            Assert.AreEqual(WeaponStage.Evolved, WeaponEvolution.StageOf("W010", items));
        }

        [Test]
        public void AllThreeKeys_NoLongerAwaken_WithoutEvolution()
        {
            // 디렉터 결정 2026-12-13: 각성은 진화한 무기에서 재료 조합으로만 한다(WeaponAwakeningTests).
            var items = new CollectedItems();
            foreach (string key in WeaponEvolution.KeysOf("W010"))
            {
                items.Add(key);
            }

            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W010", items));
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W010", items, new WeaponProgress()));
        }

        [Test]
        public void TwoOfThreeKeys_IsNotAwakened()
        {
            var items = new CollectedItems();
            items.Add("grass-07");
            items.Add("forest-08");
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W010", items));
        }

        [Test]
        public void BareHandsAndUnknown_StayBase()
        {
            var items = new CollectedItems();
            items.Add("grass-07");
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W000", items));
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf("W999", items));
            Assert.AreEqual(WeaponStage.Base, WeaponEvolution.StageOf(null, items));
            Assert.IsEmpty(WeaponEvolution.KeysOf("W000"));
        }

        [Test]
        public void StageName_FollowsStage()
        {
            Assert.AreEqual("양치기 지팡이", WeaponEvolution.NameAt("W010", WeaponStage.Base));
            Assert.AreEqual("목동왕의 지팡이", WeaponEvolution.NameAt("W010", WeaponStage.Evolved));
            Assert.AreEqual("별몰이 지팡이", WeaponEvolution.NameAt("W010", WeaponStage.Awakened));
            StringAssert.Contains("유령 양 떼", WeaponEvolution.TextAt("W010", WeaponStage.Awakened));
        }

        private static void AddFamily(CollectedItems items, ItemFamily family, int count, string exclude)
        {
            int added = 0;
            foreach (ItemDefinition definition in ThreeBiomeCatalogData.Catalog.All)
            {
                if (added == count)
                {
                    return;
                }

                if (definition.Id != exclude && IsFamily(definition.Id, family) && !IsAnyKeyOf("W010", definition.Id) && !IsAnyKeyOf("W001", definition.Id))
                {
                    items.Add(definition.Id);
                    added++;
                }
            }

            Assert.AreEqual(count, added);
        }

        private static string FirstOfFamily(ItemFamily family, string exclude)
        {
            foreach (ItemDefinition definition in ThreeBiomeCatalogData.Catalog.All)
            {
                if (definition.Id != exclude && IsFamily(definition.Id, family) && !IsAnyKeyOf("W010", definition.Id))
                {
                    return definition.Id;
                }
            }

            Assert.Fail("계열 아이템 없음");
            return null;
        }

        private static bool IsFamily(string id, ItemFamily family)
        {
            foreach (ItemFamily f in ThreeBiomeCatalogData.FamiliesOf(id))
            {
                if (f == family)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsAnyKeyOf(string weaponId, string itemId)
        {
            foreach (string key in WeaponEvolution.KeysOf(weaponId))
            {
                if (key == itemId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
