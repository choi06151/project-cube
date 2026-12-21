using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>삼면 코어 오른면(운명) 패시브의 계산 규칙.</summary>
    public sealed class CoreFateRulesTests
    {
        [Test]
        public void FateBiome_ReadsTheRightFace()
        {
            var core = new TriCore();
            Assert.IsNull(core.FateBiome);

            core.Equip(TriCoreFace.Fate, BiomeKind.Volcano);

            Assert.AreEqual(BiomeKind.Volcano, core.FateBiome);
        }

        [Test]
        public void IsBehind_TrueWhenAttackerStandsOppositeTheFacing()
        {
            var enemy = new CombatVector(0f, 0f);
            var facing = new CombatVector(1f, 0f);

            Assert.IsTrue(CoreFateRules.IsBehind(new CombatVector(-2f, 0f), enemy, facing));
            Assert.IsFalse(CoreFateRules.IsBehind(new CombatVector(2f, 0f), enemy, facing));
        }

        [Test]
        public void IsBehind_SideAttackIsNotBehind()
        {
            Assert.IsFalse(CoreFateRules.IsBehind(new CombatVector(0f, 2f), default, new CombatVector(1f, 0f)));
        }

        [Test]
        public void ScaleHeal_RoundsUpAndKeepsZero()
        {
            Assert.AreEqual(0, CoreFateRules.ScaleHeal(0));
            Assert.AreEqual(2, CoreFateRules.ScaleHeal(1));
            Assert.AreEqual(3, CoreFateRules.ScaleHeal(2));
        }

        [Test]
        public void GoldPower_GrowsWithExperienceAndCaps()
        {
            Assert.AreEqual(0, CoreFateRules.GoldPower(9));
            Assert.AreEqual(1, CoreFateRules.GoldPower(10));
            Assert.AreEqual(CoreFateRules.GoldPowerCap, CoreFateRules.GoldPower(10000));
        }

        [Test]
        public void BurnStacks_RaiseTheTickDamageUpToTheCap()
        {
            var status = new EnemyStatus();
            status.ApplyBurn(5f);
            for (int i = 0; i < 10; i++)
            {
                status.AddBurnStack();
            }

            Assert.AreEqual(CoreFateRules.BurnStackCap, status.BurnStacks);
            status.Tick(1f);
            Assert.AreEqual(CoreFateRules.BurnStackCap, status.TakeLingeringDamage());
        }

        [Test]
        public void BurnStacks_ResetWhenTheFireGoesOut()
        {
            var status = new EnemyStatus();
            status.ApplyBurn(1f);
            status.AddBurnStack();
            status.Tick(2f);

            Assert.AreEqual(1, status.BurnStacks);
        }

        [Test]
        public void PoisonMultiplier_DoublesAppliedStacks()
        {
            var status = new EnemyStatus { PoisonStackMultiplier = 2 };

            status.ApplyPoison(2);

            Assert.AreEqual(4, status.PoisonStacks);
        }

        [Test]
        public void AddBurnStack_DoesNothingWhileNotBurning()
        {
            var status = new EnemyStatus();

            status.AddBurnStack();

            Assert.AreEqual(1, status.BurnStacks);
        }
    }
}
