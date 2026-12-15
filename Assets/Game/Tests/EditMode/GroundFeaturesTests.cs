using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 화면 규모 지형물(<see cref="GroundFeatures"/>: 돌출 암반·바위 능선·분지·도랑)의 계산 규칙.
    /// 디렉터 요청(2026-12-14): 계단식 오르내림만으로는 캐릭터 주변이 평지로 읽혀, 화면 한 장 안에 높낮이 사건이 필요하다.
    /// 규칙: 절벽(이웃 열 높이 차 2 이상)이 있되 길은 늘 이어진다(걸어서 오르는 1블록 경사 통로).
    /// </summary>
    public sealed class GroundFeaturesTests
    {
        private const int Size = 520;
        private const int Margin = 70;

        private static readonly Func<int, int, BiomeKind> Meadow = (u, v) => BiomeKind.Grass;
        private static readonly Func<int, int, bool> Nothing = (u, v) => false;
        private static readonly Func<int, int, int> Level = (u, v) => 600;

        private static GroundFeatures Create(int seed, Func<int, int, BiomeKind> biome = null, Func<int, int, bool> blocked = null, Func<int, int, int> ground = null)
        {
            return new GroundFeatures(seed, Size, biome ?? Meadow, blocked ?? Nothing, ground ?? Level);
        }

        private static int[] Sample(GroundFeatures features)
        {
            var offsets = new int[Size * Size];
            for (int u = 0; u < Size; u++)
            {
                for (int v = 0; v < Size; v++)
                {
                    offsets[(u * Size) + v] = features.OffsetAt(u, v);
                }
            }

            return offsets;
        }

        [Test]
        public void SameSeed_GivesIdenticalOffsets_DifferentSeed_Differs()
        {
            int[] a = Sample(Create(11));
            int[] b = Sample(Create(11));
            int[] c = Sample(Create(12));
            CollectionAssert.AreEqual(a, b);
            int differing = 0;
            for (int i = 0; i < a.Length; i++)
            {
                differing += a[i] != c[i] ? 1 : 0;
            }

            Assert.Greater(differing, 500, "다른 시드는 다른 지형물을 만든다");
        }

        [Test]
        public void OffsetsStayWithinRange_AndFaceMarginStaysFlat()
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                int[] offsets = Sample(Create(seed));
                for (int u = 0; u < Size; u++)
                {
                    for (int v = 0; v < Size; v++)
                    {
                        int o = offsets[(u * Size) + v];
                        Assert.GreaterOrEqual(o, GroundFeatures.MinOffset);
                        Assert.LessOrEqual(o, GroundFeatures.MaxOffset);
                        if (u < Margin || v < Margin || u >= Size - Margin || v >= Size - Margin)
                        {
                            Assert.AreEqual(0, o, $"면 가장자리 {Margin}열 안은 평평하다 ({u},{v}) seed {seed}");
                        }
                    }
                }
            }
        }

        [Test]
        public void FeatureScale_IsTallEnoughToReadFromTheQuarterViewCamera()
        {
            // 디렉터 결정(2026-12-14): 높이 1.5배. 솟은 곳은 8블록 이상, 파인 곳은 3블록 이상까지 나온다.
            int highest = int.MinValue;
            int lowest = int.MaxValue;
            for (int seed = 1; seed <= 6; seed++)
            {
                foreach (int o in Sample(Create(seed)))
                {
                    highest = Math.Max(highest, o);
                    lowest = Math.Min(lowest, o);
                }
            }

            Assert.GreaterOrEqual(highest, 8);
            Assert.LessOrEqual(lowest, -3);
        }

        [Test]
        public void EveryKind_AppearsAcrossSeeds_AndCliffsExist()
        {
            var kinds = new HashSet<GroundFeatureKind>();
            int cliffs = 0;
            for (int seed = 1; seed <= 6; seed++)
            {
                GroundFeatures features = Create(seed);
                foreach (GroundFeature feature in features.AcceptedFeatures(0, 0, Size, Size))
                {
                    kinds.Add(feature.Kind);
                }

                int[] offsets = Sample(features);
                for (int u = 1; u < Size; u++)
                {
                    for (int v = 1; v < Size; v++)
                    {
                        int here = offsets[(u * Size) + v];
                        cliffs += Math.Abs(here - offsets[((u - 1) * Size) + v]) >= 2 ? 1 : 0;
                        cliffs += Math.Abs(here - offsets[(u * Size) + v - 1]) >= 2 ? 1 : 0;
                    }
                }
            }

            CollectionAssert.IsSupersetOf(kinds, new[] { GroundFeatureKind.Outcrop, GroundFeatureKind.Ridge, GroundFeatureKind.Basin, GroundFeatureKind.Ditch });
            Assert.Greater(cliffs, 300, "계단이 아니라 높이 차 2 이상의 절벽 면이 있어야 한다");
        }

        [Test]
        public void EveryFeatureCell_IsWalkableFromTheOutside_NoTrapsNoSealedTops()
        {
            // 이웃 열(4방향) 높이 차 1 이하로만 걸을 때 지형물 안팎 모든 열이 평지 한 곳에서 닿는다(웅덩이에 갇히거나 봉우리가 막히지 않음).
            for (int seed = 1; seed <= 6; seed++)
            {
                int[] offsets = Sample(Create(seed));
                bool[] seen = new bool[offsets.Length];
                var queue = new Queue<int>();
                int start = (Margin * Size) + Margin;
                seen[start] = true;
                queue.Enqueue(start);
                while (queue.Count > 0)
                {
                    int at = queue.Dequeue();
                    int u = at / Size;
                    int v = at % Size;
                    for (int d = 0; d < 4; d++)
                    {
                        int nu = u + (d == 0 ? 1 : d == 1 ? -1 : 0);
                        int nv = v + (d == 2 ? 1 : d == 3 ? -1 : 0);
                        if ((uint)nu >= Size || (uint)nv >= Size)
                        {
                            continue;
                        }

                        int next = (nu * Size) + nv;
                        if (!seen[next] && Math.Abs(offsets[next] - offsets[at]) <= 1)
                        {
                            seen[next] = true;
                            queue.Enqueue(next);
                        }
                    }
                }

                int stranded = 0;
                string detail = string.Empty;
                IReadOnlyList<GroundFeature> placed = Create(seed).AcceptedFeatures(0, 0, Size, Size);
                for (int i = 0; i < seen.Length; i++)
                {
                    if (seen[i])
                    {
                        continue;
                    }

                    stranded++;
                    if (stranded <= 4)
                    {
                        foreach (GroundFeature feature in placed)
                        {
                            float du = (i / Size) - feature.CenterU;
                            float dv = (i % Size) - feature.CenterV;
                            if ((du * du) + (dv * dv) <= feature.Radius * feature.Radius)
                            {
                                detail += $" [{feature.Kind} ({i / Size},{i % Size}) offset {offsets[i]} center ({feature.CenterU:0.0},{feature.CenterV:0.0}) R {feature.Radius:0.0} nb {offsets[i + Size]},{offsets[i - Size]},{offsets[i + 1]},{offsets[i - 1]}]";
                            }
                        }
                    }
                }

                Assert.AreEqual(0, stranded, $"seed {seed}: 걸어서 닿지 못하는 열 {detail}");
            }
        }

        [Test]
        public void BlockedColumns_NeverGetFeatures_AndNeighbourhoodIsKept()
        {
            // 물·굴 입구처럼 막힌 열 둘레(여유 포함)에는 지형물이 생기지 않는다.
            Func<int, int, bool> pond = (u, v) => (u - 260) * (u - 260) + (v - 260) * (v - 260) < 60 * 60;
            for (int seed = 1; seed <= 4; seed++)
            {
                GroundFeatures features = Create(seed, blocked: pond);
                for (int u = 200; u < 320; u++)
                {
                    for (int v = 200; v < 320; v++)
                    {
                        if (pond(u, v))
                        {
                            Assert.AreEqual(0, features.OffsetAt(u, v), $"막힌 열 ({u},{v}) seed {seed}");
                        }
                    }
                }
            }
        }

        [Test]
        public void UnevenGround_GetsNoFeature()
        {
            // 바닥이 고르지 않은 곳(가파른 비탈)에는 놓지 않는다.
            Func<int, int, int> slope = (u, v) => 600 + (u / 3);
            GroundFeatures features = Create(3, ground: slope);
            Assert.AreEqual(0, features.AcceptedFeatures(0, 0, Size, Size).Count);
        }

        [Test]
        public void BiomeMix_DecidesDensity_IceSmootherThanDesert()
        {
            int ice = 0;
            int desert = 0;
            for (int seed = 1; seed <= 8; seed++)
            {
                ice += Create(seed, biome: (u, v) => BiomeKind.Ice).AcceptedFeatures(0, 0, Size, Size).Count;
                desert += Create(seed, biome: (u, v) => BiomeKind.Desert).AcceptedFeatures(0, 0, Size, Size).Count;
            }

            Assert.Greater(desert, ice, "사막이 빙판보다 지형물이 많다");
            Assert.Greater(ice, 0);
        }

        [Test]
        public void Features_AreSpaced_NoTwoAcceptedOverlap()
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                IReadOnlyList<GroundFeature> list = Create(seed).AcceptedFeatures(0, 0, Size, Size);
                for (int i = 0; i < list.Count; i++)
                {
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        float du = list[i].CenterU - list[j].CenterU;
                        float dv = list[i].CenterV - list[j].CenterV;
                        float apart = (float)Math.Sqrt((du * du) + (dv * dv));
                        Assert.GreaterOrEqual(apart, list[i].Radius + list[j].Radius - 0.01f, $"seed {seed}: {list[i].Kind}/{list[j].Kind} 겹침");
                    }
                }
            }
        }

        [Test]
        public void MapMarkers_ListEachFeature_WithCenterInsideFace()
        {
            IReadOnlyList<GroundFeature> list = Create(5).AcceptedFeatures(0, 0, Size, Size);
            Assert.Greater(list.Count, 3);
            foreach (GroundFeature feature in list)
            {
                Assert.AreNotEqual(GroundFeatureKind.None, feature.Kind);
                Assert.Greater(feature.CenterU, Margin);
                Assert.Less(feature.CenterU, Size - Margin);
                Assert.Greater(feature.Radius, 4f);
            }
        }
    }
}
