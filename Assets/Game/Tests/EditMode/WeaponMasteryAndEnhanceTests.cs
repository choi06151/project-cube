using System;
using CUBE.Combat;
using CUBE.Loot;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// PRD "주무기 숙련도"·"무기 강화"(2026-12-14 확정).
    /// 처치마다 경험치와 해당 주무기 숙련도가 한 번씩 오른다. 숙련 단계는 이름 앞 접두어로 보이고 무기 특성에 맞는 스탯을 올린다.
    /// 진화하면 숙련이 0·첫 단계로 돌아간다. 강화 시설에서 정해진 경험치를 쓰면 무작위 고유 능력치가 붙고, 부족하면 아무 일도 없다.
    /// 단계별 처치량·증가량·강화 비용·능력치 후보는 미정(PROVISIONAL).
    /// </summary>
    public sealed class WeaponMasteryAndEnhanceTests
    {
        private const string Id = "W010";

        [Test]
        public void OneKill_GivesOneExperienceAndOneMastery()
        {
            var purse = new ExperiencePurse();
            var book = new WeaponMasteryBook();
            KillReward.Grant(purse, book, Id, WeaponStage.Base);
            Assert.AreEqual(KillReward.ExperiencePerKill, purse.Amount);
            Assert.AreEqual(1, book.KillsOf(Id, WeaponStage.Base));
            Assert.AreEqual(0, book.KillsOf("W011", WeaponStage.Base), "다른 무기에는 쌓이지 않는다");
        }

        // 숙련도는 처치 수가 아니라 점수(%)로 쌓인다(디렉터 2026-12-15). 점수는 그 처치가 준 경험치와 같다(적마다 다르게 할 자리).
        [Test]
        public void Grant_MasteryGainEqualsExperienceGiven_SoBiggerKillsFillMore()
        {
            var purse = new ExperiencePurse();
            var book = new WeaponMasteryBook();
            KillReward.Grant(purse, book, Id, WeaponStage.Base, 3);
            Assert.AreEqual(3, purse.Amount);
            Assert.AreEqual(3f, book.PointsOf(Id, WeaponStage.Base), 0.0001f);
        }

        [Test]
        public void ProgressPercent_IsShareOfTheCurrentLevelBand_AndFullAtTop()
        {
            int band = WeaponMastery.KillsForLevel(1) - WeaponMastery.KillsForLevel(0);
            Assert.AreEqual(0f, WeaponMastery.ProgressPercent(0f), 0.001f);
            Assert.AreEqual(50f, WeaponMastery.ProgressPercent(band / 2f), 0.001f);
            Assert.AreEqual(0f, WeaponMastery.ProgressPercent(band), 0.001f, "다음 단계에 들어서면 0 부터 다시");
            Assert.AreEqual(100f, WeaponMastery.ProgressPercent(100000f), 0.001f);
        }

        [Test]
        public void LevelBoundary_ChangesPrefixAndStatTogether()
        {
            var book = new WeaponMasteryBook();
            int before = WeaponMastery.KillsForLevel(1) - 1;
            for (int i = 0; i < before; i++)
            {
                book.RecordKill(Id, WeaponStage.Base);
            }

            int levelBefore = book.LevelOf(Id, WeaponStage.Base);
            string nameBefore = WeaponMastery.PrefixedName("나뭇가지", levelBefore);
            float statBefore = WeaponMastery.BonusFor(WeaponAttackKind.Melee, levelBefore).Amount;

            book.RecordKill(Id, WeaponStage.Base);
            int levelAfter = book.LevelOf(Id, WeaponStage.Base);
            Assert.AreEqual(levelBefore + 1, levelAfter);
            Assert.AreEqual("어색한 나뭇가지", nameBefore);
            Assert.AreEqual("적응된 나뭇가지", WeaponMastery.PrefixedName("나뭇가지", levelAfter));
            Assert.Greater(WeaponMastery.BonusFor(WeaponAttackKind.Melee, levelAfter).Amount, statBefore);
        }

        [Test]
        public void Levels_StopAtLastStage()
        {
            int last = WeaponMastery.LevelCount - 1;
            Assert.AreEqual(last, WeaponMastery.LevelFor(100000));
            Assert.AreEqual("숙련된", WeaponMastery.Prefix(last));
        }

        [Test]
        public void BonusStat_MatchesWeaponNature()
        {
            Assert.AreEqual(ItemStat.AttackPower, WeaponMastery.BonusFor(WeaponAttackKind.Melee, 1).Stat);
            Assert.AreEqual(ItemStat.AttackSpeed, WeaponMastery.BonusFor(WeaponAttackKind.Throw, 1).Stat);
            Assert.AreEqual(0f, WeaponMastery.BonusFor(WeaponAttackKind.Melee, 0).Amount, "첫 단계는 보너스 없음");
        }

        [Test]
        public void Evolving_RestartsMasteryAtFirstStage()
        {
            var book = new WeaponMasteryBook();
            for (int i = 0; i < 50; i++)
            {
                book.RecordKill(Id, WeaponStage.Base);
            }

            Assert.Greater(book.LevelOf(Id, WeaponStage.Base), 0);
            Assert.AreEqual(0, book.KillsOf(Id, WeaponStage.Evolved));
            Assert.AreEqual(0, book.LevelOf(Id, WeaponStage.Evolved));
            book.RecordKill(Id, WeaponStage.Evolved);
            Assert.AreEqual(1, book.KillsOf(Id, WeaponStage.Evolved));
        }

        [Test]
        public void Enhance_WithoutEnoughExperience_ChangesNothing()
        {
            var purse = new ExperiencePurse();
            purse.Add(WeaponEnhancements.Cost - 1);
            var parts = new WeaponEnhancements();
            Assert.IsFalse(parts.TryEnhance(Id, purse, new Random(1), out _));
            Assert.AreEqual(WeaponEnhancements.Cost - 1, purse.Amount);
            Assert.AreEqual(0, parts.PartsOf(Id).Count);
        }

        [Test]
        public void Enhance_SpendsCost_AndAttachesOneRandomPart()
        {
            var purse = new ExperiencePurse();
            purse.Add(WeaponEnhancements.Cost + 3);
            var parts = new WeaponEnhancements();
            Assert.IsTrue(parts.TryEnhance(Id, purse, new Random(7), out WeaponPart part));
            Assert.AreEqual(3, purse.Amount);
            Assert.AreEqual(1, parts.PartsOf(Id).Count);
            Assert.AreEqual(part.Stat, parts.PartsOf(Id)[0].Stat);
            Assert.Greater(part.Amount, 0f);
            Assert.IsFalse(string.IsNullOrEmpty(part.DisplayName));
            Assert.AreEqual(0, parts.PartsOf("W011").Count, "그 무기에만 붙는다");
        }

        [Test]
        public void Enhance_SameSeed_GivesSamePart()
        {
            WeaponPart Roll()
            {
                var purse = new ExperiencePurse();
                purse.Add(WeaponEnhancements.Cost);
                new WeaponEnhancements().TryEnhance(Id, purse, new Random(99), out WeaponPart p);
                return p;
            }

            Assert.AreEqual(Roll().DisplayName, Roll().DisplayName);
        }

        [Test]
        public void ExperiencePurse_NeverGoesNegative()
        {
            var purse = new ExperiencePurse();
            purse.Add(2);
            Assert.IsFalse(purse.TrySpend(3));
            Assert.AreEqual(2, purse.Amount);
            Assert.IsTrue(purse.TrySpend(2));
            Assert.AreEqual(0, purse.Amount);
        }
    }
}
