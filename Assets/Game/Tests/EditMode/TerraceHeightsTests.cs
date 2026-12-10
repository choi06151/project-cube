using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>시안 v3: 얇은 0.5 월드 계단 줄무늬를 두툼한 절벽 단으로 묶는 높이 양자화의 계산 규칙.</summary>
    public sealed class TerraceHeightsTests
    {
        private const int Base = 780;
        private const int Step = 3;

        [Test]
        public void Quantize_BindsNearBaseHeightsIntoOneFlatLevel()
        {
            var terrace = new TerraceHeights(Base, Step);
            for (int raw = Base - 1; raw <= Base + 1; raw++)
            {
                Assert.AreEqual(Base, terrace.Quantize(raw), $"raw={raw}");
            }
        }

        [Test]
        public void Quantize_TurnsThinStairsIntoThickCliffs_EveryRiseIsAtLeastOneStep()
        {
            var terrace = new TerraceHeights(Base, Step);
            int previous = terrace.Quantize(Base - 6);
            int rises = 0;
            for (int raw = Base - 5; raw <= Base + 12; raw++)
            {
                int now = terrace.Quantize(raw);
                int rise = now - previous;
                Assert.IsTrue(rise == 0 || rise >= Step, $"raw={raw} 얇은 단 rise={rise}");
                Assert.GreaterOrEqual(now, previous, $"raw={raw} 높이가 되돌아간다");
                if (rise > 0)
                {
                    rises++;
                }

                previous = now;
            }

            Assert.AreEqual(6, rises, "원래 18칸 비탈이 두툼한 단 몇 개로만 줄어든다");
        }

        [Test]
        public void Quantize_PlateauFourBlocksUp_BecomesOneThreeBlockCliff()
        {
            var terrace = new TerraceHeights(Base, Step);
            Assert.AreEqual(Base + 3, terrace.Quantize(Base + 4));
            Assert.AreEqual(Base, terrace.Quantize(Base));
        }

        [Test]
        public void Apply_LeavesColumnsWithoutGroundUntouched()
        {
            var terrace = new TerraceHeights(Base, Step);
            Assert.AreEqual(0, terrace.Apply(5, 5, 0));
            Assert.AreEqual(-3, terrace.Apply(5, 5, -3));
        }

        [Test]
        public void Apply_IsStableWhenAppliedTwice()
        {
            var terrace = new TerraceHeights(Base, Step);
            for (int raw = Base - 8; raw <= Base + 14; raw++)
            {
                int once = terrace.Apply(10, 10, raw);
                Assert.AreEqual(once, terrace.Apply(10, 10, once), $"raw={raw}");
            }
        }

        [Test]
        public void Ramp_RisesOneBlockPerBandFromLowLevelToHighLevel_SoItCanBeClimbed()
        {
            var ramp = new TerraceRamp(20, 39, 0, 9, true, true, Base, Base + 4);
            var terrace = new TerraceHeights(Base, Step, new List<TerraceRamp> { ramp });
            int low = terrace.Quantize(Base);
            int high = terrace.Quantize(Base + 4);
            int previous = terrace.Apply(20, 3, Base + 2);
            Assert.AreEqual(low, previous, "통로 시작은 아래 단과 같은 높이");
            for (int u = 21; u <= 39; u++)
            {
                int now = terrace.Apply(u, 3, Base + 2);
                Assert.GreaterOrEqual(now, previous, $"u={u} 내려간다");
                Assert.LessOrEqual(now - previous, 1, $"u={u} 한 번에 {now - previous}칸 오른다(걸어 오를 수 없다)");
                previous = now;
            }

            Assert.AreEqual(high, previous, "통로 끝은 위 단과 같은 높이");
        }

        [Test]
        public void Ramp_IgnoresRawHeight_AndCanDescendWhenNotAscending()
        {
            var up = new TerraceRamp(20, 39, 0, 9, true, true, Base, Base + 4);
            var down = new TerraceRamp(20, 39, 0, 9, true, false, Base, Base + 4);
            var terrace = new TerraceHeights(Base, Step, new List<TerraceRamp> { up });
            Assert.AreEqual(terrace.Apply(30, 3, Base), terrace.Apply(30, 3, Base + 9), "통로 높이는 원래 높이와 무관");
            var reversed = new TerraceHeights(Base, Step, new List<TerraceRamp> { down });
            Assert.AreEqual(terrace.Quantize(Base + 4), reversed.Apply(20, 3, Base));
            Assert.AreEqual(terrace.Quantize(Base), reversed.Apply(39, 3, Base));
        }

        [Test]
        public void Ramp_OnlyAffectsItsOwnColumns_AndLeavesColumnsWithoutGroundUntouched()
        {
            var ramp = new TerraceRamp(20, 39, 0, 9, true, true, Base, Base + 4);
            var terrace = new TerraceHeights(Base, Step, new List<TerraceRamp> { ramp });
            Assert.AreEqual(terrace.Quantize(Base + 2), terrace.Apply(40, 3, Base + 2));
            Assert.AreEqual(terrace.Quantize(Base + 2), terrace.Apply(25, 10, Base + 2));
            Assert.AreEqual(0, terrace.Apply(25, 3, 0));
        }

        [Test]
        public void DetailSurface_HeightFilter_ReplacesHeightsAndSolidity_AndClearingRestoresOriginalExactly()
        {
            var terrain = new TerrainField(12345, 16);
            CubePlacement placement = CubePlacement.CreateInitial();
            var surface = new DetailSurface(terrain, placement, new Int3(0, 1, 0), 2);
            int size = surface.Width;
            var original = new int[size * size];
            for (int u = 0; u < size; u++)
            {
                for (int v = 0; v < size; v++)
                {
                    original[(u * size) + v] = surface.HeightAt(u, v);
                }
            }

            int baseHeight = surface.HeightAt(size / 2, size / 2);
            var terrace = new TerraceHeights(baseHeight, 3);
            surface.HeightFilter = terrace.Apply;

            int changed = 0;
            for (int u = 0; u < size; u++)
            {
                for (int v = 0; v < size; v++)
                {
                    int raw = original[(u * size) + v];
                    int filtered = surface.HeightAt(u, v);
                    Assert.AreEqual(terrace.Apply(u, v, raw), filtered, $"u={u} v={v}");
                    if (filtered != raw)
                    {
                        changed++;
                    }

                    if (filtered > 0 && filtered < surface.MaxHeight && !surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
                    {
                        Assert.IsTrue(surface.IsSolid(new Int3(u, filtered - 1, v)), $"고체여야 한다 u={u} v={v} h={filtered}");
                        Assert.IsFalse(surface.IsSolid(new Int3(u, filtered, v)), $"비어야 한다 u={u} v={v} h={filtered}");
                    }
                }
            }

            Assert.Greater(changed, 0, "필터가 아무 열도 바꾸지 않았다");

            surface.HeightFilter = null;
            for (int u = 0; u < size; u++)
            {
                for (int v = 0; v < size; v++)
                {
                    Assert.AreEqual(original[(u * size) + v], surface.HeightAt(u, v), $"복원 u={u} v={v}");
                }
            }
        }
    }
}
