using System;

namespace CUBE.World
{
    /// <summary>
    /// 한 개체(소형 적)의 은신 상태. 키 큰 풀 안(<see cref="GroundEffect.ConcealsSmallEnemies"/>)에서만 숨고,
    /// 공격하면 <see cref="ExposedSeconds"/> 동안 드러난다. 바람 폭풍은 <see cref="GroundEffects.Evaluate"/> 가 이미 노출로 판정한다.
    /// PROVISIONAL(확정 아님): 노출 시간.
    /// </summary>
    public sealed class ConcealmentTracker
    {
        /// <summary>공격 뒤 드러나 있는 시간(초).</summary>
        public const float ExposedSeconds = 2f;

        private float _exposedRemaining;

        /// <summary>공격했다: 한동안 드러난다.</summary>
        public void NotifyAttack()
        {
            _exposedRemaining = ExposedSeconds;
        }

        /// <summary>시간을 보낸다.</summary>
        public void Tick(float deltaTime)
        {
            _exposedRemaining = Math.Max(0f, _exposedRemaining - deltaTime);
        }

        /// <summary>지금 숨어 있는가.</summary>
        public bool IsHidden(GroundEffect effect)
        {
            return effect.ConcealsSmallEnemies && _exposedRemaining <= 0f;
        }
    }
}
