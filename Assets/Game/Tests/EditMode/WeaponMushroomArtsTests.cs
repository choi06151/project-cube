using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Player;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 버섯 숲 주무기 5종(W050~W054)의 도감 공격과 진화·각성 공격, 그리고 그 바탕인 환각·활강·내리꽂기
    /// (docs/design/주무기-도감-개편.md). 수치는 임시값이라 일어나는 일만 확인한다.
    /// </summary>
    public sealed class WeaponMushroomArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);

        private static void Swing(FakeField field, string id, WeaponStage stage, int times = 1)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            for (int i = 0; i < times; i++)
            {
                field.Arts.Swing(weapon, Origin, East, weapon.Damage, stage);
            }
        }

        private static PlayerProjectile Throw(FakeField field, string id, WeaponStage stage)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            var shot = new PlayerProjectile(
                weapon, Origin, East, weapon.Damage, extraBounces: WeaponArts.StageBounces(weapon, stage),
                extraPierces: WeaponArts.InnatePierces(weapon) + WeaponArts.StagePierces(weapon, stage));
            ((IWeaponField)field).Launch(shot);
            field.Arts.Thrown(shot, stage, Origin);
            return shot;
        }

        private static WeaponTarget Weak(FakeField field, float x, float z, int health)
        {
            WeaponTarget target = field.Add(x, z);
            target.Brain.TakeDamage(100 - health);
            return target;
        }

        private static int ZonesOf(FakeField field, WeaponZoneKind kind)
        {
            int count = 0;
            foreach (WeaponZone zone in field.Arts.Zones)
            {
                if (zone.Kind == kind)
                {
                    count++;
                }
            }

            return count;
        }

        // ── 환각 ──

        [Test]
        public void Hallucination_WearsOff()
        {
            var status = new EnemyStatus();

            status.ApplyHallucination(2f);
            Assert.That(status.IsHallucinating, Is.True);
            status.Tick(2.1f);

            Assert.That(status.IsHallucinating, Is.False);
        }

        [Test]
        public void Infighting_AHallucinatingEnemyGoesForTheNearestOtherEnemy()
        {
            var others = new List<(int, CombatVector)> { (1, new CombatVector(5f, 0f)), (2, new CombatVector(0f, 2f)), (3, new CombatVector(0.1f, 0f)) };

            CombatVector? target = EnemyInfighting.TargetFor(3, new CombatVector(0f, 0f), others, 8f);

            Assert.That(target.HasValue, Is.True);
            Assert.That(target.Value.Z, Is.EqualTo(2f), "자기 자신은 노리지 않는다");
            Assert.That(EnemyInfighting.TargetFor(3, new CombatVector(0f, 0f), new List<(int, CombatVector)> { (1, new CombatVector(20f, 0f)) }, 8f), Is.Null);
        }

        // ── W050 버섯 곤봉 ──

        [Test]
        public void MushroomClub_Evolved_LeavesASporeCloudThatSlowsWhoeverWalksIn()
        {
            var baseField = new FakeField();
            Swing(baseField, "W050", WeaponStage.Base);

            var field = new FakeField();
            Swing(field, "W050", WeaponStage.Evolved);
            WeaponTarget walker = field.Add(1f, 0f);
            field.Run(0.2f);

            Assert.That(ZonesOf(baseField, WeaponZoneKind.SporeCloud), Is.EqualTo(0));
            Assert.That(ZonesOf(field, WeaponZoneKind.SporeCloud), Is.EqualTo(1));
            Assert.That(walker.Brain.Status.IsSlowed, Is.True);
            Assert.That(walker.Brain.Status.IsPoisoned, Is.False);
            field.Run(8f);
            Assert.That(ZonesOf(field, WeaponZoneKind.SporeCloud), Is.EqualTo(0), "진화 구름은 사라진다");
        }

        [Test]
        public void MushroomClub_Awakened_TheCloudNeverFades_Spreads_AndPoisons()
        {
            var field = new FakeField();
            Swing(field, "W050", WeaponStage.Awakened);
            float first = field.Zone(WeaponZoneKind.SporeCloud).Radius;
            WeaponTarget walker = field.Add(1f, 0f);
            field.Run(12f);

            WeaponZone cloud = field.Zone(WeaponZoneKind.SporeCloud);
            Assert.That(cloud, Is.Not.Null);
            Assert.That(cloud.Radius, Is.GreaterThan(first));
            Assert.That(walker.Brain.Status.IsSlowed, Is.True);
            Assert.That(walker.Brain.Status.IsPoisoned, Is.True);
        }

        // ── W051 독침 바람총 ──

        [Test]
        public void Blowgun_EveryDartStacksPoison()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(4f, 0f);

            Throw(field, "W051", WeaponStage.Base);
            field.Run(0.5f);
            Throw(field, "W051", WeaponStage.Base);
            field.Run(0.5f);

            Assert.That(target.Brain.Status.PoisonStacks, Is.EqualTo(2));
        }

        [Test]
        public void Blowgun_Evolved_ThreeDartsAtOnce()
        {
            var field = new FakeField();
            WeaponTarget left = field.Add(5f, 0.7f);
            WeaponTarget right = field.Add(5f, -0.7f);

            Throw(field, "W051", WeaponStage.Evolved);
            field.Run(0.6f);

            Assert.That(field.Launched, Is.EqualTo(3));
            Assert.That(left.Brain.Status.IsPoisoned, Is.True);
            Assert.That(right.Brain.Status.IsPoisoned, Is.True);
        }

        [Test]
        public void Blowgun_Awakened_APoisonedEnemyBurstsIntoDarts_AndThoseKillsBurstToo()
        {
            var field = new FakeField();
            WeaponTarget first = Weak(field, 3f, 0f, 4);
            WeaponTarget second = Weak(field, 3f, 2.5f, 1);
            WeaponTarget third = field.Add(3f, 5f);

            Throw(field, "W051", WeaponStage.Awakened);
            field.Run(0.4f);
            Assert.That(first.Brain.Health.IsDead, Is.False);
            Throw(field, "W051", WeaponStage.Awakened);
            field.Run(1.5f);

            Assert.That(first.Brain.Health.IsDead, Is.True);
            Assert.That(field.Launched, Is.LessThan(40), "터진 적은 자기 독침에 다시 맞지 않는다");
            Assert.That(second.Brain.Health.IsDead, Is.True, "튀어 나간 독침에 맞아 죽는다");
            Assert.That(third.Brain.Status.IsPoisoned, Is.True, "그 적도 똑같이 터진다");
        }

        // ── W052 우산버섯 창 ──

        [Test]
        public void UmbrellaSpear_GlidesWhileFalling_AndPlungesWhenAttackingInTheAir()
        {
            Assert.That(WeaponArts.Glides(WeaponCatalog.ById("W052")), Is.True);
            Assert.That(WeaponArts.Glides(WeaponCatalog.ById("W054")), Is.False);

            var air = new AirbornePhysics();
            air.Reset(0f);
            air.Tick(0.016f, false, false, false, 6f);
            air.Gliding = true;
            for (int i = 0; i < 60; i++)
            {
                air.Tick(0.016f, false, false, false, 6f);
            }

            Assert.That(air.VerticalSpeed, Is.GreaterThanOrEqualTo(-AirbornePhysics.GlideFallSpeed - 0.001f));
            air.Plunge();
            air.Tick(0.016f, false, false, false, 5f);
            Assert.That(air.VerticalSpeed, Is.LessThan(-AirbornePhysics.GlideFallSpeed * 4f), "펴 둔 갓을 접고 내리꽂는다");
        }

        [Test]
        public void UmbrellaSpear_PlungeLanding_ShakesTheGroundAround()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(1.5f, 0f);
            WeaponTarget far = field.Add(2.8f, 0f);

            float bounce = field.Arts.PlungeLanded(WeaponCatalog.ById("W052"), WeaponStage.Base, Origin, 3f, 2);

            Assert.That(field.HitsOn(near), Is.EqualTo(1));
            Assert.That(field.HitsOn(far), Is.EqualTo(0));
            Assert.That(bounce, Is.EqualTo(0f));
        }

        [Test]
        public void UmbrellaSpear_Evolved_BouncesBackUp_WithADoubleShockwave()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(2.8f, 0f);

            float bounce = field.Arts.PlungeLanded(WeaponCatalog.ById("W052"), WeaponStage.Evolved, Origin, 3f, 2);

            Assert.That(field.HitsOn(far), Is.EqualTo(1));
            Assert.That(bounce, Is.GreaterThan(0f));
        }

        [Test]
        public void UmbrellaSpear_Awakened_EachFallBouncesHigher_AndBlastsBiggerTheHigherItFell()
        {
            Weapon spear = WeaponCatalog.ById("W052");
            var low = new FakeField();
            WeaponTarget lowFar = low.Add(4.5f, 0f);
            low.Arts.PlungeLanded(spear, WeaponStage.Awakened, Origin, 1f, 2);

            var field = new FakeField();
            WeaponTarget far = field.Add(4.5f, 0f);
            float first = field.Arts.PlungeLanded(spear, WeaponStage.Awakened, Origin, 6f, 2);
            float second = field.Arts.PlungeLanded(spear, WeaponStage.Awakened, Origin, first, 2);

            Assert.That(low.HitsOn(lowFar), Is.EqualTo(0));
            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
            Assert.That(first, Is.GreaterThan(0f));
            Assert.That(second, Is.GreaterThan(first));
            float last = second;
            for (int i = 0; i < 5 && last > 0f; i++)
            {
                last = field.Arts.PlungeLanded(spear, WeaponStage.Awakened, Origin, last, 2);
            }

            Assert.That(last, Is.EqualTo(0f), "연달아 떨어지기는 끝이 있다");
        }

        // ── W053 환각 피리 ──

        [Test]
        public void HallucinationFlute_ASoundFanMakesEnemiesHallucinate()
        {
            var field = new FakeField();
            WeaponTarget ahead = field.Add(3f, 0f);
            WeaponTarget aside = field.Add(3f, 1.2f);
            WeaponTarget behind = field.Add(-3f, 0f);

            PlayerProjectile shot = Throw(field, "W053", WeaponStage.Base);

            Assert.That(shot.Alive, Is.False, "탄이 아니라 퍼지는 음파다");
            Assert.That(ahead.Brain.Status.IsHallucinating, Is.True);
            Assert.That(aside.Brain.Status.IsHallucinating, Is.True);
            Assert.That(behind.Brain.Status.IsHallucinating, Is.False);
            Assert.That(field.HitsOn(ahead), Is.EqualTo(1));
        }

        [Test]
        public void HallucinationFlute_Evolved_LastsLonger_AndThoseWhoDieDreamingBurst()
        {
            var baseField = new FakeField();
            WeaponTarget baseAhead = baseField.Add(3f, 0f);
            Throw(baseField, "W053", WeaponStage.Base);

            var field = new FakeField();
            WeaponTarget dreamer = Weak(field, 3f, 0f, 5);
            WeaponTarget beside = field.Add(4.2f, 0f);
            Throw(field, "W053", WeaponStage.Evolved);
            Assert.That(
                dreamer.Brain.Status.HallucinationRemaining, Is.GreaterThan(baseAhead.Brain.Status.HallucinationRemaining));
            int hitsBefore = field.HitsOn(beside);
            dreamer.Brain.TakeDamage(10);
            field.Run(0.3f);

            Assert.That(field.HitsOn(beside), Is.GreaterThan(hitsBefore));
        }

        [Test]
        public void HallucinationFlute_Awakened_TheWholeScreenFights_AndTheFallenRiseAsMushroomSoldiers()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-6f, 0f);
            WeaponTarget dreamer = field.Add(3f, 0f);

            Throw(field, "W053", WeaponStage.Awakened);
            Assert.That(behind.Brain.Status.IsHallucinating, Is.True);
            dreamer.Brain.TakeDamage(200);
            field.Run(0.2f);

            Assert.That(ZonesOf(field, WeaponZoneKind.SandSoldier), Is.EqualTo(1));
        }

        [Test]
        public void HallucinationFlute_Awakened_EnemiesKilledByTheSoundItselfRiseToo()
        {
            var field = new FakeField();
            Weak(field, 3f, 0f, 1);

            Throw(field, "W053", WeaponStage.Awakened);
            field.Run(0.2f);

            Assert.That(ZonesOf(field, WeaponZoneKind.SandSoldier), Is.EqualTo(1));
        }

        // ── W054 대균류의 낫 ──

        [Test]
        public void FungalScythe_CutsWide_AndStacksTwoPoison()
        {
            var field = new FakeField();
            WeaponTarget wide = field.Add(1.2f, 1.2f);

            Swing(field, "W054", WeaponStage.Base);

            Assert.That(field.HitsOn(wide), Is.EqualTo(1));
            Assert.That(wide.Brain.Status.PoisonStacks, Is.EqualTo(2));
        }

        [Test]
        public void FungalScythe_AMushroomGrowsWhereAnEnemyFell_AndBurstsSpreadingPoison()
        {
            var field = new FakeField();
            Weak(field, 2f, 0f, 1);
            WeaponTarget beside = field.Add(3.6f, 0f);

            Swing(field, "W054", WeaponStage.Base);
            field.Run(0.1f);
            Assert.That(ZonesOf(field, WeaponZoneKind.Mushroom), Is.EqualTo(1));
            Assert.That(beside.Brain.Status.IsPoisoned, Is.False);
            field.Run(2f);

            Assert.That(beside.Brain.Status.IsPoisoned, Is.True);
            Assert.That(ZonesOf(field, WeaponZoneKind.Mushroom), Is.EqualTo(0));
        }

        [Test]
        public void FungalScythe_Evolved_ThreeStacks_AndTheMushroomBurstsAtOnce()
        {
            var field = new FakeField();
            WeaponTarget wide = field.Add(1.2f, 1.2f);
            Weak(field, 2f, -1f, 1);
            WeaponTarget beside = field.Add(3.6f, -1f);

            Swing(field, "W054", WeaponStage.Evolved);
            field.Run(0.1f);

            Assert.That(wide.Brain.Status.PoisonStacks, Is.EqualTo(3));
            Assert.That(beside.Brain.Status.IsPoisoned, Is.True);
        }

        [Test]
        public void FungalScythe_Awakened_EveryCutBurstsMushroomsOnEveryPoisonedEnemy_AndHealsMe()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(8f, 0f);
            far.Brain.Status.ApplyPoison();
            WeaponTarget clean = field.Add(-8f, 0f);

            Swing(field, "W054", WeaponStage.Awakened);
            field.Run(0.3f);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(clean), Is.EqualTo(0));
            Assert.That(field.Arts.TakeHeal(), Is.GreaterThan(0));
            Assert.That(field.Arts.TakeHeal(), Is.EqualTo(0), "한 번만 꺼낸다");
        }
    }
}
