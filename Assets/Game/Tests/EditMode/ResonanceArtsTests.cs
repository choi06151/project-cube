using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Resonance;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class ResonanceArtsTests
    {
        private static readonly CombatVector East = new(1f, 0f);

        [Test]
        public void NoResonance_DoesNothing()
        {
            var field = new Field(BiomeKind.Grass);
            WeaponTarget enemy = field.Enemy(1f, 0f);
            field.Attack(enemy);
            field.Arts.Dashed(default);
            field.Run(3f, moving: true);
            Assert.That(field.Arts.Effects, Is.Empty);
            Assert.That(field.Strikes, Is.Empty);
            Assert.That(field.Arts.Tempo, Is.EqualTo(1f));
            Assert.That(field.Arts.TryCocoon(), Is.False);
        }

        [Test]
        public void Grass_RunningQuickens_AndStandingSlowsAgain()
        {
            Field field = Field.Pure(BiomeKind.Grass);
            field.Run(3f, moving: true);
            Assert.That(field.Arts.Tempo, Is.EqualTo(1.5f).Within(0.001f));
            field.Run(5f);
            Assert.That(field.Arts.Tempo, Is.EqualTo(1f).Within(0.001f));

            Field partial = Field.Partial(BiomeKind.Grass);
            partial.Run(3f, moving: true);
            Assert.That(partial.Arts.Tempo, Is.EqualTo(1.2f).Within(0.001f));
        }

        [Test]
        public void Grass_DashLeavesAWhirlwind_ThatKeepsCutting()
        {
            Field field = Field.Pure(BiomeKind.Grass);
            WeaponTarget enemy = field.Enemy(0.8f, 0f);
            field.Run(0.1f);
            field.Arts.Dashed(default);
            field.Run(1f);
            Assert.That(field.Count(ResonanceEffectKind.Whirlwind), Is.EqualTo(1));
            Assert.That(field.HitsOn(enemy), Is.GreaterThanOrEqualTo(2));
            field.Run(3f);
            Assert.That(field.Count(ResonanceEffectKind.Whirlwind), Is.EqualTo(0));

            Field partial = Field.Partial(BiomeKind.Grass);
            partial.Run(0.1f);
            partial.Arts.Dashed(default);
            partial.Run(0.1f);
            Assert.That(partial.Count(ResonanceEffectKind.Whirlwind), Is.EqualTo(0));
        }

        [Test]
        public void Forest_WolfBites_OnlyMarkedEnemies()
        {
            Field field = Field.Pure(BiomeKind.Forest);
            WeaponTarget marked = field.Enemy(1f, 0f);
            WeaponTarget other = field.Enemy(-1f, 0f);
            field.Run(0.1f);
            field.Arts.Mark(marked.Id);
            Assert.That(field.Arts.IsMarked(marked.Id), Is.True);
            field.Attack(other);
            field.Run(0.5f);
            Assert.That(field.Strikes, Is.Empty);
            field.Attack(marked);
            field.Run(0.5f);
            Assert.That(field.HitsOn(marked), Is.EqualTo(1));
            Assert.That(field.HitsOn(other), Is.EqualTo(0));
        }

        [Test]
        public void Forest_KillHides_AndTheNextKillRenewsIt()
        {
            Field field = Field.Pure(BiomeKind.Forest);
            field.Run(0.1f);
            field.Arts.Killed(1);
            Assert.That(field.Arts.IsHidden, Is.True);
            field.Run(2f);
            field.Arts.Killed(2);
            field.Run(2f);
            Assert.That(field.Arts.IsHidden, Is.True);
            field.Run(1f);
            Assert.That(field.Arts.IsHidden, Is.False);

            Field partial = Field.Partial(BiomeKind.Forest);
            partial.Run(0.1f);
            partial.Arts.Killed(1);
            Assert.That(partial.Arts.IsHidden, Is.False);
        }

        [Test]
        public void Snow_AuraSlows_ThenFreezes()
        {
            Field field = Field.Pure(BiomeKind.Snow);
            WeaponTarget near = field.Enemy(2f, 0f);
            WeaponTarget far = field.Enemy(8f, 0f);
            field.Run(0.2f);
            Assert.That(near.Brain.Status.IsSlowed, Is.True);
            Assert.That(near.Brain.Status.IsFrozen, Is.False);
            Assert.That(far.Brain.Status.IsSlowed, Is.False);
            field.Run(2.5f);
            Assert.That(near.Brain.Status.IsFrozen, Is.True);

            Field partial = Field.Partial(BiomeKind.Snow);
            WeaponTarget slowed = partial.Enemy(1f, 0f);
            partial.Run(3f);
            Assert.That(slowed.Brain.Status.IsSlowed, Is.True);
            Assert.That(slowed.Brain.Status.IsFrozen, Is.False);
        }

        [Test]
        public void Snow_HittingAFrozenEnemy_FreezesThoseAround_ButNotForever()
        {
            Field field = Field.Pure(BiomeKind.Snow);
            WeaponTarget frozen = field.Enemy(6f, 0f);
            WeaponTarget beside = field.Enemy(7f, 0f);
            field.Run(0.1f);
            field.Arts.Hit(frozen, wasFrozen: true);
            field.Run(0.1f);
            Assert.That(beside.Brain.Status.IsFrozen, Is.True);
            Assert.That(field.HitsOn(beside), Is.EqualTo(1));
            Assert.That(field.HitsOn(frozen), Is.EqualTo(0));

            // 녹은 직후에는 파편에 다시 얼지 않는다.
            beside.Brain.Status.ClearFreeze();
            field.Arts.Hit(frozen, wasFrozen: true);
            field.Run(0.1f);
            Assert.That(beside.Brain.Status.IsFrozen, Is.False);
        }

        [Test]
        public void Ice_CloneCopiesOneAttack_ThenShatters()
        {
            Field field = Field.Pure(BiomeKind.Ice);
            WeaponTarget enemy = field.Enemy(1.2f, 0f);
            field.Run(0.1f);
            field.Arts.Dashed(default);
            field.Run(0.5f);
            Assert.That(field.Count(ResonanceEffectKind.IceClone), Is.EqualTo(1));
            Assert.That(field.Strikes, Is.Empty);
            field.Arts.Attacked(East);
            field.Run(0.2f);
            Assert.That(field.HitsOn(enemy), Is.EqualTo(1));
            Assert.That(field.Count(ResonanceEffectKind.IceClone), Is.EqualTo(0));
            field.Arts.Attacked(East);
            field.Run(0.2f);
            Assert.That(field.HitsOn(enemy), Is.EqualTo(1));
        }

        [Test]
        public void Ice_KeepsThreeClones_AndPartialOnlyOneEveryFiveSeconds()
        {
            Field field = Field.Pure(BiomeKind.Ice);
            Field partial = Field.Partial(BiomeKind.Ice);
            field.Run(0.1f);
            partial.Run(0.1f);
            for (int i = 0; i < 5; i++)
            {
                field.Arts.Dashed(new CombatVector(i, 0f));
                partial.Arts.Dashed(new CombatVector(i, 0f));
                field.Run(0.1f);
                partial.Run(0.1f);
            }

            Assert.That(field.Count(ResonanceEffectKind.IceClone), Is.EqualTo(3));
            Assert.That(partial.Count(ResonanceEffectKind.IceClone), Is.EqualTo(1));
        }

        [Test]
        public void Volcano_BombsFallOnlyInCombat_BurnAndLeaveFire()
        {
            Field quiet = Field.Pure(BiomeKind.Volcano);
            quiet.Run(5f);
            Assert.That(quiet.Impacts, Is.Empty);

            Field field = Field.Pure(BiomeKind.Volcano);
            WeaponTarget enemy = field.Enemy(3f, 0f);
            field.Run(3f);
            Assert.That(field.HitsOn(enemy), Is.GreaterThan(0));
            Assert.That(enemy.Brain.Status.IsBurning, Is.True);
            Assert.That(field.Count(ResonanceEffectKind.FirePatch), Is.GreaterThan(0));
        }

        [Test]
        public void Volcano_StandingInFire_HitsHarder()
        {
            Field field = Field.Pure(BiomeKind.Volcano);
            field.Run(0.1f);
            Assert.That(field.Arts.DamageScale, Is.EqualTo(1f));
            field.Run(0.1f, onFire: true);
            Assert.That(field.Arts.DamageScale, Is.EqualTo(1.5f));

            field.Enemy(3f, 0f);
            field.Run(3f);
            field.Owner = field.First(ResonanceEffectKind.FirePatch).Position;
            field.Run(0.02f);
            Assert.That(field.Arts.DamageScale, Is.EqualTo(1.5f));
        }

        [Test]
        public void Lake_CloudWets_AndEveryAttackSendsARipple()
        {
            Field field = Field.Pure(BiomeKind.Lake);
            WeaponTarget enemy = field.Enemy(2.5f, 0f);
            field.Run(0.1f);
            Assert.That(enemy.Brain.Status.IsWet, Is.True);
            Assert.That(field.Strikes, Is.Empty);
            field.Arts.Attacked(East);
            field.Run(1f);
            Assert.That(field.HitsOn(enemy), Is.EqualTo(1));

            Field partial = Field.Partial(BiomeKind.Lake);
            WeaponTarget wet = partial.Enemy(1.5f, 0f);
            partial.Run(0.1f);
            partial.Arts.Attacked(East);
            partial.Run(1f);
            Assert.That(wet.Brain.Status.IsWet, Is.True);
            Assert.That(partial.Strikes, Is.Empty);
        }

        [Test]
        public void Desert_GuardsFight_TwoWhenPure_OneWhenPartial()
        {
            Field field = Field.Pure(BiomeKind.Desert);
            Field partial = Field.Partial(BiomeKind.Desert);
            WeaponTarget enemy = field.Enemy(3f, 0f);
            field.Run(3f);
            partial.Run(0.1f);
            Assert.That(field.Count(ResonanceEffectKind.SandGuard), Is.EqualTo(2));
            Assert.That(partial.Count(ResonanceEffectKind.SandGuard), Is.EqualTo(1));
            Assert.That(field.HitsOn(enemy), Is.GreaterThan(1));
        }

        [Test]
        public void Desert_PulledEnemies_TakeHalfAgain_ForAWhile()
        {
            Field field = Field.Pure(BiomeKind.Desert);
            field.Run(0.1f);
            field.Arts.Expose(7);
            Assert.That(field.Arts.DamageTaken(7), Is.EqualTo(1.5f));
            Assert.That(field.Arts.DamageTaken(8), Is.EqualTo(1f));
            field.Run(6f);
            Assert.That(field.Arts.DamageTaken(7), Is.EqualTo(1f));

            Field partial = Field.Partial(BiomeKind.Desert);
            partial.Run(0.1f);
            partial.Arts.Expose(7);
            Assert.That(partial.Arts.DamageTaken(7), Is.EqualTo(1f));
        }

        [Test]
        public void Crystal_BeamsBurnEveryoneOnTheLine()
        {
            Field field = Field.Pure(BiomeKind.Crystal);
            WeaponTarget hit = field.Enemy(4f, 0f);
            WeaponTarget between = field.Enemy(2f, 0f);
            WeaponTarget aside = field.Enemy(2f, 3f);
            field.Run(0.1f);
            field.Attack(hit);
            field.Run(1.2f);
            Assert.That(field.HitsOn(between), Is.GreaterThanOrEqualTo(2));
            Assert.That(field.HitsOn(aside), Is.EqualTo(0));
            field.Run(6f);
            int after = field.Strikes.Count;
            field.Run(1f);
            Assert.That(field.Strikes.Count, Is.EqualTo(after));
        }

        [Test]
        public void Crystal_KeepsFewNodes()
        {
            Field field = Field.Pure(BiomeKind.Crystal);
            Field partial = Field.Partial(BiomeKind.Crystal);
            field.Run(0.1f);
            partial.Run(0.1f);
            for (int i = 0; i < 8; i++)
            {
                field.Attack(field.Enemy(i * 1.5f, 2f));
                partial.Attack(partial.Enemy(i * 1.5f, 2f));
                field.Run(0.05f);
                partial.Run(0.05f);
            }

            Assert.That(field.Count(ResonanceEffectKind.StarNode), Is.EqualTo(6));
            Assert.That(partial.Count(ResonanceEffectKind.StarNode), Is.EqualTo(2));
        }

        [Test]
        public void Mushroom_StepsPoison_UpToACap()
        {
            Field field = Field.Pure(BiomeKind.Mushroom);
            WeaponTarget enemy = field.Enemy(0.3f, 0f);
            field.Run(20f, moving: true);
            Assert.That(enemy.Brain.Status.PoisonStacks, Is.EqualTo(5));

            Field standing = Field.Pure(BiomeKind.Mushroom);
            standing.Run(3f);
            Assert.That(standing.Count(ResonanceEffectKind.Mycelium), Is.EqualTo(0));
        }

        [Test]
        public void Mushroom_CocoonSavesOncePerRun()
        {
            Field field = Field.Pure(BiomeKind.Mushroom);
            WeaponTarget enemy = field.Enemy(2f, 0f);
            field.Run(0.1f);
            Assert.That(field.Arts.TryCocoon(), Is.True);
            Assert.That(field.Arts.IsCocooned, Is.True);
            field.Run(2f);
            Assert.That(field.Arts.IsCocooned, Is.False);
            Assert.That(enemy.Brain.Status.IsPoisoned, Is.True);

            // 판이 이어지는 동안은 치우거나 다시 끼워도 돌아오지 않는다.
            field.Arts.Clear();
            Assert.That(field.Arts.TryCocoon(), Is.False);
            field.Arts.ResetRun();
            Assert.That(field.Arts.TryCocoon(), Is.True);

            Field partial = Field.Partial(BiomeKind.Mushroom);
            Assert.That(partial.Arts.TryCocoon(), Is.False);
        }

        [Test]
        public void Chaos_CyclesTheThreeBiomes_AndOverloadsOnTheSecond()
        {
            var field = new Field(BiomeKind.Volcano, BiomeKind.Lake, BiomeKind.Mushroom);
            WeaponTarget enemy = field.Enemy(1f, 0f);
            WeaponTarget beside = field.Enemy(2f, 0f);
            field.Run(0.1f);
            field.Attack(enemy);
            field.Run(0.1f);
            Assert.That(enemy.Brain.Status.IsBurning, Is.True);
            Assert.That(enemy.Brain.Status.IsWet, Is.False);
            Assert.That(field.Strikes, Is.Empty);
            field.Attack(enemy);
            field.Run(0.1f);
            Assert.That(enemy.Brain.Status.IsWet, Is.True);
            Assert.That(field.HitsOn(enemy), Is.EqualTo(1));
            Assert.That(field.HitsOn(beside), Is.EqualTo(1));

            // 바로 다음 타격으로는 다시 터지지 않는다.
            field.Attack(enemy);
            field.Run(0.1f);
            Assert.That(enemy.Brain.Status.IsPoisoned, Is.True);
            Assert.That(field.HitsOn(enemy), Is.EqualTo(1));
        }

        [Test]
        public void Chaos_AnyThreeBiomes_Overload()
        {
            for (int a = 0; a < BiomeMap.BiomeCount; a++)
            {
                for (int b = 0; b < BiomeMap.BiomeCount; b++)
                {
                    if (a == b)
                    {
                        continue;
                    }

                    int c = 0;
                    while (c == a || c == b)
                    {
                        c++;
                    }

                    var field = new Field((BiomeKind)a, (BiomeKind)b, (BiomeKind)c);
                    WeaponTarget enemy = field.Enemy(1f, 0f);
                    field.Run(0.1f);
                    field.Attack(enemy);
                    field.Attack(enemy);
                    field.Run(0.1f);
                    Assert.That(field.HitsOn(enemy), Is.EqualTo(1), $"{(BiomeKind)a} + {(BiomeKind)b}");
                }
            }
        }

        [Test]
        public void ChangingParts_DropsWhatTheOldResonanceLeft()
        {
            Field field = Field.Pure(BiomeKind.Desert);
            field.Run(0.5f);
            Assert.That(field.Count(ResonanceEffectKind.SandGuard), Is.EqualTo(2));
            field.Core.Equip(TriCoreFace.Mobility, BiomeKind.Lake);
            field.Core.Equip(TriCoreFace.Skill, BiomeKind.Snow);
            field.Run(0.1f);
            Assert.That(field.Count(ResonanceEffectKind.SandGuard), Is.EqualTo(0));
        }

        private sealed class Field : IResonanceField
        {
            private readonly List<WeaponTarget> _all = new();
            private readonly List<WeaponTarget> _alive = new();

            public Field(params BiomeKind[] parts)
            {
                for (int i = 0; i < parts.Length; i++)
                {
                    Core.Equip((TriCoreFace)i, parts[i]);
                }

                Arts = new ResonanceArts(this, Core);
            }

            public TriCore Core { get; } = new();

            public ResonanceArts Arts { get; }

            public CombatVector Owner { get; set; }

            public int AttackDamage => 4;

            public List<int> Strikes { get; } = new();

            public List<ResonanceEffectKind> Impacts { get; } = new();

            public IReadOnlyList<WeaponTarget> Targets
            {
                get
                {
                    _alive.Clear();
                    foreach (WeaponTarget target in _all)
                    {
                        if (!target.Brain.Health.IsDead)
                        {
                            _alive.Add(target);
                        }
                    }

                    return _alive;
                }
            }

            public static Field Pure(BiomeKind biome) => new(biome, biome, biome);

            public static Field Partial(BiomeKind biome) => new(biome, biome);

            public WeaponTarget Enemy(float x, float z)
            {
                var stats = new EnemyStats { MaxHealth = 100000, KnockbackDistance = 0f };
                var brain = new EnemyBrain(stats, new GlideMovement(), new LeapAttack(), new CombatVector(x, z));
                var target = new WeaponTarget(_all.Count + 1, brain, 0.4f);
                _all.Add(target);
                return target;
            }

            public void Attack(WeaponTarget target)
            {
                Arts.Attacked(East);
                Arts.Hit(target, target.Brain.Status.IsFrozen);
            }

            public void StrikeByResonance(WeaponTarget target, int damage, CombatVector from)
            {
                target.Brain.TakeDamage(damage, from);
                Strikes.Add(target.Id);
            }

            public void StrikeOthersByResonance(CombatVector at, float radius, int damage)
            {
            }

            public void Impact(ResonanceEffectKind kind, CombatVector at) => Impacts.Add(kind);

            public int HitsOn(WeaponTarget target) => Strikes.FindAll(id => id == target.Id).Count;

            public void Run(float seconds, bool moving = false, bool onFire = false)
            {
                const float Step = 1f / 60f;
                for (int i = 0; i < (int)System.Math.Ceiling(seconds / Step); i++)
                {
                    Arts.Tick(Step, Owner, East, moving, onFire);
                }
            }

            public int Count(ResonanceEffectKind kind)
            {
                int count = 0;
                foreach (ResonanceEffect effect in Arts.Effects)
                {
                    count += effect.Kind == kind ? 1 : 0;
                }

                return count;
            }

            public ResonanceEffect First(ResonanceEffectKind kind)
            {
                foreach (ResonanceEffect effect in Arts.Effects)
                {
                    if (effect.Kind == kind)
                    {
                        return effect;
                    }
                }

                return null;
            }
        }
    }
}
