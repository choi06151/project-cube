using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Relics;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>쌍둥이 그림자: 방금 한 타격과 쏜 것을 잠시 뒤 같은 자리에서 되풀이하고, 그 모습을 그림자로 보인다. PROVISIONAL(확정 아님).</summary>
    internal sealed partial class ComboWeaponMotion
    {
        // 그림자가 주인 뒤로 물러서는 거리(도트). 겹치면 보이지 않는다.
        private const float EchoBackPixels = 16f;
        private const float EchoGapSeconds = 0.05f;
        private static readonly Color EchoTint = new(0.42f, 0.26f, 0.72f, 1f);

        private readonly List<Echo> _echoes = new();
        private readonly Queue<EchoLook> _echoLooks = new();
        private EchoLook _echoShown;

        private struct Echo
        {
            public float Wait;
            public bool IsShot;
            public WeaponMotionData.Shot Shot;
            public CombatVector From;
            public CombatVector Forward;

            // 띠 판정(월드): 구간·반폭과 피해 배율.
            public float Start;
            public float End;
            public float Half;
            public float Damage;
        }

        private struct EchoLook
        {
            public float Time;
            public FloatingWeaponView.Frame Frame;
            public Vector3 Position;
            public Sprite Body;
        }

        private void EchoShot(WeaponMotionData.Shot shot, CombatVector from, CombatVector aim)
        {
            if (Relics.Echoes)
            {
                _echoes.Add(new Echo { Wait = RelicShotRules.EchoSeconds, IsShot = true, Shot = shot, From = from, Forward = aim });
            }
        }

        private void EchoHit(WeaponMotionData.Hit hit)
        {
            float unit = Unit * Relics.Size;
            AddEcho(RelicShotRules.EchoSeconds, hit.start * unit, (hit.end * unit) + _reach, hit.half * unit, hit.damage);
        }

        private void EchoDash()
        {
            float unit = Unit;
            float size = Relics.Size;
            AddEcho(
                DashSeconds + RelicShotRules.EchoSeconds,
                SweepStartPixels * unit,
                (_data.dashPixels + (SweepReachPixels * size)) * unit,
                SweepHalfPixels * unit * size,
                SweepDamage);
        }

        private void AddEcho(float wait, float start, float end, float half, float damage)
        {
            if (Relics.Echoes && damage > 0f)
            {
                _echoes.Add(new Echo
                {
                    Wait = wait,
                    From = HitOrigin(),
                    Forward = _forward,
                    Start = start,
                    End = end,
                    Half = half,
                    Damage = damage * RelicShotRules.EchoDamage,
                });
            }
        }

        private void TickEchoes(float deltaTime)
        {
            for (int i = _echoes.Count - 1; i >= 0; i--)
            {
                Echo echo = _echoes[i];
                echo.Wait -= deltaTime;
                if (echo.Wait > 0f)
                {
                    _echoes[i] = echo;
                    continue;
                }

                _echoes.RemoveAt(i);
                if (echo.IsShot)
                {
                    Fire(echo.Shot, echo.From, echo.Forward, RelicShotRules.EchoDamage);
                }
                else
                {
                    StrikeAgain(echo);
                }
            }
        }

        private void StrikeAgain(Echo echo)
        {
            _targets.Clear();
            _targets.AddRange(_host.Targets);
            foreach (WeaponTarget target in _targets)
            {
                if (MeleeReach.InStrip(target.Brain.Position - echo.From, echo.Forward, echo.Start, echo.End, echo.Half, target.Radius)
                    && _host.Strike(target, echo.Damage, echo.From))
                {
                    target.Brain.Reaction.Impact(SquashLight, 0f, PopSeconds);
                    Spark(target.Brain.Position);
                }
            }

            _host.StrikeOthers(echo.From, echo.Forward, echo.End, echo.Damage);
            _host.FlushHits();
        }

        // 공격하는 동안의 모습을 적어 둔다. 대기 모습은 따라 하지 않는다.
        private void RememberForEcho(FloatingWeaponView.Frame frame, bool resting)
        {
            if (!Relics.Echoes || resting)
            {
                return;
            }

            CombatVector back = _forward * (-EchoBackPixels * Unit);
            _echoLooks.Enqueue(new EchoLook
            {
                Time = Time.time,
                Frame = frame,
                Position = Player.Body.transform.position + new Vector3(back.X, 0f, back.Z),
                Body = Player.Body.sprite,
            });
        }

        private void PresentEcho(Camera camera)
        {
            float now = Time.time - RelicShotRules.EchoSeconds;
            while (_echoLooks.Count > 0 && _echoLooks.Peek().Time <= now)
            {
                _echoShown = _echoLooks.Dequeue();
            }

            // 적어 둔 모습이 끊기면(공격이 끝남) 그림자도 바로 사라진다.
            bool shows = _echoShown.Frame != null && now - _echoShown.Time < EchoGapSeconds;
            if (shows)
            {
                _view.RenderEcho(_echoShown.Frame, _echoShown.Body, _echoShown.Position, Player.Body, camera, EchoTint);
            }
            else
            {
                _view.HideEcho();
            }
        }

        private void ClearEchoes()
        {
            _echoes.Clear();
            _echoLooks.Clear();
            _echoShown = default;
            if (_view != null)
            {
                _view.HideEcho();
            }
        }
    }
}
