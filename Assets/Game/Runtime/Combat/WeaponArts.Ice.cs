using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 빙판 주무기 5종(W025~W029)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 낚시 작살(그물로 끌어오기)·거울 방패(탄 되돌리기)·빙룡창(낮게 날며 꿰뚫기)의 기본 공격은 옛 고유 공격을 쓰고,
    /// 얼음 고리(튀고 돌아오기)·빙상검(미끄러지며 베기)과 빙룡창의 동결은 여기서 더한다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float SkewerHalfWidth = 0.6f;
        private const float SkewerCatchUp = 2f;
        private const float SlamDelay = 0.25f;
        private const float SlamRadius2 = 2.5f;
        private const float SlamStaggerSeconds = 0.8f;
        private const int RingBounces = 2;
        private const float RingTwinDegrees = -15f;
        private const int RingBounceBonus = 1;
        private const float TrailHalfWidth = 0.8f;
        private const float RingSplitDegrees = 30f;
        private const float RingSplitRange = 4f;
        private const float SlideLength = 3f;
        private const float FlashLength = 8f;
        private const float SlideHalfWidth = 0.6f;
        private const float IceTrailGap = 1f;
        private const float IceTrailRadius = 0.7f;
        private const float IceTrailSeconds = 5f;
        private const float FlashDelay = 0.5f;
        private const int FlashScale = 3;
        private const int MirrorReflectScale = 3;
        private const float LightShotRange = 6f;
        private const float LightShotSpeed = 12f;
        private const int Mirrors = 6;
        private const float MirrorOrbit = 2f;
        private const float MirrorReach = 1.4f;
        private const float MirrorGuard = 2.5f;
        private const float BreathFreezeSeconds = 1.5f;
        private const float BreathDegrees = 10f;
        private const float DragonRadius = 10f;
        private const float DragonFreezeSeconds = 3f;

        private readonly Dictionary<PlayerProjectile, List<int>> _skewered = new();
        private readonly Dictionary<PlayerProjectile, CombatVector> _trailFrom = new();

        /// <summary>휘두를 때 플레이어가 앞으로 미끄러지는 거리(빙상검). 없으면 0.</summary>
        public static float SlideDistance(Weapon weapon, WeaponStage stage)
        {
            if (!IsBookWeapon(weapon, "W027"))
            {
                return 0f;
            }

            return stage == WeaponStage.Awakened ? FlashLength : SlideLength;
        }

        /// <summary>되돌린 적 탄의 피해 배율.</summary>
        public static int ReflectedDamageScale(Weapon weapon, WeaponStage stage)
        {
            if (IsBookWeapon(weapon, "W028"))
            {
                return MirrorReflectScale;
            }

            return weapon.Id == "W004" && stage == WeaponStage.Awakened ? MirrorReflectScale : 1;
        }

        /// <summary>휘두르지 않아도 이 거리 안의 적 탄을 모두 되돌린다(거울 성채). 없으면 0.</summary>
        public static float MirrorGuardRadius(Weapon weapon, WeaponStage stage)
        {
            return IsBookWeapon(weapon, "W028") && stage == WeaponStage.Awakened ? MirrorGuard : 0f;
        }

        // 빙판 근접 무기. 처리했으면 true.
        private bool TrySwingIce(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            if (IsBookWeapon(weapon, "W027"))
            {
                SkateThrough(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W028") && stage != WeaponStage.Base)
            {
                SwingPlain(weapon, origin, facing, damage);
                var light = new PlayerProjectile(
                    weapon, origin, facing, Math.Max(1, damage - 1),
                    isShard: true, overrideRange: LightShotRange, overrideSpeed: LightShotSpeed);
                light.SetStage(stage, false);
                _field.Launch(light);
                if (stage == WeaponStage.Awakened)
                {
                    for (int i = 0; i < Mirrors; i++)
                    {
                        CombatVector outward = Rotate(facing, i * (360f / Mirrors));
                        Slash(weapon, origin + (outward * MirrorOrbit), outward, damage, MirrorReach, 60f, others: false);
                    }
                }

                return true;
            }

            return false;
        }

        // 빙상검: 앞으로 미끄러지며 길 위의 적을 모두 벤다. 진화하면 길이 얼고, 각성하면 한순간에 지나간 뒤 참격이 한꺼번에 터진다.
        private void SkateThrough(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            float length = SlideDistance(weapon, stage) + 1f;
            CombatVector end = StopAtWall(origin, origin + (facing * length));
            AddZone(WeaponZoneKind.Beam, weapon, origin, SlideHalfWidth, 0.3f).End = end;
            if (stage != WeaponStage.Base)
            {
                CombatVector path = end - origin;
                int count = Math.Max(1, (int)(path.Length / IceTrailGap));
                for (int i = 0; i <= count; i++)
                {
                    AddZone(WeaponZoneKind.IceTrail, weapon, origin + (path * (i / (float)count)), IceTrailRadius, IceTrailSeconds);
                }
            }

            if (stage == WeaponStage.Awakened)
            {
                After(FlashDelay, () =>
                {
                    AddZone(WeaponZoneKind.Beam, weapon, origin, SlideHalfWidth * 2f, 0.4f).End = end;
                    StrikeAll(weapon, Reachable(Along(origin, end, SlideHalfWidth), origin), damage * FlashScale, origin, melee: false);
                });
                return;
            }

            bool landed = StrikeAll(weapon, Reachable(Along(origin, end, SlideHalfWidth), origin), damage, origin);
            landed |= _field.StrikeOthers(weapon, origin, facing, length, damage);
            WearIf(landed, weapon);
        }

        // 던진 순간: 얼음 고리는 튀고 나서 돌아오고 진화하면 곁 고리가 함께 난다. 빙룡창은 숨결이 갈라지고, 각성하면 용이 화면을 휘감는다.
        private void ThrownIce(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            Weapon weapon = shot.Weapon;
            if (IsBookWeapon(weapon, "W026"))
            {
                shot.BounceBeforeReturning();
                if (stage != WeaponStage.Base)
                {
                    var twin = new PlayerProjectile(
                        weapon, owner, Rotate(shot.Direction, RingTwinDegrees), shot.Damage, extraBounces: shot.RemainingBounces - weapon.InnateBounces,
                        isShard: true, overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
                    twin.SetStage(stage, false);
                    _field.Launch(twin);
                }

                _trailFrom[shot] = owner;
                return;
            }

            if (!IsBookWeapon(weapon, "W029") || stage == WeaponStage.Base)
            {
                return;
            }

            foreach (float degrees in new[] { BreathDegrees, -BreathDegrees })
            {
                var breath = new PlayerProjectile(
                    weapon, owner, Rotate(shot.Direction, degrees), shot.Damage, extraPierces: RollingPierces,
                    isShard: true, overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
                breath.SetStage(stage, false);
                _field.Launch(breath);
            }

            if (stage == WeaponStage.Awakened)
            {
                CoilTheDragon(weapon, owner);
            }
        }

        // 빙하기: 둘레의 적을 모두 얼리고, 얼어 있는 동안 받은 피해가 녹을 때 한 번 더 들어간다.
        private void CoilTheDragon(Weapon weapon, CombatVector owner)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, owner, DragonRadius, 0.8f);
            var healthAtFreeze = new Dictionary<int, int>();
            foreach (WeaponTarget target in Around(owner, DragonRadius))
            {
                target.Brain.Status.ApplyFreeze(DragonFreezeSeconds);
                healthAtFreeze[target.Id] = target.Brain.Health.Current;
            }

            After(DragonFreezeSeconds, () =>
            {
                foreach (KeyValuePair<int, int> frozen in healthAtFreeze)
                {
                    if (!TryFind(frozen.Key, out WeaponTarget target))
                    {
                        continue;
                    }

                    target.Brain.Status.ClearFreeze();
                    int lost = frozen.Value - target.Brain.Health.Current;
                    if (lost > 0)
                    {
                        AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.8f, 0.35f);
                        _field.Strike(weapon, target, lost, target.Brain.Position, melee: false);
                    }
                }
            });
        }

        // 맞힌 순간(파편 포함): 작살은 줄 위의 적을 꿰고, 고리는 튄 만큼 세게, 빙룡창은 얼리거나 깨뜨린다.
        private void IceShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            Weapon weapon = shot.Weapon;
            if (IsBookWeapon(weapon, "W025") && shot.Stage != WeaponStage.Base && !shot.IsShard && !_skewered.ContainsKey(shot))
            {
                CombatVector impact = target.Brain.Position;
                float rest = Math.Max(0f, shot.MaxRange - shot.Traveled);
                List<WeaponTarget> line = Along(impact, impact + (shot.Direction * rest), SkewerHalfWidth);
                line.RemoveAll(other => other.Id == target.Id);
                StrikeAll(weapon, line, shot.Damage, impact, melee: false);
                var ids = new List<int> { target.Id };
                line.ForEach(other => ids.Add(other.Id));
                _skewered[shot] = ids;
            }
            else if (IsBookWeapon(weapon, "W026") && shot.Stage != WeaponStage.Base && shot.BouncesUsed > 0)
            {
                _field.Strike(weapon, target, shot.BouncesUsed * RingBounceBonus, shot.Position, melee: false);
            }
            else if (IsBookWeapon(weapon, "W029"))
            {
                if (shot.Stage != WeaponStage.Base && target.Brain.Status.IsFrozen)
                {
                    Shatter(weapon, target, shot.Damage, shot.Position, spread: false);
                }
                else
                {
                    target.Brain.Status.ApplyFreeze(BreathFreezeSeconds);
                }
            }
        }

        // 돌아오는 작살에 꿰인 적들이 줄을 따라 끌려온다.
        private void DragSkewered(PlayerProjectile shot, CombatVector from, CombatVector owner)
        {
            if (!_skewered.TryGetValue(shot, out List<int> ids))
            {
                return;
            }

            float step = (shot.Position - from).Length * SkewerCatchUp;
            foreach (int id in ids)
            {
                if (!TryFind(id, out WeaponTarget target) || (target.Brain.Position - owner).Length <= DragReleaseDistance)
                {
                    continue;
                }

                CombatVector toTip = shot.Position - target.Brain.Position;
                if (toTip.Length > 0.01f)
                {
                    Push(target, toTip.Normalized * Math.Min(toTip.Length, step + 0.05f));
                }
            }
        }

        // 각성한 얼음 고리: 튈 때마다 갈라지고, 지나온 길에 빛 꼬리가 남아 닿은 적을 벤다.
        private void IceBounce(PlayerProjectile shot, CombatVector at)
        {
            if (!IsBookWeapon(shot.Weapon, "W026") || shot.Stage != WeaponStage.Awakened)
            {
                return;
            }

            Weapon weapon = shot.Weapon;
            CombatVector start = _trailFrom.TryGetValue(shot, out CombatVector last) ? last : shot.Origin;
            AddZone(WeaponZoneKind.Beam, weapon, start, TrailHalfWidth, 0.5f).End = at;
            StrikeAll(weapon, Along(start, at, TrailHalfWidth), 1, at, melee: false);
            _trailFrom[shot] = at;
            var split = new PlayerProjectile(
                weapon, at, Rotate(shot.Direction, RingSplitDegrees), shot.Damage,
                isShard: true, overrideRange: RingSplitRange, overrideSpeed: shot.Speed);
            split.SetStage(shot.Stage, false);
            _field.Launch(split);
        }

        // 날아가는 동안: 진화한 거울 방패의 빛 탄·되돌린 탄은 앞쪽의 가장 가까운 적으로 휜다.
        private void SteerIce(PlayerProjectile shot, CombatVector from)
        {
            if (!IsBookWeapon(shot.Weapon, "W028") || shot.Stage == WeaponStage.Base)
            {
                return;
            }

            WeaponTarget prey = default;
            bool found = false;
            float best = float.MaxValue;
            foreach (WeaponTarget target in Where(candidate => !shot.HasHit(candidate.Id)))
            {
                CombatVector toTarget = target.Brain.Position - shot.Position;
                if (toTarget.Length < best && AngleBetween(shot.Direction, toTarget) <= ChaseHalfAngle)
                {
                    best = toTarget.Length;
                    prey = target;
                    found = true;
                }
            }

            if (!found)
            {
                return;
            }

            float seconds = (shot.Position - from).Length / Math.Max(0.01f, shot.Speed);
            float turn = SignedAngle(shot.Direction, prey.Brain.Position - shot.Position);
            float limit = ChaseTurnDegreesPerSecond * seconds;
            shot.Turn(Rotate(shot.Direction, Math.Max(-limit, Math.Min(limit, turn))));
        }

        // 멈춘 자리: 각성한 작살은 끌어온 적을 머리 위로 휘돌려 내리친다.
        private void EndedIce(PlayerProjectile shot)
        {
            _skewered.Remove(shot);
            _trailFrom.Remove(shot);
            if (!IsBookWeapon(shot.Weapon, "W025") || shot.Stage != WeaponStage.Awakened || !shot.ReturnedToOwner)
            {
                return;
            }

            Weapon weapon = shot.Weapon;
            CombatVector owner = _owner;
            int damage = shot.Damage * ColdScale;
            After(SlamDelay, () =>
            {
                AddZone(WeaponZoneKind.Ripple, weapon, owner, SlamRadius2, 0.45f);
                List<WeaponTarget> slammed = Around(owner, SlamRadius2);
                slammed.ForEach(target => target.Brain.Status.ApplyStagger(SlamStaggerSeconds));
                StrikeAll(weapon, slammed, damage, owner, melee: false);
            });
        }
    }
}
