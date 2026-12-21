using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 좌클릭 한 번에 한 단계씩 나가는 콤보. 휘두르는 중에 누른 것은 하나만 예약하고,
    /// 휘두름이 끝난 뒤 정해진 시간 안에 다시 누르면 다음 단계, 지나면 첫 단계부터다.
    /// </summary>
    public sealed class ComboChain
    {
        private readonly int _steps;
        private readonly float _windowSeconds;
        private int _next;
        private float _left;
        private bool _pressed;

        public ComboChain(int steps, float windowSeconds)
        {
            _steps = Math.Max(1, steps);
            _windowSeconds = Math.Max(0f, windowSeconds);
        }

        /// <summary>공격 버튼을 한 번 눌렀다.</summary>
        public void Press() => _pressed = true;

        /// <summary>대시로 휘두름을 끊었다. 예약한 누름만 버리고, 콤보를 잇는 시간을 다시 준다.</summary>
        public void Interrupt()
        {
            _pressed = false;
            if (_left > 0f)
            {
                _left = _windowSeconds;
            }
        }

        /// <summary>예약과 단계를 버린다(특수기·무기 내려놓기·사망 등).</summary>
        public void Reset()
        {
            _pressed = false;
            _next = 0;
            _left = 0f;
        }

        /// <summary>한 프레임 진행한다.</summary>
        /// <param name="swinging">지금 휘두르는 중인가.</param>
        /// <returns>새로 시작할 단계(0부터). 없으면 -1.</returns>
        public int Tick(bool swinging, float deltaTime)
        {
            if (swinging)
            {
                _left = _windowSeconds;
                return -1;
            }

            if (_pressed)
            {
                int stage = _next;
                _pressed = false;
                _next = (stage + 1) % _steps;
                _left = _windowSeconds;
                return stage;
            }

            _left -= deltaTime;
            if (_left <= 0f)
            {
                _next = 0;
            }

            return -1;
        }
    }
}
