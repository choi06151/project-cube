using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 숲 주무기 5종(W015~W019)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 다섯 모두 옛 고유 공격이 없어 기본 공격도 여기서 낸다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float BackstabCosine = 0.5f;
        private const int BackstabScale = 2;
        private const float TwinChopDelay = 0.12f;
        private const float WolfReach = 7f;
        private const int WolfCount = 2;
        private const float WolfPounceDelay = 0.2f;
        private const float BindSeconds = 1.5f;
        private const float ThornRadius = 1f;
        private const float ThornSeconds = 4f;
        private const float ThornTick = 1f;
        private const float GardenRadius = 10f;
        private const float GardenDelay = 0.1f;
        private const float GardenSqueezeDelay = 1f;
        private const float GardenBindSeconds = 2f;
        private const int LongbowPierces = 1;
        private const float HuntMarkSeconds = 10f;
        private const float VolleyGap = 0.12f;
        private const int VolleyArrows = 3;
        private const float ChaseHalfAngle = 70f;
        private const float ChaseTurnDegreesPerSecond = 240f;
        private const float ArrowRainDelay = 0.4f;
        private const float ArrowRainRadius = 1.2f;
        private const int SlamEvery = 3;
        private const float SlamDistance = 1f;
        private const float SlamRadius = 2.2f;
        private const float RoarStaggerSeconds = 1f;
        private const float BearDelay = 0.15f;
        private const float BearDistance = 3f;
        private const float BearRadius = 5f;
        private const float RootSpearGap = 1f;
        private const float RootSpearStep = 0.06f;
        private const float RootSpearRadius = 0.6f;
        private const float RootLineDegrees = 25f;
        private const float TreeRadius = 9f;
        private const int TreeTicks = 4;
        private const float TreeTick = 1f;
        private const float TreeBindSeconds = 1.2f;
        private const int FullDrawPierces = 2;
        private const float GroveRadius = 3.5f;
        private const float GroveBindSeconds = 2.5f;

        /// <summary>좌클릭을 누르는 동안 힘을 모았다가 뗄 때 쏘는 무기인가.</summary>
        public static bool Charges(Weapon weapon) => IsBookForest(weapon, "W017") || IsBookForest(weapon, "W019") || IsBookWeapon(weapon, "W024")
            || IsBookWeapon(weapon, "W044");

        /// <summary>모은 정도(0~1)만큼 오른 피해.</summary>
        public static int ChargedDamage(Weapon weapon, int damage, float level)
        {
            return IsBookForest(weapon, "W017") ? damage + (int)Math.Round(damage * Math.Max(0f, Math.Min(1f, level))) : damage;
        }

        /// <summary>끝까지 모았을 때 더 뚫는 적 수.</summary>
        public static int ChargedPierces(Weapon weapon, float level) => IsBookForest(weapon, "W017") && level >= 1f ? FullDrawPierces : 0;

        /// <summary>숲 무기 중 화살이 기본으로 뚫는 수. 해당 없으면 -1.</summary>
        private static int ForestPierces(Weapon weapon)
        {
            return weapon.Id == "W017" && weapon.EffectKind == WeaponEffectKind.None ? LongbowPierces : -1;
        }

        // 옛 고유 공격을 가진 같은 번호의 옛 무기(테스트 전용)는 건드리지 않는다.
        private static bool IsBookForest(Weapon weapon, string id) => weapon.Id == id && weapon.EffectKind == WeaponEffectKind.None;

        // 숲 근접 무기. 처리했으면 true.
        private bool TrySwingForest(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            if (IsBookForest(weapon, "W015"))
            {
                ChopHatchet(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookForest(weapon, "W016"))
            {
                LashThornWhip(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookForest(weapon, "W018"))
            {
                PunchGauntlets(weapon, stage, origin, facing, damage);
                return true;
            }

            return false;
        }

        // 사냥꾼 손도끼: 등 뒤를 찍으면 두 배. 진화하면 양손으로 두 번, 각성하면 유령 늑대가 다른 적을 덮친다.
        private void ChopHatchet(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> chopped = Chop(weapon, origin, facing, damage);
            if (stage != WeaponStage.Base)
            {
                After(TwinChopDelay, () => Chop(weapon, origin, facing, damage));
            }

            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            List<WeaponTarget> prey = Around(origin, WolfReach);
            prey.RemoveAll(target => Contains(chopped, target));
            SortByDistance(prey, origin);
            for (int i = 0; i < Math.Min(WolfCount, prey.Count); i++)
            {
                WeaponTarget target = prey[i];
                After(WolfPounceDelay, () =>
                {
                    AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.6f, 0.25f);
                    _field.Strike(weapon, target, damage, origin, melee: false);
                });
            }
        }

        private List<WeaponTarget> Chop(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            ShowSlash(weapon, origin, facing, weapon.Range, weapon.HalfAngleDegrees);
            bool landed = _field.StrikeOthers(weapon, origin, facing, weapon.Range, damage);
            List<WeaponTarget> hit = InReach(weapon, origin, facing);
            foreach (WeaponTarget target in hit)
            {
                CombatVector toTarget = (target.Brain.Position - origin).Normalized;
                bool fromBehind = CombatVector.Dot(target.Brain.Facing, toTarget) > BackstabCosine;
                landed |= _field.Strike(weapon, target, fromBehind ? damage * BackstabScale : damage, origin, melee: true);
            }

            WearIf(landed, weapon);
            return hit;
        }

        // 가시 채찍: 끝에 맞은 적이 묶인다. 진화하면 가시밭이 남고, 각성하면 화면 안 모든 적의 발밑에서 덩굴이 솟는다.
        private void LashThornWhip(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            float tip = weapon.Range * TipFraction;
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
            {
                if ((target.Brain.Position - origin).Length > tip)
                {
                    target.Brain.Status.ApplyRoot(BindSeconds);
                }
            }

            if (stage == WeaponStage.Evolved)
            {
                PlantThorns(weapon, StopAtWall(origin, origin + (facing * weapon.Range)));
            }
            else if (stage == WeaponStage.Awakened)
            {
                GrowGarden(weapon, origin, damage);
            }
        }

        private void PlantThorns(Weapon weapon, CombatVector center)
        {
            AddZone(WeaponZoneKind.Thorns, weapon, center, ThornRadius, ThornSeconds);
            for (int i = 1; i <= (int)(ThornSeconds / ThornTick); i++)
            {
                After(i * ThornTick, () => StrikeAll(weapon, Around(center, ThornRadius), 1, center, melee: false));
            }
        }

        private void GrowGarden(Weapon weapon, CombatVector origin, int damage)
        {
            After(GardenDelay, () =>
            {
                foreach (WeaponTarget target in Around(origin, GardenRadius))
                {
                    AddZone(WeaponZoneKind.Thorns, weapon, target.Brain.Position, 0.5f, GardenBindSeconds);
                    target.Brain.Status.ApplyRoot(GardenBindSeconds);
                    _field.Strike(weapon, target, damage, target.Brain.Position, melee: false);
                }
            });
            After(GardenDelay + GardenSqueezeDelay, () =>
                Around(origin, GardenRadius).FindAll(target => target.Brain.Status.IsRooted)
                    .ForEach(target => _field.Strike(weapon, target, damage, target.Brain.Position, melee: false)));
        }

        // 곰왕의 건틀릿: 세 번째에 내려찍어 충격파. 진화하면 두 배로 넓고 포효로 비틀거리게, 각성하면 유령 곰이 주먹마다 따라 친다.
        private void PunchGauntlets(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> struck = Slash(weapon, origin, facing, damage);
            if (NextSwing(weapon.Id, SlamEvery) == SlamEvery)
            {
                CombatVector center = StopAtWall(origin, origin + (facing * SlamDistance));
                float radius = stage == WeaponStage.Base ? SlamRadius : SlamRadius * 2f;
                AddZone(WeaponZoneKind.Ripple, weapon, center, radius, 0.45f);
                List<WeaponTarget> slammed = Around(center, radius);
                slammed.RemoveAll(target => Contains(struck, target));
                StrikeAll(weapon, slammed, damage, center, melee: false);
                if (stage != WeaponStage.Base)
                {
                    slammed.ForEach(target => target.Brain.Status.ApplyStagger(RoarStaggerSeconds));
                    struck.ForEach(target => target.Brain.Status.ApplyStagger(RoarStaggerSeconds));
                }

                struck.AddRange(slammed);
            }

            if (stage == WeaponStage.Awakened)
            {
                CombatVector paw = StopAtWall(origin, origin + (facing * BearDistance));
                After(BearDelay, () =>
                {
                    AddZone(WeaponZoneKind.Ripple, weapon, paw, BearRadius, 0.4f);
                    List<WeaponTarget> crushed = Around(paw, BearRadius);
                    crushed.RemoveAll(target => Contains(struck, target));
                    StrikeAll(weapon, crushed, damage, paw, melee: false);
                });
            }
        }

        // 던진 순간: 장궁은 연발·화살비, 세계수의 지팡이는 뿌리 창(끝까지 모으면 주위에 숲).
        private void ThrownForest(PlayerProjectile shot, WeaponStage stage, CombatVector owner, float charge)
        {
            Weapon weapon = shot.Weapon;
            if (IsBookForest(weapon, "W019") && charge >= 1f)
            {
                RaiseGrove(weapon, owner, shot.Damage);
            }

            if (IsBookForest(weapon, "W017"))
            {
                if (stage != WeaponStage.Base)
                {
                    for (int i = 1; i < VolleyArrows; i++)
                    {
                        CombatVector direction = shot.Direction;
                        After(i * VolleyGap, () => LaunchArrow(shot, owner, direction, stage));
                    }
                }

                if (stage == WeaponStage.Awakened)
                {
                    RainOnMarks(weapon, shot.Damage);
                }
            }
            else if (IsBookForest(weapon, "W019"))
            {
                RaiseRootSpears(weapon, owner, shot.Direction, shot.Damage, shot.MaxRange);
                if (stage != WeaponStage.Base)
                {
                    RaiseRootSpears(weapon, owner, Rotate(shot.Direction, RootLineDegrees), shot.Damage, shot.MaxRange);
                    RaiseRootSpears(weapon, owner, Rotate(shot.Direction, -RootLineDegrees), shot.Damage, shot.MaxRange);
                }
            }
        }

        // 끝까지 모은 세계수의 지팡이: 주위에 숲이 솟아 둘레의 적을 가둔다.
        private void RaiseGrove(Weapon weapon, CombatVector owner, int damage)
        {
            AddZone(WeaponZoneKind.Thorns, weapon, owner, GroveRadius, GroveBindSeconds);
            foreach (WeaponTarget target in Around(owner, GroveRadius))
            {
                target.Brain.Status.ApplyRoot(GroveBindSeconds);
                _field.Strike(weapon, target, damage, owner, melee: false);
            }
        }

        private void LaunchArrow(PlayerProjectile shot, CombatVector owner, CombatVector direction, WeaponStage stage)
        {
            var arrow = new PlayerProjectile(
                shot.Weapon, owner, direction, shot.Damage, extraPierces: LongbowPierces,
                isShard: true, overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
            arrow.SetStage(stage, false);
            _field.Launch(arrow);
        }

        private void RainOnMarks(Weapon weapon, int damage)
        {
            foreach (WeaponZone mark in _zones.FindAll(zone => zone.Kind == WeaponZoneKind.HuntMark))
            {
                int targetId = mark.TargetId;
                After(ArrowRainDelay, () =>
                {
                    if (!TryFind(targetId, out WeaponTarget marked))
                    {
                        return;
                    }

                    CombatVector at = marked.Brain.Position;
                    AddZone(WeaponZoneKind.Ripple, weapon, at, ArrowRainRadius, 0.35f);
                    StrikeAll(weapon, Around(at, ArrowRainRadius), damage, at, melee: false);
                });
            }
        }

        // 날아가는 동안: 진화한 장궁의 화살은 앞쪽의 표식으로 휜다.
        private void SteerForest(PlayerProjectile shot, CombatVector from)
        {
            if (!IsBookForest(shot.Weapon, "W017") || shot.Stage == WeaponStage.Base)
            {
                return;
            }

            WeaponTarget prey = default;
            bool found = false;
            float best = float.MaxValue;
            foreach (WeaponZone mark in _zones)
            {
                if (mark.Kind != WeaponZoneKind.HuntMark || shot.HasHit(mark.TargetId) || !TryFind(mark.TargetId, out WeaponTarget marked))
                {
                    continue;
                }

                CombatVector toMark = marked.Brain.Position - shot.Position;
                if (toMark.Length < best && AngleBetween(shot.Direction, toMark) <= ChaseHalfAngle)
                {
                    best = toMark.Length;
                    prey = marked;
                    found = true;
                }
            }

            if (!found)
            {
                return;
            }

            float seconds = (shot.Position - from).Length / Math.Max(0.01f, shot.Speed);
            CombatVector want = prey.Brain.Position - shot.Position;
            float turn = SignedAngle(shot.Direction, want);
            float limit = ChaseTurnDegreesPerSecond * seconds;
            shot.Turn(Rotate(shot.Direction, Math.Max(-limit, Math.Min(limit, turn))));
        }

        // 화살이 맞힌 적에게 표식을 남긴다(한 적에 하나).
        private void ForestShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            if (!IsBookForest(shot.Weapon, "W017"))
            {
                return;
            }

            _zones.RemoveAll(zone => zone.Kind == WeaponZoneKind.HuntMark && zone.TargetId == target.Id);
            AddZone(WeaponZoneKind.HuntMark, shot.Weapon, target.Brain.Position, 0.45f, HuntMarkSeconds).TargetId = target.Id;
        }

        // 멈춘 자리: 각성한 세계수의 지팡이는 거목이 되어 둘레의 적을 묶고 계속 친다.
        private void EndedForest(PlayerProjectile shot)
        {
            if (!IsBookForest(shot.Weapon, "W019") || shot.Stage != WeaponStage.Awakened)
            {
                return;
            }

            Weapon weapon = shot.Weapon;
            CombatVector tree = shot.Position;
            AddZone(WeaponZoneKind.Thorns, weapon, tree, TreeRadius, TreeTicks * TreeTick);
            for (int i = 0; i < TreeTicks; i++)
            {
                After(i * TreeTick, () =>
                {
                    List<WeaponTarget> bound = Around(tree, TreeRadius);
                    bound.ForEach(target => target.Brain.Status.ApplyRoot(TreeBindSeconds));
                    StrikeAll(weapon, bound, 1, tree, melee: false);
                });
            }
        }

        // 손에서 앞으로 한 줄씩 차례로 뿌리 창이 솟아 닿은 적을 찌르고 묶는다.
        private void RaiseRootSpears(Weapon weapon, CombatVector origin, CombatVector direction, int damage, float range)
        {
            var pierced = new HashSet<int>();
            CombatVector end = StopAtWall(origin, origin + (direction * range));
            int count = (int)((end - origin).Length / RootSpearGap);
            for (int i = 1; i <= count; i++)
            {
                CombatVector spot = origin + (direction * (i * RootSpearGap));
                After(i * RootSpearStep, () =>
                {
                    AddZone(WeaponZoneKind.Ripple, weapon, spot, RootSpearRadius, 0.3f);
                    foreach (WeaponTarget target in Around(spot, RootSpearRadius))
                    {
                        if (pierced.Add(target.Id))
                        {
                            target.Brain.Status.ApplyRoot(BindSeconds);
                            _field.Strike(weapon, target, damage, spot, melee: false);
                        }
                    }
                });
            }
        }

        private static float SignedAngle(CombatVector from, CombatVector to)
        {
            float cross = (from.X * to.Z) - (from.Z * to.X);
            return (float)(Math.Atan2(cross, CombatVector.Dot(from, to)) * 180.0 / Math.PI);
        }

        private static float AngleBetween(CombatVector from, CombatVector to) => Math.Abs(SignedAngle(from, to));
    }
}
