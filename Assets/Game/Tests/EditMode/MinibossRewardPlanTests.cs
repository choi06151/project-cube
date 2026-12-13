using System;
using System.Collections.Generic;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 중간보스 보상(PRD "아이템·적 개편 결정" 2026-12-12): 그 군계의 가치 높은 주무기나 누적 아이템 가운데 하나, 반반.
    /// 영웅 등급 이상(PROVISIONAL)에서 고르고, 이미 가진 누적 아이템과 들고 있는 무기는 뺀다.
    /// </summary>
    public class MinibossRewardPlanTests
    {
        private static readonly string[] Weapons = { "W010", "W011", "W012", "W013", "W014" };
        private static readonly string[] Items = { "I01", "I02", "I03", "I04", "I05", "I06" };

        private static readonly Dictionary<string, ItemGrade> Grades = new()
        {
            { "W010", ItemGrade.Common }, { "W011", ItemGrade.Rare }, { "W012", ItemGrade.Epic },
            { "W013", ItemGrade.Legendary }, { "W014", ItemGrade.Mythic },
            { "I01", ItemGrade.Common }, { "I02", ItemGrade.Rare }, { "I03", ItemGrade.Epic },
            { "I04", ItemGrade.Epic }, { "I05", ItemGrade.Legendary }, { "I06", ItemGrade.Mythic },
        };

        [Test]
        public void Roll_IsHalfWeaponHalfItem_AndAlwaysEpicOrBetter()
        {
            int weapons = 0;
            const int Runs = 2000;
            for (int seed = 0; seed < Runs; seed++)
            {
                MinibossReward reward = Roll(seed);
                Assert.AreNotEqual(MinibossRewardKind.None, reward.Kind);
                Assert.GreaterOrEqual(Grades[reward.Id], ItemGrade.Epic, reward.Id);
                weapons += reward.Kind == MinibossRewardKind.Weapon ? 1 : 0;
                Assert.AreEqual(reward.Kind == MinibossRewardKind.Weapon, reward.Id.StartsWith("W"));
            }

            Assert.That(weapons / (float)Runs, Is.InRange(0.45f, 0.55f));
        }

        [Test]
        public void Roll_IsDeterministic_AndDiffersByBiome()
        {
            var seen = new HashSet<string>();
            for (int seed = 0; seed < 50; seed++)
            {
                Assert.AreEqual(Roll(seed).Id, Roll(seed).Id);
                seen.Add(Roll(seed, biomeId: "grass").Id + "/" + Roll(seed, biomeId: "snow").Id);
            }

            Assert.Greater(seen.Count, 5);
        }

        [Test]
        public void OwnedItems_AndTheHeldWeapon_AreNeverOffered()
        {
            var owned = new HashSet<string> { "I03", "I05" };
            for (int seed = 0; seed < 500; seed++)
            {
                MinibossReward reward = Roll(seed, owned: owned, held: "W013");
                Assert.IsFalse(owned.Contains(reward.Id), reward.Id);
                Assert.AreNotEqual("W013", reward.Id);
            }
        }

        [Test]
        public void WhenOneSideHasNothingLeft_TheOtherSideIsGiven()
        {
            var ownsAllGoodItems = new HashSet<string> { "I03", "I04", "I05", "I06" };
            for (int seed = 0; seed < 200; seed++)
            {
                Assert.AreEqual(MinibossRewardKind.Weapon, Roll(seed, owned: ownsAllGoodItems).Kind);
                Assert.AreEqual(MinibossRewardKind.Item, Roll(seed, weapons: Array.Empty<string>()).Kind);
            }
        }

        [Test]
        public void WhenNothingEpicIsLeft_FallsBackToLowerGrades_AndNoneOnlyWhenEmpty()
        {
            var ownsAllGoodItems = new HashSet<string> { "I03", "I04", "I05", "I06" };
            string[] lowWeapons = { "W010", "W011" };
            for (int seed = 0; seed < 200; seed++)
            {
                MinibossReward reward = Roll(seed, weapons: lowWeapons, owned: ownsAllGoodItems);
                Assert.AreNotEqual(MinibossRewardKind.None, reward.Kind);
                Assert.Less(Grades[reward.Id], ItemGrade.Epic);
            }

            Assert.AreEqual(MinibossRewardKind.None, Roll(1, weapons: Array.Empty<string>(), items: Array.Empty<string>()).Kind);
        }

        [Test]
        public void UngradedEntries_AreNotTreatedAsHighValue()
        {
            string[] weapons = { "W999", "W012" };
            for (int seed = 0; seed < 200; seed++)
            {
                MinibossReward reward = Roll(seed, weapons: weapons, items: Array.Empty<string>());
                Assert.AreEqual("W012", reward.Id);
            }
        }

        private static MinibossReward Roll(
            int seed, string biomeId = "grass", string[] weapons = null, string[] items = null, HashSet<string> owned = null, string held = null)
        {
            return MinibossRewardPlan.Roll(
                seed, biomeId, weapons ?? Weapons, items ?? Items, GradeOf, GradeOf,
                id => owned != null && owned.Contains(id), held);
        }

        private static ItemGrade? GradeOf(string id)
        {
            return Grades.TryGetValue(id, out ItemGrade grade) ? grade : (ItemGrade?)null;
        }
    }
}
