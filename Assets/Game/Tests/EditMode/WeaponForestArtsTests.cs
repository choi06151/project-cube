using CUBE.Combat;
using NUnit.Framework;
using FakeField = CUBE.Tests.WeaponArtsTests.FakeField;

namespace CUBE.Tests
{
    /// <summary>
    /// 숲 주무기 5종(W015~W019)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 수치는 임시값이라 일어나는 일(묶인다, 쫓아간다, 쏟아진다, 솟는다)만 확인한다.
    /// </summary>
    public sealed class WeaponForestArtsTests
    {
        private static readonly CombatVector Origin = default;
        private static readonly CombatVector East = new(1f, 0f);

        private static void Swing(FakeField field, string id, WeaponStage stage, int times = 1, CombatVector facing = default)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            CombatVector toward = facing.Length > 0f ? facing : East;
            for (int i = 0; i < times; i++)
            {
                field.Arts.Swing(weapon, Origin, toward, weapon.Damage, stage);
            }
        }

        private static PlayerProjectile Throw(FakeField field, string id, WeaponStage stage, CombatVector direction = default)
        {
            Weapon weapon = WeaponCatalog.ById(id);
            CombatVector toward = direction.Length > 0f ? direction.Normalized : East;
            var shot = new PlayerProjectile(weapon, Origin, toward, weapon.Damage, extraPierces: WeaponArts.InnatePierces(weapon));
            ((IWeaponField)field).Launch(shot);
            field.Arts.Thrown(shot, stage, Origin);
            return shot;
        }

        // ── W015 사냥꾼 손도끼 ──

        [Test]
        public void HunterHatchet_HitsHarderFromBehind()
        {
            // 적은 처음에 남쪽(0,-1)을 본다: 북쪽에서 내려치면 등 뒤, 남쪽에서 올려치면 정면이다.
            var back = new FakeField();
            WeaponTarget turned = back.Add(0f, -1.2f);
            Swing(back, "W015", WeaponStage.Base, facing: new CombatVector(0f, -1f));

            var front = new FakeField();
            WeaponTarget facingMe = front.Add(0f, 1.2f);
            Swing(front, "W015", WeaponStage.Base, facing: new CombatVector(0f, 1f));

            Assert.That(turned.Brain.Health.Current, Is.LessThan(facingMe.Brain.Health.Current));
        }

        [Test]
        public void HunterHatchet_Evolved_ChopsTwiceAsFast()
        {
            var plain = new FakeField();
            WeaponTarget once = plain.Add(1.2f, 0f);
            Swing(plain, "W015", WeaponStage.Base);
            plain.Run(0.5f);

            var field = new FakeField();
            WeaponTarget twice = field.Add(1.2f, 0f);
            Swing(field, "W015", WeaponStage.Evolved);
            field.Run(0.5f);

            Assert.That(plain.HitsOn(once), Is.EqualTo(1));
            Assert.That(field.HitsOn(twice), Is.EqualTo(2));
        }

        [Test]
        public void HunterHatchet_Awakened_GhostWolvesPounceOnOthers()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(5f, 3f);

            Swing(field, "W015", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
        }

        // ── W016 가시 채찍 ──

        [Test]
        public void ThornWhip_TipBindsTheEnemy()
        {
            var field = new FakeField();
            WeaponTarget near = field.Add(1.2f, 0f);
            WeaponTarget tip = field.Add(2.6f, 0.6f);

            Swing(field, "W016", WeaponStage.Base);

            Assert.That(field.HitsOn(near), Is.EqualTo(1));
            Assert.That(field.HitsOn(tip), Is.EqualTo(1));
            Assert.That(near.Brain.Status.IsRooted, Is.False);
            Assert.That(tip.Brain.Status.IsRooted, Is.True);
        }

