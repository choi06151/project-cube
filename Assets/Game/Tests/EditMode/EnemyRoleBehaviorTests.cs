using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 역할 고유 행동(docs/design/적-도감-개편.md): 사수의 연발·방사 사격, 돌격이 벽에 박으면 비틀거림.
    /// </summary>
    public class EnemyRoleBehaviorTests
    {
        private const float Step = 1f / 60f;

        private static readonly CombatVector Target = new CombatVector(3f, 0f);

        [Test]
        public void Volley_FiresEveryShot_SpacedByInterval_AllAlongTheLockedDirection()
        {
            var attack = new VolleyShot(triggerRange: 5f, speed: 7f, range: 6f, radius: 0.2f, shots: 3, interval: 0.2f, spreadDegrees: 0f);
            EnemyBrain brain = Shooter(attack);

            List<(float Time, Projectile Shot)> shots = RunOneAttack(brain);

            Assert.AreEqual(3, shots.Count);
            Assert.AreEqual(0.2f, shots[1].Time - shots[0].Time, Step * 1.5f);
            Assert.AreEqual(0.2f, shots[2].Time - shots[1].Time, Step * 1.5f);
            foreach ((float _, Projectile shot) in shots)
            {
                Assert.AreEqual(1f, shot.Direction.X, 0.001f);
                Assert.AreEqual(0f, shot.Direction.Z, 0.001f);
            }
        }

        [Test]
        public void Fan_SpreadsShotsEvenlyAroundTheLockedDirection()
        {
            var attack = new VolleyShot(5f, 7f, 6f, 0.2f, shots: 3, interval: 0f, spreadDegrees: 40f);
            EnemyBrain brain = Shooter(attack);

            List<(float Time, Projectile Shot)> shots = RunOneAttack(brain);

            Assert.AreEqual(3, shots.Count);
            Assert.AreEqual(shots[0].Time, shots[2].Time, 0.0001f, "간격 0 이면 한꺼번에 나간다");
            Assert.AreEqual(-20f, AngleOf(shots[0].Shot.Direction), 0.5f);
            Assert.AreEqual(0f, AngleOf(shots[1].Shot.Direction), 0.5f);
            Assert.AreEqual(20f, AngleOf(shots[2].Shot.Direction), 0.5f);
        }

        [Test]
        public void Radial_CoversTheFullCircle_WithoutDoublingTheFirstDirection()
        {
            var attack = new VolleyShot(5f, 7f, 6f, 0.2f, shots: 8, interval: 0f, spreadDegrees: 360f);
            EnemyBrain brain = Shooter(attack);

            List<(float Time, Projectile Shot)> shots = RunOneAttack(brain);

            Assert.AreEqual(8, shots.Count);
            var angles = new HashSet<int>();
            foreach ((float _, Projectile shot) in shots)
            {
                angles.Add((int)Math.Round((AngleOf(shot.Direction) + 360f) % 360f / 45f) % 8);
            }

            Assert.AreEqual(8, angles.Count, "여덟 방향이 모두 달라야 한다");
        }

        [Test]
        public void Volley_HurtsAStandingTargetOnlyOnce_TheOtherShotsVanishOnContact()
        {
            // 기존 규칙 "공격당 대상 하나에 한 번 타격"을 연발에도 지킨다. 서 있기만 해도 세 번 맞지는 않는다.
            var attack = new VolleyShot(5f, 7f, 6f, 0.2f, shots: 3, interval: 0.15f, spreadDegrees: 0f);
            EnemyBrain brain = Shooter(attack);
            RunUntil(brain, EnemyPhase.Telegraph);
            var flying = new List<Projectile>();
            int hits = 0;
            for (int i = 0; i < 60 * 4; i++)
            {
                brain.Tick(Step, Target);
                while (brain.TryTakeShot(out Projectile shot))
                {
                    flying.Add(shot);
                }

                foreach (Projectile shot in flying)
                {
                    shot.Tick(Step);
                    if (shot.TryHit(Target, 0.35f))
                    {
                        hits++;
                    }
                }

                if (brain.Phase == EnemyPhase.Recover)
                {
                    break;
                }
            }

            for (int i = 0; i < 120; i++)
            {
                foreach (Projectile shot in flying)
                {
                    shot.Tick(Step);
                    hits += shot.TryHit(Target, 0.35f) ? 1 : 0;
                }
            }

            Assert.AreEqual(3, flying.Count);
            Assert.AreEqual(1, hits);
            foreach (Projectile shot in flying)
            {
                Assert.IsTrue(shot.Expired, "닿은 탄은 다치게 하지 않아도 사라진다");
            }
        }

        [Test]
        public void SeparateAttacks_EachHurtAgain()
        {
            var first = new Projectile(default, new CombatVector(1f, 0f), 7f, 6f, 0.2f);
            var second = new Projectile(default, new CombatVector(1f, 0f), 7f, 6f, 0.2f);
            first.JoinVolley(new VolleyToken());
            second.JoinVolley(new VolleyToken());
            int hits = 0;
            for (int i = 0; i < 120; i++)
            {
                first.Tick(Step);
                second.Tick(Step);
                hits += first.TryHit(Target, 0.35f) ? 1 : 0;
                hits += second.TryHit(Target, 0.35f) ? 1 : 0;
            }

            Assert.AreEqual(2, hits);
        }

        [Test]
        public void Volley_KilledMidway_FiresNoMore()
        {
            var attack = new VolleyShot(5f, 7f, 6f, 0.2f, shots: 3, interval: 0.3f, spreadDegrees: 0f);
            EnemyBrain brain = Shooter(attack);
            RunUntil(brain, EnemyPhase.Attack);
            Assert.IsTrue(brain.TryTakeShot(out _));

            brain.TakeDamage(999);
            int extra = 0;
            for (int i = 0; i < 120; i++)
            {
                brain.Tick(Step, Target);
                while (brain.TryTakeShot(out _))
                {
                    extra++;
                }
            }

            Assert.AreEqual(0, extra);
        }

        [Test]
        public void Charger_StoppedByWallMidCharge_StaggersForWallStunSeconds_ThenRecovers()
        {
            EnemyKind ram = EnemyCatalog.BySlug("gale_ram");
            EnemyStats stats = ram.CreateStats();
            Assert.Greater(stats.WallStunSeconds, 1f, "벽에 박으면 한참 비틀거린다");
            var brain = new EnemyBrain(stats, ram.CreateMovement(), ram.CreateAttack(), default, 1);
            RunUntil(brain, EnemyPhase.Attack);
            brain.Tick(Step, Target);
            CombatVector wall = brain.Position;

            brain.StopAtWall(wall);

            Assert.IsTrue(brain.Status.IsStaggered);
            Assert.IsTrue(brain.HitWall);
            Assert.AreEqual(EnemyPhase.Recover, brain.Phase);
            Assert.AreEqual(stats.WallStunSeconds, brain.Status.StaggerRemaining, 0.001f);

            float waited = 0f;
            while (brain.Phase == EnemyPhase.Recover && waited < 10f)
            {
                brain.Tick(Step, Target);
                waited += Step;
                Assert.AreEqual(wall.X, brain.Position.X, 0.0001f, "박힌 동안은 움직이지 않는다");
            }

            Assert.AreEqual(stats.WallStunSeconds + stats.RecoverSeconds, waited, 0.1f);
            Assert.IsFalse(brain.HitWall, "다음 행동을 시작하면 표시가 꺼진다");
        }

        [Test]
        public void StopAtWall_OutsideACharge_DoesNotStagger()
        {
            EnemyKind ram = EnemyCatalog.BySlug("gale_ram");
            var brain = new EnemyBrain(ram.CreateStats(), ram.CreateMovement(), ram.CreateAttack(), default, 1);
            brain.Tick(Step, new CombatVector(4.9f, 0f));
            Assert.AreEqual(EnemyPhase.Approach, brain.Phase);

            brain.StopAtWall(brain.Position);

            Assert.IsFalse(brain.Status.IsStaggered);
            Assert.IsFalse(brain.HitWall);
        }

        [Test]
        public void Catalog_ShootersUseTheirSignatureVolleys()
        {
            Assert.AreEqual(3, ShotsPerAttack("sunflower_archer"), "씨앗 세 발을 연달아");
            Assert.AreEqual(3, ShotsPerAttack("baby_mammoth"), "눈덩이 세 발");
            Assert.AreEqual(8, ShotsPerAttack("cactus_archer"), "가시를 여덟 방향으로");
            Assert.AreEqual(6, ShotsPerAttack("snow_jelly"), "얼음 탄환을 사방으로");
            Assert.AreEqual(1, ShotsPerAttack("pinecone_owl"));
        }

        [Test]
        public void Catalog_OnlyChargersStaggerOnWalls()
        {
            foreach (EnemyKind kind in EnemyCatalog.All)
            {
                float stun = kind.CreateStats().WallStunSeconds;
                if (kind.Role == EnemyRole.Charger)
                {
                    Assert.Greater(stun, 0f, kind.Name);
                }
                else
                {
                    Assert.AreEqual(0f, stun, kind.Name);
                }
            }
        }

        private static int ShotsPerAttack(string slug)
        {
            EnemyKind kind = EnemyCatalog.BySlug(slug);
            var brain = new EnemyBrain(kind.CreateStats(), kind.CreateMovement(), kind.CreateAttack(), default, 1);
            return RunOneAttack(brain).Count;
        }

        private static EnemyBrain Shooter(IEnemyAttack attack)
        {
            return new EnemyBrain(new EnemyStats(), new RootedMovement(), attack, default, 1);
        }

        private static void RunUntil(EnemyBrain brain, EnemyPhase phase)
        {
            for (int i = 0; i < 60 * 10 && brain.Phase != phase; i++)
            {
                brain.Tick(Step, Target);
            }

            Assert.AreEqual(phase, brain.Phase);
        }

        // 첫 공격의 예고부터 회복이 끝날 때까지 나온 탄과 나온 시각.
        private static List<(float Time, Projectile Shot)> RunOneAttack(EnemyBrain brain)
        {
            var shots = new List<(float, Projectile)>();
            RunUntil(brain, EnemyPhase.Telegraph);
            float time = 0f;
            bool attacked = false;
            for (int i = 0; i < 60 * 10; i++)
            {
                brain.Tick(Step, Target);
                time += Step;
                while (brain.TryTakeShot(out Projectile shot))
                {
                    shots.Add((time, shot));
                }

                attacked |= brain.Phase == EnemyPhase.Attack || brain.Phase == EnemyPhase.Recover;
                if (attacked && brain.Phase != EnemyPhase.Attack && brain.Phase != EnemyPhase.Recover)
                {
                    break;
                }
            }

            return shots;
        }

        private static float AngleOf(CombatVector direction)
        {
            return (float)(Math.Atan2(direction.Z, direction.X) * 180.0 / Math.PI);
        }
    }
}
