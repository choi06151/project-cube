using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 사막 주무기 5종(W040~W044)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 중독과 아군(모래 병사)은 docs/design/효과-연계-용어집.md 를 따른다. 태양 원반의 "떠 있다 돌아오기"는 옛 고유 공격을 그대로 쓰고
    /// 떠 있는 동안의 불·끌기·광선을 더한다. 언월도의 잔상은 여기서 다시 낸다(진화하면 두 번).
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float BackstabDot = 0.3f;
        private const int CrescentBackstabScale = 2;
        private const float TwinCutDelay = 0.12f;
        private const float MirageOffset = 1f;
        private const float WhipTipDistance = 2f;
        private const int TailStings = 3;
        private const float TailStingGap = 0.12f;
        private const float StingerRange = 6f;
        private const float StingerSpeed = 12f;
        private const float SunBurnRadius = 2f;
        private const float SunPullRadius = 3.5f;
        private const float SoldierRadius = 0.6f;
        private const float SoldierSpawnDistance = 1.5f;
        private const float SoldierSeconds = 8f;
        private const float SoldierLure = 4f;
        private const float SoldierSeek = 5f;
        private const float SoldierReach = 1f;
        private const float SoldierSpeed = 3f;
        private const float SoldierCooldown = 0.6f;
        private const int MaxSoldiers = 10;
        private const float EchoGap = 0.4f;
        private const float TimeStopRadius = 4f;
        private const float TimeStopSeconds = 2f;
        private const float StoppedWorldSeconds = 1.5f;

        private readonly HashSet<PlayerProjectile> _stingers = new();
        private readonly HashSet<PlayerProjectile> _risenSuns = new();
        private readonly Dictionary<WeaponZone, float> _soldierCooldowns = new();
        private readonly Dictionary<WeaponZone, WeaponStage> _soldierStages = new();
        private readonly Dictionary<int, int> _stoppedCuts = new();
        private float _timeResumesAt;

        // 사막 근접 무기. 처리했으면 true.
        private bool TrySwingDesert(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage, float charge)
        {
            if (IsBookWeapon(weapon, "W040"))
            {
                CutCrescent(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W041"))
            {
                LashScorpionTail(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W044"))
            {
                CutThroughTime(weapon, stage, origin, facing, damage, charge);
                return true;
            }

            return false;
        }

        // 초승달 칼: 등 뒤에서 베면 크게 다친다. 진화하면 두 자루로 번갈아 베고, 각성하면 분신 둘이 양옆에서 함께 베며 모두 등 뒤로 친다.
        private void CutCrescent(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            bool always = stage == WeaponStage.Awakened;
            CutFrom(weapon, origin, facing, damage, always);
            if (stage != WeaponStage.Base)
            {
                After(TwinCutDelay, () => CutFrom(weapon, origin, facing, damage, always));
            }

            if (!always)
            {
                return;
            }

            foreach (float side in new[] { 1f, -1f })
            {
                CombatVector twin = StopAtWall(origin, origin + (LeftOf(facing) * (side * MirageOffset)));
                AddZone(WeaponZoneKind.Ripple, weapon, twin, 0.5f, 0.25f);
                CutFrom(weapon, twin, facing, damage, alwaysBehind: true);
            }
        }

        private void CutFrom(Weapon weapon, CombatVector origin, CombatVector facing, int damage, bool alwaysBehind)
        {
            ShowSlash(weapon, origin, facing, weapon.Range, weapon.HalfAngleDegrees);
            bool landed = false;
            foreach (WeaponTarget target in InReach(weapon, origin, facing))
            {
                bool behind = alwaysBehind || IsBehind(target, origin);
                landed |= _field.Strike(weapon, target, behind ? damage * CrescentBackstabScale : damage, origin, melee: true);
            }

            landed |= _field.StrikeOthers(weapon, origin, facing, weapon.Range, damage);
            WearIf(landed, weapon);
        }

        // 적이 등을 보이고 있는가(적이 바라보는 쪽에 내가 없다).
        private static bool IsBehind(WeaponTarget target, CombatVector from)
        {
            CombatVector toTarget = (target.Brain.Position - from).Normalized;
            CombatVector facing = target.Brain.Facing;
            return (toTarget.X * facing.X) + (toTarget.Z * facing.Z) > BackstabDot;
        }

        // 전갈 채찍: 멀리 후려치고 끝의 독침에 맞은 적은 중독된다. 진화하면 끝이 세 번 찌르며 세 겹을 쌓고,
        // 각성하면 맞은 적의 중독 겹만큼 독침이 갈라져 둘레의 적을 쫓아간다.
        private void LashScorpionTail(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            List<WeaponTarget> tips = Slash(weapon, origin, facing, damage);
            tips.RemoveAll(target => (target.Brain.Position - origin).Length < WhipTipDistance);
            tips.ForEach(target => target.Brain.Status.ApplyPoison());
            if (stage == WeaponStage.Base)
            {
                return;
            }

            for (int i = 1; i < TailStings; i++)
            {
                After(i * TailStingGap, () => tips.ForEach(target =>
                {
                    if (TryFind(target.Id, out WeaponTarget stung))
                    {
                        AddZone(WeaponZoneKind.Ripple, weapon, stung.Brain.Position, 0.4f, 0.15f);
                        _field.Strike(weapon, stung, 1, origin, melee: false);
                        stung.Brain.Status.ApplyPoison();
                    }
                }));
            }

            if (stage == WeaponStage.Awakened)
            {
                After(TailStings * TailStingGap, () => tips.ForEach(target => SplitStingers(weapon, target)));
            }
        }

        // 독침이 맞은 적의 중독 겹만큼 갈라져 가까운 적들을 노린다.
        private void SplitStingers(Weapon weapon, WeaponTarget source)
        {
            if (!TryFind(source.Id, out WeaponTarget stung))
            {
                return;
            }

            CombatVector at = stung.Brain.Position;
            List<WeaponTarget> prey = Around(at, StingerRange);
            prey.RemoveAll(target => target.Id == stung.Id);
            SortByDistance(prey, at);
            if (prey.Count == 0)
            {
                return;
            }

            for (int i = 0; i < stung.Brain.Status.PoisonStacks; i++)
            {
                CombatVector toPrey = prey[i % prey.Count].Brain.Position - at;
                var stinger = new PlayerProjectile(
                    weapon, at, toPrey, 1, isShard: true, overrideRange: toPrey.Length + 1f, overrideSpeed: StingerSpeed);
                stinger.Ignore(stung.Id);
                _stingers.Add(stinger);
                _field.Launch(stinger);
            }
        }

        // 시간을 베는 언월도: 벤 자리에서 잠시 뒤 잔상이 한 번 더 벤다(진화하면 두 번). 끝까지 모으면 둘레의 시간이 멈춘다.
        // 각성하면 휘두르는 동안 세상이 멈추고, 멈춘 사이 벤 만큼 시간이 다시 흐를 때 한꺼번에 터진다.
        private void CutThroughTime(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage, float charge)
        {
            List<WeaponTarget> cut = Slash(weapon, origin, facing, damage);
            WeaponZone echo = AddZone(WeaponZoneKind.EchoMark, weapon, origin, weapon.Range, weapon.EffectStrength);
            echo.Direction = facing;
            echo.HalfAngleDegrees = weapon.HalfAngleDegrees;
            After(weapon.EffectStrength, () => Slash(weapon, origin, facing, damage));
            if (stage != WeaponStage.Base)
            {
                After(weapon.EffectStrength + EchoGap, () => Slash(weapon, origin, facing, damage));
            }

            if (charge >= 1f)
            {
                AddZone(WeaponZoneKind.Ripple, weapon, origin, TimeStopRadius, 0.5f);
                Around(origin, TimeStopRadius).ForEach(target => target.Brain.Status.ApplyStagger(TimeStopSeconds));
            }

            if (stage == WeaponStage.Awakened)
            {
                StopTheWorld(weapon, origin, cut, damage);
            }
        }

        private void StopTheWorld(Weapon weapon, CombatVector origin, List<WeaponTarget> cut, int damage)
        {
            Around(origin, ScreenRadius).ForEach(target => target.Brain.Status.ApplyStagger(StoppedWorldSeconds));
            foreach (WeaponTarget target in cut)
            {
                _stoppedCuts.TryGetValue(target.Id, out int count);
                _stoppedCuts[target.Id] = count + 1;
            }

            _timeResumesAt = _time + StoppedWorldSeconds;
            After(StoppedWorldSeconds, () =>
            {
                // 그사이 또 휘둘렀으면 멈춤이 늘어났다. 마지막 휘두르기의 예약만 터뜨린다.
                if (_time + 0.0001f < _timeResumesAt)
                {
                    return;
                }

                foreach (KeyValuePair<int, int> stopped in _stoppedCuts)
                {
                    if (TryFind(stopped.Key, out WeaponTarget target))
                    {
                        AddZone(WeaponZoneKind.Ripple, weapon, target.Brain.Position, 0.9f, 0.35f);
                        _field.Strike(weapon, target, damage * stopped.Value, target.Brain.Position, melee: false);
                    }
                }

                _stoppedCuts.Clear();
            });
        }

        // 던진 순간: 모래 군주의 홀은 모래 병사가 되어 돌진하고, 진화하면 미라 병사 셋이 곁에 일어난다.
        private void ThrownDesert(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            if (!IsBookWeapon(shot.Weapon, "W043"))
            {
                return;
            }

            shot.Radius = SoldierRadius;
            if (stage == WeaponStage.Base)
            {
                return;
            }

            foreach (float degrees in new[] { 90f, -90f, 180f })
            {
                RaiseSoldier(shot.Weapon, StopAtWall(owner, owner + (Rotate(shot.Direction, degrees) * SoldierSpawnDistance)), stage);
            }
        }

        // 모래 병사(아군)를 일으킨다. 열까지만 거느린다.
        private void RaiseSoldier(Weapon weapon, CombatVector at, WeaponStage stage)
        {
            // 시간이 다 된 병사의 기록을 치운 뒤 센다.
            var gone = new List<WeaponZone>();
            foreach (WeaponZone old in _soldierCooldowns.Keys)
            {
                if (!_zones.Contains(old))
                {
                    gone.Add(old);
                }
            }

            gone.ForEach(old =>
            {
                _soldierCooldowns.Remove(old);
                _soldierStages.Remove(old);
            });
            if (_soldierCooldowns.Count >= MaxSoldiers)
            {
                return;
            }

            WeaponZone soldier = AddZone(WeaponZoneKind.SandSoldier, weapon, at, 0.4f, SoldierSeconds);
            soldier.LureRadius = SoldierLure;
            _soldierCooldowns[soldier] = 0f;
            _soldierStages[soldier] = stage;
            AddZone(WeaponZoneKind.Ripple, weapon, at, 0.7f, 0.3f);
        }

        // 모래 병사: 가까운 적에게 걸어가 친다. 각성한 홀의 병사가 쓰러뜨린 적도 병사로 일어난다.
        private bool TickSandSoldier(WeaponZone soldier)
        {
            if (!_soldierCooldowns.TryGetValue(soldier, out float cooldown))
            {
                return false;
            }

            cooldown -= _deltaTime;
            List<WeaponTarget> near = Around(soldier.Position, SoldierSeek);
            if (near.Count > 0)
            {
                SortByDistance(near, soldier.Position);
                WeaponTarget prey = near[0];
                CombatVector toPrey = prey.Brain.Position - soldier.Position;
                float gap = toPrey.Length - prey.Radius - SoldierReach;
                if (gap > 0f)
                {
                    soldier.Position = StopAtWall(soldier.Position, soldier.Position + (toPrey.Normalized * Math.Min(gap, SoldierSpeed * _deltaTime)));
                }
                else if (cooldown <= 0f)
                {
                    cooldown = SoldierCooldown;
                    AddZone(WeaponZoneKind.Ripple, soldier.Weapon, prey.Brain.Position, 0.45f, 0.15f);
                    _field.Strike(soldier.Weapon, prey, 1, soldier.Position, melee: false);
                    RiseIfFallen(soldier.Weapon, prey, _soldierStages.TryGetValue(soldier, out WeaponStage stage) ? stage : WeaponStage.Base);
                }
            }

            _soldierCooldowns[soldier] = cooldown;
            return true;
        }

        private void RiseIfFallen(Weapon weapon, WeaponTarget target, WeaponStage stage)
        {
            if (stage == WeaponStage.Awakened && target.Brain.Health.IsDead)
            {
                RaiseSoldier(weapon, target.Brain.Position, stage);
            }
        }

        // 날아가는 동안: 끝에 떠 있는 태양 원반은 둘레를 태우고, 진화하면 끌어당기며, 각성하면 화면 전체에 광선을 내리쬔다.
        private void HoverSun(PlayerProjectile shot)
        {
            if (shot.IsShard || !IsBookWeapon(shot.Weapon, "W042") || shot.Traveled < shot.MaxRange)
            {
                return;
            }

            Around(shot.Position, SunBurnRadius).ForEach(Ignite);
            if (shot.Stage != WeaponStage.Base)
            {
                Swirl(shot.Position, SunPullRadius);
            }

            if (shot.Stage != WeaponStage.Awakened || !_risenSuns.Add(shot))
            {
                return;
            }

            AddZone(WeaponZoneKind.Ripple, shot.Weapon, _owner, ScreenRadius, 0.6f);
            foreach (WeaponTarget target in Around(_owner, ScreenRadius))
            {
                AddZone(WeaponZoneKind.Beam, shot.Weapon, shot.Position, 0.15f, 0.4f).End = target.Brain.Position;
                Ignite(target);
                _field.Strike(shot.Weapon, target, shot.Damage, shot.Position, melee: false);
            }
        }

        // 맞힌 순간(파편 포함): 독침은 중독시키고, 각성한 홀이 쓰러뜨린 적은 모래 병사로 일어난다.
        private void DesertShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            if (_stingers.Contains(shot))
            {
                target.Brain.Status.ApplyPoison();
                return;
            }

            if (!shot.IsShard && IsBookWeapon(shot.Weapon, "W043"))
            {
                RiseIfFallen(shot.Weapon, target, shot.Stage);
            }
        }

        private void EndedDesert(PlayerProjectile shot)
        {
            _stingers.Remove(shot);
            _risenSuns.Remove(shot);
        }
    }
}
