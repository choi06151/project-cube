using System;

namespace CUBE.World
{
    /// <summary>
    /// 초당 화상 수치를 정수 하트 피해로 환산한다. 용암 홈에 1초 닿으면 1하트(<see cref="GroundEffects.LavaBurnPerSecond"/> 기준).
    /// 떨어지면 남은 몫은 버린다. PROVISIONAL(확정 아님).
    /// </summary>
    public sealed class BurnAccumulator
    {
        private float _progress;

        /// <summary>이번 프레임에 새로 깎일 하트 수.</summary>
        public int Tick(float burnPerSecond, float deltaTime)
        {
            if (burnPerSecond <= 0f)
            {
                _progress = 0f;
                return 0;
            }

            _progress += burnPerSecond * deltaTime / GroundEffects.LavaBurnPerSecond;
            int hearts = (int)Math.Floor(_progress + 1e-4f);
            _progress -= hearts;
            return hearts;
        }

        /// <summary>남은 몫을 비운다(용암을 벗어났거나 굳은 경우).</summary>
        public void Reset()
        {
            _progress = 0f;
        }
    }
}
