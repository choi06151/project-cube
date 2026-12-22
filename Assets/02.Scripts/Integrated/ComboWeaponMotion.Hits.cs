using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 콤보 무기의 판정: 앞의 적에게 파고들기, 프레임에 들어갈 때의 전진·타격, 돌진이 지나가며 베기, 맞은 적의 반응.
    /// 수치는 모두 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class ComboWeaponMotion
    {
        // 파고들기: 겨눈 쪽 좌우 60도 안의 가장 가까운 적. 거리·간격은 도트 단위.
        private const float AssistBasePixels = 100f;
        private const float AssistReachPixels = 70f;
        private const float AssistStopPixels = 45f;
        private const float AssistConeCos = 0.5f;
        // 콤보 2타부터는 겨눈 쪽에 적이 없으면 옆까지(약 100도) 돌아선다.
        private const float AssistFollowConeCos = -0.2f;
        private const float AssistSeconds = 0.07f;
        private const float AssistDashReachPixels = 130f;
        private const float DashStrikePixels = 110f;
        private const float DashStrikeSeconds = 0.09f;
        // 밀어내기(월드 거리). 원래 밀림이 없는 적(붙박이·중장)은 움직이지 않는다.
        private const float LaunchLight = 0.35f;
        private const float LaunchHeavy = 1.5f;
        private const float LaunchSeconds = 0.14f;
        private const float PullSeconds = 0.22f;
        private const float ChainDamageScale = 0.4f;
        // 맞은 적: 찌그러짐 배수(보통·마지막 타)와 마지막 타에 뜨는 높이(월드)·시간. 무기의 heft 를 곱한다.
        private const float SquashLight = 1.3f;
        private const float SquashHeavy = 1.6f;
        private const float PopHeight = 0.3f;
        // 타격 효과의 높이(도트)와 크기 배율. PROVISIONAL(확정 아님): 인게임에서 보고 정한다.
        private const float SparkHeightPixels = 18f;
        private const float PopSeconds = 0.26f;

        // 콤보 한 타를 시작할 때: 앞의 적에게 파고들거나, 대시 베기면 곧장 앞으로 뻗는다.
        private void CloseIn()
        {
            bool dashStrike = _dashStrike;
            _dashStrike = false;
            float unit = Unit;
            float reach = (dashStrike ? AssistDashReachPixels : AssistReachPixels) * unit;
            // 사냥매의 눈: 더 멀리서 파고든다.
            reach *= Relics.Assist;
            float range = (AssistBasePixels * unit) + reach;
            bool found = NearestTarget(AssistConeCos, range, out CombatVector toward, out float best, out float radius)
                || (_stage > 0 && NearestTarget(AssistFollowConeCos, range, out toward, out best, out radius));

            if (found)
            {
                _forward = toward;
                _facing = OctantToward(toward);
                _reach = MeleeReach.ApproachDistance(best, radius, AssistStopPixels * unit, reach);
                _assisted = true;
                if (_reach > 0.01f)
                {
                    Player.Lunge(toward, _reach, AssistSeconds);
                }
            }
            else if (dashStrike)
            {
                _reach = DashStrikePixels * unit;
                _assisted = true;
                Player.Lunge(_forward, _reach, DashStrikeSeconds);
            }
        }

        private bool NearestTarget(float coneCos, float range, out CombatVector toward, out float distance, out float radius)
        {
            CombatVector from = Flat(Player.Position);
            toward = default;
            distance = float.MaxValue;
            radius = 0f;
            foreach (WeaponTarget target in _host.Targets)
            {
                CombatVector offset = target.Brain.Position - from;
                if (offset.Length < distance && MeleeReach.CanCloseIn(offset, _forward, range, coneCos, target.Radius))
                {
                    distance = offset.Length;
                    toward = offset.Normalized;
                    radius = target.Radius;
                }
            }

            return distance < float.MaxValue;
        }

        // 월드 방향에 가장 가까운 화면 8방향.
        private int OctantToward(CombatVector direction)
        {
            int nearest = _facing;
            float best = float.MinValue;
            for (int octant = 0; octant < 8; octant++)
            {
                CombatVector screen = _host.ScreenDirection(octant, _camera);
                float dot = (screen.X * direction.X) + (screen.Z * direction.Z);
                if (dot > best)
                {
                    best = dot;
                    nearest = octant;
                }
            }

            return nearest;
        }
        private bool IsHitFrame(int index)
        {
            foreach (WeaponMotionData.Hit hit in CurrentStep.hits)
            {
                if (hit.frame == index)
                {
                    return true;
                }
            }

            foreach (WeaponMotionData.Shot shot in CurrentStep.shots ?? System.Array.Empty<WeaponMotionData.Shot>())
            {
                if (shot.frame == index)
                {
                    return true;
                }
            }

            return false;
        }
        // 판정을 재는 자리. 휘두르며 옆·뒤로 미끄러진 만큼 따라가고, 앞으로 파고든 거리는 판정 길이가 이미 센다.
        private CombatVector HitOrigin()
        {
            CombatVector origin = Flat(_origin);
            if (Special)
            {
                return origin;
            }

            CombatVector moved = Flat(Player.Position) - origin;
            float along = (moved.X * _forward.X) + (moved.Z * _forward.Z);
            return origin + moved - (_forward * Mathf.Max(0f, along));
        }

        // 실제로 지나온 거리까지의 적을 한 번씩 벤다. 벽에 막히면 막힌 곳까지만 닿는다.
        private void Sweep()
        {
            CombatVector moved = Flat(Player.Position) - Flat(_origin);
            float travelled = Mathf.Max(0f, (moved.X * _forward.X) + (moved.Z * _forward.Z));
            float unit = Unit;
            float size = Relics.Size;
            if (Cut(SweepStartPixels * unit, travelled + (SweepReachPixels * unit * size), SweepHalfPixels * unit * size, SweepDamage, _passed))
            {
                _sinceStrike = 0f;
                _host.FlushHits();
            }
        }
        // 새 프레임에 들어갈 때 한 번: 앞으로 옮기고 판정한다.
        private void Enter(int index)
        {
            FloatingWeaponView.Frame previous = _clip.frames[_frame];
            FloatingWeaponView.Frame frame = _clip.frames[index];
            _frame = index;
            float unit = Unit;
            float step = new Vector2(frame.rootX - previous.rootX, frame.rootY - previous.rootY).magnitude;
            if (step > 0.5f && !_assisted && !(Special && Dashes))
            {
                Player.Lunge(_forward, step * unit, StepSeconds);
            }

            FireShots(index);
            WeaponMotionData.Hit[] hits = CurrentStep.hits;
            for (int i = 0; i < hits.Length; i++)
            {
                WeaponMotionData.Hit hit = hits[i];
                if (hit.frame != index)
                {
                    continue;
                }

                // 고유 효과는 휘두름 한 번에 한 번, 첫 판정에 붙는다.
                bool opens = i == 0 && !Special;
                if (opens)
                {
                    _struck.Clear();
                    _host.BeginSwing(_forward);
                }

                _sinceStrike = 0f;
                Strike(hit, unit);
                EchoHit(hit);
                if (i == 0)
                {
                    FireWave(hit.damage);
                }

                if (opens)
                {
                    _host.EndSwing(HitOrigin(), _forward, _struck, Finisher);
                }
            }
        }

        private void Strike(WeaponMotionData.Hit hit, float unit)
        {
            float size = Relics.Size;
            float to = (hit.end * unit * size) + _reach;
            _landed.Clear();
            if (!Cut(hit.start * unit, to, hit.half * unit * size, hit.damage, null, hit.pull * unit))
            {
                Miss();
            }

            foreach (WeaponTarget target in _landed)
            {
                ApplyStatus(target.Brain, hit.status, hit.statusSeconds);
            }

            if (hit.chain > 0f && _landed.Count > 0)
            {
                Chain(_landed[0], hit.chain * unit, hit.damage * ChainDamageScale);
            }

            _host.StrikeOthers(HitOrigin(), _forward, to, hit.damage);
            _host.FlushHits();
        }

        // 맞은 적에게서 가장 가까운 다른 적으로 한 번 번진다.
        private void Chain(WeaponTarget from, float range, float scale)
        {
            WeaponTarget nearest = default;
            bool found = false;
            float best = range;
            foreach (WeaponTarget target in _targets)
            {
                float distance = (target.Brain.Position - from.Brain.Position).Length;
                if (target.Brain != from.Brain && distance < best && !_landed.Contains(target))
                {
                    best = distance;
                    nearest = target;
                    found = true;
                }
            }

            if (found && _host.Strike(nearest, scale, from.Brain.Position))
            {
                nearest.Brain.Reaction.Impact(SquashLight, 0f, PopSeconds);
                ShowBurst(_data.chainArt, nearest.Brain.Position, _shots);
            }
        }

        // 시작 자리에서 잰 띠 안의 적을 벤다. once 가 있으면 거기 든 적은 건너뛰고 벤 적을 담는다.
        private bool Cut(float from, float to, float half, float scale, HashSet<EnemyBrain> once, float pull = 0f)
        {
            bool landed = false;
            CombatVector origin = HitOrigin();
            _targets.Clear();
            _targets.AddRange(_host.Targets);
            foreach (WeaponTarget target in _targets)
            {
                if (MeleeReach.InStrip(target.Brain.Position - origin, _forward, from, to, half, target.Radius)
                    && (once == null || once.Add(target.Brain))
                    && _host.Strike(target, scale, origin))
                {
                    landed = true;
                    _struck.Add(target);
                    _landed.Add(target);
                    Launch(target.Brain, pull);
                    Spark(target.Brain.Position);
                }
            }

            if (landed)
            {
                Land();
            }

            return landed;
        }
        // 벤 적 자리에 타격 효과. 높이·크기는 PROVISIONAL(확정 아님).
        private void Spark(CombatVector at)
        {
            if (_fx == null || _camera == null || !_data.hitSpark)
            {
                return;
            }

            Vector3 position = new(at.X, Player.Position.y + (SparkHeightPixels * Unit), at.Z);
            Vector3 screen = _camera.transform.InverseTransformDirection(new Vector3(_forward.X, 0f, _forward.Z));
            _fx.Spawn(SheetFxView.HitSpark, position, Player.Body, 0f, screen.x < 0f);
        }

        // pull 이 있으면 밀지 않고 몸 앞(<see cref="AssistStopPixels"/>)까지 끌어온다.
        private void Launch(EnemyBrain brain, float pull)
        {
            float heft = _data.heft > 0f ? _data.heft : 1f;
            brain.Reaction.Impact((Finisher ? SquashHeavy : SquashLight) * heft, Finisher ? PopHeight * heft : 0f, PopSeconds);

            if (brain.Stats.KnockbackDistance <= 0f)
            {
                return;
            }

            if (pull > 0f)
            {
                CombatVector home = Flat(Player.Position) - brain.Position;
                float drag = Mathf.Clamp(home.Length - (AssistStopPixels * Unit), 0f, pull);
                if (drag > 0f)
                {
                    _launches.Add(new Pushed { Brain = brain, Push = new EasedPush(home.Normalized * drag, PullSeconds) });
                }

                return;
            }

            float distance = (Finisher ? LaunchHeavy : LaunchLight) * Relics.Push;
            _launches.Add(new Pushed { Brain = brain, Push = new EasedPush(_forward * distance, LaunchSeconds) });
        }

        // 전투 시간으로 민다. 히트스톱 동안 멈췄다가 튕겨 나간다.
        private void TickLaunches(float deltaTime)
        {
            for (int i = _launches.Count - 1; i >= 0; i--)
            {
                Pushed pushed = _launches[i];
                pushed.Brain.ApplyPush(pushed.Push.Step(deltaTime));
                if (pushed.Push.Done)
                {
                    _launches.RemoveAt(i);
                }
                else
                {
                    _launches[i] = pushed;
                }
            }
        }
    }
}
