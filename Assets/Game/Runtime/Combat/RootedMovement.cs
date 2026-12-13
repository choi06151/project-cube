namespace CUBE.Combat
{
    /// <summary>뿌리 박힌 적의 이동: 어디로도 가지 않는다.</summary>
    public sealed class RootedMovement : IEnemyMovement
    {
        public bool Grounded => true;

        public float Height => 0f;

        public CombatVector Step(CombatVector from, CombatVector goal, float speed, float deltaTime) => default;

        public void Reset()
        {
        }
    }
}
