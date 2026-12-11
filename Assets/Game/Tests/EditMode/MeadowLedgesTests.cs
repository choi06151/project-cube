using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>초원 턱의 잔디·흙·돌 구간이 덩어리로 이어지고, 높은 비탈에서는 변화가 줄어드는 규칙.</summary>
    public class MeadowLedgesTests
    {
        private static readonly int[] Seeds = { 12345, 16, 64 };

        [Test]
        public void Segment_IsDeterministic_AndInRange()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            for (int x = 0; x < 400; x++)
            {
                float value = a.MeadowLedgeSegmentAt(new Int3(x, 1187, 70));
                Assert.AreEqual(value, b.MeadowLedgeSegmentAt(new Int3(x, 1187, 70)));
                Assert.That(value, Is.InRange(0f, 1f));
            }
        }

        [Test]
        public void EveryKind_TakesAFairShare_OfALedge()
        {
            foreach (int seed in Seeds)
            {
                var counts = new Dictionary<LedgeKind, int> { { LedgeKind.Grass, 0 }, { LedgeKind.Soil, 0 }, { LedgeKind.Stone, 0 } };
                foreach (LedgeKind kind in AlongLedge(seed, 6000))
                {
                    counts[kind]++;
                }

                foreach (KeyValuePair<LedgeKind, int> pair in counts)
                {
                    Assert.That(pair.Value / 6000.0, Is.InRange(0.15, 0.55), $"시드 {seed} {pair.Key}");
                }
            }
        }

        [Test]
        public void Kinds_RunInChunks_NotCellByCell()
        {
            foreach (int seed in Seeds)
            {
                int runs = 0;
                LedgeKind? previous = null;
                foreach (LedgeKind kind in AlongLedge(seed, 6000))
                {
                    runs += previous == kind ? 0 : 1;
                    previous = kind;
                }

                // 한 칸 = 월드 1. 플레이 거리에서 보이려면 평균 2칸 이상, 다시 균일한 선이 되지 않으려면 6칸 이하.
                Assert.That(6000.0 / runs, Is.InRange(2.0, 6.0), $"시드 {seed}");
            }
        }

        [Test]
        public void TreadWeight_CoversStepsOnly_LeavesFlatGroundAlone()
        {
            Assert.AreEqual(0f, MeadowLedges.TreadWeight(3f, 3f, 3f), "평지");
            Assert.AreEqual(0f, MeadowLedges.TreadWeight(0f, 0f, 2f), "턱 바로 아래 발 디딜 면");
            Assert.AreEqual(1f, MeadowLedges.TreadWeight(1f, 0f, 2f), 1e-4f, "벽 중간 디딤면");
            float top = MeadowLedges.TreadWeight(2f, 0f, 2f);
            Assert.That(top, Is.InRange(0.2f, 0.7f), "윗모서리는 일부만");
        }

        [Test]
        public void Variety_FullOnLowLedge_FadesOnTallSlope()
        {
            float low = MeadowLedges.Variety(2f);
            float middle = MeadowLedges.Variety(5f);
            float tall = MeadowLedges.Variety(12f);
            Assert.AreEqual(1f, low);
            Assert.Less(middle, low);
            Assert.Less(tall, middle);
            Assert.Greater(tall, 0f, "높은 절벽도 완전히 균일하지는 않다");
        }

        private static IEnumerable<LedgeKind> AlongLedge(int seed, int length)
        {
            var scatter = new DetailScatter(seed);
            for (int x = 0; x < length; x++)
            {
                yield return MeadowLedges.KindOf(scatter.MeadowLedgeSegmentAt(new Int3(x, 1187, 70)));
            }
        }
    }
}
