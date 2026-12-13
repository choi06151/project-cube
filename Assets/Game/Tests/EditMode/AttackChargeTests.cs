using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 좌클릭 차징(디렉터 결정 2026-12-13): 모으는 무기는 누르는 동안 힘을 모으고 뗄 때 쏜다. 나머지 무기는 누르는 순간 공격한다.
    /// </summary>
    public sealed class AttackChargeTests
    {
        private const float Frame = 1f / 60f;

        private static bool Hold(AttackCharge charge, float seconds)
        {
            bool fired = false;
            for (float t = 0f; t < seconds; t += Frame)
            {
                fired |= charge.Update(true, false, true, Frame);
            }

            return fired;
        }

        [Test]
        public void OrdinaryWeapon_AttacksTheMomentItIsPressed()
        {
            var charge = new AttackCharge();

            Assert.That(charge.Update(false, true, true, Frame), Is.True);
            Assert.That(charge.IsCharging, Is.False);
        }

        [Test]
        public void ChargingWeapon_GathersWhileHeld_AndFiresOnRelease()
        {
            var charge = new AttackCharge();

            Assert.That(charge.Update(true, true, true, Frame), Is.False);
            Assert.That(Hold(charge, AttackCharge.FullSeconds * 0.5f), Is.False);
            Assert.That(charge.IsCharging, Is.True);
            Assert.That(charge.Progress, Is.EqualTo(0.5f).Within(0.05f));

            Assert.That(charge.Update(true, false, false, Frame), Is.True);
            Assert.That(charge.ReleasedLevel, Is.EqualTo(0.5f).Within(0.05f));
            Assert.That(charge.IsCharging, Is.False);
        }

        [Test]
        public void HoldingLongerThanFull_StaysAtFull()
        {
            var charge = new AttackCharge();
            charge.Update(true, true, true, Frame);
            Hold(charge, AttackCharge.FullSeconds * 3f);

            charge.Update(true, false, false, Frame);

            Assert.That(charge.ReleasedLevel, Is.EqualTo(1f));
        }

        [Test]
        public void QuickTap_StillFires_WithLittleCharge()
        {
            var charge = new AttackCharge();
            charge.Update(true, true, true, Frame);

            Assert.That(charge.Update(true, false, false, Frame), Is.True);
            Assert.That(charge.ReleasedLevel, Is.LessThan(0.1f));
        }

        [Test]
        public void Cancel_DropsTheGatheredCharge()
        {
            var charge = new AttackCharge();
            charge.Update(true, true, true, Frame);
            Hold(charge, 0.3f);

            charge.Cancel();

            Assert.That(charge.IsCharging, Is.False);
            Assert.That(charge.Update(true, false, false, Frame), Is.False);
        }

        [Test]
        public void OnlyTheLongbowAndTheWorldTreeStaffCharge()
        {
            Assert.That(WeaponArts.Charges(WeaponCatalog.ById("W017")), Is.True);
            Assert.That(WeaponArts.Charges(WeaponCatalog.ById("W019")), Is.True);
            Assert.That(WeaponArts.Charges(WeaponCatalog.ById("W015")), Is.False);
            Assert.That(WeaponArts.Charges(WeaponCatalog.ById("W001")), Is.False);
        }

        [Test]
        public void Longbow_FullCharge_HitsHarder_AndPiercesFurther()
        {
            Weapon bow = WeaponCatalog.ById("W017");
            int Hits(float level)
            {
                var field = new FakeField();
                field.Add(3f, 0f);
                field.Add(4f, 0f);
                field.Add(5f, 0f);
                var shot = new PlayerProjectile(
                    bow, default, new CombatVector(1f, 0f), WeaponArts.ChargedDamage(bow, bow.Damage, level),
                    extraPierces: WeaponArts.InnatePierces(bow) + WeaponArts.ChargedPierces(bow, level));
                ((IWeaponField)field).Launch(shot);
                field.Arts.Thrown(shot, WeaponStage.Base, default, level);
                field.Run(1.5f);
                int hit = 0;
                foreach (WeaponTarget target in field.Targets)
                {
                    hit += field.HitsOn(target) > 0 ? 1 : 0;
                }

                return hit;
            }

            Assert.That(WeaponArts.ChargedDamage(bow, bow.Damage, 0f), Is.EqualTo(bow.Damage));
            Assert.That(WeaponArts.ChargedDamage(bow, bow.Damage, 1f), Is.GreaterThan(bow.Damage));
            Assert.That(Hits(0f), Is.EqualTo(2));
            Assert.That(Hits(1f), Is.EqualTo(3));
        }

        [Test]
        public void WorldTreeStaff_FullCharge_RaisesAForestAroundMe()
        {
            Weapon staff = WeaponCatalog.ById("W019");
            WeaponTarget Behind(float level, out FakeField field)
            {
                field = new FakeField();
                WeaponTarget target = field.Add(-2f, 1f);
                var shot = new PlayerProjectile(staff, default, new CombatVector(1f, 0f), staff.Damage);
                ((IWeaponField)field).Launch(shot);
                field.Arts.Thrown(shot, WeaponStage.Base, default, level);
                field.Run(0.3f);
                return target;
            }

            WeaponTarget half = Behind(0.5f, out FakeField halfField);
            WeaponTarget full = Behind(1f, out FakeField fullField);

            Assert.That(halfField.HitsOn(half), Is.EqualTo(0));
            Assert.That(fullField.HitsOn(full), Is.GreaterThanOrEqualTo(1));
            Assert.That(full.Brain.Status.IsRooted, Is.True);
        }
    }
}
