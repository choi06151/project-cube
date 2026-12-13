using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>근접 주무기의 한 번 휘두르기와, 꽂아 둔 무기 거두기.</summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 한 무기에만 쓰이는 시험값은 이름에 무기 동작을 적었다.
        private const float FlailHeadDelay = 0.18f;
        private const float FlailInnerReach = 1.5f;
        private const float ScytheInnerDelay = 0.22f;
        private const float ScytheInnerReach = 1.4f;
        private const float FurrowSeconds = 4f;
        private const float FurrowMinGap = 0.8f;
        private const float TipFraction = 0.7f;
        private const float HookInnerReach = 1.1f;
        private const float HookHoldDistance = 1.2f;
        private const float RakeSecondDelay = 0.14f;
        private const float AvalancheDelay = 0.45f;
        private const float AvalancheHalfAngle = 35f;
        private const float BannerPlantDistance = 1.2f;
        private const float PinProbeDistance = 1f;
        private const float FinThrustDelay = 0.25f;
        private const float FinThrustReach = 2.7f;
        private const float ThrustHalfAngle = 18f;
        private const float WireHalfWidth = 0.35f;
        private const float FanOpenDelay = 0.2f;
        private const float FanOpenReach = 1.7f;
        private const float FanOpenHalfAngle = 110f;
        private const float HeartweightDropRadius = 0.7f;
        private const float WetPushMultiplier = 2f;
        private const float JetHalfWidth = 0.5f;
        private const float WaveStartDistance = 1.2f;
        private const float WaveSpeed = 8f;
        private const float WhipTipReach = 2f;
        private const float ResonanceHalfWidth = 0.6f;
        private const float MarkSeconds = 8f;
        private const float UmbrellaOpenHalfAngle = 100f;
        private const float SlashSeconds = 0.18f;

        /// <summary>근접 무기를 한 번 휘두른다. 꽂혀 있던 무기라면 거둔다.</summary>
        /// <param name="damage">아이템 공격력까지 더한 피해.</param>
        /// <param name="stage">진화·각성 단계. 바뀐 공격이 있는 무기는 그 공격을 쓴다.</param>
        /// <param name="charge">좌클릭으로 모은 정도(0~1). 모으지 않는 무기는 0.</param>
        public void Swing(Weapon weapon, CombatVector origin, CombatVector facing, int damage, WeaponStage stage = WeaponStage.Base, float charge = 0f)
        {
            if (TryRecall(weapon, origin, damage))
            {
                return;
            }

            if (TrySwingGrass(weapon, stage, origin, facing, damage) || TrySwingForest(weapon, stage, origin, facing, damage)
                || TrySwingSnow(weapon, stage, origin, facing, damage, charge)
                || TrySwingIce(weapon, stage, origin, facing, damage) || TrySwingVolcano(weapon, stage, origin, facing, damage)
                || TrySwingLake(weapon, stage, origin, facing, damage)
                || TrySwingDesert(weapon, stage, origin, facing, damage, charge)
                || TrySwingCrystal(weapon, stage, origin, facing, damage) || TrySwingMushroom(weapon, stage, origin, facing, damage))
            {
                return;
            }

            if (stage != WeaponStage.Base && TrySwingStaged(weapon, stage, origin, facing, damage))
            {
                return;
            }

            switch (weapon.EffectKind)
            {
                case WeaponEffectKind.LateOuterArc:
                    List<WeaponTarget> byShaft = Slash(weapon, origin, facing, damage, FlailInnerReach, weapon.HalfAngleDegrees, others: false);
                    After(FlailHeadDelay, () => Slash(weapon, origin, facing, damage, weapon.Range, weapon.HalfAngleDegrees, except: byShaft));
                    break;
                case WeaponEffectKind.OuterThenInner:
                    List<WeaponTarget> byOuterBlade = Slash(
                        weapon, origin, facing, damage, weapon.Range, weapon.HalfAngleDegrees, innerReach: ScytheInnerReach);
                    After(ScytheInnerDelay, () => Slash(
                        weapon, origin, facing, damage, ScytheInnerReach, weapon.HalfAngleDegrees, except: byOuterBlade, others: false));
                    break;
                case WeaponEffectKind.FurrowFold:
                    Slash(weapon, origin, facing, damage);
                    CutFurrow(weapon, origin, facing);
                    break;
                case WeaponEffectKind.TipStagger:
                    StrikeNearAndTip(
                        weapon, origin, facing, damage, nearBonus: 1,
                        onTip: target => target.Brain.Status.ApplyStagger(weapon.EffectStrength));
                    break;
                case WeaponEffectKind.TipPull:
                    StrikeNearAndTip(
                        weapon, origin, facing, damage, nearBonus: 0,
                        onTip: target => Push(target, Away(target, origin, facing) * -weapon.EffectStrength));
                    break;
                case WeaponEffectKind.ScaleShards:
                case WeaponEffectKind.BackBlast:
                    BlastPastNearest(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.FarHook:
                    HookFarthest(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.DoubleRake:
                    RakeTwice(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.DelayedCone:
                    Slash(weapon, origin, facing, damage);
                    After(AvalancheDelay, () =>
                    {
                        foreach (WeaponTarget target in Slash(weapon, origin, facing, damage, weapon.EffectRadius, AvalancheHalfAngle))
                        {
                            Push(target, facing * weapon.EffectStrength);
                        }
                    });
                    break;
                case WeaponEffectKind.BlizzardBanner:
                    AddZone(WeaponZoneKind.Blizzard, weapon, StopAtWall(origin, origin + (facing * BannerPlantDistance)), weapon.EffectRadius, PlantedSeconds)
                        .Direction = facing;
                    break;
                case WeaponEffectKind.WallPin:
                    PinAgainstWall(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.FinSweepThrust:
                    Slash(weapon, origin, facing, Math.Max(1, damage - 1), weapon.Range, weapon.HalfAngleDegrees, others: false);
                    After(FinThrustDelay, () => Slash(weapon, origin, facing, damage, FinThrustReach, ThrustHalfAngle));
                    break;
                case WeaponEffectKind.AnchorWire:
                    AddZone(WeaponZoneKind.Anchor, weapon, StopAtWall(origin, origin + (facing * weapon.Range)), WireHalfWidth, PlantedSeconds).End = origin;
                    break;
                case WeaponEffectKind.ThrustThenFan:
                    Slash(weapon, origin, facing, damage);
                    After(FanOpenDelay, () => Slash(
                        weapon, origin, facing, Math.Max(1, damage - 1), FanOpenReach, FanOpenHalfAngle, others: false));
                    break;
                case WeaponEffectKind.JawHold:
                    BiteNearest(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.EmberShock:
                    DropHeartweight(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.WetSidePush:
                    foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
                    {
                        float reach = weapon.EffectStrength * (target.Brain.Status.IsWet ? WetPushMultiplier : 1f);
                        Push(target, SideOf(target, origin, facing) * reach);
                    }

                    break;
                case WeaponEffectKind.WetJet:
                    ThrustWater(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.GroundWave:
                    SendGroundWave(weapon, origin, facing, Slash(weapon, origin, facing, damage));
                    break;
                case WeaponEffectKind.TipSnatch:
                    SnatchTip(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.EchoSlash:
                    Slash(weapon, origin, facing, damage);
                    WeaponZone echo = AddZone(WeaponZoneKind.EchoMark, weapon, origin, weapon.Range, weapon.EffectStrength);
                    echo.Direction = facing;
                    echo.HalfAngleDegrees = weapon.HalfAngleDegrees;
                    After(weapon.EffectStrength, () => Slash(weapon, origin, facing, damage));
                    break;
                case WeaponEffectKind.GroundRipple:
                    RippleFromNearest(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.SideResonance:
                    ResonateSideways(weapon, origin, facing, damage);
                    break;
                case WeaponEffectKind.SporeSlow:
                    foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
                    {
                        BurstSpores(weapon, target.Brain.Position);
                    }

                    break;
                case WeaponEffectKind.MarkBurst:
                    MarkOrBurst(weapon, origin, facing, damage);
                    break;
                default:
                    SwingPlain(weapon, origin, facing, damage);
                    break;
            }
        }

        /// <summary>꽂아 둔 무기를 거두며 그 자리의 효과를 터뜨린다. 꽂힌 것이 없으면 false.</summary>
        public bool TryRecall(Weapon weapon, CombatVector origin, int damage)
        {
            WeaponZone planted = Planted(weapon);
            if (planted == null)
            {
                return false;
            }

            _zones.Remove(planted);
            CombatVector spot = planted.Position;
            CombatVector toSpot = (spot - origin).Normalized;
            switch (planted.Kind)
            {
                case WeaponZoneKind.Blizzard:
                    foreach (WeaponTarget target in Slash(weapon, spot, planted.Direction, damage))
                    {
                        Push(target, planted.Direction * weapon.EffectStrength);
                    }

                    ShatterBanner(planted, weapon, damage);
                    break;
                case WeaponZoneKind.SeaAnchor:
                    PullAnchorChain(planted, weapon, origin, damage);
                    break;
                case WeaponZoneKind.Anchor:
                    AddZone(WeaponZoneKind.Beam, weapon, spot, WireHalfWidth, 0.25f).End = origin;
                    bool cut = StrikeAll(weapon, Reachable(Along(origin, spot, WireHalfWidth), origin), damage, origin);
                    cut |= _field.StrikeOthers(weapon, origin, toSpot, (spot - origin).Length, damage);
                    WearIf(cut, weapon);
                    LaunchShards(weapon, spot, toSpot, 2.6f, null, 0f, 120f, -120f);
                    break;
                default:
                    // 심장추의 지면 충격과 등대의 물기둥은 꽂힌 자리를 중심으로 둥글게 번진다.
                    AddZone(WeaponZoneKind.Ripple, weapon, spot, weapon.EffectRadius, 0.45f);
                    List<WeaponTarget> around = Reachable(Around(spot, weapon.EffectRadius), spot);
                    bool shocked = StrikeAll(weapon, around, damage, spot);
                    shocked |= _field.StrikeOthers(weapon, spot, toSpot, weapon.EffectRadius, damage);
                    if (planted.Kind == WeaponZoneKind.Lantern)
                    {
                        around.ForEach(target => target.Brain.Status.ApplyWet(weapon.EffectStrength));
                    }

                    WearIf(shocked, weapon);
                    break;
            }

            return true;
        }

        // ── 타격 ──

        private List<WeaponTarget> Slash(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            return Slash(weapon, origin, facing, damage, weapon.Range, weapon.HalfAngleDegrees);
        }

        // 부채꼴을 한 번 벤다. innerReach 안쪽은 이 날이 닿지 않고, except 는 같은 동작에서 이미 맞은 적이다.
        private List<WeaponTarget> Slash(
            Weapon weapon,
            CombatVector origin,
            CombatVector facing,
            int damage,
            float reach,
            float halfAngle,
            float innerReach = -1f,
            List<WeaponTarget> except = null,
            bool others = true)
        {
            ShowSlash(weapon, origin, facing, reach, halfAngle);
            List<WeaponTarget> hit = InArc(origin, facing, innerReach, reach, halfAngle);
            if (except != null)
            {
                hit.RemoveAll(target => Contains(except, target));
            }

            bool landed = StrikeAll(weapon, hit, damage, origin);
            if (others)
            {
                landed |= _field.StrikeOthers(weapon, origin, facing, reach, damage);
            }

            WearIf(landed, weapon);
            return hit;
        }

        private List<WeaponTarget> InArc(CombatVector origin, CombatVector facing, float innerReach, float reach, float halfAngle)
        {
            return Reachable(
                Where(target => (target.Brain.Position - origin).Length > innerReach
                    && MeleeStrike.InArc(origin, facing, reach, halfAngle, target.Brain.Position, target.Radius)),
                origin);
        }

        // 정면 사거리 안의 적을 가까운 순으로.
        private List<WeaponTarget> InReach(Weapon weapon, CombatVector origin, CombatVector facing, float innerReach = -1f)
        {
            List<WeaponTarget> found = InArc(origin, facing, innerReach, weapon.Range, weapon.HalfAngleDegrees);
            SortByDistance(found, origin);
            return found;
        }

        private void ShowSlash(Weapon weapon, CombatVector origin, CombatVector facing, float reach, float halfAngle)
        {
            WeaponZone slash = AddZone(WeaponZoneKind.Slash, weapon, origin, reach, SlashSeconds);
            slash.Direction = facing;
            slash.HalfAngleDegrees = halfAngle;
        }

        private bool StrikeAll(Weapon weapon, List<WeaponTarget> targets, int damage, CombatVector from, bool melee = true)
        {
            bool landed = false;
            foreach (WeaponTarget target in targets)
            {
                landed |= _field.Strike(weapon, target, damage, from, melee);
            }

            return landed;
        }

        private void WearIf(bool landed, Weapon weapon)
        {
            if (landed)
            {
                _field.Wear(weapon);
            }
        }

        private static bool Contains(List<WeaponTarget> targets, WeaponTarget target) => targets.Exists(other => other.Id == target.Id);

        private static void SortByDistance(List<WeaponTarget> targets, CombatVector origin)
        {
            targets.Sort((a, b) => (a.Brain.Position - origin).Length.CompareTo((b.Brain.Position - origin).Length));
        }

        private static CombatVector SideOf(WeaponTarget target, CombatVector origin, CombatVector facing)
        {
            CombatVector left = LeftOf(facing);
            return CombatVector.Dot(target.Brain.Position - origin, left) < 0f ? left * -1f : left;
        }

        // ── 무기별 ──

        private void SwingPlain(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
            {
                switch (weapon.EffectKind)
                {
                    case WeaponEffectKind.Knockback:
                        Push(target, Away(target, origin, facing) * weapon.EffectStrength);
                        break;
                    case WeaponEffectKind.SidePush:
                        Push(target, LeftOf(facing) * weapon.EffectStrength);
                        break;
                    case WeaponEffectKind.Stagger:
                        target.Brain.Status.ApplyStagger(weapon.EffectStrength);
                        break;
                }
            }
        }

        private void CutFurrow(Weapon weapon, CombatVector origin, CombatVector facing)
        {
            WeaponZone first = Find(WeaponZoneKind.Furrow);
            CombatVector start = origin;
            CombatVector end = origin + (facing * weapon.EffectRadius);
            _zones.Remove(first);
            if (first == null || CombatVector.DistanceToSegment(first.Position, start, end) < FurrowMinGap)
            {
                // 첫 고랑이거나, 옆으로 옮기지 않고 같은 자리를 다시 그었다.
                AddZone(WeaponZoneKind.Furrow, weapon, start, 0.2f, FurrowSeconds).End = end;
                return;
            }

            if (CombatVector.Dot(first.End - first.Position, end - start) < 0f)
            {
                (start, end) = (end, start);
            }

            CombatVector middleStart = (first.Position + start) * 0.5f;
            CombatVector middleEnd = (first.End + end) * 0.5f;
            AddZone(WeaponZoneKind.Beam, weapon, middleStart, 0.2f, 0.35f).End = middleEnd;
            List<WeaponTarget> between = Where(target => InQuad(target.Brain.Position, first.Position, first.End, end, start));
            foreach (WeaponTarget target in Reachable(between, origin))
            {
                CombatVector position = target.Brain.Position;
                Push(target, ClosestOnSegment(position, middleStart, middleEnd) - position);
                target.Brain.Status.ApplyStagger(ShortStaggerSeconds);
            }
        }

        private void StrikeNearAndTip(
            Weapon weapon, CombatVector origin, CombatVector facing, int damage, int nearBonus, Action<WeaponTarget> onTip)
        {
            float tip = weapon.Range * TipFraction;
            ShowSlash(weapon, origin, facing, weapon.Range, weapon.HalfAngleDegrees);
            bool landed = _field.StrikeOthers(weapon, origin, facing, weapon.Range, damage);
            foreach (WeaponTarget target in InReach(weapon, origin, facing))
            {
                bool atTip = (target.Brain.Position - origin).Length > tip;
                landed |= _field.Strike(weapon, target, atTip ? damage : damage + nearBonus, origin, melee: true);
                if (atTip)
                {
                    onTip(target);
                }
            }

            WearIf(landed, weapon);
        }

        private void BlastPastNearest(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> hit = Slash(weapon, origin, facing, damage);
            if (hit.Count == 0)
            {
                return;
            }

            SortByDistance(hit, origin);
            LaunchShards(weapon, hit[0].Brain.Position, facing, weapon.EffectRadius, hit, 0f, 22f, -22f);
        }

        private void HookFarthest(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            ShowSlash(weapon, origin, facing, weapon.Range, weapon.HalfAngleDegrees);
            bool landed = _field.StrikeOthers(weapon, origin, facing, weapon.Range, damage);
            List<WeaponTarget> reachable = InReach(weapon, origin, facing, HookInnerReach);
            if (reachable.Count > 0)
            {
                WeaponTarget hooked = reachable[reachable.Count - 1];
                landed |= _field.Strike(weapon, hooked, damage, origin, melee: true);
                CombatVector hold = origin + (Away(hooked, origin, facing) * HookHoldDistance);
                Push(hooked, hold - hooked.Brain.Position);
            }

            WearIf(landed, weapon);
        }

        private void RakeTwice(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> scratched = Slash(weapon, origin, facing, damage, weapon.Range, weapon.HalfAngleDegrees, others: false);
            After(RakeSecondDelay, () =>
            {
                foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
                {
                    if (Contains(scratched, target))
                    {
                        target.Brain.Status.ApplySlow(weapon.EffectStrength);
                    }
                }
            });
        }

        private void PinAgainstWall(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
            {
                CombatVector position = target.Brain.Position;
                CombatVector behind = position + (facing * (PinProbeDistance + target.Radius));
                for (float t = 0f; t < 1f; t += PushStep)
                {
                    if (IsWallBetween(position + ((behind - position) * t), position + ((behind - position) * Math.Min(1f, t + PushStep))))
                    {
                        target.Brain.Status.ApplyRoot(weapon.EffectStrength);
                        break;
                    }
                }
            }
        }

        private void BiteNearest(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            ShowSlash(weapon, origin, facing, weapon.Range, weapon.HalfAngleDegrees);
            bool landed = _field.StrikeOthers(weapon, origin, facing, weapon.Range, damage);
            List<WeaponTarget> reachable = InReach(weapon, origin, facing);
            if (reachable.Count > 0)
            {
                WeaponTarget held = reachable[0];
                landed |= _field.Strike(weapon, held, damage, origin, melee: true);
                held.Brain.Status.ApplyRoot(weapon.EffectStrength);
                LaunchShards(weapon, held.Brain.Position, facing, weapon.EffectRadius, new[] { held }, 0f);
            }

            WearIf(landed, weapon);
        }

        private void DropHeartweight(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            CombatVector spot = StopAtWall(origin, origin + (facing * weapon.Range));
            AddZone(WeaponZoneKind.EmberPool, weapon, spot, weapon.EffectRadius, PlantedSeconds);
            WearIf(StrikeAll(weapon, Reachable(Around(spot, HeartweightDropRadius), origin), damage, origin), weapon);
        }

        private void ThrustWater(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> inReach = InReach(weapon, origin, facing);
            List<WeaponTarget> wet = inReach.FindAll(target => target.Brain.Status.IsWet);
            Slash(weapon, origin, facing, damage);
            if (wet.Count > 0)
            {
                CombatVector from = wet[0].Brain.Position;
                CombatVector to = from + (facing * weapon.EffectRadius);
                AddZone(WeaponZoneKind.Beam, weapon, from, JetHalfWidth, 0.3f).End = to;
                List<WeaponTarget> behind = Reachable(Along(from, to, JetHalfWidth), from);
                behind.RemoveAll(target => Contains(inReach, target));
                StrikeAll(weapon, behind, Math.Max(1, damage - 1), from, melee: false);
                behind.ForEach(target => target.Brain.Status.ApplyWet(weapon.EffectStrength));
            }

            inReach.ForEach(target => target.Brain.Status.ApplyWet(weapon.EffectStrength));
        }

        private void SendGroundWave(Weapon weapon, CombatVector origin, CombatVector facing, List<WeaponTarget> struck)
        {
            var wave = new PlayerProjectile(
                weapon, StopAtWall(origin, origin + (facing * WaveStartDistance)), facing, damage: 1, extraPierces: 99,
                isShard: true, overrideRange: weapon.EffectRadius, overrideSpeed: WaveSpeed)
            {
                Radius = 0.35f,
            };
            struck.ForEach(target => wave.Ignore(target.Id));
            _field.Launch(wave);
        }

        private void SnatchTip(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> hit = Slash(weapon, origin, facing, damage);
            hit.RemoveAll(target => (target.Brain.Position - origin).Length < WhipTipReach);
            if (hit.Count > 0)
            {
                SortByDistance(hit, origin);
                WeaponTarget caught = hit[hit.Count - 1];
                Push(caught, SideOf(caught, origin, facing) * weapon.EffectStrength);
            }
        }

        private void RippleFromNearest(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> hit = Slash(weapon, origin, facing, damage);
            if (hit.Count == 0)
            {
                return;
            }

            SortByDistance(hit, origin);
            CombatVector center = hit[0].Brain.Position;
            AddZone(WeaponZoneKind.Ripple, weapon, center, weapon.EffectRadius, 0.45f);
            List<WeaponTarget> reached = Around(center, weapon.EffectRadius);
            reached.RemoveAll(target => !IsConnected(center, target.Brain.Position));
            reached.ForEach(target => target.Brain.Status.ApplyStagger(weapon.EffectStrength));
            reached.RemoveAll(target => Contains(hit, target));
            StrikeAll(weapon, reached, 1, center, melee: false);
        }

        private void ResonateSideways(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> hit = Slash(weapon, origin, facing, damage);
            if (hit.Count == 0)
            {
                return;
            }

            SortByDistance(hit, origin);
            CombatVector center = hit[0].Brain.Position;
            CombatVector side = LeftOf(facing) * weapon.EffectRadius;
            AddZone(WeaponZoneKind.Beam, weapon, center - side, ResonanceHalfWidth, 0.35f).End = center + side;
            List<WeaponTarget> reached = Reachable(Along(center - side, center + side, ResonanceHalfWidth), center);
            reached.RemoveAll(target => Contains(hit, target));
            StrikeAll(weapon, reached, Math.Max(1, damage - 1), center, melee: false);
        }

        private void MarkOrBurst(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponZone> marks = _zones.FindAll(zone => zone.Kind == WeaponZoneKind.SporeMark);
            if (marks.Count > 0)
            {
                Slash(weapon, origin, facing, damage, weapon.Range, UmbrellaOpenHalfAngle);
                foreach (WeaponZone mark in marks)
                {
                    _zones.Remove(mark);
                    BurstSpores(weapon, mark.Position);
                }

                return;
            }

            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
            {
                AddZone(WeaponZoneKind.SporeMark, weapon, target.Brain.Position, 0.4f, MarkSeconds).TargetId = target.Id;
            }
        }

        // 꼭짓점을 차례로 이은 볼록 사각형 안인가.
        private static bool InQuad(CombatVector point, CombatVector a, CombatVector b, CombatVector c, CombatVector d)
        {
            bool side = Cross(a, b, point) >= 0f;
            return (Cross(b, c, point) >= 0f) == side && (Cross(c, d, point) >= 0f) == side && (Cross(d, a, point) >= 0f) == side;
        }

        private static float Cross(CombatVector from, CombatVector to, CombatVector point)
        {
            return ((to.X - from.X) * (point.Z - from.Z)) - ((to.Z - from.Z) * (point.X - from.X));
        }

        private static CombatVector ClosestOnSegment(CombatVector point, CombatVector from, CombatVector to)
        {
            CombatVector segment = to - from;
            float lengthSquared = CombatVector.Dot(segment, segment);
            float t = lengthSquared > 0f ? CombatVector.Dot(point - from, segment) / lengthSquared : 0f;
            return from + (segment * Math.Max(0f, Math.Min(1f, t)));
        }
    }
}
