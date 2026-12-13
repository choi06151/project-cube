using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 진화·각성한 공용 근접 무기의 바뀐 공격(docs/design/주무기-도감-개편.md 진화·각성 표).
    /// 수치는 임시값이라 크기가 아니라 일어나는 일(더 멀리 닿는다, 여러 번 친다, 벽에서 터진다)을 확인한다.
    /// </summary>
    public sealed class WeaponStageArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);

        private static void Swing(FakeField field, string id, WeaponStage stage, CombatVector? origin = null)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            field.Arts.Swing(weapon, origin ?? Origin, East, weapon.Damage, stage);
        }

        [Test]
        public void Branch_Evolved_ReachesFartherThanBase()
        {
            // 적 반지름(0.4)까지 닿으므로 기본 사거리 + 반지름보다 조금 더 먼 곳.
            float beyond = WeaponCatalog.ById("W002").Range + 0.6f;
            var baseField = new FakeField();
            WeaponTarget baseTarget = baseField.Add(beyond, 0f);
            Swing(baseField, "W002", WeaponStage.Base);

            var evolvedField = new FakeField();
            WeaponTarget evolvedTarget = evolvedField.Add(beyond, 0f);
            Swing(evolvedField, "W002", WeaponStage.Evolved);

            Assert.That(baseField.HitsOn(baseTarget), Is.EqualTo(0));
            Assert.That(evolvedField.HitsOn(evolvedTarget), Is.EqualTo(1));
        }

        [Test]
        public void Branch_Awakened_ReachesHalfTheScreen_AndRootsStrikeAgain()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(5f, 0f);

            Swing(field, "W002", WeaponStage.Awakened);
            field.Run(0.6f);

            Assert.That(field.HitsOn(far), Is.EqualTo(2));
        }

        [Test]
        public void RustySpear_Evolved_ThrustsThreeTimes()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);

            Swing(field, "W003", WeaponStage.Evolved);
            field.Run(0.6f);

            Assert.That(field.HitsOn(target), Is.EqualTo(3));
        }

        [Test]
        public void RustySpear_Awakened_DragsSkeweredEnemiesToTheWall_AndBursts()
        {
            var field = new FakeField { WallX = 6f };
            WeaponTarget near = field.Add(2f, 0f);
            WeaponTarget beside = field.Add(5f, 1.2f);

            Swing(field, "W003", WeaponStage.Awakened);
            field.Run(0.6f);

            Assert.That(near.Brain.Position.X, Is.GreaterThan(4.5f), "꿴 적이 벽까지 끌려간다");
            Assert.That(field.HitsOn(near), Is.GreaterThanOrEqualTo(2), "꿰뚫기 + 벽 폭발");
            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1), "벽 폭발이 옆의 적에게도 닿는다");
        }

        [Test]
        public void PotLid_Evolved_SendsAShockwave_AndReflectsShots()
        {
            var field = new FakeField();
            field.Add(1f, 0f);

            Swing(field, "W004", WeaponStage.Evolved);

            Weapon lid = WeaponCatalog.ById("W004");
            Assert.That(field.Launched, Is.EqualTo(1));
            Assert.That(WeaponArts.Reflects(lid, WeaponStage.Base), Is.False);
            Assert.That(WeaponArts.Reflects(lid, WeaponStage.Evolved), Is.True);
            Assert.That(WeaponArts.Reflects(lid, WeaponStage.Awakened), Is.True);
        }

        [Test]
        public void PotLid_Awakened_ChargesEnemiesIntoTheWall_WhereTheyExplode()
        {
            var field = new FakeField { WallX = 3f };
            WeaponTarget target = field.Add(1.5f, 0f);
            WeaponTarget beside = field.Add(2.4f, 1.0f);

            Swing(field, "W004", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(2), "돌진 + 벽 폭발");
            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void OldHammer_Evolved_RipplesThroughTheGround()
        {
            var field = new FakeField();
            WeaponTarget front = field.Add(1.2f, 0f);
            WeaponTarget outside = field.Add(1.2f, 1.8f);

            Swing(field, "W005", WeaponStage.Evolved);
            field.Run(0.3f);

            Assert.That(field.HitsOn(front), Is.EqualTo(1), "파문은 이미 맞은 적을 다시 치지 않는다");
            Assert.That(field.HitsOn(outside), Is.EqualTo(1), "휘두르기 밖의 적이 파문에 맞는다");
            Assert.That(outside.Brain.Status.IsStaggered, Is.True);
        }

        [Test]
        public void OldHammer_Awakened_CracksEveryWay_AndEveryThirdBlowShakesTheScreen()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-3f, 0f);
            WeaponTarget far = field.Add(0.5f, 7f);

            Swing(field, "W005", WeaponStage.Awakened);
            field.Run(0.3f);
            Assert.That(field.HitsOn(behind), Is.EqualTo(1), "균열이 뒤로도 뻗는다");
            Assert.That(field.HitsOn(far), Is.EqualTo(0));

            Swing(field, "W005", WeaponStage.Awakened);
            field.Run(0.3f);
            Assert.That(field.HitsOn(far), Is.EqualTo(0));

            Swing(field, "W005", WeaponStage.Awakened);
            field.Run(0.3f);
            Assert.That(field.HitsOn(far), Is.EqualTo(1), "세 번째 내려찍기는 멀리 있는 적도 흔든다");
        }

        [Test]
        public void FoldingFan_Evolved_LaunchesAWindBlade()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(4f, 0f);

            Swing(field, "W009", WeaponStage.Evolved);
            field.Run(1f);

            Assert.That(field.HitsOn(far), Is.EqualTo(1));
        }

        [Test]
        public void FoldingFan_Awakened_BlowsEveryoneAheadIntoTheWall()
        {
            var field = new FakeField { WallX = 7f };
            WeaponTarget a = field.Add(3f, 0f);
            WeaponTarget b = field.Add(5f, 2.5f);

            Swing(field, "W009", WeaponStage.Awakened);
            field.Run(0.3f);

            Assert.That(field.HitsOn(a), Is.EqualTo(1));
            Assert.That(field.HitsOn(b), Is.EqualTo(1));
            Assert.That(a.Brain.Position.X, Is.GreaterThan(5.5f));
            Assert.That(b.Brain.Position.X, Is.GreaterThan(5.5f));
        }
    }
}
