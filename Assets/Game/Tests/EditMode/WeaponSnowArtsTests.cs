using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 설원 주무기 5종(W020~W024)의 도감 공격과 진화·각성 공격, 그리고 그 바탕인 동결 상태
    /// (docs/design/주무기-도감-개편.md, 동결은 docs/design/효과-연계-용어집.md). 수치는 임시값이라 일어나는 일만 확인한다.
    /// </summary>
    public sealed class WeaponSnowArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);

        private static void Swing(FakeField field, string id, WeaponStage stage, int times = 1, float charge = 0f)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            for (int i = 0; i < times; i++)
            {
                field.Arts.Swing(weapon, Origin, East, weapon.Damage, stage, charge);
            }
        }

        private static PlayerProjectile Throw(FakeField field, string id, WeaponStage stage)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            var shot = new PlayerProjectile(
                weapon, Origin, East, weapon.Damage,
                extraPierces: WeaponArts.InnatePierces(weapon) + WeaponArts.StagePierces(weapon, stage));
            ((IWeaponField)field).Launch(shot);
            field.Arts.Thrown(shot, stage, Origin);
            return shot;
        }

        // ── 동결 ──

        [Test]
        public void Freeze_HoldsTheEnemy_CountsAsRooted_ButNotAsStagger()
        {
            var status = new EnemyStatus();

            status.ApplyFreeze(1f);

            Assert.That(status.IsFrozen, Is.True);
            Assert.That(status.IsRooted, Is.True);
            Assert.That(status.IsStaggered, Is.False);
            Assert.That(status.SpeedMultiplier, Is.EqualTo(0f));

            status.Tick(1.1f);
            Assert.That(status.IsFrozen, Is.False);
        }

        [Test]
        public void FrozenEnemy_DoesNotMoveTowardThePlayer()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(3f, 0f);
            target.Brain.Status.ApplyFreeze(2f);

            for (int i = 0; i < 30; i++)
            {
                target.Brain.Tick(1f / 60f, Origin);
            }

            Assert.That(target.Brain.Position.X, Is.EqualTo(3f).Within(0.001f));
        }

        // ── W020 얼음 곡괭이 ──

        [Test]
        public void IcePick_HitsSlowedEnemiesHarder()
        {
            var plain = new FakeField();
            WeaponTarget normal = plain.Add(1.2f, 0f);
            Swing(plain, "W020", WeaponStage.Base);

            var field = new FakeField();
            WeaponTarget slowed = field.Add(1.2f, 0f);
            slowed.Brain.Status.ApplySlow(2f);
            Swing(field, "W020", WeaponStage.Base);

            Assert.That(slowed.Brain.Health.Current, Is.LessThan(normal.Brain.Health.Current));
        }

        [Test]
        public void IcePick_Evolved_IciclesRiseWhereItStrikes()
        {
            var field = new FakeField();
            field.Add(1.2f, 0f);
            WeaponTarget neighbour = field.Add(2.4f, 0.6f);

            Swing(field, "W020", WeaponStage.Evolved);
            field.Run(0.5f);

            Assert.That(field.HitsOn(neighbour), Is.GreaterThanOrEqualTo(1));
            Assert.That(neighbour.Brain.Status.IsSlowed, Is.True);
        }

        [Test]
        public void IcePick_Awakened_FreezesOnHit_AndShattersTheFrozenIntoNeighbours()
        {
            int damage = WeaponCatalog.ById("W020").Damage;
            var field = new FakeField();
            WeaponTarget target = field.Add(1.2f, 0f);
            WeaponTarget neighbour = field.Add(1.2f, 2f);

            Swing(field, "W020", WeaponStage.Awakened);
            Assert.That(target.Brain.Status.IsFrozen, Is.True);
            Assert.That(neighbour.Brain.Status.IsFrozen, Is.False);

            Swing(field, "W020", WeaponStage.Awakened);

            Assert.That(neighbour.Brain.Status.IsFrozen, Is.True, "깨지며 옆의 적도 언다");
            Assert.That(target.Brain.Health.Current, Is.LessThanOrEqualTo(100 - (damage * 3)), "언 적을 찍으면 크게 깨진다");
        }

        // ── W021 눈덩이 투석구 ──

        [Test]
        public void SnowballSling_BurstsAndSlowsAroundWhereItLands()
        {
            var field = new FakeField();
            field.Add(4f, 0f);
            WeaponTarget beside = field.Add(4.6f, 1f);

            Throw(field, "W021", WeaponStage.Base);
            field.Run(1f);

            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1));
            Assert.That(beside.Brain.Status.IsSlowed, Is.True);
        }

        [Test]
        public void SnowballSling_Evolved_RollsThroughEveryone_AndGrows()
        {
            var field = new FakeField();
            WeaponTarget a = field.Add(3f, 0f);
            WeaponTarget b = field.Add(5f, 0f);
            WeaponTarget c = field.Add(7f, 0f);

            PlayerProjectile ball = Throw(field, "W021", WeaponStage.Evolved);
            float startRadius = ball.Radius;
            field.Run(0.5f);
            Assert.That(ball.Radius, Is.GreaterThan(startRadius));
            field.Run(1f);

            Assert.That(field.HitsOn(a), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(b), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(c), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void SnowballSling_Awakened_ThreeGiantSnowballs_FreezeWhatTheyCatch()
        {
            float end = WeaponCatalog.ById("W021").Range;
            var field = new FakeField();
            WeaponTarget atEnd = field.Add(end, 0f);

            Throw(field, "W021", WeaponStage.Awakened);
            field.Run(1f);

            Assert.That(field.Launched, Is.EqualTo(3));
            Assert.That(atEnd.Brain.Status.IsFrozen, Is.True);
        }

        // ── W022 서리 쌍검 ──

        [Test]
        public void FrostTwinBlades_EveryHitChills_AndTheSixthFreezes()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1f, 0f);

            Swing(field, "W022", WeaponStage.Base, times: 5);
            Assert.That(target.Brain.Status.IsSlowed, Is.True);
            Assert.That(target.Brain.Status.IsFrozen, Is.False);

            Swing(field, "W022", WeaponStage.Base);
            Assert.That(target.Brain.Status.IsFrozen, Is.True);
        }

        [Test]
        public void FrostTwinBlades_Evolved_AnIceFlowerBurstsAtTheEndOfTheFlurry()
        {
            var field = new FakeField();
            WeaponTarget aside = field.Add(2.4f, 1f);

            Swing(field, "W022", WeaponStage.Evolved, times: 5);
            Assert.That(field.HitsOn(aside), Is.EqualTo(0));

            Swing(field, "W022", WeaponStage.Evolved);
            Assert.That(field.HitsOn(aside), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void FrostTwinBlades_Awakened_DartsBetweenEnemies_ThenTheyAllShatter()
        {
            var field = new FakeField();
            WeaponTarget a = field.Add(3f, 2f);
            WeaponTarget b = field.Add(4f, -2f);
            WeaponTarget c = field.Add(-3f, 1f);

            Swing(field, "W022", WeaponStage.Awakened);
            field.Run(1.5f);

            Assert.That(field.HitsOn(a), Is.GreaterThanOrEqualTo(2));
            Assert.That(field.HitsOn(b), Is.GreaterThanOrEqualTo(2));
            Assert.That(field.HitsOn(c), Is.GreaterThanOrEqualTo(2));
        }

        // ── W023 설인의 대망치 ──

        [Test]
        public void YetiMaul_Evolved_TheShockwaveRollsThreeTimes()
        {
            // 벽에 붙은 적은 밀려나지 않아 충격파를 모두 맞는다.
            var plain = new FakeField { WallX = 3.2f };
            WeaponTarget plainTarget = plain.Add(2.6f, 0f);
            Swing(plain, "W023", WeaponStage.Base);
            plain.Run(1.5f);

            var field = new FakeField { WallX = 3.2f };
            WeaponTarget target = field.Add(2.6f, 0f);
            Swing(field, "W023", WeaponStage.Evolved);
            field.Run(1.5f);

            Assert.That(plain.HitsOn(plainTarget), Is.EqualTo(1));
            Assert.That(field.HitsOn(target), Is.EqualTo(3));
        }

        [Test]
        public void YetiMaul_Awakened_IcePillarsRiseAcrossTheScreen()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-6f, 3f);

            Swing(field, "W023", WeaponStage.Awakened);
            field.Run(1f);

            Assert.That(field.HitsOn(behind), Is.GreaterThanOrEqualTo(1));
            Assert.That(behind.Brain.Status.IsFrozen, Is.True);
        }

        // ── W024 겨울왕의 깃발창 ──

        [Test]
        public void WinterBanner_TapThrusts_FullChargePlantsTheBanner()
        {
            Assert.That(WeaponArts.Charges(WeaponCatalog.ById("W024")), Is.True);

            var field = new FakeField();
            WeaponTarget target = field.Add(2.5f, 0f);

            Swing(field, "W024", WeaponStage.Base, charge: 0.3f);
            Assert.That(field.HitsOn(target), Is.EqualTo(1));
            Assert.That(field.HasZone(WeaponZoneKind.Blizzard), Is.False);

            Swing(field, "W024", WeaponStage.Base, charge: 1f);
            Assert.That(field.HasZone(WeaponZoneKind.Blizzard), Is.True);
        }

        [Test]
        public void WinterBanner_Evolved_WiderZone_SlowlyFreezesThoseInside()
        {
            var field = new FakeField();
            WeaponTarget inside = field.Add(5.5f, 0f);

            Swing(field, "W024", WeaponStage.Evolved, charge: 1f);
            field.Run(3.5f);

            Assert.That(inside.Brain.Status.IsFrozen, Is.True);
        }

        [Test]
        public void WinterBanner_Awakened_PullingItOutShattersEveryFrozenEnemy()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(-5f, 4f);

            Swing(field, "W024", WeaponStage.Awakened, charge: 1f);
            field.Run(3.5f);
            Assert.That(far.Brain.Status.IsFrozen, Is.True);

            Swing(field, "W024", WeaponStage.Awakened);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
            Assert.That(far.Brain.Status.IsFrozen, Is.False, "깨졌다");
        }
    }
}
