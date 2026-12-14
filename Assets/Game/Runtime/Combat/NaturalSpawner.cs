using System;
using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>
    /// 일반 적 자연 생성(PRD 2026-12-14, 마인크래프트식 참고): 일정 간격마다 시도하고, 후보 위치가 어둡고
    /// 플레이어와 알맞게 떨어져 있으며 상한 아래이고 켜진 모닥불 구역 밖일 때만 생성한다.
    /// 간격·거리·상한은 생성자로 받는다(값은 미정, 호출하는 쪽의 PROVISIONAL 상수).
    /// </summary>
    public sealed class NaturalSpawner
    {
        private float _timer;

        public NaturalSpawner(float intervalSeconds, float minDistance, float maxDistance, int cap)
        {
            if (intervalSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(intervalSeconds));
            }

            IntervalSeconds = intervalSeconds;
            MinDistance = minDistance;
            MaxDistance = maxDistance;
            Cap = cap;
        }

        /// <summary>생성 시도 간격(초).</summary>
        public float IntervalSeconds { get; }

        /// <summary>플레이어와의 최소 거리.</summary>
        public float MinDistance { get; }

        /// <summary>플레이어와의 최대 거리.</summary>
        public float MaxDistance { get; }

        /// <summary>자연 생성으로 동시에 살아 있을 수 있는 수.</summary>
        public int Cap { get; }

        /// <summary>시간을 흘린다. 시도할 차례면 true(간격마다 반복).</summary>
        public bool Tick(float deltaTime)
        {
            _timer += deltaTime;
            if (_timer + 1e-5f < IntervalSeconds)
            {
                return false;
            }

            _timer -= IntervalSeconds;
            return true;
        }

        /// <summary>후보 위치에 지금 생성해도 되는가.</summary>
        public SpawnVerdict Judge(SpawnCandidate candidate, float daylight, int liveCount)
        {
            if (liveCount >= Cap)
            {
                return SpawnVerdict.AtCap;
            }

            if (candidate.InSafeZone)
            {
                return SpawnVerdict.SafeZone;
            }

            if (candidate.DistanceToPlayer < MinDistance)
            {
                return SpawnVerdict.TooClose;
            }

            if (candidate.DistanceToPlayer > MaxDistance)
            {
                return SpawnVerdict.TooFar;
            }

            return Darkness.IsDark(daylight, candidate.Cover) ? SpawnVerdict.Allowed : SpawnVerdict.TooBright;
        }
    }
}
