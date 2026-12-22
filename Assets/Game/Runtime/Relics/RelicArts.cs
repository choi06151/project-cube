using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Inventory;

namespace CUBE.Relics
{
    /// <summary>
    /// 유물의 전투 반응: 적중·특수기·처치를 듣고 별똥별·달·칼자국·벼락·병정·그림자를 싸움터에 내놓는다.
    /// 유물이 준 피해는 다시 <see cref="Hit"/> 로 들어오지 않아 스스로를 부르지 않는다(처치는 들어온다).
    /// 도감에 있는 값은 다섯 발·열 번·4초·15초·여섯 기이고 나머지 수치는 PROVISIONAL(확정 아님).
    /// </summary>
    public sealed class RelicArts
    {
        private const int MeteorsPerHit = 5;
        private const int MaxMeteors = 60;
        private const float MeteorFallSeconds = 0.38f;
        private const float MeteorGapSeconds = 0.07f;
        private const float MeteorScatter = 1.5f;
        private const float MeteorRadius = 0.85f;
        private const float MeteorDamage = 0.35f;

        private const int MoonHits = 10;
        private const float MoonFallSeconds = 0.7f;
        private const float MoonRestSeconds = 1.5f;
        private const float MoonAhead = 2.6f;
        private const float MoonRadius = 2.8f;
        private const int MoonDamage = 8;

        private const int CutsToBurst = 10;
        private const float CutRadius = 1.5f;

        private const float WrathSeconds = 4f;
        private const float WrathRange = 11f;
        private const float WrathRadius = 0.8f;
        private const int WrathDamage = 4;

        private const float SoldierSeconds = 5f;
        private const float SoldierLife = 7f;
        private const float SoldierSpeed = 2.4f;
        private const float SoldierSight = 9f;
        private const float SoldierLure = 4f;
        private const float SoldierRadius = 1.7f;
        private const int SoldierDamage = 5;
        private const float ClingSeconds = 0.55f;

        private const int MaxShadows = 6;
        private const float ShadowLife = 15f;
        private const float ShadowSpeed = 4.5f;
        private const float ShadowSight = 9f;
        private const float ShadowReach = 0.6f;
        private const float ShadowStrikeSeconds = 0.7f;
        private const float ShadowKeepsBy = 2.2f;

        private const float BurstSeconds = 0.6f;
        private const int OthersId = -1;

        private readonly IRelicField _field;
        private readonly CollectedItems _items;
        private readonly Random _random;
        private readonly List<RelicEffect> _effects = new();
        private readonly List<RelicEffect> _incoming = new();
        private readonly List<WeaponTarget> _targets = new();
        private readonly Dictionary<int, Cuts> _cuts = new();
        private readonly List<int> _ripe = new();

        private CombatVector _owner;
        private CombatVector _forward = new(1f, 0f);
        private int _moonHits;
        private bool _moonCalled;
        private float _moonRest;
        private float _wrath;
        private float _soldier = SoldierSeconds * 0.8f;

        public RelicArts(IRelicField field, CollectedItems items, int seed = 1)
        {
            _field = field;
            _items = items;
            _random = new Random(seed);
        }

        private struct Cuts
        {
            public int Count;
            public int Damage;
            public CombatVector Position;
        }

        private float Size => RelicShotRules.From(_items).Size;

        /// <summary>싸움터에 나와 있는 것 전부.</summary>
        public IReadOnlyList<RelicEffect> Effects => _effects;

        /// <summary>그 적에게 쌓인 칼자국 수.</summary>
        public int CutsOn(int targetId) => _cuts.TryGetValue(targetId, out Cuts cuts) ? cuts.Count : 0;

        /// <summary>내 공격이 적에게 맞았다.</summary>
        public void Hit(WeaponTarget target, int damage) => Landed(target.Id, target.Brain.Position, damage);

        /// <summary>내 공격이 목록 밖의 대상(보스)에 맞았다.</summary>
        public void OtherHit(CombatVector at, int damage) => Landed(OthersId, at, damage);

