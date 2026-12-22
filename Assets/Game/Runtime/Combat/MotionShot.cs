using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 동작 무기가 쏜 것 하나의 비행: 직진, 휘어짐, 유도, 벽 튕김, 끝에서 머물기, 되돌아오기. 맞히는 일은 하지 않는다.
    /// 거리는 월드 단위, 각도는 도. PROVISIONAL(확정 아님): 값은 무기 자원이 정한다.
    /// </summary>
    public sealed class MotionShot
    {
        private const float CatchDistance = 0.35f;

        private readonly MotionShotFlight _flight;
        private float _travelled;
        private float _hovered;
        private int _bouncesLeft;

        public MotionShot(MotionShotFlight flight, CombatVector position, CombatVector direction)
        {
            _flight = flight;
            _bouncesLeft = flight.Bounces;
            Position = position;
            Direction = direction.Normalized;
        }

        public CombatVector Position { get; private set; }

        public CombatVector Direction { get; private set; }

        public float Age { get; private set; }

        /// <summary>끝까지 가서 주인에게 돌아오는 중인가.</summary>
        public bool Returning { get; private set; }

        public bool Done { get; private set; }

        /// <summary>지금까지 벽에서 튕긴 횟수.</summary>
        public int BouncesUsed => _flight.Bounces - _bouncesLeft;

        /// <summary>한 프레임 나아간다.</summary>
        /// <param name="target">유도할 대상의 자리. 없으면 곧게 간다.</param>
        /// <param name="isWall">그 자리로 들어가면 벽에 막히는가.</param>
        public void Step(float deltaTime, CombatVector owner, CombatVector? target, Func<CombatVector, CombatVector, bool> isWall)
        {
            if (Done || deltaTime <= 0f)
            {
                return;
            }

            Age += deltaTime;
            if (_flight.Speed <= 0f)
            {
                Done = Age >= _flight.Life;
                return;
            }

            float move = _flight.Speed * deltaTime;
            if (Returning)
            {
                ComeBack(owner, move);
                return;
            }

            if (_travelled >= _flight.Range)
            {
                _hovered += deltaTime;
                Finish();
                return;
            }

            Steer(deltaTime, target);
            CombatVector next = Position + (Direction * move);
            if (isWall(Position, next))
            {
                MeetWall(next, isWall);
                return;
            }

            Position = next;
            _travelled += move;
            if (_travelled >= _flight.Range - 0.0001f)
            {
                _travelled = _flight.Range;
                Finish();
            }
        }

        /// <summary>끝까지 가지 않고 여기서 주인에게 돌아선다.</summary>
        public void TurnBack() => Returning = true;

        /// <summary>여기서 끝낸다.</summary>
        public void End() => Done = true;

        // 끝에 닿았다: 머물 시간이 남았으면 머물고, 돌아올 것이면 돌아서고, 아니면 끝난다.
        private void Finish()
        {
            if (_hovered < _flight.Life)
            {
                return;
            }

            if (_flight.Returns)
            {
                Returning = true;
            }
            else
            {
                Done = true;
            }
        }

        private void ComeBack(CombatVector owner, float move)
        {
            CombatVector home = owner - Position;
            if (home.Length <= move + CatchDistance)
            {
                Position = owner;
                Done = true;
                return;
            }

            Direction = home.Normalized;
            Position += Direction * move;
        }

        private void Steer(float deltaTime, CombatVector? target)
        {
            if (_flight.Curve != 0f)
            {
                Direction = Rotated(Direction, _flight.Curve * deltaTime);
            }

            if (_flight.Homing <= 0f || target is not { } goal || (goal - Position).Length < 0.01f)
            {
                return;
            }

            CombatVector toward = (goal - Position).Normalized;
            double turn = Math.Atan2((Direction.X * toward.Z) - (Direction.Z * toward.X), (Direction.X * toward.X) + (Direction.Z * toward.Z));
            double limit = _flight.Homing * deltaTime * Math.PI / 180.0;
            double degrees = Math.Max(-limit, Math.Min(limit, turn)) * 180.0 / Math.PI;
            Direction = Rotated(Direction, (float)degrees);
        }

        // 튐이 남았으면 막힌 축만 뒤집는다. 다 튀었으면 되돌아오는 것은 돌아서고 나머지는 끝난다.
        private void MeetWall(CombatVector next, Func<CombatVector, CombatVector, bool> isWall)
        {
            if (_bouncesLeft <= 0)
            {
                Returning = _flight.Returns;
                Done = !_flight.Returns;
                return;
            }

            _bouncesLeft--;
            bool blockedX = isWall(Position, new CombatVector(next.X, Position.Z));
            bool blockedZ = isWall(Position, new CombatVector(Position.X, next.Z));
            Direction = blockedX == blockedZ
                ? Direction * -1f
                : new CombatVector(blockedX ? -Direction.X : Direction.X, blockedZ ? -Direction.Z : Direction.Z);
        }

        private static CombatVector Rotated(CombatVector vector, float degrees)
        {
            double radians = degrees * Math.PI / 180.0;
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);
            return new CombatVector((vector.X * cos) - (vector.Z * sin), (vector.X * sin) + (vector.Z * cos));
        }
    }
}
