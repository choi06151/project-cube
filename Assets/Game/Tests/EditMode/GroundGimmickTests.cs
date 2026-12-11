using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 9군계 발밑 기믹 3단계 보강: 키 큰 풀 패치, 은신 노출, 화산 증기 분기공 주기, 버섯 선반 오르기, 숲 엄폐물 투사체 차단,
    /// 호수 징검길, 화상 하트 환산. 수치는 PROVISIONAL(확정 아님) 시험값이다.
    /// </summary>
    public class GroundGimmickTests
    {
        private const int Seed = 12345;

        private static readonly BiomeKind[] GrassSet =
        {
            BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Lake,
        };

        private static Int3 CellOn(TerrainField field, int face, int u, int v)
        {
            int last = field.WorldSize - 1;
            int axis = face / 2;
            int along = (face % 2) == 0 ? 0 : last;
            return axis == 0 ? new Int3(along, u, v) : axis == 1 ? new Int3(v, along, u) : new Int3(u, v, along);
        }

        [Test]
        public void TallGrassPatches_AreOnlyOnPlainMeadow_AreModestInShare_AndDeterministic()
        {
            BiomeMap map = BiomeMap.ForSeed(Seed, GrassSet);
            var field = new TerrainField(Seed, SlotScale.BaselineSlotCells, map);
            var again = new TerrainField(Seed, SlotScale.BaselineSlotCells, map);
            int plain = 0;
            int tall = 0;
            int margin = field.SlotSize / 8;
            int last = field.WorldSize - 1;
            for (int face = 0; face < 6; face++)
            {
                for (int u = margin; u < last - margin; u += 3)
                {
                    for (int v = margin; v < last - margin; v += 3)
                    {
                        Int3 cell = CellOn(field, face, u, v);
                        bool isTall = field.IsTallGrassAt(cell);
                        Assert.That(isTall, Is.EqualTo(again.IsTallGrassAt(cell)), "deterministic");
                        if (isTall)
                        {
                            Assert.That(field.BiomeAt(cell), Is.EqualTo(BiomeKind.Grass), "tall grass only in meadow");
                            Assert.That(field.ZoneAt(cell), Is.EqualTo(SurfaceZone.Plain), "never on the cart path");
                            tall++;
                        }

                        if (field.BiomeAt(cell) == BiomeKind.Grass && field.ZoneAt(cell) == SurfaceZone.Plain)
                        {
                            plain++;
                        }
                    }
                }
            }

            Assert.That(plain, Is.GreaterThan(0));
            double share = tall / (double)plain;
            Assert.That(share, Is.InRange(0.08, 0.45), $"tall grass share {share:F2}");
        }

        [Test]
        public void Concealment_NeedsTallGrass_BreaksOnAttack_AndRecoversAfterDelay()
        {
            var tracker = new ConcealmentTracker();
            GroundEffect inGrass = GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Clear, 0f, false, true);
            GroundEffect onPlain = GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.Clear);
            Assert.That(tracker.IsHidden(inGrass), Is.True);
            Assert.That(tracker.IsHidden(onPlain), Is.False, "plain floor does not hide");

            tracker.NotifyAttack();
            Assert.That(tracker.IsHidden(inGrass), Is.False, "attacking exposes");
            tracker.Tick(ConcealmentTracker.ExposedSeconds * 0.5f);
            Assert.That(tracker.IsHidden(inGrass), Is.False);
            tracker.Tick(ConcealmentTracker.ExposedSeconds);
            Assert.That(tracker.IsHidden(inGrass), Is.True, "hides again after the delay");

            GroundEffect wind = GroundEffects.Evaluate(SurfaceZone.Plain, WeatherKind.WindStorm, 0f, false, true);
            Assert.That(tracker.IsHidden(wind), Is.False, "wind storm exposes");
        }

        [Test]
        public void SteamVent_CyclesRestTelegraphEruption_AndOnlyEruptionBlocksVisionAndPushes()
        {
            var vent = new SteamVent(10f, 0f);
            Assert.That(vent.PhaseAt(0.1f), Is.EqualTo(SteamPhase.Rest));
            float telegraphStart = 10f - SteamVent.TelegraphSeconds - SteamVent.EruptSeconds;
            Assert.That(vent.PhaseAt(telegraphStart + 0.1f), Is.EqualTo(SteamPhase.Telegraph));
            float eruptStart = 10f - SteamVent.EruptSeconds;
            Assert.That(vent.PhaseAt(eruptStart + 0.1f), Is.EqualTo(SteamPhase.Eruption));
            Assert.That(vent.PhaseAt(10.05f), Is.EqualTo(SteamPhase.Rest), "cycle repeats");
            Assert.That(vent.PhaseAt(10f + eruptStart + 0.1f), Is.EqualTo(SteamPhase.Eruption));

            Assert.That(vent.BlocksVision(telegraphStart + 0.1f), Is.False);
            Assert.That(vent.BlocksVision(eruptStart + 0.1f), Is.True);
            Assert.That(vent.PushStrength(telegraphStart + 0.1f, 0.5f), Is.EqualTo(0f));
            Assert.That(vent.PushStrength(eruptStart + 0.1f, 0.5f), Is.GreaterThan(0f));
            Assert.That(vent.PushStrength(eruptStart + 0.1f, SteamVent.PushRadius + 0.5f), Is.EqualTo(0f), "outside the radius");
            Assert.That(vent.PushStrength(eruptStart + 0.1f, 0.2f), Is.GreaterThan(vent.PushStrength(eruptStart + 0.1f, 2f)), "stronger near the mouth");
        }

        [Test]
        public void SteamVent_OffsetShiftsTheCycle()
        {
            var a = new SteamVent(10f, 0f);
            var b = new SteamVent(10f, 3f);
            float t = 10f - SteamVent.EruptSeconds + 0.1f;
            Assert.That(a.PhaseAt(t), Is.EqualTo(SteamPhase.Eruption));
            Assert.That(b.PhaseAt(t), Is.Not.EqualTo(SteamPhase.Eruption));
        }

        [Test]
        public void MushroomShelf_AllowsOneExtraBlockClimb_OnlyOnCapShelf()
        {
            Assert.That(MushroomShelf.ExtraClimb(SurfaceZone.CapShelf), Is.EqualTo(1));
            Assert.That(MushroomShelf.ExtraClimb(SurfaceZone.MyceliumFloor), Is.EqualTo(0));
            Assert.That(MushroomShelf.ExtraClimb(SurfaceZone.Plain), Is.EqualTo(0));
        }

        [Test]
        public void FaceWalker_ClimbsTwoBlockStepOnlyWhereExtraClimbIsGranted()
        {
            const int Size = 8;
            var frame = FaceFrame.ForNormal(new Int3(0, 1, 0), Size);
            // 열 u >= 4 는 높이 3, 나머지는 높이 1.
            Func<Int3, bool> solid = cell =>
            {
                Int3 face = frame.ToFaceCell(cell);
                int height = face.X >= 4 ? 3 : 1;
                return face.Y < height;
            };

            var plain = new FaceWalker(frame, solid);
            Assert.That(plain.TryStand(4.5f, 3.5f, 1, out _), Is.False, "two-block step is a wall for the plain walker");

            var shelf = new FaceWalker(frame, solid, 0, 1, (u, v) => u >= 4 ? 1 : 0);
            Assert.That(shelf.TryStand(4.5f, 3.5f, 1, out int feet), Is.True);
            Assert.That(feet, Is.EqualTo(3));
        }

        [Test]
        public void ForestCover_LogBlocksAStraightShot_ButNotOneThatPassesBeside()
        {
            var log = new CoverLog(0f, 0f, 1.5f, 0.4f, 0f); // x 축을 따라 누운 통나무
            Assert.That(ProjectileCover.Blocks(-5f, -3f, 5f, 3f, log), Is.True, "diagonal shot through the log");
            Assert.That(ProjectileCover.Blocks(-5f, 0f, 5f, 0f, log), Is.True);
            Assert.That(ProjectileCover.Blocks(-5f, 2f, 5f, 2f, log), Is.False, "shot passing beside");
            Assert.That(ProjectileCover.Blocks(-5f, 0f, -3f, 0f, log), Is.False, "short of the log");
            Assert.That(ProjectileCover.Blocks(-5f, 0f, -1f, 0f, log), Is.True, "ends inside the log");
        }

        [Test]
        public void ForestCover_RotatedLog_BlocksAlongItsOwnAxis()
        {
            var log = new CoverLog(0f, 0f, 1.5f, 0.4f, (float)(Math.PI / 2.0)); // z 축을 따라 누운 통나무
            Assert.That(ProjectileCover.Blocks(0f, -5f, 0f, 5f, log), Is.True);
            Assert.That(ProjectileCover.Blocks(1.5f, -5f, 1.5f, 5f, log), Is.False);
        }

        [Test]
        public void LakeCauseways_GiveAWalkableCrossingOverDeepWater()
        {
            BiomeMap map = BiomeMap.ForSeed(Seed, GrassSet);
            var field = new TerrainField(Seed, SlotScale.BaselineSlotCells, map);
            int last = field.WorldSize - 1;
            int margin = field.SlotSize / 8;
            bool anyFaceChecked = false;
            for (int face = 0; face < 6; face++)
            {
                if (field.BiomeAt(CellOn(field, face, last / 2, last / 2)) != BiomeKind.Lake)
                {
                    continue;
                }

                // 이 면의 깊은 물이 있는지, 그리고 깊은 물 없이 면을 가로지르는 줄이 가로·세로 모두 있는지.
                bool anyDeep = false;
                bool rowClear = false;
                bool columnClear = false;
                // 호수는 슬롯 가운데에 있으므로, 면 가운데 슬롯의 가운데 띠에서 가로·세로 줄을 찾는다.
                for (int fixedCoordinate = (int)(last * 0.4); fixedCoordinate <= (int)(last * 0.6); fixedCoordinate++)
                {
                    bool row = true;
                    bool column = true;
                    for (int t = margin; t < last - margin; t++)
                    {
                        SurfaceZone a = field.ZoneAt(CellOn(field, face, fixedCoordinate, t));
                        SurfaceZone b = field.ZoneAt(CellOn(field, face, t, fixedCoordinate));
                        anyDeep |= a == SurfaceZone.DeepWater || b == SurfaceZone.DeepWater;
                        row &= a != SurfaceZone.DeepWater;
                        column &= b != SurfaceZone.DeepWater;
                    }

                    rowClear |= row;
                    columnClear |= column;
                }

                anyFaceChecked = true;
                Assert.That(anyDeep, Is.True, "the lake face has deep water");
                Assert.That(rowClear && columnClear, Is.True, $"face {face} needs a causeway across in both directions");
            }

            Assert.That(anyFaceChecked, Is.True, "the test seed must contain a lake face");
        }

        [Test]
        public void LavaBurn_AccumulatesToWholeHearts_AndNothingWithoutContact()
        {
            var burn = new BurnAccumulator();
            Assert.That(burn.Tick(0f, 1f), Is.EqualTo(0));
            int hearts = 0;
            for (int i = 0; i < 10; i++)
            {
                hearts += burn.Tick(GroundEffects.LavaBurnPerSecond, 0.1f);
            }

            Assert.That(hearts, Is.EqualTo(1), "one second of contact costs one heart");
            hearts += burn.Tick(GroundEffects.LavaBurnPerSecond, 0.5f);
            Assert.That(hearts, Is.EqualTo(1), "half a second is not a heart yet");
            burn.Reset();
            Assert.That(burn.Tick(GroundEffects.LavaBurnPerSecond, 0.5f), Is.EqualTo(0), "reset clears the partial heart");
        }

        [Test]
        public void GimmickLattice_IsDeterministic_StaysInsideItsCell_AndVariesAcrossCells()
        {
            GimmickSite a = GimmickLattice.SiteInCell(7, 3, -2);
            GimmickSite b = GimmickLattice.SiteInCell(7, 3, -2);
            Assert.That(a.X, Is.EqualTo(b.X));
            Assert.That(a.Z, Is.EqualTo(b.Z));
            Assert.That(a.Roll, Is.EqualTo(b.Roll));

            var xs = new System.Collections.Generic.HashSet<float>();
            for (int cx = -4; cx < 4; cx++)
            {
                for (int cz = -4; cz < 4; cz++)
                {
                    GimmickSite s = GimmickLattice.SiteInCell(12345, cx, cz);
                    Assert.That(s.X, Is.InRange((cx * GimmickLattice.Spacing) + GimmickLattice.Margin, ((cx + 1) * GimmickLattice.Spacing) - GimmickLattice.Margin));
                    Assert.That(s.Z, Is.InRange((cz * GimmickLattice.Spacing) + GimmickLattice.Margin, ((cz + 1) * GimmickLattice.Spacing) - GimmickLattice.Margin));
                    Assert.That(s.Roll, Is.InRange(0f, 0.9999999f));
                    xs.Add(s.X - (cx * GimmickLattice.Spacing));
                }
            }

            Assert.That(xs.Count, Is.GreaterThan(32), "offsets differ cell to cell");
            Assert.That(GimmickLattice.SiteInCell(1, 0, 0).X, Is.Not.EqualTo(GimmickLattice.SiteInCell(2, 0, 0).X), "seed matters");
        }

        [Test]
        public void VeinChainAndSporeCloud_FollowTheirRules()
        {
            Assert.That(VeinChain.LitCount(10, 0.26f), Is.EqualTo(5));
            Assert.That(VeinChain.LitCount(10, 9f), Is.EqualTo(10));
            (float x, float z) = VeinChain.Reflect(1f, 0f, -1f, 0f);
            Assert.That(x, Is.EqualTo(-1f).Within(1e-5f));
            Assert.That(z, Is.EqualTo(0f).Within(1e-5f));
            Assert.That(SporeCloud.Radius(WeatherKind.Rain), Is.EqualTo(0f));
            Assert.That(SporeCloud.Radius(WeatherKind.Clear), Is.GreaterThan(0f));
        }
    }
}