        [Test]
        public void ThornWhip_Evolved_LeavesAThornPatchWhereItLashed()
        {
            float reach = WeaponCatalog.ById("W016").Range;
            var field = new FakeField();

            Swing(field, "W016", WeaponStage.Evolved);
            WeaponTarget walker = field.Add(reach + 0.3f, 0.5f);
            field.Run(1.5f);

            Assert.That(field.HasZone(WeaponZoneKind.Thorns), Is.True);
            Assert.That(field.HitsOn(walker), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void ThornWhip_Awakened_VinesBindEveryEnemyOnScreen()
        {
            var field = new FakeField();
            WeaponTarget behind = field.Add(-6f, 4f);

            Swing(field, "W016", WeaponStage.Awakened);
            field.Run(0.2f);

            Assert.That(behind.Brain.Status.IsRooted, Is.True);
            Assert.That(field.HitsOn(behind), Is.GreaterThanOrEqualTo(1));
        }

        // ── W017 사냥꾼의 장궁 ──

        [Test]
        public void HunterLongbow_ArrowPiercesAndMarks()
        {
            var field = new FakeField();
            WeaponTarget first = field.Add(3f, 0f);
            WeaponTarget second = field.Add(5f, 0f);

            Throw(field, "W017", WeaponStage.Base);
            field.Run(1f);

            Assert.That(field.HitsOn(first), Is.EqualTo(1));
            Assert.That(field.HitsOn(second), Is.EqualTo(1));
            Assert.That(field.HasZone(WeaponZoneKind.HuntMark), Is.True);
        }

        [Test]
        public void HunterLongbow_Evolved_LoosesThreeArrows()
        {
            var field = new FakeField();

            Throw(field, "W017", WeaponStage.Evolved);
            field.Run(0.5f);

            Assert.That(field.Launched, Is.EqualTo(3));
        }

        [Test]
        public void HunterLongbow_Evolved_ArrowsChaseTheMark()
        {
            var field = new FakeField();
            var aside = new CombatVector(6f, 2f);
            WeaponTarget prey = field.Add(aside.X, aside.Z);
            Throw(field, "W017", WeaponStage.Base, aside);
            field.Run(1f);
            Assert.That(field.HitsOn(prey), Is.EqualTo(1));

            Throw(field, "W017", WeaponStage.Evolved);
            field.Run(1.5f);

            Assert.That(field.HitsOn(prey), Is.GreaterThanOrEqualTo(2), "정면으로 쏴도 표식으로 휜다");
        }

        [Test]
        public void HunterLongbow_Awakened_ArrowRainFallsOnEveryMarkedEnemy()
        {
            var field = new FakeField();
            var north = new CombatVector(0f, 5f);
            var south = new CombatVector(0f, -5f);
            WeaponTarget a = field.Add(north.X, north.Z);
            WeaponTarget b = field.Add(south.X, south.Z);
            Throw(field, "W017", WeaponStage.Base, north);
            Throw(field, "W017", WeaponStage.Base, south);
            field.Run(1f);

            Throw(field, "W017", WeaponStage.Awakened);
            field.Run(1f);

            Assert.That(field.HitsOn(a), Is.GreaterThanOrEqualTo(2));
            Assert.That(field.HitsOn(b), Is.GreaterThanOrEqualTo(2));
        }

        // ── W018 곰왕의 건틀릿 ──

        [Test]
        public void BearKingGauntlets_ThirdBlowSlamsAShockwave()
        {
            var field = new FakeField();
            WeaponTarget aside = field.Add(1.5f, 1.8f);

            Swing(field, "W018", WeaponStage.Base, times: 2);
            Assert.That(field.HitsOn(aside), Is.EqualTo(0));

            Swing(field, "W018", WeaponStage.Base);
            Assert.That(field.HitsOn(aside), Is.EqualTo(1));
        }

        [Test]
        public void BearKingGauntlets_Evolved_WiderSlam_AndTheRoarStaggers()
        {
            var plain = new FakeField();
            WeaponTarget plainFar = plain.Add(3f, 3f);
            Swing(plain, "W018", WeaponStage.Base, times: 3);

            var field = new FakeField();
            WeaponTarget far = field.Add(3f, 3f);
            Swing(field, "W018", WeaponStage.Evolved, times: 3);

            Assert.That(plain.HitsOn(plainFar), Is.EqualTo(0));
            Assert.That(field.HitsOn(far), Is.EqualTo(1));
            Assert.That(far.Brain.Status.IsStaggered, Is.True);
        }

        [Test]
        public void BearKingGauntlets_Awakened_GhostBearFollowsEveryBlow()
        {
            var field = new FakeField();
            WeaponTarget far = field.Add(4f, 2f);

            Swing(field, "W018", WeaponStage.Awakened);
            field.Run(0.5f);

            Assert.That(field.HitsOn(far), Is.GreaterThanOrEqualTo(1));
        }

        // ── W019 세계수의 지팡이 ──

        [Test]
        public void WorldTreeStaff_RootSpearsRiseInALine()
        {
            var field = new FakeField();
            WeaponTarget beside = field.Add(4f, 0.9f);

            Throw(field, "W019", WeaponStage.Base);
            field.Run(0.6f);

            Assert.That(field.HitsOn(beside), Is.GreaterThanOrEqualTo(1));
            Assert.That(beside.Brain.Status.IsRooted, Is.True);
        }

        [Test]
        public void WorldTreeStaff_Evolved_RootsSpreadInThreeLines()
        {
            var aside = new CombatVector(4.5f, 2.1f);
            var plain = new FakeField();
            WeaponTarget plainAside = plain.Add(aside.X, aside.Z);
            Throw(plain, "W019", WeaponStage.Base);
            plain.Run(1f);

            var field = new FakeField();
            WeaponTarget target = field.Add(aside.X, aside.Z);
            Throw(field, "W019", WeaponStage.Evolved);
            field.Run(1f);

            Assert.That(plain.HitsOn(plainAside), Is.EqualTo(0));
            Assert.That(field.HitsOn(target), Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void WorldTreeStaff_Awakened_GreatTreeRootsEveryoneAroundIt()
        {
            float end = WeaponCatalog.ById("W019").Range;
            var field = new FakeField();
            WeaponTarget off = field.Add(end - 2f, 6f);

            Throw(field, "W019", WeaponStage.Awakened);
            field.Run(3f);

            Assert.That(off.Brain.Status.IsRooted, Is.True);
            Assert.That(field.HitsOn(off), Is.GreaterThanOrEqualTo(2), "묶인 채 계속 피해");
        }
    }
}
