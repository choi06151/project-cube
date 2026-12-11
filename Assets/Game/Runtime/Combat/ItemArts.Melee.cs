using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>휘두르고, 맞히고, 헛쳤을 때의 누적 아이템 효과.</summary>
    public sealed partial class ItemArts
    {
        // PROVISIONAL(확정 아님)
        private const float ChainSeconds = 1.5f;
        private const float SameDirectionDegrees = 25f;
        private const float ExtraReach = 0.7f;
        private const float BackReach = 1.6f;
        private const float BackHalfAngle = 60f;
        private const float ExtraHalfAngle = 40f;
        private const float MissRippleReach = 3.5f;
        private const float MissRippleHalfWidth = 0.4f;
        private const float MissRipplePush = 0.9f;
        private const float SaltRootSeconds = 1.2f;
        private const float ThornRootSeconds = 1.2f;
        private const float FlipDistance = 1f;
        private const int GrindHits = 3;
        private const int RubHits = 3;
        private const float SparkReach = 3f;
        private const float BeatMinSeconds = 0.6f;
        private const float BeatMaxSeconds = 1.6f;
        private const float ClapReach = 2.5f;
        private const float ClapHalfWidth = 0.6f;
        private const float ClapPush = 1f;
        private const float CrowdRadius = 2.2f;
        private const float CrowdPush = 1.4f;
        private const float ForkReach = 2f;
        private const float ZipperRange = 3f;
        private const float TagSeconds = 6f;

        private readonly List<int> _swingHits = new();
        private CombatVector _facing = new(0f, -1f);
        private CombatVector _lastSwingFacing;
        private float _lastSwingAt = float.NegativeInfinity;
        private bool _extendsReach;
        private bool _scratchesBack;
        private bool _widens;
        private bool _swingLanded;
        private bool _awaitingMiss;
        private CombatVector _swingOrigin;
        private bool _featherReady;
        private bool _clapReady;
        private bool _ringReady;
        private bool _plateReady;
        private bool _crowdReady = true;
        private int _grindId = -1;
        private int _grindCount;
        private int _rubId = -1;
        private int _rubCount;
        private float _beatAt = float.NegativeInfinity;
        private float _tagFarthest;
        private int _lastHitId = -1;
        private string _lastHitWeapon;

        /// <summary>028 오목거울 비늘: 근접으로 쳐낸 적 탄을 되돌리는가.</summary>
        public bool TryReflect()
        {
            if (!Has("028"))
            {
                return false;
            }

            _game.Announce("028", "근접으로 적 탄을 침", "날아온 쪽으로 되돌림");
            return true;
        }

        /// <summary>근접 무기를 휘두르기 직전에 부른다.</summary>
        public void BeginSwing(CombatVector facing)
        {
            _facing = facing;
            _swingHits.Clear();
            _swingLanded = false;
            _awaitingMiss = false;

            // 이어 휘두르기 보너스는 쓰면 처음부터 다시 잰다.
            bool chained = _time - _lastSwingAt <= ChainSeconds;
            float alignment = chained ? CombatVector.Dot(_lastSwingFacing.Normalized, facing.Normalized) : 0f;
            _extendsReach = Has("G011") && alignment > Math.Cos(SameDirectionDegrees * Math.PI / 180.0);
            _scratchesBack = Has("G013") && alignment < -0.3f;
            _lastSwingAt = _extendsReach || _scratchesBack ? float.NegativeInfinity : _time;
            _lastSwingFacing = facing;
            _widens = _plateReady && Has("G018");
            _plateReady = false;
        }

        /// <summary>근접 무기를 휘두른 직후에 부른다. 날이 닿지 않은 곳까지 미치는 효과를 더한다.</summary>
        /// <param name="canMiss">무기를 땅에 꽂거나 거두는 동작이면 false. 빗나가도 헛친 것이 아니다.</param>
        public void EndSwing(Weapon weapon, CombatVector origin, CombatVector facing, int damage, bool canMiss)
        {
            _swingOrigin = origin;
            if (canMiss)
            {
                if (_extendsReach)
                {
                    Sweep("G011", "같은 방향 연속 휘두름", origin, facing, weapon.Range + ExtraReach, weapon.HalfAngleDegrees, damage);
                }

                if (_scratchesBack)
                {
                    Sweep("G013", "반대 방향으로 번갈아 휘두름", origin, facing * -1f, BackReach, BackHalfAngle, 1);
                }

                if (_widens)
                {
                    Sweep("G018", "처치 뒤 첫 휘두름", origin, facing, weapon.Range, weapon.HalfAngleDegrees + ExtraHalfAngle, damage);
                }
            }

            _awaitingMiss = canMiss && !_swingLanded;
        }

        /// <summary>적 목록에 없는 대상(보스·코어)을 쳤다. 헛친 것으로 보지 않는다.</summary>
        public void OtherHit() => _swingLanded = true;

        /// <summary>근접 공격이 적 하나를 맞혔다. 무기 자체 효과보다 먼저, 피해를 준 직후에 부른다.</summary>
        public void MeleeHit(Weapon weapon, WeaponTarget target, CombatVector from, TargetState before)
        {
            _swingLanded = true;
            _awaitingMiss = false;
            bool isBare = weapon == Weapon.BareHands;
            CombatVector away = Away(target, from, _facing);
            _featherReady = Has("G006");
            _ringReady |= !isBare;
            NoteWeaponHit(weapon, target);
            if (!_swingHits.Contains(target.Id))
            {
                _swingHits.Add(target.Id);
                ZipBetween(target);
            }

            if (isBare)
            {
                Clap(target, away);
                Rub(target);
            }

            if (target.Brain.Health.IsDead)
            {
                return;
            }

            EnemyStatus status = target.Brain.Status;
            Grind(target);
            Beat(target);
            if (before.JustWhiffed && Has("G014"))
            {
                status.ApplyRoot(ThornRootSeconds);
                _game.Announce("G014", "공격을 헛친 적을 근접 적중", $"고정 {ThornRootSeconds:0.#}초");
            }

            if (before.IsWet && Has("033"))
            {
                status.ApplyRoot(SaltRootSeconds);
                _game.Announce("033", "젖은 적을 근접 적중", $"고정 {SaltRootSeconds:0.#}초");
            }

            PassStagger(target, before);
            TieTag(target);
            PushOutOfCrowd(target, away);
            if (before.IsRooted && Has("090"))
            {
                status.ClearRoot();
                Push(target, from - (away * FlipDistance) - target.Brain.Position);
                _game.Announce("090", "고정된 적을 근접 적중", "고정을 풀고 등 뒤로 넘김");
            }
        }

        /// <summary>적을 벽까지만 민다. 벽에 막히면 벽 충돌 효과가 이어진다.</summary>
        public void Knock(WeaponTarget target, CombatVector offset) => Push(target, offset);

        private void ResetMelee()
        {
            _lastSwingAt = float.NegativeInfinity;
            _beatAt = float.NegativeInfinity;
            _featherReady = false;
            _clapReady = false;
            _ringReady = false;
            _plateReady = false;
            _crowdReady = true;
            _grindId = -1;
            _rubId = -1;
            _lastHitId = -1;
        }

        private void Sweep(string itemId, string condition, CombatVector origin, CombatVector facing, float reach, float halfAngle, int damage)
        {
            WeaponZone slash = Leave(WeaponZoneKind.Slash, itemId, origin, reach, 0.18f);
            slash.Direction = facing;
            slash.HalfAngleDegrees = halfAngle;
            List<WeaponTarget> reached = Reachable(
                Where(target => !_swingHits.Contains(target.Id)
                    && MeleeStrike.InArc(origin, facing, reach, halfAngle, target.Brain.Position, target.Radius)),
                origin);
            foreach (WeaponTarget target in reached)
            {
                _swingLanded = true;
                _swingHits.Add(target.Id);
                _game.StrikeByItem(itemId, target, damage, origin);
            }

            if (reached.Count > 0)
            {
                _game.Announce(itemId, condition, $"날이 닿지 않던 적 {reached.Count}명 적중");
            }
        }

        // 022 소라 확성기
        private void SenseMiss()
        {
            if (!_awaitingMiss || _game.IsAttackPending)
            {
                return;
            }

            _awaitingMiss = false;
            if (!Has("022"))
            {
                return;
            }

            CombatVector end = _swingOrigin + (_facing * MissRippleReach);
            ShowBeam("022", _swingOrigin, end, MissRippleHalfWidth);
            List<WeaponTarget> inPath = Along(_swingOrigin, end, MissRippleHalfWidth);
            inPath.RemoveAll(target => !IsConnected(_swingOrigin, target.Brain.Position));
            inPath.Sort((a, b) => (a.Brain.Position - _swingOrigin).Length.CompareTo((b.Brain.Position - _swingOrigin).Length));
            if (inPath.Count > 0)
            {
                Push(inPath[0], _facing * MissRipplePush);
                _game.Announce("022", "근접 헛침", "파문이 앞의 적을 밀어냄");
            }
        }

        private void SenseCrowd()
        {
            _crowdReady |= Around(_owner, CrowdRadius).Count < 2;
        }

        // 027 연자방아 눈금
        private void Grind(WeaponTarget target)
        {
            _grindCount = _grindId == target.Id ? _grindCount + 1 : 1;
            _grindId = target.Id;
            if (_grindCount < GrindHits || !Has("027"))
            {
                return;
            }

            _grindCount = 0;
            target.Brain.Status.ApplyStagger(ShortStaggerSeconds);
            _game.Announce("027", $"같은 적에게 {GrindHits}연속 근접 적중", $"비틀거림 {ShortStaggerSeconds:0.#}초");
        }

        // G012 박자 놓친 북채
        private void Beat(WeaponTarget target)
        {
            float rest = _time - _beatAt;
            _beatAt = _time;
            if (rest < BeatMinSeconds || rest > BeatMaxSeconds || !Has("G012"))
            {
                return;
            }

            _beatAt = float.NegativeInfinity;
            target.Brain.Status.ApplyStagger(ShortStaggerSeconds);
            _game.Announce("G012", "적중 뒤 잠깐 쉬고 다시 적중", $"비틀거림 {ShortStaggerSeconds:0.#}초");
        }

        // G016 이 빠진 지퍼: 한 번 휘둘러 두 번째 적을 맞힌 순간 둘 사이로 나간다.
        private void ZipBetween(WeaponTarget second)
        {
            if (_swingHits.Count != 2 || !Has("G016"))
            {
                return;
            }

            WeaponTarget? first = null;
            foreach (WeaponTarget target in _field.Targets)
            {
                if (target.Id == _swingHits[0])
                {
                    first = target;
                }
            }

            CombatVector middle = first != null
                ? (first.Value.Brain.Position + second.Brain.Position) * 0.5f
                : second.Brain.Position;
            LaunchShards(middle, _facing, ZipperRange, new[] { _swingHits[0], second.Id }, 0f);
            _game.Announce("G016", "한 번에 두 적 적중", "사이로 파편 1발");
        }

        // G017 박수 장갑
        private void Clap(WeaponTarget target, CombatVector away)
        {
            if (!_clapReady || !Has("G017"))
            {
                return;
            }

            _clapReady = false;
            CombatVector start = target.Brain.Position;
            CombatVector end = start + (away * ClapReach);
            ShowBeam("G017", start, end, ClapHalfWidth);
            List<WeaponTarget> behind = Reachable(Along(start, end, ClapHalfWidth), start);
            behind.RemoveAll(other => other.Id == target.Id);
            behind.ForEach(other => Push(other, away * ClapPush));
            _game.Announce("G017", "무기를 놓고 첫 맨손 적중", $"뒤쪽 적 {behind.Count}명 밀어냄");
        }

        // G081 마찰 발전기
        private void Rub(WeaponTarget target)
        {
            _rubCount = _rubId == target.Id ? _rubCount + 1 : 1;
            _rubId = target.Id;
            if (_rubCount < RubHits || !Has("G081"))
            {
                return;
            }

            _rubCount = 0;
            CombatVector from = target.Brain.Position;
            if (!TryNearest(from, SparkReach, target.Id, out WeaponTarget struck))
            {
                struck = target;
            }

            Spark("G081", from, struck);
            _game.Announce("G081", $"같은 적에게 맨손 {RubHits}연속 적중", "전기가 튀어 피해 1");
        }

        // G025 조율사의 집게
        private void PassStagger(WeaponTarget target, TargetState before)
        {
            if (before.IsStaggered || !Has("G025"))
            {
                return;
            }

            List<WeaponTarget> dazed = Around(target.Brain.Position, ForkReach);
            dazed.RemoveAll(other => other.Id == target.Id || !other.Brain.Status.IsStaggered);
            if (dazed.Count == 0)
            {
                return;
            }

            float seconds = Math.Max(ShortStaggerSeconds, dazed[0].Brain.Status.StaggerRemaining);
            dazed[0].Brain.Status.ClearStagger();
            target.Brain.Status.ApplyStagger(seconds);
            ShowBeam("G025", dazed[0].Brain.Position, target.Brain.Position, 0.12f);
            _game.Announce("G025", "비틀거리는 적의 옆 적을 적중", $"비틀거림 {seconds:0.#}초를 옮김");
        }

        // G021 묶음표 끈: 한 번에 한 적만 묶는다.
        private void TieTag(WeaponTarget target)
        {
            if (!Has("G021") || Find(WeaponZoneKind.Tag)?.TargetId == target.Id)
            {
                return;
            }

            _zones.RemoveAll(zone => zone.Kind == WeaponZoneKind.Tag);
            Leave(WeaponZoneKind.Tag, "G021", target.Brain.Position, 0.45f, TagSeconds).TargetId = target.Id;
            _tagFarthest = 0f;
        }

        // G023 배꼽 팽이
        private void PushOutOfCrowd(WeaponTarget target, CombatVector away)
        {
            if (!_crowdReady || !Has("G023") || Around(_owner, CrowdRadius).Count < 2)
            {
                return;
            }

            _crowdReady = false;
            Push(target, LeftOf(away) * CrowdPush);
            _game.Announce("G023", "둘 이상에게 둘러싸여 첫 적중", $"옆으로 밀어냄 {CrowdPush:0.#}");
        }

        // G097 교대 깃발
        private void NoteWeaponHit(Weapon weapon, WeaponTarget target)
        {
            bool swapped = _lastHitId == target.Id && _lastHitWeapon != weapon.Id;
            _lastHitId = target.Id;
            _lastHitWeapon = weapon.Id;
            if (swapped && !target.Brain.Health.IsDead && Has("G097"))
            {
                target.Brain.Status.ApplyStagger(ShortStaggerSeconds);
                _game.Announce("G097", "다른 무기로 같은 적을 연속 적중", $"비틀거림 {ShortStaggerSeconds:0.#}초");
            }
        }
    }
}
