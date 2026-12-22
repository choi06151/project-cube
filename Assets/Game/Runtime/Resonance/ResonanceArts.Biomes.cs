using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.World;

namespace CUBE.Resonance
{
    // 군계마다의 규칙과 수치. 모두 PROVISIONAL(확정 아님).
    public sealed partial class ResonanceArts
    {
        // 원래 밀림이 없는 적(붙박이·중장)은 끌거나 밀지 않는다.
        private const float MinPushable = 0.01f;

        // 초원: 달리면 차고 멈추면 빠진다.
        private const float WindFillSeconds = 2f;
        private const float WindFadeSeconds = 3f;
        private const float PureTempo = 0.5f;
        private const float PartialTempo = 0.2f;
        private const float GaleFrom = 0.6f;
        private const float WhirlwindSeconds = 3f;
        private const float WhirlwindRadius = 1.5f;
        private const float WhirlwindGap = 0.4f;
        private const float WhirlwindDamage = 0.5f;
        private const float WhirlwindPull = 1.5f;

        // 숲
        private const float MarkSeconds = 8f;
        private const float HideSeconds = 2.5f;
        private const float WolfSeconds = 0.28f;
        private const float WolfDamage = 1.5f;
        private const float PureWolfRest = 0.35f;
        private const float PartialWolfRest = 3f;

        // 설원
        private const float PureAura = 3.2f;
        private const float PartialAura = 2f;
        private const float AuraSlowSeconds = 0.3f;
        private const float FreezeAfter = 2.2f;
        private const float AuraFreezeSeconds = 1.3f;
        private const float FrostRadius = 2.4f;
        private const float FrostDamage = 0.6f;
        private const float FrostFreezeSeconds = 1.5f;
        private const float ThawSeconds = 4f;

        // 빙판
        private const float CloneSeconds = 6f;
        private const int PureClones = 3;
        private const float PartialCloneRest = 5f;
        private const float CloneSight = 4f;
        private const float CloneReach = 1.1f;
        private const float CloneRadius = 1.6f;

        // 화산
        private const float CombatRange = 8f;
        private const float PureBombGap = 2f;
        private const float PartialBombGap = 4f;
        private const int PureBombs = 3;
        private const float BombSeconds = 0.7f;
        private const float BombStagger = 0.12f;
        private const float BombScatter = 1.6f;
        private const float BombRadius = 1.3f;
        private const float BombDamage = 2f;
        private const float BombBurnSeconds = 3f;
        private const float FireSeconds = 5f;
        private const float FireRadius = 1.2f;
        private const float FirePower = 1.5f;

        // 호수
        private const float PureCloud = 3.5f;
        private const float PartialCloud = 2f;
        private const float CloudWetSeconds = 1f;
        private const float RippleSeconds = 0.45f;
        private const float RippleRadius = 3.4f;
        private const float RippleRest = 0.25f;
        private const float RippleDamage = 0.5f;
        private const float RipplePush = 0.5f;

        // 사막
        private const int PureGuards = 2;
        private const float GuardSpeed = 5f;
        private const float GuardSight = 7f;
        private const float GuardReach = 0.6f;
        private const float GuardGap = 0.9f;
        private const float PureGuardDamage = 1f;
        private const float PartialGuardDamage = 0.6f;
        private const float GuardKeepsBy = 1.5f;
        private const float ExposedSeconds = 5f;
        private const float ExposedDamage = 1.5f;

        // 수정
        private const int PureStars = 6;
        private const int PartialStars = 2;
        private const float StarSeconds = 4f;
        private const float StarGap = 0.7f;
        private const float BeamGap = 0.4f;
        private const float BeamHalf = 0.35f;
        private const float PureBeamDamage = 0.6f;
        private const float PartialBeamDamage = 0.3f;

