using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 수정 지대 주무기 5종(W045~W049)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 수치는 임시값이라 일어나는 일만 확인한다. 시험장의 벽은 x = WallX 에 세운다.
    /// </summary>
    public sealed class WeaponCrystalArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);
        private static readonly CombatVector North = new(0f, 1f);

        private static void Swing(FakeField field, string id, WeaponStage stage, int times = 1, CombatVector? facing = null)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            for (int i = 0; i < times; i++)
            {
                field.Arts.Swing(weapon, Origin, facing ?? East, weapon.Damage, stage);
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

        // ── W045 수정 단검 ──

        [Test]
        public void CrystalDaggers_Evolved_ThrowsThreeInAFan()
        {
            var field = new FakeField();
            WeaponTarget left = field.Add(5f, 1.34f);
            WeaponTarget right = field.Add(5f, -1.34f);

            Throw(field, "W045", WeaponStage.Evolved);
            field.Run(1f);

            Assert.That(field.Launched, Is.GreaterThanOrEqualTo(3));
            Assert.That(field.HitsOn(left), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(right), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void CrystalDaggers_Awakened_FiveStickThenExplodeTogether()
        {
            var field = new FakeField();
            WeaponTarget beyond = field.Add(9.3f, 0f);

            Throw(field, "W045", WeaponStage.Awakened);
            Assert.That(field.Launched, Is.EqualTo(5));
            field.Run(0.7f);
            Assert.That(field.HitsOn(beyond), Is.EqualTo(0), "꽂히기 전에는 터지지 않는다");
            field.Run(1f);

            Assert.That(field.HitsOn(beyond), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.Launched, Is.GreaterThan(5), "터지며 파편이 튄다");
        }

        // ── W046 번개 음차 ──

        [Test]
        public void ThunderFork_DischargesEverySwing_AndTheThirdSpreadsToTheSide()
        {
            var field = new FakeField();
            WeaponTarget struck = field.Add(1.2f, 0f);
            WeaponTarget beside = field.Add(4f, 0f);

            Swing(field, "W046", WeaponStage.Base);
            Assert.That(struck.Brain.Status.IsStaggered, Is.True, "칠 때마다 방전한다");
            Swing(field, "W046", WeaponStage.Base);
            Assert.That(field.HitsOn(beside), Is.EqualTo(0));
            Swing(field, "W046", WeaponStage.Base);

            Assert.That(field.HitsOn(beside), Is.EqualTo(1));
        }

        [Test]
        public void ThunderFork_Evolved_SpreadsEverySwing()
        {
            var field = new FakeField();
            field.Add(1.2f, 0f);
            WeaponTarget beside = field.Add(4f, 0f);

            Swing(field, "W046", WeaponStage.Evolved);

            Assert.That(field.HitsOn(beside), Is.EqualTo(1));
        }

        [Test]
        public void ThunderFork_Awakened_BoltCrossesTheScreen_AndJumpsWithoutEnd()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(8f, 0f);
            WeaponTarget[] chain = { field.Add(8f, 3f), field.Add(8f, 6f), field.Add(8f, 9f), field.Add(8f, 12f) };

            Swing(field, "W046", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
            foreach (WeaponTarget link in chain)
            {
                Assert.That(field.HitsOn(link), Is.GreaterThanOrEqualTo(1));
            }
        }

        // ── W047 프리즘 활 ──

        [Test]
        public void PrismBow_ArrowBendsOffWalls_AndHitsHarderAfterEachBend()
        {
            var field = new FakeField { WallX = 3f };
            WeaponTarget behind = field.Add(-2f, 0f);

            Throw(field, "W047", WeaponStage.Base);
            field.Run(1.5f);

            Assert.That(field.HitsOn(behind), Is.EqualTo(1));
            Assert.That(100 - behind.Brain.Health.Current, Is.GreaterThan(2));
        }

        [Test]
        public void PrismBow_Evolved_ThreeArrows()
        {
            var field = new FakeField();

            Throw(field, "W047", WeaponStage.Evolved);

            Assert.That(field.Launched, Is.EqualTo(3));
        }

        [Test]
        public void PrismBow_Awakened_SevenArrowsChaseEnemiesAfterBending()
        {
            var field = new FakeField { WallX = 3f };
            WeaponTarget hidden = field.Add(-0.5f, -5f);

            Throw(field, "W047", WeaponStage.Awakened);
            Assert.That(field.Launched, Is.EqualTo(7));
            field.Run(1.5f);

            Assert.That(field.HitsOn(hidden), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void PrismBow_Evolved_ArrowsDoNotChase()
        {
            var field = new FakeField { WallX = 3f };
            WeaponTarget hidden = field.Add(-0.5f, -5f);

            Throw(field, "W047", WeaponStage.Evolved);
            field.Run(1.5f);

            Assert.That(field.HitsOn(hidden), Is.EqualTo(0));
        }

        // ── W048 공명 대검 ──

        [Test]
        public void ResonanceGreatsword_EachCutRaisesACrystal()
        {
            var field = new FakeField();

            Swing(field, "W048", WeaponStage.Base);
            Assert.That(ZonesOf(field, WeaponZoneKind.Crystal), Is.EqualTo(1));
            Swing(field, "W048", WeaponStage.Base, facing: North);

            Assert.That(ZonesOf(field, WeaponZoneKind.Crystal), Is.EqualTo(2));
        }

        [Test]
        public void ResonanceGreatsword_TheThirdCutMakesEveryCrystalResonateAndBurst()
        {
            var field = new FakeField();
            WeaponTarget nearCrystal = field.Add(3f, 0f);

            Swing(field, "W048", WeaponStage.Base, times: 2);
            Assert.That(field.HitsOn(nearCrystal), Is.EqualTo(0));
            Swing(field, "W048", WeaponStage.Base);
            field.Run(0.5f);

            Assert.That(field.HitsOn(nearCrystal), Is.GreaterThanOrEqualTo(1));
            Assert.That(ZonesOf(field, WeaponZoneKind.Crystal), Is.EqualTo(0));
        }

        [Test]
        public void ResonanceGreatsword_Evolved_TheBurstRipplesAlongTheGround()
        {
            var baseField = new FakeField();
            WeaponTarget baseFar = baseField.Add(5f, 0f);
            Swing(baseField, "W048", WeaponStage.Base, times: 3);
            baseField.Run(0.5f);

            var field = new FakeField();
            WeaponTarget far = field.Add(5f, 0f);
            Swing(field, "W048", WeaponStage.Evolved, times: 3);
            field.Run(0.5f);

            Assert.That(baseField.HitsOn(baseFar), Is.EqualTo(0));
            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void ResonanceGreatsword_Awakened_TwelveShardsSeekEveryEnemyAndBurstTogether()
        {
            var field = new FakeField();
            WeaponTarget[] everywhere = { field.Add(8f, 0f), field.Add(0f, 8f), field.Add(-8f, -2f) };

            Swing(field, "W048", WeaponStage.Awakened, times: 3);
            field.Run(1f);

            foreach (WeaponTarget target in everywhere)
            {
                Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(2), "꽂히고 함께 터진다");
            }
        }

        // ── W049 성좌의 지팡이 ──

        [Test]
        public void ConstellationStaff_StreamsWhileHeld()
        {
            Weapon staff = WeaponCatalog.ById("W049");

            Assert.That(WeaponArts.Streams(staff), Is.True);
            Assert.That(WeaponArts.Charges(staff), Is.False);
            Assert.That(WeaponArts.Streams(WeaponCatalog.ById("W047")), Is.False);
        }

        [Test]
        public void ConstellationStaff_TheBeamHitsAlongItsWholeLengthAtOnce()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(4f, 0f);
            WeaponTarget far = field.Add(9f, 0f);

            Throw(field, "W049", WeaponStage.Base);

            Assert.That(field.HitsOn(near), Is.EqualTo(1));
            Assert.That(field.HitsOn(far), Is.EqualTo(1));
        }

        [Test]
        public void ConstellationStaff_TheBeamBendsOffWalls()
        {
            var field = new FakeField { WallX = 3f };
            WeaponTarget behind = field.Add(-3f, 0f);

            Throw(field, "W049", WeaponStage.Base);

            Assert.That(field.HitsOn(behind), Is.EqualTo(1));
        }

        [Test]
        public void ConstellationStaff_Evolved_TwoBeams_AndTwoMoreBends()
        {
            var field = new FakeField();
            WeaponTarget ahead = field.Add(9f, 0f);

            Throw(field, "W049", WeaponStage.Evolved);

            Assert.That(field.HitsOn(ahead), Is.EqualTo(2));
            Assert.That(WeaponArts.StageBounces(WeaponCatalog.ById("W049"), WeaponStage.Evolved), Is.EqualTo(2));
        }

        [Test]
        public void ConstellationStaff_Awakened_StarsBurstWhereTheBeamSwept()
        {
            var baseField = new FakeField();
            WeaponTarget baseAside = baseField.Add(4.5f, 1f);
            Throw(baseField, "W049", WeaponStage.Base);
            baseField.Run(0.5f);

            var field = new FakeField();
            WeaponTarget aside = field.Add(4.5f, 1f);
            Throw(field, "W049", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(baseField.HitsOn(baseAside), Is.EqualTo(0));
            Assert.That(field.HitsOn(aside), Is.GreaterThanOrEqualTo(1));
        }
    }
}
