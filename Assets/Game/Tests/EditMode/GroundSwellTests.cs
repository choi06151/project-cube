using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 중간 스케일 지면 오르내림(<see cref="GroundSwell"/>)의 계산 규칙.
    /// 디렉터 승인(2026-12-14): 평면이 이어지는 단조로움을 줄인다. 걸어서 오를 수 있게 이웃 열 높이 차는 늘 1블록 이하다.
    /// </summary>
    public sealed class GroundSwellTests
    {
        private const int Size = 160;
        private const int Flat = 800;

        // 평평한 Size×Size 판에 멈춤 칸 몇 곳(가운데 세로 계단 + 모서리 구덩이)을 둔 합성 지형. 높이는 이웃끼리 1 이하로 다르다.
        private static int RawAt(int u, int v) => Flat + (u >= Size / 2 ? 1 : 0);

        private static bool Stop(int u, int v) => u < 1 || v < 1 || u >= Size - 1 || v >= Size - 1 || (u > 100 && u < 112 && v > 100 && v < 112);

        private static int[] Offsets(GroundSwell swell, float scale, out int[] distances)
        {
            var stop = new bool[Size * Size];
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    bool step = (u + 1 < Size && RawAt(u + 1, v) != RawAt(u, v)) || (u > 0 && RawAt(u - 1, v) != RawAt(u, v))
                        || (v + 1 < Size && RawAt(u, v + 1) != RawAt(u, v)) || (v > 0 && RawAt(u, v - 1) != RawAt(u, v));
                    stop[(u * Size) + v] = step || Stop(u, v);
                }
            }

            distances = GroundSwell.StopDistances(stop, Size, Size, GroundSwell.Ramp + 2);
            var result = new int[Size * Size];
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    result[(u * Size) + v] = swell.OffsetAt(u, v, distances[(u * Size) + v], scale);
                }
            }

            return result;
        }

        [Test]
        public void StopDistances_IsChebyshevDistanceToNearestStop_CappedAtCap()
        {
            var stop = new bool[7 * 9];
            stop[(2 * 9) + 3] = true;
            int[] d = GroundSwell.StopDistances(stop, 7, 9, 4);
            Assert.AreEqual(0, d[(2 * 9) + 3]);
            Assert.AreEqual(1, d[(3 * 9) + 4]);
            Assert.AreEqual(3, d[(5 * 9) + 3]);
            Assert.AreEqual(4, d[(6 * 9) + 8], "cap");
        }

        [Test]
        public void FieldAt_SameSeed_IsIdentical_DifferentSeed_Differs_AndStaysInRange()
        {
            var a = new GroundSwell(12345);
            var b = new GroundSwell(12345);
            var c = new GroundSwell(54321);
            int differences = 0;
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    Assert.AreEqual(a.FieldAt(u, v), b.FieldAt(u, v));
                    Assert.That(a.FieldAt(u, v), Is.InRange(-1f, 1f));
                    differences += Math.Abs(a.FieldAt(u, v) - c.FieldAt(u, v)) > 0.05f ? 1 : 0;
                }
            }

            Assert.Greater(differences, Size * Size / 4, "다른 시드인데 무늬가 거의 같다");
        }

        [Test]
        public void OffsetAt_StopColumnsAndTheirNeighbours_StayZero()
        {
            var swell = new GroundSwell(7);
            int[] offsets = Offsets(swell, 1f, out int[] d);
            for (int i = 0; i < offsets.Length; i++)
            {
                if (d[i] <= 1)
                {
                    Assert.AreEqual(0, offsets[i], $"거리 {d[i]} 칸이 움직임");
                }
            }
        }

        [Test]
        public void OffsetAt_NeighbouringColumns_NeverDifferByMoreThanOneBlock()
        {
            foreach (int seed in new[] { 7, 99, 12345 })
            {
                var swell = new GroundSwell(seed);
                int[] offsets = Offsets(swell, 1f, out _);
                for (int u = 0; u < Size - 1; u++)
                {
                    for (int v = 0; v < Size - 1; v++)
                    {
                        int here = RawAt(u, v) + offsets[(u * Size) + v];
                        int east = RawAt(u + 1, v) + offsets[((u + 1) * Size) + v];
                        int north = RawAt(u, v + 1) + offsets[(u * Size) + v + 1];
                        Assert.LessOrEqual(Math.Abs(here - east), 1, $"seed {seed} ({u},{v})~({u + 1},{v})");
                        Assert.LessOrEqual(Math.Abs(here - north), 1, $"seed {seed} ({u},{v})~({u},{v + 1})");
                    }
                }
            }
        }

        [Test]
        public void OffsetAt_MakesRisesAndDips_OfSeveralBlocks_OverMostOfTheOpenGround()
        {
            var swell = new GroundSwell(99);
            int[] offsets = Offsets(swell, 1f, out int[] d);
            int rises = 0;
            int dips = 0;
            int open = 0;
            int max = 0;
            int min = 0;
            for (int i = 0; i < offsets.Length; i++)
            {
                if (d[i] < GroundSwell.Ramp)
                {
                    continue;
                }

                open++;
                rises += offsets[i] > 0 ? 1 : 0;
                dips += offsets[i] < 0 ? 1 : 0;
                max = Math.Max(max, offsets[i]);
                min = Math.Min(min, offsets[i]);
            }

            Assert.Greater(open, 2000);
            Assert.That(rises / (double)open, Is.InRange(0.1, 0.8), "오르막 비율");
            Assert.That(dips / (double)open, Is.InRange(0.1, 0.8), "내리막 비율");
            Assert.GreaterOrEqual(max, 2, "높이가 너무 낮다");
            Assert.LessOrEqual(max, 10, "높이가 너무 높다");
            Assert.LessOrEqual(min, -2);
        }

        [Test]
        public void OffsetAt_ScaleZero_IsFlat_AndSmallerScaleGivesSmallerRise()
        {
            var swell = new GroundSwell(5);
            int[] none = Offsets(swell, 0f, out _);
            foreach (int value in none)
            {
                Assert.AreEqual(0, value);
            }

            int[] full = Offsets(swell, 1f, out _);
            int[] half = Offsets(swell, 0.5f, out _);
            Assert.Less(MaxAbs(half), MaxAbs(full));
        }

        private static int MaxAbs(int[] values)
        {
            int max = 0;
            foreach (int value in values)
            {
                max = Math.Max(max, Math.Abs(value));
            }

            return max;
        }
    }
}
