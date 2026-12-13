namespace CUBE.Combat
{
    /// <summary>한 조우에 속한 적 하나의 자리.</summary>
    public readonly struct EnemyPackMember
    {
        public EnemyPackMember(int index, EnemyRole role, int group, CombatVector offset)
        {
            Index = index;
            Role = role;
            Group = group;
            Offset = offset;
        }

        /// <summary>조우 안에서의 순번. 처치 기록의 id 로 쓰므로 같은 시드·슬롯이면 바뀌지 않는다.</summary>
        public int Index { get; }

        public EnemyRole Role { get; }

        /// <summary>같은 번호끼리 한 자리에 모여 나온다. 0 은 순찰 무리, 1 은 따로 다니는 중장.</summary>
        public int Group { get; }

        /// <summary>무리 중심에서의 자리(m).</summary>
        public CombatVector Offset { get; }
    }
}
