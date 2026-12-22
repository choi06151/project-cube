using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Relics;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 콤보 무기가 쏘거나 깔아 두는 것: 화살·포탄·유도탄·돌아오는 날·머무는 장판·늦게 터지는 궤적.
    /// 비행은 <see cref="MotionShot"/> 이 계산하고 값은 <see cref="WeaponMotionData.Shot"/> 이 정한다. PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class ComboWeaponMotion
    {
        // 이만큼(월드) 솟은 땅은 벽이다. FieldArts 의 벽 기준과 같다.
        private const float WallRise = 0.75f;
        private const float HomingRange = 7f;
        private const float EmitSpeedPixels = 260f;
        private const float EmitRangePixels = 260f;
        private const float EmitHoming = 260f;
        private const float EmitRadiusPixels = 12f;
        private const float EmitDamage = 0.5f;
        // 보스·미니보스 판정은 겨눈 쪽으로 이만큼 나간 자리를 이 비율의 반지름으로 본다(ICombatSurroundings.TryStrikeMelee).
        private const float OtherReach = 0.7f;
        private const float OtherRadius = 0.6f;
        private const float ShotPush = 0.25f;
        // 놓는 것의 갈래는 겨눈 쪽에서 더 크게 벌린다.
        private const float StandingSpread = 2.2f;
        // 근접 무기의 검기(유물 공통). 그림은 무기 자원이 아니라 유물 시트에 있다.
        private const int WaveArt = -1;
        private const float WaveForwardPixels = 34f;
        private const float WaveSpeedPixels = 430f;
        private const float WaveRangePixels = 230f;
        private const float WaveRadiusPixels = 20f;
        private const float WaveDamage = 0.6f;
        private const int WavePierces = 99;

        private readonly List<LiveShot> _shots = new();
        private readonly List<LiveShot> _newShots = new();
        private Func<CombatVector, CombatVector, bool> _isWall;
        private CombatVector _aimAt;

        private static void ApplyStatus(EnemyBrain brain, string status, float seconds)
        {
            switch (status)
            {
                case "slow":
                    brain.Status.ApplySlow(seconds);
                    break;
                case "freeze":
                    brain.Status.ApplyFreeze(seconds);
                    break;
                case "stagger":
                    brain.Status.ApplyStagger(seconds);
                    break;
                case "root":
                    brain.Status.ApplyRoot(seconds);
                    break;
                case "wet":
                    brain.Status.ApplyWet(seconds);
                    break;
                case "burn":
                    brain.Status.ApplyBurn(seconds);
                    break;
                case "poison":
                    brain.Status.ApplyPoison();
                    break;
            }
        }

        private static CombatVector Turned(CombatVector vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new CombatVector((vector.X * cos) - (vector.Z * sin), (vector.X * sin) + (vector.Z * cos));
        }

        private bool IsWall(CombatVector from, CombatVector to) => _host.GroundAt(to) - _host.GroundAt(from) > WallRise;

        private void FireShots(int frame)
        {
            WeaponMotionData.Step step = CurrentStep;
            if (step.shots != null)
            {
                foreach (WeaponMotionData.Shot shot in step.shots)
                {
                    if (shot.frame == frame)
                    {
                        _sinceStrike = 0f;
                        Shoot(shot);
                    }
                }
            }

            if (step.detonate && frame == LastActFrame(step))
            {
                Detonate();
            }
        }

        private void Shoot(WeaponMotionData.Shot data)
        {
            CombatVector aim = _aimAt.Length > 0.01f && Mobile ? _aimAt.Normalized : _forward;
            Fire(data, Flat(Player.Position), aim, 1f);
            EchoShot(data, Flat(Player.Position), aim);
        }

        // 갈래만큼 쏜다. 날아가는 것은 부채꼴로 벌어지고, 놓는 것은 다음 적이나 옆자리에 하나씩 더 놓인다.
        private void Fire(WeaponMotionData.Shot data, CombatVector from, CombatVector aim, float power)
        {
            float unit = Unit;
            RelicShotRules relics = Relics;
            for (int i = 0; i < relics.Spread; i++)
            {
                float angle = relics.SpreadAngle(i) * (data.speed > 0f ? 1f : StandingSpread);
                CombatVector toward = Turned(aim, angle);
                CombatVector at = from + (toward * (data.forward * unit)) + (Turned(toward, 90f) * (data.side * unit));
                if (data.seek > 0f && TargetNear(from, data.seek * unit, data.seekIndex + i) is { } found)
                {
                    at = found;
                }

                WeaponMotionData.Shot shot = data;
                shot.speed *= _host.Tempo;
                shot.damage *= power * relics.SpreadDamage(i);
                shot.burstDamage *= power * relics.SpreadDamage(i);
                shot.radius *= relics.Size;
                shot.burst *= relics.Size;
                Add(shot, at, Turned(toward, data.angle), _shots);
            }
        }

        // 날아가는 것이 있어야 드러나는 유물을 들면 근접 타격이 검기를 날린다.
        private void FireWave(float damage)
        {
            if (!Relics.AddsWave)
            {
                return;
            }

            Shoot(new WeaponMotionData.Shot
            {
                art = WaveArt,
                forward = WaveForwardPixels,
                speed = WaveSpeedPixels,
                range = WaveRangePixels,
                radius = WaveRadiusPixels,
                damage = damage * WaveDamage,
                pierce = WavePierces,
            });
        }

        private void Add(WeaponMotionData.Shot data, CombatVector at, CombatVector direction, List<LiveShot> to, bool onlyShown = false)
        {
            float unit = Unit;
            RelicShotRules relics = Relics;
            var flight = new MotionShotFlight
            {
                Speed = data.speed * unit,
                Range = data.range * unit,
                Life = data.life,
                Curve = data.curve,
                Homing = data.homing,
                Bounces = data.bounces,
                Returns = data.returns,
            };
            to.Add(new LiveShot
            {
                Data = data,
                Flight = new MotionShot(relics.Apply(flight), at, direction),
                Homes = data.speed > 0f && (data.homing > 0f || relics.Homes),
                RingBack = relics.Returns && !data.returns && data.speed > 0f,
                Size = relics.Size,
                Pierces = data.pierce,
                OnlyShown = onlyShown,
            });
        }

        // 특수기가 깔아 둔 것을 한꺼번에 터뜨린다.
        private void Detonate()
        {
            foreach (LiveShot shot in _shots)
            {
                if (shot.Data.mine && !shot.Flight.Done)
                {
                    shot.Flight.End();
                    Burst(shot);
                }
            }

            _shots.AddRange(_newShots);
            _newShots.Clear();
        }

        private void TickShots(float deltaTime)
        {
            if (_shots.Count == 0 || Player == null)
            {
                return;
            }

            _isWall ??= IsWall;
            CombatVector owner = Flat(Player.Position);
            foreach (LiveShot shot in _shots)
            {
                MotionShot flight = shot.Flight;
                if (flight.Done)
                {
                    continue;
                }

                // 이미 맞힌 적은 건너뛰어야 다음 적으로 휘어 간다.
                CombatVector? goal = shot.Homes ? TargetNear(flight.Position, HomingRange, 0, shot.Hit) : null;
                flight.Step(deltaTime, owner, goal, _isWall);
                if (shot.OnlyShown)
                {
                    continue;
                }

                if (flight.Returning && !shot.WasReturning)
                {
                    shot.WasReturning = true;
                    shot.Hit.Clear();
                    shot.OthersHit = false;
                    // 되돌이 고리로 돌아오는 폭발탄은 돌아서는 자리에서 터진다.
                    if (shot.RingBack && shot.Data.burst > 0f)
                    {
                        Burst(shot);
                    }
                }

                if (flight.Age >= shot.Data.delay && shot.Data.radius > 0f)
                {
                    Touch(shot, deltaTime);
                }

                if (flight.Done && shot.Data.burst > 0f && !shot.Data.mine && !shot.RingBack)
                {
                    Burst(shot);
                }
            }

            for (int i = _shots.Count - 1; i >= 0; i--)
            {
                if (_shots[i].Flight.Done)
                {
                    _shots.RemoveAt(i);
                }
            }

            _shots.AddRange(_newShots);
            _newShots.Clear();
            _host.FlushHits();
        }

        private void Touch(LiveShot shot, float deltaTime)
        {
            WeaponMotionData.Shot data = shot.Data;
            float unit = Unit;
            float radius = data.radius * unit;
            CombatVector at = shot.Flight.Position;
            bool stays = data.pulse > 0f;
            if (stays)
            {
                shot.SincePulse += deltaTime;
                if (shot.SincePulse >= data.pulse)
                {
                    shot.SincePulse -= data.pulse;
                    shot.Hit.Clear();
                    shot.OthersHit = false;
                    if (data.emit > 0)
                    {
                        Emit(data, at);
                    }
                }
            }

            // 부딪히면 멈추는 것인가. 돌아오는 날과 되풀이해 맞히는 장판은 지나간다.
            bool stops = data.speed > 0f && !data.returns && !stays && !shot.Flight.Returning;
            float damage = data.damage * Relics.BounceDamage(shot.Flight.BouncesUsed);
            _targets.Clear();
            _targets.AddRange(_host.Targets);
            foreach (WeaponTarget target in _targets)
            {
                CombatVector offset = at - target.Brain.Position;
                if (offset.Length > radius + target.Radius)
                {
                    continue;
                }

                if (data.pull > 0f && offset.Length > 0.01f && target.Brain.Stats.KnockbackDistance > 0f)
                {
                    target.Brain.ApplyPush(offset.Normalized * Mathf.Min(offset.Length, data.pull * unit * deltaTime));
                }

                if (data.damage <= 0f || !shot.Hit.Add(target.Brain) || !_host.Strike(target, damage, at - shot.Flight.Direction))
                {
                    continue;
                }

                ShotLanded(target.Brain, data, shot.Flight.Direction, stays || data.pull > 0f);
                if (stops && shot.Pierces-- <= 0)
                {
                    Halt(shot);
                    return;
                }
            }

            if (data.damage > 0f && !shot.OthersHit && StrikeOthersAt(at, radius, damage))
            {
                shot.OthersHit = true;
                if (stops && shot.Pierces-- <= 0)
                {
                    Halt(shot);
                }
            }
        }

        // 맞고 멈출 차례: 되돌이 고리가 있으면 끝나는 대신 돌아선다.
        private static void Halt(LiveShot shot)
        {
            if (shot.RingBack)
            {
                shot.Flight.TurnBack();
            }
            else
            {
                shot.Flight.End();
            }
        }

        private bool StrikeOthersAt(CombatVector at, float radius, float scale)
        {
            float range = radius / OtherRadius;
            return _host.StrikeOthers(at - (_forward * (range * OtherReach)), _forward, range, scale);
        }

        private void ShotLanded(EnemyBrain brain, WeaponMotionData.Shot data, CombatVector direction, bool still)
        {
            float heft = _data.heft > 0f ? _data.heft : 1f;
            brain.Reaction.Impact(SquashLight * heft, 0f, PopSeconds);
            ApplyStatus(brain, data.status, data.statusSeconds);
            if (!still && brain.Stats.KnockbackDistance > 0f)
            {
                _launches.Add(new Pushed { Brain = brain, Push = new EasedPush(direction * (ShotPush * Relics.Push), LaunchSeconds) });
                _host.Feel(HitFeelKind.Shot, direction);
                _audio?.Hit();
            }
        }

        private void Burst(LiveShot shot)
        {
            WeaponMotionData.Shot data = shot.Data;
            CombatVector at = shot.Flight.Position;
            float radius = data.burst * Unit;
            ShowBurst(data.burstArt, at, _newShots);
            // 맞은 자리의 섬광만 있는 것은 다시 때리지 않는다.
            if (data.burstDamage <= 0f)
            {
                return;
            }

            float damage = data.burstDamage * Relics.BounceDamage(shot.Flight.BouncesUsed);
            _targets.Clear();
            _targets.AddRange(_host.Targets);
            foreach (WeaponTarget target in _targets)
            {
                CombatVector away = target.Brain.Position - at;
                if (away.Length <= radius + target.Radius && _host.Strike(target, damage, at))
                {
                    ShotLanded(target.Brain, data, away.Length > 0.01f ? away.Normalized : shot.Flight.Direction, false);
                }
            }

            StrikeOthersAt(at, radius, damage);
            _host.Feel(HitFeelKind.Kill, shot.Flight.Direction);
        }

        private void ShowBurst(int artPlusOne, CombatVector at, List<LiveShot> to)
        {
            if (artPlusOne > 0)
            {
                Add(new WeaponMotionData.Shot { art = artPlusOne - 1, life = _view.ShotSeconds(artPlusOne - 1) }, at, _forward, to, onlyShown: true);
            }
        }

        private void Emit(WeaponMotionData.Shot from, CombatVector at)
        {
            if (TargetNear(at, HomingRange, 0) is not { } goal || (goal - at).Length < 0.01f)
            {
                return;
            }

            Add(
                new WeaponMotionData.Shot
                {
                    art = from.emit - 1,
                    height = from.height + 20f,
                    speed = EmitSpeedPixels,
                    range = EmitRangePixels,
                    homing = EmitHoming,
                    radius = EmitRadiusPixels,
                    damage = EmitDamage,
                    status = from.status,
                    statusSeconds = from.statusSeconds,
                },
                at,
                (goal - at).Normalized,
                _newShots);
        }

        // 가까운 순서로 index 번째 적의 자리. 그만큼 없으면 null.
        private CombatVector? TargetNear(CombatVector from, float range, int index, HashSet<EnemyBrain> except = null)
        {
            float floor = -1f;
            CombatVector? found = null;
            for (int i = 0; i <= index; i++)
            {
                float best = range;
                found = null;
                foreach (WeaponTarget target in _host.Targets)
                {
                    float distance = (target.Brain.Position - from).Length;
                    if (distance > floor && distance < best && (except == null || !except.Contains(target.Brain)))
                    {
                        best = distance;
                        found = target.Brain.Position;
                    }
                }

                if (found == null)
                {
                    return null;
                }

                floor = best;
            }

            return found;
        }

        private void PresentShots(Camera camera)
        {
            _view.BeginShots();
            foreach (LiveShot shot in _shots)
            {
                CombatVector at = shot.Flight.Position;
                CombatVector direction = shot.Flight.Direction;
                if (shot.Data.art == WaveArt)
                {
                    _host.ShowWave(at, direction, shot.Flight.Age, shot.Size);
                    continue;
                }

                _view.ShowShot(shot.Data.art, new Vector3(at.X, _host.GroundAt(at), at.Z), new Vector3(direction.X, 0f, direction.Z),
                    shot.Data.height, shot.Flight.Age, Player.Body, camera, shot.Size);
            }

            _view.EndShots();
        }

        private void ClearShots()
        {
            _shots.Clear();
            _newShots.Clear();
            if (_view != null)
            {
                _view.BeginShots();
                _view.EndShots();
            }
        }

        private sealed class LiveShot
        {
            public WeaponMotionData.Shot Data;
            public MotionShot Flight;
            public HashSet<EnemyBrain> Hit = new();
            public bool OthersHit;
            public bool OnlyShown;
            public bool Homes;
            public bool RingBack;
            public float Size = 1f;
            public int Pierces;
            public float SincePulse;
            public bool WasReturning;
        }
    }
}
