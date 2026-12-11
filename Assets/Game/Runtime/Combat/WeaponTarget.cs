namespace CUBE.Combat
{
    /// <summary>주무기 고유 공격이 겨누는 적 하나.</summary>
    public readonly struct WeaponTarget
    {
        public WeaponTarget(int id, EnemyBrain brain, float radius)
        {
            Id = id;
            Brain = brain;
            Radius = radius;
        }

        public int Id { get; }

        public EnemyBrain Brain { get; }

        public float Radius { get; }
    }
}
