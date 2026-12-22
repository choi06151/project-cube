using CUBE.Combat;

namespace CUBE.Relics
{
    /// <summary>싸움터에 나와 있는 유물 효과 하나(떨어지는 별, 걷는 병정, 그림자, 터진 자리).</summary>
    public sealed class RelicEffect
    {
        internal RelicEffect(RelicEffectKind kind, CombatVector position, float life)
        {
            Kind = kind;
            Position = position;
            Life = life;
        }

        public RelicEffectKind Kind { get; }

        public CombatVector Position { get; internal set; }

        /// <summary>나아가거나 바라보는 쪽(길이 1). 없으면 0 벡터.</summary>
        public CombatVector Direction { get; internal set; }

        /// <summary>나온 뒤 지난 시간. 기다리는 동안은 음수다.</summary>
        public float Age { get; internal set; }

        /// <summary>끝나는 시각. 떨어지는 것은 땅에 닿는 시각이다.</summary>
        public float Life { get; }

        public float Radius { get; internal set; }

        /// <summary>그림 크기 배율(거인의 벨트).</summary>
        public float Scale { get; internal set; } = 1f;

        /// <summary>그림자의 본래 적 번호(<see cref="WeaponTarget.Id"/>). 아니면 -1.</summary>
        public int SourceId { get; internal set; } = -1;

        /// <summary>병정이 적에게 달라붙었는가.</summary>
        public bool Clinging { get; internal set; }

        internal int Damage { get; set; }

        internal float Cooldown { get; set; }

        internal bool Done { get; set; }
    }
}
