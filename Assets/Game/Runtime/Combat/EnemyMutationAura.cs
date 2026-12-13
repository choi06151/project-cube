namespace CUBE.Combat
{
    /// <summary>
    /// 변이 적 하나가 살아 있는 동안 지니는 시계: 치유의 회복 간격, 그림자의 이동 간격, 죽음을 한 번만 처리했는지.
    /// 실제로 누구를 회복시키고 어디로 옮길지는 부르는 쪽이 <see cref="EnemyMutations"/> 로 정한다.
    /// </summary>
    public sealed class EnemyMutationAura
    {
        private readonly bool _heals;
        private readonly bool _blinks;
        private float _healClock;
        private float _blinkClock;
        private bool _deathTaken;

        public EnemyMutationAura(EnemyMutationSet set)
        {
            _heals = set.Has(EnemyMutation.Healing);
            _blinks = set.Has(EnemyMutation.Shadow);
            Splits = set.Has(EnemyMutation.Splitting);
        }

        /// <summary>죽을 때 작은 개체로 갈라지는가.</summary>
        public bool Splits { get; }

        /// <summary>죽을 때 회복을 남기는가.</summary>
        public bool Heals => _heals;

        /// <summary>이번에 주변을 회복시킬 차례면 true.</summary>
        public bool TickHeal(float deltaTime)
        {
            if (!_heals)
            {
                return false;
            }

            _healClock += deltaTime;
            if (_healClock < EnemyMutations.HealIntervalSeconds)
            {
                return false;
            }

            _healClock -= EnemyMutations.HealIntervalSeconds;
            return true;
        }

        /// <summary>이번에 대상의 등 뒤로 옮길 차례면 true. 다가가는 동안에만 시간이 흐른다(예고·공격 중에는 자리를 바꾸지 않는다).</summary>
        public bool TickBlink(float deltaTime, EnemyPhase phase)
        {
            if (!_blinks || phase != EnemyPhase.Approach)
            {
                return false;
            }

            _blinkClock += deltaTime;
            if (_blinkClock < EnemyMutations.BlinkIntervalSeconds)
            {
                return false;
            }

            _blinkClock = 0f;
            return true;
        }

        /// <summary>죽음을 처음 알렸을 때만 true. 죽을 때 효과를 한 번만 내기 위한 것이다.</summary>
        public bool TakeDeath()
        {
            if (_deathTaken)
            {
                return false;
            }

            _deathTaken = true;
            return true;
        }
    }
}
