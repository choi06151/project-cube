using System;

namespace CUBE.Combat
{
    /// <summary>잠깐 웅크렸다가 폴짝 뛰며 나아가는 이동. 평균 속도는 요청한 속도와 같다.</summary>
    public sealed class HopMovement : IEnemyMovement
    {
        // PROVISIONAL(확정 아님)
        private const float GroundSeconds = 0.18f;
        private const float AirSeconds = 0.3f;
        private const float HopHeight = 0.28f;

        private const float Cycle = GroundSeconds + AirSeconds;
        private const float Epsilon = 0.00001f;

        private float _time;

        public bool Grounded => _time <= GroundSeconds + Epsilon;

        public float Height => Grounded ? 0f : HopHeight * (float)Math.Sin(Math.PI * (_time - GroundSeconds) / AirSeconds);

        public CombatVector Step(CombatVector from, CombatVector goal, float speed, float deltaTime)
        {
            CombatVector position = from;
            float remaining = deltaTime;
            while (remaining > Epsilon)
            {
                if (_time < GroundSeconds - Epsilon)
                {
                    // 갈 곳이 없으면 새 도약을 시작하지 않고 서 있는다.
                    if ((goal - position).Length <= 0.001f)
                    {
                        _time = 0f;
                        break;
                    }

                    float wait = Math.Min(remaining, GroundSeconds - _time);
                    _time += wait;
                    remaining -= wait;
                    continue;
                }

                float used = Math.Min(remaining, Cycle - _time);
                CombatVector toGoal = goal - position;
                float stride = Math.Min(toGoal.Length, speed * Cycle / AirSeconds * used);
                position += toGoal.Normalized * stride;
                _time += used;
                remaining -= used;
                if (_time >= Cycle - Epsilon)
                {
                    _time = 0f;
                }
            }

            return position - from;
        }

        public void Reset()
        {
            _time = 0f;
        }
    }
}
