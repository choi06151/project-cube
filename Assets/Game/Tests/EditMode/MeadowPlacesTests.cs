using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 초원의 빈터·나무 그늘·턱 아래를 지형 조건만으로 가르고, 장소마다 다른 식생을 고르는 규칙.
    /// 거리·밀도 값은 PROVISIONAL(확정 아님)이라 테스트는 장소 사이의 관계만 고정한다.
    /// </summary>
    public class MeadowPlacesTests
    {
        private static readonly int[] Seeds = { 12345, 16, 64 };

        // 실제 초원의 낮은 턱: 세 칸에 걸쳐 2블록(월드 1) 오른다. u 가 커질수록 높다.
        private static float LowLedge(int u, int v)
        {
            return u < 0 ? 0f : u == 0 ? 0.5f : u == 1 ? 1.5f : 2f;
        }

        [Test]
        public void LedgeDistance_FlatGround_IsFar()
        {
            Assert.GreaterOrEqual(MeadowPlaces.LedgeDistance((u, v) => 3f, 10, 10), MeadowPlaces.Far);
        }

        [Test]
        public void LedgeDistance_BelowLedge_GrowsAwayFromWall_AndIsFarOnTop()
        {
            float near = MeadowPlaces.LedgeDistance(LowLedge, -1, 0);
            float further = MeadowPlaces.LedgeDistance(LowLedge, -4, 0);
            Assert.Less(near, further);
            Assert.Less(further, MeadowPlaces.Far);
            Assert.GreaterOrEqual(MeadowPlaces.LedgeDistance(LowLedge, 4, 0), MeadowPlaces.Far, "턱 위");
            Assert.GreaterOrEqual(MeadowPlaces.LedgeDistance(LowLedge, -30, 0), MeadowPlaces.Far, "먼 평지");
        }

        [Test]
        public void LedgeDistance_WorksInEveryDirection()
        {
            foreach ((int du, int dv) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                float Ledge(int u, int v) => LowLedge((u * du) + (v * dv), 0);
                Assert.Less(MeadowPlaces.LedgeDistance(Ledge, -2 * du, -2 * dv), MeadowPlaces.Far, $"({du},{dv})");
            }
        }

        [Test]
        public void LedgeDistance_OnContinuousHillside_IsFar()
        {
            // 네 칸마다 2블록씩 계속 오르는 비탈에는 "턱 아래 평지"가 없다. 비탈 전체가 긴 풀로 덮이지 않게 한다.
            float Hill(int u, int v) => (float)Math.Floor(u / 4.0) * 2f;
            for (int u = 0; u < 12; u++)
            {
                Assert.GreaterOrEqual(MeadowPlaces.LedgeDistance(Hill, u, 0), MeadowPlaces.Far, $"u={u}");
            }
        }

        [Test]
        public void Blend_ReadsThreePlaces_FromDistances()
        {
            Assert.AreEqual(MeadowPlace.TreeShade, MeadowPlaces.Blend(3f, MeadowPlaces.Far).Place);
            Assert.AreEqual(MeadowPlace.LedgeFoot, MeadowPlaces.Blend(MeadowPlaces.Far, 1f).Place);
            Assert.AreEqual(MeadowPlace.Clearing, MeadowPlaces.Blend(MeadowPlaces.Far, MeadowPlaces.Far).Place);
            Assert.AreEqual(MeadowPlace.TreeShade, MeadowPlaces.Blend(3f, 1f).Place, "겹치면 그늘");
        }

        [Test]
        public void Blend_ChangesGradually_AndStaysInRange()
        {
            MeadowBlend previous = MeadowPlaces.Blend(0f, MeadowPlaces.Far);
            Assert.AreEqual(1f, previous.Shade, 1e-4f);
            for (float d = 0.5f; d < 30f; d += 0.5f)
            {
                MeadowBlend blend = MeadowPlaces.Blend(d, MeadowPlaces.Far);
                Assert.LessOrEqual(blend.Shade, previous.Shade);
                Assert.GreaterOrEqual(blend.Open, previous.Open);
                Assert.Less(previous.Shade - blend.Shade, 0.35f, $"거리 {d}");
                Assert.That(blend.Open, Is.InRange(0f, 1f));
                previous = blend;
            }

            Assert.AreEqual(0f, previous.Shade);
            Assert.AreEqual(1f, previous.Open);
        }

        [Test]
        public void Cover_IsDeterministic()
        {
            var a = new DetailScatter(12345);
            var b = new DetailScatter(12345);
            MeadowBlend foot = MeadowPlaces.Blend(MeadowPlaces.Far, 1f);
            foreach (Int3 cell in Cells())
            {
                Assert.AreEqual(a.MeadowCoverAt(cell, foot), b.MeadowCoverAt(cell, foot));
            }
        }

        [Test]
        public void Cover_EachPlaceHasItsOwnPlants()
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                HashSet<MeadowCover> clearing = Kinds(scatter, MeadowPlaces.Blend(MeadowPlaces.Far, MeadowPlaces.Far));
                HashSet<MeadowCover> shade = Kinds(scatter, MeadowPlaces.Blend(2f, MeadowPlaces.Far));
                HashSet<MeadowCover> foot = Kinds(scatter, MeadowPlaces.Blend(MeadowPlaces.Far, 1f));
                CollectionAssert.AreEquivalent(new[] { MeadowCover.None, MeadowCover.ShortGrass, MeadowCover.Flower }, clearing, $"시드 {seed} 빈터");
                CollectionAssert.AreEquivalent(new[] { MeadowCover.None, MeadowCover.SparseTuft }, shade, $"시드 {seed} 그늘");
                CollectionAssert.IsSupersetOf(foot, new[] { MeadowCover.None, MeadowCover.TallGrass, MeadowCover.Pebbles }, $"시드 {seed} 턱 아래");
                CollectionAssert.DoesNotContain(foot, MeadowCover.ShortGrass);
            }
        }

        [Test]
        public void Cover_ClearingCentreAndShadeStaySparse_FootIsDenser()
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                double centre = Density(scatter, MeadowPlaces.Blend(MeadowPlaces.Far, MeadowPlaces.Far));
                double rim = Density(scatter, new MeadowBlend(0f, 0f, 0f));
                double shade = Density(scatter, MeadowPlaces.Blend(2f, MeadowPlaces.Far));
                double foot = Density(scatter, MeadowPlaces.Blend(MeadowPlaces.Far, 1f));
                Assert.Less(centre, 0.06, $"시드 {seed}: 전투 공간 여백");
                Assert.Less(centre, rim);
                Assert.Less(shade, 0.06);
                Assert.Greater(foot, centre * 4.0);
                Assert.Less(foot, 0.55, "턱을 따라 지나갈 틈이 남는다");
            }
        }

        [Test]
        public void Cover_AtLedgeFoot_GrowsInClumpsWithGaps()
        {
            foreach (int seed in Seeds)
            {
                var scatter = new DetailScatter(seed);
                MeadowBlend foot = MeadowPlaces.Blend(MeadowPlaces.Far, 1f);
                int filled = 0;
                int neighbourFilled = 0;
                int emptyRun = 0;
                int longestGap = 0;
                for (int x = 0; x < 3000; x++)
                {
                    bool here = scatter.MeadowCoverAt(new Int3(x, 1187, 70), foot) != MeadowCover.None;
                    bool next = scatter.MeadowCoverAt(new Int3(x + 1, 1187, 70), foot) != MeadowCover.None;
                    filled += here ? 1 : 0;
                    neighbourFilled += here && next ? 1 : 0;
                    emptyRun = here ? 0 : emptyRun + 1;
                    longestGap = Math.Max(longestGap, emptyRun);
                }

                double density = filled / 3000.0;
                Assert.Greater(neighbourFilled / (double)filled, density * 1.3, $"시드 {seed}: 무리 지어야 한다");
                Assert.GreaterOrEqual(longestGap, 5, $"시드 {seed}: 턱을 넘는 길목");
            }
        }

        [Test]
        public void GroundElevation_MatchesVisibleGround()
        {
            DetailSurface surface = Surface(12345);
            int centre = surface.Width / 2;
            bool sawStep = false;
            for (int u = centre - 60; u < centre + 60; u++)
            {
                float here = surface.GroundElevationAt(u + 0.5f, centre + 0.5f);
                float next = surface.GroundElevationAt(u + 1.5f, centre + 0.5f);
                SurfaceVector3 a = surface.WorldPosition(u + 0.5f, surface.HeightAt(u, centre), centre + 0.5f);
                SurfaceVector3 b = surface.WorldPosition(u + 1.5f, surface.HeightAt(u + 1, centre), centre + 0.5f);
                Assert.AreEqual(b.Y - a.Y, next - here, 0.05f, $"u={u}");
                sawStep |= Math.Abs(next - here) > 0.1f;
            }

            Assert.IsTrue(sawStep, "높이 차가 있는 구간을 재야 의미가 있다");
        }

        [Test]
        public void RealTerrain_EverySeedHasLedgeFeet_ButStaysMostlyOpen()
        {
            foreach (int seed in Seeds)
            {
                DetailSurface surface = Surface(seed);
                float Elevation(int u, int v) => surface.GroundElevationAt(u + 0.5f, v + 0.5f);
                int foot = 0;
                int total = 0;
                int margin = surface.EdgeBand + 12;
                for (int u = margin; u < surface.Width - margin; u += 3)
                {
                    for (int v = margin; v < surface.Width - margin; v += 3)
                    {
                        total++;
                        foot += MeadowPlaces.Blend(MeadowPlaces.Far, MeadowPlaces.LedgeDistance(Elevation, u, v)).Place == MeadowPlace.LedgeFoot ? 1 : 0;
                    }
                }

                double share = foot / (double)total;
                Assert.That(share, Is.InRange(0.01, 0.35), $"시드 {seed}: 턱 아래 비율 {share:P1}");
            }
        }

        private static DetailSurface Surface(int seed)
        {
            return new DetailSurface(new TerrainField(seed, 60), CubePlacement.CreateInitial(), new Int3(0, 1, 0), 2);
        }

        private static IEnumerable<Int3> Cells()
        {
            for (int x = 0; x < 120; x++)
            {
                for (int z = 0; z < 120; z++)
                {
                    yield return new Int3(x, 1187, z);
                }
            }
        }

        private static HashSet<MeadowCover> Kinds(DetailScatter scatter, MeadowBlend blend)
        {
            var kinds = new HashSet<MeadowCover>();
            foreach (Int3 cell in Cells())
            {
                kinds.Add(scatter.MeadowCoverAt(cell, blend));
            }

            return kinds;
        }

        private static double Density(DetailScatter scatter, MeadowBlend blend)
        {
            int filled = 0;
            int total = 0;
            foreach (Int3 cell in Cells())
            {
                total++;
                // 꽃은 낮고 이동·전투를 막지 않아 전투 공간 여백에서 뺀다(디렉터 결정 2026-12-15).
                MeadowCover cover = scatter.MeadowCoverAt(cell, blend);
                filled += cover == MeadowCover.None || cover == MeadowCover.Flower ? 0 : 1;
            }

            return filled / (double)total;
        }
    }
}