        /// <summary>홀드 특수기를 썼다.</summary>
        public void SpecialUsed() => _moonCalled |= _items.Contains(RelicCatalog.FallingMoon);

        /// <summary>적이 쓰러졌다(유물이 쓰러뜨린 것 포함).</summary>
        public void Killed(int targetId, CombatVector position)
        {
            _cuts.Remove(targetId);
            if (!_items.Contains(RelicCatalog.ShadowLegion))
            {
                return;
            }

            _incoming.Add(new RelicEffect(RelicEffectKind.ShadowRise, position, BurstSeconds));
            _incoming.Add(new RelicEffect(RelicEffectKind.Shadow, position, ShadowLife) { SourceId = targetId, Direction = _forward });
        }

        /// <summary>한 프레임 진행한다.</summary>
        /// <param name="forward">플레이어가 겨눈 쪽.</param>
        public void Tick(float deltaTime, CombatVector owner, CombatVector forward)
        {
            _owner = owner;
            if (forward.Length > 0.01f)
            {
                _forward = forward.Normalized;
            }

            CallMoon(deltaTime);
            BurstCuts();
            CallWrath(deltaTime);
            SendSoldier(deltaTime);
            foreach (RelicEffect effect in _effects)
            {
                effect.Age += deltaTime;
                Advance(effect, deltaTime);
            }

            _effects.RemoveAll(effect => effect.Done);
            _effects.AddRange(_incoming);
            _incoming.Clear();
            KeepSixShadows();
        }

        /// <summary>그 자리의 적이 플레이어 대신 바라볼 태엽 병정. 없으면 null.</summary>
        public CombatVector? LureFor(CombatVector position)
        {
            CombatVector? nearest = null;
            float best = SoldierLure;
            foreach (RelicEffect effect in _effects)
            {
                float distance = (effect.Position - position).Length;
                if (effect.Kind == RelicEffectKind.Soldier && distance <= best)
                {
                    best = distance;
                    nearest = effect.Position;
                }
            }

            return nearest;
        }

        /// <summary>나와 있는 것과 쌓인 것을 모두 지운다.</summary>
        public void Clear()
        {
            _effects.Clear();
            _incoming.Clear();
            _cuts.Clear();
            _moonHits = 0;
            _moonCalled = false;
            _moonRest = 0f;
            _wrath = 0f;
            _soldier = SoldierSeconds * 0.8f;
        }

        private void Landed(int id, CombatVector at, int damage)
        {
            if (_items.Contains(RelicCatalog.MeteorChart))
            {
                CallMeteors(at, damage);
            }

            if (_items.Contains(RelicCatalog.FallingMoon) && ++_moonHits >= MoonHits)
            {
                _moonHits = 0;
                _moonCalled = true;
            }

            if (_items.Contains(RelicCatalog.ThousandCuts))
            {
                _cuts.TryGetValue(id, out Cuts cuts);
                cuts.Count++;
                cuts.Damage += damage;
                cuts.Position = at;
                _cuts[id] = cuts;
            }
        }

        // 첫 발은 맞은 자리에 바로, 나머지는 둘레에 흩어진다. 화면이 별로 덮이면 더 부르지 않는다.
        private void CallMeteors(CombatVector at, int damage)
        {
            int falling = 0;
            foreach (RelicEffect effect in _effects)
            {
                falling += effect.Kind == RelicEffectKind.Meteor ? 1 : 0;
            }

            if (falling + _incoming.Count + MeteorsPerHit > MaxMeteors)
            {
                return;
            }

            for (int i = 0; i < MeteorsPerHit; i++)
            {
                double angle = _random.NextDouble() * Math.PI * 2.0;
                float distance = i == 0 ? 0f : MeteorScatter * (0.35f + (0.65f * (float)_random.NextDouble()));
                var offset = new CombatVector((float)Math.Cos(angle) * distance, (float)Math.Sin(angle) * distance);
                _incoming.Add(new RelicEffect(RelicEffectKind.Meteor, at + offset, MeteorFallSeconds)
                {
                    Age = -MeteorGapSeconds * i,
                    Radius = MeteorRadius * Size,
                    Scale = Size,
                    Damage = Scaled(damage, MeteorDamage),
                });
            }
        }

