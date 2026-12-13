using System;

namespace CUBE.Combat
{
    /// <summary>직선으로 날아가는 발사체. 대상에 닿거나, 공격에 쳐내지거나, 사거리를 다 가면 사라진다. 쏜 적의 상태와 무관하다.</summary>
    public sealed class Projectile
    {
        private readonly float _speed;
        private readonly float _distance;
        private readonly float _radius;

        private CombatVector _sweepFrom;
        private float _travelled;
        private bool _hasSweep;
        private bool _stopped;
        private VolleyToken _volley;

        public Projectile(CombatVector origin, CombatVector direction, float speed, float distance, float radius)
        {
            Position = origin;
            Direction = direction.Normalized;
            _speed = speed;
            _distance = distance;
            _radius = radius;
        }

        public CombatVector Position { get; private set; }

        public CombatVector Direction { get; private set; }

        /// <summary>마지막 <see cref="Tick"/> 이 시작된 자리(엄폐물 판정에 쓴다).</summary>
        public CombatVector SweepFrom => _sweepFrom;

        /// <summary>마지막 <see cref="Tick"/> 에 실제로 움직였는가.</summary>
        public bool HasSweep => _hasSweep;

        /// <summary>같은 공격에서 나간 탄끼리 묶는다. 묶인 탄 가운데 하나만 대상을 다치게 한다.</summary>
        public void JoinVolley(VolleyToken token)
        {
            _volley = token;
        }

        /// <summary>엄폐물 등에 막혀 사라진다.</summary>
        public void Stop()
        {
            _stopped = true;
        }

        /// <summary>거울면에 튕겨 방향이 바뀐다. 남은 사거리는 그대로다.</summary>
        public void Reflect(CombatVector newDirection)
        {
            Direction = newDirection.Normalized;
        }

        /// <summary>맞혔거나, 쳐내졌거나, 사거리를 다 갔다.</summary>
        public bool Expired => _stopped || _travelled >= _distance;

        public void Tick(float deltaTime)
        {
            _hasSweep = !Expired;
            if (!_hasSweep)
            {
                return;
            }

            float step = Math.Min(_speed * deltaTime, _distance - _travelled);
            _sweepFrom = Position;
            Position += Direction * step;
            _travelled += step;
        }

        /// <summary>마지막 <see cref="Tick"/> 에 지나간 구간이 휘두른 부채꼴에 걸렸으면 쳐낸다(그 뒤로는 아무도 맞지 않는다).</summary>
        public bool TryDeflect(CombatVector origin, CombatVector facing, float range, float halfAngleDegrees)
        {
            if (_stopped || !_hasSweep)
            {
                return false;
            }

            // 긴 프레임에 부채꼴을 통째로 지나갈 수 있어 지나간 구간을 씨앗 크기 간격으로 훑는다.
            CombatVector sweep = Position - _sweepFrom;
            int steps = 1 + (int)(sweep.Length / Math.Max(0.05f, _radius));
            for (int i = 0; i <= steps; i++)
            {
                CombatVector point = _sweepFrom + sweep * (i / (float)steps);
                if (MeleeStrike.InArc(origin, facing, range, halfAngleDegrees, point, _radius))
                {
                    _stopped = true;
                    return true;
                }
            }

            return false;
        }

        /// <summary>마지막 <see cref="Tick"/> 에 지나간 구간이 대상에 닿아 다치게 했으면 true. 한 번만 true 다.</summary>
        public bool TryHit(CombatVector target, float targetRadius)
        {
            if (_stopped || !_hasSweep || CombatVector.DistanceToSegment(target, _sweepFrom, Position) > _radius + targetRadius)
            {
                return false;
            }

            _stopped = true;
            if (_volley == null)
            {
                return true;
            }

            // 같은 공격의 다른 탄이 이미 다치게 했으면 이 탄은 사라지기만 한다.
            bool first = !_volley.Spent;
            _volley.Spent = true;
            return first;
        }
    }
}
