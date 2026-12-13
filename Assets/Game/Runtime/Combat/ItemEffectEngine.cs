using System;
using CUBE.Inventory;
using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>근접 적중 시 누적 아이템이 부여하는 추가 효과.</summary>
    public readonly struct MeleeItemBonus
    {
        public MeleeItemBonus(float extraKnockback, float rootSeconds, int healAmount, int extraDamage)
        {
            ExtraKnockback = extraKnockback;
            RootSeconds = rootSeconds;
            HealAmount = healAmount;
            ExtraDamage = extraDamage;
        }

        public float ExtraKnockback { get; }

        public float RootSeconds { get; }

        public int HealAmount { get; }

        public int ExtraDamage { get; }
    }

    /// <summary>플레이어 피격 직전 누적 아이템이 적용한 보호막·반격 판정 결과.</summary>
    public readonly struct DamageMitigationResult
    {
        public DamageMitigationResult(int finalDamage, bool absorbedByShield, bool spawnRetaliationShard, CombatVector retaliationDirection)
        {
            FinalDamage = finalDamage;
            AbsorbedByShield = absorbedByShield;
            SpawnRetaliationShard = spawnRetaliationShard;
            RetaliationDirection = retaliationDirection;
        }

        public int FinalDamage { get; }

        public bool AbsorbedByShield { get; }

        public bool SpawnRetaliationShard { get; }

        public CombatVector RetaliationDirection { get; }
    }

    /// <summary>
    /// 누적 아이템(CollectedItems)의 전투·이동·착지·날씨 연계 효과를 순수 로직으로 계산한다.
    /// 프로토타입 대표 10종(001, 002, 003, 021, 025, 035, 040, 106, G001, G031)과 바람개비 방패(076)를 실제 발동시킨다.
    /// </summary>
    public sealed class ItemEffectEngine
    {
        // PROVISIONAL(확정 아님): 대표 10종 발동 수치.
        private const float SilkShieldWalkSeconds = 6.0f;
        private const float WindShieldStandSeconds = 2.0f;
        private const float PedometerMaxSeconds = 5.0f;
        private const float PedometerMaxSpeedBonus = 0.25f;
        private const float CounterHealWindowSeconds = 3.5f;
        private const float GoatBoneKnockback = 1.4f;
        private const float LockedJawRootSeconds = 2.0f;

        private readonly CollectedItems _items;
        private float _unharmedWalkSeconds;
        private float _windStandSeconds;
        private float _pedometerSeconds;
        private int _lastAttackerId = -1;
        private float _counterHealRemaining;

        public ItemEffectEngine(CollectedItems items)
        {
            _items = items ?? throw new ArgumentNullException(nameof(items));
        }

        /// <summary>현재 보유 중인 보호막 겹 수(최대 1겹).</summary>
        public int ShieldLayers { get; private set; }

        /// <summary>모은 아이템들의 스탯 한 줄 합계(누적 아이템 개편안 1절).</summary>
        public ItemStatBonus StatLines => ItemStatLine.Sum(_items);

        /// <summary>누적 아이템과 실시간 이동 보너스가 반영된 현재 기본 스탯 4종.</summary>
        public PlayerStats CurrentStats
        {
            get
            {
                float speedBonus = _items.Contains("G031")
                    ? Math.Min(1f, _pedometerSeconds / PedometerMaxSeconds) * PedometerMaxSpeedBonus
                    : 0f;
                int bonusDamage = _items.Contains("G098") ? 1 : 0;
                float bonusAtkSpeed = _items.Contains("G019") ? 0.15f : 0f;

                // 스탯 한 줄 중 공격력·최대 체력은 정수 스탯이라 아직 적용하지 않는다(디렉터 결정 대기, StatLines 로만 노출).
                ItemStatBonus lines = StatLines;
                return new PlayerStats(
                    PlayerStats.DefaultMaxHealth,
                    PlayerStats.DefaultMoveSpeed + speedBonus + lines.MoveSpeed,
                    PlayerStats.DefaultAttackPower + bonusDamage,
                    PlayerStats.DefaultAttackSpeed + bonusAtkSpeed + lines.AttackSpeed);
            }
        }

        /// <summary>매 프레임 이동·날씨 상태를 갱신한다(035 황금 누에, 076 바람개비 방패, G031 장거리 만보기, 040 반격 창).</summary>
        public void TickMovement(float deltaTime, bool isMoving, bool isWindStorm)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            if (_counterHealRemaining > 0f)
            {
                _counterHealRemaining = Math.Max(0f, _counterHealRemaining - deltaTime);
                if (_counterHealRemaining <= 0f)
                {
                    _lastAttackerId = -1;
                }
            }

            if (isMoving)
            {
                _windStandSeconds = 0f;
                if (_items.Contains("035") && ShieldLayers < 1)
                {
                    _unharmedWalkSeconds += deltaTime;
                    if (_unharmedWalkSeconds >= SilkShieldWalkSeconds)
                    {
                        ShieldLayers = 1;
                        _unharmedWalkSeconds = 0f;
                    }
                }

                if (_items.Contains("G031"))
                {
                    _pedometerSeconds = Math.Min(PedometerMaxSeconds, _pedometerSeconds + deltaTime);
                }
            }
            else
            {
                _pedometerSeconds = 0f;
                if (isWindStorm && _items.Contains("076") && ShieldLayers < 1)
                {
                    _windStandSeconds += deltaTime;
                    if (_windStandSeconds >= WindShieldStandSeconds)
                    {
                        ShieldLayers = 1;
                        _windStandSeconds = 0f;
                    }
                }
            }
        }

        /// <summary>보호막이 없으면 한 겹 준다. 실제로 생겼으면 true.</summary>
        public bool GrantShield()
        {
            if (ShieldLayers > 0)
            {
                return false;
            }

            ShieldLayers = 1;
            return true;
        }

        /// <summary>001 고무 심장: 투척물 추가 도탄 횟수.</summary>
        public int ExtraThrowBounces()
        {
            return _items.Contains("001") ? 1 : 0;
        }

        /// <summary>G001 관통 영수증: 투척물 추가 관통 횟수.</summary>
        public int ExtraThrowPierces()
        {
            return _items.Contains("G001") ? 1 : 0;
        }

        /// <summary>002 깨진 어금니: 투척 충돌 시 방사되는 파편 개수.</summary>
        public int ThrowImpactShardCount()
        {
            return _items.Contains("002") ? 3 : 0;
        }

        /// <summary>020 종이 풍차: 바람 폭풍에서 투척물이 바람을 타고 휘는가.</summary>
        public bool UsesWindCurve()
        {
            return _items.Contains("020");
        }

        /// <summary>106 건초 베개: 강한 착지 시 낙하 피해 경감.</summary>
        public int AdjustFallDamage(int rawFallDamage)
        {
            if (rawFallDamage <= 0)
            {
                return 0;
            }

            return _items.Contains("106") ? Math.Max(0, rawFallDamage - 1) : rawFallDamage;
        }

        /// <summary>근접 공격이 적을 맞혔을 때(003 산양의 마디뼈, 025 잠긴 턱관절, 040 바느질 게).</summary>
        public MeleeItemBonus EvaluateMeleeHit(bool targetWasStaggered, int attackerId)
        {
            float knockback = _items.Contains("003") ? GoatBoneKnockback : 0f;
            float root = targetWasStaggered && _items.Contains("025") ? LockedJawRootSeconds : 0f;
            int heal = 0;
            if (_items.Contains("040") && _counterHealRemaining > 0f && attackerId >= 0 && attackerId == _lastAttackerId)
            {
                heal = 1;
                _counterHealRemaining = 0f;
                _lastAttackerId = -1;
            }

            return new MeleeItemBonus(knockback, root, heal, CurrentStats.AttackPower);
        }

        /// <summary>플레이어가 적 공격에 맞기 직전(보호막 흡수, 021 화살고슴 밤송이 반격 파편, 040 반격 창 기록).</summary>
        public DamageMitigationResult BeforePlayerDamaged(int incomingDamage, int attackerId, CombatVector directionToAttacker)
        {
            if (incomingDamage <= 0)
            {
                return new DamageMitigationResult(0, false, false, default);
            }

            _unharmedWalkSeconds = 0f;
            _pedometerSeconds = 0f;
            if (ShieldLayers > 0)
            {
                ShieldLayers--;
                return new DamageMitigationResult(0, true, false, default);
            }

            if (_items.Contains("040") && attackerId >= 0)
            {
                _lastAttackerId = attackerId;
                _counterHealRemaining = CounterHealWindowSeconds;
            }

            bool shard = _items.Contains("021");
            return new DamageMitigationResult(incomingDamage, false, shard, directionToAttacker.Normalized);
        }

        public void ResetRun()
        {
            ShieldLayers = 0;
            _unharmedWalkSeconds = 0f;
            _windStandSeconds = 0f;
            _pedometerSeconds = 0f;
            _lastAttackerId = -1;
            _counterHealRemaining = 0f;
        }
    }
}