        // 버섯
        private const float PureStepGap = 0.4f;
        private const float PartialStepGap = 0.8f;
        private const float MyceliumSeconds = 4f;
        private const float MyceliumRadius = 0.9f;
        private const float MyceliumPoisonGap = 1f;
        private const int PurePoisonCap = 5;
        private const int PartialPoisonCap = 2;
        private const float CocoonSeconds = 1.6f;
        private const float HatchRadius = 4f;
        private const float HatchDamage = 3f;
        private const int HatchPoison = 3;

        // 혼돈
        private const float ChaosSeconds = 4f;
        private const float ChaosFreezeSeconds = 0.9f;
        private const float ChaosRootSeconds = 1.5f;
        private const float GustStagger = 0.3f;
        private const float OverloadRest = 1.2f;
        private const float OverloadRadius = 2.2f;
        private const float OverloadDamage = 2f;

        private readonly IdTimers _marks = new();
        private readonly IdTimers _exposed = new();
        private readonly IdTimers _thawed = new();
        private readonly IdTimers _gusts = new();
        private readonly IdTimers _overloaded = new();
        private readonly Dictionary<int, float> _chill = new();
        private float _wind;
        private float _hidden;
        private float _wolfRest;
        private float _cloneRest;
        private float _bombs;
        private float _rippleRest;
        private float _beam;
        private float _steps;
        private float _cocoon;
        private bool _revived;
        private int _turn;

        private void TickTimers(float deltaTime)
        {
            _marks.Tick(deltaTime);
            _exposed.Tick(deltaTime);
            _thawed.Tick(deltaTime);
            _gusts.Tick(deltaTime);
            _overloaded.Tick(deltaTime);
            _hidden = Math.Max(0f, _hidden - deltaTime);
            _cocoon = Math.Max(0f, _cocoon - deltaTime);
            _wolfRest -= deltaTime;
            _cloneRest -= deltaTime;
            _rippleRest -= deltaTime;
        }

        private void Forget(int targetId)
        {
            _marks.Remove(targetId);
            _exposed.Remove(targetId);
            _thawed.Remove(targetId);
            _gusts.Remove(targetId);
            _overloaded.Remove(targetId);
            _chill.Remove(targetId);
        }

        // ── 초원 ──

        private void GatherWind(float deltaTime, bool moving)
        {
            _wind = Math.Clamp(_wind + (moving ? deltaTime / WindFillSeconds : -deltaTime / WindFadeSeconds), 0f, 1f);
            if (_wind >= GaleFrom)
            {
                Keep(ResonanceEffectKind.Gale, 1);
            }
            else
            {
                _effects.RemoveAll(effect => effect.Kind == ResonanceEffectKind.Gale);
            }
        }

        private void LeaveWhirlwind(CombatVector at) =>
            _incoming.Add(new ResonanceEffect(ResonanceEffectKind.Whirlwind, at, WhirlwindSeconds) { Radius = WhirlwindRadius });

        private void Spin(ResonanceEffect wind, float deltaTime)
        {
            foreach (WeaponTarget target in _field.Targets)
            {
                CombatVector toCentre = wind.Position - target.Brain.Position;
                if (target.Brain.Stats.KnockbackDistance > MinPushable && Reaches(target, wind.Position, wind.Radius) && toCentre.Length > 0.1f)
                {
                    target.Brain.ApplyPush(toCentre.Normalized * Math.Min(toCentre.Length, WhirlwindPull * deltaTime));
                }
            }

            wind.Cooldown -= deltaTime;
            if (wind.Cooldown <= 0f)
            {
                wind.Cooldown += WhirlwindGap;
                StrikeAround(wind.Position, wind.Radius, Scaled(WhirlwindDamage));
            }
        }

        // ── 숲 ──

        private void CallWolf(WeaponTarget target)
        {
            if (_wolfRest > 0f || !_marks.Has(target.Id) || target.Brain.Health.IsDead)
            {
                return;
            }

            _wolfRest = Pure ? PureWolfRest : PartialWolfRest;
            var side = new CombatVector(-_forward.Z, _forward.X);
            CombatVector from = _owner - (_forward * 0.8f) + (side * Between(-1.2f, 1.2f));
            _incoming.Add(new ResonanceEffect(ResonanceEffectKind.Wolf, from, WolfSeconds)
            {
                Target = target,
                Direction = (target.Brain.Position - from).Normalized,
                Damage = Scaled(WolfDamage),
            });
        }

