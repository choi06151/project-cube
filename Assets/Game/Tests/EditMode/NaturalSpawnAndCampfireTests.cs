using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// PRD "낮과 밤, 적 등장과 모닥불"(2026-12-14 확정).
    /// 일반 적은 어두운 후보 위치에서 반복해서 새로 등장한다. 켜진 모닥불 구역 안에서는 생성되지 않고 밖의 적은 들어오지 못한다.
    /// 구역에 연속으로 머물면 점화되고, 그때 안에 있던 적은 구역 밖(화면 밖)으로 달아난다. 켜진 불에서 쉬면 다음 날 아침이 된다.
    /// 거리·간격·상한·체류 시간·구역 크기는 미정(PROVISIONAL).
    /// </summary>
    public sealed class NaturalSpawnAndCampfireTests
    {
        private const float Day = 1f;
        private const float Night = DayClock.NightDaylight;

        private static NaturalSpawner Spawner() => new(intervalSeconds: 2f, minDistance: 10f, maxDistance: 30f, cap: 3);

        private static SpawnCandidate At(PlaceCover cover, float distance = 20f, bool safeZone = false) => new(cover, distance, safeZone);

        [Test]
        public void Day_BrightGround_NeverSpawns()
        {
            Assert.AreEqual(SpawnVerdict.TooBright, Spawner().Judge(At(PlaceCover.OpenGround), Day, liveCount: 0));
        }

        [Test]
        public void Day_DenseForestAndCave_CanSpawn()
        {
            Assert.AreEqual(SpawnVerdict.Allowed, Spawner().Judge(At(PlaceCover.DenseCanopy), Day, 0));
            Assert.AreEqual(SpawnVerdict.Allowed, Spawner().Judge(At(PlaceCover.Cave), Day, 0));
        }

        [Test]
        public void Night_DarkGround_CanSpawn()
        {
            Assert.AreEqual(SpawnVerdict.Allowed, Spawner().Judge(At(PlaceCover.OpenGround), Night, 0));
        }

        [Test]
        public void DistanceCapAndSafeZone_BlockSpawn()
        {
            NaturalSpawner s = Spawner();
            Assert.AreEqual(SpawnVerdict.TooClose, s.Judge(At(PlaceCover.Cave, distance: 5f), Night, 0));
            Assert.AreEqual(SpawnVerdict.TooFar, s.Judge(At(PlaceCover.Cave, distance: 40f), Night, 0));
            Assert.AreEqual(SpawnVerdict.AtCap, s.Judge(At(PlaceCover.Cave), Night, 3));
            Assert.AreEqual(SpawnVerdict.SafeZone, s.Judge(At(PlaceCover.Cave, safeZone: true), Night, 0));
        }

        [Test]
        public void Attempts_RepeatEveryInterval()
        {
            NaturalSpawner s = Spawner();
            int attempts = 0;
            for (int i = 0; i < 600; i++)
            {
                attempts += s.Tick(1f / 60f) ? 1 : 0;
            }

            Assert.AreEqual(5, attempts, "10초 동안 2초마다");
        }

        [Test]
        public void Campfire_IgnitesOnlyAfterContinuousStay()
        {
            var fire = new Campfire(new CombatVector(0f, 0f), radius: 4f, igniteSeconds: 3f);
            Assert.IsFalse(fire.Tick(2f, playerInside: true));
            Assert.IsFalse(fire.Tick(0.5f, playerInside: false), "벗어나면 처음부터");
            Assert.IsFalse(fire.Tick(2f, playerInside: true));
            Assert.IsFalse(fire.IsLit);
            Assert.IsTrue(fire.Tick(1.5f, playerInside: true), "점화 순간 한 번");
            Assert.IsTrue(fire.IsLit);
            Assert.IsFalse(fire.Tick(5f, playerInside: true), "이미 켜짐");
        }

        [Test]
        public void LitCampfire_BlocksSpawnInside_AndKeepsOutsideEnemiesOut()
        {
            var fire = new Campfire(new CombatVector(10f, 0f), 4f, 1f);
            var inside = new CombatVector(11f, 1f);
            Assert.IsFalse(fire.BlocksSpawnAt(inside), "꺼진 불은 막지 않는다");
            Assert.AreEqual(inside.X, fire.KeepOut(inside).X);

            fire.Tick(1f, true);
            Assert.IsTrue(fire.BlocksSpawnAt(inside));
            Assert.IsFalse(fire.BlocksSpawnAt(new CombatVector(20f, 0f)));
            CombatVector pushed = fire.KeepOut(inside);
            Assert.GreaterOrEqual((pushed - fire.Center).Length, fire.Radius - 1e-4f);
            var outside = new CombatVector(20f, 3f);
            Assert.AreEqual(outside.X, fire.KeepOut(outside).X);
            Assert.AreEqual(outside.Z, fire.KeepOut(outside).Z);
        }

        [Test]
        public void Ignition_FleeTarget_IsOutsideZoneAndBeyondScreen()
        {
            var fire = new Campfire(new CombatVector(0f, 0f), 4f, 1f);
            CombatVector target = fire.FleeTarget(new CombatVector(1f, 0f), screenRadius: 15f);
            Assert.Greater(target.X, 4f + 15f - 1e-3f);
            Assert.AreEqual(0f, target.Z, 1e-4f);

            CombatVector fromCenter = fire.FleeTarget(fire.Center, 15f);
            Assert.GreaterOrEqual((fromCenter - fire.Center).Length, 19f - 1e-3f, "정중앙이어도 어느 방향으로든 달아난다");
        }

        [Test]
        public void Rest_OnlyAtLitFire_SkipsToNextMorning()
        {
            var clock = new DayClock(100f);
            clock.Advance(75f);
            var fire = new Campfire(new CombatVector(0f, 0f), 4f, 1f);
            Assert.IsFalse(fire.TryRest(clock, playerInside: true), "꺼진 불은 쉴 수 없다");
            Assert.AreEqual(DayPeriod.Night, clock.Period);

            fire.Tick(1f, true);
            Assert.AreEqual(DayPeriod.Night, clock.Period, "점화만으로는 아침이 되지 않는다");
            Assert.IsFalse(fire.TryRest(clock, playerInside: false));
            Assert.IsTrue(fire.TryRest(clock, playerInside: true));
            Assert.AreEqual(2, clock.Day);
            Assert.AreEqual(DayPeriod.Day, clock.Period);
        }
    }
}
