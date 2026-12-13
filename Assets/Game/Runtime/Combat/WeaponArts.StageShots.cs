using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 진화·각성한 공용 투척 무기 4종의 바뀐 던지기(docs/design/주무기-도감-개편.md 진화·각성 표).
    /// 돌(끝없이 나온다·운석), 물 단지(돌아온다·웅덩이·폭풍), 줄 달린 추(끌어온다·갈고 모아 터뜨린다), 양철 원반(세 번 튀고 돌아온다·갈라진다).
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float PavingBurstRadius = 1.2f;
        private const float MeteorDelay = 0.4f;
        private const float MeteorRadius = 2.5f;
        private const int MeteorDamageScale = 2;
        private const float PuddleRadius = 1.6f;
        private const float PuddleSeconds = 6f;
        private const float PuddleWetSeconds = 1f;
        private const float StormRadius = 3f;
        private const int StormStrikes = 8;
        private const float StormInterval = 1f;
        private const float DragStopDistance = 1.2f;
        private const float DragMaxDistance = 3.5f;
        private const float SpinRadius = 2f;
        private const float GatherRadius = 4f;
        private const float GatherStopDistance = 0.8f;
        private const float GatherBurstDelay = 0.15f;
        private const float GatherBurstRadius = 1.8f;
        private const float SplitDegrees = 30f;
        private const float SplitRange = 4f;
        private const int SawDiscExtraBounces = 2;

        private readonly HashSet<PlayerProjectile> _turned = new();
        private CombatVector _owner;

        /// <summary>던져도 손에 남는가(진화한 돌은 주머니에서 끝없이 나온다).</summary>
        public static bool KeepsAfterThrow(Weapon weapon, WeaponStage stage) => weapon.Id == "W001" && stage != WeaponStage.Base;

        /// <summary>일회 투척인데도 손으로 돌아오는가(진화한 물 단지·양철 원반).</summary>
        public static bool ReturnsHome(Weapon weapon, WeaponStage stage) => (weapon.Id == "W006" || weapon.Id == "W008") && stage != WeaponStage.Base;

        /// <summary>단계로 늘어나는 벽 튐 횟수(톱날 원반은 세 번 튄다).</summary>
        public static int StageBounces(Weapon weapon, WeaponStage stage)
        {
            if (IsBookWeapon(weapon, "W026"))
            {
                return stage == WeaponStage.Base ? RingBounces : RingBounces + 1;
            }

            if (IsBookWeapon(weapon, "W049"))
            {
                return stage == WeaponStage.Base ? 0 : TwinBeamBends;
            }

            return weapon.Id == "W008" && stage != WeaponStage.Base ? SawDiscExtraBounces : 0;
        }

        /// <summary>던진 직후 부른다. 단계를 투척물에 적고, 던지는 순간의 효과(유성추가 주변을 가는 것)를 낸다.</summary>
        /// <param name="charge">좌클릭으로 모은 정도(0~1). 모으지 않는 무기는 0.</param>
        public void Thrown(PlayerProjectile shot, WeaponStage stage, CombatVector owner, float charge = 0f)
        {
            shot.SetStage(stage, ReturnsHome(shot.Weapon, stage));
            _owner = owner;
            ThrownGrass(shot, stage, owner);
            ThrownForest(shot, stage, owner, charge);
            ThrownSnow(shot, stage, owner);
            ThrownIce(shot, stage, owner);
            ThrownVolcano(shot, stage, owner);
            ThrownLake(shot, stage, owner);
            ThrownDesert(shot, stage, owner);
            ThrownCrystal(shot, stage, owner);
            ThrownMushroom(shot, stage, owner);
            if (shot.Weapon.Id == "W007" && stage == WeaponStage.Awakened)
            {
                AddZone(WeaponZoneKind.Ripple, shot.Weapon, owner, SpinRadius, 0.3f);
                StrikeAll(shot.Weapon, Around(owner, SpinRadius), shot.Damage, owner, melee: false);
            }
        }

        private void StageShotHit(PlayerProjectile shot, WeaponTarget target, CombatVector impact)
        {
            Weapon weapon = shot.Weapon;
            ForestShotHit(shot, target);
            if (weapon.Id == "W001" && shot.Stage == WeaponStage.Evolved)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, impact, PavingBurstRadius, 0.3f);
                List<WeaponTarget> near = Around(impact, PavingBurstRadius);
                near.RemoveAll(other => other.Id == target.Id);
                StrikeAll(weapon, near, 1, impact, melee: false);
            }
            else if (weapon.Id == "W007" && shot.Stage == WeaponStage.Evolved)
            {
                CombatVector toOwner = _owner - target.Brain.Position;
                float pull = Math.Min(DragMaxDistance, toOwner.Length - DragStopDistance);
                if (pull > 0f)
                {
                    Push(target, toOwner.Normalized * pull);
                }
            }
        }

        // 돌아오기 시작한 자리(떨어진 자리)에서.
        private void StageTurn(PlayerProjectile shot, CombatVector at)
        {
            Weapon weapon = shot.Weapon;
            if (TurnGrass(shot, at) || shot.Stage == WeaponStage.Base)
            {
                return;
            }

            if (weapon.Id == "W006")
            {
                AddZone(WeaponZoneKind.Ripple, weapon, at, weapon.EffectRadius, 0.4f);
                Around(at, weapon.EffectRadius).ForEach(near => near.Brain.Status.ApplyWet(weapon.EffectStrength));
                bool storm = shot.Stage == WeaponStage.Awakened;
                AddZone(WeaponZoneKind.Pool, weapon, at, storm ? StormRadius : PuddleRadius, storm ? StormStrikes * StormInterval : PuddleSeconds);
                if (storm)
                {
                    int damage = shot.Damage;
                    for (int i = 1; i <= StormStrikes; i++)
                    {
                        After(i * StormInterval, () => StrikeLightning(weapon, at, damage));
                    }
                }
            }
            else if (weapon.Id == "W007" && shot.Stage == WeaponStage.Awakened)
            {
                foreach (WeaponTarget target in Around(at, GatherRadius))
                {
                    CombatVector toCenter = at - target.Brain.Position;
                    float pull = toCenter.Length - GatherStopDistance;
                    if (pull > 0f)
                    {
                        Push(target, toCenter.Normalized * pull);
                    }
                }

                int burstDamage = shot.Damage * MeteorDamageScale;
                After(GatherBurstDelay, () =>
                {
                    AddZone(WeaponZoneKind.Ripple, weapon, at, GatherBurstRadius, 0.4f);
                    StrikeAll(weapon, Around(at, GatherBurstRadius), burstDamage, at, melee: false);
                });
            }
        }

        private void StageBounce(PlayerProjectile shot, CombatVector at)
        {
            IceBounce(shot, at);
            if (shot.Weapon.Id == "W008" && shot.Stage == WeaponStage.Awakened)
            {
                _field.Launch(new PlayerProjectile(
                    shot.Weapon, at, Rotate(shot.Direction, SplitDegrees), shot.Damage,
                    isShard: true, overrideRange: SplitRange, overrideSpeed: shot.Speed));
            }
        }

        // 손으로 돌아오지 않고 멈춘 자리에서. 처리했으면 기본 착탄 효과를 건너뛴다.
        private bool StageShotEnded(PlayerProjectile shot)
        {
            _turned.Remove(shot);
            if (shot.ReturnsHome && shot.ReturnedToOwner)
            {
                // 떨어진 자리의 효과는 돌아서던 때 이미 냈다. 손에서 또 터지지 않는다.
                return true;
            }

            EndedForest(shot);
            if (shot.Weapon.Id == "W001" && shot.Stage == WeaponStage.Awakened)
            {
                Weapon weapon = shot.Weapon;
                CombatVector at = shot.Position;
                int damage = shot.Damage * MeteorDamageScale;
                AddZone(WeaponZoneKind.Ripple, weapon, at, MeteorRadius, MeteorDelay + 0.3f);
                After(MeteorDelay, () => StrikeAll(weapon, Around(at, MeteorRadius), damage, at, melee: false));
            }

            return false;
        }

        private void StrikeLightning(Weapon weapon, CombatVector center, int damage)
        {
            List<WeaponTarget> near = Around(center, StormRadius);
            if (near.Count == 0)
            {
                return;
            }

            SortByDistance(near, center);
            WeaponTarget struck = near[0];
            AddZone(WeaponZoneKind.Ripple, weapon, struck.Brain.Position, 0.6f, 0.25f);
            struck.Brain.Status.ApplyWet(PuddleWetSeconds * 3f);
            _field.Strike(weapon, struck, damage, center, melee: false);
        }

        private void TickPuddle(WeaponZone zone)
        {
            Around(zone.Position, zone.Radius).ForEach(target => target.Brain.Status.ApplyWet(PuddleWetSeconds));
        }
    }
}
