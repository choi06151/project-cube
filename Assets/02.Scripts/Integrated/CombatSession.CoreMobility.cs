using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Player;
using CUBE.World;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 삼면 코어 윗면(기동 파츠) 효과(성장-탐험-전면개편안 §3.1). 점프·대시(우클릭)·이동 속도·착지에 끼어든다.
    /// 초원 바람 도약(2단 점프)은 <see cref="TriCore.AirJumps"/> 로 이미 처리된다. 수치는 모두 PROVISIONAL(확정 아님).
    /// </summary>
    internal sealed partial class CombatSession
    {
        private const float WaterSkateSpeed = 1.3f;
        private const float HookRange = 7f;
        private const float HookHalfAngle = 40f;
        private const float HookRootSeconds = 0.5f;
        private const float HookLungeSeconds = 0.15f;
        private const float SnowQuakeRadius = 2.5f;
        private const float SnowQuakeMinDrop = 0.4f;
        private const float SnowQuakeSlowSeconds = 2f;
        private const float FireTrailRadius = 1.2f;
        private const float FireBurnSeconds = 3f;
        private const float SplashRadius = 2.5f;
        private const float SplashWetSeconds = 4f;
        private const float BlinkDistance = 3.5f;
        private const float BlinkSeconds = 0.05f;
        private const float BlinkGhostSeconds = 0.2f;
        private const float SporeDropSeconds = 0.6f;
        private const float SporeDropRadius = 1.8f;

        private readonly HashSet<int> _fireTrailHit = new();
        private PlayerAction _lastAction;
        private float _ghostLeft;
        private float _sporeClock;

        private BiomeKind? Mobility => Core[TriCoreFace.Mobility];

        /// <summary>용암 위에서도 타지 않는가(용암 발걸음).</summary>
        public bool LavaImmune => Mobility == BiomeKind.Volcano;

        // 대시 중이거나 점멸 직후라 피해를 받지 않는가(모래 잠행·물결 유영·공명 점멸).
        private bool IsGhosting()
        {
            if (_ghostLeft > 0f)
            {
                return true;
            }

            bool dashing = Player.Motion.Action >= PlayerAction.DashStart;
            return dashing && Mobility is BiomeKind.Desert or BiomeKind.Lake;
        }

        // 활강: 점프 키를 누르고 떨어지는 동안 갓을 편다(포자 우산).
        private bool MushroomGlide(PlayerInput input)
        {
            return Mobility == BiomeKind.Mushroom && input.JumpHeld && Player.IsAirborne && Player.VerticalSpeed <= 0f;
        }

        private bool _mushroomGliding;

        // 매 프레임(ApplyInput 끝): 노면 속도 보정, 대시 시작·진행, 착지, 활강을 처리한다.
        private void TickCoreMobility(PlayerInput input, float deltaTime)
        {
            _ghostLeft = Mathf.Max(0f, _ghostLeft - deltaTime);
            if (Player == null || PlayerHealth.IsDead)
            {
                return;
            }

            GroundEffect ground = Player.GroundEffect;
            float factor = 1f;
            switch (Mobility)
            {
                case BiomeKind.Snow when ground.SpeedMultiplier < 1f && ground.SpeedMultiplier > 0.01f:
                    factor = 1f / ground.SpeedMultiplier;
                    break;
                case BiomeKind.Ice when ground.Slippery || ground.Floating:
                case BiomeKind.Lake when ground.Floating:
                    factor = WaterSkateSpeed;
                    break;
            }

            Player.MoveSpeedMultiplier *= factor;
            PlayerAction action = Player.Motion.Action;
            bool dashing = action >= PlayerAction.DashStart;
            if (dashing && _lastAction < PlayerAction.DashStart)
            {
                OnDashStart();
            }

            if (dashing && Mobility == BiomeKind.Volcano)
            {
                BurnAlongDash();
            }

            _lastAction = action;
            if (Mobility == BiomeKind.Snow && Player.JustLanded && Player.LastAirDrop >= SnowQuakeMinDrop)
            {
                CombatVector at = Flat(Player.Position);
                ApplyInRadius(at, SnowQuakeRadius, e => e.Actor.Brain.Status.ApplySlow(SnowQuakeSlowSeconds));
                DamageEnemiesAround(at, SnowQuakeRadius, 1, "설피 도약 착지");
                ShowSkillRing(at, SnowQuakeRadius, BiomeKind.Snow);
            }

            _mushroomGliding = MushroomGlide(input);
            if (_mushroomGliding)
            {
                _sporeClock += deltaTime;
                if (_sporeClock >= SporeDropSeconds)
                {
                    _sporeClock = 0f;
                    ApplyInRadius(Flat(Player.Position), SporeDropRadius, e => e.Actor.Brain.Status.ApplyPoison(1));
                }
            }
            else
            {
                _sporeClock = 0f;
            }
        }

        private void OnDashStart()
        {
            _fireTrailHit.Clear();
            CombatVector center = Flat(Player.Position);
            _resonance.Dashed(center);
            CombatVector dir = SkillFacing();
            switch (Mobility)
            {
                case BiomeKind.Forest:
                    HookToEnemy(center, dir);
                    break;
                case BiomeKind.Lake:
                    ApplyInRadius(center, SplashRadius, e => e.Actor.Brain.Status.ApplyWet(SplashWetSeconds));
                    ShowSkillRing(center, SplashRadius, BiomeKind.Lake);
                    break;
                case BiomeKind.Crystal:
                    Player.Lunge(dir, BlinkDistance, BlinkSeconds);
                    _ghostLeft = BlinkGhostSeconds;
                    break;
            }
        }

        // 조준 방향의 가까운 적에게 덩굴을 걸어 끌려간다. 벽·절벽을 당기는 것은 아직 없다.
        private void HookToEnemy(CombatVector center, CombatVector dir)
        {
            BiomeEnemyField.SpawnEntry best = null;
            float bestDistance = HookRange;
            float minDot = Mathf.Cos(HookHalfAngle * Mathf.Deg2Rad);
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (!IsAlive(entry))
                {
                    continue;
                }

                CombatVector to = entry.Actor.Brain.Position - center;
                float distance = to.Length;
                if (distance < bestDistance && distance > 0.01f && CombatVector.Dot(to * (1f / distance), dir) >= minDot)
                {
                    best = entry;
                    bestDistance = distance;
                }
            }

            if (best == null)
            {
                return;
            }

            Player.Lunge((best.Actor.Brain.Position - center).Normalized, Mathf.Max(0f, bestDistance - 1f), HookLungeSeconds);
            best.Actor.Brain.Status.ApplyRoot(HookRootSeconds);
            _resonance.Mark(best.CombatId);
            Log(CombatEventKind.Gear, "덩굴 갈고리: 적에게 끌려감");
        }

        // 대시 경로의 적을 한 번씩 태운다(용암 발걸음의 화염 대시).
        private void BurnAlongDash()
        {
            CombatVector at = Flat(Player.Position);
            foreach (BiomeEnemyField.SpawnEntry entry in Enemies.Entries)
            {
                if (IsAlive(entry) && (entry.Actor.Brain.Position - at).Length <= FireTrailRadius + entry.Actor.BodyRadius
                    && _fireTrailHit.Add(entry.CombatId))
                {
                    HurtEnemy(entry, 1, at, "화염 대시");
                    if (IsAlive(entry))
                    {
                        entry.Actor.Brain.Status.ApplyBurn(FireBurnSeconds);
                    }
                }
            }
        }

        private void ClearCoreMobility()
        {
            _fireTrailHit.Clear();
            _ghostLeft = 0f;
            _sporeClock = 0f;
            _mushroomGliding = false;
            _lastAction = PlayerAction.Idle;
        }
    }
}
