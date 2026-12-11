using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 때리고 맞는 순간의 화면 반응: 아주 짧은 멈춤과 한 방향 흔들림.
    /// 전투 시간을 얼마나 흘려보낼지와 흔들림 크기만 계산한다. 피해·판정은 바꾸지 않는다.
    /// </summary>
    public sealed class HitFeel
    {
        // PROVISIONAL(확정 아님): 순서는 HitFeelKind 와 같다(Scratch, Shot, Melee, Kill, Hurt, Death).
        private static readonly float[] Stops = { 0f, 0.025f, 0.045f, 0.075f, 0.08f, 0.16f };

        // 화면 반높이에 대한 비율. 0.01 이 1080p 에서 약 5픽셀이다.
        private static readonly float[] Shakes = { 0.006f, 0.004f, 0.006f, 0.011f, 0.018f, 0.028f };
        private static readonly float[] ShakeLengths = { 0.14f, 0.1f, 0.12f, 0.18f, 0.24f, 0.4f };

        // 멈춤이 끝난 뒤 이 시간 안에는 더 무거운 순간만 다시 멈춘다. 여러 대상을 잇달아 맞혀도 화면이 끈적이지 않는다.
        private const float RestSeconds = 0.1f;
        private const float ShakeCyclesPerSecond = 15f;

        private float _stopRemaining;
        private float _stopSeconds;
        private float _restRemaining;
        private float _shakeSize;
        private float _shakeSeconds;
        private float _shakeTime;

        /// <summary>지금 흔들린 거리(화면 반높이에 대한 비율, 부호 있음).</summary>
        public float Shake
        {
            get
            {
                // 첫 프레임부터 튀어 나가도록 코사인으로 시작한다.
                return Envelope * (float)Math.Cos(2.0 * Math.PI * ShakeCyclesPerSecond * _shakeTime);
            }
        }

        /// <summary>흔들리는 방향(지면 평면, 길이 1).</summary>
        public CombatVector ShakeDirection { get; private set; } = new(1f, 0f);

        private float Envelope
        {
            get
            {
                if (_shakeTime >= _shakeSeconds)
                {
                    return 0f;
                }

                float left = 1f - (_shakeTime / _shakeSeconds);
                return _shakeSize * left * left;
            }
        }

        /// <summary><paramref name="kind"/> 가 멈추는 시간(초).</summary>
        public static float StopSeconds(HitFeelKind kind) => Stops[(int)kind];

        /// <summary>방금 일어난 일을 알린다. 겹치면 더하지 않고 더 무거운 쪽만 남긴다.</summary>
        /// <param name="direction">힘이 나간 방향. 모르면 0 벡터.</param>
        public void Trigger(HitFeelKind kind, CombatVector direction)
        {
            float stop = Stops[(int)kind];
            if (_stopRemaining > 0f || _restRemaining > 0f)
            {
                if (stop > _stopSeconds)
                {
                    _stopRemaining += _stopRemaining > 0f ? stop - _stopSeconds : stop;
                    _stopSeconds = stop;
                }
            }
            else if (stop > 0f)
            {
                _stopRemaining = stop;
                _stopSeconds = stop;
            }

            if (Shakes[(int)kind] < Envelope)
            {
                return;
            }

            _shakeSize = Shakes[(int)kind];
            _shakeSeconds = ShakeLengths[(int)kind];
            _shakeTime = 0f;
            if (direction.Length > 0f)
            {
                ShakeDirection = direction.Normalized;
            }
        }

        /// <summary>실제 시간을 진행하고 전투에 흘려보낼 시간을 돌려준다. 멈춰 있으면 0 이다. 흔들림은 멈춘 동안에도 진행한다.</summary>
        public float Advance(float deltaTime)
        {
            deltaTime = Math.Max(0f, deltaTime);
            _shakeTime = Math.Min(_shakeSeconds, _shakeTime + deltaTime);

            float stopped = Math.Min(_stopRemaining, deltaTime);
            if (stopped > 0f)
            {
                _stopRemaining -= stopped;
                _restRemaining = _stopRemaining > 0f ? 0f : RestSeconds;
            }

            float played = deltaTime - stopped;
            _restRemaining = Math.Max(0f, _restRemaining - played);
            return played;
        }

        /// <summary>멈춤과 흔들림을 바로 끝낸다(새 판, 자리 이동).</summary>
        public void Clear()
        {
            _stopRemaining = 0f;
            _restRemaining = 0f;
            _shakeTime = _shakeSeconds;
        }
    }
}
