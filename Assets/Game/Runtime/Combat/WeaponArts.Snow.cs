using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 설원 주무기 5종(W020~W024)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 얼음 곡괭이·눈덩이 투석구·서리 쌍검은 기본 공격도 여기서 낸다. 설인의 대망치·겨울왕의 깃발창의 기본 공격은
    /// 옛 고유 공격(늦은 부채꼴·꽂는 깃발)을 그대로 쓰고, 깃발창은 끝까지 모았을 때만 꽂는다(좌클릭 차징).
    /// 동결과 "깨짐"(언 적을 치면 크게 다치고 녹는다)은 docs/design/효과-연계-용어집.md 의 동결을 따른다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const int ColdScale = 2;
        private const float IcicleDelay = 0.15f;
        private const float IcicleRadius = 1.2f;
        private const float ChillSlowSeconds = 2f;
        private const float FreezeSeconds = 2f;
        private const float PickFreezeSeconds = 1.5f;
        private const int ShatterScale = 2;
        private const float ShatterSpread = 2.2f;
        private const float SnowBurstRadius = 1.6f;
        private const float SnowballGrowth = 0.08f;
        private const float SnowballMaxRadius = 1f;
        private const float AvalancheBallDegrees = 15f;
        private const float AvalancheBurstRadius = 2.5f;
        private const int RollingPierces = 99;
        private const int BladeChillToFreeze = 6;
        private const int FlowerEvery = 6;
        private const float FlowerDistance = 1.2f;
        private const float FlowerRadius = 2f;
        private const float DartReach = 5f;
        private const int DartTargets = 3;
        private const float DartShatterDelay = 1f;
        private const float MaulWaveGap = 0.3f;
        private const int MaulWaves = 3;
        private const float PillarDelay = 0.3f;
        private const float PillarFreezeSeconds = 1.5f;
        private const float ScreenRadius = 10f;
        private const int BannerChillToFreeze = 3;
        private const float BannerChillTick = 1f;

        private readonly Dictionary<int, int> _chill = new();
        private readonly Dictionary<WeaponZone, WeaponStage> _bannerStages = new();

        /// <summary>진화로 더 뚫는 적 수(구르는 눈덩이·화룡포).</summary>
        public static int StagePierces(Weapon weapon, WeaponStage stage)
        {
            return (IsBookWeapon(weapon, "W021") || IsBookWeapon(weapon, "W033")) && stage != WeaponStage.Base ? RollingPierces : 0;
        }

        // 지금 도감의 그 무기인가. 같은 번호의 옛 무기(테스트 전용)는 아니다.
        private static bool IsBookWeapon(Weapon weapon, string id) => weapon.Id == id && ReferenceEquals(weapon, WeaponCatalog.ById(id));

        // 설원 근접 무기. 처리했으면 true.
        private bool TrySwingSnow(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage, float charge)
        {
            if (IsBookWeapon(weapon, "W020"))
            {
                PickIce(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W022"))
            {
                SliceFrost(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W023") && stage != WeaponStage.Base)
            {
                ShakeMountain(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W024"))
            {
                if (charge >= 1f)
                {
                    PlantWinterBanner(weapon, stage, origin, facing);
                }
                else
                {
                    Slash(weapon, origin, facing, damage, weapon.Range, ThrustHalfAngle);
                }

                return true;
            }

            return false;
        }

        // 얼음 곡괭이: 느려진(언) 적에게 두 배. 진화하면 고드름이 솟고, 각성하면 찍을 때마다 얼리고 언 적은 깨뜨린다.
        private void PickIce(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            ShowSlash(weapon, origin, facing, weapon.Range, weapon.HalfAngleDegrees);
            bool landed = _field.StrikeOthers(weapon, origin, facing, weapon.Range, damage);
            List<WeaponTarget> hit = InReach(weapon, origin, facing);
            foreach (WeaponTarget target in hit)
            {
                EnemyStatus status = target.Brain.Status;
                if (stage == WeaponStage.Awakened && status.IsFrozen)
                {
                    landed |= Shatter(weapon, target, damage, origin, spread: true);
                    continue;
                }

                landed |= _field.Strike(weapon, target, status.IsSlowed || status.IsFrozen ? damage * ColdScale : damage, origin, melee: true);
                if (stage == WeaponStage.Awakened)
                {
                    status.ApplyFreeze(PickFreezeSeconds);
                }
            }

            WearIf(landed, weapon);
            if (stage == WeaponStage.Base || hit.Count == 0)
            {
                return;
            }

            CombatVector spot = hit[0].Brain.Position;
            After(IcicleDelay, () =>
            {
                AddZone(WeaponZoneKind.Ripple, weapon, spot, IcicleRadius, 0.3f);
                List<WeaponTarget> pierced = Around(spot, IcicleRadius);
                pierced.RemoveAll(target => Contains(hit, target));
                pierced.ForEach(target => target.Brain.Status.ApplySlow(ChillSlowSeconds));
                StrikeAll(weapon, pierced, 1, spot, melee: false);
            });
        }

        // 서리 쌍검: 맞을수록 식다가 여섯 번째에 언다. 진화하면 여섯 번째 베기에 얼음꽃이 터지고,
        // 각성하면 둘레의 적 사이를 건너뛰며 베고 1초 뒤 전부 깨진다.
        private void SliceFrost(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> hit = Slash(weapon, origin, facing, damage);
            hit.ForEach(target => Chill(target, 1, BladeChillToFreeze));
            if (stage == WeaponStage.Base)
            {
                return;
            }

            if (NextSwing(weapon.Id, FlowerEvery) == FlowerEvery)
            {
                CombatVector flower = StopAtWall(origin, origin + (facing * FlowerDistance));
                AddZone(WeaponZoneKind.Ripple, weapon, flower, FlowerRadius, 0.45f);
                List<WeaponTarget> bloomed = Around(flower, FlowerRadius);
                StrikeAll(weapon, bloomed, damage * ColdScale, flower, melee: false);
                bloomed.ForEach(target => Chill(target, 2, BladeChillToFreeze));
            }

            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            List<WeaponTarget> prey = Around(origin, DartReach);
            prey.RemoveAll(target => Contains(hit, target));
            SortByDistance(prey, origin);
            if (prey.Count > DartTargets)
            {
                prey.RemoveRange(DartTargets, prey.Count - DartTargets);
            }

            foreach (WeaponTarget target in prey)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.6f, DartShatterDelay);
                _field.Strike(weapon, target, damage, origin, melee: false);
                Chill(target, 1, BladeChillToFreeze);
            }

            After(DartShatterDelay, () => prey.ForEach(target =>
            {
                if (target.Brain.Status.IsFrozen)
                {
                    Shatter(weapon, target, damage, target.Brain.Position, spread: false);
                }
                else
                {
                    AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.8f, 0.3f);
                    _field.Strike(weapon, target, damage * ColdScale, target.Brain.Position, melee: false);
                }
            }));
        }

        // 설인의 대망치(진화 이상): 늦은 눈 충격파가 세 번 연달아 나간다. 각성하면 화면 전체에서 얼음 기둥이 솟아 얼린다.
        private void ShakeMountain(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            Slash(weapon, origin, facing, damage);
            for (int i = 0; i < MaulWaves; i++)
            {
                After(AvalancheDelay + (i * MaulWaveGap), () =>
                {
                    foreach (WeaponTarget target in Slash(weapon, origin, facing, damage, weapon.EffectRadius, AvalancheHalfAngle))
                    {
                        Push(target, facing * weapon.EffectStrength);
                    }
                });
            }

            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            After(PillarDelay, () =>
            {
                AddZone(WeaponZoneKind.Ripple, weapon, origin, ScreenRadius, 0.6f);
                foreach (WeaponTarget target in Around(origin, ScreenRadius))
                {
                    AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.7f, 0.4f);
                    target.Brain.Status.ApplyFreeze(PillarFreezeSeconds);
                    _field.Strike(weapon, target, damage, target.Brain.Position, melee: false);
                }
            });
        }

        // 겨울왕의 깃발창을 끝까지 모아 꽂는다. 진화하면 구역이 두 배고 안의 적이 서서히 얼며, 각성하면 화면 전체가 눈보라다.
        private void PlantWinterBanner(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing)
        {
            float radius = stage == WeaponStage.Base ? weapon.EffectRadius
                : stage == WeaponStage.Evolved ? weapon.EffectRadius * 2f : ScreenRadius;
            WeaponZone banner = AddZone(
                WeaponZoneKind.Blizzard, weapon, StopAtWall(origin, origin + (facing * BannerPlantDistance)), radius, PlantedSeconds);
            banner.Direction = facing;
            if (stage == WeaponStage.Base)
            {
                return;
            }

            _bannerStages[banner] = stage;
            for (int i = 1; i <= (int)(PlantedSeconds / BannerChillTick); i++)
            {
                After(i * BannerChillTick, () =>
                {
                    if (_zones.Contains(banner))
                    {
                        Around(banner.Position, banner.Radius).ForEach(target => Chill(target, 1, BannerChillToFreeze));
                    }
                });
            }
        }

        // 뽑은 깃발(진화 이상): 구역 안의 언 적이 전부 깨진다.
        private void ShatterBanner(WeaponZone banner, Weapon weapon, int damage)
        {
            if (!_bannerStages.Remove(banner))
            {
                return;
            }

            AddZone(WeaponZoneKind.Ripple, weapon, banner.Position, banner.Radius, 0.5f);
            foreach (WeaponTarget target in Around(banner.Position, banner.Radius))
            {
                if (target.Brain.Status.IsFrozen)
                {
                    Shatter(weapon, target, damage, banner.Position, spread: false);
                }
            }
        }

        // 던진 순간: 각성한 눈덩이 투석구는 거대한 눈덩이 셋을 굴린다.
        private void ThrownSnow(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            if (!IsBookWeapon(shot.Weapon, "W021") || stage != WeaponStage.Awakened)
            {
                return;
            }

            foreach (float degrees in new[] { AvalancheBallDegrees, -AvalancheBallDegrees })
            {
                var ball = new PlayerProjectile(
                    shot.Weapon, owner, Rotate(shot.Direction, degrees), shot.Damage, extraPierces: RollingPierces,
                    isShard: true, overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
                ball.SetStage(stage, false);
                _field.Launch(ball);
            }
        }

        // 날아가는 동안: 진화한 눈덩이는 구르며 커진다.
        private void GrowSnowball(PlayerProjectile shot, CombatVector from)
        {
            if (IsBookWeapon(shot.Weapon, "W021") && shot.Stage != WeaponStage.Base)
            {
                shot.Radius = Math.Min(SnowballMaxRadius, shot.Radius + ((shot.Position - from).Length * SnowballGrowth));
            }
        }

        // 멈춘 자리: 눈덩이가 터져 둘레를 느리게 한다. 각성한 눈덩이는 얼리고 두 배로 다치게 한다.
        private void EndedSnow(PlayerProjectile shot)
        {
            if (!IsBookWeapon(shot.Weapon, "W021"))
            {
                return;
            }

            Weapon weapon = shot.Weapon;
            CombatVector at = shot.Position;
            bool awakened = shot.Stage == WeaponStage.Awakened;
            float radius = awakened ? AvalancheBurstRadius : SnowBurstRadius + Math.Max(0f, shot.Radius - 0.3f);
            AddZone(WeaponZoneKind.Ripple, weapon, at, radius, 0.4f);
            List<WeaponTarget> caught = Around(at, radius);
            foreach (WeaponTarget target in caught)
            {
                target.Brain.Status.ApplySlow(ChillSlowSeconds);
                if (awakened)
                {
                    target.Brain.Status.ApplyFreeze(FreezeSeconds);
                }
            }

            StrikeAll(weapon, caught, awakened ? shot.Damage * ColdScale : 1, at, melee: false);
        }

        // 식힌다: 느려지고, 쌓인 냉기가 threshold 에 닿으면 언다.
        private void Chill(WeaponTarget target, int amount, int threshold)
        {
            target.Brain.Status.ApplySlow(ChillSlowSeconds);
            _chill.TryGetValue(target.Id, out int cold);
            cold += amount;
            if (cold >= threshold)
            {
                target.Brain.Status.ApplyFreeze(FreezeSeconds);
                cold = 0;
            }

            _chill[target.Id] = cold;
        }

        // 언 적을 깨뜨린다: 크게 다치고 녹는다. spread 면 둘레의 적이 대신 언다.
        private bool Shatter(Weapon weapon, WeaponTarget target, int damage, CombatVector from, bool spread)
        {
            CombatVector at = target.Brain.Position;
            target.Brain.Status.ClearFreeze();
            AddZone(WeaponZoneKind.Ripple, weapon, at, spread ? ShatterSpread : 0.8f, 0.35f);
            bool landed = _field.Strike(weapon, target, damage * ShatterScale, from, melee: false);
            if (spread)
            {
                foreach (WeaponTarget near in Around(at, ShatterSpread))
                {
                    if (near.Id != target.Id)
                    {
                        near.Brain.Status.ApplyFreeze(PickFreezeSeconds);
                    }
                }
            }

            return landed;
        }
    }
}
