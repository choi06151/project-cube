using System;

namespace CUBE.Combat
{
    /// <summary>정해진 거리를 정해진 시간에 나눠 미는 값. 처음이 빠르고 끝에서 0 이 된다.</summary>
    public struct EasedPush
    {
        private readonly CombatVector _total;
        private readonly float _seconds;
        private float _elapsed;

        public EasedPush(CombatVector total, float seconds)
        {
            _total = total;
            _seconds = Math.Max(0.0001f, seconds);
            _elapsed = 0f;
        }

        public bool Done => _elapsed >= _seconds;

        /// <summary>시간을 진행하고 이번에 움직일 만큼을 돌려준다. 모두 더하면 전체 거리다.</summary>
        public CombatVector Step(float deltaTime)
        {
            float before = Eased(_elapsed);
            _elapsed = Math.Min(_seconds, _elapsed + Math.Max(0f, deltaTime));
            return _total * (Eased(_elapsed) - before);
        }

        private float Eased(float elapsed)
        {
            float left = 1f - (elapsed / _seconds);
            return 1f - (left * left);
        }
    }
}
