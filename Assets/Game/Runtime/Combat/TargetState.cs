namespace CUBE.Combat
{
    /// <summary>때리기 직전 적의 상태. 무기 효과가 상태를 바꾼 뒤에도 "젖은 적을 쳤다" 같은 조건을 볼 수 있게 남겨 둔다.</summary>
    public readonly struct TargetState
    {
        public TargetState(EnemyBrain brain)
        {
            IsStaggered = brain.Status.IsStaggered;
            IsRooted = brain.Status.IsRooted;
            IsWet = brain.Status.IsWet;
            JustWhiffed = brain.JustWhiffed;
        }

        public bool IsStaggered { get; }

        public bool IsRooted { get; }

        public bool IsWet { get; }

        public bool JustWhiffed { get; }
    }
}
