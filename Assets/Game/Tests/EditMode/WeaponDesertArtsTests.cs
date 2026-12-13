using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 사막 주무기 5종(W040~W044)의 도감 공격과 진화·각성 공격, 그리고 그 바탕인 중독 상태
    /// (docs/design/주무기-도감-개편.md, 중독·아군은 docs/design/효과-연계-용어집.md). 수치는 임시값이라 일어나는 일만 확인한다.
    /// 시험장의 적은 모두 남쪽(0,-1)을 본다: 적의 북쪽에서 남쪽으로 베면 등 뒤, 남쪽에서 북쪽으로 베면 정면이다.
    /// </summary>
    public sealed class WeaponDesertArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);
        private static readonly CombatVector North = new(0f, 1f);
        private static readonly CombatVector South = new(0f, -1f);

        private static void Swing(
            FakeField field, string id, WeaponStage stage, int times = 1, CombatVector? facing = null, float charge = 0f)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            for (int i = 0; i < times; i++)
            {
                field.Arts.Swing(weapon, Origin, facing ?? East, weapon.Damage, stage, charge);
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

        // ── 중독 ──

        [Test]
        public void Poison_StacksUp_HurtsMorePerStack_AndNeverWearsOff()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(20f, 0f);
            EnemyStatus status = target.Brain.Status;

            status.ApplyPoison();
            status.ApplyPoison();
            Assert.That(status.PoisonStacks, Is.EqualTo(2));
            Assert.That(status.SpeedMultiplier, Is.EqualTo(1f));
            for (int i = 0; i < 125; i++)
            {
                target.Brain.Tick(1f / 60f, null);
            }

            Assert.That(target.Brain.Health.Current, Is.EqualTo(96), "1초마다 겹당 1");
            status.Tick(60f);
            Assert.That(status.IsPoisoned, Is.True, "죽을 때까지 풀리지 않는다");
        }

        // ── W040 초승달 칼 ──

        [Test]
        public void CrescentBlade_CuttingFromBehindHurtsMore()
        {
            var front = new FakeField();
            WeaponTarget faced = front.Add(0f, 1.2f);
            Swing(front, "W040", WeaponStage.Base, facing: North);

            var back = new FakeField();
            WeaponTarget turned = back.Add(0f, -1.2f);
            Swing(back, "W040", WeaponStage.Base, facing: South);

            Assert.That(100 - faced.Brain.Health.Current, Is.EqualTo(2));
            Assert.That(100 - turned.Brain.Health.Current, Is.GreaterThan(2));
        }

        [Test]
        public void CrescentBlade_Evolved_TwoBladesCutInTurn()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.2f, 0f);

            Swing(field, "W040", WeaponStage.Evolved);
            field.Run(0.3f);

            Assert.That(field.HitsOn(target), Is.EqualTo(2));
        }

        [Test]
        public void CrescentBlade_Awakened_MirageTwinsCutAlongside_AndEveryCutIsFromBehind()
        {
            var field = new FakeField();
            WeaponTarget faced = field.Add(0f, 1.2f);

            Swing(field, "W040", WeaponStage.Awakened, facing: North);
            field.Run(0.3f);

            Assert.That(field.HitsOn(faced), Is.GreaterThanOrEqualTo(3));
            Assert.That(100 - faced.Brain.Health.Current, Is.GreaterThanOrEqualTo(field.HitsOn(faced) * 4));
        }

        // ── W041 전갈 채찍 ──

        [Test]
        public void ScorpionWhip_TheStingAtTheTipPoisons()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(1f, 0f);
            WeaponTarget tip = field.Add(2.6f, 0f);

            Swing(field, "W041", WeaponStage.Base);

            Assert.That(field.HitsOn(near), Is.EqualTo(1));
            Assert.That(near.Brain.Status.IsPoisoned, Is.False);
            Assert.That(tip.Brain.Status.PoisonStacks, Is.EqualTo(1));
        }

        [Test]
        public void ScorpionWhip_Evolved_TheTipStingsThreeTimes()
        {
            var field = new FakeField();
            WeaponTarget tip = field.Add(2.6f, 0f);

            Swing(field, "W041", WeaponStage.Evolved);
            field.Run(0.4f);

            Assert.That(field.HitsOn(tip), Is.EqualTo(3));
            Assert.That(tip.Brain.Status.PoisonStacks, Is.EqualTo(3));
        }

        [Test]
        public void ScorpionWhip_Awakened_StingersSplitByStacks_AndChaseOthers()
        {
            var field = new FakeField();
            field.Add(2.6f, 0f);
            WeaponTarget a = field.Add(4.5f, 2.5f);
            WeaponTarget b = field.Add(2f, -3.5f);

            Swing(field, "W041", WeaponStage.Awakened);
            field.Run(1.2f);

            Assert.That(a.Brain.Status.IsPoisoned, Is.True);
            Assert.That(b.Brain.Status.IsPoisoned, Is.True);
        }

        // ── W042 태양 원반 ──

        [Test]
        public void SunDisc_HoversAtTheEnd_AndBurnsAround()
        {
            var field = new FakeField();
            WeaponTarget beside = field.Add(6.5f, 1.5f);

            Throw(field, "W042", WeaponStage.Base);
            field.Run(1f);

            Assert.That(beside.Brain.Status.IsBurning, Is.True);
        }

        [Test]
        public void SunDisc_Evolved_PullsEnemiesInWhileHovering()
        {
            var field = new FakeField();
            var end = new CombatVector(6.5f, 0f);
            WeaponTarget beside = field.Add(6.5f, 3f);

            Throw(field, "W042", WeaponStage.Evolved);
            field.Run(1.3f);

            Assert.That((beside.Brain.Position - end).Length, Is.LessThan(2.5f));
        }

        [Test]
        public void SunDisc_Awakened_ASecondSunBeamsAcrossTheScreen()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(-5f, 4f);

            Throw(field, "W042", WeaponStage.Awakened);
            field.Run(1.2f);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
            Assert.That(far.Brain.Status.IsBurning, Is.True);
        }

        // ── W043 모래 군주의 홀 ──

        [Test]
        public void SandLordScepter_ASandSoldierChargesThroughEveryone()
        {
            var field = new FakeField();
            WeaponTarget first = field.Add(3f, 0f);
            WeaponTarget second = field.Add(6f, 0.5f);

            Throw(field, "W043", WeaponStage.Base);
            field.Run(1.2f);

            Assert.That(field.HitsOn(first), Is.EqualTo(1));
            Assert.That(field.HitsOn(second), Is.EqualTo(1));
        }

        [Test]
        public void SandLordScepter_Evolved_ThreeMummiesFightAtMySide()
        {
            var field = new FakeField();
            WeaponTarget aside = field.Add(2.5f, 3f);

            Throw(field, "W043", WeaponStage.Evolved);
            field.Run(3f);

            Assert.That(ZonesOf(field, WeaponZoneKind.SandSoldier), Is.EqualTo(3));
            Assert.That(field.HitsOn(aside), Is.GreaterThanOrEqualTo(2));
            Assert.That(field.Arts.LureFor(aside.Brain.Position).HasValue, Is.True, "아군은 적의 주의를 끈다");
        }

        [Test]
        public void SandLordScepter_Awakened_TheFallenRiseAsSoldiers()
        {
            var field = new FakeField();
            WeaponTarget weak = field.Add(3f, 0f);
            weak.Brain.TakeDamage(98);

            Throw(field, "W043", WeaponStage.Awakened);
            field.Run(0.6f);

            Assert.That(weak.Brain.Health.IsDead, Is.True);
            Assert.That(ZonesOf(field, WeaponZoneKind.SandSoldier), Is.EqualTo(4));
        }

        // ── W044 시간을 베는 언월도 ──

        [Test]
        public void TimeGlaive_AnAfterimageCutsAgain()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);

            Swing(field, "W044", WeaponStage.Base);
            field.Run(1.5f);

            Assert.That(field.HitsOn(target), Is.EqualTo(2));
        }

        [Test]
        public void TimeGlaive_HeldLong_StopsTimeAround()
        {
            var plain = new FakeField();
            WeaponTarget plainAround = plain.Add(-2f, 1.5f);
            Swing(plain, "W044", WeaponStage.Base);

            var field = new FakeField();
            WeaponTarget around = field.Add(-2f, 1.5f);
            Swing(field, "W044", WeaponStage.Base, charge: 1f);

            Assert.That(WeaponArts.Charges(WeaponCatalog.ById("W044")), Is.True);
            Assert.That(plainAround.Brain.Status.IsStaggered, Is.False);
            Assert.That(around.Brain.Status.IsStaggered, Is.True);
        }

        [Test]
        public void TimeGlaive_Evolved_TheAfterimageCutsTwice()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);

            Swing(field, "W044", WeaponStage.Evolved);
            field.Run(2f);

            Assert.That(field.HitsOn(target), Is.EqualTo(3));
        }

        [Test]
        public void TimeGlaive_Awakened_TheWorldStops_AndEveryCutLandsAgainWhenTimeFlows()
        {
            var field = new FakeField();
            WeaponTarget target = field.Add(1.5f, 0f);
            WeaponTarget far = field.Add(-6f, 4f);

            Swing(field, "W044", WeaponStage.Awakened, times: 3);
            Assert.That(far.Brain.Status.IsStaggered, Is.True, "세상이 멈춘다");
            int before = 100 - target.Brain.Health.Current;

            field.Run(2.5f);

            Assert.That(100 - target.Brain.Health.Current, Is.GreaterThanOrEqualTo(before * 2), "멈춘 사이 벤 만큼 한꺼번에 터진다");
        }
    }
}
