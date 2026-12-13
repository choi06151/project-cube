using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 버섯 숲 주무기 5종(W050~W054)의 도감 공격과 진화·각성 공격(docs/design/주무기-도감-개편.md).
    /// 중독은 docs/design/효과-연계-용어집.md 를 따르고, 환각은 <see cref="EnemyStatus.ApplyHallucination"/>·<see cref="EnemyInfighting"/> 이 맡는다.
    /// 우산버섯 창의 활강·내리꽂기 이동은 화면 쪽 플레이어가 하고, 여기서는 땅에 닿을 때의 충격파와 다시 튀어 오를 높이만 정한다.
    /// 죽으면 무언가 일어나는 적(역병 독침·환각 폭발·버섯 병사)에는 보이지 않는 표식(<see cref="WeaponZoneKind.DeathMark"/>)을 붙여 둔다.
    /// </summary>
    public sealed partial class WeaponArts
    {
        // PROVISIONAL(확정 아님): 아래 거리·시간·세기는 모두 시험값이다.
        private const float CloudDistance = 1f;
        private const float CloudRadius = 1.2f;
        private const float CloudSeconds = 5f;
        private const float CloudMaxRadius = 4f;
        private const float CloudGrowPerSecond = 0.25f;
        private const float EndlessSeconds = 3600f;
        private const int MaxSpreadingClouds = 6;
        private const float DartFanDegrees = 8f;
        private const float PlagueDartRange = 4f;
        private const float PlagueDartSpeed = 12f;
        private const float PlungeRadius = 1.6f;
        private const float PlungeGrowPerDrop = 0.6f;
        private const float SpringBounce = 1.5f;
        private const float MeteorBounceGain = 1.5f;
        private const float MeteorMaxBounce = 8f;
        private const int MeteorMaxChain = 4;
        private const float MeteorChainGap = 3f;
        private const float FluteHalfAngle = 35f;
        private const float DreamSeconds = 3f;
        private const float LongDreamSeconds = 6f;
        private const float DreamBurstRadius = 1.5f;
        private const int DreamBurstDamage = 2;
        private const int ScytheStacks = 2;
        private const int RotScytheStacks = 3;
        private const float MushroomGrowSeconds = 1.2f;
        private const float MushroomQuickSeconds = 0.05f;
        private const float MushroomBurstRadius = 1.8f;

        private readonly HashSet<WeaponZone> _spreadingClouds = new();
        private readonly HashSet<PlayerProjectile> _darts = new();
        private readonly HashSet<PlayerProjectile> _plagueDarts = new();
        private readonly Dictionary<WeaponZone, DeathOmen> _omens = new();
        private readonly HashSet<int> _fulfilled = new();
        private int _plungeChain;
        private float _lastPlunge = float.NegativeInfinity;
        private int _pendingHeal;

        // 표식이 붙은 적이 죽으면 일어나는 일.
        private enum DeathOmen
        {
            Plague,
            Dream,
            DreamSoldier,
        }

        /// <summary>떨어지는 동안 갓을 펴 천천히 내려오는 무기인가(우산버섯 창). 공중에서 공격하면 내리꽂는다.</summary>
        public static bool Glides(Weapon weapon) => IsBookWeapon(weapon, "W052");

        /// <summary>무기가 채운 내 체력을 꺼낸다(한 번만).</summary>
        public int TakeHeal()
        {
            int heal = _pendingHeal;
            _pendingHeal = 0;
            return heal;
        }

        // 버섯 숲 근접 무기. 처리했으면 true.
        private bool TrySwingMushroom(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            if (IsBookWeapon(weapon, "W050"))
            {
                SwingSporeClub(weapon, stage, origin, facing, damage);
                return true;
            }

            if (IsBookWeapon(weapon, "W054"))
            {
                ReapWithFungus(weapon, stage, origin, facing, damage);
                return true;
            }

            return false;
        }

        // 버섯 곤봉: 후려치면 포자가 터져 느려진다. 진화하면 칠 때마다 포자 구름이 남고,
        // 각성하면 구름이 사라지지 않고 번져 나가며 안의 적을 중독시킨다.
        private void SwingSporeClub(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
            {
                BurstSpores(weapon, target.Brain.Position);
            }

            if (stage == WeaponStage.Base)
            {
                return;
            }

            bool spreads = stage == WeaponStage.Awakened;
            WeaponZone cloud = AddZone(
                WeaponZoneKind.SporeCloud, weapon, StopAtWall(origin, origin + (facing * CloudDistance)), CloudRadius, spreads ? EndlessSeconds : CloudSeconds);
            if (!spreads)
            {
                return;
            }

            _spreadingClouds.RemoveWhere(old => !_zones.Contains(old));
            if (_spreadingClouds.Count >= MaxSpreadingClouds)
            {
                // 가장 오래된 구름부터 걷힌다.
                WeaponZone oldest = _zones.Find(zone => _spreadingClouds.Contains(zone));
                _spreadingClouds.Remove(oldest);
                _zones.Remove(oldest);
            }

            _spreadingClouds.Add(cloud);
        }

        private void TickSporeCloud(WeaponZone cloud)
        {
            bool spreads = _spreadingClouds.Contains(cloud);
            if (spreads)
            {
                cloud.Radius = Math.Min(CloudMaxRadius, cloud.Radius + (CloudGrowPerSecond * _deltaTime));
            }

            foreach (WeaponTarget target in Around(cloud.Position, cloud.Radius))
            {
                target.Brain.Status.ApplySlow(SlowRefreshSeconds);
                if (spreads && !target.Brain.Status.IsPoisoned)
                {
                    target.Brain.Status.ApplyPoison();
                }
            }
        }

        // 대균류의 낫: 넓게 베어 중독을 두 겹(진화하면 세 겹) 쌓는다. 쓰러뜨린 자리마다 버섯이 자라 터지며 중독을 옮긴다.
        // 각성하면 벨 때마다 화면 안의 중독된 적 모두에게서 버섯이 터지고, 터질 때마다 내 체력이 찬다.
        private void ReapWithFungus(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            int stacks = stage == WeaponStage.Base ? ScytheStacks : RotScytheStacks;
            foreach (WeaponTarget target in Slash(weapon, origin, facing, damage))
            {
                target.Brain.Status.ApplyPoison(stacks);
                if (target.Brain.Health.IsDead)
                {
                    GrowMushroom(weapon, target.Brain.Position, stacks, stage == WeaponStage.Base ? MushroomGrowSeconds : MushroomQuickSeconds);
                }
            }

            if (stage != WeaponStage.Awakened)
            {
                return;
            }

            AddZone(WeaponZoneKind.Ripple, weapon, origin, ScreenRadius, 0.5f);
            foreach (WeaponTarget target in Around(origin, ScreenRadius))
            {
                if (target.Brain.Status.IsPoisoned)
                {
                    BurstMushroom(weapon, target.Brain.Position, stacks);
                    _pendingHeal++;
                }
            }
        }

        private void GrowMushroom(Weapon weapon, CombatVector at, int stacks, float seconds)
        {
            WeaponZone mushroom = AddZone(WeaponZoneKind.Mushroom, weapon, at, 0.5f, EndlessSeconds);
            After(seconds, () =>
            {
                if (_zones.Remove(mushroom))
                {
                    BurstMushroom(weapon, at, stacks);
                }
            });
        }

        // 버섯이 터지며 둘레의 적을 다치게 하고 중독을 옮긴다.
        private void BurstMushroom(Weapon weapon, CombatVector at, int stacks)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, at, MushroomBurstRadius, 0.4f);
            List<WeaponTarget> caught = Reachable(Around(at, MushroomBurstRadius), at);
            caught.ForEach(target => target.Brain.Status.ApplyPoison(stacks));
            StrikeAll(weapon, caught, 1, at, melee: false);
        }

        /// <summary>내리꽂아 땅에 닿았다. 충격파를 내고 다시 튀어 오를 높이를 돌려준다(0 이면 멈춘다).</summary>
        /// <param name="dropHeight">내리꽂기 시작한 높이에서 땅까지(월드 단위).</param>
        public float PlungeLanded(Weapon weapon, WeaponStage stage, CombatVector at, float dropHeight, int damage)
        {
            if (_time - _lastPlunge > MeteorChainGap)
            {
                _plungeChain = 0;
            }

            _lastPlunge = _time;
            float drop = Math.Max(0f, dropHeight);
            float radius = stage switch
            {
                WeaponStage.Evolved => PlungeRadius * 2f,
                WeaponStage.Awakened => PlungeRadius + (drop * PlungeGrowPerDrop),
                _ => PlungeRadius,
            };
            int blast = stage == WeaponStage.Awakened ? damage + (int)(drop * 0.5f) : damage;
            AddZone(WeaponZoneKind.Ripple, weapon, at, radius, 0.45f);
            StrikeAll(weapon, Reachable(Around(at, radius), at), blast, at, melee: false);
            switch (stage)
            {
                case WeaponStage.Evolved:
                    return SpringBounce;
                case WeaponStage.Awakened:
                    if (++_plungeChain >= MeteorMaxChain)
                    {
                        _plungeChain = 0;
                        return 0f;
                    }

                    return Math.Min(MeteorMaxBounce, drop + MeteorBounceGain);
                default:
                    return 0f;
            }
        }

        // 던진 순간: 독침 바람총은 진화하면 세 발을 함께 쏘고, 환각 피리는 탄 대신 음파가 부채꼴로 퍼진다.
        private void ThrownMushroom(PlayerProjectile shot, WeaponStage stage, CombatVector owner)
        {
            Weapon weapon = shot.Weapon;
            if (IsBookWeapon(weapon, "W051"))
            {
                _darts.Add(shot);
                if (stage == WeaponStage.Awakened)
                {
                    _plagueDarts.Add(shot);
                }

                if (stage == WeaponStage.Base)
                {
                    return;
                }

                foreach (float angle in new[] { DartFanDegrees, -DartFanDegrees })
                {
                    var dart = new PlayerProjectile(
                        weapon, shot.Position, Rotate(shot.Direction, angle), shot.Damage,
                        isShard: true, overrideRange: shot.MaxRange, overrideSpeed: shot.Speed);
                    _darts.Add(dart);
                    if (stage == WeaponStage.Awakened)
                    {
                        _plagueDarts.Add(dart);
                    }

                    _field.Launch(dart);
                }
            }
            else if (IsBookWeapon(weapon, "W053"))
            {
                shot.Kill();
                PlayFlute(weapon, stage, owner, shot.Direction, shot.Damage);
            }
        }

        // 환각 피리: 음파가 부채꼴로 퍼져 맞은 적이 잠시 서로를 공격한다. 진화하면 환각이 길고 환각 중에 죽은 적은 터진다.
        // 각성하면 화면 안의 적이 전부 환각에 빠지고 쓰러진 적은 버섯 병사(아군)로 일어난다.
        private void PlayFlute(Weapon weapon, WeaponStage stage, CombatVector origin, CombatVector facing, int damage)
        {
            ShowSlash(weapon, origin, facing, weapon.Range, FluteHalfAngle);
            List<WeaponTarget> heard = Reachable(
                Where(target => (target.Brain.Position - origin).Length <= weapon.Range + target.Radius
                    && AngleBetween(facing, target.Brain.Position - origin) <= FluteHalfAngle),
                origin);
            List<WeaponTarget> dreaming = stage == WeaponStage.Awakened ? Around(origin, ScreenRadius) : heard;
            float seconds = stage == WeaponStage.Base ? DreamSeconds : LongDreamSeconds;
            foreach (WeaponTarget target in dreaming)
            {
                target.Brain.Status.ApplyHallucination(seconds);
                if (stage != WeaponStage.Base)
                {
                    MarkDeath(weapon, target, stage == WeaponStage.Awakened ? DeathOmen.DreamSoldier : DeathOmen.Dream, seconds);
                }
            }

            // 환각과 표식을 먼저 걸어 둔다: 음파에 쓰러진 적도 환각 중에 죽은 것이다.
            StrikeAll(weapon, heard, damage, origin, melee: false);
        }

        // 맞힌 순간: 독침은 중독을 쌓고, 각성한 바람총의 독침에 맞은 적은 죽을 때 독침을 사방으로 뿜는다.
        private void MushroomShotHit(PlayerProjectile shot, WeaponTarget target)
        {
            if (!_darts.Contains(shot) && !_plagueDarts.Contains(shot))
            {
                return;
            }

            target.Brain.Status.ApplyPoison();
            if (_plagueDarts.Contains(shot))
            {
                MarkDeath(shot.Weapon, target, DeathOmen.Plague, EndlessSeconds);
            }
        }

        private void MarkDeath(Weapon weapon, WeaponTarget target, DeathOmen omen, float seconds)
        {
            if (_fulfilled.Contains(target.Id) && !TryFind(target.Id, out _))
            {
                // 이미 죽어 일이 일어난 적은 다시 터지지 않는다(같은 번호로 새로 난 적은 산 적이라 다시 걸린다).
                return;
            }

            _fulfilled.Remove(target.Id);

            foreach (KeyValuePair<WeaponZone, DeathOmen> marked in _omens)
            {
                if (marked.Key.TargetId == target.Id && marked.Value == omen && _zones.Contains(marked.Key))
                {
                    marked.Key.Remaining = Math.Max(marked.Key.Remaining, seconds);
                    return;
                }
            }

            WeaponZone mark = AddZone(WeaponZoneKind.DeathMark, weapon, target.Brain.Position, 0.3f, seconds);
            mark.TargetId = target.Id;
            _omens[mark] = omen;
        }

        // 표식: 산 적을 따라다니다가 그 적이 죽으면 그 자리에서 일이 일어난다. 환각이 풀리면 환각 표식도 떨어진다.
        private bool TickDeathMark(WeaponZone mark)
        {
            if (!_omens.TryGetValue(mark, out DeathOmen omen))
            {
                return false;
            }

            if (TryFind(mark.TargetId, out WeaponTarget alive))
            {
                mark.Position = alive.Brain.Position;
                bool stillDreaming = omen == DeathOmen.Plague || alive.Brain.Status.IsHallucinating;
                if (!stillDreaming)
                {
                    _omens.Remove(mark);
                }

                return stillDreaming;
            }

            _omens.Remove(mark);
            _fulfilled.Add(mark.TargetId);
            switch (omen)
            {
                case DeathOmen.Plague:
                    BurstIntoDarts(mark.Weapon, mark.Position, mark.TargetId);
                    break;
                case DeathOmen.Dream:
                    Burst(mark.Weapon, mark.Position, DreamBurstDamage, DreamBurstRadius);
                    break;
                case DeathOmen.DreamSoldier:
                    Burst(mark.Weapon, mark.Position, DreamBurstDamage, DreamBurstRadius);
                    RaiseSoldier(mark.Weapon, mark.Position, WeaponStage.Base);
                    break;
            }

            return false;
        }

        private void BurstIntoDarts(Weapon weapon, CombatVector at, int source)
        {
            AddZone(WeaponZoneKind.Ripple, weapon, at, 0.8f, 0.3f);
            for (int i = 0; i < 8; i++)
            {
                var dart = new PlayerProjectile(
                    weapon, at, Rotate(new CombatVector(1f, 0f), i * 45f), 1,
                    isShard: true, overrideRange: PlagueDartRange, overrideSpeed: PlagueDartSpeed);
                dart.Ignore(source);
                _plagueDarts.Add(dart);
                _field.Launch(dart);
            }
        }

        private void EndedMushroom(PlayerProjectile shot)
        {
            _darts.Remove(shot);
            _plagueDarts.Remove(shot);
        }

        private void ClearMushroom()
        {
            _spreadingClouds.Clear();
            _darts.Clear();
            _plagueDarts.Clear();
            _omens.Clear();
            _fulfilled.Clear();
            _plungeChain = 0;
            _lastPlunge = float.NegativeInfinity;
            _pendingHeal = 0;
        }
    }
}
