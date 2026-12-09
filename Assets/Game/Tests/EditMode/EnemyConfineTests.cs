using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 싸움터가 원점이 아닌 곳(지형 위의 평지)에 있어도 적이 그 가운데 기준 정사각형 밖으로 나가지 않는다.
    /// </summary>
    public class EnemyConfineTests
    {
        private static EnemyBrain Create(CombatVector home)
        {
            var stats = new EnemyStats { MaxHealth = 3, WanderSpeed = 4f, WanderRadius = 50f, DetectRange = 1f, LoseRange = 2f };
            return new EnemyBrain(stats, new GlideMovement(), new SeedShot(4f, 7f, 6f, 0.2f, 0.25f), home, 3);
        }

        [Test]
        public void Confine_AroundACenter_KeepsTheEnemyWithinHalfExtentOfThatCenter()
        {
            var center = new CombatVector(100f, -40f);
            EnemyBrain brain = Create(new CombatVector(120f, -20f));

            brain.Confine(center, 6f);

            Assert.AreEqual(106f, brain.Position.X, 0.001f);
            Assert.AreEqual(-34f, brain.Position.Z, 0.001f);
        }

        [Test]
        public void Confine_InsideTheArea_DoesNotMoveTheEnemy()
        {
            EnemyBrain brain = Create(new CombatVector(101f, -41f));

            brain.Confine(new CombatVector(100f, -40f), 6f);

            Assert.AreEqual(101f, brain.Position.X, 0.001f);
            Assert.AreEqual(-41f, brain.Position.Z, 0.001f);
        }
    }
}
