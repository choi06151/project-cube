using System.Collections.Generic;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// docs/design/아이템-등장-등급-외곽선.md: 표시 색은 논리 카탈로그의 ID별 등급으로만 정한다.
    /// 기대값은 docs/design/누적-아이템-도감-개편.md · 공용-누적-아이템-도감-개편.md · 군계별-주무기-개편안.md 의 표에서 옮겼다.
    /// </summary>
    public sealed class ItemGradeTests
    {
        [Test]
        public void EveryCatalogItem_HasAGrade_NoneMissing()
        {
            var missing = new List<string>();
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
            {
                if (!ItemGradeCatalog.TryGetItemGrade(item.Id, out _))
                {
                    missing.Add(item.Id);
                }
            }

            Assert.That(ThreeBiomeCatalogData.Catalog.All.Count, Is.EqualTo(280));
            Assert.That(missing, Is.Empty, "등급 미배정(결측) 누적 아이템");
        }

        [Test]
        public void GradeCounts_MatchTheItemBooks()
        {
            var counts = new Dictionary<ItemGrade, int>();
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
            {
                ItemGradeCatalog.TryGetItemGrade(item.Id, out ItemGrade grade);
                counts[grade] = counts.TryGetValue(grade, out int n) ? n + 1 : 1;
            }

            // 개편 도감 배분: 군계마다 5·6·5·3·1, 공용 25·30·25·15·5(2026-12-12).
            Assert.That(counts[ItemGrade.Common], Is.EqualTo(70));
            Assert.That(counts[ItemGrade.Rare], Is.EqualTo(84));
            Assert.That(counts[ItemGrade.Epic], Is.EqualTo(70));
            Assert.That(counts[ItemGrade.Legendary], Is.EqualTo(42));
            Assert.That(counts[ItemGrade.Mythic], Is.EqualTo(14));
        }

        [TestCase("grass-01", ItemGrade.Common)]
        [TestCase("grass-06", ItemGrade.Rare)]
        [TestCase("grass-12", ItemGrade.Epic)]
        [TestCase("grass-17", ItemGrade.Legendary)]
        [TestCase("grass-20", ItemGrade.Mythic)]
        [TestCase("common-001", ItemGrade.Common)]
        [TestCase("common-004", ItemGrade.Rare)]
        public void ItemGrade_FollowsTheBook(string id, ItemGrade expected)
        {
            Assert.That(ItemGradeCatalog.TryGetItemGrade(id, out ItemGrade grade), Is.True);
            Assert.That(grade, Is.EqualTo(expected));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("999")]
        [TestCase("001")]
        [TestCase("W010")]
        public void UnknownItem_HasNoGrade(string id)
        {
            Assert.That(ItemGradeCatalog.TryGetItemGrade(id, out _), Is.False);
        }

        // 군계별 5종은 개편안 표 순서대로 일반·고급·영웅·전설·신화다.
        [TestCase("W010", ItemGrade.Common)]
        [TestCase("W011", ItemGrade.Rare)]
        [TestCase("W012", ItemGrade.Epic)]
        [TestCase("W013", ItemGrade.Legendary)]
        [TestCase("W014", ItemGrade.Mythic)]
        [TestCase("W025", ItemGrade.Common)]
        [TestCase("W046", ItemGrade.Rare)]
        [TestCase("W054", ItemGrade.Mythic)]
        public void BiomeWeapon_HasTheRevampGrade(string id, ItemGrade expected)
        {
            Assert.That(ItemGradeCatalog.TryGetWeaponGrade(id, out ItemGrade grade), Is.True);
            Assert.That(grade, Is.EqualTo(expected));
            Assert.That(ItemGradeCatalog.WeaponGradeStatusOf(id), Is.EqualTo(WeaponGradeStatus.Assigned));
        }

        [TestCase("W001")]
        [TestCase("W002")]
        [TestCase("W009")]
        public void CommonPoolWeapon_IsUndecided_AndHasNoOutline(string id)
        {
            Assert.That(ItemGradeCatalog.TryGetWeaponGrade(id, out _), Is.False);
            Assert.That(ItemGradeCatalog.WeaponGradeStatusOf(id), Is.EqualTo(WeaponGradeStatus.CommonUndecided));
        }

        [TestCase(null)]
        [TestCase("W000")]
        [TestCase("W055")]
        public void BareHands_HasNoGrade(string id)
        {
            Assert.That(ItemGradeCatalog.TryGetWeaponGrade(id, out _), Is.False);
            Assert.That(ItemGradeCatalog.WeaponGradeStatusOf(id), Is.EqualTo(WeaponGradeStatus.NotAWeapon));
        }

        [Test]
        public void EveryCatalogWeapon_IsClassified()
        {
            int assigned = 0;
            foreach (CUBE.Combat.Weapon weapon in CUBE.Combat.WeaponCatalog.All)
            {
                WeaponGradeStatus status = ItemGradeCatalog.WeaponGradeStatusOf(weapon.Id);
                Assert.That(status, Is.Not.EqualTo(WeaponGradeStatus.NotAWeapon), weapon.Id);
                assigned += status == WeaponGradeStatus.Assigned ? 1 : 0;
            }

            Assert.That(assigned, Is.EqualTo(45));
        }

        [TestCase(ItemGrade.Common, "일반")]
        [TestCase(ItemGrade.Rare, "고급")]
        [TestCase(ItemGrade.Epic, "영웅")]
        [TestCase(ItemGrade.Legendary, "전설")]
        [TestCase(ItemGrade.Mythic, "신화")]
        public void DisplayName_IsKorean(ItemGrade grade, string expected)
        {
            Assert.That(ItemGradeCatalog.DisplayName(grade), Is.EqualTo(expected));
        }
    }
}
