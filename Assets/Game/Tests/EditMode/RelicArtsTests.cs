using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Inventory;
using CUBE.Relics;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class RelicArtsTests
    {
        private static readonly CombatVector East = new(1f, 0f);

        [Test]
        public void NoRelics_DoNothing()
        {
            var field = new Field();
            WeaponTarget enemy = field.Enemy(2f, 0f);
            field.Arts.Hit(enemy, 10);
            field.Arts.SpecialUsed();
            field.Run(6f);

            Assert.That(field.Strikes, Is.Empty);
            Assert.That(field.Arts.Effects, Is.Empty);
        }

        [Test]
        public void MeteorChart_DropsFiveMeteors_OnEveryHit()
        {
            var field = new Field(RelicCatalog.MeteorChart);
            WeaponTarget enemy = field.Enemy(2f, 0f);

            field.Arts.Hit(enemy, 10);
            field.Run(0.02f);
            Assert.That(field.Count(RelicEffectKind.Meteor), Is.EqualTo(5));

            field.Run(2f);
            Assert.That(field.Count(RelicEffectKind.Meteor), Is.EqualTo(0));
            Assert.That(field.DamageOf(RelicCatalog.MeteorChart), Is.GreaterThan(0));
        }

        [Test]
        public void MeteorChart_ItsOwnDamage_DoesNotCallMoreMeteors()
        {
            var field = new Field(RelicCatalog.MeteorChart);
            field.Arts.Hit(field.Enemy(2f, 0f), 10);
            field.Run(2f);
            int landed = field.Impacts[RelicEffectKind.MeteorBurst];
            field.Run(3f);

            Assert.That(landed, Is.EqualTo(5));
            Assert.That(field.Impacts[RelicEffectKind.MeteorBurst], Is.EqualTo(5));
        }

        [Test]
        public void MeteorChart_AlsoAnswersHitsOnBosses()
        {
            var field = new Field(RelicCatalog.MeteorChart);
            field.Arts.OtherHit(new CombatVector(3f, 0f), 10);
            field.Run(2f);
            Assert.That(field.OtherDamage, Is.GreaterThan(0));
        }

        [Test]
        public void FallingMoon_NeedsTenHits()
        {
            var field = new Field(RelicCatalog.FallingMoon);
            WeaponTarget enemy = field.Enemy(3f, 0f);
            for (int i = 0; i < 9; i++)
            {
                field.Arts.Hit(enemy, 1);
            }

            field.Run(0.05f);
            Assert.That(field.Count(RelicEffectKind.Moon), Is.EqualTo(0));

            field.Arts.Hit(enemy, 1);
            field.Run(0.05f);
            Assert.That(field.Count(RelicEffectKind.Moon), Is.EqualTo(1));

            field.Run(2f);
            Assert.That(field.DamageOf(RelicCatalog.FallingMoon), Is.GreaterThanOrEqualTo(field.AttackDamage * 5));
        }

        [Test]
        public void FallingMoon_FallsInFront_OnSpecial()
        {
            var field = new Field(RelicCatalog.FallingMoon);
            field.Arts.SpecialUsed();
            field.Run(0.05f);

            RelicEffect moon = field.First(RelicEffectKind.Moon);
            Assert.That(moon, Is.Not.Null);
            Assert.That(moon.Position.X, Is.GreaterThan(1f));
            Assert.That(moon.Position.Z, Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void ThousandCuts_BurstOnTheTenth_ForAllTheDamageSoFar()
        {
            var field = new Field(RelicCatalog.ThousandCuts);
            WeaponTarget enemy = field.Enemy(2f, 0f);
            WeaponTarget near = field.Enemy(2.8f, 0f);
            for (int i = 0; i < 9; i++)
            {
                field.Arts.Hit(enemy, 3);
            }

            field.Run(0.5f);
            Assert.That(field.Arts.CutsOn(enemy.Id), Is.EqualTo(9));
            Assert.That(field.Strikes, Is.Empty);

            field.Arts.Hit(enemy, 3);
            field.Run(0.5f);
            Assert.That(field.Arts.CutsOn(enemy.Id), Is.EqualTo(0));
            Assert.That(field.DamageTo(enemy), Is.EqualTo(30));
            Assert.That(field.DamageTo(near), Is.EqualTo(30));
        }

        [Test]
        public void HeavenWrath_StrikesEveryAfflictedEnemy_AndOnlyThem()
        {
            var field = new Field(RelicCatalog.HeavenWrath);
            WeaponTarget burning = field.Enemy(4f, 0f);
            WeaponTarget frozen = field.Enemy(-4f, 0f);
            WeaponTarget clean = field.Enemy(0f, 5f);
            burning.Brain.Status.ApplyBurn(60f);
            frozen.Brain.Status.ApplyFreeze(60f);

            field.Run(3.8f);
            Assert.That(field.Strikes, Is.Empty);
            field.Run(0.6f);
            Assert.That(field.DamageTo(burning), Is.GreaterThan(0));
            Assert.That(field.DamageTo(frozen), Is.GreaterThan(0));
            Assert.That(field.DamageTo(clean), Is.EqualTo(0));
        }

        [Test]
        public void HeavenWrath_WaitsReady_UntilSomeoneIsAfflicted()
        {
            var field = new Field(RelicCatalog.HeavenWrath);
            WeaponTarget enemy = field.Enemy(4f, 0f);
            field.Run(10f);
            Assert.That(field.Strikes, Is.Empty);
            enemy.Brain.Status.ApplyWet(60f);
            field.Run(0.5f);
            Assert.That(field.DamageTo(enemy), Is.GreaterThan(0));
        }

        [Test]
        public void ClockworkBomber_WalksToTheEnemy_LuresIt_AndBlowsUp()
        {
            var field = new Field(RelicCatalog.ClockworkBomber);
            WeaponTarget enemy = field.Enemy(4f, 0f);
            bool lured = false;
            for (int i = 0; i < 100 && field.Strikes.Count == 0; i++)
            {
                field.Run(0.1f);
                lured |= field.Arts.LureFor(enemy.Brain.Position) != null;
            }

            Assert.That(lured, Is.True);
            Assert.That(field.DamageTo(enemy), Is.GreaterThan(0));
        }

        [Test]
        public void ClockworkBomber_KeepsWalking_WhenItsTargetFalls()
        {
            var field = new Field(RelicCatalog.ClockworkBomber);
            WeaponTarget enemy = field.Enemy(8f, 0f);
            while (field.First(RelicEffectKind.Soldier) == null)
            {
                field.Run(0.1f);
            }

            enemy.Brain.TakeDamage(99999, default(CombatVector));
            float from = field.First(RelicEffectKind.Soldier).Position.X;
            field.Run(1f);
            Assert.That(field.First(RelicEffectKind.Soldier).Position.X, Is.GreaterThan(from + 1f));
        }

        [Test]
        public void ClockworkBomber_StaysHome_WithoutEnemies()
        {
            var field = new Field(RelicCatalog.ClockworkBomber);
            field.Run(20f);
            Assert.That(field.Arts.Effects, Is.Empty);
        }

        [Test]
        public void ShadowLegion_RaisesAtMostSix_ForFifteenSeconds()
        {
            var field = new Field(RelicCatalog.ShadowLegion);
            for (int i = 0; i < 8; i++)
            {
                field.Arts.Killed(100 + i, new CombatVector(i, 0f));
            }

            field.Run(0.1f);
            Assert.That(field.Count(RelicEffectKind.Shadow), Is.EqualTo(6));
            field.Run(14.5f);
            Assert.That(field.Count(RelicEffectKind.Shadow), Is.EqualTo(6));
            field.Run(1f);
            Assert.That(field.Count(RelicEffectKind.Shadow), Is.EqualTo(0));
        }

        [Test]
        public void ShadowLegion_FightsTheNearestEnemy()
        {
            var field = new Field(RelicCatalog.ShadowLegion);
            WeaponTarget enemy = field.Enemy(4f, 0f);
            field.Arts.Killed(9, default);
            field.Run(4f);
            Assert.That(field.DamageTo(enemy), Is.GreaterThan(field.AttackDamage));
        }

        [Test]
        public void GiantBelt_WidensRelicBursts()
        {
            int Reached(params string[] relics)
            {
                var field = new Field(relics);
                WeaponTarget enemy = field.Enemy(0f, 0f);
                WeaponTarget far = field.Enemy(2.5f, 0f);
                for (int i = 0; i < 10; i++)
                {
                    field.Arts.Hit(enemy, 1);
                }

                field.Run(0.1f);
                return field.DamageTo(far);
            }

            Assert.That(Reached(RelicCatalog.ThousandCuts), Is.EqualTo(0));
            Assert.That(Reached(RelicCatalog.ThousandCuts, RelicCatalog.GiantBelt), Is.GreaterThan(0));
        }

        [Test]
        public void Clear_RemovesEverything()
        {
            var field = new Field(RelicCatalog.ShadowLegion, RelicCatalog.ThousandCuts);
            WeaponTarget enemy = field.Enemy(4f, 0f);
            field.Arts.Hit(enemy, 1);
            field.Arts.Killed(9, default);
            field.Run(0.1f);
            Assert.That(field.Arts.Effects, Is.Not.Empty);
            field.Arts.Clear();
            Assert.That(field.Arts.Effects, Is.Empty);
            Assert.That(field.Arts.CutsOn(enemy.Id), Is.EqualTo(0));
        }

        private sealed class Field : IRelicField
        {
            private readonly List<WeaponTarget> _all = new();
            private readonly List<WeaponTarget> _alive = new();

            public Field(params string[] relics)
            {
                var items = new CollectedItems();
                foreach (string id in relics)
                {
                    items.Add(id);
                }

                Arts = new RelicArts(this, items);
            }

            public RelicArts Arts { get; }

            public int AttackDamage => 4;

            public int OtherDamage { get; private set; }

            public List<(string Relic, int Target, int Damage)> Strikes { get; } = new();

            public Dictionary<RelicEffectKind, int> Impacts { get; } = new();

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

            public WeaponTarget Enemy(float x, float z)
            {
                var stats = new EnemyStats { MaxHealth = 10000, KnockbackDistance = 0f };
                var brain = new EnemyBrain(stats, new GlideMovement(), new LeapAttack(), new CombatVector(x, z));
                var target = new WeaponTarget(_all.Count + 1, brain, 0.4f);
                _all.Add(target);
                return target;
            }

            public void StrikeByRelic(string relicId, WeaponTarget target, int damage, CombatVector from)
            {
                target.Brain.TakeDamage(damage, from);
                Strikes.Add((relicId, target.Id, damage));
            }

            public void StrikeOthersByRelic(CombatVector at, float radius, int damage) => OtherDamage += damage;

            public void Impact(RelicEffectKind kind, CombatVector at) =>
                Impacts[kind] = (Impacts.TryGetValue(kind, out int count) ? count : 0) + 1;

            public void Run(float seconds)
            {
                const float Step = 1f / 60f;
                for (int i = 0; i < (int)System.Math.Round(seconds / Step); i++)
                {
                    Arts.Tick(Step, default, East);
                }
            }

            public int Count(RelicEffectKind kind)
            {
                int count = 0;
                foreach (RelicEffect effect in Arts.Effects)
                {
                    count += effect.Kind == kind ? 1 : 0;
                }

                return count;
            }

            public RelicEffect First(RelicEffectKind kind)
            {
                foreach (RelicEffect effect in Arts.Effects)
                {
                    if (effect.Kind == kind)
                    {
                        return effect;
                    }
                }

                return null;
            }

            public int DamageOf(string relic)
            {
                int total = 0;
                foreach ((string id, int _, int damage) in Strikes)
                {
                    total += id == relic ? damage : 0;
                }

                return total;
            }

            public int DamageTo(WeaponTarget target)
            {
                int total = 0;
                foreach ((string _, int id, int damage) in Strikes)
                {
                    total += id == target.Id ? damage : 0;
                }

                return total;
            }
        }
    }
}
