namespace CUBE.CombatView
{
    /// <summary>플레이어 상태 칸 하나가 보여 줄 내용. 아이콘은 <see cref="Term"/> 으로 <see cref="HudGlyphs"/> 에서 찾는다.</summary>
    public readonly struct PlayerStatusEntry
    {
        public PlayerStatusEntry(string term, PlayerStatusKind kind, string description, int count = 1)
        {
            Term = term;
            Kind = kind;
            Description = description;
            Count = count;
        }

        /// <summary>효과 용어(예: "화상"). 칸 아이콘과 툴팁 제목이 된다.</summary>
        public string Term { get; }

        public PlayerStatusKind Kind { get; }

        /// <summary>마우스를 올렸을 때 보이는 설명.</summary>
        public string Description { get; }

        /// <summary>겹 수. 2 이상이면 칸 모서리에 숫자를 적는다.</summary>
        public int Count { get; }
    }
}
