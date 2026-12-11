using System;

namespace CUBE.World
{
    /// <summary>증기 분기공의 한 주기 단계.</summary>
    public enum SteamPhase
    {
        Rest = 0,
        Telegraph = 1,
        Eruption = 2,
    }

    /// <summary>
    /// 화산 간헐 증기 분기공 한 개: 휴지기 → 예고 → 분출(시야 차폐·짧은 밀침)을 주기마다 반복한다.
    /// 주기의 뒤쪽 (<see cref="TelegraphSeconds"/> + <see cref="EruptSeconds"/>)초가 예고와 분출이다. PROVISIONAL(확정 아님): 모든 수치.
    /// </summary>
    public sealed class SteamVent
    {
        /// <summary>분출 전 예고(김이 새며 땅이 떨림) 시간(초).</summary>
        public const float TelegraphSeconds = 1.0f;

        /// <summary>분출 시간(초).</summary>
        public const float EruptSeconds = 1.2f;

        /// <summary>밀침이 닿는 반지름(칸).</summary>
        public const float PushRadius = 2.5f;

        /// <summary>분출구 바로 위 밀침 세기(칸/초 단위 속도). 거리에 따라 줄어든다.</summary>
        public const float PeakPush = 9f;

        private readonly float _period;
        private readonly float _offset;

        public SteamVent(float period, float offset)
        {
            if (period <= TelegraphSeconds + EruptSeconds)
            {
                throw new ArgumentOutOfRangeException(nameof(period));
            }

            _period = period;
            _offset = offset;
        }

        /// <summary>주기 길이(초).</summary>
        public float Period => _period;

        /// <summary>이 시각의 단계.</summary>
        public SteamPhase PhaseAt(float time)
        {
            float local = Local(time);
            if (local >= _period - EruptSeconds)
            {
                return SteamPhase.Eruption;
            }

            return local >= _period - EruptSeconds - TelegraphSeconds ? SteamPhase.Telegraph : SteamPhase.Rest;
        }

        /// <summary>현재 단계 안에서 0 ~ 1 진행도(휴지기는 0).</summary>
        public float PhaseProgress(float time)
        {
            float local = Local(time);
            switch (PhaseAt(time))
            {
                case SteamPhase.Eruption:
                    return Math.Min(1f, (local - (_period - EruptSeconds)) / EruptSeconds);
                case SteamPhase.Telegraph:
                    return Math.Min(1f, (local - (_period - EruptSeconds - TelegraphSeconds)) / TelegraphSeconds);
                default:
                    return 0f;
            }
        }

        /// <summary>분출 중에만 시야를 가린다.</summary>
        public bool BlocksVision(float time)
        {
            return PhaseAt(time) == SteamPhase.Eruption;
        }

        /// <summary>분출구에서 <paramref name="distance"/> 떨어진 곳의 밀침 세기. 예고·휴지기·반경 밖은 0.</summary>
        public float PushStrength(float time, float distance)
        {
            if (PhaseAt(time) != SteamPhase.Eruption || distance >= PushRadius)
            {
                return 0f;
            }

            return PeakPush * (1f - (Math.Max(0f, distance) / PushRadius));
        }

        private float Local(float time)
        {
            float t = (time + _offset) % _period;
            return t < 0f ? t + _period : t;
        }
    }
}
