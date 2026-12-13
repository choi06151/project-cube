using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 무기 한 종류의 진화·각성 기록(한 판 동안 유지). 도달한 단계는 내려가지 않는다.
    /// 행동·운·희생 기록은 진화한 뒤부터만 쌓인다(<see cref="WeaponAwakening.Record"/>).
    /// </summary>
    public sealed class WeaponProgress
    {
        private readonly Dictionary<WeaponDeed, int> _deeds = new();

        /// <summary>도달한 단계.</summary>
        public WeaponStage Stage { get; internal set; }

        /// <summary>운 재료 성공 수(연속형은 지금 이어진 연속 수).</summary>
        public int LuckSuccesses { get; internal set; }

        /// <summary>대가를 치르고 각성했는가.</summary>
        public bool Paid { get; internal set; }

        /// <summary>행동 횟수.</summary>
        public int CountOf(WeaponDeed deed) => _deeds.TryGetValue(deed, out int n) ? n : 0;

        internal void Add(WeaponDeed deed, int count)
        {
            _deeds[deed] = CountOf(deed) + count;
        }
    }
}
