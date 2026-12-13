using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 진화·각성한 공용 투척 무기 4종(돌·물 단지·줄 달린 추·양철 원반)의 바뀐 던지기.
    /// 수치는 임시값이라 일어나는 일(손에 남는다, 돌아온다, 터진다, 갈라진다)만 확인한다.
    /// </summary>
    public sealed class WeaponStageThrowTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);

        private static PlayerProjectile Throw(FakeField field, string id, WeaponStage stage)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            var shot = new PlayerProjectile(weapon, Origin, East, weapon.Damage, extraBounces: WeaponArts.StageBounces(weapon, stage));
            ((IWeaponField)field).Launch(shot);
            field.Arts.Thrown(shot, stage, Origin);
            return shot;
        }

        private static WeaponSlot Holding(string id)
        {
            var slot = new WeaponSlot();
            slot.TryPickUp(WeaponCatalog.ById(id), 0f, -1, out _, out _);
            return slot;
        }

        // 슬롯이 준 던지기 세대(돌아올 때 맞춰 보는 값)를 돌려준다.
        private static int ThrowFrom(WeaponSlot slot, WeaponStage stage)
        {
            Weapon held = slot.Current;
            slot.TryConsumeThrow(out _, out int generation, WeaponArts.KeepsAfterThrow(held, stage), WeaponArts.ReturnsHome(held, stage));
            return generation;
        }

        [Test]
        public void Stone_StaysInHandOnlyOnceEvolved()
        {
            WeaponSlot plain = Holding("W001");
            ThrowFrom(plain, WeaponStage.Base);
            WeaponSlot evolved = Holding("W001");
            ThrowFrom(evolved, WeaponStage.Evolved);

            Assert.That(plain.IsArmed, Is.False);
            Assert.That(evolved.IsArmed, Is.True);
            Assert.That(evolved.Current.Id, Is.EqualTo("W001"));
        }

        [Test]
        public void Stone_Evolved_BurstsWhereItHits()
        {
            var field = new FakeField();
            WeaponTarget struck = field.Add(4f, 0f);
            WeaponTarget beside = field.Add(4f, 1f);

            Throw(field, "W001", WeaponStage.Evolved);
            field.Run(1f);

            Assert.That(field.HitsOn(struck), Is.EqualTo(1));
            Assert.That(field.HitsOn(beside), Is.EqualTo(1));
        }

        [Test]
        public void Stone_Awakened_FallsAsAMeteorWhereItLands()
        {
            float end = WeaponCatalog.ById("W001").Range;
            var plainField = new FakeField();
            WeaponTarget plainNear = plainField.Add(end, 1.5f);
            Throw(plainField, "W001", WeaponStage.Base);
            plainField.Run(2f);

            var field = new FakeField();
            WeaponTarget near = field.Add(end, 1.5f);
            Throw(field, "W001", WeaponStage.Awakened);
            field.Run(2f);

            Assert.That(plainField.HitsOn(plainNear), Is.EqualTo(0));
            Assert.That(field.HitsOn(near), Is.EqualTo(1));
        }

        [Test]
        public void WaterJar_Evolved_ComesBackToTheHand()
        {
            WeaponSlot slot = Holding("W006");
            int generation = ThrowFrom(slot, WeaponStage.Evolved);
            Assert.That(slot.IsAwaitingReturn, Is.True);
            Assert.That(slot.Current.Id, Is.EqualTo("W006"));

            var field = new FakeField();
            PlayerProjectile shot = Throw(field, "W006", WeaponStage.Evolved);
            field.Run(3f);
            Assert.That(shot.ReturnedToOwner, Is.True);

            slot.CompleteReturn(generation);
            Assert.That(slot.IsAwaitingReturn, Is.False);
        }

        [Test]
        public void WaterJar_Evolved_LeavesAPuddleWhereItTurned_ThatWetsEnemies()
        {
            var field = new FakeField();
            Throw(field, "W006", WeaponStage.Evolved);
            field.Run(3f);

            WeaponZone puddle = field.Zone(WeaponZoneKind.Pool);
            Assert.That(puddle, Is.Not.Null);
            Assert.That(puddle.Position.X, Is.GreaterThan(3f), "웅덩이는 손이 아니라 떨어진 자리에 남는다");

            WeaponTarget walker = field.Add(puddle.Position.X, puddle.Position.Z);
            field.Run(0.2f);
            Assert.That(walker.Brain.Status.IsWet, Is.True);
        }

        [Test]
        public void WaterJar_Awakened_StormKeepsStriking()
        {
            float end = WeaponCatalog.ById("W006").Range;
            var field = new FakeField();
            WeaponTarget near = field.Add(end, 1.5f);

            Throw(field, "W006", WeaponStage.Awakened);
            field.Run(6f);

            Assert.That(field.HitsOn(near), Is.GreaterThanOrEqualTo(3));
            Assert.That(near.Brain.Status.IsWet, Is.True);
        }

        [Test]
        public void RopeWeight_Evolved_DragsTheHitEnemyBack()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(4f, 0f);

            Throw(field, "W007", WeaponStage.Evolved);
            field.Run(0.6f);

            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(1));
            Assert.That(target.Brain.Position.X, Is.LessThan(2.5f));
        }

        [Test]
        public void RopeWeight_Awakened_GrindsAround_ThenGathersEveryoneAndBursts()
        {
            float end = WeaponCatalog.ById("W007").Range;
            var field = new FakeField();
            WeaponTarget close = field.Add(-1f, 1f);
            WeaponTarget up = field.Add(end + 1f, 2f);
            WeaponTarget down = field.Add(end + 1f, -2f);

            Throw(field, "W007", WeaponStage.Awakened);
            Assert.That(field.HitsOn(close), Is.EqualTo(1), "돌리는 동안 주변을 간다");

            field.Run(1.2f);

            var turn = new CombatVector(end, 0f);
            Assert.That((up.Brain.Position - turn).Length, Is.LessThan(1.6f), "끝자리로 끌려온다");
            Assert.That((down.Brain.Position - turn).Length, Is.LessThan(1.6f));
            Assert.That(field.HitsOn(up), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(down), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void TinDisc_Evolved_BouncesThreeTimes_AndComesBack()
        {
            Weapon disc = WeaponCatalog.ById("W008");
            Assert.That(disc.InnateBounces + WeaponArts.StageBounces(disc, WeaponStage.Evolved), Is.EqualTo(3));
            Assert.That(WeaponArts.ReturnsHome(disc, WeaponStage.Evolved), Is.True);
            Assert.That(WeaponArts.ReturnsHome(disc, WeaponStage.Base), Is.False);

            var field = new FakeField { WallX = 3f };
            PlayerProjectile shot = Throw(field, "W008", WeaponStage.Evolved);
            field.Run(4f);

            Assert.That(shot.BouncesUsed, Is.GreaterThanOrEqualTo(1));
            Assert.That(shot.ReturnedToOwner, Is.True);
        }

        [Test]
        public void TinDisc_Awakened_SplitsInTwoOnEveryBounce()
        {
            var plainField = new FakeField { WallX = 3f };
            Throw(plainField, "W008", WeaponStage.Base);
            plainField.Run(1f);

            var field = new FakeField { WallX = 3f };
            Throw(field, "W008", WeaponStage.Awakened);
            field.Run(1f);

            Assert.That(plainField.Launched, Is.EqualTo(1));
            Assert.That(field.Launched, Is.GreaterThanOrEqualTo(2));
        }
    }
}