        private void Leap(ResonanceEffect wolf)
        {
            CombatVector goal = wolf.Target.Brain.Position;
            wolf.Position = wolf.Start + ((goal - wolf.Start) * Math.Min(1f, wolf.Age / wolf.Life));
            if (wolf.Age >= wolf.Life && !wolf.Target.Brain.Health.IsDead)
            {
                Show(ResonanceEffectKind.WolfBite, goal, wolf.Direction);
                _field.StrikeByResonance(wolf.Target, wolf.Damage, wolf.Start);
            }
        }

        // ── 설원 ──

        private void Chill(float deltaTime)
        {
            float radius = Pure ? PureAura : PartialAura;
            Keep(ResonanceEffectKind.FrostAura, 1, radius);
            foreach (WeaponTarget target in _field.Targets)
            {
                if (!Reaches(target, _owner, radius))
                {
                    _chill.Remove(target.Id);
                    continue;
                }

                target.Brain.Status.ApplySlow(AuraSlowSeconds);
                if (!Pure || target.Brain.Status.IsFrozen || _thawed.Has(target.Id))
                {
                    continue;
                }

                _chill.TryGetValue(target.Id, out float chill);
                chill += deltaTime;
                if (chill >= FreezeAfter)
                {
                    chill = 0f;
                    target.Brain.Status.ApplyFreeze(AuraFreezeSeconds);
                    _thawed.Set(target.Id, ThawSeconds);
                }

                _chill[target.Id] = chill;
            }
        }

        private void SpreadFrost(WeaponTarget target)
        {
            // 무기가 적 목록을 도는 중에 불리므로 피해는 다음 틱에 준다(과부하도 같다).
            _incoming.Add(new ResonanceEffect(ResonanceEffectKind.FrostBurst, target.Brain.Position, BurstSeconds)
            {
                Radius = FrostRadius,
                Damage = Scaled(FrostDamage),
                Index = target.Id,
            });
        }

        private void BurstFrost(ResonanceEffect burst)
        {
            StrikeAround(burst.Position, burst.Radius, burst.Damage, Freeze, except: burst.Index);
            burst.Damage = 0;
            _field.Impact(ResonanceEffectKind.FrostBurst, burst.Position);
        }

        // 서로 얼리며 영원히 묶지 않도록 한 번 언 적은 잠시 다시 얼지 않는다.
        private void Freeze(WeaponTarget target)
        {
            if (!_thawed.Has(target.Id))
            {
                target.Brain.Status.ApplyFreeze(FrostFreezeSeconds);
                _thawed.Set(target.Id, ThawSeconds);
            }
        }

        // ── 빙판 ──

        private void LeaveClone(CombatVector at)
        {
            if (!Pure && _cloneRest > 0f)
            {
                return;
            }

            _cloneRest = PartialCloneRest;
            MakeRoom(ResonanceEffectKind.IceClone, Pure ? PureClones : 1);
            _incoming.Add(new ResonanceEffect(ResonanceEffectKind.IceClone, at, CloneSeconds) { Direction = _forward });
        }

        private void ShatterClones()
        {
            foreach (ResonanceEffect clone in _effects)
            {
                if (clone.Kind != ResonanceEffectKind.IceClone || clone.Done)
                {
                    continue;
                }

                clone.Done = true;
                CombatVector toward = _forward;
                if (Nearest(clone.Position, CloneSight) is { } target && (target.Brain.Position - clone.Position).Length > 0.01f)
                {
                    toward = (target.Brain.Position - clone.Position).Normalized;
                }

                Show(ResonanceEffectKind.IceSlash, clone.Position, toward);
                StrikeAround(clone.Position + (toward * CloneReach), CloneRadius, Scaled(1f));
            }
        }

        // ── 화산 ──

