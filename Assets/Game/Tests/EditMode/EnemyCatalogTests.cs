using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 일반 적 개편판 명단(docs/design/적-도감-개편.md): 9군계 × 역할 4종 = 36종.
    /// 역할이 같으면 대응법이 같아야 하므로 역할별 수치 관계를 고정한다.
    /// </summary>
    public class EnemyCatalogTests
    {
        private static readonly EnemyRole[] Roles = { EnemyRole.Swarm, EnemyRole.Charger, EnemyRole.Shooter, EnemyRole.Heavy };

        [Test]
        public void Catalog_HasThirtySixKinds_WithUniqueSlugsAndNames()
        {
            Assert.AreEqual(36, EnemyCatalog.All.Count);

            var slugs = new HashSet<string>();
            var names = new HashSet<string>();
            foreach (EnemyKind kind in EnemyCatalog.All)
            {
                Assert.IsTrue(slugs.Add(kind.Slug), $"중복 slug: {kind.Slug}");
                Assert.IsTrue(names.Add(kind.Name), $"중복 이름: {kind.Name}");
            }
        }

        [Test]
        public void EveryBiome_HasExactlyOneKindPerRole()
        {
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                IReadOnlyList<EnemyKind> roster = EnemyCatalog.OfBiome(biome);
                Assert.AreEqual(4, roster.Count, $"{biome}");
                foreach (EnemyRole role in Roles)
                {
                    EnemyKind kind = EnemyCatalog.Of(biome, role);
                    Assert.AreEqual(biome, kind.Biome);
                    Assert.AreEqual(role, kind.Role);
                    CollectionAssert.Contains(roster, kind);
                }
            }
        }

        [Test]
        public void BySlug_FindsKind_AndUnknownIsNull()
        {
            Assert.AreEqual("돌풍 숫양", EnemyCatalog.BySlug("gale_ram").Name);
            Assert.AreEqual(EnemyRole.Heavy, EnemyCatalog.BySlug("yeti").Role);
            Assert.IsNull(EnemyCatalog.BySlug("bison"));
        }

        [Test]
        public void Swarm_IsTheWeakestAndFastest_InItsBiome()
        {
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                EnemyKind swarm = EnemyCatalog.Of(biome, EnemyRole.Swarm);
                foreach (EnemyKind other in EnemyCatalog.OfBiome(biome))
                {
                    if (other == swarm)
                    {
                        continue;
                    }

                    Assert.Less(swarm.MaxHealth, other.MaxHealth, $"{swarm.Name} < {other.Name}");
                    Assert.Less(swarm.Size, other.Size, $"{swarm.Name} < {other.Name}");
                    Assert.GreaterOrEqual(swarm.ApproachSpeed, other.ApproachSpeed, $"{swarm.Name} >= {other.Name}");
                }
            }
        }

        [Test]
        public void Heavy_IsTheToughestBiggestAndHitsHarder()
        {
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                EnemyKind heavy = EnemyCatalog.Of(biome, EnemyRole.Heavy);
                Assert.GreaterOrEqual(heavy.Size, 2f, heavy.Name);
                Assert.Greater(heavy.Damage, 1, heavy.Name);
                foreach (EnemyKind other in EnemyCatalog.OfBiome(biome))
                {
                    if (other != heavy)
                    {
                        Assert.Greater(heavy.MaxHealth, other.MaxHealth * 2, $"{heavy.Name} > {other.Name}");
                        Assert.Greater(heavy.BodyRadius, other.BodyRadius, $"{heavy.Name} > {other.Name}");
                    }
                }
            }
        }

        [Test]
        public void Charger_ChargesFarInAStraightLine_AndRecoversLongerThanItWarns()
        {
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                EnemyKind charger = EnemyCatalog.Of(biome, EnemyRole.Charger);
                EnemyStats stats = charger.CreateStats();
                IEnemyAttack attack = charger.CreateAttack();

                Assert.IsFalse(attack is IProjectileAttack, charger.Name);
                float reach = attack.OffsetAt(new CombatVector(1f, 0f), attack.Duration).Length;
                Assert.GreaterOrEqual(reach, 4.5f, charger.Name);
                Assert.Greater(stats.RecoverSeconds, stats.TelegraphSeconds, $"{charger.Name}: 빗나가면 빈틈이 커야 한다");
            }
        }

        [Test]
        public void Shooter_FiresProjectiles_AndRootedOnesNeverMove()
        {
            int rooted = 0;
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                EnemyKind shooter = EnemyCatalog.Of(biome, EnemyRole.Shooter);
                Assert.IsTrue(shooter.CreateAttack() is IProjectileAttack, shooter.Name);
                if (shooter.Move != EnemyMoveStyle.Rooted)
                {
                    continue;
                }

                rooted++;
                var brain = new EnemyBrain(shooter.CreateStats(), shooter.CreateMovement(), shooter.CreateAttack(), default, 3);
                for (int i = 0; i < 600; i++)
                {
                    brain.Tick(1f / 60f, new CombatVector(1.2f, 0f));
                }

                Assert.AreEqual(0f, brain.Position.Length, 0.0001f, $"{shooter.Name} 은 뿌리 박혀 못 움직인다");
            }

            // 해바라기 사수·선인장 사수·포자 대포는 도감에서 "못 움직인다"고 적었다.
            Assert.GreaterOrEqual(rooted, 3);
            Assert.AreEqual(EnemyMoveStyle.Rooted, EnemyCatalog.BySlug("sunflower_archer").Move);
            Assert.AreEqual(EnemyMoveStyle.Rooted, EnemyCatalog.BySlug("cactus_archer").Move);
            Assert.AreEqual(EnemyMoveStyle.Rooted, EnemyCatalog.BySlug("spore_cannon").Move);
        }

        [Test]
        public void EveryKind_BuildsABrainThatAttacksATargetStandingInReach()
        {
            foreach (EnemyKind kind in EnemyCatalog.All)
            {
                EnemyStats stats = kind.CreateStats();
                Assert.AreEqual(kind.MaxHealth, stats.MaxHealth, kind.Name);
                Assert.AreEqual(kind.Damage, stats.Damage, kind.Name);

                var brain = new EnemyBrain(stats, kind.CreateMovement(), kind.CreateAttack(), default, 1);
                var target = new CombatVector(1.5f, 0f);
                bool attacked = false;
                for (int i = 0; i < 60 * 8 && !attacked; i++)
                {
                    brain.Tick(1f / 60f, target);
                    attacked = brain.Phase == EnemyPhase.Attack;
                }

                Assert.IsTrue(attacked, $"{kind.Name} 이(가) 8초 안에 공격하지 않았다");
            }
        }
    }
}
