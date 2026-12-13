using System;
using System.Collections.Generic;
using CUBE.Combat;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// 주무기 54종의 고유 공격(docs/design/군계별-주무기-개편안.md "공격과 활용" 칸). 수치는 임시값이라 크기가 아니라 일어나는 일을 확인한다.
    /// </summary>
    public sealed class WeaponArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);

        // ── 초원 ──

        [Test]
        public void BarleyFlail_InnerHitsFirst_OuterHitsLate()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(1.0f, 0f);
            WeaponTarget far = field.Add(2.4f, 0f);
            field.Swing("W010", Origin, East);
            Assert.AreEqual(1, field.HitsOn(near));
            Assert.AreEqual(0, field.HitsOn(far));
            field.Run(0.5f);
            Assert.AreEqual(1, field.HitsOn(near), "안쪽 적을 두 번 치지 않는다");
            Assert.AreEqual(1, field.HitsOn(far));
        }

        [Test]
        public void SwallowJavelin_PinsTheEnemyOnlyWhenAWallIsBehind()
        {
            var open = new FakeField();
            WeaponTarget free = open.Add(3f, 0f);
            open.Throw("W011", Origin, East);
            open.Run(1.5f);
            Assert.Greater(free.Brain.Position.X, 3.5f, "뒤로 밀린다");
            Assert.IsFalse(free.Brain.Status.IsRooted);

            var walled = new FakeField { WallX = 5f };
            WeaponTarget pinned = walled.Add(3.5f, 0f);
            walled.Throw("W011", Origin, East);
            walled.Run(0.8f);
            Assert.IsTrue(pinned.Brain.Status.IsRooted);
            Assert.Less(pinned.Brain.Position.X, 5f, "벽을 뚫지 않는다");
            Assert.AreEqual(2, walled.HitsOn(pinned), "벽에 박히며 한 번 더 다친다");
        }

        [Test]
        public void WindmillWheel_RollsFartherDownhill_AndShovesEveryone()
        {
            float flat = RollDistance(0f);
            Assert.Greater(RollDistance(-0.3f), flat);
            Assert.Less(RollDistance(0.3f), flat);

            var field = new FakeField();
            WeaponTarget a = field.Add(2f, 0f);
            WeaponTarget b = field.Add(4f, 0f);
            field.Throw("W012", Origin, East);
            field.Run(2f);
            Assert.AreEqual(1, field.HitsOn(a));
            Assert.AreEqual(1, field.HitsOn(b));
            Assert.Greater(a.Brain.Position.X, 2.5f);
        }

        [Test]
        public void SunsetScythe_CutsOutsideThenInside()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(0.8f, 0f);
            WeaponTarget far = field.Add(2.4f, 0f);
            field.Swing("W013", Origin, East);
            Assert.AreEqual(0, field.HitsOn(near));
            Assert.AreEqual(1, field.HitsOn(far));
            field.Run(0.5f);
            Assert.AreEqual(1, field.HitsOn(near));
            Assert.AreEqual(1, field.HitsOn(far));
        }

        [Test]
        public void FieldFoldingShears_SecondFurrowPullsEnemiesBetween()
        {
            var field = new FakeField();
            WeaponTarget between = field.Add(1.6f, 2.6f);
            WeaponTarget outside = field.Add(1.6f, 8f);
            field.Swing("W014", Origin, East);
            field.Swing("W014", new CombatVector(0f, 4f), East);
            Assert.Less(Math.Abs(between.Brain.Position.Z - 2f), 0.3f, "두 고랑 가운데로 끌린다");
            Assert.AreEqual(8f, outside.Brain.Position.Z, 0.01f);
            Assert.IsFalse(field.HasZone(WeaponZoneKind.Furrow), "고랑 한 쌍은 한 번만 접힌다");
        }

        // ── 숲 ──

        [Test]
        public void KnotHatchet_StaggersOnlyAtTheTip()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(0.9f, 0f);
            WeaponTarget tip = field.Add(1.8f, 0f);
            field.Swing("W015", Origin, East);
            Assert.IsFalse(near.Brain.Status.IsStaggered);
            Assert.IsTrue(tip.Brain.Status.IsStaggered);
        }

        [Test]
        public void PineconeMaul_ScalesFlyPastTheFrontEnemy()
        {
            var field = new FakeField();
            WeaponTarget front = field.Add(1.3f, 0f);
            WeaponTarget behind = field.Add(3.2f, 0f);
            field.Swing("W016", Origin, East);
            field.Run(1f);
            Assert.AreEqual(1, field.HitsOn(front), "비늘은 때린 적을 다시 맞히지 않는다");
            Assert.AreEqual(1, field.HitsOn(behind));
        }

        [Test]
        public void WoodpeckerCrossbow_BoltInAWallLuresEnemies()
        {
            var field = new FakeField { WallX = 4f };
            Assert.IsNull(field.Arts.LureFor(new CombatVector(3f, 2f)));
            field.Throw("W017", Origin, East);
            field.Run(0.8f);
            CombatVector? lure = field.Arts.LureFor(new CombatVector(3f, 2f));
            Assert.IsTrue(lure.HasValue);
            Assert.AreEqual(4f, lure.Value.X, 0.6f);
            Assert.IsNull(field.Arts.LureFor(new CombatVector(40f, 0f)), "멀면 듣지 못한다");
            field.Run(6f);
            Assert.IsNull(field.Arts.LureFor(new CombatVector(3f, 2f)));
        }

        [Test]
        public void StagHook_PullsOnlyTheFarthestEnemy()
        {
            var field = new FakeField();
            WeaponTarget hugging = field.Add(0.8f, 0f);
            WeaponTarget hooked = field.Add(2.6f, 0f);
            field.Swing("W018", Origin, East);
            Assert.AreEqual(0, field.HitsOn(hugging), "바짝 붙은 적은 뿔 안으로 빠진다");
            Assert.AreEqual(1, field.HitsOn(hooked));
            Assert.Less(hooked.Brain.Position.Length, 1.5f);
        }

        [Test]
        public void GrowthRingBow_DragsBackAnEnemyThatLeftItsRing()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(3f, 0f);
            field.Throw("W019", Origin, East);
            field.Run(0.6f);
            Assert.IsTrue(field.HasZone(WeaponZoneKind.GrowthRing));
            target.Brain.ApplyPush(new CombatVector(0f, 4f));
            field.Throw("W019", Origin, target.Brain.Position);
            field.Run(0.8f);
            Assert.AreEqual(2, field.HitsOn(target));
            Assert.Less((target.Brain.Position - new CombatVector(3f, 0f)).Length, 1f);
            Assert.IsFalse(field.HasZone(WeaponZoneKind.GrowthRing));
        }

        // ── 설원 ──

        [Test]
        public void SnowShield_PushesForward()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.2f, 0f);
            field.Swing("W020", Origin, East);
            Assert.Greater(target.Brain.Position.X, 2.5f);
        }

        [Test]
        public void HareRake_HitsTwice_AndTheSecondScratchSlows()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1f, 0f);
            field.Swing("W021", Origin, East);
            Assert.IsFalse(target.Brain.Status.IsSlowed);
            field.Run(0.3f);
            Assert.AreEqual(2, field.HitsOn(target));
            Assert.IsTrue(target.Brain.Status.IsSlowed);
        }

        [Test]
        public void KnotSling_SnowWetsNeighbours_AndTheCoreFliesOn()
        {
            var field = new FakeField();
            WeaponTarget first = field.Add(3f, 0f);
            WeaponTarget neighbour = field.Add(3f, 1.2f);
            WeaponTarget behind = field.Add(5f, 0f);
            field.Throw("W022", Origin, East);
            field.Run(1.2f);
            Assert.IsTrue(first.Brain.Status.IsWet);
            Assert.IsTrue(neighbour.Brain.Status.IsWet);
            Assert.AreEqual(0, field.HitsOn(neighbour));
            Assert.AreEqual(1, field.HitsOn(behind));
        }

        [Test]
        public void AvalancheBell_BlowsSnowAfterABeat()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(3f, 0f);
            field.Swing("W023", Origin, East);
            Assert.AreEqual(0, field.HitsOn(far));
            field.Run(0.8f);
            Assert.AreEqual(1, field.HitsOn(far));
            Assert.Greater(far.Brain.Position.X, 4f);
        }

        [Test]
        public void WhiteNightBanner_SlowsWhilePlanted_ThenCollapsesForward()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(3f, 0f);
            field.Swing("W024", Origin, East);
            Assert.IsTrue(field.Arts.IsPlanted(LegacyWeapons.ById("W024")));
            Assert.AreEqual(0, field.HitsOn(target));
            field.Run(0.2f);
            Assert.IsTrue(target.Brain.Status.IsSlowed);
            float before = target.Brain.Position.X;
            field.Swing("W024", Origin, East);
            Assert.AreEqual(1, field.HitsOn(target));
            Assert.Greater(target.Brain.Position.X, before + 1f);
            Assert.IsFalse(field.Arts.IsPlanted(LegacyWeapons.ById("W024")));
        }

        // ── 빙판 ──

        [Test]
        public void DriftAwl_RootsOnlyAgainstAWall()
        {
            var open = new FakeField();
            WeaponTarget free = open.Add(1.5f, 0f);
            open.Swing("W025", Origin, East);
            Assert.AreEqual(1, open.HitsOn(free));
            Assert.IsFalse(free.Brain.Status.IsRooted);

            var walled = new FakeField { WallX = 2.2f };
            WeaponTarget cornered = walled.Add(1.5f, 0f);
            walled.Swing("W025", Origin, East);
            Assert.IsTrue(cornered.Brain.Status.IsRooted);
        }

        [Test]
        public void TwinSled_PiercesOnTheSameLevel_AndStopsAtALedge()
        {
            var field = new FakeField { LedgeX = 5f };
            WeaponTarget a = field.Add(2f, 0f);
            WeaponTarget b = field.Add(4f, 0f);
            WeaponTarget below = field.Add(6.5f, 0f);
            field.Throw("W026", Origin, East);
            field.Run(2f);
            Assert.AreEqual(1, field.HitsOn(a));
            Assert.AreEqual(1, field.HitsOn(b));
            Assert.AreEqual(0, field.HitsOn(below));
        }

        [Test]
        public void IceCueBall_BreaksIntoShardsAtTheFirstWall()
        {
            var field = new FakeField { WallX = 4f };
            field.Throw("W027", Origin, East);
            field.Run(0.7f);
            Assert.AreEqual(3, field.Launched);
            Assert.IsTrue(field.AnyShotFlyingWest(), "벽에서 되튕긴다");
        }

        [Test]
        public void MirrorFinSword_WideSweepThenNarrowThrust()
        {
            var field = new FakeField();
            WeaponTarget side = field.Add(0.3f, 1.4f);
            WeaponTarget ahead = field.Add(2.5f, 0f);
            field.Swing("W028", Origin, East);
            Assert.AreEqual(1, field.HitsOn(side));
            Assert.AreEqual(0, field.HitsOn(ahead));
            field.Run(0.5f);
            Assert.AreEqual(1, field.HitsOn(side));
            Assert.AreEqual(1, field.HitsOn(ahead));
        }

        [Test]
        public void IceBreakerWire_CutsEverythingBetweenAnchorAndHand()
        {
            var field = new FakeField();
            WeaponTarget between = field.Add(1.2f, 3f);
            WeaponTarget aside = field.Add(5f, 3f);
            field.Swing("W029", Origin, East);
            Assert.IsTrue(field.Arts.IsPlanted(LegacyWeapons.ById("W029")));
            field.Swing("W029", new CombatVector(1.2f, 6f), East);
            Assert.AreEqual(1, field.HitsOn(between));
            Assert.AreEqual(0, field.HitsOn(aside));
            Assert.AreEqual(3, field.Launched, "박힌 끝에서 조각이 튄다");
        }

        // ── 화산 ──

        [Test]
        public void CinderfangHatchet_PullsAtTheTip()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(0.9f, 0f);
            WeaponTarget tip = field.Add(1.9f, 0f);
            field.Swing("W030", Origin, East);
            Assert.AreEqual(0.9f, near.Brain.Position.X, 0.01f);
            Assert.Less(tip.Brain.Position.X, 1.4f);
        }

        [Test]
        public void EruptionFist_BlastsBehindTheTarget()
        {
            var field = new FakeField();
            WeaponTarget front = field.Add(1.1f, 0f);
            WeaponTarget behind = field.Add(3.2f, 0f);
            field.Swing("W031", Origin, East);
            Assert.AreEqual(3, field.Launched);
            field.Run(1f);
            Assert.AreEqual(1, field.HitsOn(front));
            Assert.AreEqual(1, field.HitsOn(behind));

            var miss = new FakeField();
            miss.Swing("W031", Origin, East);
            Assert.AreEqual(0, miss.Launched, "주먹이 닿아야 마개가 빠진다");
        }

        [Test]
        public void ObsidianFan_ThrustsThenOpensSideways()
        {
            var field = new FakeField();
            WeaponTarget ahead = field.Add(2.4f, 0f);
            WeaponTarget side = field.Add(0.3f, 1.2f);
            field.Swing("W032", Origin, East);
            Assert.AreEqual(1, field.HitsOn(ahead));
            Assert.AreEqual(0, field.HitsOn(side));
            field.Run(0.5f);
            Assert.AreEqual(1, field.HitsOn(side));
        }

        [Test]
        public void MoltenJaw_HoldsOne_AndSpitsAtTheNext()
        {
            var field = new FakeField();
            WeaponTarget held = field.Add(1.2f, 0f);
            WeaponTarget behind = field.Add(3f, 0f);
            field.Swing("W033", Origin, East);
            Assert.IsTrue(held.Brain.Status.IsRooted);
            field.Run(1f);
            Assert.AreEqual(1, field.HitsOn(held));
            Assert.AreEqual(1, field.HitsOn(behind));
            Assert.IsFalse(behind.Brain.Status.IsRooted);
        }

        [Test]
        public void CalderaHeartweight_LeavesLight_ThenShocksTheGroundWhenPulled()
        {
            var field = new FakeField();
            WeaponTarget around = field.Add(2.2f, 2.4f);
            field.Swing("W034", Origin, East);
            Assert.IsTrue(field.HasZone(WeaponZoneKind.EmberPool));
            Assert.AreEqual(0, field.HitsOn(around));
            field.Swing("W034", Origin, East);
            Assert.AreEqual(1, field.HitsOn(around));
            Assert.IsFalse(field.HasZone(WeaponZoneKind.EmberPool), "사슬을 당기면 불이 꺼진다");
        }

        // ── 호수 ──

        [Test]
        public void PaddleSpear_PushesWetEnemiesFarther()
        {
            var field = new FakeField();
            WeaponTarget dry = field.Add(1.5f, 0.3f);
            WeaponTarget wet = field.Add(1.5f, -0.3f);
            wet.Brain.Status.ApplyWet(5f);
            field.Swing("W035", Origin, East);
            Assert.Greater(Math.Abs(wet.Brain.Position.Z + 0.3f), Math.Abs(dry.Brain.Position.Z - 0.3f) + 0.5f);
        }

        [Test]
        public void TwinWeightNet_OpensWiderAlongTheWay_AndRoots()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(5f, 0.85f);
            field.Throw("W036", Origin, East);
            field.Run(1.2f);
            Assert.IsTrue(target.Brain.Status.IsRooted);
        }

        [Test]
        public void KingfisherSpear_JetReachesBehindAWetTarget()
        {
            var field = new FakeField();
            WeaponTarget front = field.Add(1.8f, 0f);
            WeaponTarget behind = field.Add(4.2f, 0f);
            field.Swing("W037", Origin, East);
            Assert.IsTrue(front.Brain.Status.IsWet);
            Assert.AreEqual(0, field.HitsOn(behind));
            field.Swing("W037", Origin, East);
            Assert.AreEqual(1, field.HitsOn(behind));
        }

        [Test]
        public void MoonNetHarpoon_DragsEnemiesOnTheWayBack()
        {
            var field = new FakeField();
            WeaponTarget aside = field.Add(4f, 0.9f);
            field.Throw("W038", Origin, East);
            field.Run(3f);
            Assert.Less(aside.Brain.Position.Length, 2.5f, "그물에 걸려 손 쪽으로 끌려온다");
            Assert.AreEqual(0, field.ShotCount, "손으로 돌아온다");
        }

        [Test]
        public void UpsideDownLighthouse_Lures_ThenDropsAPillar()
        {
            var field = new FakeField();
            Weapon lighthouse = LegacyWeapons.ById("W039");
            field.Throw("W039", Origin, East);
            field.Run(1.5f);
            Assert.IsTrue(field.Arts.IsPlanted(lighthouse));
            CombatVector spot = field.Arts.LureFor(new CombatVector(4f, 2f)).Value;
            WeaponTarget lured = field.Add(spot.X + 0.8f, spot.Z);
            Assert.IsTrue(field.Arts.TryRecall(lighthouse, Origin, 2));
            Assert.AreEqual(1, field.HitsOn(lured));
            Assert.IsTrue(lured.Brain.Status.IsWet);
            Assert.IsFalse(field.Arts.TryRecall(lighthouse, Origin, 2));
        }

        // ── 사막 ──

        [Test]
        public void StrataCleaver_SendsAGroundWave()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(3.5f, 0f);
            field.Swing("W040", Origin, East);
            Assert.AreEqual(0, field.HitsOn(far));
            field.Run(1f);
            Assert.AreEqual(1, field.HitsOn(far));
        }

        [Test]
        public void ScorpionWhip_SnatchesOnlyTheTipTargetSideways()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(1.2f, 0f);
            WeaponTarget tip = field.Add(2.8f, 0f);
            field.Swing("W041", Origin, East);
            Assert.AreEqual(1, field.HitsOn(near));
            Assert.AreEqual(1, field.HitsOn(tip));
            Assert.AreEqual(0f, near.Brain.Position.Z, 0.01f);
            Assert.Greater(Math.Abs(tip.Brain.Position.Z), 1f);
        }

        [Test]
        public void SingingSandBells_TheSoundMovesWithTheFrame()
        {
            var field = new FakeField();
            field.Throw("W042", Origin, East);
            field.Run(0.3f);
            float first = field.Arts.LureFor(new CombatVector(2f, 2f)).Value.X;
            field.Run(0.4f);
            Assert.Greater(field.Arts.LureFor(new CombatVector(2f, 2f)).Value.X, first + 0.5f);
        }

        [Test]
        public void EclipseRing_HoversThenCutsOnTheWayBack()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(3f, 0f);
            field.Throw("W043", Origin, East);
            field.Run(0.8f);
            Assert.AreEqual(1, field.HitsOn(target));
            Assert.AreEqual(1, field.ShotCount, "끝에서 잠시 머문다");
            field.Run(3f);
            Assert.AreEqual(2, field.HitsOn(target));
            Assert.AreEqual(0, field.ShotCount);
        }

        [Test]
        public void HourglassGlaive_CutsTheSamePlaceAgainLater()
        {
            var field = new FakeField();
            field.Swing("W044", Origin, East);
            WeaponTarget lured = field.Add(1.5f, 0f);
            Assert.AreEqual(0, field.HitsOn(lured));
            field.Run(2f);
            Assert.AreEqual(1, field.HitsOn(lured));
        }

        // ── 수정 지대 ──

        [Test]
        public void CrystalWedge_SplitsToBothSides()
        {
            var field = new FakeField();
            WeaponTarget first = field.Add(3f, 0f);
            WeaponTarget left = field.Add(3f, 1.8f);
            WeaponTarget right = field.Add(3f, -1.8f);
            field.Throw("W045", Origin, East);
            field.Run(1.2f);
            Assert.AreEqual(1, field.HitsOn(first));
            Assert.AreEqual(1, field.HitsOn(left));
            Assert.AreEqual(1, field.HitsOn(right));
        }

        [Test]
        public void BellFork_RippleFollowsConnectedGroundOnly()
        {
            var field = new FakeField { LedgeX = 2.4f };
            WeaponTarget struck = field.Add(1.4f, 0f);
            WeaponTarget sameLevel = field.Add(1.4f, 2.2f);
            WeaponTarget below = field.Add(3.2f, 0.5f);
            field.Swing("W046", Origin, East);
            field.Run(0.5f);
            Assert.AreEqual(1, field.HitsOn(struck));
            Assert.AreEqual(1, field.HitsOn(sameLevel));
            Assert.AreEqual(0, field.HitsOn(below));
        }

        [Test]
        public void ReflectingWeapon_IsOnlyTheMirrorShield()
        {
            // 개편판에서는 거울 방패(W028)만 탄을 되돌린다. 거울지느러미 검은 개편 전 무기다.
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                Assert.AreEqual(weapon.Id == "W028", WeaponArts.Reflects(weapon), weapon.Id);
            }

            Assert.IsTrue(WeaponArts.Reflects(LegacyWeapons.ById("W028")));
        }

        [Test]
        public void ResonanceCrown_SpreadsSidewaysFromTheStruckEnemy()
        {
            var field = new FakeField();
            WeaponTarget middle = field.Add(2f, 0f);
            WeaponTarget beside = field.Add(2f, 2.2f);
            WeaponTarget behind = field.Add(4.5f, 0f);
            field.Swing("W048", Origin, East);
            field.Run(0.5f);
            Assert.AreEqual(1, field.HitsOn(middle));
            Assert.AreEqual(1, field.HitsOn(beside));
            Assert.AreEqual(0, field.HitsOn(behind));
        }

        [Test]
        public void EmptyStarTriangle_ThreeCrystalsRingTheEdges()
        {
            var field = new FakeField { WallX = 6f };
            field.Throw("W049", new CombatVector(0f, -3f), East);
            field.Throw("W049", new CombatVector(0f, 3f), East);
            field.Run(1f);
            WeaponTarget onEdge = field.Add(5.8f, 0f);
            field.Run(1f);
            Assert.AreEqual(0, field.HitsOn(onEdge), "두 개로는 울리지 않는다");
            field.Throw("W049", new CombatVector(3f, 0f), new CombatVector(-1f, 0f));
            field.Run(2.5f);
            Assert.AreEqual(1, field.HitsOn(onEdge));
        }

        // ── 버섯 숲 ──

        [Test]
        public void GillClub_SporesSlowTheTargetAndItsNeighbour()
        {
            var field = new FakeField();
            WeaponTarget struck = field.Add(1.4f, 0f);
            WeaponTarget neighbour = field.Add(2.6f, 0f);
            field.Swing("W050", Origin, East);
            Assert.IsTrue(struck.Brain.Status.IsSlowed);
            Assert.IsTrue(neighbour.Brain.Status.IsSlowed);
            Assert.AreEqual(0, field.HitsOn(neighbour));
        }

        [Test]
        public void LanternCap_LightsTheFeetOfTheEnemyItHits()
        {
            var field = new FakeField();
            field.Add(3f, 0f);
            field.Throw("W051", Origin, East);
            field.Run(1f);
            WeaponZone light = field.Zone(WeaponZoneKind.LightPool);
            Assert.AreEqual(3f, light.Position.X, 0.8f);
        }

        [Test]
        public void PuffballGun_DecoyBurstsWhenTouched()
        {
            var field = new FakeField { WallX = 4f };
            field.Throw("W052", Origin, East);
            field.Run(1f);
            Assert.IsTrue(field.HasZone(WeaponZoneKind.Puffball));
            Assert.IsNotNull(field.Arts.LureFor(new CombatVector(3f, 3f)));
            WeaponTarget toucher = field.Add(field.Zone(WeaponZoneKind.Puffball).Position.X, 0.4f);
            field.Run(0.2f);
            Assert.IsTrue(toucher.Brain.Status.IsSlowed);
            Assert.IsFalse(field.HasZone(WeaponZoneKind.Puffball));
        }

        [Test]
        public void GhostUmbrella_MarksThenBursts()
        {
            var field = new FakeField();
            WeaponTarget marked = field.Add(1.6f, 0f);
            WeaponTarget neighbour = field.Add(1.6f, 1.5f);
            field.Swing("W053", Origin, East);
            Assert.AreEqual(1, field.HitsOn(marked));
            Assert.IsTrue(field.HasZone(WeaponZoneKind.SporeMark));
            Assert.IsFalse(neighbour.Brain.Status.IsSlowed);
            field.Swing("W053", Origin, East);
            Assert.IsTrue(neighbour.Brain.Status.IsSlowed);
            Assert.IsTrue(marked.Brain.Status.IsSlowed);
            Assert.IsFalse(field.HasZone(WeaponZoneKind.SporeMark));
        }

        [Test]
        public void MyceliumLoom_PullsTwoThreadedEnemiesTogetherOnceTaut()
        {
            var field = new FakeField();
            WeaponTarget a = field.Add(3f, 0f);
            WeaponTarget b = field.Add(3f, 1.2f);
            field.Throw("W054", Origin, East);
            field.Run(0.8f);
            field.Throw("W054", Origin, new CombatVector(3f, 1.2f));
            field.Run(0.8f);
            Assert.IsTrue(field.HasZone(WeaponZoneKind.Thread));
            Assert.AreEqual(1.2f, (a.Brain.Position - b.Brain.Position).Length, 0.4f, "느슨하면 당기지 않는다");
            b.Brain.ApplyPush(new CombatVector(0f, 4f));
            field.Run(0.2f);
            Assert.Less((a.Brain.Position - b.Brain.Position).Length, 2f);
            Assert.IsFalse(field.HasZone(WeaponZoneKind.Thread));
        }

        // ── 공통 ──

        [Test]
        public void CrackedPlate_BouncesOffAWallOnce_AndARockStops()
        {
            var plate = new FakeField { WallX = 3f };
            plate.Throw("W008", Origin, East);
            plate.Run(0.45f);
            Assert.IsTrue(plate.AnyShotFlyingWest());

            var rock = new FakeField { WallX = 3f };
            rock.Throw("W001", Origin, East);
            rock.Run(0.45f);
            Assert.AreEqual(0, rock.ShotCount);
        }

        [Test]
        public void ThrowFromInsideACave_IsNotStoppedByTheRoofAbove()
        {
            // 동굴에서는 지표 높이가 어디나 똑같이 높다. 던진 자리와 견줘 높아진 곳만 벽이다.
            var field = new FakeField { BaseHeight = 8f };
            WeaponTarget target = field.Add(5f, 0f);
            field.Throw("W001", Origin, East);
            field.Run(1f);
            Assert.AreEqual(1, field.HitsOn(target));
        }

        [Test]
        public void Cancel_RemovesPlantedWeapon_SoASwappedWeaponLeavesNothingBehind()
        {
            var field = new FakeField();
            Weapon banner = LegacyWeapons.ById("W024");
            field.Swing("W024", Origin, East);
            field.Arts.Cancel(banner);
            Assert.IsFalse(field.Arts.IsPlanted(banner));
            Assert.AreEqual(0, field.Arts.Zones.Count);
        }

        [Test]
        public void EveryMeleeWeapon_DamagesAnEnemyWithinItsReach()
        {
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                if (weapon.AttackKind != WeaponAttackKind.Melee)
                {
                    continue;
                }

                var field = new FakeField();
                WeaponTarget target = field.Add(weapon.Range * 0.8f, 0f);
                field.Swing(weapon, Origin, East);
                field.Run(1.5f);
                field.Swing(weapon, Origin, East);
                field.Run(1.5f);
                Assert.GreaterOrEqual(field.HitsOn(target), 1, weapon.Id);
            }
        }

        // 디렉터 결정 2026-12-12: 근접 공격은 벽 너머에 닿지 않는다.
        [Test]
        public void EveryMeleeWeapon_CannotReachThroughAWall()
        {
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                if (weapon.AttackKind != WeaponAttackKind.Melee)
                {
                    continue;
                }

                float distance = weapon.Range * 0.8f;
                var field = new FakeField { WallX = distance - 0.95f, WallEndX = distance - 0.45f };
                WeaponTarget target = field.Add(distance, 0f);
                field.Swing(weapon, Origin, East);
                field.Run(1.5f);
                field.Swing(weapon, Origin, East);
                field.Run(1.5f);
                Assert.AreEqual(0, field.HitsOn(target), weapon.Id);
                Assert.AreEqual(distance, target.Brain.Position.X, 0.001f, $"{weapon.Id} 벽 너머를 밀거나 당기지 않는다");
            }
        }

        [Test]
        public void IsWalledOff_OnlyWhenSomethingBetweenRisesAboveBoth()
        {
            var thin = new FakeField { WallX = 1f, WallEndX = 1.5f };
            Assert.IsTrue(thin.Arts.IsWalledOff(Origin, new CombatVector(2f, 0f)));
            Assert.IsTrue(thin.Arts.IsWalledOff(new CombatVector(2f, 0f), Origin), "어느 쪽에서 봐도 같다");
            Assert.IsFalse(thin.Arts.IsWalledOff(Origin, new CombatVector(0.8f, 0f)));
            Assert.IsFalse(thin.Arts.IsWalledOff(Origin, new CombatVector(1.2f, 0f)), "턱 위에 선 적은 가려진 것이 아니다");

            var low = new FakeField { WallX = 1f, WallEndX = 1.5f, WallHeight = 0.5f };
            Assert.IsFalse(low.Arts.IsWalledOff(Origin, new CombatVector(2f, 0f)), "한 단은 벽이 아니다");
            var slope = new FakeField { Slope = 1f };
            Assert.IsFalse(slope.Arts.IsWalledOff(Origin, new CombatVector(3f, 0f)));
        }

        [Test]
        public void EveryThrownWeapon_DamagesTheFirstEnemy()
        {
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                if (weapon.AttackKind != WeaponAttackKind.Throw)
                {
                    continue;
                }

                var field = new FakeField();
                WeaponTarget target = field.Add(3f, 0f);
                field.Throw(weapon, Origin, East);
                field.Run(1.5f);
                Assert.GreaterOrEqual(field.HitsOn(target), 1, weapon.Id);
            }
        }

        [Test]
        public void ShotWear_LosesOnePerShot_AndBreaksAtZero()
        {
            var slot = new WeaponSlot();
            Weapon bow = LegacyWeapons.ById("W019");
            Assert.AreEqual(WeaponConsumeKind.ShotWear, bow.ConsumeKind);
            slot.TryPickUp(bow, 0f, out _);
            for (int i = 0; i < bow.MaxDurability; i++)
            {
                Assert.AreEqual(bow, slot.Current);
                Assert.IsTrue(slot.TryConsumeThrow(out Weapon fired, out _));
                Assert.AreEqual(bow, fired);
            }

            Assert.IsFalse(slot.IsArmed);
        }

        private static float RollDistance(float slope)
        {
            var field = new FakeField { Slope = slope };
            PlayerProjectile wheel = field.Throw("W012", Origin, East);
            field.Run(4f);
            return wheel.Position.X;
        }

        /// <summary>평지(선택: 벽·턱·경사) 위의 가짜 싸움터. 본게임의 CombatSession 이 하는 투척물 진행을 같은 순서로 흉내 낸다.</summary>
        internal sealed class FakeField : IWeaponField
        {
            private const float Step = 1f / 60f;

            private readonly List<WeaponTarget> _targets = new();
            private readonly List<PlayerProjectile> _shots = new();
            private readonly Dictionary<int, int> _hits = new();

            public FakeField()
            {
                Arts = new WeaponArts(this);
            }

            public float WallX { get; set; } = 1000f;

            public float WallEndX { get; set; } = 2000f;

            public float WallHeight { get; set; } = 10f;

            public float LedgeX { get; set; } = 1000f;

            public float Slope { get; set; }

            public float BaseHeight { get; set; }

            public WeaponArts Arts { get; }

            public int Launched { get; private set; }

            public int ShotCount => _shots.Count;

            public IReadOnlyList<WeaponTarget> Targets => _targets;

            public WeaponTarget Add(float x, float z)
            {
                var stats = new EnemyStats { MaxHealth = 100, KnockbackDistance = 0f };
                var brain = new EnemyBrain(stats, new GlideMovement(), new LeapAttack(), new CombatVector(x, z));
                var target = new WeaponTarget(_targets.Count + 1, brain, 0.4f);
                _targets.Add(target);
                return target;
            }

            public int HitsOn(WeaponTarget target) => _hits.TryGetValue(target.Id, out int n) ? n : 0;

            public bool HasZone(WeaponZoneKind kind) => Zone(kind) != null;

            public WeaponZone Zone(WeaponZoneKind kind)
            {
                foreach (WeaponZone zone in Arts.Zones)
                {
                    if (zone.Kind == kind)
                    {
                        return zone;
                    }
                }

                return null;
            }

            public bool AnyShotFlyingWest()
            {
                return _shots.Exists(shot => !shot.IsShard && shot.Direction.X < -0.5f);
            }

            public void Swing(string id, CombatVector origin, CombatVector facing) => Swing(LegacyWeapons.ById(id), origin, facing);

            public void Swing(Weapon weapon, CombatVector origin, CombatVector facing)
            {
                Arts.Swing(weapon, origin, facing.Normalized, weapon.Damage);
            }

            public PlayerProjectile Throw(string id, CombatVector origin, CombatVector facing) => Throw(LegacyWeapons.ById(id), origin, facing);

            public PlayerProjectile Throw(Weapon weapon, CombatVector origin, CombatVector facing)
            {
                var shot = new PlayerProjectile(
                    weapon, origin, facing.Normalized, weapon.Damage, extraPierces: WeaponArts.InnatePierces(weapon));
                _shots.Add(shot);
                return shot;
            }

            public void Run(float seconds)
            {
                for (float t = 0f; t < seconds; t += Step)
                {
                    foreach (WeaponTarget target in _targets)
                    {
                        target.Brain.Status.Tick(Step);
                    }

                    for (int i = _shots.Count - 1; i >= 0; i--)
                    {
                        PlayerProjectile shot = _shots[i];
                        CombatVector from = shot.Position;
                        shot.Tick(Step, Origin);
                        Arts.TrackShot(shot, from, Origin);
                        foreach (WeaponTarget target in _targets)
                        {
                            if (shot.Alive && (target.Brain.Position - shot.Position).Length <= target.Radius + shot.Radius
                                && shot.TryRegisterTargetHit(target.Id))
                            {
                                Arts.ShotHit(shot, target);
                            }
                        }

                        if (!shot.Alive)
                        {
                            Arts.ShotEnded(shot);
                            _shots.Remove(shot);
                        }
                    }

                    Arts.Tick(Step, Origin);
                }
            }

            public bool Strike(Weapon weapon, WeaponTarget target, int damage, CombatVector from, bool melee)
            {
                _hits[target.Id] = HitsOn(target) + 1;
                return target.Brain.TakeDamage(damage, from);
            }

            public bool StrikeOthers(Weapon weapon, CombatVector origin, CombatVector facing, float range, int damage) => false;

            public void Wear(Weapon weapon)
            {
            }

            public void Launch(PlayerProjectile shot)
            {
                Launched++;
                _shots.Add(shot);
            }

            public void HitWall(WeaponTarget target)
            {
            }

            public float HeightAt(CombatVector point)
            {
                float ground = point.X >= WallX && point.X < WallEndX ? WallHeight : point.X >= LedgeX ? -2f : Slope * point.X;
                return BaseHeight + ground;
            }
        }
    }
}
