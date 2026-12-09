using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 해상도 배율(<c>refine</c>) 2 의 상세 지면: 블록 한 변이 절반이 되어도 지형의 큰 모양은 같고,
    /// 한 칸 단차는 반 칸씩 두 번의 잔 계단으로 매끄러워지며 절벽(2칸 이상)은 그대로 남는다(디렉터 요청 2026-12-09).
    /// </summary>
    public class RefinedSurfaceTests
    {
        private const int Slot = 88;
        private const int Refine = 2;
        private static readonly int[] Seeds = { 12345, 1 };
        private static readonly Int3 Top = new Int3(0, 1, 0);

        private static DetailSurface Make(int seed, int refine)
        {
            return new DetailSurface(new TerrainField(seed, Slot), CubePlacement.CreateInitial(), Top, refine);
        }

        [Test]
        public void Dimensions_ScaleWithRefine()
        {
            foreach (int seed in Seeds)
            {
                DetailSurface coarse = Make(seed, 1);
                DetailSurface fine = Make(seed, Refine);
                Assert.AreEqual(coarse.Width * Refine, fine.Width, $"시드 {seed}: Width");
                Assert.AreEqual(coarse.SlotWidth * Refine, fine.SlotWidth, $"시드 {seed}: SlotWidth");
                Assert.AreEqual(coarse.MaxHeight * Refine, fine.MaxHeight, $"시드 {seed}: MaxHeight");
                Assert.AreEqual(coarse.GroundFloor * Refine, fine.GroundFloor, $"시드 {seed}: GroundFloor");
                Assert.AreEqual(coarse.RockHeight * Refine, fine.RockHeight, $"시드 {seed}: RockHeight");
            }
        }

        [Test]
        public void FlatNeighbourhoods_KeepExactDoubledHeight()
        {
            foreach (int seed in Seeds)
            {
                DetailSurface coarse = Make(seed, 1);
                DetailSurface fine = Make(seed, Refine);
                int checkedCells = 0;
                for (int u = 1; u < coarse.Width - 1; u++)
                {
                    for (int v = 1; v < coarse.Width - 1; v++)
                    {
                        if (Range(coarse, u, v, 1) != 0)
                        {
                            continue;
                        }

                        checkedCells++;
                        int expected = coarse.HeightAt(u, v) * Refine;
                        for (int du = 0; du < Refine; du++)
                        {
                            for (int dv = 0; dv < Refine; dv++)
                            {
                                Assert.AreEqual(expected, fine.HeightAt((u * Refine) + du, (v * Refine) + dv), $"시드 {seed}: ({u},{v})");
                            }
                        }
                    }
                }

                Assert.Greater(checkedCells, 1000, $"시드 {seed}: 평평한 칸이 너무 적어 검사가 의미 없다");
            }
        }

        [Test]
        public void GentleSlopes_BecomeSteps_OfAtMostOneFineBlock()
        {
            foreach (int seed in Seeds)
            {
                DetailSurface coarse = Make(seed, 1);
                DetailSurface fine = Make(seed, Refine);
                int slopes = 0;
                for (int fu = 1; fu < fine.Width - 1; fu++)
                {
                    for (int fv = 1; fv < fine.Width - 1; fv++)
                    {
                        int cu = fu / Refine;
                        int cv = fv / Refine;
                        if (cu < 2 || cv < 2 || cu >= coarse.Width - 2 || cv >= coarse.Width - 2 || Range(coarse, cu, cv, 2) > 1)
                        {
                            continue;
                        }

                        int height = fine.HeightAt(fu, fv);
                        slopes += Range(coarse, cu, cv, 2) == 1 ? 1 : 0;
                        Assert.LessOrEqual(Math.Abs(height - fine.HeightAt(fu + 1, fv)), 1, $"시드 {seed}: ({fu},{fv}) 가로 단차");
                        Assert.LessOrEqual(Math.Abs(height - fine.HeightAt(fu, fv + 1)), 1, $"시드 {seed}: ({fu},{fv}) 세로 단차");
                    }
                }

                Assert.Greater(slopes, 500, $"시드 {seed}: 비탈 칸이 너무 적어 검사가 의미 없다");
            }
        }

        [Test]
        public void Cliffs_AreKeptAsTheyWere()
        {
            foreach (int seed in Seeds)
            {
                DetailSurface coarse = Make(seed, 1);
                DetailSurface fine = Make(seed, Refine);
                int cliffs = 0;
                for (int u = 0; u < coarse.Width - 1; u++)
                {
                    for (int v = 0; v < coarse.Width - 1; v++)
                    {
                        int diff = Math.Abs(coarse.HeightAt(u, v) - coarse.HeightAt(u + 1, v));
                        if (diff < 2)
                        {
                            continue;
                        }

                        cliffs++;
                        int left = fine.HeightAt((u * Refine) + (Refine - 1), v * Refine);
                        int right = fine.HeightAt((u + 1) * Refine, v * Refine);
                        Assert.AreEqual(diff * Refine, Math.Abs(left - right), $"시드 {seed}: ({u},{v}) 절벽 높이");
                    }
                }

                Assert.Greater(cliffs, 50, $"시드 {seed}: 절벽이 없어 검사가 의미 없다");
            }
        }

        [Test]
        public void IsSolid_AgreesWithHeight_AndDeepCellsMatchTheCoarseVoxels()
        {
            foreach (int seed in Seeds)
            {
                DetailSurface coarse = Make(seed, 1);
                DetailSurface fine = Make(seed, Refine);
                for (int fu = 0; fu < fine.Width; fu += 5)
                {
                    for (int fv = 0; fv < fine.Width; fv += 5)
                    {
                        int height = fine.HeightAt(fu, fv);
                        if (height > 0)
                        {
                            Assert.IsTrue(fine.IsSolid(new Int3(fu, height - 1, fv)), $"시드 {seed}: ({fu},{fv}) 지면 바로 아래");
                        }

                        Assert.IsFalse(fine.IsSolid(new Int3(fu, height, fv)), $"시드 {seed}: ({fu},{fv}) 지면 바로 위");

                        int coarseHeight = coarse.HeightAt(fu / Refine, fv / Refine);
                        for (int h = 0; h < (coarseHeight - 1) * Refine; h += 7)
                        {
                            Assert.AreEqual(
                                coarse.IsSolid(new Int3(fu / Refine, h / Refine, fv / Refine)),
                                fine.IsSolid(new Int3(fu, h, fv)),
                                $"시드 {seed}: ({fu},{h},{fv}) 깊은 칸");
                        }
                    }
                }
            }
        }

        [Test]
        public void SourceColumn_FollowsTheCoarseColumn()
        {
            DetailSurface coarse = Make(12345, 1);
            DetailSurface fine = Make(12345, Refine);
            for (int fu = 0; fu < fine.Width; fu += 13)
            {
                for (int fv = 0; fv < fine.Width; fv += 13)
                {
                    Assert.AreEqual(coarse.SourceColumn(fu / Refine, fv / Refine), fine.SourceColumn(fu, fv), $"({fu},{fv})");
                }
            }
        }

        // 가운데 칸 둘레 radius 안의 높이 폭(최대 - 최소).
        private static int Range(DetailSurface surface, int u, int v, int radius)
        {
            int min = int.MaxValue;
            int max = int.MinValue;
            for (int du = -radius; du <= radius; du++)
            {
                for (int dv = -radius; dv <= radius; dv++)
                {
                    int height = surface.HeightAt(u + du, v + dv);
                    min = Math.Min(min, height);
                    max = Math.Max(max, height);
                }
            }

            return max - min;
        }
    }
}
