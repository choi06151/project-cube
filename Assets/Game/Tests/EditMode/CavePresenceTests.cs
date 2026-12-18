using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 동굴 안 여부(<see cref="CavePresence"/>): 예전 SlotExplorer._covered 하나가 맡던 세 역할(관찰·충돌 준비·투시)을 이름으로 나눈다.
    /// 값 갱신 규칙(땅에 서 있을 때만 바뀐다)은 그대로다.
    /// </summary>
    public class CavePresenceTests
    {
        [Test]
        public void NewState_IsOutsideTheCave()
        {
            var presence = new CavePresence();

            Assert.IsFalse(presence.InCaveSpace);
            Assert.IsFalse(presence.NeedsFullCollision);
            Assert.IsFalse(presence.SeesThrough(false));
        }

        [Test]
        public void Refresh_WhileGrounded_FollowsTheCaveSpaceReading()
        {
            var presence = new CavePresence();

            presence.Refresh(true, true);
            Assert.IsTrue(presence.InCaveSpace);
            Assert.IsTrue(presence.NeedsFullCollision);

            presence.Refresh(true, false);
            Assert.IsFalse(presence.InCaveSpace);
            Assert.IsFalse(presence.NeedsFullCollision);
        }

        [Test]
        public void Refresh_WhileAirborne_KeepsThePreviousState()
        {
            var presence = new CavePresence();
            presence.Refresh(true, true);

            presence.Refresh(false, false);
            Assert.IsTrue(presence.InCaveSpace, "점프 중 한 칸 높은 열을 지붕으로 오인해 꺼지면 안 된다(반대도 마찬가지)");

            presence.Refresh(true, false);
            presence.Refresh(false, true);
            Assert.IsFalse(presence.InCaveSpace);
        }

        [Test]
        public void Reset_OverridesEvenWhileAirborne()
        {
            var presence = new CavePresence();
            presence.Refresh(true, true);

            presence.Reset(false);

            Assert.IsFalse(presence.InCaveSpace);
            Assert.IsFalse(presence.NeedsFullCollision);
        }

        [Test]
        public void SeesThrough_IsCaveSpaceOrAnActiveCutaway()
        {
            var presence = new CavePresence();
            Assert.IsFalse(presence.SeesThrough(false));
            Assert.IsTrue(presence.SeesThrough(true), "단면만 있어도 투시");

            presence.Reset(true);
            Assert.IsTrue(presence.SeesThrough(false));
            Assert.IsTrue(presence.SeesThrough(true));
        }

        [Test]
        public void CutawayAlone_DoesNotRequireFullCollision()
        {
            var presence = new CavePresence();

            Assert.IsTrue(presence.SeesThrough(true));
            Assert.IsFalse(presence.NeedsFullCollision, "단면 표시는 충돌 준비 판정을 바꾸지 않는다");
        }
    }
}