        private void DropBombs(float deltaTime)
        {
            _bombs += deltaTime;
            if (_bombs < (Pure ? PureBombGap : PartialBombGap) || Nearest(_owner, CombatRange) == null)
            {
                return;
            }

            _bombs = 0f;
            Refresh();
            _targets.RemoveAll(target => !Reaches(target, _owner, CombatRange));
            int count = Pure ? PureBombs : 1;
            for (int i = 0; i < count && _targets.Count > 0; i++)
            {
                CombatVector at = _targets[_random.Next(_targets.Count)].Brain.Position;
                if (i > 0)
                {
                    at += new CombatVector(Between(-BombScatter, BombScatter), Between(-BombScatter, BombScatter));
                }

                _incoming.Add(new ResonanceEffect(ResonanceEffectKind.LavaBomb, at, BombSeconds)
                {
                    Age = -BombStagger * i,
                    Radius = BombRadius,
                    Damage = Scaled(BombDamage),
                });
            }
        }

        private void Land(ResonanceEffect bomb)
        {
            Show(ResonanceEffectKind.LavaBurst, bomb.Position, radius: bomb.Radius);
            StrikeAround(bomb.Position, bomb.Radius, bomb.Damage, target => target.Brain.Status.ApplyBurn(BombBurnSeconds));
            _field.Impact(ResonanceEffectKind.LavaBurst, bomb.Position);
            if (Pure)
            {
                _incoming.Add(new ResonanceEffect(ResonanceEffectKind.FirePatch, bomb.Position, FireSeconds) { Radius = FireRadius });
            }
        }

        private bool StandsInFire()
        {
            foreach (ResonanceEffect effect in _effects)
            {
                if (effect.Kind == ResonanceEffectKind.FirePatch && (effect.Position - _owner).Length <= effect.Radius)
                {
                    return true;
                }
            }

            return false;
        }

        // ── 호수 ──

        private void Rain()
        {
            float radius = Pure ? PureCloud : PartialCloud;
            Keep(ResonanceEffectKind.RainCloud, 1, radius);
            foreach (WeaponTarget target in _field.Targets)
            {
                if (Reaches(target, _owner, radius))
                {
                    target.Brain.Status.ApplyWet(CloudWetSeconds);
                }
            }
        }

        private void SendRipple()
        {
            if (_rippleRest > 0f)
            {
                return;
            }

            _rippleRest = RippleRest;
            int damage = Scaled(RippleDamage);
            _incoming.Add(new ResonanceEffect(ResonanceEffectKind.Ripple, _owner, RippleSeconds) { Struck = new HashSet<int>(), Damage = damage });
            _field.StrikeOthersByResonance(_owner, RippleRadius, damage);
        }

        private void Widen(ResonanceEffect ripple)
        {
            ripple.Radius = RippleRadius * Math.Min(1f, ripple.Age / ripple.Life);
            Refresh();
            foreach (WeaponTarget target in _targets)
            {
                if (!Reaches(target, ripple.Position, ripple.Radius) || !ripple.Struck.Add(target.Id))
                {
                    continue;
                }

                CombatVector away = target.Brain.Position - ripple.Position;
                if (target.Brain.Stats.KnockbackDistance > MinPushable && away.Length > 0.01f)
                {
                    target.Brain.ApplyPush(away.Normalized * RipplePush);
                }

                _field.StrikeByResonance(target, ripple.Damage, ripple.Position);
            }
        }

        // ── 사막 ──

        private void Guard(ResonanceEffect guard, float deltaTime)
        {
            // 둘이 겹쳐 서지 않게 한 기씩 양옆을 맡는다.
            float side = guard.Index == 0 ? 1f : -1f;
            guard.Cooldown -= deltaTime;
            if (Nearest(_owner, GuardSight) is not { } target)
            {
                Walk(guard, _owner + new CombatVector(side * GuardKeepsBy, 0.3f), 0.15f, deltaTime);
                return;
            }

            float reach = target.Radius + GuardReach;
            Walk(guard, target.Brain.Position + new CombatVector(side * reach, 0f), 0.05f, deltaTime);
            CombatVector toward = target.Brain.Position - guard.Position;
            if (toward.Length > 0.01f)
            {
                guard.Direction = toward.Normalized;
            }

            if (toward.Length <= reach + 0.2f && guard.Cooldown <= 0f)
            {
                guard.Cooldown = GuardGap;
                Show(ResonanceEffectKind.SandStrike, target.Brain.Position, guard.Direction);
                _field.StrikeByResonance(target, Scaled(Pure ? PureGuardDamage : PartialGuardDamage), guard.Position);
            }
        }

