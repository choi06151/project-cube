using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>주무기 하나의 공격·소모·효과 수치(docs/design/주무기-도감-개편.md).</summary>
    public sealed class Weapon
    {
        // PROVISIONAL(확정 아님): 판정 수치는 시험값이다.
        public static readonly Weapon BareHands = new(
            id: "W000",
            name: "Bare hands",
            displayName: "맨손",
            biomeId: "common",
            attackKind: WeaponAttackKind.Melee,
            consumeKind: WeaponConsumeKind.None,
            effectKind: WeaponEffectKind.None,
            range: 1.3f,
            halfAngleDegrees: 70f,
            damage: 1,
            maxDurability: 0);

        public static readonly Weapon Branch = new(
            id: "W002",
            name: "Branch",
            displayName: "나뭇가지",
            biomeId: "common",
            attackKind: WeaponAttackKind.Melee,
            consumeKind: WeaponConsumeKind.HitWear,
            effectKind: WeaponEffectKind.None,
            range: 1.8f,
            halfAngleDegrees: 80f,
            damage: 1,
            maxDurability: 8);

        /// <summary>기존 테스트와 호환되는 근접 무기 생성자.</summary>
        public Weapon(string name, float range, float halfAngleDegrees, int damage, int maxDurability = 0)
            : this(
                id: name == "Branch" ? "W002" : "W000",
                name: name,
                displayName: name,
                biomeId: "common",
                attackKind: WeaponAttackKind.Melee,
                consumeKind: maxDurability > 0 ? WeaponConsumeKind.HitWear : WeaponConsumeKind.None,
                effectKind: WeaponEffectKind.None,
                range: range,
                halfAngleDegrees: halfAngleDegrees,
                damage: damage,
                maxDurability: maxDurability)
        {
        }

        public Weapon(
            string id,
            string name,
            string displayName,
            string biomeId,
            WeaponAttackKind attackKind,
            WeaponConsumeKind consumeKind,
            WeaponEffectKind effectKind,
            float range,
            float halfAngleDegrees,
            int damage,
            int maxDurability = 0,
            float throwSpeed = 10f,
            float effectStrength = 0f,
            float effectRadius = 0f,
            int innateBounces = 0)
        {
            Id = id;
            Name = name;
            DisplayName = displayName;
            BiomeId = biomeId;
            AttackKind = attackKind;
            ConsumeKind = consumeKind;
            EffectKind = effectKind;
            Range = range;
            HalfAngleDegrees = halfAngleDegrees;
            Damage = damage;
            MaxDurability = maxDurability;
            ThrowSpeed = throwSpeed;
            EffectStrength = effectStrength;
            EffectRadius = effectRadius;
            InnateBounces = innateBounces;
        }

        public string Id { get; }

        public string Name { get; }

        public string DisplayName { get; }

        public string BiomeId { get; }

        public WeaponAttackKind AttackKind { get; }

        public WeaponConsumeKind ConsumeKind { get; }

        public WeaponEffectKind EffectKind { get; }

        public float Range { get; }

        public float HalfAngleDegrees { get; }

        public int Damage { get; }

        /// <summary>맞힐 수 있는 휘두름 수. 0 이면 닳지 않는다.</summary>
        public int MaxDurability { get; }

        public float ThrowSpeed { get; }

        /// <summary>밀려남 거리, 둔화·비틀거림 시간, 끌림 거리 등 고유 효과 크기.</summary>
        public float EffectStrength { get; }

        /// <summary>젖음 스플래시 반경 등 광역 효과 반경.</summary>
        public float EffectRadius { get; }

        /// <summary>무기 자체의 기본 도탄 횟수(예: 깨진 접시·튕김 솔방울 = 1).</summary>
        public int InnateBounces { get; }

        /// <summary>도감 계열(진화 조건에 쓴다).</summary>
        public ItemFamily Family => WeaponEvolution.FamilyOf(Id);
    }
}
