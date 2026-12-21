using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 초원 주무기 5종(W010~W014)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 수확의 쌍낫·폭풍의 창·태양의 대검은 기본 공격도 여기서 낸다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float HerdLineLength = 3f;
        private const float HerdLineHalfWidth = 0.8f;
        private const float HerdSpacing = 0.8f;
        private const float HerdStaggerSeconds = 0.8f;
        private const float FlockReach = 6f;
        private const float FlockHalfAngle = 60f;
        private const float FlockPenDistance = 3f;
        private const float FlockStopDistance = 0.8f;
        private const float FlockStompDelay = 0.3f;
        private const float FlockStompRadius = 1.6f;
        private const float TwinAngle = 20f;
        private const float WhirlTick = 0.5f;
        private const float WhirlPull = 0.9f;
        private const float WhirlStopDistance = 0.3f;
        private const float WhirlRadius = 2.5f;
        private const float WhirlSeconds = 3f;
        private const int SickleSpinEvery = 4;
        private const float SickleSpinReachScale = 1.1f;
        private const int RingBlades = 8;
        private const float RingRange = 4f;
        private const float RingSpeed = 10f;
        private const float GustRadius = 2f;
        private const float GustPush = 2.5f;
        private const float SpearWhirlRadius = 3f;
        private const float BoltRadius = 1.5f;
        private const float PathStormGap = 1.5f;
        private const float PathStormRadius = 1f;
        private const float PathStormSeconds = 4f;
        private const int SunPillarEvery = 3;
        private const float SunWaveRange = 5f;
        private const float SunWaveSpeed = 10f;
        private const float SunPillarDistance = 3.5f;
        private const float SunPillarRadius = 1.8f;
        private const float SunBeamReach = 6f;
        private const float SunFallDistance = 3f;
        private const float SunFallRadius = 3.5f;
        private const float SunFallDelay = 0.3f;

        // 초원 근접 무기. 처리했으면 true.
        private bool TrySwingGrass(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            switch (weapon.Id)
            {
                case "W010" when stage == WeaponStage.Evolved:
                    HookTheLine(weapon, origin, facing, damage);
                    return true;
                case "W010" when stage == WeaponStage.Awakened:
                    HerdTheFlock(weapon, origin, facing, damage);
                    return true;
                // 옛 고유 공격을 가진 같은 번호의 옛 무기(테스트 전용)는 건드리지 않는다.
                case "W012" when weapon.EffectKind == WeaponEffectKind.None:
                    ReapWithSickles(weapon, stage, origin, facing, damage);
                    return true;
                case "W014" when weapon.EffectKind == WeaponEffectKind.None:
                    SwingSunGreatsword(weapon, stage, origin, facing, damage);
                    return true;
                default:
                    return false;
            }
        }

        // 목동왕의 지팡이: 걸린 적 뒤에 줄지어 선 적들까지 끌려와 비틀거린다.
        private void HookTheLine(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> reachable = InReach(weapon, origin, facing, HookInnerReach);
            if (reachable.Count == 0)
            {
                HookFarthest(weapon, origin, facing, damage);
                return;
            }

            WeaponTarget hooked = reachable[reachable.Count - 1];
            CombatVector hookedAt = hooked.Brain.Position;
            List<WeaponTarget> line = Along(hookedAt, hookedAt + (facing * HerdLineLength), HerdLineHalfWidth);
            line.RemoveAll(target => target.Id == hooked.Id);
            SortByDistance(line, origin);
            HookFarthest(weapon, origin, facing, damage);

            CombatVector hold = hooked.Brain.Position;
            for (int i = 0; i < line.Count; i++)
            {
                CombatVector spot = hold + (facing * (HerdSpacing * (i + 1)));
                Push(line[i], spot - line[i].Brain.Position);
                line[i].Brain.Status.ApplyStagger(HerdStaggerSeconds);
            }

            hooked.Brain.Status.ApplyStagger(HerdStaggerSeconds);
        }

        // 별몰이 지팡이: 유령 양 떼가 앞의 적을 한곳에 몰아넣고 짓밟는다.
        private void HerdTheFlock(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            CombatVector pen = StopAtWall(origin, origin + (facing * FlockPenDistance));
            ShowSlash(weapon, origin, facing, FlockReach, FlockHalfAngle);
            foreach (WeaponTarget target in InArc(origin, facing, -1f, FlockReach, FlockHalfAngle))
            {
                CombatVector toPen = pen - target.Brain.Position;
                float pull = toPen.Length - FlockStopDistance;
                if (pull > 0f)
                {
                    Push(target, toPen.Normalized * pull);
                }
            }

            After(FlockStompDelay, () =>
            {
                AddZone(WeaponZoneKind.Ripple, weapon, pen, FlockStompRadius, 0.4f);
                List<WeaponTarget> trampled = Around(pen, FlockStompRadius);
                trampled.ForEach(target => target.Brain.Status.ApplyStagger(HerdStaggerSeconds));
                StrikeAll(weapon, trampled, damage, pen);
            });
        }

        // 수확의 쌍낫: 네 번째마다 한 바퀴 돈다. 진화하면 도는 베기가 금빛 고리를 내보내고, 각성하면 매번 돈다.
        private void ReapWithSickles(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            bool spin = stage == WeaponStage.Awakened || NextSwing(weapon.Id, SickleSpinEvery) == SickleSpinEvery;
            if (!spin)
            {
                Slash(weapon, origin, facing, damage);
                return;
            }

            Slash(weapon, origin, facing, damage, weapon.Range * SickleSpinReachScale, 180f);
            if (stage != WeaponStage.Base)
            {
                for (int i = 0; i < RingBlades; i++)
                {
                    _field.Launch(new PlayerProjectile(
                        weapon, origin, Rotate(facing, i * (360f / RingBlades)), Math.Max(1, damage - 1),
                        extraPierces: 99, isShard: true, overrideRange: RingRange, overrideSpeed: RingSpeed));
                }
            }
        }

        // 태양의 대검: 베기마다 햇살 파동, 세 번째에 빛기둥. 진화하면 파동이 제 피해로 꿰뚫고, 각성하면 해가 광선을 내리쬐고 세 번째에 떨어진다.
        private void SwingSunGreatsword(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> struck = Slash(weapon, origin, facing, damage);
            bool third = NextSwing(weapon.Id, SunPillarEvery) == SunPillarEvery;
            SunGreatswordFollowUp(weapon, stage, origin, facing, damage, struck, third);
        }

        /// <summary>
        /// 태양의 대검의 베기 뒤에 이어지는 것: 햇살 파동, 각성한 해의 광선, <paramref name="pillar"/> 면 빛기둥.
        /// 콤보 동작은 베기 판정을 스스로 하고 이것만 부른다.
        /// </summary>
        /// <param name="struck">이번 베기에 이미 맞은 적. 파동과 광선이 건너뛴다.</param>
        public void SunGreatswordFollowUp(
            Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage, List<WeaponTarget> struck, bool pillar)
        {
            LaunchWave(weapon, origin, facing, struck, SunWaveRange, stage == WeaponStage.Base ? 1 : damage, SunWaveSpeed);
            if (stage == WeaponStage.Awakened)
            {
                List<WeaponTarget> lit = Around(origin, SunBeamReach);
                lit.RemoveAll(target => Contains(struck, target));
                if (lit.Count > 0)
                {
                    SortByDistance(lit, origin);
                    AddZone(WeaponZoneKind.Ripple, weapon, lit[0].Brain.Position, 0.6f, 0.25f);
                    _field.Strike(weapon, lit[0], damage, origin, melee: false);
                }

                if (pillar)
                {
                    CombatVector fall = StopAtWall(origin, origin + (facing * SunFallDistance));
                    AddZone(WeaponZoneKind.Ripple, weapon, fall, SunFallRadius, SunFallDelay + 0.3f);
                    After(SunFallDelay, () => StrikeAll(weapon, Around(fall, SunFallRadius), damage * 3, fall, melee: false));
                }

                return;
            }

            if (pillar)
            {
                CombatVector spot = StopAtWall(origin, origin + (facing * SunPillarDistance));
                AddZone(WeaponZoneKind.Ripple, weapon, spot, SunPillarRadius, 0.5f);
                StrikeAll(weapon, Around(spot, SunPillarRadius), damage * 2, spot, melee: false);
            }
        }

        // 던진 순간: 바람 부메랑은 진화하면 엇갈리는 한 쌍, 각성하면 세 개가 난다.
        private void ThrownGrass(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            if (shot.Weapon.Id != "W011" || stage == WeaponStage.Base)
            {
                return;
            }

            LaunchTwin(shot, owner, TwinAngle, stage);
            if (stage == WeaponStage.Awakened)
            {
                LaunchTwin(shot, owner, -TwinAngle, stage);
            }
        }

        private void LaunchTwin(PlayerProjectile shot, CombatVector owner, float degrees, WeaponStage stage)
        {
            var twin = new PlayerProjectile(
                shot.Weapon, owner, Rotate(shot.Direction, degrees), shot.Damage,
                isShard: true, overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
            twin.SetStage(stage, false);
            _field.Launch(twin);
        }

        // 돌아서는 자리(꽂힌 자리)에서. 처리했으면 true.
        private bool TurnGrass(PlayerProjectile shot, CombatVector at)
        {
            Weapon weapon = shot.Weapon;
            if (weapon.Id == "W011")
            {
                if (shot.Stage == WeaponStage.Awakened)
                {
                    Whirl(weapon, at, WhirlRadius, WhirlSeconds, 1, slow: false);
                }

                return true;
            }

            if (weapon.Id != "W013" || weapon.EffectKind != WeaponEffectKind.None)
            {
                return false;
            }

            if (shot.Stage == WeaponStage.Awakened)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, at, BoltRadius, 0.35f);
                StrikeAll(weapon, Around(at, BoltRadius), shot.Damage * 2, at, melee: false);
                LeaveStormPath(weapon, shot.Origin, at);
            }

            Gust(weapon, at);
            if (shot.Stage == WeaponStage.Evolved)
            {
                Whirl(weapon, at, SpearWhirlRadius, WhirlSeconds, 1, slow: true);
            }

            return true;
        }

        // 각성한 바람 부메랑의 곁 부메랑도 멈춘 자리에서 회오리가 된다.
        private void EndedGrassShard(PlayerProjectile shot)
        {
            if (shot.IsShard && shot.Weapon.Id == "W011" && shot.Stage == WeaponStage.Awakened)
            {
                Whirl(shot.Weapon, shot.Position, WhirlRadius, WhirlSeconds, 1, slow: false);
            }
        }

        private void Gust(Weapon weapon, CombatVector at)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, at, GustRadius, 0.35f);
            foreach (WeaponTarget target in Around(at, GustRadius))
            {
                CombatVector away = target.Brain.Position - at;
                Push(target, (away.Length < 0.01f ? new CombatVector(1f, 0f) : away.Normalized) * GustPush);
                _field.Strike(weapon, target, 1, at, melee: false);
            }
        }

        private void LeaveStormPath(Weapon weapon, CombatVector from, CombatVector to)
        {
            CombatVector path = to - from;
            int count = Math.Max(1, (int)(path.Length / PathStormGap));
            for (int i = 1; i <= count; i++)
            {
                AddZone(WeaponZoneKind.Blizzard, weapon, from + (path * (i / (float)count)), PathStormRadius, PathStormSeconds);
            }
        }

        // 회오리: 반경 안의 적을 조금씩 가운데로 빨아들이고 1초마다 친다.
        private void Whirl(Weapon weapon, CombatVector center, float radius, float seconds, int damage, bool slow)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, center, radius, seconds);
            int ticks = (int)(seconds / WhirlTick);
            for (int i = 1; i <= ticks; i++)
            {
                bool strike = i % 2 == 0;
                After(i * WhirlTick, () =>
                {
                    List<WeaponTarget> caught = Around(center, radius);
                    foreach (WeaponTarget target in caught)
                    {
                        CombatVector inward = center - target.Brain.Position;
                        float pull = Math.Min(WhirlPull, inward.Length - WhirlStopDistance);
                        if (pull > 0f)
                        {
                            Push(target, inward.Normalized * pull);
                        }

                        if (slow)
                        {
                            target.Brain.Status.ApplySlow(WhirlTick * 2f);
                        }
                    }

                    if (strike)
                    {
                        StrikeAll(weapon, caught, damage, center, melee: false);
                    }
                });
            }
        }

        // 무기별 휘두른 횟수를 1..every 로 센다.
        private int NextSwing(string weaponId, int every)
        {
            _stageSwings.TryGetValue(weaponId, out int swings);
            swings = (swings % every) + 1;
            _stageSwings[weaponId] = swings;
            return swings;
        }
    }
}