        private static void Walk(ResonanceEffect guard, CombatVector goal, float slack, float deltaTime)
        {
            CombatVector way = goal - guard.Position;
            if (way.Length > slack)
            {
                guard.Direction = way.Normalized;
                guard.Position += guard.Direction * Math.Min(way.Length, GuardSpeed * deltaTime);
            }
        }

        // ── 수정 ──

        // 공격한 자리와 맞은 자리에 별을 박는다. 가까이 있는 별은 새로 박지 않고 되살린다.
        private void PinStars(CombatVector at)
        {
            if (!Pure)
            {
                _effects.RemoveAll(IsStar);
                _incoming.RemoveAll(IsStar);
            }

            PinStar(_owner);
            PinStar(at);
        }

        private void PinStar(CombatVector at)
        {
            bool Near(ResonanceEffect effect) => IsStar(effect) && (effect.Position - at).Length < StarGap;
            ResonanceEffect known = _effects.Find(Near) ?? _incoming.Find(Near);
            if (known != null)
            {
                known.Age = 0f;
            }
            else
            {
                _incoming.Add(new ResonanceEffect(ResonanceEffectKind.StarNode, at, StarSeconds));
            }
        }

        private static bool IsStar(ResonanceEffect effect) => effect.Kind == ResonanceEffectKind.StarNode;

        private void BurnBeams(float deltaTime)
        {
            int coming = _incoming.FindAll(IsStar).Count;
            MakeRoom(ResonanceEffectKind.StarNode, (Pure ? PureStars : PartialStars) + 1 - coming);
            _beam -= deltaTime;
            if (_beam > 0f || Count(ResonanceEffectKind.StarNode) < 2)
            {
                return;
            }

            _beam = BeamGap;
            int damage = Scaled(Pure ? PureBeamDamage : PartialBeamDamage);
            Refresh();
            foreach (WeaponTarget target in _targets)
            {
                if (!target.Brain.Health.IsDead && TouchesBeam(target, out CombatVector near))
                {
                    _field.StrikeByResonance(target, damage, near);
                }
            }

            _field.StrikeOthersByResonance(_effects.FindLast(IsStar).Position, BeamHalf * 2f, damage);
        }

        // 별은 박은 순서대로 이어진다.
        private bool TouchesBeam(WeaponTarget target, out CombatVector near)
        {
            ResonanceEffect previous = null;
            foreach (ResonanceEffect star in _effects)
            {
                if (!IsStar(star))
                {
                    continue;
                }

                if (previous != null)
                {
                    CombatVector span = star.Position - previous.Position;
                    float along = CombatVector.Dot(target.Brain.Position - previous.Position, span) / Math.Max(0.0001f, CombatVector.Dot(span, span));
                    near = previous.Position + (span * Math.Clamp(along, 0f, 1f));
                    if ((target.Brain.Position - near).Length <= BeamHalf + target.Radius)
                    {
                        return true;
                    }
                }

                previous = star;
            }

            near = default;
            return false;
        }

        // ── 버섯 ──

        private void SpreadMycelium(float deltaTime, bool moving)
        {
            _steps += moving ? deltaTime : 0f;
            if (_steps >= (Pure ? PureStepGap : PartialStepGap))
            {
                _steps = 0f;
                _incoming.Add(new ResonanceEffect(ResonanceEffectKind.Mycelium, _owner, MyceliumSeconds) { Radius = MyceliumRadius });
            }
        }

