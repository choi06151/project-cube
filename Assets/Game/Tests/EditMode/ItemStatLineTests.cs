using CUBE.Combat;
using CUBE.Inventory;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 누적 아이템 개편안 1절: 모든 아이템에 스탯 한 줄. 첫 계열이 스탯 종류를, 등급이 크기를 정하고 같은 스탯끼리 더한다.
    /// 수치는 PROVISIONAL(확정 아님)이다.
    /// </summary>
    public sealed class ItemStatLineTests
    {
        [TestCase(ItemFamily.Ballistic, ItemStat.AttackPower)]
        [TestCase(ItemFamily.Impact, ItemStat.AttackPower)]
        [TestCase(ItemFamily.Storm, ItemStat.AttackPower)]
        [TestCase(ItemFamily.Strike, ItemStat.AttackSpeed)]
        [TestCase(ItemFamily.Bind, ItemStat.AttackSpeed)]
        [TestCase(ItemFamily.Hunt, ItemStat.AttackSpeed)]
        [TestCase(ItemFamily.Guard, ItemStat.MaxHealth)]
        [TestCase(ItemFamily.Lantern, ItemStat.MaxHealth)]
        [TestCase(ItemFamily.Glide, ItemStat.MoveSpeed)]
        [TestCase(ItemFamily.Pilgrim, ItemStat.MoveSpeed)]
        public void Family_DecidesTheStat(ItemFamily family, ItemStat expected)
        {
            Assert.That(ItemStatLine.StatOf(family), Is.EqualTo(expected));
        }

        [TestCase(ItemGrade.Common, 0.04f)]
        [TestCase(ItemGrade.Rare, 0.06f)]
        [TestCase(ItemGrade.Epic, 0.09f)]
        [TestCase(ItemGrade.Legendary, 0.13f)]
        [TestCase(ItemGrade.Mythic, 0.20f)]
        public void Grade_DecidesTheSize(ItemGrade grade, float expected)
        {
            Assert.That(ItemStatLine.FractionOf(grade), Is.EqualTo(expected).Within(1e-6f));
        }

        [Test]
        public void SameStats_AddUp_AndOnlyTheFirstFamilyCounts()
        {
            var items = new CollectedItems();
            items.Add("grass-02"); // 활강 일반 → 이동 +4%
            items.Add("grass-10"); // 활강 고급 → 이동 +6%
            items.Add("grass-04"); // 타격 일반 → 공속 +4%
            items.Add("grass-17"); // 충격·탄도 전설 → 공격력 +13% (두 번째 계열은 세지 않음)
            items.Add("unknown");

            ItemStatBonus bonus = ItemStatLine.Sum(items);

            Assert.That(bonus.MoveSpeed, Is.EqualTo(0.10f).Within(1e-5f));
            Assert.That(bonus.AttackSpeed, Is.EqualTo(0.04f).Within(1e-5f));
            Assert.That(bonus.AttackPower, Is.EqualTo(0.13f).Within(1e-5f));
            Assert.That(bonus.MaxHealth, Is.EqualTo(0f));
        }

        [Test]
        public void EffectEngine_AppliesSpeedLines_ToCurrentStats()
        {
            var items = new CollectedItems();
            var engine = new ItemEffectEngine(items);
            items.Add("grass-02");
            items.Add("grass-04");

            Assert.That(engine.CurrentStats.MoveSpeed, Is.EqualTo(PlayerStats.DefaultMoveSpeed + 0.04f).Within(1e-5f));
            Assert.That(engine.CurrentStats.AttackSpeed, Is.EqualTo(PlayerStats.DefaultAttackSpeed + 0.04f).Within(1e-5f));
        }
    }
}
