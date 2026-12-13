using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 좌클릭 차징(디렉터 결정 2026-12-13). 모으는 무기는 누르는 동안 힘을 모으고 뗄 때 쏜다.
    /// 나머지 무기는 누르는 순간 공격한다. 엔진 입력은 보지 않고 눌림·유지 여부만 받는다.
    /// </summary>
    public sealed class AttackCharge
    {
        /// <summary>끝까지 모으는 데 걸리는 시간. PROVISIONAL(확정 아님).</summary>
        public const float FullSeconds = 0.8f;

        private float _held;

        /// <summary>지금 힘을 모으는 중인가.</summary>
        public bool IsCharging { get; private set; }

        /// <summary>모으는 중인 정도(0~1).</summary>
        public float Progress => IsCharging ? Math.Min(1f, _held / FullSeconds) : 0f;

        /// <summary>마지막으로 뗐을 때 모인 정도(0~1).</summary>
        public float ReleasedLevel { get; private set; }

        /// <summary>한 프레임을 진행한다. 이번 프레임에 공격이 나가면 true.</summary>
        /// <param name="chargeable">지금 든 무기가 모으는 무기인가.</param>
        /// <param name="pressed">이번 프레임에 눌렸는가.</param>
        /// <param name="held">지금 누르고 있는가.</param>
        public bool Update(bool chargeable, bool pressed, bool held, float deltaTime)
        {
            if (!chargeable)
            {
                Cancel();
                ReleasedLevel = 0f;
                return pressed;
            }

            if (!IsCharging)
            {
                if (pressed && held)
                {
                    IsCharging = true;
                    _held = 0f;
                }

                return false;
            }

            if (held)
            {
                _held += deltaTime;
                return false;
            }

            ReleasedLevel = Math.Min(1f, _held / FullSeconds);
            Cancel();
            return true;
        }

        /// <summary>모으던 힘을 버린다(무기를 바꾸거나 막혔을 때).</summary>
        public void Cancel()
        {
            IsCharging = false;
            _held = 0f;
        }
    }
}
