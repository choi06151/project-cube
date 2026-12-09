using CUBE.Combat;
using CUBE.Player;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>2D 외형이 쓰는 값: 지면 방향 → 화면 4방향, 화살표가 가리킬 공격 도달 거리.</summary>
    public class ScreenFacingTests
    {
        private const float D = 0.70710677f;

        // 아이소메트릭 카메라(yaw 45°): 화면 오른쪽 = (+x, -z), 화면 위 = (+x, +z).
        [TestCase(D, -D, PlayerFacing.East)]
        [TestCase(-D, D, PlayerFacing.West)]
        [TestCase(D, D, PlayerFacing.North)]
        [TestCase(-D, -D, PlayerFacing.South)]
        [TestCase(0.5f, -0.866f, PlayerFacing.East)]
        [TestCase(0.866f, 0.5f, PlayerFacing.North)]
        public void Choose_PicksTheNearestScreenDirection(float x, float z, PlayerFacing expected)
        {
            Assert.AreEqual(expected, ScreenFacing.Choose(new CombatVector(x, z), PlayerFacing.South));
        }

        // 월드 +x 는 화면 오른쪽 위 대각선(정확히 45°)이다.
        [Test]
        public void Choose_OnADiagonal_KeepsThePreviousDirection_SoItDoesNotFlicker()
        {
            var diagonal = new CombatVector(1f, 0f);

            Assert.AreEqual(PlayerFacing.East, ScreenFacing.Choose(diagonal, PlayerFacing.East));
            Assert.AreEqual(PlayerFacing.North, ScreenFacing.Choose(diagonal, PlayerFacing.North));
            Assert.AreEqual(PlayerFacing.North, ScreenFacing.Choose(new CombatVector(1f, 0.05f), PlayerFacing.North));
        }

        [Test]
        public void Choose_ZeroDirection_KeepsThePreviousDirection()
        {
            Assert.AreEqual(PlayerFacing.West, ScreenFacing.Choose(default, PlayerFacing.West));
        }

        [Test]
        public void AttackReach_IsTheLeapDistance()
        {
            var brain = new EnemyBrain(
                new EnemyStats(), new HopMovement(), new LeapAttack(2.2f, 2.8f, 0.38f, 0.8f, 0.55f), default);

            Assert.AreEqual(2.8f, brain.AttackReach, 0.001f);
        }
    }
}
