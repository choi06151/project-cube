using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 호수 주무기 5종(W035~W039)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 투망의 기본 공격(펼쳐지며 덮인 적을 고정)은 옛 고유 공격을 그대로 쓰고, 나머지는 모두 여기서 낸다.
    /// 바다를 부르는 닻은 회수형이지만 돌아오지 않고 떨어진 자리에 꽂히며, 다음 공격이 사슬을 당겨 거둔다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float SoakSeconds = 3f;
        private const float OarPush = 1.5f;
        private const float OarWaveDelay = 0.15f;
        private const float OarWaveLength = 5.5f;
        private const float OarWaveHalfWidth = 0.8f;
        private const float OarWavePush = 1f;
        private const float WaterWallDelay = 0.2f;
        private const float WaterWallHalfWidth = 3.5f;
        private const float WaterWallPush = 3f;
        private const int NetThorns = 3;
        private const float NetThornInterval = 0.5f;
        private const float AbyssDistance = 4f;
        private const float AbyssRadius = 6f;
        private const float AbyssCloseDelay = 0.5f;
        private const float AbyssCore = 0.3f;
        private const float ProngDegrees = 12f;
        private const float DischargeRadius = 2.5f;
        private const float DischargeStaggerSeconds = 0.3f;
        private const int Forks = 3;
        private const float ForkRange = 4f;
        private const float PillarRiseDelay = 0.2f;
        private const float PillarFarDistance = 4f;
        private const float PillarNearDistance = 2.5f;
        private const float PillarSideDegrees = 40f;
        private const float PillarRadius = 1.2f;
        private const float BoltHalfWidth = 0.5f;
        private const float WhipReach = 4.5f;
        private const float WhipHalfAngle = 45f;
        private const float WhipHoldDistance = 1.2f;
        private const float WhirlDistance = 3f;
        private const float WhipWhirlRadius = 2.5f;
        private const float WhipWhirlSeconds = 3f;
        private const float WhirlPullSpeed = 2.5f;
        private const float WhirlCore = 0.4f;
        private const float DragonLiftSeconds = 1f;
        private const int DragonDropScale = 2;
        private const float AnchorSeconds = 3600f;
        private const float AnchorWhirlRadius = 3f;
        private const float TideHalfWidth = 1.5f;
        private const float TidePush = 4f;
        private const float TideHoldDistance = 1.2f;

        private readonly Dictionary<WeaponZone, WeaponStage> _anchorStages = new();

        // 호수 근접 무기. 처리했으면 true.
        private bool TrySwingLake(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            if (IsBookWeapon(weapon, "W035"))
            {
                RowTheOar(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W037"))
            {
                StabWithTrident(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W038"))
            {
                LashWaterWhip(weapon, stage, origin, facing, damage);
                return true;
            }

            return false;
        }

        // 뱃사공의 노: 넓게 후려 밀어내고 적신다. 진화하면 저을 때마다 물결이 앞으로 나가고, 각성하면 물의 벽이 화면을 밀고 나간다.
        private void RowTheOar(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> swept = Slash(weapon, origin, facing, damage);
            foreach (WeaponTarget target in swept)
            {
                target.Brain.Status.ApplyWet(SoakSeconds);
                Push(target, Away(target, origin, facing) * OarPush);
            }

            if (stage == WeaponStage.Base)
            {
                return;
            }

            After(OarWaveDelay, () => Flood(weapon, origin, facing, OarWaveLength, OarWaveHalfWidth, 1, OarWavePush));
            if (stage == WeaponStage.Awakened)
            {
                After(WaterWallDelay, () => Flood(weapon, origin, facing, ScreenRadius, WaterWallHalfWidth, damage, WaterWallPush));
            }
        }

        // 앞으로 물이 밀려 나간다: 닿은 적을 다치게 하고 적시며 앞으로 민다.
        private List<WeaponTarget> Flood(
            Weapon weapon, CombatVector origin, CombatVector facing, float length, float halfWidth, int damage, float push)
        {
            CombatVector end = StopAtWall(origin, origin + (facing * length));
            AddZone(WeaponZoneKind.Beam, weapon, origin, halfWidth, 0.4f).End = end;
            List<WeaponTarget> washed = Reachable(Along(origin, end, halfWidth), origin);
            StrikeAll(weapon, washed, damage, origin, melee: false);
            foreach (WeaponTarget target in washed)
            {
                target.Brain.Status.ApplyWet(SoakSeconds);
                Push(target, facing * push);
            }

            return washed;
        }

        // 산호 삼지창: 세 갈래로 찌르고, 젖은 적을 찌르면 방전한다. 진화하면 찌른 적마다 번개가 세 갈래로 뻗고,
        // 각성하면 물기둥 셋이 솟고 번개가 그 사이를 잇는다.
        private void StabWithTrident(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> wet = InReach(weapon, origin, facing).FindAll(target => target.Brain.Status.IsWet);
            foreach (float degrees in new[] { -ProngDegrees, ProngDegrees })
            {
                AddZone(WeaponZoneKind.Beam, weapon, origin, 0.12f, SlashSeconds).End = origin + (Rotate(facing, degrees) * weapon.Range);
            }

            List<WeaponTarget> stabbed = Slash(weapon, origin, facing, damage);
            foreach (WeaponTarget target in wet)
            {
                Discharge(weapon, target, stabbed);
            }

            if (stage != WeaponStage.Base)
            {
                foreach (WeaponTarget target in stabbed)
                {
                    Fork(weapon, target, stabbed);
                }
            }

            if (stage == WeaponStage.Awakened)
            {
                RaiseWaterPillars(weapon, origin, facing, damage);
            }
        }

        // 젖은 적에게서 전기가 둘레로 퍼진다.
        private void Discharge(Weapon weapon, WeaponTarget source, List<WeaponTarget> spared)
        {
            CombatVector at = source.Brain.Position;
            AddZone(WeaponZoneKind.Ripple, weapon, at, DischargeRadius, 0.3f);
            List<WeaponTarget> shocked = Around(at, DischargeRadius);
            shocked.RemoveAll(target => target.Id == source.Id || Contains(spared, target));
            shocked.ForEach(target => target.Brain.Status.ApplyStagger(DischargeStaggerSeconds));
            StrikeAll(weapon, shocked, 1, at, melee: false);
        }

        // 찌른 적에게서 가까운 적 셋에게 번개가 뻗는다.
        private void Fork(Weapon weapon, WeaponTarget source, List<WeaponTarget> spared)
        {
            CombatVector at = source.Brain.Position;
            List<WeaponTarget> near = Around(at, ForkRange);
            near.RemoveAll(target => target.Id == source.Id || Contains(spared, target));
            SortByDistance(near, at);
            for (int i = 0; i < Math.Min(Forks, near.Count); i++)
            {
                AddZone(WeaponZoneKind.Beam, weapon, at, 0.1f, 0.25f).End = near[i].Brain.Position;
                _field.Strike(weapon, near[i], 1, at, melee: false);
            }
        }

        private void RaiseWaterPillars(Weapon weapon, CombatVector origin, CombatVector facing, int damage)
        {
            CombatVector[] pillars =
            {
                StopAtWall(origin, origin + (facing * PillarFarDistance)),
                StopAtWall(origin, origin + (Rotate(facing, PillarSideDegrees) * PillarNearDistance)),
                StopAtWall(origin, origin + (Rotate(facing, -PillarSideDegrees) * PillarNearDistance)),
            };
            After(PillarRiseDelay, () =>
            {
                foreach (CombatVector pillar in pillars)
                {
                    AddZone(WeaponZoneKind.Ripple, weapon, pillar, PillarRadius, 0.5f);
                    List<WeaponTarget> lifted = Around(pillar, PillarRadius);
                    lifted.ForEach(target => target.Brain.Status.ApplyWet(SoakSeconds));
                    StrikeAll(weapon, lifted, damage, pillar, melee: false);
                }

                for (int i = 0; i < pillars.Length; i++)
                {
                    CombatVector from = pillars[i];
                    CombatVector to = pillars[(i + 1) % pillars.Length];
                    AddZone(WeaponZoneKind.Beam, weapon, from, 0.15f, 0.4f).End = to;
                    StrikeAll(weapon, Along(from, to, BoltHalfWidth), damage, from, melee: false);
                }
            });
        }

        // 물줄기 검: 물 채찍처럼 길게 휘어 여러 적을 베고 끌어온다. 진화하면 궤적에 소용돌이가 남고,
        // 각성하면 물의 용이 화면을 휘감아 적을 들어 올렸다 떨어뜨린다.
        private void LashWaterWhip(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage, WhipReach, WhipHalfAngle))
            {
                CombatVector toOwner = origin - target.Brain.Position;
                float pull = toOwner.Length - WhipHoldDistance;
                if (pull > 0f)
                {
                    Push(target, toOwner.Normalized * pull);
                }
            }

            if (stage == WeaponStage.Base)
            {
                return;
            }

            AddZone(WeaponZoneKind.Whirlpool, weapon, StopAtWall(origin, origin + (facing * WhirlDistance)), WhipWhirlRadius, WhipWhirlSeconds);
            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            AddZone(WeaponZoneKind.Ripple, weapon, origin, ScreenRadius, DragonLiftSeconds);
            List<WeaponTarget> lifted = Around(origin, ScreenRadius);
            lifted.ForEach(target => target.Brain.Status.ApplyStagger(DragonLiftSeconds));
            After(DragonLiftSeconds, () =>
            {
                foreach (WeaponTarget target in lifted)
                {
                    if (TryFind(target.Id, out WeaponTarget dropped))
                    {
                        AddZone(WeaponZoneKind.Ripple, weapon, dropped.Brain.Position, 0.8f, 0.3f);
                        _field.Strike(weapon, dropped, damage * DragonDropScale, dropped.Brain.Position, melee: false);
                    }
                }
            });
        }

        // 소용돌이: 안의 적을 가운데로 끌고 느리게 한다.
        private void Swirl(CombatVector center, float radius)
        {
            float step = WhirlPullSpeed * _deltaTime;
            foreach (WeaponTarget target in Around(center, radius))
            {
                target.Brain.Status.ApplySlow(SlowRefreshSeconds);
                CombatVector toCenter = center - target.Brain.Position;
                float pull = Math.Min(step, toCenter.Length - WhirlCore);
                if (pull > 0f)
                {
                    Push(target, toCenter.Normalized * pull);
                }
            }
        }

        // 던진 순간: 각성한 투망은 화면 절반을 덮은 뒤 한 점으로 오므라든다.
        private void ThrownLake(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            if (!IsBookWeapon(shot.Weapon, "W036") || stage != WeaponStage.Awakened)
            {
                return;
            }

            Weapon weapon = shot.Weapon;
            int damage = shot.Damage * DragonDropScale;
            CombatVector center = StopAtWall(owner, owner + (shot.Direction * AbyssDistance));
            AddZone(WeaponZoneKind.Ripple, weapon, center, AbyssRadius, AbyssCloseDelay);
            List<WeaponTarget> covered = Around(center, AbyssRadius);
            covered.ForEach(target => target.Brain.Status.ApplyRoot(AbyssCloseDelay + 0.5f));
            After(AbyssCloseDelay, () =>
            {
                AddZone(WeaponZoneKind.Ripple, weapon, center, 1f, 0.35f);
                foreach (WeaponTarget target in covered)
                {
                    if (!TryFind(target.Id, out WeaponTarget caught))
                    {
                        continue;
                    }

                    CombatVector toCenter = center - caught.Brain.Position;
                    if (toCenter.Length > AbyssCore)
                    {
                        Push(caught, toCenter.Normalized * (toCenter.Length - AbyssCore));
                    }

                    _field.Strike(weapon, caught, damage, center, melee: false);
                }
            });
        }

        // 맞힌 순간: 진화한 투망에 걸린 적은 가시에 계속 다치고, 그물을 거둘 때 함께 끌려온다.
        private void LakeShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            Weapon weapon = shot.Weapon;
            if (!IsBookWeapon(weapon, "W036") || shot.IsShard || shot.Stage == WeaponStage.Base)
            {
                return;
            }

            if (!_skewered.TryGetValue(shot, out List<int> caught))
            {
                caught = new List<int>();
                _skewered[shot] = caught;
            }

            if (caught.Contains(target.Id))
            {
                return;
            }

            caught.Add(target.Id);
            int id = target.Id;
            for (int i = 1; i <= NetThorns; i++)
            {
                After(i * NetThornInterval, () =>
                {
                    if (TryFind(id, out WeaponTarget netted))
                    {
                        _field.Strike(weapon, netted, 1, netted.Brain.Position, melee: false);
                    }
                });
            }
        }

        // 돌아서려는 닻은 그 자리에 꽂힌다. 꽂았으면 true.
        private bool TryPlantAnchor(PlayerProjectile shot, CombatVector owner)
        {
            if (shot.IsShard || !IsBookWeapon(shot.Weapon, "W039"))
            {
                return false;
            }

            shot.Kill();
            WeaponZone anchor = AddZone(WeaponZoneKind.SeaAnchor, shot.Weapon, shot.Position, 0.5f, AnchorSeconds);
            anchor.End = owner;
            _anchorStages[anchor] = shot.Stage;
            return true;
        }

        // 꽂힌 닻: 사슬이 손까지 이어지고, 진화하면 둘레에 소용돌이가, 각성하면 화면 전체에 물이 차오른다.
        private bool TickSeaAnchor(WeaponZone anchor, CombatVector owner)
        {
            anchor.End = owner;
            _anchorStages.TryGetValue(anchor, out WeaponStage stage);
            if (stage != WeaponStage.Base)
            {
                Swirl(anchor.Position, AnchorWhirlRadius);
            }

            if (stage == WeaponStage.Awakened)
            {
                Around(owner, ScreenRadius).ForEach(target => target.Brain.Status.ApplyWet(SoakSeconds));
            }

            return true;
        }

        // 사슬을 당긴다: 닻 쪽에서 해일이 일어 나에게로 쓸려 온다. 각성하면 해일에 번개가 섞인다.
        private void PullAnchorChain(WeaponZone anchor, Weapon weapon, CombatVector origin, int damage)
        {
            _anchorStages.TryGetValue(anchor, out WeaponStage stage);
            _anchorStages.Remove(anchor);
            CombatVector spot = anchor.Position;
            AddZone(WeaponZoneKind.Beam, weapon, spot, TideHalfWidth, 0.5f).End = origin;
            List<WeaponTarget> swept = Reachable(Along(spot, origin, TideHalfWidth), spot);
            StrikeAll(weapon, swept, damage, spot, melee: false);
            foreach (WeaponTarget target in swept)
            {
                target.Brain.Status.ApplyWet(SoakSeconds);
                CombatVector toOwner = origin - target.Brain.Position;
                float pull = Math.Min(TidePush, toOwner.Length - TideHoldDistance);
                if (pull > 0f)
                {
                    Push(target, toOwner.Normalized * pull);
                }
            }

            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            foreach (WeaponTarget target in swept)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.6f, 0.25f);
                _field.Strike(weapon, target, damage, target.Brain.Position, melee: false);
            }
        }
    }
}
