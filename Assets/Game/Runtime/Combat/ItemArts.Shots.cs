using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>던지고, 튕기고, 맞히고, 빗나갔을 때의 누적 아이템 효과. 파편은 던진 것으로 치지 않는다.</summary>
    public sealed partial class ItemArts
    {
        // PROVISIONAL(확정 아님)
        private const float StillBeforeThrowSeconds = 0.3f;
        private const float BellowsSeconds = 4f;
        private const float BellowsPull = 2f;
        private const float SandRadius = 1.5f;
        private const float SandSeconds = 4f;
        private const float CoinSeconds = 8f;
        private const float CoinHalfWidth = 0.35f;
        private const float PencilShardRange = 2.4f;
        private const float TallySlowSeconds = 2f;
        private const float DewWetSeconds = 4f;
        private const float FanReach = 3f;
        private const float FanHalfAngle = 45f;
        private const float FanWetSeconds = 4f;
        private const float MossReach = 4f;
        private const float HorseshoeReach = 6f;
        private const float HorseshoeMaxDegrees = 40f;

        private readonly Dictionary<PlayerProjectile, ShotMark> _marks = new();
        private int _tallyId = -1;
        private int _coinId = -1;
        private bool _dewReady;

        /// <summary>무기를 던졌다. 준비해 둔 효과가 이 투척물에 실린다.</summary>
        /// <param name="isLast">이 투척으로 무기를 다 썼는가.</param>
        public void Thrown(PlayerProjectile shot, bool isLast)
        {
            var mark = new ShotMark
            {
                IsLast = isLast,
                LeavesSand = _still >= StillBeforeThrowSeconds && Has("016"),
                DropsShards = _featherReady && Has("G006"),
                Wets = _dewReady && !_isRaining && Has("067"),
                PullsToLanding = _time - _landedAt <= BellowsSeconds && Has("098"),
            };
            _marks[shot] = mark;
            _featherReady = false;
            _dewReady &= !mark.Wets;
            if (mark.PullsToLanding)
            {
                _landedAt = float.NegativeInfinity;
            }
        }

        /// <summary>던진 무기가 벽에서 튕겼다.</summary>
        public void ShotBounced(PlayerProjectile shot)
        {
            CombatVector contact = shot.Position;
            if (Has("006"))
            {
                ShowRipple("006", contact, 0.6f);
                bool struck = TryNearest(contact, MossReach, -1, out WeaponTarget nearest);
                if (struck)
                {
                    Spark("006", contact, nearest);
                }

                _game.Announce("006", "투척물 도탄", struck ? "불꽃이 가까운 적에게 피해 1" : "불꽃만 튐(가까운 적 없음)");
            }

            if (Has("017") && TryNearest(contact, HorseshoeReach, -1, out WeaponTarget aimed))
            {
                float degrees = SignedDegrees(shot.Direction, aimed.Brain.Position - contact);
                float turn = Math.Max(-HorseshoeMaxDegrees, Math.Min(HorseshoeMaxDegrees, degrees));
                shot.Turn(Rotate(shot.Direction, turn));
                _game.Announce("017", "투척물 도탄", $"가까운 적 쪽으로 {Math.Abs(turn):0}도 꺾임");
            }
        }

        /// <summary>던진 무기가 적을 맞혔다. 무기 자체 효과가 걸린 뒤에 부른다.</summary>
        public void ShotHit(PlayerProjectile shot, WeaponTarget target, TargetState before)
        {
            if (shot.IsShard)
            {
                return;
            }

            CombatVector impact = target.Brain.Position;
            bool isDead = target.Brain.Health.IsDead;
            NoteWeaponHit(shot.Weapon, target);
            if (before.IsWet && Has("072"))
            {
                SprayBehind(target, impact, shot.Direction);
            }

            if (shot.HitCount != 1)
            {
                return;
            }

            LinkCoins(target, impact);
            Tally(target, isDead);
            if (!_marks.TryGetValue(shot, out ShotMark mark))
            {
                return;
            }

            if (mark.LeavesSand)
            {
                Leave(WeaponZoneKind.Pool, "016", impact, SandRadius, SandSeconds);
                _game.Announce("016", "멈춰 서서 던진 투척 적중", $"느려지는 모래밭 {SandSeconds:0.#}초");
            }

            if (mark.DropsShards)
            {
                LaunchShards(impact, shot.Direction, PencilShardRange, new[] { target.Id }, 0f, 120f, -120f);
                _game.Announce("G006", "근접 적중 뒤 첫 투척 적중", "적 발밑에서 파편 3발");
            }

            if (isDead)
            {
                return;
            }

            if (mark.Wets)
            {
                target.Brain.Status.ApplyWet(DewWetSeconds);
                _game.Announce("067", "모은 이슬을 실은 투척 적중", $"젖음 {DewWetSeconds:0.#}초");
            }

            if (mark.PullsToLanding)
            {
                CombatVector back = _landedSpot - impact;
                ShowBeam("098", impact, _landedSpot, 0.3f);
                Push(target, back.Normalized * Math.Min(BellowsPull, back.Length));
                _game.Announce("098", "강한 착지 뒤 첫 투척 적중", "착지점 쪽으로 끌어당김");
            }
        }

        /// <summary>던진 무기가 멈췄다.</summary>
        public void ShotEnded(PlayerProjectile shot)
        {
            _marks.Remove(shot);
            if (shot.IsShard || shot.HitCount > 0)
            {
                return;
            }

            _tallyId = -1;

            // 벽에 막혀 멈춘 것은 사거리 끝까지 간 것이 아니다. 줄 달린 무기는 원래 돌아온다.
            CombatVector back = shot.Origin - shot.Position;
            if (shot.Traveled < shot.MaxRange || shot.Weapon.ConsumeKind == WeaponConsumeKind.Returnable || back.Length < 0.5f || !Has("013"))
            {
                return;
            }

            _field.Launch(new PlayerProjectile(
                shot.Weapon, shot.Position, back, shot.Damage, isShard: true, overrideRange: back.Length, overrideSpeed: shot.Speed));
            _game.Announce("013", "빗나간 투척이 사거리 끝에 닿음", "던진 자리로 되돌아옴");
        }

        private void ResetShots()
        {
            _tallyId = -1;
            _coinId = -1;
            _dewReady = false;
        }

        // 마지막 무기로 처치했는지는 처치 처리에서 본다.
        private bool IsLastShot(Weapon weapon)
        {
            foreach (KeyValuePair<PlayerProjectile, ShotMark> pair in _marks)
            {
                if (pair.Key.Weapon == weapon && pair.Value.IsLast && pair.Key.HitCount > 0)
                {
                    return true;
                }
            }

            return false;
        }

        // 072 물총새 깃촉
        private void SprayBehind(WeaponTarget target, CombatVector impact, CombatVector direction)
        {
            WeaponZone fan = Leave(WeaponZoneKind.Slash, "072", impact, FanReach, 0.25f);
            fan.Direction = direction;
            fan.HalfAngleDegrees = FanHalfAngle;
            List<WeaponTarget> behind = Where(other => other.Id != target.Id
                && MeleeStrike.InArc(impact, direction, FanReach, FanHalfAngle, other.Brain.Position, other.Radius));
            behind.ForEach(other => other.Brain.Status.ApplyWet(FanWetSeconds));
            if (behind.Count > 0)
            {
                _game.Announce("072", "젖은 적에게 투척 적중", $"뒤쪽 적 {behind.Count}명 젖음");
            }
        }

        // 014 쌍둥이 동전
        private void LinkCoins(WeaponTarget target, CombatVector impact)
        {
            if (!Has("014"))
            {
                return;
            }

            WeaponZone coin = Find(WeaponZoneKind.Coin);
            if (coin == null || _coinId == target.Id)
            {
                _zones.Remove(coin);
                Leave(WeaponZoneKind.Coin, "014", impact, 0.35f, CoinSeconds);
                _coinId = target.Id;
                return;
            }

            _zones.Remove(coin);
            ShowBeam("014", coin.Position, impact, CoinHalfWidth);
            List<WeaponTarget> between = Along(coin.Position, impact, CoinHalfWidth);
            between.RemoveAll(other => other.Id == target.Id || other.Id == _coinId);
            between.ForEach(other => _game.StrikeByItem("014", other, 1, coin.Position));
            _game.Announce("014", "두 적에게 차례로 투척 적중", $"사이의 적 {between.Count}명 피해 1");
        }

        // G007 빗금 표찰
        private void Tally(WeaponTarget target, bool isDead)
        {
            bool isSecond = _tallyId >= 0 && _tallyId != target.Id;
            _tallyId = isSecond ? -1 : target.Id;
            if (isSecond && !isDead && Has("G007"))
            {
                target.Brain.Status.ApplySlow(TallySlowSeconds);
                _game.Announce("G007", "서로 다른 두 적에게 연속 투척 적중", $"둔화 {TallySlowSeconds:0.#}초");
            }
        }

        private static float SignedDegrees(CombatVector from, CombatVector to)
        {
            double cross = (from.X * to.Z) - (from.Z * to.X);
            return (float)(Math.Atan2(cross, CombatVector.Dot(from, to)) * 180.0 / Math.PI);
        }

        /// <summary>던지는 순간 이 투척물에 실린 준비.</summary>
        private sealed class ShotMark
        {
            public bool IsLast { get; set; }

            public bool LeavesSand { get; set; }

            public bool DropsShards { get; set; }

            public bool Wets { get; set; }

            public bool PullsToLanding { get; set; }
        }
    }
}
