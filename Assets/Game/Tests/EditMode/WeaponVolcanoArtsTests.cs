using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 화산 주무기 5종(W030~W034)의 도감 공격과 진화·각성 공격, 그리고 그 바탕인 화상 상태
    /// (docs/design/주무기-도감-개편.md, 화상은 docs/design/효과-연계-용어집.md). 수치는 임시값이라 일어나는 일만 확인한다.
    /// </summary>
    public sealed class WeaponVolcanoArtsTests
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

        // ── 화상 ──

        [Test]
        public void Burn_KeepsHurting_RefreshesInsteadOfStacking_AndDoesNotStopMovement()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(20f, 0f);
            EnemyStatus status = target.Brain.Status;

            status.ApplyBurn(3f);
            Assert.That(status.IsBurning, Is.True);
            Assert.That(status.SpeedMultiplier, Is.EqualTo(1f));
            for (int i = 0; i < 125; i++)
            {
                target.Brain.Tick(1f / 60f, null);
            }

            Assert.That(target.Brain.Health.Current, Is.EqualTo(98), "1초마다 1");

            status.ApplyBurn(3f);
            Assert.That(status.BurnRemaining, Is.EqualTo(3f).Within(0.01f), "다시 걸면 시간만 새로 찬다");
        }

        // ── W030 달군 부지깽이 ──

        [Test]
        public void HotPoker_SetsTheEnemyAlight()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);

            Swing(field, "W030", WeaponStage.Base);

            Assert.That(field.HitsOn(target), Is.EqualTo(1));
            Assert.That(target.Brain.Status.IsBurning, Is.True);
        }

        [Test]
        public void HotPoker_Evolved_ThreeStabs_SparksSpreadTheFire()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);
            WeaponTarget beside = field.Add(1.2f, 1.2f);

            Swing(field, "W030", WeaponStage.Evolved);
            field.Run(0.5f);

            Assert.That(field.HitsOn(target), Is.EqualTo(3));
            Assert.That(beside.Brain.Status.IsBurning, Is.True);
        }

        [Test]
        public void HotPoker_Awakened_AFlameLanceCrossesTheScreen()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(8f, 0f);

            Swing(field, "W030", WeaponStage.Awakened);
            field.Run(0.1f);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
            Assert.That(far.Brain.Status.IsBurning, Is.True);
        }

        // ── W031 화약 단지 ──

        [Test]
        public void PowderJar_ExplodesWhereItLands()
        {
            var field = new FakeField();
            field.Add(4f, 0f);
            WeaponTarget beside = field.Add(4f, 1.5f);

            Throw(field, "W031", WeaponStage.Base);
            field.Run(1f);

            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void PowderJar_Evolved_LeavesALavaPoolThatSetsWalkersAlight()
        {
            var field = new FakeField();
            field.Add(4f, 0f);

            Throw(field, "W031", WeaponStage.Evolved);
            field.Run(1f);
            WeaponTarget walker = field.Add(4.3f, 0.5f);
            field.Run(0.3f);

            Assert.That(field.HasZone(WeaponZoneKind.LavaPool), Is.True);
            Assert.That(walker.Brain.Status.IsBurning, Is.True);
        }

        [Test]
        public void PowderJar_Awakened_TheBlastSplitsIntoSixBombsThatGoOffAgain()
        {
            var plain = new FakeField();
            plain.Add(4f, 0f);
            WeaponTarget plainOuter = plain.Add(4f, 2.6f);
            Throw(plain, "W031", WeaponStage.Base);
            plain.Run(1.5f);

            var field = new FakeField();
            field.Add(4f, 0f);
            WeaponTarget outer = field.Add(4f, 2.6f);
            Throw(field, "W031", WeaponStage.Awakened);
            field.Run(1.5f);

            Assert.That(plain.HitsOn(plainOuter), Is.EqualTo(0));
            Assert.That(field.HitsOn(outer), Is.GreaterThanOrEqualTo(1));
        }

        // ── W032 대장장이 큰망치 ──

        [Test]
        public void SmithHammer_ThirdBlowLaunches_AndExplodesAgainstAWall()
        {
            var field = new FakeField { WallX = 2.5f };
            field.Add(1.2f, 0f);
            WeaponTarget beside = field.Add(2f, 1.2f);

            Swing(field, "W032", WeaponStage.Base, times: 2);
            Assert.That(field.HitsOn(beside), Is.EqualTo(0));

            Swing(field, "W032", WeaponStage.Base);
            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void SmithHammer_Evolved_HeatBuildsToABlastOnTheFifthBlow()
        {
            var field = new FakeField();
            WeaponTarget aside = field.Add(2.5f, 1f);

            Swing(field, "W032", WeaponStage.Evolved, times: 4);
            Assert.That(field.HitsOn(aside), Is.EqualTo(0));

            Swing(field, "W032", WeaponStage.Evolved);
            Assert.That(field.HitsOn(aside), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void SmithHammer_Awakened_TheStruckEnemyFliesAsAFireball()
        {
            var field = new FakeField();
            field.Add(1.2f, 0f);
            WeaponTarget downrange = field.Add(6.5f, 0.8f);

            Swing(field, "W032", WeaponStage.Awakened, times: 3);
            field.Run(1f);

            Assert.That(field.HitsOn(downrange), Is.GreaterThanOrEqualTo(1));
            Assert.That(downrange.Brain.Status.IsBurning, Is.True);
        }

        // ── W033 화룡포 ──

        [Test]
        public void FireCannon_BurstsWhereItHits_AndLeavesFlames()
        {
            var field = new FakeField();
            field.Add(4f, 0f);
            WeaponTarget beside = field.Add(4f, 1.4f);

            Throw(field, "W033", WeaponStage.Base);
            field.Run(1f);

            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HasZone(WeaponZoneKind.LavaPool), Is.True);
        }

        [Test]
        public void FireCannon_Evolved_PiercesThrough_AndFireLinesThePath()
        {
            var field = new FakeField();
            WeaponTarget first = field.Add(3f, 0f);
            WeaponTarget second = field.Add(6f, 0f);

            Throw(field, "W033", WeaponStage.Evolved);
            field.Run(1f);
            WeaponTarget walker = field.Add(1.5f, 0.3f);
            field.Run(0.3f);

            Assert.That(field.HitsOn(first), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(second), Is.GreaterThanOrEqualTo(1));
            Assert.That(walker.Brain.Status.IsBurning, Is.True);
        }

        [Test]
        public void FireCannon_Awakened_VolcanicBombsRainDownAllAround()
        {
            var field = new FakeField();
            WeaponTarget a = field.Add(-5f, 3f);
            WeaponTarget b = field.Add(2f, -6f);

            Throw(field, "W033", WeaponStage.Awakened);
            field.Run(2f);

            Assert.That(field.HitsOn(a), Is.GreaterThanOrEqualTo(1));
            Assert.That(field.HitsOn(b), Is.GreaterThanOrEqualTo(1));
        }

        // ── W034 용암 대검 ──

        [Test]
        public void LavaGreatsword_ACrackRunsForward_AndTheThirdErupts()
        {
            var field = new FakeField();
            WeaponTarget ahead = field.Add(4f, 0f);

            Swing(field, "W034", WeaponStage.Base);
            field.Run(0.5f);
            Assert.That(ahead.Brain.Status.IsBurning, Is.True);
            Swing(field, "W034", WeaponStage.Base);
            field.Run(0.5f);
            Assert.That(field.HitsOn(ahead), Is.EqualTo(2));

            Swing(field, "W034", WeaponStage.Base);
            field.Run(0.5f);
            Assert.That(field.HitsOn(ahead), Is.GreaterThanOrEqualTo(4), "균열 + 분화");
        }

        [Test]
        public void LavaGreatsword_Evolved_ThreeCracks_EruptingEverySlash()
        {
            var aside = new CombatVector(4.5f, 2.1f);
            var plain = new FakeField();
            WeaponTarget plainAside = plain.Add(aside.X, aside.Z);
            Swing(plain, "W034", WeaponStage.Base);
            plain.Run(0.5f);

            var field = new FakeField();
            WeaponTarget target = field.Add(aside.X, aside.Z);
            Swing(field, "W034", WeaponStage.Evolved);
            field.Run(0.5f);

            Assert.That(plain.HitsOn(plainAside), Is.EqualTo(0));
            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void LavaGreatsword_Awakened_ALavaNetSpreadsAcrossTheScreen()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-6f, 4f);

            Swing(field, "W034", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(field.HitsOn(behind), Is.GreaterThanOrEqualTo(1));
            Assert.That(behind.Brain.Status.IsBurning, Is.True);
        }
    }
}
