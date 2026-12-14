using System;

namespace CUBE.World
{
    /// <summary>
    /// 낮과 밤 순환 시계(PRD 2026-12-14). 시각 0 = 아침, 1 = 다음 아침. 하루 길이는 미정이라 생성자로 받는다.
    /// </summary>
    public sealed class DayClock
    {
        // PROVISIONAL(확정 아님): 하루를 나누는 구간과 밤 하늘빛.
        public const float EveningStart = 0.5f;
        public const float NightStart = 0.65f;
        public const float DawnStart = 0.9f;
        public const float NightDaylight = 0.1f;

        public DayClock(float dayLengthSeconds)
        {
            if (dayLengthSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(dayLengthSeconds));
            }

            DayLengthSeconds = dayLengthSeconds;
        }

        /// <summary>하루 길이(초).</summary>
        public float DayLengthSeconds { get; }

        /// <summary>몇째 날(1부터).</summary>
        public int Day { get; private set; } = 1;

        /// <summary>하루 안의 시각(0~1, 0 = 아침).</summary>
        public float TimeOfDay { get; private set; }

        /// <summary>현재 시간대.</summary>
        public DayPeriod Period
        {
            get
            {
                if (TimeOfDay < EveningStart)
                {
                    return DayPeriod.Day;
                }

                if (TimeOfDay < NightStart)
                {
                    return DayPeriod.Evening;
                }

                return TimeOfDay < DawnStart ? DayPeriod.Night : DayPeriod.Dawn;
            }
        }

        /// <summary>하늘빛(0~1). 낮 1, 저녁에 내려가고, 밤 최저, 새벽에 올라온다.</summary>
        public float Daylight
        {
            get
            {
                switch (Period)
                {
                    case DayPeriod.Day:
                        return 1f;
                    case DayPeriod.Evening:
                        return Lerp(1f, NightDaylight, (TimeOfDay - EveningStart) / (NightStart - EveningStart));
                    case DayPeriod.Night:
                        return NightDaylight;
                    default:
                        return Lerp(NightDaylight, 1f, (TimeOfDay - DawnStart) / (1f - DawnStart));
                }
            }
        }

        /// <summary>시간을 흘린다. 하루를 넘기면 날이 바뀐다.</summary>
        public void Advance(float seconds)
        {
            if (seconds <= 0f)
            {
                return;
            }

            float t = TimeOfDay + (seconds / DayLengthSeconds);
            int days = (int)Math.Floor(t);
            Day += days;
            TimeOfDay = t - days;
        }

        /// <summary>하루 안의 시각을 직접 정한다(시험·연출용). 날은 바뀌지 않는다.</summary>
        public void SetTimeOfDay(float timeOfDay)
        {
            TimeOfDay = timeOfDay - (float)Math.Floor(timeOfDay);
        }

        /// <summary>다음 날 아침으로 넘긴다(모닥불 휴식).</summary>
        public void SkipToMorning()
        {
            Day++;
            TimeOfDay = 0f;
        }

        private static float Lerp(float a, float b, float t) => a + ((b - a) * Math.Clamp(t, 0f, 1f));
    }
}
