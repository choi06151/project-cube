using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>떼가 한 점에 겹쳐 서지 않게 서로 밀어내는 계산. 무거운 쪽(반지름이 큰 쪽)은 덜 밀린다.</summary>
    public class EnemySeparationTests
    {
        [Test]
        public void Overlapping_Pair_IsPushedApart_ByHalfTheOverlapEach()
        {
            var positions = new[] { new CombatVector(0f, 0f), new CombatVector(0.4f, 0f) };
            var radii = new[] { 0.3f, 0.3f };
            var pushes = new CombatVector[2];

            EnemySeparation.Resolve(positions, radii, 2, pushes);

            Assert.AreEqual(-0.1f, pushes[0].X, 0.0001f);
            Assert.AreEqual(0.1f, pushes[1].X, 0.0001f);
            Assert.AreEqual(0f, pushes[0].Z, 0.0001f);
        }

        [Test]
        public void NotTouching_NothingMoves()
        {
            var positions = new[] { new CombatVector(0f, 0f), new CombatVector(2f, 0f) };
            var pushes = new CombatVector[2];

            EnemySeparation.Resolve(positions, new[] { 0.3f, 0.3f }, 2, pushes);

            Assert.AreEqual(0f, pushes[0].Length, 0.0001f);
            Assert.AreEqual(0f, pushes[1].Length, 0.0001f);
        }

        [Test]
        public void BigBody_BarelyMoves_SmallOneGivesWay()
        {
            var positions = new[] { new CombatVector(0f, 0f), new CombatVector(1f, 0f) };
            var radii = new[] { 1.0f, 0.3f };
            var pushes = new CombatVector[2];

            EnemySeparation.Resolve(positions, radii, 2, pushes);

            Assert.Greater(pushes[1].X, -pushes[0].X * 5f);
            Assert.AreEqual(0.3f, pushes[1].X - pushes[0].X, 0.0001f, "둘의 밀림을 더하면 겹친 만큼이다");
        }

        [Test]
        public void SamePoint_StillSeparates_Deterministically()
        {
            var positions = new[] { new CombatVector(1f, 1f), new CombatVector(1f, 1f) };
            var pushesA = new CombatVector[2];
            var pushesB = new CombatVector[2];

            EnemySeparation.Resolve(positions, new[] { 0.3f, 0.3f }, 2, pushesA);
            EnemySeparation.Resolve(positions, new[] { 0.3f, 0.3f }, 2, pushesB);

            Assert.Greater((pushesA[0] - pushesA[1]).Length, 0.5f);
            Assert.AreEqual(pushesA[0].X, pushesB[0].X);
            Assert.AreEqual(pushesA[0].Z, pushesB[0].Z);
        }

        [Test]
        public void Count_LimitsHowManyEntriesAreRead_AndPushesAreOverwritten()
        {
            var positions = new[] { new CombatVector(0f, 0f), new CombatVector(5f, 0f), new CombatVector(0.1f, 0f) };
            var pushes = new[] { new CombatVector(9f, 9f), new CombatVector(9f, 9f), new CombatVector(9f, 9f) };

            EnemySeparation.Resolve(positions, new[] { 0.3f, 0.3f, 0.3f }, 2, pushes);

            Assert.AreEqual(0f, pushes[0].Length, 0.0001f);
            Assert.AreEqual(0f, pushes[1].Length, 0.0001f);
            Assert.AreEqual(9f, pushes[2].X, "count 밖은 건드리지 않는다");
        }
    }
}
