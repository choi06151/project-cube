using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 호수 주무기 5종(W035~W039)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 수치는 임시값이라 일어나는 일(밀림·젖음·끌려옴·방전·꽂힘)만 확인한다.
    /// </summary>
    public sealed class WeaponLakeArtsTests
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
                weapon, Origin, East, weapon.Damage,
                extraPierces: WeaponArts.InnatePierces(weapon) + WeaponArts.StagePierces(weapon, stage));
            ((IWeaponField)field).Launch(shot);
            field.Arts.Thrown(shot, stage, Origin);
            return shot;
        }

        private static float Distance(WeaponTarget target, CombatVector point) => (target.Brain.Position - point).Length;

        // ── W035 뱃사공의 노 ──

        [Test]
        public void Oar_SweepsEnemiesAway_AndSoaksThem()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);

            Swing(field, "W035", WeaponStage.Base);

            Assert.That(field.HitsOn(target), Is.EqualTo(1));
            Assert.That(target.Brain.Position.X, Is.GreaterThan(2.5f));
            Assert.That(target.Brain.Status.IsWet, Is.True);
        }

        [Test]
        public void Oar_Evolved_EverySweepSendsAWaveForward()
        {
            var plain = new FakeField();
            WeaponTarget plainFar = plain.Add(4.5f, 0f);
            Swing(plain, "W035", WeaponStage.Base);
            plain.Run(0.5f);

            var field = new FakeField();
            WeaponTarget far = field.Add(4.5f, 0f);
            Swing(field, "W035", WeaponStage.Evolved);
            field.Run(0.5f);

            Assert.That(plain.HitsOn(plainFar), Is.EqualTo(0));
            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
            Assert.That(far.Brain.Status.IsWet, Is.True);
        }

        [Test]
        public void Oar_Awakened_AWallOfWaterPushesAcrossTheScreen()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(7f, 2.5f);

            Swing(field, "W035", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(1));
            Assert.That(target.Brain.Status.IsWet, Is.True);
            Assert.That(target.Brain.Position.X, Is.GreaterThan(7.5f));
        }

        // ── W036 투망 ──

        [Test]
        public void CastNet_HoldsWhatItCovers()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(4f, 0f);

            Throw(field, "W036", WeaponStage.Base);
            field.Run(0.5f);

            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(1));
            Assert.That(target.Brain.Status.IsRooted, Is.True);
        }

        [Test]
        public void CastNet_Evolved_ThornsKeepHurting_AndTheHaulDragsThemIn()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(4f, 0f);

            Throw(field, "W036", WeaponStage.Evolved);
            field.Run(2.5f);

            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(3));
            Assert.That(target.Brain.Position.X, Is.LessThan(2.5f));
        }

        [Test]
        public void CastNet_Awakened_TheAbyssClosesToAPointAndCrushes()
        {
            var field = new FakeField();
            WeaponTarget a = field.Add(5f, 3f);
            WeaponTarget b = field.Add(3f, -3f);

            Throw(field, "W036", WeaponStage.Awakened);
            field.Run(1f);

            Assert.That(field.HitsOn(a), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(b), Is.GreaterThanOrEqualTo(1));
            Assert.That((a.Brain.Position - b.Brain.Position).Length, Is.LessThan(1.5f));
        }

        // ── W037 산호 삼지창 ──

        [Test]
        public void CoralTrident_StabbingAWetEnemyDischarges()
        {
            var dry = new FakeField();
            dry.Add(1.5f, 0f);
            WeaponTarget dryBystander = dry.Add(2.5f, 1.8f);
            Swing(dry, "W037", WeaponStage.Base);

            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);
            WeaponTarget bystander = field.Add(2.5f, 1.8f);
            target.Brain.Status.ApplyWet(3f);
            Swing(field, "W037", WeaponStage.Base);

            Assert.That(field.HitsOn(target), Is.EqualTo(1));
            Assert.That(dry.HitsOn(dryBystander), Is.EqualTo(0));
            Assert.That(field.HitsOn(bystander), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void CoralTrident_Evolved_LightningForksThreeWaysFromEveryStab()
        {
            var field = new FakeField();
            field.Add(1.5f, 0f);
            WeaponTarget a = field.Add(3f, 2f);
            WeaponTarget b = field.Add(3f, -2f);
            WeaponTarget c = field.Add(1.5f, 3f);

            Swing(field, "W037", WeaponStage.Evolved);

            Assert.That(field.HitsOn(a), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(b), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(c), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void CoralTrident_Awakened_ThreeWaterPillarsLinkedByLightning()
        {
            var plain = new FakeField();
            WeaponTarget plainBetween = plain.Add(2.96f, 0.8f);
            Swing(plain, "W037", WeaponStage.Evolved);
            plain.Run(0.5f);

            var field = new FakeField();
            WeaponTarget between = field.Add(2.96f, 0.8f);
            Swing(field, "W037", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(plain.HitsOn(plainBetween), Is.EqualTo(0));
            Assert.That(field.HitsOn(between), Is.GreaterThanOrEqualTo(1));
        }

        // ── W038 물줄기 검 ──

        [Test]
        public void WaterWhipSword_LashesFar_AndDrawsThemIn()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(4f, 0f);

            Swing(field, "W038", WeaponStage.Base);

            Assert.That(field.HitsOn(target), Is.EqualTo(1));
            Assert.That(target.Brain.Position.X, Is.LessThan(3f));
        }

        [Test]
        public void WaterWhipSword_Evolved_LeavesAWhirlpoolThatGathers()
        {
            var field = new FakeField();
            Swing(field, "W038", WeaponStage.Evolved);
            WeaponTarget walker = field.Add(5f, 2f);
            WeaponZone whirlpool = field.Zone(WeaponZoneKind.Whirlpool);
            Assert.That(whirlpool, Is.Not.Null);
            float before = Distance(walker, whirlpool.Position);

            field.Run(1f);

            Assert.That(Distance(walker, whirlpool.Position), Is.LessThan(before - 0.5f));
        }

        [Test]
        public void WaterWhipSword_Awakened_TheDragonLiftsEveryoneThenDropsThem()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-6f, 3f);

            Swing(field, "W038", WeaponStage.Awakened);
            field.Run(0.3f);
            Assert.That(behind.Brain.Status.IsStaggered, Is.True, "들려 있는 동안 움직이지 못한다");
            Assert.That(field.HitsOn(behind), Is.EqualTo(0));

            field.Run(1.2f);
            Assert.That(field.HitsOn(behind), Is.GreaterThanOrEqualTo(1));
        }

        // ── W039 바다를 부르는 닻 ──

        [Test]
        public void SeaAnchor_PlantsWhereItLands()
        {
            var field = new FakeField();
            Weapon anchor = WeaponCatalog.ById("W039");

            Throw(field, "W039", WeaponStage.Base);
            field.Run(1.5f);

            Assert.That(field.ShotCount, Is.EqualTo(0));
            Assert.That(field.Arts.IsPlanted(anchor), Is.True);
            Assert.That(field.HasZone(WeaponZoneKind.SeaAnchor), Is.True);
        }

        [Test]
        public void SeaAnchor_PullingTheChainSendsATidalWaveTowardMe()
        {
            var field = new FakeField();
            Weapon anchor = WeaponCatalog.ById("W039");
            Throw(field, "W039", WeaponStage.Base);
            field.Run(1.5f);
            WeaponTarget target = field.Add(4f, 0.5f);

            bool recalled = field.Arts.TryRecall(anchor, Origin, anchor.Damage);

            Assert.That(recalled, Is.True);
            Assert.That(field.Arts.IsPlanted(anchor), Is.False);
            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(1));
            Assert.That(target.Brain.Position.X, Is.LessThan(3f));
        }

        [Test]
        public void SeaAnchor_Evolved_AWhirlpoolAtTheAnchorHoldsEnemies()
        {
            var field = new FakeField();
            Throw(field, "W039", WeaponStage.Evolved);
            field.Run(1.5f);
            WeaponZone planted = field.Zone(WeaponZoneKind.SeaAnchor);
            WeaponTarget walker = field.Add(planted.Position.X + 1.5f, 1.5f);
            float before = Distance(walker, planted.Position);

            field.Run(1f);

            Assert.That(Distance(walker, planted.Position), Is.LessThan(before - 0.5f));
            Assert.That(walker.Brain.Status.IsSlowed, Is.True);
        }

        [Test]
        public void SeaAnchor_Awakened_TheFloodSoaksEveryone_AndTheWaveCarriesLightning()
        {
            var field = new FakeField();
            Weapon anchor = WeaponCatalog.ById("W039");
            Throw(field, "W039", WeaponStage.Awakened);
            field.Run(1.5f);
            WeaponTarget far = field.Add(-5f, -5f);
            WeaponTarget onPath = field.Add(3f, 0f);
            field.Run(0.3f);
            Assert.That(far.Brain.Status.IsWet, Is.True);

            field.Arts.TryRecall(anchor, Origin, anchor.Damage);

            Assert.That(field.HitsOn(onPath), Is.GreaterThanOrEqualTo(2), "해일 + 번개");
        }
    }
}