        private void CallMoon(float deltaTime)
        {
            _moonRest -= deltaTime;
            if (!_moonCalled || _moonRest > 0f)
            {
                return;
            }

            _moonCalled = false;
            _moonRest = MoonRestSeconds;
            _incoming.Add(new RelicEffect(RelicEffectKind.Moon, _owner + (_forward * MoonAhead), MoonFallSeconds)
            {
                Radius = MoonRadius * Size,
                Scale = Size,
                Damage = _field.AttackDamage * MoonDamage,
            });
        }

        private void BurstCuts()
        {
            _ripe.Clear();
            foreach (KeyValuePair<int, Cuts> pair in _cuts)
            {
                if (pair.Value.Count >= CutsToBurst)
                {
                    _ripe.Add(pair.Key);
                }
            }

            foreach (int id in _ripe)
            {
                Cuts cuts = _cuts[id];
                _cuts.Remove(id);
                Burst(RelicEffectKind.CutBurst, RelicCatalog.ThousandCuts, cuts.Position, CutRadius * Size, cuts.Damage);
            }
        }

        // 걸린 적이 없으면 다 찬 채로 기다렸다가 걸리는 순간 친다.
        private void CallWrath(float deltaTime)
        {
            if (!_items.Contains(RelicCatalog.HeavenWrath))
            {
                _wrath = 0f;
                return;
            }

            _wrath += deltaTime;
            if (_wrath < WrathSeconds)
            {
                return;
            }

            Refresh();
            foreach (WeaponTarget target in _targets)
            {
                EnemyStatus status = target.Brain.Status;
                bool afflicted = status.IsWet || status.IsBurning || status.IsPoisoned || status.IsFrozen;
                if (!afflicted || target.Brain.Health.IsDead || (target.Brain.Position - _owner).Length > WrathRange)
                {
                    continue;
                }

                _wrath = 0f;
                CombatVector at = target.Brain.Position;
                _incoming.Add(new RelicEffect(RelicEffectKind.Bolt, at, BurstSeconds) { Radius = WrathRadius });
                _field.StrikeByRelic(RelicCatalog.HeavenWrath, target, _field.AttackDamage * WrathDamage, at);
                _field.Impact(RelicEffectKind.Bolt, at);
            }
        }

        private void SendSoldier(float deltaTime)
        {
            if (!_items.Contains(RelicCatalog.ClockworkBomber))
            {
                return;
            }

            _soldier += deltaTime;
            if (_soldier < SoldierSeconds || Nearest(_owner, SoldierSight) is not { } goal)
            {
                return;
            }

            _soldier = 0f;
            _incoming.Add(new RelicEffect(RelicEffectKind.Soldier, _owner, SoldierLife)
            {
                Direction = (goal.Brain.Position - _owner).Normalized,
                Radius = SoldierRadius * Size,
                Scale = Size,
                Damage = _field.AttackDamage * SoldierDamage,
            });
        }

        private void Advance(RelicEffect effect, float deltaTime)
        {
            switch (effect.Kind)
            {
                case RelicEffectKind.Meteor when effect.Age >= effect.Life:
                    effect.Done = true;
                    Burst(RelicEffectKind.MeteorBurst, RelicCatalog.MeteorChart, effect.Position, effect.Radius, effect.Damage);
                    break;
                case RelicEffectKind.Moon when effect.Age >= effect.Life:
                    effect.Done = true;
                    Burst(RelicEffectKind.MoonBurst, RelicCatalog.FallingMoon, effect.Position, effect.Radius, effect.Damage);
                    break;
                case RelicEffectKind.Soldier:
                    March(effect, deltaTime);
                    break;
                case RelicEffectKind.Shadow:
                    Fight(effect, deltaTime);
                    break;
                default:
                    effect.Done = effect.Age >= effect.Life;
                    break;
            }
        }

