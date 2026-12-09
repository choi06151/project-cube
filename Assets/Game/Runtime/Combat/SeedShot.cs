namespace CUBE.Combat
{
    /// <summary>제자리에서 고정 방향으로 씨앗 하나를 뱉는다. 몸에는 타격 판정이 없다.</summary>
    public sealed class SeedShot : IProjectileAttack
    {
        // PROVISIONAL(확정 아님): 거리·속도·크기·뱉는 시간은 시험값이다.
        public SeedShot(float triggerRange = 4.5f, float speed = 7f, float range = 6.5f, float radius = 0.2f, float duration = 0.25f)
        {
            TriggerRange = triggerRange;
            Speed = speed;
            Range = range;
            Radius = radius;
            Duration = duration;
        }

        public float Speed { get; }

        public float Radius { get; }

        public float TriggerRange { get; }

        public float Duration { get; }

        public float Range { get; }

        public CombatVector OffsetAt(CombatVector direction, float time) => default;

        public float HeightAt(float time) => 0f;

        public bool Touches(CombatVector sweepFrom, CombatVector sweepTo, CombatVector direction, CombatVector target, float targetRadius) => false;

        public Projectile Launch(CombatVector origin, CombatVector direction) => new(origin, direction, Speed, Range, Radius);
    }
}
