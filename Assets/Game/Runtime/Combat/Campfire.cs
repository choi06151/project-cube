using System;
using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>
    /// 모닥불 구역(PRD 2026-12-14): 처음엔 꺼져 있고, 플레이어가 구역 안에 연속으로 머물면 점화된다.
    /// 켜진 동안 구역 안에서는 적이 생성되지 않고 밖의 적은 들어오지 못한다. 켜진 불에서 쉬면 다음 날 아침이 된다.
    /// 점화와 휴식은 별개다. 체류 시간·구역 크기는 미정(호출하는 쪽의 PROVISIONAL 상수).
    /// </summary>
    public sealed class Campfire
    {
        private float _stay;

        public Campfire(CombatVector center, float radius, float igniteSeconds)
        {
            if (radius <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(radius));
            }

            Center = center;
            Radius = radius;
            IgniteSeconds = igniteSeconds;
        }

        /// <summary>구역 중심.</summary>
        public CombatVector Center { get; }

        /// <summary>구역 반지름.</summary>
        public float Radius { get; }

        /// <summary>점화에 필요한 연속 체류 시간(초).</summary>
        public float IgniteSeconds { get; }

        /// <summary>불이 켜져 있는가.</summary>
        public bool IsLit { get; private set; }

        /// <summary>점화 진행도(0~1). 켜져 있으면 1.</summary>
        public float IgniteProgress => IsLit ? 1f : Math.Clamp(_stay / Math.Max(IgniteSeconds, 1e-5f), 0f, 1f);

        /// <summary>점이 구역 안인가.</summary>
        public bool Contains(CombatVector point) => (point - Center).Length <= Radius;

        /// <summary>시간을 흘린다. 이번에 점화되었으면 true(한 번만). 구역을 벗어나면 체류 시간이 처음부터다.</summary>
        public bool Tick(float deltaTime, bool playerInside)
        {
            if (IsLit)
            {
                return false;
            }

            if (!playerInside)
            {
                _stay = 0f;
                return false;
            }

            _stay += deltaTime;
            if (_stay + 1e-5f < IgniteSeconds)
            {
                return false;
            }

            IsLit = true;
            return true;
        }

        /// <summary>이 자리에 적 생성을 막는가(켜진 불의 구역 안).</summary>
        public bool BlocksSpawnAt(CombatVector point) => IsLit && Contains(point);

        /// <summary>켜진 불의 구역 안이면 가장 가까운 경계로 밀어낸다. 그 밖에는 그대로 돌려준다.</summary>
        public CombatVector KeepOut(CombatVector point)
        {
            if (!IsLit || !Contains(point))
            {
                return point;
            }

            return Center + (AwayDirection(point) * Radius);
        }

        /// <summary>점화 순간 구역 안 적이 달아날 목표: 중심에서 바깥쪽으로 구역 반지름 + 화면 반경만큼 떨어진 곳.</summary>
        public CombatVector FleeTarget(CombatVector point, float screenRadius)
        {
            return Center + (AwayDirection(point) * (Radius + screenRadius));
        }

        /// <summary>켜진 불 곁에서 쉬면 다음 날 아침이 된다. 꺼져 있거나 구역 밖이면 아무 일도 없다.</summary>
        public bool TryRest(DayClock clock, bool playerInside)
        {
            if (clock == null)
            {
                throw new ArgumentNullException(nameof(clock));
            }

            if (!IsLit || !playerInside)
            {
                return false;
            }

            clock.SkipToMorning();
            return true;
        }

        private CombatVector AwayDirection(CombatVector point)
        {
            CombatVector away = (point - Center).Normalized;
            return away.Length > 0f ? away : new CombatVector(1f, 0f);
        }
    }
}
