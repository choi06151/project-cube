using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 과 주무기 고유 공격(<see cref="WeaponArts"/>)의 이음매.
    /// 고유 공격은 여기서 적 목록·땅 높이를 읽고, 피해·아이템 보너스·마모·기록은 모두 이쪽을 거친다.
    /// 누적 아이템의 반응은 <c>CombatSession.Items.cs</c> 에 있다.
    /// </summary>
    internal sealed partial class CombatSession : IItemField
    {
        private const int ReflectedDamage = 2;
        private const float ReflectedRange = 9f;
        private const float ReflectedSpeed = 11f;

        private readonly List<WeaponTarget> _targets = new();
        private readonly List<(string Attack, BiomeEnemyField.SpawnEntry Entry, EnemySnapshot Before, int HealthAfter)> _hits = new();
        private readonly WeaponArts _arts;
        private readonly WeaponZoneView _zoneView;

        IReadOnlyList<WeaponTarget> IWeaponField.Targets
        {
            get
            {
                _targets.Clear();
                if (_surroundings == null || !_surroundings.ReplacesFieldEnemies)
                {
                    foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
                    {
                        if (IsAlive(entry))
                        {
                            _targets.Add(new WeaponTarget(entry.CombatId, entry.Actor.Brain, entry.Actor.BodyRadius));
                        }
                    }
                }

                return _targets;
            }
        }

        bool IWeaponField.Strike(Weapon weapon, WeaponTarget target, int damage, CombatVector from, bool melee)
        {
            BiomeEnemyField.SpawnEntry entry = EntryOf(target.Id);
            if (entry == null)
            {
                return false;
            }

            EnemyBrain brain = target.Brain;
            damage = Mathf.RoundToInt(damage * _resonance.DamageTaken(target.Id));
            EnemySnapshot before = Snapshot(entry);
            var stateBefore = new TargetState(brain);
            bool wasFrozen = brain.Status.IsFrozen;
            bool wasBurning = brain.Status.IsBurning;
            // 처치 시련은 맞기 직전 상태로 센다(이 타격이 거는 상태는 세지 않는다).
            // 반응 아이템이 이 사이에 다른 적을 치면 그 몫은 뒤에 쌓였다 빠지므로 표시 위치부터 읽는다.
            int trialsFrom = _killTrials.Count;
            KillTrials.Collect(brain.Status, _isRaining, _killTrials);
            MeleeItemBonus bonus = melee ? Effects.EvaluateMeleeHit(brain.Status.IsStaggered, entry.CombatId) : default;
            if (!brain.TakeDamage(damage, from))
            {
                _killTrials.RemoveRange(trialsFrom, _killTrials.Count - trialsFrom);
                return false;
            }

            // 밀림·상태는 이 호출이 끝난 뒤에 걸리므로 기록은 동작이 끝나면 한꺼번에 적는다(FlushHits).
            _hits.Add((weapon.DisplayName, entry, before, brain.Health.Current));
            Enemies.NotifyDamaged(entry);
            ApplyFateOnStrike(entry, wasFrozen, wasBurning, stateBefore.IsWet, from);
            _relics.Hit(target, damage);
            _resonance.Hit(target, wasFrozen);
            if (melee)
            {
                _feel.Trigger(brain.Health.IsDead ? HitFeelKind.Kill : HitFeelKind.Melee, brain.Position - from);
                ApplyMeleeItems(entry, target, bonus, from);
                _reactions.MeleeHit(weapon, target, from, stateBefore);
            }

            if (brain.Health.IsDead)
            {
                _reactions.Killed(target, weapon, melee);
            }

            _actionTargets.Add(entry.CombatId);
            _actionWeapon = weapon;
            RecordStrike(weapon, brain.Health.IsDead, trialsFrom);
            return true;
        }

        bool IWeaponField.StrikeOthers(Weapon weapon, CombatVector origin, CombatVector facing, float range, int damage)
        {
            if (_surroundings == null || Player == null)
            {
                return false;
            }

            var worldOrigin = new Vector3(origin.X, Player.Position.y, origin.Z);
            if (!_surroundings.TryStrikeMelee(worldOrigin, origin, facing, range, damage))
            {
                return false;
            }

            _feel.Trigger(HitFeelKind.Melee, facing);
            _reactions.OtherHit();
            CombatVector at = origin + (facing * (range * OtherReach));
            _relics.OtherHit(at, damage);
            _resonance.OtherHit(at);
            return true;
        }

        void IWeaponField.Launch(PlayerProjectile shot) => AddPlayerShot(shot);

        float IWeaponField.HeightAt(CombatVector point) => GroundAt(point);

        private float GroundAt(CombatVector point)
        {
            float level = Player != null ? Player.Position.y : 0f;
            return _surroundings != null ? _surroundings.GroundHeightAt(point, level) : level;
        }

        private BiomeEnemyField.SpawnEntry EntryOf(int combatId)
        {
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (IsAlive(entry) && entry.CombatId == combatId)
                {
                    return entry;
                }
            }

            return null;
        }

        private void ApplyMeleeItems(BiomeEnemyField.SpawnEntry entry, WeaponTarget target, MeleeItemBonus bonus, CombatVector from)
        {
            EnemyBrain brain = entry.Actor.Brain;
            if (bonus.ExtraKnockback > 0f)
            {
                _reactions.Knock(target, (brain.Position - from).Normalized * bonus.ExtraKnockback);
            }

            if (bonus.RootSeconds > 0f)
            {
                brain.Status.ApplyRoot(bonus.RootSeconds);
            }

            int healthBefore = PlayerHealth.Current;
            if (bonus.HealAmount > 0)
            {
                _reactions.Heal(bonus.HealAmount);
            }

            LogMeleeItems(entry, bonus, healthBefore);
        }

        private void FlushHits()
        {
            foreach ((string attack, BiomeEnemyField.SpawnEntry entry, EnemySnapshot before, int healthAfter) in _hits)
            {
                LogHit(attack, entry, before, healthAfter);
            }

            _hits.Clear();
            RecordAction(_actionWeapon, _actionTargets.Count);
            _actionTargets.Clear();
            _actionWeapon = null;
        }

        // 손에 보일 무기. 던져서 돌아오는 중이거나 땅에 꽂혀 있으면 손이 비어 있다.
        private Weapon HeldWeapon()
        {
            Weapon current = Weapon.Current;
            return !Weapon.IsArmed || Weapon.IsAwaitingReturn || _arts.IsPlanted(current) ? null : current;
        }

        private void ReflectShot(ProjectileView shot, Weapon weapon, CombatVector facing)
        {
            var reflected = new PlayerProjectile(
                weapon, shot.Projectile.Position, facing, ReflectedDamageOf(weapon),
                isShard: true, overrideRange: ReflectedRange, overrideSpeed: ReflectedSpeed);

            // 진화한 거울 방패의 되돌린 탄은 적을 쫓아간다(단계를 알아야 휜다).
            reflected.SetStage(StageOfWeapon(weapon), false);
            AddPlayerShot(reflected);
            shot.Destroy();
        }
    }
}
