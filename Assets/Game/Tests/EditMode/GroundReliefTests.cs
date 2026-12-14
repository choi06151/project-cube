using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 넓은 평지에 1블록 둔덕·움푹을 얹는 지면 높낮이(<see cref="GroundRelief"/>)의 계산 규칙.
    /// 디렉터 결정(2026-12-12): 높낮이는 1블록까지만(걸어서 넘는 높이). 길을 막는 단차를 새로 만들지 않는다.
    /// </summary>
    public sealed class GroundReliefTests
    {
        private const int Size = 192;
        private const int Flat = 800;

        private static int FlatRaw(int u, int v) => Flat;

        private static bool Never(int u, int v) => false;

        [Test]
        public void OffsetAt_SameSeed_IsIdentical_DifferentSeed_Differs()
        {
            var a = new GroundRelief(12345);
            var b = new GroundRelief(12345);
            var c = new GroundRelief(54321);
            int differences = 0;
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    Assert.AreEqual(a.OffsetAt(u, v), b.OffsetAt(u, v), $"({u},{v})");
                    if (a.OffsetAt(u, v) != c.OffsetAt(u, v))
                    {
                        differences++;
                    }
                }
            }

            Assert.Greater(differences, Size * Size / 20, "다른 시드인데 높낮이가 거의 같다");
        }

        [Test]
        public void OffsetAt_IsOneBlockAtMost_AndBumpNeverTouchesDip()
        {
            var relief = new GroundRelief(7);
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    int here = relief.OffsetAt(u, v);
                    Assert.That(here, Is.InRange(-1, 1), $"({u},{v})");
                    for (int du = -1; du <= 1; du++)
                    {
                        for (int dv = -1; dv <= 1; dv++)
                        {
                            int there = relief.OffsetAt(u + du, v + dv);
                            Assert.LessOrEqual(Math.Abs(here - there), 1, $"둔덕과 움푹이 맞닿음 ({u},{v})~({u + du},{v + dv})");
                        }
                    }
                }
            }
        }

        [Test]
        public void OffsetAt_MakesBothBumpsAndDips_InModerateAmounts()
        {
            var relief = new GroundRelief(99);
            int bumps = 0;
            int dips = 0;
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    int offset = relief.OffsetAt(u, v);
                    bumps += offset > 0 ? 1 : 0;
                    dips += offset < 0 ? 1 : 0;
                }
            }

            float total = Size * Size;
            Assert.That(bumps / total, Is.InRange(0.06f, 0.34f), "둔덕 비율");
            Assert.That(dips / total, Is.InRange(0.03f, 0.24f), "움푹 비율");
        }

        [Test]
        public void OffsetAt_FormsBlobs_NotScatteredSpecks()
        {
            var relief = new GroundRelief(4242);
            int raised = 0;
            int lonely = 0;
            for (int u = 1; u < Size - 1; u++)
            {
                for (int v = 1; v < Size - 1; v++)
                {
                    int offset = relief.OffsetAt(u, v);
                    if (offset == 0)
                    {
                        continue;
                    }

                    raised++;
                    int same = 0;
                    same += relief.OffsetAt(u + 1, v) == offset ? 1 : 0;
                    same += relief.OffsetAt(u - 1, v) == offset ? 1 : 0;
                    same += relief.OffsetAt(u, v + 1) == offset ? 1 : 0;
                    same += relief.OffsetAt(u, v - 1) == offset ? 1 : 0;
                    lonely += same < 2 ? 1 : 0;
                }
            }

            Assert.Greater(raised, 0);
            Assert.Less(lonely / (float)raised, 0.12f, "외톨이 칸이 너무 많다(점처럼 흩어짐)");
        }

        [Test]
        public void Apply_OnFlatGround_ChangesSomeColumns_AndNeighboursDifferByAtMostOne()
        {
            var relief = new GroundRelief(31);
            int changed = 0;
            for (int u = 1; u < Size - 1; u++)
            {
                for (int v = 1; v < Size - 1; v++)
                {
                    int here = relief.Apply(u, v, Flat, FlatRaw, Never);
                    changed += here != Flat ? 1 : 0;
                    Assert.LessOrEqual(Math.Abs(here - Flat), 1);
                    Assert.LessOrEqual(Math.Abs(here - relief.Apply(u + 1, v, Flat, FlatRaw, Never)), 1, $"({u},{v}) u+1");
                    Assert.LessOrEqual(Math.Abs(here - relief.Apply(u, v + 1, Flat, FlatRaw, Never)), 1, $"({u},{v}) v+1");
                }
            }

            Assert.Greater(changed, Size * Size / 20, "평지가 거의 그대로다");
        }

        [Test]
        public void Apply_NextToExistingStep_KeepsTheStepExactly()
        {
            // 원래 계단(대각선 줄무늬 1블록 단)을 키우거나 줄이지 않는다: 원래 높이가 다른 이웃끼리는 차이가 그대로다.
            Func<int, int, int> stairs = (u, v) => Flat + ((u + v) / 9);
            var relief = new GroundRelief(77);
            for (int u = 1; u < Size - 1; u++)
            {
                for (int v = 1; v < Size - 1; v++)
                {
                    foreach ((int nu, int nv) in new[] { (u + 1, v), (u, v + 1), (u + 1, v + 1), (u + 1, v - 1) })
                    {
                        int rawA = stairs(u, v);
                        int rawB = stairs(nu, nv);
                        int a = relief.Apply(u, v, rawA, stairs, Never);
                        int b = relief.Apply(nu, nv, rawB, stairs, Never);
                        if (rawA != rawB)
                        {
                            Assert.AreEqual(rawB - rawA, b - a, $"({u},{v})~({nu},{nv}) 원래 단차가 바뀜");
                        }
                        else
                        {
                            Assert.LessOrEqual(Math.Abs(b - a), 1, $"({u},{v})~({nu},{nv})");
                        }
                    }
                }
            }
        }

        [Test]
        public void Apply_ExcludedColumnsAndEmptyColumns_StayRaw()
        {
            var relief = new GroundRelief(5);
            Func<int, int, bool> leftHalf = (u, v) => u < Size / 2;
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    if (u < Size / 2)
                    {
                        Assert.AreEqual(Flat, relief.Apply(u, v, Flat, FlatRaw, leftHalf), $"제외 칸 ({u},{v})");
                    }

                    Assert.AreEqual(0, relief.Apply(u, v, 0, FlatRaw, Never), "지면 없는 열");
                }
            }
        }
    }
}
