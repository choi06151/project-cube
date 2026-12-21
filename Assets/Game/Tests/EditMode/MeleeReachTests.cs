using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class MeleeReachTests
    {
        private static readonly CombatVector East = new(1f, 0f);

        [Test]
        public void InStrip_CountsTheTargetRadiusOnEverySide()
        {
            Assert.IsTrue(MeleeReach.InStrip(new CombatVector(2.4f, 0f), East, 0f, 2f, 0.5f, 0.5f));
            Assert.IsTrue(MeleeReach.InStrip(new CombatVector(1f, -0.9f), East, 0f, 2f, 0.5f, 0.5f));
            Assert.IsFalse(MeleeReach.InStrip(new CombatVector(2.6f, 0f), East, 0f, 2f, 0.5f, 0.5f));
            Assert.IsFalse(MeleeReach.InStrip(new CombatVector(1f, 1.1f), East, 0f, 2f, 0.5f, 0.5f));
            Assert.IsFalse(MeleeReach.InStrip(new CombatVector(-0.6f, 0f), East, 0f, 2f, 0.5f, 0.5f));
        }

        [Test]
        public void CanCloseIn_OnlyInsideTheConeAndTheDistance()
        {
            Assert.IsTrue(MeleeReach.CanCloseIn(new CombatVector(3f, 1f), East, 3f, 0.5f, 0.5f));
            Assert.IsFalse(MeleeReach.CanCloseIn(new CombatVector(1f, 3f), East, 5f, 0.5f, 0.5f), "옆은 겨눈 쪽이 아니다");
            Assert.IsFalse(MeleeReach.CanCloseIn(new CombatVector(4f, 0f), East, 3f, 0.5f, 0.5f), "너무 멀다");
            Assert.IsFalse(MeleeReach.CanCloseIn(new CombatVector(0f, 0f), East, 3f, 0.5f, 0.5f), "겹쳐 있으면 방향이 없다");
        }

        [Test]
        public void ApproachDistance_StopsShortAndNeverOvershootsTheStep()
        {
            Assert.AreEqual(1f, MeleeReach.ApproachDistance(2.5f, 0.5f, 1f, 3f), 0.0001f);
            Assert.AreEqual(3f, MeleeReach.ApproachDistance(10f, 0.5f, 1f, 3f), 0.0001f);
            Assert.AreEqual(0f, MeleeReach.ApproachDistance(1f, 0.5f, 1f, 3f), 0.0001f, "이미 붙어 있으면 물러나지 않는다");
        }
    }
}