        private void March(RelicEffect soldier, float deltaTime)
        {
            WeaponTarget? goal = Nearest(soldier.Position, SoldierSight);
            if (goal is { } target)
            {
                CombatVector toward = target.Brain.Position - soldier.Position;
                float gap = toward.Length - target.Radius;
                soldier.Clinging |= gap <= 0.15f;
                if (toward.Length > 0.01f)
                {
                    soldier.Direction = toward.Normalized;
                }

                if (gap > 0.1f)
                {
                    soldier.Position += soldier.Direction * Math.Min(gap, SoldierSpeed * deltaTime);
                }
            }
            else
            {
                // 노리던 적이 먼저 쓰러져도 가던 길을 간다.
                soldier.Position += soldier.Direction * (SoldierSpeed * deltaTime);
            }

            soldier.Cooldown += soldier.Clinging ? deltaTime : 0f;
            if (soldier.Cooldown >= ClingSeconds || soldier.Age >= soldier.Life)
            {
                soldier.Done = true;
                Burst(RelicEffectKind.SoldierBurst, RelicCatalog.ClockworkBomber, soldier.Position, soldier.Radius, soldier.Damage);
            }
        }

        private void Fight(RelicEffect shadow, float deltaTime)
        {
            shadow.Cooldown -= deltaTime;
            shadow.Done = shadow.Age >= shadow.Life;
            if (Nearest(shadow.Position, ShadowSight) is not { } target)
            {
                CombatVector home = _owner - shadow.Position;
                if (home.Length > ShadowKeepsBy)
                {
                    shadow.Direction = home.Normalized;
                    shadow.Position += shadow.Direction * Math.Min(home.Length - ShadowKeepsBy, ShadowSpeed * deltaTime);
                }

                return;
            }

            CombatVector toward = target.Brain.Position - shadow.Position;
            float gap = toward.Length - target.Radius - ShadowReach;
            if (toward.Length > 0.01f)
            {
                shadow.Direction = toward.Normalized;
            }

            if (gap > 0f)
            {
                shadow.Position += shadow.Direction * Math.Min(gap, ShadowSpeed * deltaTime);
            }

            if (gap <= 0.05f && shadow.Cooldown <= 0f)
            {
                shadow.Cooldown = ShadowStrikeSeconds;
                _incoming.Add(new RelicEffect(RelicEffectKind.ShadowStrike, target.Brain.Position, BurstSeconds) { Direction = shadow.Direction });
                _field.StrikeByRelic(RelicCatalog.ShadowLegion, target, Math.Max(1, _field.AttackDamage), shadow.Position);
            }
        }

        private void Burst(RelicEffectKind kind, string relicId, CombatVector at, float radius, int damage)
        {
            _incoming.Add(new RelicEffect(kind, at, BurstSeconds) { Radius = radius, Scale = Size });
            Refresh();
            foreach (WeaponTarget target in _targets)
            {
                if (!target.Brain.Health.IsDead && (target.Brain.Position - at).Length <= radius + target.Radius)
                {
                    _field.StrikeByRelic(relicId, target, damage, at);
                }
            }

            _field.StrikeOthersByRelic(at, radius, damage);
            _field.Impact(kind, at);
        }

        // 넘치면 가장 오래된 그림자부터 스러진다.
        private void KeepSixShadows()
        {
            int count = 0;
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                if (_effects[i].Kind == RelicEffectKind.Shadow && ++count > MaxShadows)
                {
                    _effects.RemoveAt(i);
                }
            }
        }

        private WeaponTarget? Nearest(CombatVector from, float range)
        {
            WeaponTarget? nearest = null;
            foreach (WeaponTarget target in _field.Targets)
            {
                float distance = (target.Brain.Position - from).Length;
                if (distance <= range)
                {
                    range = distance;
                    nearest = target;
                }
            }

            return nearest;
        }

        private void Refresh()
        {
            _targets.Clear();
            _targets.AddRange(_field.Targets);
        }

        private static int Scaled(int damage, float scale) => Math.Max(1, (int)Math.Round(damage * scale));
    }
}
