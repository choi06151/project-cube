using CUBE.Player;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 3D 캡슐 이동의 수직 계산(중력·점프·코요테 타임·점프 버퍼·천장·낙하 높이·단차 한계)을 엔진 없이 검증한다(디렉터 요청 2026-12-11).
    /// 수치(중력, 점프 높이, 단차 한계 등)는 PROVISIONAL 이다.
    /// </summary>
    public class AirbornePhysicsTests
    {
        private const float Dt = 1f / 120f;

        // 평지(높이 0)에서 simulate 하는 작은 지형 모델: 높이가 0 아래로 내려가면 착지한다.
        private static void Fall(AirbornePhysics body, ref float height, float ground, float dt, bool jump = false, float ceiling = float.MaxValue)
        {
            bool onGround = height <= ground + 0.0001f && body.VerticalSpeed <= 0f;
            float displacement = body.Tick(dt, onGround, jump, ceilingHit: false, height);
            height += displacement;
            if (height > ceiling)
            {
                height = ceiling;
                body.Tick(0f, false, false, ceilingHit: true, height);
            }

            if (height < ground)
            {
                height = ground;
            }
        }

        [Test]
        public void JumpSpeed_ReachesTheConfiguredApexHeight()
        {
            float apex = AirbornePhysics.JumpSpeed * AirbornePhysics.JumpSpeed / (2f * AirbornePhysics.Gravity);
            Assert.AreEqual(AirbornePhysics.JumpApexHeight, apex, 0.001f);
        }

        [Test]
        public void Jump_FromGround_PeaksNearTheApexAndLandsBack()
        {
            var body = new AirbornePhysics();
            float height = 0f;
            Fall(body, ref height, 0f, Dt, jump: true);
            float peak = height;
            int frames = 0;
            while (frames < 2000 && !(height <= 0.0001f && frames > 5))
            {
                Fall(body, ref height, 0f, Dt);
                peak = System.Math.Max(peak, height);
                frames++;
            }

            Assert.AreEqual(AirbornePhysics.JumpApexHeight, peak, AirbornePhysics.JumpApexHeight * 0.03f);
            float expectedAir = 2f * AirbornePhysics.JumpSpeed / AirbornePhysics.Gravity;
            Assert.AreEqual(expectedAir, frames * Dt, 0.05f);
            Fall(body, ref height, 0f, Dt);
            Assert.IsTrue(body.JustLanded, "땅에 닿은 다음 프레임에 착지로 판정");
        }

        [Test]
        public void Tick_OnGround_HasZeroVerticalSpeedAndIsGrounded()
        {
            var body = new AirbornePhysics();
            float displacement = body.Tick(Dt, true, false, false, 0f);
            Assert.IsTrue(body.Grounded);
            Assert.AreEqual(0f, body.VerticalSpeed);
            Assert.AreEqual(0f, displacement, 0.0001f);
        }

        [Test]
        public void Gravity_AcceleratesTheFallAndStopsAtTerminalSpeed()
        {
            var body = new AirbornePhysics();
            float height = 1000f;
            for (int i = 0; i < 2000; i++)
            {
                height += body.Tick(Dt, false, false, false, height);
            }

            Assert.AreEqual(-AirbornePhysics.MaxFallSpeed, body.VerticalSpeed, 0.001f);
        }

        [Test]
        public void CeilingHit_WhileRising_StopsTheRiseImmediately()
        {
            var body = new AirbornePhysics();
            body.Tick(Dt, true, true, false, 0f);
            Assert.Greater(body.VerticalSpeed, 0f);
            body.Tick(Dt, false, false, ceilingHit: true, 0.3f);
            Assert.LessOrEqual(body.VerticalSpeed, 0f);
        }

        [Test]
        public void CeilingHit_WhileFalling_DoesNotChangeTheFall()
        {
            var body = new AirbornePhysics();
            body.Tick(Dt, false, false, false, 5f);
            float before = body.VerticalSpeed;
            body.Tick(Dt, false, false, ceilingHit: true, 5f);
            Assert.Less(body.VerticalSpeed, before + 0.0001f);
        }

        [Test]
        public void CoyoteTime_AllowsAJumpJustAfterWalkingOffAnEdge()
        {
            var body = new AirbornePhysics();
            body.Tick(Dt, true, false, false, 0f);
            body.Tick(0.03f, false, false, false, 0f);
            body.Tick(Dt, false, true, false, 0f);
            Assert.Greater(body.VerticalSpeed, 0f, "코요테 시간 안의 점프");
        }

        [Test]
        public void CoyoteTime_ExpiresAfterItsWindow()
        {
            var body = new AirbornePhysics();
            body.Tick(Dt, true, false, false, 0f);
            body.Tick(AirbornePhysics.CoyoteSeconds + 0.1f, false, false, false, 0f);
            body.Tick(Dt, false, true, false, -1f);
            Assert.Less(body.VerticalSpeed, 0f, "허공에서 늦게 누른 점프는 무효");
        }

        [Test]
        public void JumpBuffer_JumpsOnLandingWhenPressedJustBeforeTouchdown()
        {
            var body = new AirbornePhysics();
            body.Tick(Dt, false, false, false, 1f);
            body.Tick(Dt, false, true, false, 0.9f);
            Assert.Less(body.VerticalSpeed, 0f);
            body.Tick(0.03f, true, false, false, 0f);
            Assert.Greater(body.VerticalSpeed, 0f, "버퍼된 점프가 착지 순간 발동");
        }

        [Test]
        public void JumpBuffer_ForgetsAPressThatCameTooEarly()
        {
            var body = new AirbornePhysics();
            body.Tick(Dt, false, true, false, 3f);
            body.Tick(AirbornePhysics.JumpBufferSeconds + 0.2f, false, false, false, 2f);
            body.Tick(Dt, true, false, false, 0f);
            Assert.AreEqual(0f, body.VerticalSpeed, 0.0001f);
        }

        [Test]
        public void Landing_ReportsTheDropFromThePeakOnce()
        {
            var body = new AirbornePhysics();
            float height = 5f;
            int guard = 0;
            bool landed = false;
            float drop = 0f;
            while (guard++ < 4000 && !landed)
            {
                Fall(body, ref height, 0f, Dt);
                if (body.JustLanded)
                {
                    landed = true;
                    drop = body.LastLandingDrop;
                }
            }

            Assert.IsTrue(landed);
            Assert.AreEqual(5f, drop, 0.05f);
            body.Tick(Dt, true, false, false, 0f);
            Assert.IsFalse(body.JustLanded, "착지는 한 번만 알린다");
        }

        [Test]
        public void Landing_FromAJumpOnTheSameFloor_IsOnlyTheApexHeight()
        {
            var body = new AirbornePhysics();
            float height = 0f;
            Fall(body, ref height, 0f, Dt, jump: true);
            float drop = -1f;
            for (int i = 0; i < 2000; i++)
            {
                Fall(body, ref height, 0f, Dt);
                if (body.JustLanded)
                {
                    drop = body.LastLandingDrop;
                    break;
                }
            }

            Assert.AreEqual(AirbornePhysics.JumpApexHeight, drop, AirbornePhysics.JumpApexHeight * 0.05f);
        }

        [Test]
        public void JumpOntoALedge_LandsOnTheHigherFloorAndMeasuresDropFromThere()
        {
            // 높이 1.0 의 턱(걸어서는 못 오른다) 위로 점프해 올라탄다.
            var body = new AirbornePhysics();
            float height = 0f;
            const float Ledge = 1.0f;
            Fall(body, ref height, 0f, Dt, jump: true);
            bool landedOnLedge = false;
            for (int i = 0; i < 2000; i++)
            {
                // 턱 위로 올라선 뒤에는 바닥이 Ledge 이다.
                float ground = height > Ledge - 0.05f && body.VerticalSpeed < 0f ? Ledge : 0f;
                Fall(body, ref height, ground, Dt);
                if (body.JustLanded && ground == Ledge)
                {
                    landedOnLedge = true;
                    Assert.AreEqual(AirbornePhysics.JumpApexHeight - Ledge, body.LastLandingDrop, 0.1f);
                    break;
                }
            }

            Assert.IsTrue(landedOnLedge);
        }

        [TestCase(0.0f, true)]
        [TestCase(0.25f, true)]
        [TestCase(0.5f, true)]
        [TestCase(0.51f, false)]
        [TestCase(1.0f, false)]
        public void AutoStep_OnlyLiftsSmallSteps(float ledge, bool expected)
        {
            Assert.AreEqual(expected, AirbornePhysics.CanAutoStep(ledge));
        }

        [TestCase(0.5f, true)]
        [TestCase(1.0f, true)]
        [TestCase(1.4f, true)]
        [TestCase(1.6f, false)]
        [TestCase(2.0f, false)]
        [TestCase(3.0f, false)]
        public void Jump_CanClimbLedgesAboveAutoStepButBelowTheApex(float ledge, bool expected)
        {
            Assert.AreEqual(expected, AirbornePhysics.CanJumpOnto(ledge));
        }

        [Test]
        public void OneFullBlockCliff_NeedsAJump_AndAJumpIsEnough()
        {
            // 큐브 칸 하나(= 월드 1.0)의 턱: 걸어서는 안 되고 점프로는 된다.
            Assert.IsFalse(AirbornePhysics.CanAutoStep(1.0f));
            Assert.IsTrue(AirbornePhysics.CanJumpOnto(1.0f));
        }

        [Test]
        public void DropToBlocks_ConvertsWorldDropToFineBlocks()
        {
            Assert.AreEqual(8, AirbornePhysics.DropToBlocks(4f, 0.5f));
            Assert.AreEqual(0, AirbornePhysics.DropToBlocks(0f, 0.5f));
            Assert.AreEqual(0, AirbornePhysics.DropToBlocks(-2f, 0.5f));
        }

        [Test]
        public void Reset_ClearsMotionAndPeak()
        {
            var body = new AirbornePhysics();
            body.Tick(Dt, false, false, false, 10f);
            body.Reset(2f);
            Assert.AreEqual(0f, body.VerticalSpeed);
            body.Tick(Dt, true, false, false, 2f);
            Assert.IsFalse(body.JustLanded);
        }
    }
}
