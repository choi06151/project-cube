namespace CUBE.Combat
{
    /// <summary>주무기 하나의 근접 판정 수치.</summary>
    public sealed class Weapon
    {
        // PROVISIONAL(확정 아님): 판정 수치는 시험값이다.
        public static readonly Weapon BareHands = new("Bare hands", 1.3f, 70f, 1);
        public static readonly Weapon Branch = new("Branch", 1.8f, 80f, 1);

        public Weapon(string name, float range, float halfAngleDegrees, int damage)
        {
            Name = name;
            Range = range;
            HalfAngleDegrees = halfAngleDegrees;
            Damage = damage;
        }

        public string Name { get; }

        public float Range { get; }

        public float HalfAngleDegrees { get; }

        public int Damage { get; }
    }
}
