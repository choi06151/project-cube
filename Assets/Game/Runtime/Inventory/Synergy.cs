using System.Collections.Generic;

namespace CUBE.Inventory
{
    /// <summary>
    /// 지금 조합에서 성립한 시너지 하나: <see cref="Sources"/> 가 <see cref="Term"/> 효과를 일으키고,
    /// <see cref="Reactors"/> 가 그 효과에 반응해 <see cref="Results"/> 를 낸다.
    /// </summary>
    public sealed class Synergy
    {
        public Synergy(string term, IReadOnlyList<string> sources, IReadOnlyList<string> reactors, IReadOnlyList<string> results)
        {
            Term = term;
            Sources = sources;
            Reactors = reactors;
            Results = results;
        }

        /// <summary>이어 주는 효과 용어(예: "젖음").</summary>
        public string Term { get; }

        /// <summary>그 효과를 일으키는 장비 id(주무기 id 또는 누적 아이템 id), 얻은 순서.</summary>
        public IReadOnlyList<string> Sources { get; }

        /// <summary>그 효과에 반응하는 누적 아이템 id, 얻은 순서.</summary>
        public IReadOnlyList<string> Reactors { get; }

        /// <summary>반응한 아이템이 내는 결과 효과(중복 없이).</summary>
        public IReadOnlyList<string> Results { get; }
    }
}
