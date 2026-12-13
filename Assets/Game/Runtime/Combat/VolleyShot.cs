using System;

namespace CUBE.Combat
{
    /// <summary>
    /// 제자리에서 탄을 여러 발 쏜다. 간격을 두면 연발, 각도를 벌리면 부채꼴, 360 도면 사방으로 흩뿌린다.
    /// 몸에는 타격 판정이 없다.
    /// </summary>
    public sealed class VolleyShot : IVolleyAttack
    {
        // 마지막 탄을 쏜 뒤 자세를 유지하는 시간.
        private const float FollowThroughSeconds = 0.25f;

        private readonly float _interval;
        private readonly float _spreadDegrees;

        // PROVISIONAL(확정 아님): 거리·속도·크기·발 수·간격·각도는 시험값이다.
        public VolleyShot(float triggerRange, float speed, float range, float radius, int shots, float interval, float spreadDegrees)
        {
            TriggerRange = triggerRange;
            Speed = speed;
            Range = range;
            Radius = radius;
            ShotCount = Math.Max(1, shots);
            _interval = Math.Max(0f, interval);
            _spreadDegrees = spreadDegrees;
        }

        public float Speed { get; }

        public float Radius { get; }

        public float TriggerRange { get; }

        public float Range { get; }

        public int ShotCount { get; }

        public float Duration => (ShotCount - 1) * _interval + FollowThroughSeconds;

        public float ShotTimeOf(int index) => index * _interval;

        public CombatVector DirectionOf(int index, CombatVector locked)
        {
            if (ShotCount == 1 || _spreadDegrees == 0f)
            {
                return locked;
            }

            // 한 바퀴를 다 돌 때는 첫 방향과 끝 방향이 겹치지 않게 발 수로 나눈다.
            bool fullCircle = _spreadDegrees >= 360f;
            float step = fullCircle ? 360f / ShotCount : _spreadDegrees / (ShotCount - 1);
            float degrees = fullCircle ? step * index : -_spreadDegrees * 0.5f + step * index;
            double radians = degrees * Math.PI / 180.0;
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);
            return new CombatVector(locked.X * cos - locked.Z * sin, locked.X * sin + locked.Z * cos);
        }

        public CombatVector OffsetAt(CombatVector direction, float time) => default;

        public float HeightAt(float time) => 0f;

        public bool Touches(CombatVector sweepFrom, CombatVector sweepTo, CombatVector direction, CombatVector target, float targetRadius) => false;

        public Projectile Launch(CombatVector origin, CombatVector direction) => new(origin, direction, Speed, Range, Radius);
    }
}
