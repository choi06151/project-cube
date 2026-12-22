using System.Collections.Generic;
using CUBE.Combat;

namespace CUBE.Resonance
{
    /// <summary>싸움터에 나와 있는 공명 효과 하나.</summary>
    public sealed class ResonanceEffect
    {
        internal ResonanceEffect(ResonanceEffectKind kind, CombatVector position, float life)
        {
            Kind = kind;
            Position = position;
            Start = position;
            Life = life;
        }

        public ResonanceEffectKind Kind { get; }

        public CombatVector Position { get; internal set; }

        /// <summary>나아가거나 바라보는 쪽(길이 1). 없으면 0 벡터.</summary>
        public CombatVector Direction { get; internal set; }

        /// <summary>나온 뒤 지난 시간. 기다리는 동안은 음수다.</summary>
        public float Age { get; internal set; }

        /// <summary>끝나는 시각. 공명이 이어지는 동안 남는 것은 무한대다.</summary>
        public float Life { get; }

        /// <summary>판정 반경(월드). 물파동은 지금까지 퍼진 만큼이다.</summary>
        public float Radius { get; internal set; }

        internal CombatVector Start { get; }

        internal WeaponTarget Target { get; set; }

        internal HashSet<int> Struck { get; set; }

        internal int Index { get; set; }

        internal int Damage { get; set; }

        internal float Cooldown { get; set; }

        internal bool Done { get; set; }
    }
}
