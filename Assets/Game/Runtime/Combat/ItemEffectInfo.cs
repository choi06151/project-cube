namespace CUBE.Combat
{
    /// <summary>누적 아이템 하나의 효과 상태와 발동 조건 설명.</summary>
    public readonly struct ItemEffectInfo
    {
        public ItemEffectInfo(ItemEffectStatus status, string condition, string note = "")
        {
            Status = status;
            Condition = condition;
            Note = note;
        }

        public ItemEffectStatus Status { get; }

        /// <summary>무엇을 하면 발동하는가. 구현되지 않았으면 빈 문자열.</summary>
        public string Condition { get; }

        /// <summary>도감과 다른 점이나 연결되지 않은 이유.</summary>
        public string Note { get; }
    }
}
