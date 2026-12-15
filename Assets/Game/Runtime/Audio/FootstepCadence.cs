namespace CUBE.Audio
{
    /// <summary>
    /// 걸은 거리로 발걸음 순간을 정한다. 걷기 시작하면 반 보폭 뒤 첫 걸음, 그다음은 보폭마다 한 걸음.
    /// 멈추거나 공중에 뜨면 처음부터 다시 센다.
    /// </summary>
    public sealed class FootstepCadence
    {
        private readonly float _stride;
        private float _untilStep;
        private bool _walking;

        /// <summary><paramref name="stride"/>: 한 걸음 거리(호출하는 쪽과 같은 단위, 0보다 커야 한다).</summary>
        public FootstepCadence(float stride)
        {
            _stride = stride > 0f ? stride : 1f;
        }

        /// <summary>이번 틱에 <paramref name="distance"/> 만큼 움직였다. 발을 디딜 순간이면 true.</summary>
        public bool Advance(float distance, bool grounded)
        {
            if (!grounded || distance <= 0f)
            {
                _walking = false;
                return false;
            }

            if (!_walking)
            {
                _walking = true;
                _untilStep = _stride * 0.5f;
            }

            _untilStep -= distance;
            if (_untilStep > 0f)
            {
                return false;
            }

            // 한 틱에 여러 보폭을 넘어도 소리는 한 번만 낸다.
            while (_untilStep <= 0f)
            {
                _untilStep += _stride;
            }

            return true;
        }
    }
}
