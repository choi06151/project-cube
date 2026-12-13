using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 진화·각성한 무기의 바뀐 공격(docs/design/주무기-도감-개편.md 진화·각성 표). 지금은 공용 근접 5종(W002~W005, W009)만 있다.
    /// 없는 무기·단계는 기본 공격을 그대로 쓴다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float OakReachScale = 1.4f;
        private const float OakExtraHalfAngle = 20f;
        private const float SproutReach = 5.5f;
        private const float RootDelay = 0.25f;
        private const float RootHalfAngle = 10f;
        private const float GuardThrustGap = 0.12f;
        private const float DragoonReach = 7f;
        private const float DragoonHalfAngle = 8f;
        private const float WallBurstDelay = 0.2f;
        private const float WallBurstRadius = 1.6f;
        private const float GongWaveRange = 4f;
        private const float GateReachScale = 1.5f;
        private const float GatePush = 4f;
        private const float ForgeRippleDelay = 0.12f;
        private const float ForgeRippleRadius = 2.2f;
        private const float ForgeImpactShare = 0.7f;
        private const float CrackReach = 5f;
        private const float CrackHalfAngle = 10f;
        private const int QuakeEvery = 3;
        private const float QuakeRadius = 9f;
        private const float WindBladeRange = 6f;
        private const float WindBladeSpeed = 12f;
        private const float TyphoonReach = 9f;
        private const float TyphoonHalfAngle = 60f;
        private const float TyphoonPush = 7f;

        private readonly Dictionary<string, int> _stageSwings = new();

        /// <summary>휘두르는 순간 적 탄을 되돌리는가. 냄비 뚜껑은 진화하면(징 방패) 되돌린다.</summary>
        public static bool Reflects(Weapon weapon, WeaponStage stage)
        {
            return Reflects(weapon) || (weapon.Id == "W004" && stage != WeaponStage.Base);
        }

        // 단계 공격이 있으면 치고 true. 없으면 기본 공격으로 넘긴다.
        private bool TrySwingStaged(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            bool awakened = stage == WeaponStage.Awakened;
            switch (weapon.Id)
            {
                case "W002":
                    if (awakened)
                    {
                        GrowSprout(weapon, origin, facing, damage);
                    }
                    else
                    {
                        Slash(weapon, origin, facing, damage, weapon.Range * OakReachScale, weapon.HalfAngleDegrees + OakExtraHalfAngle);
                    }

                    return true;
                case "W003":
                    if (awakened)
                    {
                        ChargeThrough(weapon, origin, facing, damage);
                    }
                    else
                    {
                        Slash(weapon, origin, facing, damage);
                        After(GuardThrustGap, () => Slash(weapon, origin, facing, damage));
                        After(GuardThrustGap * 2f, () => Slash(weapon, origin, facing, damage));
                    }

                    return true;
                case "W004":
                    if (awakened)
                    {
                        RamWithShield(weapon, origin, facing, damage);
                    }
                    else
                    {
                        List<WeaponTarget> struck = Slash(weapon, origin, facing, damage);
                        struck.ForEach(target => Push(target, Away(target, origin, facing) * weapon.EffectStrength));
                        LaunchWave(weapon, origin, facing, struck, GongWaveRange);
                    }

                    return true;
                case "W005":
                    if (awakened)
                    {
                        BreakMountain(weapon, origin, facing, damage);
                    }
                    else
                    {
                        HammerRipple(weapon, origin, facing, damage);
                    }

                    return true;
                case "W009":
                    if (awakened)
                    {
                        BlowTyphoon(weapon, origin, facing, damage);
                    }
                    else
                    {
                        List<WeaponTarget> fanned = Slash(weapon, origin, facing, damage);
                        fanned.ForEach(target => Push(target, LeftOf(facing) * weapon.EffectStrength));
                        LaunchWave(weapon, origin, facing, fanned, WindBladeRange, damage, WindBladeSpeed);
                    }

                    return true;
                default:
                    return false;
            }
        }

        // 세계수 새순: 가지가 화면 절반까지 자라 베고, 잠시 뒤 땅에서 뿌리 창이 앞으로 솟는다.
        private void GrowSprout(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            Slash(weapon, origin, facing, damage, SproutReach, weapon.HalfAngleDegrees + OakExtraHalfAngle);
            After(RootDelay, () => Slash(weapon, origin, facing, damage, SproutReach + 0.5f, RootHalfAngle, others: false));
        }

        // 용기병의 창: 화면을 가로질러 찌르고, 꿴 적을 끝(또는 벽)까지 끌고 가 그 자리에서 터뜨린다.
        // PROVISIONAL: 플레이어는 움직이지 않는다(돌진 이동은 화면 쪽에서 나중에).
        private void ChargeThrough(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            CombatVector end = StopAtWall(origin, origin + (facing * DragoonReach));
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage, DragoonReach, DragoonHalfAngle))
            {
                Push(target, end - target.Brain.Position - (facing * target.Radius));
                CombatVector burstAt = target.Brain.Position;
                After(WallBurstDelay, () => Burst(weapon, burstAt, damage));
            }
        }

        // 성문 방패: 넓게 밀어붙인다. 벽에 막힌 적은 그 자리에서 터진다.
        private void RamWithShield(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage, weapon.Range * GateReachScale, weapon.HalfAngleDegrees))
            {
                if (Push(target, Away(target, origin, facing) * GatePush))
                {
                    CombatVector burstAt = target.Brain.Position;
                    After(WallBurstDelay, () => Burst(weapon, burstAt, damage));
                }
            }
        }

        // 대장간 망치: 내려찍은 자리에서 땅으로 파문이 퍼져 휘두르기 밖의 적을 비틀거리게 한다.
        private void HammerRipple(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> struck = Slash(weapon, origin, facing, damage);
            struck.ForEach(target => target.Brain.Status.ApplyStagger(weapon.EffectStrength));
            CombatVector impact = StopAtWall(origin, origin + (facing * (weapon.Range * ForgeImpactShare)));
            After(ForgeRippleDelay, () => Ripple(weapon, impact, ForgeRippleRadius, struck));
        }

        // 산을 부수는 망치: 네 방향으로 균열이 뻗고, 세 번째 내려찍기마다 화면 전체가 흔들린다.
        private void BreakMountain(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            HammerRipple(weapon, origin, facing, damage);
            for (int turn = 0; turn < 4; turn++)
            {
                CombatVector direction = Rotate(facing, turn * 90f);
                Slash(weapon, origin, direction, Math.Max(1, damage - 1), CrackReach, CrackHalfAngle, innerReach: weapon.Range, others: false);
            }

            _stageSwings.TryGetValue(weapon.Id, out int swings);
            swings++;
            _stageSwings[weapon.Id] = swings % QuakeEvery;
            if (swings % QuakeEvery == 0)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, origin, QuakeRadius, 0.6f);
                List<WeaponTarget> shaken = Around(origin, QuakeRadius);
                shaken.RemoveAll(target => (target.Brain.Position - origin).Length <= CrackReach);
                shaken.ForEach(target => target.Brain.Status.ApplyStagger(weapon.EffectStrength));
                StrikeAll(weapon, shaken, damage, origin, melee: false);
            }
        }

        // 태풍 부채: 앞쪽 넓은 띠의 적을 전부 멀리 날려 벽에 처박는다.
        private void BlowTyphoon(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage, TyphoonReach, TyphoonHalfAngle))
            {
                Push(target, facing * TyphoonPush);
            }
        }

        private void LaunchWave(
            Weapon weapon, CombatVector origin, CombatVector facing, List<WeaponTarget> struck, float range, int damage = 1, float speed = WaveSpeed)
        {
            var wave = new PlayerProjectile(
                weapon, StopAtWall(origin, origin + (facing * WaveStartDistance)), facing, damage, extraPierces: 99,
                isShard: true, overrideRange: range, overrideSpeed: speed)
            {
                Radius = 0.35f,
            };
            struck.ForEach(target => wave.Ignore(target.Id));
            _field.Launch(wave);
        }

        private void Ripple(Weapon weapon, CombatVector center, float radius, List<WeaponTarget> except)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, center, radius, 0.45f);
            List<WeaponTarget> reached = Around(center, radius);
            reached.RemoveAll(target => !IsConnected(center, target.Brain.Position) || Contains(except, target));
            reached.ForEach(target => target.Brain.Status.ApplyStagger(weapon.EffectStrength));
            StrikeAll(weapon, reached, 1, center, melee: false);
        }

        private void Burst(Weapon weapon, CombatVector center, int damage)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, center, WallBurstRadius, 0.35f);
            StrikeAll(weapon, Around(center, WallBurstRadius), damage, center, melee: false);
        }
    }
}
