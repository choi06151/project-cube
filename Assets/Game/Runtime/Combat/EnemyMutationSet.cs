namespace CUBE.Combat
{
    /// <summary>적 하나가 가진 변이. 없거나, 하나이거나, 서로 다른 둘이다.</summary>
    public readonly struct EnemyMutationSet
    {
        public EnemyMutationSet(EnemyMutation first, EnemyMutation second = EnemyMutation.None)
        {
            First = first;
            Second = second;
        }

        public EnemyMutation First { get; }

        public EnemyMutation Second { get; }

        public bool Any => First != EnemyMutation.None;

        public int Count => First == EnemyMutation.None ? 0 : Second == EnemyMutation.None ? 1 : 2;

        public bool Has(EnemyMutation mutation)
        {
            return mutation != EnemyMutation.None && (First == mutation || Second == mutation);
        }

        /// <summary>변이 이름을 앞에 붙인 표시 이름. 예: "거대 풍차 골렘".</summary>
        public string Label(string name)
        {
            switch (Count)
            {
                case 1:
                    return $"{EnemyMutations.Prefix(First)} {name}";
                case 2:
                    return $"{EnemyMutations.Prefix(First)} {EnemyMutations.Prefix(Second)} {name}";
                default:
                    return name;
            }
        }
    }
}
