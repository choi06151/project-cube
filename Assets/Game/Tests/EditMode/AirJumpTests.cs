using CUBE.Combat;
using CUBE.Player;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class AirJumpTests
    {
        private const float Step = 0.02f;

        // 땅에서 뛰어 코요테 시간이 지난 공중 상태로 만든다.
        private static AirbornePhysics Airborne(int airJumps)
        {
            var air = new AirbornePhysics { MaxAirJumps = airJumps };
            air.Tick(Step, true, true, false, 0f);
            for (int i = 0; i < 10; i++)
            {
                air.Tick(Step, false, false, false, 1f);
            }

            return air;
        }

        private static bool Jumps(AirbornePhysics air)
        {
            air.Tick(Step, false, true, false, 1f);
            return air.VerticalSpeed == AirbornePhysics.JumpSpeed;
        }

        [Test]
        public void WithoutAirJumps_PressingInTheAirDoesNothing()
        {
            Assert.IsFalse(Jumps(Airborne(0)));
        }

        [Test]
        public void OneAirJump_WorksOnceUntilLanding()
        {
            AirbornePhysics air = Airborne(1);

            Assert.IsTrue(Jumps(air));
            air.Tick(Step, false, false, false, 1.5f);
            Assert.IsFalse(Jumps(air));

            air.Tick(1f, false, false, false, 0.5f);
            air.Tick(Step, true, false, false, 0f);
            air.Tick(Step, true, true, false, 0f);
            air.Tick(Step, false, false, false, 1f);
            air.Tick(1f, false, false, false, 1f);
            Assert.IsTrue(Jumps(air));
        }

        [Test]
        public void WalkingOffALedge_StillAllowsTheAirJump()
        {
            var air = new AirbornePhysics { MaxAirJumps = 1 };
            air.Tick(Step, true, false, false, 2f);
            air.Tick(1f, false, false, false, 1f);

            Assert.IsTrue(Jumps(air));
        }

        [Test]
        public void WhilePlunging_NoAirJump()
        {
            AirbornePhysics air = Airborne(1);
            air.Plunge();

            Assert.IsFalse(Jumps(air));
        }

        [Test]
        public void OnlyTheGrassMobilityPartGivesTheAirJumpAndFallImmunity()
        {
            var core = new TriCore();
            Assert.AreEqual(0, core.AirJumps);
            Assert.IsFalse(core.PreventsFallDamage);

            core.Equip(TriCoreFace.Skill, BiomeKind.Grass);
            Assert.AreEqual(0, core.AirJumps);

            core.Equip(TriCoreFace.Mobility, BiomeKind.Grass);
            Assert.AreEqual(1, core.AirJumps);
            Assert.IsTrue(core.PreventsFallDamage);
        }
    }
}