        private void Poison(ResonanceEffect patch, float deltaTime)
        {
            patch.Cooldown -= deltaTime;
            if (patch.Cooldown > 0f)
            {
                return;
            }

            // 균사는 겹겹이 깔리므로 쌓이는 독을 묶어 둔다.
            int cap = Pure ? PurePoisonCap : PartialPoisonCap;
            patch.Cooldown = MyceliumPoisonGap;
            foreach (WeaponTarget target in _field.Targets)
            {
                if (Reaches(target, patch.Position, patch.Radius) && target.Brain.Status.PoisonStacks < cap)
                {
                    target.Brain.Status.ApplyPoison();
                }
            }
        }

        private void Hatch(ResonanceEffect cocoon)
        {
            Show(ResonanceEffectKind.SporeBurst, cocoon.Position, radius: HatchRadius);
            StrikeAround(cocoon.Position, HatchRadius, Scaled(HatchDamage), target => target.Brain.Status.ApplyPoison(HatchPoison));
            _field.Impact(ResonanceEffectKind.SporeBurst, cocoon.Position);
        }

        // ── 혼돈 ──

        private void Afflict(WeaponTarget target)
        {
            if (target.Brain.Health.IsDead)
            {
                return;
            }

            BiomeKind biome = _core[(TriCoreFace)_turn] ?? BiomeKind.Grass;
            _turn = (_turn + 1) % 3;
            ApplyAilment(target, biome);
            if (Ailments(target) < 2 || _overloaded.Has(target.Id))
            {
                return;
            }

            _overloaded.Set(target.Id, OverloadRest);
            _incoming.Add(new ResonanceEffect(ResonanceEffectKind.Overload, target.Brain.Position, BurstSeconds)
            {
                Radius = OverloadRadius,
                Damage = Scaled(OverloadDamage),
            });
        }

        private void BurstOverload(ResonanceEffect burst)
        {
            StrikeAround(burst.Position, burst.Radius, burst.Damage);
            burst.Damage = 0;
            _field.Impact(ResonanceEffectKind.Overload, burst.Position);
        }

        // 군계마다 서로 다른 상태를 하나씩 맡아야 어떤 셋을 끼워도 두 종류가 겹친다.
        private void ApplyAilment(WeaponTarget target, BiomeKind biome)
        {
            EnemyStatus status = target.Brain.Status;
            switch (biome)
            {
                case BiomeKind.Grass:
                    status.ApplyStagger(GustStagger);
                    _gusts.Set(target.Id, ChaosSeconds);
                    break;
                case BiomeKind.Forest:
                    status.ApplyRoot(ChaosRootSeconds);
                    break;
                case BiomeKind.Snow:
                    status.ApplySlow(ChaosSeconds);
                    break;
                case BiomeKind.Ice:
                    status.ApplyFreeze(ChaosFreezeSeconds);
                    break;
                case BiomeKind.Volcano:
                    status.ApplyBurn(ChaosSeconds);
                    break;
                case BiomeKind.Lake:
                    status.ApplyWet(ChaosSeconds);
                    break;
                case BiomeKind.Desert:
                    _exposed.Set(target.Id, ChaosSeconds);
                    break;
                case BiomeKind.Crystal:
                    status.ApplyHallucination(ChaosRootSeconds);
                    break;
                case BiomeKind.Mushroom:
                    status.ApplyPoison();
                    break;
            }
        }

        // 겹친 상태의 가짓수. 비틀거림은 보통 타격에도 걸리므로 돌풍이 건 것만 센다.
        private int Ailments(WeaponTarget target)
        {
            EnemyStatus status = target.Brain.Status;
            return (status.IsSlowed ? 1 : 0) + (status.RootRemaining > 0f ? 1 : 0) + (status.IsWet ? 1 : 0) + (status.IsFrozen ? 1 : 0)
                + (status.IsBurning ? 1 : 0) + (status.IsPoisoned ? 1 : 0) + (status.IsHallucinating ? 1 : 0)
                + (_gusts.Has(target.Id) ? 1 : 0) + (_exposed.Has(target.Id) ? 1 : 0);
        }
    }
}
