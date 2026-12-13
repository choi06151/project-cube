using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 빙판 주무기 5종(W025~W029)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 수치는 임시값이라 일어나는 일(끌려온다, 튄다, 미끄러진다, 쫓아간다, 언다)만 확인한다.
    /// </summary>
    public sealed class WeaponIceArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);

        private static void Swing(FakeField field, string id, WeaponStage stage)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            field.Arts.Swing(weapon, Origin, East, weapon.Damage, stage);
        }

        private static PlayerProjectile Throw(FakeField field, string id, WeaponStage stage, CombatVector direction = default)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            CombatVector toward = direction.Length > 0f ? direction.Normalized : East;
            var shot = new PlayerProjectile(
                weapon, Origin, toward, weapon.Damage,
                extraBounces: WeaponArts.StageBounces(weapon, stage),
                extraPierces: WeaponArts.InnatePierces(weapon) + WeaponArts.StagePierces(weapon, stage));
            ((IWeaponField)field).Launch(shot);
            field.Arts.Thrown(shot, stage, Origin);
            return shot;
        }

        // ── W025 낚시 작살 ──

        [Test]
        public void Harpoon_Evolved_SkewersTheWholeLine_AndDragsThemIn()
        {
            var plain = new FakeField();
            plain.Add(3f, 0f);
            WeaponTarget plainLast = plain.Add(6.5f, 0f);
            Throw(plain, "W025", WeaponStage.Base);
            plain.Run(2f);

            var field = new FakeField();
            field.Add(3f, 0f);
            WeaponTarget last = field.Add(6.5f, 0f);
            Throw(field, "W025", WeaponStage.Evolved);
            field.Run(2f);

            Assert.That(plainLast.Brain.Position.X, Is.EqualTo(6.5f).Within(0.01f));
            Assert.That(last.Brain.Position.X, Is.LessThan(3f));
        }

        [Test]
        public void Harpoon_Awakened_SwingsTheCatchOverhead_AndSlamsIt()
        {
            var field = new FakeField();
            WeaponTarget caught = field.Add(3f, 0f);

            Throw(field, "W025", WeaponStage.Awakened);
            field.Run(2.5f);

            Assert.That(field.HitsOn(caught), Is.GreaterThanOrEqualTo(2));
        }

        // ── W026 얼음 고리 ──

        [Test]
        public void IceRing_BouncesOffWalls_ThenComesHome()
        {
            var field = new FakeField { WallX = 4f };

            PlayerProjectile ring = Throw(field, "W026", WeaponStage.Base);
            field.Run(3f);

            Assert.That(ring.BouncesUsed, Is.GreaterThanOrEqualTo(1));
            Assert.That(ring.ReturnedToOwner, Is.True);
        }

        [Test]
        public void IceRing_Evolved_FliesAsAPair_AndHitsHarderAfterABounce()
        {
            var diagonal = new CombatVector(1f, 1f);
            var plain = new FakeField { WallX = 3f };
            WeaponTarget plainTarget = plain.Add(2f, 4f);
            Throw(plain, "W026", WeaponStage.Base, diagonal);
            plain.Run(1.5f);

            var field = new FakeField { WallX = 3f };
            WeaponTarget target = field.Add(2f, 4f);
            Throw(field, "W026", WeaponStage.Evolved, diagonal);
            field.Run(1.5f);

            Assert.That(field.Launched, Is.EqualTo(2));
            Assert.That(plain.HitsOn(plainTarget), Is.EqualTo(1), "튀고 나서 맞힌다");
            Assert.That(target.Brain.Health.Current, Is.LessThan(plainTarget.Brain.Health.Current));
        }

        [Test]
        public void IceRing_Awakened_SplitsOnTheBounce_AndLeavesALightTrail()
        {
            var field = new FakeField { WallX = 4f };
            WeaponTarget nearPath = field.Add(2f, 1f);

            Throw(field, "W026", WeaponStage.Awakened);
            field.Run(0.6f);

            Assert.That(field.Launched, Is.GreaterThanOrEqualTo(3), "본체 + 곁 고리 + 튈 때 갈라진 고리");
            Assert.That(field.HitsOn(nearPath), Is.GreaterThanOrEqualTo(1), "지나간 길의 빛 꼬리");
        }

        // ── W027 빙상검 ──

        [Test]
        public void SkateBlade_SlidesForward_CuttingEveryoneOnThePath()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(1f, 0f);
            WeaponTarget far = field.Add(3.6f, 0.3f);

            Swing(field, "W027", WeaponStage.Base);

            Assert.That(WeaponArts.SlideDistance(WeaponCatalog.ById("W027"), WeaponStage.Base), Is.GreaterThan(0f));
            Assert.That(field.HitsOn(near), Is.EqualTo(1));
            Assert.That(field.HitsOn(far), Is.EqualTo(1));
        }

        [Test]
        public void SkateBlade_Evolved_ThePathFreezesOver()
        {
            var field = new FakeField();

            Swing(field, "W027", WeaponStage.Evolved);
            WeaponTarget walker = field.Add(2f, 0f);
            field.Run(0.3f);

            Assert.That(field.HasZone(WeaponZoneKind.IceTrail), Is.True);
            Assert.That(walker.Brain.Status.IsSlowed, Is.True);
        }

        [Test]
        public void SkateBlade_Awakened_OneFlashAcrossTheScreen_ThenEveryCutLandsAtOnce()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(8f, 0f);

            Swing(field, "W027", WeaponStage.Awakened);
            Assert.That(field.HitsOn(far), Is.EqualTo(0));

            field.Run(0.8f);
            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
        }

        // ── W028 거울 방패 ──

        [Test]
        public void MirrorShield_ReflectedShotsAreMuchStronger()
        {
            Weapon shield = WeaponCatalog.ById("W028");

            Assert.That(WeaponArts.ReflectedDamageScale(shield, WeaponStage.Base), Is.GreaterThanOrEqualTo(2));
            Assert.That(WeaponArts.ReflectedDamageScale(WeaponCatalog.ById("W004"), WeaponStage.Base), Is.EqualTo(1));
        }

        [Test]
        public void MirrorShield_Evolved_FiresALightShotEverySwing()
        {
            var plain = new FakeField();
            Swing(plain, "W028", WeaponStage.Base);

            var field = new FakeField();
            Swing(field, "W028", WeaponStage.Evolved);

            Assert.That(plain.Launched, Is.EqualTo(0));
            Assert.That(field.Launched, Is.EqualTo(1));
        }

        [Test]
        public void MirrorShield_Evolved_ReflectedShotsChaseEnemies()
        {
            int Hits(WeaponStage stage)
            {
                var field = new FakeField();
                WeaponTarget aside = field.Add(5f, 2.5f);
                var reflected = new PlayerProjectile(WeaponCatalog.ById("W028"), Origin, East, 2, isShard: true, overrideRange: 9f, overrideSpeed: 12f);
                reflected.SetStage(stage, false);
                ((IWeaponField)field).Launch(reflected);
                field.Run(1.5f);
                return field.HitsOn(aside);
            }

            Assert.That(Hits(WeaponStage.Base), Is.EqualTo(0));
            Assert.That(Hits(WeaponStage.Evolved), Is.EqualTo(1));
        }

        [Test]
        public void MirrorShield_Awakened_SixMirrorsCopyTheBlow_AndGuardAllAround()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-2.5f, 0f);

            Swing(field, "W028", WeaponStage.Awakened);

            Assert.That(field.HitsOn(behind), Is.GreaterThanOrEqualTo(1));
            Assert.That(WeaponArts.MirrorGuardRadius(WeaponCatalog.ById("W028"), WeaponStage.Awakened), Is.GreaterThan(0f));
            Assert.That(WeaponArts.MirrorGuardRadius(WeaponCatalog.ById("W028"), WeaponStage.Evolved), Is.EqualTo(0f));
        }

        // ── W029 빙룡창 ──

        [Test]
        public void IceDragonSpear_BreathFreezesEveryoneItPierces()
        {
            var field = new FakeField();
            WeaponTarget a = field.Add(3f, 0f);
            WeaponTarget b = field.Add(5f, 0f);

            Throw(field, "W029", WeaponStage.Base);
            field.Run(0.6f);

            Assert.That(a.Brain.Status.IsFrozen, Is.True);
            Assert.That(b.Brain.Status.IsFrozen, Is.True);
        }

        [Test]
        public void IceDragonSpear_Evolved_TwoMoreBreaths_AndFrozenEnemiesShatter()
        {
            int damage = WeaponCatalog.ById("W029").Damage;
            var field = new FakeField();
            WeaponTarget frozen = field.Add(3f, 0f);
            frozen.Brain.Status.ApplyFreeze(5f);

            Throw(field, "W029", WeaponStage.Evolved);
            field.Run(1f);

            Assert.That(field.Launched, Is.EqualTo(3));
            Assert.That(frozen.Brain.Health.Current, Is.LessThanOrEqualTo(100 - (damage * 3)));
        }

        [Test]
        public void IceDragonSpear_Awakened_TheDragonCoilsTheScreen_AndDamageTakenWhileFrozenLandsAgain()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(-5f, 3f);

            Throw(field, "W029", WeaponStage.Awakened);
            field.Run(0.3f);
            Assert.That(far.Brain.Status.IsFrozen, Is.True);

            far.Brain.TakeDamage(5, Origin);
            int afterHit = far.Brain.Health.Current;
            field.Run(3.5f);

            Assert.That(far.Brain.Status.IsFrozen, Is.False);
            Assert.That(far.Brain.Health.Current, Is.LessThanOrEqualTo(afterHit - 5));
        }
    }
}
