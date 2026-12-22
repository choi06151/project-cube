using System;
using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class MotionShotTests
    {
        private static readonly CombatVector East = new(1f, 0f);
        private static readonly Func<CombatVector, CombatVector, bool> Open = (_, _) => false;

        [Test]
        public void FliesStraight_AndEndsAtRange()
        {
            var shot = new MotionShot(new MotionShotFlight { Speed = 10f, Range = 2f }, default, East);
            shot.Step(0.1f, default, null, Open);
            Assert.That(shot.Position.X, Is.EqualTo(1f).Within(0.001f));
            Assert.That(shot.Done, Is.False);
            shot.Step(0.1f, default, null, Open);
            Assert.That(shot.Done, Is.True);
        }

        [Test]
        public void StandingShot_StaysForItsLife()
        {
            var shot = new MotionShot(new MotionShotFlight { Life = 0.5f }, new CombatVector(3f, 1f), East);
            shot.Step(0.4f, default, null, Open);
            Assert.That(shot.Done, Is.False);
            Assert.That(shot.Position.X, Is.EqualTo(3f));
            shot.Step(0.2f, default, null, Open);
            Assert.That(shot.Done, Is.True);
        }

        [Test]
        public void Homing_TurnsTowardTarget_NoFasterThanItsRate()
        {
            var shot = new MotionShot(new MotionShotFlight { Speed = 1f, Range = 100f, Homing = 90f }, default, East);
            shot.Step(0.5f, default, new CombatVector(0f, 50f), Open);
            double degrees = Math.Atan2(shot.Direction.Z, shot.Direction.X) * 180.0 / Math.PI;
            Assert.That(degrees, Is.EqualTo(45.0).Within(1.0));
        }

        [Test]
        public void Homing_DoesNotOvershootTarget()
        {
            var shot = new MotionShot(new MotionShotFlight { Speed = 1f, Range = 100f, Homing = 720f }, default, East);
            shot.Step(0.5f, default, new CombatVector(10f, 10f), Open);
            Assert.That(shot.Direction.X, Is.EqualTo(shot.Direction.Z).Within(0.02f));
        }

        [Test]
        public void Wall_BouncesOnce_ThenEnds()
        {
            var shot = new MotionShot(new MotionShotFlight { Speed = 10f, Range = 100f, Bounces = 1 }, default, new CombatVector(1f, 1f));
            Func<CombatVector, CombatVector, bool> wall = (_, to) => to.X > 1f || to.X < -1f;
            for (int i = 0; i < 3; i++)
            {
                shot.Step(0.1f, default, null, wall);
            }

            Assert.That(shot.Direction.X, Is.LessThan(0f));
            Assert.That(shot.Direction.Z, Is.GreaterThan(0f));
            Assert.That(shot.Done, Is.False);
            for (int i = 0; i < 6; i++)
            {
                shot.Step(0.1f, default, null, wall);
            }

            Assert.That(shot.Done, Is.True);
        }

        [Test]
        public void Returning_HoversThenComesBackToOwner()
        {
            var shot = new MotionShot(new MotionShotFlight { Speed = 10f, Range = 2f, Life = 0.3f, Returns = true }, default, East);
            for (int i = 0; i < 2; i++)
            {
                shot.Step(0.1f, default, null, Open);
            }

            Assert.That(shot.Returning, Is.False);
            for (int i = 0; i < 4; i++)
            {
                shot.Step(0.1f, default, null, Open);
            }

            Assert.That(shot.Returning, Is.True);
            for (int i = 0; i < 5; i++)
            {
                shot.Step(0.1f, new CombatVector(0f, 1f), null, Open);
            }

            Assert.That(shot.Done, Is.True);
            Assert.That(shot.Position.Z, Is.EqualTo(1f).Within(0.01f));
        }

        [Test]
        public void Returning_TurnsBackAtWall()
        {
            var shot = new MotionShot(new MotionShotFlight { Speed = 10f, Range = 9f, Returns = true }, default, East);
            Func<CombatVector, CombatVector, bool> wall = (_, to) => to.X > 1.5f;
            for (int i = 0; i < 2; i++)
            {
                shot.Step(0.1f, default, null, wall);
            }

            Assert.That(shot.Returning, Is.True);
            Assert.That(shot.Done, Is.False);
        }
    }
}
