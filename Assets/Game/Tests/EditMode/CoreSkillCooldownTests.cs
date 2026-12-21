using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class CoreSkillCooldownTests
    {
        [Test]
        public void Use_StartsTheCooldown_AndCannotRepeatUntilItEnds()
        {
            var cooldown = new CoreSkillCooldown(8f, 1.5f);

            Assert.IsTrue(cooldown.TryUse());
            Assert.IsFalse(cooldown.TryUse());
            cooldown.Tick(7.9f);
            Assert.IsFalse(cooldown.TryUse());
            cooldown.Tick(0.2f);
            Assert.IsTrue(cooldown.TryUse());
        }

        [Test]
        public void Kill_ShortensTheRemainingTime_NeverBelowZero()
        {
            var cooldown = new CoreSkillCooldown(2f, 1.5f);
            cooldown.TryUse();

            cooldown.NoteKill();
            Assert.AreEqual(0.5f, cooldown.Remaining, 0.0001f);
            cooldown.NoteKill();
            Assert.AreEqual(0f, cooldown.Remaining, 0.0001f);
        }

        [Test]
        public void Reset_MakesItReady()
        {
            var cooldown = new CoreSkillCooldown(8f, 1.5f);
            cooldown.TryUse();

            cooldown.Reset();

            Assert.IsTrue(cooldown.TryUse());
        }

        [Test]
        public void OnlyTheGrassSkillPartGivesTheWindBurst()
        {
            var core = new TriCore();
            core.Equip(TriCoreFace.Mobility, BiomeKind.Grass);
            Assert.IsFalse(core.HasWindBurst);

            core.Equip(TriCoreFace.Skill, BiomeKind.Grass);
            Assert.IsTrue(core.HasWindBurst);
        }
    }
}
