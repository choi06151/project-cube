using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 콤보 무기의 손맛: 가까운 적에게 파고들기, 대시 베기, 맞은 적 밀어내기, 무기의 힘 표현, 코어·카메라 반응, 효과음.
    /// 수치는 모두 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class ComboWeaponMotion
    {
        // 파고들기: 겨눈 쪽 좌우 60도 안의 가장 가까운 적. 거리·간격은 도트 단위.
        private const float AssistBasePixels = 100f;
        private const float AssistReachPixels = 70f;
        private const float AssistDashReachPixels = 130f;
        private const float AssistStopPixels = 45f;
        private const float AssistConeCos = 0.5f;
        // 콤보 2타부터는 겨눈 쪽에 적이 없으면 옆까지(약 100도) 돌아선다.
        private const float AssistFollowConeCos = -0.2f;
        private const float AssistSeconds = 0.07f;
        private const float DashStrikePixels = 110f;
        private const float DashStrikeSeconds = 0.09f;
        private const float DashStrikeWindowSeconds = 0.15f;
        // 밀어내기(월드 거리). 원래 밀림이 없는 적(붙박이·중장)은 움직이지 않는다.
        private const float LaunchLight = 0.35f;
        private const float LaunchHeavy = 1.5f;
        private const float LaunchSeconds = 0.14f;
        // 맞은 적: 찌그러짐 배수(보통·마지막 타)와 마지막 타에 뜨는 높이(월드)·시간. 무기의 heft 를 곱한다.
        private const float SquashLight = 1.3f;
        private const float SquashHeavy = 1.6f;
        private const float PopHeight = 0.3f;
        private const float PopSeconds = 0.26f;
        // 카메라: 맞는 순간 앞으로 당기는 비율과 풀리는 시간, 돌진 때 뒤처지는 거리(돌진 거리 비율).
        private const float PunchLight = 0.018f;
        private const float PunchHeavy = 0.06f;
        private const float PunchFadeSeconds = 0.12f;
        private const float LagScale = 0.35f;
        private const float LagRiseSeconds = 0.035f;
        private const float LagFadeSeconds = 0.14f;
        // 삼면 코어 반응의 크기(56칸 도트)와 시간.
        private const float CoreKickPixels = 7f;
        private const float CoreFinisherKickPixels = 12f;
        private const float CoreKickSeconds = 0.22f;
        private const float CoreFlashSeconds = 0.12f;
        private const float CoreChargePull = 0.45f;
        private const float CoreOrbitPixels = 2.5f;
        private const float CoreOrbitSpeed = 16f;
        private const float CoreDashFollowSeconds = 0.2f;
        // 부유력 표현: 친 뒤 무기의 출렁임(도트)·감쇠·빠르기와 돌이 더 떠오르는 시간.
        private const float WobblePixels = 4f;
        private const float FinisherWobblePixels = 7f;
        private const float WobbleSeconds = 0.5f;
        private const float WobbleFadeSeconds = 0.11f;
        private const float WobbleSpeed = 14f;
        private const float RubbleSeconds = 0.25f;
        private const float SnapSeconds = 0.14f;

        private struct Pushed
        {
            public EnemyBrain Brain;
            public EasedPush Push;
        }

        private readonly List<Pushed> _launches = new();
        private WeaponMotionAudio _audio;
        private bool _dashBuffered;
        private bool _dashStrike;
        private float _sinceDash = 1f;
        // 파고든 거리(월드). 판정은 시작한 자리에서 재므로 그만큼 앞으로 늘린다.
        private float _reach;
        private bool _assisted;
        private float _punch;
        private float _punchAt = -10f;
        private CombatVector _lagDirection;
        private float _lagDistance;
        private float _lagAt = -10f;

        // 검은 E·NE·SE·S 를 볼 때 화면 왼쪽, N·NW·W·SW 를 볼 때 오른쪽에 뜬다(내보낸 대기 자리). 코어는 반대쪽이다.
        public void ReactCore()
        {
            PlayerCoreView core = _host.Core;
            core.KeepOffSide(_heading >= 2 && _heading <= 5 ? 1 : -1);
            _sinceStrike += Time.deltaTime;

            // 모으면 몸 쪽으로 당겨져 돌고, 베면 반대로 밀리고, 돌진은 늦게 따라오며, 마지막 타에 번쩍인다.
            if (ShowsCharge)
            {
                float progress = Mathf.InverseLerp(ShowChargeSeconds, HoldTime, _held);
                float angle = Time.time * CoreOrbitSpeed;
                var orbit = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (CoreOrbitPixels * progress);
                core.React(orbit, CoreChargePull * progress, 1f + (3f * progress), 0f, progress >= 1f);
                return;
            }

            if (_clip == null)
            {
                return;
            }

            (float x, float y) = EightWay.Vector(_facing);
            float kick = Mathf.Clamp01(1f - (_sinceStrike / CoreKickSeconds));
            Vector2 recoil = new Vector2(x, y) * (-(Finisher ? CoreFinisherKickPixels : CoreKickPixels) * kick * kick);
            core.React(recoil, 0f, 2f, Special ? CoreDashFollowSeconds : 0f, Finisher && _sinceStrike < CoreFlashSeconds);
        }

        // 카메라는 매 프레임 새로 놓이므로 더하기만 하면 된다.
        public void ApplyCamera(Camera camera)
        {
            if (Player == null)
            {
                return;
            }

            Transform view = camera.transform;
            float punch = _punch * Mathf.Exp(-(Time.time - _punchAt) / PunchFadeSeconds);
            // 직교 카메라는 크기가 매 프레임 되돌려지지 않아 당기지 않는다.
            if (!camera.orthographic)
            {
                float distance = Vector3.Dot(Player.Position - view.position, view.forward);
                view.position += view.forward * (distance * punch);
            }

            float sinceDash = Time.time - _lagAt;
            float lag = _lagDistance * (1f - Mathf.Exp(-sinceDash / LagRiseSeconds)) * Mathf.Exp(-sinceDash / LagFadeSeconds);
            view.position -= new Vector3(_lagDirection.X, 0f, _lagDirection.Z) * lag;
        }

        // 대시 중이나 직후에 누른 공격은 버리지 않고, 대시가 끝나자마자 길게 파고드는 베기로 낸다.
        private PlayerInput TryDashStrike(PlayerInput input, float deltaTime)
        {
            _sinceDash += deltaTime;
            if (!_dashBuffered && !(input.Attack && _sinceDash < DashStrikeWindowSeconds))
            {
                return input;
            }

            _dashBuffered = false;
            _sinceDash = 1f;
            _dashStrike = true;
            _aim = EightWay.Index(input.AimX, input.AimY, _heading);
            _combo.Press();
            input.Attack = false;
            input.AttackHeld = false;
            return input;
        }

        // 콤보 한 타를 시작할 때: 앞의 적에게 파고들거나, 대시 베기면 곧장 앞으로 뻗는다.
        private void CloseIn()
        {
            bool dashStrike = _dashStrike;
            _dashStrike = false;
            float unit = Unit;
            float reach = (dashStrike ? AssistDashReachPixels : AssistReachPixels) * unit;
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

        private void PlayStart()
        {
            _audio ??= new WeaponMotionAudio(Player.Body.transform.parent, _data.sound, _data.pitch);
            if (Special)
            {
                _audio.Dash();
                _lagDirection = _forward;
                _lagDistance = _data.dashPixels * Unit * LagScale;
                _lagAt = Time.time;
            }
            else
            {
                _audio.Swing(Finisher);
            }
        }

        // 헛쳐도 휘두른 무게는 남는다: 흔들림만 주고, 마지막 타·특수기는 살짝 멈춘다.
        private void Miss()
        {
            _host.Feel(Finisher ? HitFeelKind.Melee : HitFeelKind.Scratch, _forward);
            if (Finisher)
            {
                _punch = PunchLight;
                _punchAt = Time.time;
            }
        }

        // 벤 적이 있을 때 한 번. HitFeel 의 종류는 무게 단계로 빌려 쓴다: 보통 타 = 처치급, 마지막 타·특수기 = 피격급.
        private void Land()
        {
            _punch = Finisher ? PunchHeavy : PunchLight;
            _punchAt = Time.time;
            _host.Feel(Finisher ? HitFeelKind.Hurt : HitFeelKind.Kill, _forward);
            _audio?.Hit();
        }

        private void Launch(EnemyBrain brain)
        {
            float heft = _data.heft > 0f ? _data.heft : 1f;
            brain.Reaction.Impact((Finisher ? SquashHeavy : SquashLight) * heft, Finisher ? PopHeight * heft : 0f, PopSeconds);

            if (brain.Stats.KnockbackDistance <= 0f)
            {
                return;
            }

            float distance = Finisher ? LaunchHeavy : LaunchLight;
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

        // 부유력이 드러나는 정도. 보통 타는 힘줄기와 출렁임, 마지막 타 직전과 모으기에는 떨림·고리·돌까지. 대기 중에는 없다.
        private WeaponPower PowerNow()
        {
            (float x, float y) = EightWay.Vector(ShowsCharge ? _aim : _clip != null ? _facing : _heading);
            PlayerCoreView core = _host.Core;
            var power = new WeaponPower
            {
                Aim = new Vector2(x, y),
                Dark = core.Glow(0),
                Mid = core.Glow(1),
                Light = core.Glow(2),
            };

            if (ShowsCharge)
            {
                float progress = Mathf.InverseLerp(ShowChargeSeconds, HoldTime, _held);
                power.Thread = 0.4f + (0.6f * progress);
                power.Tension = progress;
                power.Rubble = progress;
                return power;
            }

            bool finisher = _clip != null && !Special && _stage == _data.combo.Length - 1;
            if (_clip != null)
            {
                power.Thread = Swinging ? 1f : 0.4f;
                if (finisher && _frame < _data.combo[_stage].hits[0].frame)
                {
                    power.Tension = Mathf.Clamp01(_time / (_clip.frames[_frame].ms / 1000f));
                    power.Rubble = 1f;
                }
                else if ((finisher || Special) && _sinceStrike < RubbleSeconds)
                {
                    power.Rubble = 1f;
                }
            }

            power.Snap = Mathf.Clamp01(1f - (_sinceStrike / SnapSeconds));
            if (_sinceStrike < WobbleSeconds)
            {
                float size = Finisher ? FinisherWobblePixels : WobblePixels;
                float fade = Mathf.Exp(-_sinceStrike / WobbleFadeSeconds);
                power.Wobble = size * fade * Mathf.Sin(_sinceStrike * WobbleSpeed);
            }

            return power;
        }
    }
}
