namespace CUBE.CombatView
{
    /// <summary>플레이어에게 걸린 효과의 성격. 칸 테두리 색이 갈린다.</summary>
    public enum PlayerStatusKind
    {
        /// <summary>도움이 되는 효과(보호막 등).</summary>
        Buff,

        /// <summary>해로운 효과(화상·둔화 등).</summary>
        Debuff,
    }
}
