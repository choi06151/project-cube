using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Inventory;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>전투 본체와 같은 순서로 <see cref="ItemArts"/> 에 일어난 일을 알려 주는 가짜 싸움터.</summary>
    internal sealed class FakeItemField : IItemField
    {
        private const float Step = 1f / 60f;
        private static readonly CombatVector WallNormal = new(-1f, 0f);

        private readonly List<WeaponTarget> _targets = new();
        private readonly List<PlayerProjectile> _shots = new();
        private readonly Dictionary<int, int> _hits = new();

        public FakeItemField()
        {
            Arts = new ItemArts(this, Items);
        }

        public CollectedItems Items { get; } = new();

        public ItemArts Arts { get; }

        public List<string> Announced { get; } = new();

        public float WallX { get; set; } = 1000f;

        public float WallEndX { get; set; } = 2000f;

        public CombatVector Owner { get; set; }

        public bool IsWet { get; set; }

        public bool IsRaining { get; set; }

        public CombatVector? WeaponLure { get; set; }

        public int Launched { get; private set; }

        public Health PlayerHealth { get; } = new(5);

        public bool HasShield { get; set; }

        public bool IsAttackPending { get; set; }

        public IReadOnlyList<WeaponTarget> Targets => _targets;

        public WeaponTarget Enemy(float x, float z, int health = 100)
        {
            var stats = new EnemyStats { MaxHealth = health, KnockbackDistance = 0f };
            var brain = new EnemyBrain(stats, new GlideMovement(), new LeapAttack(), new CombatVector(x, z));
            var target = new WeaponTarget(_targets.Count + 1, brain, 0.4f);
            _targets.Add(target);
            return target;
        }

        public int HitsOn(WeaponTarget target) => _hits.TryGetValue(target.Id, out int n) ? n : 0;

        public void Swing(Weapon weapon, CombatVector facing)
        {
            Arts.BeginSwing(facing);
            foreach (WeaponTarget target in _targets.ToArray())
            {
                if (!target.Brain.Health.IsDead
                    && MeleeStrike.InArc(Owner, facing, weapon.Range, weapon.HalfAngleDegrees, target.Brain.Position, target.Radius))
                {
                    MeleeHit(weapon, target, 1);
                }
            }

            Arts.EndSwing(weapon, Owner, facing, 1, canMiss: true);
        }

        public void MeleeHit(Weapon weapon, WeaponTarget target, int damage)
        {
            var before = new TargetState(target.Brain);
            Count(target);
            target.Brain.TakeDamage(damage, Owner);
            Arts.MeleeHit(weapon, target, Owner, before);
            if (target.Brain.Health.IsDead)
            {
                Arts.Killed(target, weapon, melee: true);
            }
        }

        public void Kill(WeaponTarget target, Weapon weapon, CombatVector facing)
        {
            Arts.BeginSwing(facing);
            MeleeHit(weapon, target, 1000);
            Arts.EndSwing(weapon, Owner, facing, 1, canMiss: true);
        }

        public void Throw(Weapon weapon, CombatVector direction, bool isLast = false)
        {
            var shot = new PlayerProjectile(weapon, Owner, direction, 1);
            Arts.Thrown(shot, isLast);
            _shots.Add(shot);
        }

        /// <summary>날아가는 길에 다른 적이 걸리지 않게 바로 맞힌다.</summary>
        public void ThrowAt(Weapon weapon, WeaponTarget target, bool isLast = false)
        {
            var shot = new PlayerProjectile(weapon, Owner, target.Brain.Position - Owner, 1);
            Arts.Thrown(shot, isLast);
            shot.TryRegisterTargetHit(target.Id);
            HitByShot(shot, target);
            Arts.ShotEnded(shot);
        }

        public void HurtBy(WeaponTarget attacker, CombatVector facing, int amount = 1)
        {
            CombatVector push = (Owner - attacker.Brain.Position).Normalized;
            int final = Arts.LastStand(amount);
            if (PlayerHealth.TryDamage(final))
            {
                Arts.Hurt(attacker.Id, push, facing, final);
            }
        }

        public void BreakShield(CombatVector push)
        {
            HasShield = false;
            Arts.ShieldBroken(push, push * -1f);
        }

        public void TickBrain(WeaponTarget target, EnemyPhase until, CombatVector prey)
        {
            for (int i = 0; i < 600 && target.Brain.Phase != until; i++)
            {
                target.Brain.Tick(Step, prey);
            }

            Assert.AreEqual(until, target.Brain.Phase);
        }

        public void Run(float seconds)
        {
            for (float t = 0f; t < seconds; t += Step)
            {
                foreach (WeaponTarget target in _targets)
                {
                    target.Brain.Status.Tick(Step);
                }

                for (int i = _shots.Count - 1; i >= 0; i--)
                {
                    Fly(_shots[i]);
                }

                Arts.Sense(Step, Owner, isMoving: false, IsWet, IsRaining);
                Arts.Tick(Step, Owner);
            }
        }

        public bool Strike(Weapon weapon, WeaponTarget target, int damage, CombatVector from, bool melee) => false;

        public bool StrikeOthers(Weapon weapon, CombatVector origin, CombatVector facing, float range, int damage) => false;

        public void StrikeByItem(string itemId, WeaponTarget target, int damage, CombatVector from)
        {
            Count(target);
            if (target.Brain.TakeDamage(damage, from) && target.Brain.Health.IsDead)
            {
                Arts.Killed(target, null, melee: false);
            }
        }

        public void Wear(Weapon weapon)
        {
        }

        public void Launch(PlayerProjectile shot)
        {
            Launched++;
            _shots.Add(shot);
        }

        public void HitWall(WeaponTarget target) => Arts.WallHit(target);

        public float HeightAt(CombatVector point) => point.X >= WallX && point.X < WallEndX ? 10f : 0f;

        public bool GrantShield()
        {
            bool granted = !HasShield;
            HasShield = true;
            return granted;
        }

        public CombatVector? LureFor(CombatVector position) => WeaponLure ?? Arts.LureFor(position);

        public void Announce(string itemId, string condition, string result)
        {
            Assert.IsNotEmpty(condition);
            Assert.IsNotEmpty(result);
            Announced.Add(itemId);
        }

        private void Fly(PlayerProjectile shot)
        {
            CombatVector from = shot.Position;
            shot.Tick(Step, Owner);
            if (HeightAt(shot.Position) > 1f && shot.HitWall(from, WallNormal) && !shot.IsShard)
            {
                Arts.ShotBounced(shot);
            }

            foreach (WeaponTarget target in _targets.ToArray())
            {
                if (shot.Alive && !target.Brain.Health.IsDead
                    && (target.Brain.Position - shot.Position).Length <= target.Radius + shot.Radius
                    && shot.TryRegisterTargetHit(target.Id))
                {
                    HitByShot(shot, target);
                }
            }

            if (!shot.Alive)
            {
                Arts.ShotEnded(shot);
                _shots.Remove(shot);
            }
        }

        private void HitByShot(PlayerProjectile shot, WeaponTarget target)
        {
            var before = new TargetState(target.Brain);
            Count(target);
            target.Brain.TakeDamage(shot.Damage, shot.Position);
            Arts.ShotHit(shot, target, before);
            if (target.Brain.Health.IsDead)
            {
                Arts.Killed(target, shot.Weapon, melee: false);
            }
        }

        private void Count(WeaponTarget target) => _hits[target.Id] = HitsOn(target) + 1;
    }
}
