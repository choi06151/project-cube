using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 초원 주무기 5종(W010~W014)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 수치는 임시값이라 일어나는 일(끌려온다, 모인다, 돈다, 터진다)만 확인한다.
    /// </summary>
    public sealed class WeaponGrassArtsTests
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
            var shot = new PlayerProjectile(weapon, Origin, East, weapon.Damage, extraBounces: WeaponArts.StageBounces(weapon, stage));
            ((IWeaponField)field).Launch(shot);
            field.Arts.Thrown(shot, stage, Origin);
            return shot;
        }

        // ── W010 양치기 지팡이 ──

        [Test]
        public void ShepherdCrook_Evolved_DragsTheLineBehindTheHookedEnemy()
        {
            var field = new FakeField();
            field.Add(2.5f, 0f);
            WeaponTarget behind = field.Add(4f, 0f);

            Swing(field, "W010", WeaponStage.Evolved);

            Assert.That(behind.Brain.Position.X, Is.LessThan(3f));
            Assert.That(behind.Brain.Status.IsStaggered, Is.True);
        }

        [Test]
        public void ShepherdCrook_Awakened_HerdsEnemiesTogether_AndTramplesThem()
        {
            var field = new FakeField();
            WeaponTarget a = field.Add(4f, 2f);
            WeaponTarget b = field.Add(5f, -2f);

            Swing(field, "W010", WeaponStage.Awakened);
            field.Run(0.5f);

            var pen = new CombatVector(3f, 0f);
            Assert.That((a.Brain.Position - pen).Length, Is.LessThan(1.6f));
            Assert.That((b.Brain.Position - pen).Length, Is.LessThan(1.6f));
            Assert.That(field.HitsOn(a), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(b), Is.GreaterThanOrEqualTo(1));
        }

        // ── W011 바람 부메랑 ──

        [Test]
        public void WindBoomerang_Evolved_FliesAsACrossingPair()
        {
            var plain = new FakeField();
            Throw(plain, "W011", WeaponStage.Base);
            var field = new FakeField();
            Throw(field, "W011", WeaponStage.Evolved);

            Assert.That(plain.Launched, Is.EqualTo(1));
            Assert.That(field.Launched, Is.EqualTo(2));
        }

        [Test]
        public void WindBoomerang_Awakened_LeavesAWhirlwindThatPullsEnemiesIn()
        {
            float end = WeaponCatalog.ById("W011").Range;
            var field = new FakeField();
            // 정면 부메랑이 멈춘 자리 너머: 곁 부메랑(±20°)의 회오리는 닿지 않는 곳.
            WeaponTarget target = field.Add(end + 2.2f, 0f);

            Throw(field, "W011", WeaponStage.Awakened);
            field.Run(4f);

            Assert.That((target.Brain.Position - new CombatVector(end, 0f)).Length, Is.LessThan(1.2f));
            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(1));
        }

        // ── W012 수확의 쌍낫 ──

        [Test]
        public void HarvestSickles_FourthSwingSpinsAround()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-1f, 0f);

            Swing(field, "W012", WeaponStage.Base, times: 3);
            Assert.That(field.HitsOn(behind), Is.EqualTo(0));

            Swing(field, "W012", WeaponStage.Base);
            Assert.That(field.HitsOn(behind), Is.EqualTo(1));
        }

        [Test]
        public void HarvestSickles_Evolved_SpinSendsOutAGoldenRing()
        {
            var field = new FakeField();

            Swing(field, "W012", WeaponStage.Evolved, times: 3);
            Assert.That(field.Launched, Is.EqualTo(0));

            Swing(field, "W012", WeaponStage.Evolved);
            Assert.That(field.Launched, Is.GreaterThanOrEqualTo(8));
        }

        [Test]
        public void HarvestSickles_Awakened_EverySwingSpins()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-1f, 0f);

            Swing(field, "W012", WeaponStage.Awakened);

            Assert.That(field.HitsOn(behind), Is.EqualTo(1));
            Assert.That(field.Launched, Is.GreaterThanOrEqualTo(8));
        }

        // ── W013 폭풍의 창 ──

        [Test]
        public void StormSpear_GustBlowsEnemiesAwayWhereItLands()
        {
            var field = new FakeField();
            field.Add(5f, 0f);
            WeaponTarget beside = field.Add(5f, 1.2f);

            Throw(field, "W013", WeaponStage.Base);
            field.Run(1f);

            Assert.That(beside.Brain.Position.Z, Is.GreaterThan(1.8f));
            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void StormSpear_Evolved_WhirlwindHoldsEnemiesAtThePoint()
        {
            float end = WeaponCatalog.ById("W013").Range;
            var field = new FakeField();
            WeaponTarget target = field.Add(end, 2.6f);

            Throw(field, "W013", WeaponStage.Evolved);
            field.Run(4f);

            Assert.That((target.Brain.Position - new CombatVector(end, 0f)).Length, Is.LessThan(1.2f));
        }

        [Test]
        public void StormSpear_Awakened_LightningWhereItLands_AndStormAlongThePath()
        {
            float end = WeaponCatalog.ById("W013").Range;
            var field = new FakeField();
            WeaponTarget near = field.Add(end, 1.2f);

            Throw(field, "W013", WeaponStage.Awakened);
            field.Run(1.5f);

            Assert.That(field.HitsOn(near), Is.GreaterThanOrEqualTo(2), "돌풍 + 벼락");
            Assert.That(field.HasZone(WeaponZoneKind.Blizzard), Is.True, "지나간 길에 폭풍이 남는다");
        }

        // ── W014 태양의 대검 ──

        [Test]
        public void SunGreatsword_SendsASunWave_AndTheThirdBringsAPillarOfLight()
        {
            var field = new FakeField();
            WeaponTarget aside = field.Add(3.6f, 1.6f);

            Swing(field, "W014", WeaponStage.Base);
            Assert.That(field.Launched, Is.EqualTo(1), "햇살 파동");

            Swing(field, "W014", WeaponStage.Base);
            field.Run(0.5f);
            Assert.That(field.HitsOn(aside), Is.EqualTo(0));

            Swing(field, "W014", WeaponStage.Base);
            field.Run(0.5f);
            Assert.That(field.HitsOn(aside), Is.EqualTo(1), "세 번째 빛기둥");
        }

        [Test]
        public void SunGreatsword_FollowUp_SendsTheWave_AndThePillarOnlyWhenAsked()
        {
            Weapon weapon = WeaponCatalog.ById("W014");
            var field = new FakeField();
            WeaponTarget aside = field.Add(3.6f, 1.6f);
            var struck = new System.Collections.Generic.List<WeaponTarget>();

            field.Arts.SunGreatswordFollowUp(weapon, WeaponStage.Base, Origin, East, weapon.Damage, struck, pillar: false);
            field.Run(0.5f);
            Assert.That(field.Launched, Is.EqualTo(1), "햇살 파동");
            Assert.That(field.HitsOn(aside), Is.EqualTo(0));

            field.Arts.SunGreatswordFollowUp(weapon, WeaponStage.Base, Origin, East, weapon.Damage, struck, pillar: true);
            field.Run(0.5f);
            Assert.That(field.HitsOn(aside), Is.EqualTo(1), "빛기둥");
        }

        [Test]
        public void SunGreatsword_Evolved_WaveHitsWithFullDamage()
        {
            int damage = WeaponCatalog.ById("W014").Damage;
            var plain = new FakeField();
            WeaponTarget plainFar = plain.Add(5f, 0f);
            Swing(plain, "W014", WeaponStage.Base);
            plain.Run(1f);

            var field = new FakeField();
            WeaponTarget far = field.Add(5f, 0f);
            Swing(field, "W014", WeaponStage.Evolved);
            field.Run(1f);

            Assert.That(plainFar.Brain.Health.Current, Is.EqualTo(100 - 1));
            Assert.That(far.Brain.Health.Current, Is.EqualTo(100 - damage));
        }

        [Test]
        public void SunGreatsword_Awakened_SunBeamsDownOnEverySlash()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(5f, 3f);

            Swing(field, "W014", WeaponStage.Awakened, times: 3);
            field.Run(0.5f);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(3));
        }
    }
}
