using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Player;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 일섬 시험의 손맛: 가까운 적에게 파고들기, 맞은 적 날리기, 카메라 반응, 효과음.
    /// 피해·콤보 규칙은 바꾸지 않는다. 수치는 모두 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession
    {
        // 파고들기: 겨눈 쪽 좌우 60도 안의 가장 가까운 적. 거리·간격은 검 도트 단위.
        private const float AssistReachPixels = 70f;
        private const float AssistDashReachPixels = 130f;
        private const float AssistStopPixels = 45f;
        private const float AssistConeCos = 0.5f;
        private const float AssistSeconds = 0.07f;
        private const float DashStrikePixels = 110f;
        private const float DashStrikeSeconds = 0.09f;
        private const float DashStrikeWindowSeconds = 0.15f;
        // 날리기(월드 거리). 원래 밀림이 없는 적(붙박이·중장)은 움직이지 않는다.
        private const float LaunchLight = 0.35f;
        private const float LaunchHeavy = 1.5f;
        private const float LaunchSeconds = 0.14f;
        // 카메라: 맞는 순간 앞으로 당기는 비율과 풀리는 시간, 돌진 때 뒤처지는 거리(돌진 거리 비율).
        private const float PunchLight = 0.018f;
        private const float PunchHeavy = 0.06f;
        private const float PunchFadeSeconds = 0.12f;
        private const float LagScale = 0.35f;
        private const float LagRiseSeconds = 0.035f;
        private const float LagFadeSeconds = 0.14f;

        private struct Launch
        {
            public EnemyBrain Brain;
            public CombatVector Velocity;
            public float Left;
        }

        private readonly List<Launch> _ilseomLaunches = new();
        private IlseomAudio _ilseomAudio;
        private bool _ilseomDashBuffered;
        private bool _ilseomDashStrike;
        private float _ilseomSinceDash = 1f;
        // 파고든 거리(월드). 판정은 시작한 자리에서 재므로 그만큼 앞으로 늘린다.
        private float _ilseomReach;
        private bool _ilseomAssisted;
        private float _ilseomPunch;
        private float _ilseomPunchAt = -10f;
        private CombatVector _ilseomLagDirection;
        private float _ilseomLagDistance;
        private float _ilseomLagAt = -10f;

        // 대시 중이나 직후에 누른 공격은 버리지 않고, 대시가 끝나자마자 길게 파고드는 베기로 낸다.
        private PlayerInput TryIlseomDashStrike(PlayerInput input, float deltaTime)
        {
            _ilseomSinceDash += deltaTime;
            if (!_ilseomDashBuffered && !(input.Attack && _ilseomSinceDash < DashStrikeWindowSeconds))
            {
                return input;
            }

            _ilseomDashBuffered = false;
            _ilseomSinceDash = 1f;
            _ilseomDashStrike = true;
            _ilseomAim = EightWay.Index(input.AimX, input.AimY, _ilseomHeading);
            _ilseomCombo.Reset();
            _ilseomCombo.Press();
            input.Attack = false;
            input.AttackHeld = false;
            return input;
        }

        // 콤보 한 타를 시작할 때: 앞의 적에게 파고들거나, 대시 베기면 곧장 앞으로 뻗는다.
        private void CloseInIlseom()
        {
            bool dashStrike = _ilseomDashStrike;
            _ilseomDashStrike = false;
            float unit = IlseomUnit;
            float reach = (dashStrike ? AssistDashReachPixels : AssistReachPixels) * unit;
            CombatVector from = Flat(Player.Position);
            float best = float.MaxValue;
            CombatVector toward = default;
            float radius = 0f;
            foreach (WeaponTarget target in ((IWeaponField)this).Targets)
            {
                CombatVector offset = target.Brain.Position - from;
                float distance = offset.Length;
                if (distance <= 0.01f || distance >= best || distance > (100f * unit) + reach + target.Radius)
                {
                    continue;
                }

                CombatVector direction = offset.Normalized;
                if ((direction.X * _ilseomForward.X) + (direction.Z * _ilseomForward.Z) >= AssistConeCos)
                {
                    best = distance;
                    toward = direction;
                    radius = target.Radius;
                }
            }

            if (best < float.MaxValue)
            {
                _ilseomForward = toward;
                _ilseomReach = Mathf.Clamp(best - radius - (AssistStopPixels * unit), 0f, reach);
                _ilseomAssisted = true;
                if (_ilseomReach > 0.01f)
                {
                    Player.Lunge(toward, _ilseomReach, AssistSeconds);
                }
            }
            else if (dashStrike)
            {
                _ilseomReach = DashStrikePixels * unit;
                _ilseomAssisted = true;
                Player.Lunge(_ilseomForward, _ilseomReach, DashStrikeSeconds);
            }
        }

        private void PlayIlseomStart(bool special, bool finisher)
        {
            _ilseomAudio ??= new IlseomAudio(Player.Body.transform.parent);
            if (special)
            {
                _ilseomAudio.Dash();
                _ilseomLagDirection = _ilseomForward;
                _ilseomLagDistance = IlseomDashPixels * IlseomUnit * LagScale;
                _ilseomLagAt = Time.time;
            }
            else
            {
                _ilseomAudio.Swing(finisher);
            }
        }

        // 헛쳐도 휘두른 무게는 남는다: 흔들림만 주고, 3타·특수기는 살짝 멈춘다.
        private void MissIlseom(bool heavy)
        {
            _feel.Trigger(heavy ? HitFeelKind.Melee : HitFeelKind.Scratch, _ilseomForward);
            if (heavy)
            {
                _ilseomPunch = PunchLight;
                _ilseomPunchAt = Time.time;
            }
        }

        // 벤 적이 있을 때 한 번: 3타와 특수기는 더 길게 멈추고 크게 당긴다.
        private void LandIlseom(bool heavy)
        {
            _ilseomPunch = heavy ? PunchHeavy : PunchLight;
            _ilseomPunchAt = Time.time;
            // HitFeel 의 종류는 무게 단계로 빌려 쓴다: 1·2타 = 처치급, 3타·특수기 = 피격급(더 긴 멈춤과 큰 흔들림).
            _feel.Trigger(heavy ? HitFeelKind.Hurt : HitFeelKind.Kill, _ilseomForward);
            _ilseomAudio?.Hit();
        }

        private void LaunchEnemy(EnemyBrain brain, bool heavy)
        {
            if (brain.Stats.KnockbackDistance <= 0f)
            {
                return;
            }

            float distance = heavy ? LaunchHeavy : LaunchLight;
            _ilseomLaunches.Add(new Launch { Brain = brain, Velocity = _ilseomForward * (distance / LaunchSeconds), Left = LaunchSeconds });
        }

        // 전투 시간으로 민다. 히트스톱 동안 멈췄다가 튕겨 나간다. 처음이 빠르고 끝에서 느려진다.
        private void TickIlseomLaunches(float deltaTime)
        {
            for (int i = _ilseomLaunches.Count - 1; i >= 0; i--)
            {
                Launch launch = _ilseomLaunches[i];
                float step = Mathf.Min(deltaTime, launch.Left);
                float ease = 2f * (launch.Left - (step * 0.5f)) / LaunchSeconds;
                launch.Brain.ApplyPush(launch.Velocity * (step * ease));
                launch.Left -= step;
                if (launch.Left <= 0f)
                {
                    _ilseomLaunches.RemoveAt(i);
                }
                else
                {
                    _ilseomLaunches[i] = launch;
                }
            }
        }

        // 카메라는 매 프레임 새로 놓이므로 더하기만 하면 된다.
        private void ApplyIlseomCamera(Camera camera)
        {
            if (!IlseomTrial || Player == null)
            {
                return;
            }

            Transform view = camera.transform;
            float sincePunch = Time.time - _ilseomPunchAt;
            float punch = _ilseomPunch * Mathf.Exp(-sincePunch / PunchFadeSeconds);
            // 직교 카메라는 크기가 매 프레임 되돌려지지 않아 당기지 않는다.
            if (!camera.orthographic)
            {
                float distance = Vector3.Dot(Player.Position - view.position, view.forward);
                view.position += view.forward * (distance * punch);
            }

            float sinceDash = Time.time - _ilseomLagAt;
            float lag = _ilseomLagDistance * (1f - Mathf.Exp(-sinceDash / LagRiseSeconds)) * Mathf.Exp(-sinceDash / LagFadeSeconds);
            view.position -= new Vector3(_ilseomLagDirection.X, 0f, _ilseomLagDirection.Z) * lag;
        }
    }
}
