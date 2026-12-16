using CUBE.Inventory;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 왼쪽 "발동 아이템" 열의 근거(디렉터 결정 2026-12-16): 아이템의 발동 조건이 충족된 순간 그 칸이 켜졌다가 서서히 꺼진다.
    /// 시너지(장비 둘의 짝)가 아니라 아이템 하나의 효과가 실제로 일어났는지를 기록한다.
    /// </summary>
    public sealed class ItemActivityTests
    {
        [Test]
        public void NeverFired_IsDark()
        {
            var activity = new ItemActivity();
            Assert.AreEqual(0f, activity.Brightness("003", 5f));
        }

        [Test]
        public void JustFired_IsFullyLit()
        {
            var activity = new ItemActivity();
            activity.Mark("003", 10f);
            Assert.AreEqual(1f, activity.Brightness("003", 10f));
        }

        [Test]
        public void StaysLitDuringHold_ThenFadesLinearly_ThenGoesDark()
        {
            var activity = new ItemActivity();
            activity.Mark("003", 10f);

            Assert.AreEqual(1f, activity.Brightness("003", 10f + ItemActivity.HoldSeconds), 1e-4f);
            Assert.AreEqual(0.5f, activity.Brightness("003", 10f + ItemActivity.HoldSeconds + (ItemActivity.FadeSeconds * 0.5f)), 1e-4f);
            Assert.AreEqual(0f, activity.Brightness("003", 10f + ItemActivity.HoldSeconds + ItemActivity.FadeSeconds), 1e-4f);
            Assert.AreEqual(0f, activity.Brightness("003", 100f));
        }

        [Test]
        public void FiringAgain_RestartsTheGlow()
        {
            var activity = new ItemActivity();
            activity.Mark("003", 10f);
            float late = 10f + ItemActivity.HoldSeconds + ItemActivity.FadeSeconds - 0.1f;
            Assert.Less(activity.Brightness("003", late), 0.2f);

            activity.Mark("003", late);
            Assert.AreEqual(1f, activity.Brightness("003", late));
        }

        [Test]
        public void ItemsGlowIndependently()
        {
            var activity = new ItemActivity();
            activity.Mark("003", 10f);
            Assert.AreEqual(0f, activity.Brightness("004", 10f));
        }

        [Test]
        public void ClockBeforeTheMark_CountsAsJustFired()
        {
            // 씬을 다시 불러 시계가 되감겨도 어두워졌다가 영영 켜진 채로 남지는 않는다(Clear 가 비우지만 방어한다).
            var activity = new ItemActivity();
            activity.Mark("003", 50f);
            Assert.AreEqual(1f, activity.Brightness("003", 2f));
        }

        [Test]
        public void Clear_ForgetsEveryFire()
        {
            var activity = new ItemActivity();
            activity.Mark("003", 10f);
            activity.Clear();
            Assert.AreEqual(0f, activity.Brightness("003", 10f));
        }

        [Test]
        public void NullOrEmptyId_IsIgnored()
        {
            var activity = new ItemActivity();
            Assert.DoesNotThrow(() => activity.Mark(null, 1f));
            Assert.DoesNotThrow(() => activity.Mark(string.Empty, 1f));
            Assert.AreEqual(0f, activity.Brightness(null, 1f));
            Assert.AreEqual(0f, activity.Brightness(string.Empty, 1f));
        }

        [Test]
        public void HasEffect_IsTrueOnlyForItemsInTheChainTable()
        {
            Assert.IsTrue(ItemActivity.HasEffect("003"));
            Assert.IsTrue(ItemActivity.HasEffect("G031"));
            Assert.IsFalse(ItemActivity.HasEffect("not-an-item"));
            Assert.IsFalse(ItemActivity.HasEffect(null));
        }
    }
}
