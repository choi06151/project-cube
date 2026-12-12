using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>처치하고, 맞고, 회복하고, 내려섰을 때의 누적 아이템 효과.</summary>
    public sealed partial class ItemArts
    {
        // PROVISIONAL(확정 아님)
        private const float ItemLureRadius = 5f;
        private const float WhistleSeconds = 2.5f;
        private const float SeedSeconds = 12f;
        private const float OrbSeconds = 10f;
        private const float OrbRadius = 0.7f;
        private const float DummySeconds = 4f;
        private const float DummyDistance = 2f;
        private const float DummyWindowSeconds = 4f;
        private const float DummyCollapseDistance = 0.8f;
        private const float SideDot = 0.3f;
        private const float PendulumPush = 1.2f;
        private const float TearRadius = 1.4f;
        private const float TearSeconds = 4f;
        private const float WhiskerReach = 5f;
        private const float HuskSeconds = 3f;
        private const float TeacupRange = 3.5f;
        private const float FrostRadius = 2.5f;
        private const float FrostSlowSeconds = 2.5f;
        private const float ChaserSeconds = 6f;
        private const float ChaserReach = 8f;
        private const float ButtonRootSeconds = 1.5f;
        private const float BerrySeconds = 3f;
        private const float EchoRadius = 3f;
        private const float EchoStaggerSeconds = 1f;
        private const float CloudRadius = 1.6f;
        private const float CloudSeconds = 4f;

        private CombatVector? _dummySpot;
        private float _dummyUntil;
        private float _landedAt = float.NegativeInfinity;
        private CombatVector _landedSpot;
        private bool _ladleFilled;
        private bool _frosted;
        private int _chaserId = -1;
        private float _chaserUntil;
        private int _stitchAmount;
        private bool _buttonReady;
        private bool _standUsed;
        private bool _isInDebt;
        private bool _bandageReady = true;
        private bool _warmerReady = true;
        private Weapon _lastMeleeKill;
        private float _lastMeleeKillAt = float.NegativeInfinity;

        /// <summary>G048 안감 방패: 등 쪽 보호막이 있는가.</summary>
        public bool HasBackShield { get; private set; }

        private Health Body => _game.PlayerHealth;

        // "체력이 낮다"는 5칸 중 2칸 이하로 본다.
        private bool IsLow => Body.Current * 5 <= Body.Max * 2;

        private bool IsHalfOrLess => Body.Current * 2 <= Body.Max;

        /// <summary>적이 쓰러졌다.</summary>
        /// <param name="weapon">쓰러뜨린 무기. 아이템 피해로 쓰러졌으면 null.</param>
        /// <param name="melee">직접 휘둘러 쓰러뜨렸으면 true.</param>
        public void Killed(WeaponTarget target, Weapon weapon, bool melee)
        {
            CombatVector spot = target.Brain.Position;
            if (Has("041"))
            {
                LeaveLure(WeaponZoneKind.Decoy, "041", spot, WhistleSeconds);
                _game.Announce("041", "적 처치", $"그 자리에 휘파람 미끼 {WhistleSeconds:0.#}초");
            }

            if (Has("042"))
            {
                _zones.RemoveAll(zone => zone.Kind == WeaponZoneKind.Seed);
                Leave(WeaponZoneKind.Seed, "042", spot, SeedTouchRadius, SeedSeconds);
                _game.Announce("042", "적 처치", "그 자리에 진흙 씨앗");
            }

            if (IsLow && Has("045") && _game.GrantShield())
            {
                _game.Announce("045", "체력이 낮을 때 처치", "보호막 1겹");
            }

            if (weapon != null && IsLastShot(weapon))
            {
                DropOrb();
            }

            if (!melee)
            {
                return;
            }

            _plateReady = true;
            _lastMeleeKill = weapon;
            _lastMeleeKillAt = _time;
            if (Has("G061"))
            {
                _dummySpot = spot;
                _dummyUntil = _time + DummyWindowSeconds;
            }

            if (weapon == Weapon.BareHands && _ringReady)
            {
                _ringReady = false;
                if (Has("G095") && _game.GrantShield())
                {
                    _game.Announce("G095", "무기를 놓고 맨손으로 처치", "보호막 1겹");
                }
            }
        }

        /// <summary>무기가 부러졌다. 바로 그 타격으로 처치했으면 마지막 공격으로 처치한 것이다.</summary>
        public void WeaponBroken(Weapon weapon)
        {
            if (_lastMeleeKill == weapon && _lastMeleeKillAt >= _time)
            {
                DropOrb();
            }
        }

        /// <summary>무기를 새로 들었다.</summary>
        public void Equipped(Weapon weapon)
        {
            if (weapon == null || weapon == Weapon.BareHands)
            {
                return;
            }

            _clapReady = true;
            if (IsLow && _warmerReady && Has("G046"))
            {
                int healed = Heal(1);
                if (healed > 0)
                {
                    _warmerReady = false;
                    _game.Announce("G046", "체력이 낮을 때 무기 교체", $"체력 {healed} 회복");
                }
            }
        }

        /// <summary>G048: 등 뒤에서 온 공격이면 등 쪽 보호막이 대신 막는다.</summary>
        /// <param name="push">맞아서 밀려날 방향(공격이 나아가던 방향).</param>
        public bool TryAbsorbFromBehind(CombatVector push, CombatVector facing)
        {
            if (!HasBackShield || !IsFromBehind(push, facing))
            {
                return false;
            }

            HasBackShield = false;
            _game.Announce("G048", "등 뒤에서 다시 피격", "등 쪽 보호막이 흡수");
            return true;
        }

        /// <summary>G043 빚진 동전: 쓰러질 피해면 판당 한 번 체력 1 로 버티게 줄여 준다.</summary>
        public int LastStand(int damage)
        {
            if (damage < Body.Current || Body.IsDead || _standUsed || !Has("G043"))
            {
                return damage;
            }

            _standUsed = true;
            _isInDebt = true;
            _game.Announce("G043", "쓰러질 공격에 피격", "체력 1로 버팀 · 다음 첫 회복은 절반");
            return Body.Current - 1;
        }

        /// <summary>적의 공격으로 실제 체력을 잃었다.</summary>
        /// <param name="attackerId">모르면 -1.</param>
        public void Hurt(int attackerId, CombatVector push, CombatVector facing, int amount)
        {
            if (Body.IsDead)
            {
                return;
            }

            _stitchAmount = Math.Max(1, amount / 2);
            _still = 0f;
            bool isKnown = TryFind(attackerId, out WeaponTarget attacker);
            if (isKnown)
            {
                AnswerAttacker(attacker, push, facing);
            }

            if (IsFromBehind(push, facing) && !HasBackShield && Has("G048"))
            {
                HasBackShield = true;
                _game.Announce("G048", "등 뒤에서 피격", "등 쪽 보호막 1겹");
            }

            if (Has("032"))
            {
                Leave(WeaponZoneKind.Pool, "032", _owner, TearRadius, TearSeconds);
                _game.Announce("032", "피격", $"발밑에 눈물 웅덩이 {TearSeconds:0.#}초");
            }

            if (_isWet)
            {
                AnswerWhileWet();
            }

            if (_ladleFilled && Has("043"))
            {
                _ladleFilled = false;
                int healed = Heal(1);
                _game.Announce("043", "물을 채운 뒤 피격", $"체력 {healed} 회복");
            }

            if (IsHalfOrLess && _bandageReady && Has("G044"))
            {
                _bandageReady = false;
                if (_game.GrantShield())
                {
                    _game.Announce("G044", "체력이 절반 아래로 내려감", "보호막 1겹");
                }
            }
        }

        /// <summary>보호막이 공격을 막고 깨졌다.</summary>
        public void ShieldBroken(CombatVector push, CombatVector facing)
        {
            if (Has("036"))
            {
                CombatVector toward = push.Length > 0.01f ? push * -1f : facing;
                LaunchShards(_owner, toward, TeacupRange, Array.Empty<int>(), 0f, 25f, -25f);
                _game.Announce("036", "보호막 파괴", "공격이 온 쪽으로 조각 3발");
            }

            if (_frosted && Has("037"))
            {
                List<WeaponTarget> near = Around(_owner, FrostRadius);
                near.ForEach(target => target.Brain.Status.ApplySlow(FrostSlowSeconds));
                ShowRipple("037", _owner, FrostRadius);
                _game.Announce("037", "서리 낀 보호막 파괴", $"가까운 적 {near.Count}명 둔화 {FrostSlowSeconds:0.#}초");
            }

            _frosted = false;
        }

        /// <summary>체력을 회복시키고 실제로 찬 양을 돌려준다. 아이템이 주는 회복은 모두 이리로 온다.</summary>
        public int Heal(int amount)
        {
            int before = Body.Current;
            if (amount <= 0 || Body.IsDead || before >= Body.Max)
            {
                return 0;
            }

            if (_isInDebt)
            {
                _isInDebt = false;
                amount /= 2;
            }

            if (!Body.TryHeal(amount))
            {
                return 0;
            }

            if (Has("116"))
            {
                LeaveLure(WeaponZoneKind.Decoy, "116", _owner, BerrySeconds);
                _game.Announce("116", "회복", $"발밑에 향 미끼 {BerrySeconds:0.#}초");
            }

            _buttonReady |= IsHalfOrLess && Has("G042");
            return Body.Current - before;
        }

        /// <summary>낙하 피해가 생길 만큼 높은 곳에서 내려섰다.</summary>
        public void Landed(CombatVector position)
        {
            _landedAt = _time;
            _landedSpot = position;
            if (Has("005"))
            {
                ShowRipple("005", position, EchoRadius);
                List<WeaponTarget> shaken = Around(position, EchoRadius);
                shaken.RemoveAll(target => !IsConnected(position, target.Brain.Position));
                shaken.ForEach(target => target.Brain.Status.ApplyStagger(EchoStaggerSeconds));
                _game.Announce("005", "강한 착지", $"적 {shaken.Count}명 비틀거림 {EchoStaggerSeconds:0.#}초");
            }

            if (Has("069"))
            {
                Leave(WeaponZoneKind.Pool, "069", position, CloudRadius, CloudSeconds);
                _game.Announce("069", "강한 착지", $"착지점에 비구름 {CloudSeconds:0.#}초");
            }
        }

        /// <summary>004 종지기 귀걸이: 밀려난 적이 벽에 부딪혔다.</summary>
        public void WallHit(WeaponTarget target)
        {
            if (!target.Brain.Health.IsDead && Has("004"))
            {
                target.Brain.Status.ApplyStagger(ShortStaggerSeconds);
                ShowRipple("004", target.Brain.Position, 0.8f);
                _game.Announce("004", "밀려난 적이 벽에 부딪힘", $"비틀거림 {ShortStaggerSeconds:0.#}초");
            }
        }

        private static bool IsFromBehind(CombatVector push, CombatVector facing)
        {
            return CombatVector.Dot(push.Normalized, facing.Normalized) > SideDot;
        }

        private void ResetBody()
        {
            HasBackShield = false;
            _landedAt = float.NegativeInfinity;
            _lastMeleeKillAt = float.NegativeInfinity;
            _ladleFilled = false;
            _frosted = false;
            _stitchAmount = 0;
            _buttonReady = false;
            _standUsed = false;
            _isInDebt = false;
            _bandageReady = true;
            _warmerReady = true;
        }

        private void DropOrb()
        {
            if (Has("G094"))
            {
                Leave(WeaponZoneKind.Orb, "G094", _owner, OrbRadius, OrbSeconds);
                _game.Announce("G094", "무기의 마지막 공격으로 처치", "발밑에 회복 구슬");
            }
        }

        private void AnswerAttacker(WeaponTarget attacker, CombatVector push, CombatVector facing)
        {
            if (_buttonReady && Has("G042"))
            {
                _buttonReady = false;
                attacker.Brain.Status.ApplyRoot(ButtonRootSeconds);
                _game.Announce("G042", "회복 뒤 다시 피격", $"공격자 고정 {ButtonRootSeconds:0.#}초");
            }

            if (Has("G030"))
            {
                _chaserId = attacker.Id;
                _chaserUntil = _time + ChaserSeconds;
                _game.Announce("G030", "피격", $"공격자가 쫓아오는 동안 둔화(최대 {ChaserSeconds:0}초)");
            }

            if (CombatVector.Dot(push.Normalized, facing.Normalized) < -SideDot && Has("026"))
            {
                Push(attacker, push.Normalized * -PendulumPush);
                _game.Announce("026", "정면에서 피격", $"공격자를 밀어냄 {PendulumPush:0.#}");
            }
        }

        private void AnswerWhileWet()
        {
            if (Has("034") && TryNearest(_owner, WhiskerReach, -1, out WeaponTarget nearest))
            {
                Spark("034", _owner, nearest);
                _game.Announce("034", "젖은 채 피격", "가까운 적에게 전기 피해 1");
            }

            if (Has("038"))
            {
                LeaveLure(WeaponZoneKind.Decoy, "038", _owner, HuskSeconds);
                _game.Announce("038", "젖은 채 피격", $"허물 미끼 {HuskSeconds:0.#}초");
            }
        }

        private void SenseStillness()
        {
            _bandageReady |= !IsHalfOrLess;
            _warmerReady |= !IsLow;
            _dewReady |= _isRaining && _still >= StillBeforeDewSeconds && Has("067");
            _frosted = _game.HasShield && (_frosted || (_still >= StillBeforeFrostSeconds && Has("037")));
            if (_still >= StillBeforeLadleSeconds && !_ladleFilled && Has("043"))
            {
                _ladleFilled = Around(_owner, LadleQuietRadius).Count == 0;
            }

            if (_stitchAmount > 0 && _still >= StillBeforeStitchSeconds && Has("G041"))
            {
                int healed = Heal(_stitchAmount);
                _stitchAmount = 0;
                if (healed > 0)
                {
                    _game.Announce("G041", $"피격 뒤 {StillBeforeStitchSeconds:0}초 버팀", $"체력 {healed} 회복");
                }
            }
        }

        // G030 풀린 벨트: 미끼처럼 다른 목표를 잡거나 멀어지면 풀린다.
        private void SenseChaser()
        {
            if (_chaserId < 0)
            {
                return;
            }

            if (_time > _chaserUntil || !TryFind(_chaserId, out WeaponTarget chaser)
                || (chaser.Brain.Position - _owner).Length > ChaserReach || _game.LureFor(chaser.Brain.Position) != null)
            {
                _chaserId = -1;
                return;
            }

            chaser.Brain.Status.ApplySlow(RefreshSeconds);
        }

        // G061 단추 달린 허수아비
        private void SenseDummy()
        {
            if (_dummySpot == null)
            {
                return;
            }

            if (_time > _dummyUntil)
            {
                _dummySpot = null;
            }
            else if ((_owner - _dummySpot.Value).Length >= DummyDistance)
            {
                LeaveLure(WeaponZoneKind.Dummy, "G061", _dummySpot.Value, DummySeconds);
                _game.Announce("G061", "근접 처치 자리에서 물러남", $"허수아비 미끼 {DummySeconds:0.#}초");
                _dummySpot = null;
            }
        }
    }
}
