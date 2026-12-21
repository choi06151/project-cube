using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 피격 공통 게임필 중 "움직임" 두 가지: 뒤로 밀리는 넉백과 찌그러졌다 돌아오는 스쿼시.
    /// 시간만 받아 변위·배율을 내는 순수 계산이라 몬스터마다 같은 느낌을 내고, 전투 사이클의 타이밍은 건드리지 않는다.
    /// (하얀 번쩍임은 <see cref="EnemyBrain.HitFlashRemaining"/> 이 맡는다.)
    /// </summary>
    public sealed class HitReaction
    {
        // 스쿼시: 감쇠하며 두 번 가량 출렁이는 곡선(처음엔 납작, 그다음 길게 늘어났다가 가라앉는다).
        private const float SquashDecay = 4f;
        private const float SquashCycles = 1.25f;

        /// <summary>강조해도 이보다 더 납작해지지 않는다.</summary>
        public const float MaxSquash = 0.45f;

        private CombatVector _direction;
        private float _distance;
        private float _knockSeconds;
        private float _knockTime;
        private float _amount;
        private float _squashSeconds;
        private float _squashTime;
        private float _popHeight;
        private float _popSeconds;
        private float _popTime;

        /// <summary>넉백·스쿼시·뜨기가 아직 진행 중인가.</summary>
        public bool Active => _knockTime < _knockSeconds || _squashTime < _squashSeconds || _popTime < _popSeconds;

        /// <summary>맞아서 떠오른 높이(월드). 그림만 올리며 판정 자리는 그대로다.</summary>
        public float Lift
        {
            get
            {
                if (_popTime >= _popSeconds)
                {
                    return 0f;
                }

                float x = _popTime / _popSeconds;
                return 4f * _popHeight * x * (1f - x);
            }
        }

        /// <summary>세로 배율. 맞은 직후 1 보다 작고(납작), 곧 1 보다 커졌다가 1 로 돌아온다.</summary>
        public float ScaleY
        {
            get
            {
                if (_amount <= 0f || _squashTime >= _squashSeconds)
                {
                    return 1f;
                }

                float x = _squashTime / _squashSeconds;
                float wave = (float)(Math.Exp(-SquashDecay * x) * Math.Cos(2.0 * Math.PI * SquashCycles * x));
                return 1f - _amount * wave;
            }
        }

        /// <summary>가로(지면 평면) 배율. 부피가 유지되도록 세로가 줄면 넓어진다.</summary>
        public float ScaleXZ => 1f / (float)Math.Sqrt(ScaleY);

        /// <summary>
        /// 새로 맞았다. 진행 중이던 반응은 버리고 처음부터 다시 시작한다(밀리는 거리가 쌓이지 않는다).
        /// <paramref name="direction"/> 은 밀려 나갈 방향이며 길이는 무시한다. 0 벡터면 밀리지 않고 찌그러지기만 한다.
        /// </summary>
        public void Trigger(
            CombatVector direction, float knockDistance, float knockSeconds, float squashAmount, float squashSeconds)
        {
            _direction = direction.Normalized;
            _distance = _direction.Length > 0f ? Math.Max(0f, knockDistance) : 0f;
            _knockSeconds = Math.Max(0f, knockSeconds);
            _knockTime = _distance > 0f && _knockSeconds > 0f ? 0f : _knockSeconds;
            _amount = Math.Max(0f, squashAmount);
            _squashSeconds = Math.Max(0f, squashSeconds);
            _squashTime = _amount > 0f && _squashSeconds > 0f ? 0f : _squashSeconds;
        }

        /// <summary>
        /// 무거운 타격이었다. 방금 <see cref="Trigger"/> 한 찌그러짐을 <paramref name="squashBoost"/> 배로 키우고,
        /// 밀리는 대상이면 <paramref name="popHeight"/> 만큼 띄운다. 진행 중인 반응이 없으면 아무것도 하지 않는다.
        /// </summary>
        public void Impact(float squashBoost, float popHeight, float popSeconds)
        {
            if (_squashTime >= _squashSeconds)
            {
                return;
            }

            _amount = Math.Min(MaxSquash, _amount * Math.Max(0f, squashBoost));
            if (_distance > 0f && popHeight > 0f && popSeconds > 0f)
            {
                _popHeight = popHeight;
                _popSeconds = popSeconds;
                _popTime = 0f;
            }
        }

        /// <summary>시간을 진행하고 이번에 밀린 거리(지면 평면)를 돌려준다. 합은 정확히 넉백 거리다.</summary>
        public CombatVector Advance(float deltaTime)
        {
            deltaTime = Math.Max(0f, deltaTime);
            CombatVector moved = default;
            if (_knockTime < _knockSeconds)
            {
                float before = EaseOut(_knockTime / _knockSeconds);
                _knockTime = Math.Min(_knockSeconds, _knockTime + deltaTime);
                float after = _knockTime >= _knockSeconds ? 1f : EaseOut(_knockTime / _knockSeconds);
                moved = _direction * (_distance * (after - before));
            }

            if (_squashTime < _squashSeconds)
            {
                _squashTime = Math.Min(_squashSeconds, _squashTime + deltaTime);
            }

            if (_popTime < _popSeconds)
            {
                _popTime = Math.Min(_popSeconds, _popTime + deltaTime);
            }

            return moved;
        }

        /// <summary>진행 중인 반응을 즉시 끝낸다(죽을 때, 다시 태어날 때).</summary>
        public void Clear()
        {
            _knockTime = _knockSeconds;
            _squashTime = _squashSeconds;
            _popTime = _popSeconds;
            _amount = 0f;
        }

        // 처음에 빠르게 밀리고 끝에서 멈추는 이차 곡선: 맞은 순간의 타격감을 앞에 몰아 준다.
        private static float EaseOut(float progress) => 1f - (1f - progress) * (1f - progress);
    }
}
