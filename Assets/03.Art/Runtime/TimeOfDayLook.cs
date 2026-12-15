using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 하루 시각(0 = 아침, <see cref="CUBE.World.DayClock"/>)에 따른 탐험 화면의 빛: 해 색·세기·높이, 하늘·안개 색, 노출·채도, 국소 광원 세기.
    /// 군계 룩(<see cref="CUBE.WorldSelect.GraytailBiomeLook"/>)에 곱해 쓴다. 낮(0.05~0.45)은 군계 룩 그대로다.
    /// PROVISIONAL(확정 아님): 모든 색·수치는 시안이다.
    /// </summary>
    public readonly struct TimeOfDayLook
    {
        // 열쇠 시각과 그 시각의 빛. 사이는 선형으로 잇고 1 에서 0 으로 감는다.
        private static readonly float[] Keys = { 0.00f, 0.08f, 0.45f, 0.56f, 0.63f, 0.70f, 0.80f, 0.90f, 0.96f };

        private static readonly TimeOfDayLook[] Looks =
        {
            // 아침: 따뜻하고 낮은 해, 약간 분홍 안개.
            new(new Color(1.00f, 0.86f, 0.74f), 0.85f, 24f, new Color(1.00f, 0.90f, 0.86f), 0.96f, 0.95f, 1.0f, new Color(1.00f, 0.92f, 0.88f)),
            // 낮.
            new(Color.white, 1.00f, 50f, Color.white, 1.00f, 1.00f, 1.0f, Color.white),
            new(Color.white, 1.00f, 50f, Color.white, 1.00f, 1.00f, 1.0f, Color.white),
            // 저녁 노을: 주황 해, 낮게 깔려 그림자가 길다.
            new(new Color(1.00f, 0.60f, 0.34f), 0.90f, 14f, new Color(1.00f, 0.66f, 0.50f), 0.92f, 1.12f, 1.30f, new Color(1.00f, 0.74f, 0.62f)),
            // 해 질 녘: 보라빛, 어두워지기 시작.
            new(new Color(0.78f, 0.50f, 0.70f), 0.40f, 8f, new Color(0.50f, 0.40f, 0.66f), 0.66f, 0.90f, 1.80f, new Color(0.60f, 0.52f, 0.72f)),
            // 밤: 깊은 남색 하늘, 약한 푸른 달빛, 환경광을 거의 꺼서 그림자가 어둡다. 국소 광원이 화면을 이끈다.
            new(new Color(0.45f, 0.58f, 1.00f), 0.14f, 38f, new Color(0.08f, 0.11f, 0.26f), 0.34f, 0.62f, 2.60f, new Color(0.16f, 0.22f, 0.42f)),
            new(new Color(0.45f, 0.58f, 1.00f), 0.14f, 38f, new Color(0.08f, 0.11f, 0.26f), 0.34f, 0.62f, 2.60f, new Color(0.16f, 0.22f, 0.42f)),
            // 이른 새벽(밤 끝): 아직 푸르지만 조금씩 밝아진다.
            new(new Color(0.55f, 0.62f, 0.98f), 0.28f, 14f, new Color(0.22f, 0.26f, 0.46f), 0.52f, 0.72f, 2.10f, new Color(0.30f, 0.34f, 0.54f)),
            // 새벽: 푸른빛이 걷히고 분홍이 든다. 아침으로 이어지도록 충분히 밝다.
            new(new Color(0.95f, 0.76f, 0.80f), 0.62f, 12f, new Color(0.74f, 0.64f, 0.78f), 0.82f, 0.88f, 1.35f, new Color(0.80f, 0.70f, 0.78f)),
        };

        public TimeOfDayLook(Color sunTint, float sunScale, float sunElevation, Color skyTint, float exposure, float saturation, float localLight, Color ambientTint)
        {
            SunTint = sunTint;
            SunScale = sunScale;
            SunElevation = sunElevation;
            SkyTint = skyTint;
            Exposure = exposure;
            Saturation = saturation;
            LocalLight = localLight;
            AmbientTint = ambientTint;
        }

        /// <summary>해 색에 곱하는 색.</summary>
        public Color SunTint { get; }

        /// <summary>해 세기 배율.</summary>
        public float SunScale { get; }

        /// <summary>해 높이(도). 낮을수록 그림자가 길다.</summary>
        public float SunElevation { get; }

        /// <summary>하늘·안개 색에 곱하는 색.</summary>
        public Color SkyTint { get; }

        /// <summary>화면 노출 배율.</summary>
        public float Exposure { get; }

        /// <summary>화면 채도 배율.</summary>
        public float Saturation { get; }

        /// <summary>국소 광원(용암·수정·균사·랜턴·캐릭터 둘레 빛) 세기 배율.</summary>
        public float LocalLight { get; }

        /// <summary>환경광(그림자를 채우는 빛)에 곱하는 색. 밤에 어둡고 푸르다.</summary>
        public Color AmbientTint { get; }

        // 열쇠 시각별 해 방위(도). 아침→낮→노을로 해가 한쪽에서 반대쪽으로 지나가 그림자 방향이 하루 동안 돈다. 밤은 달 방향 고정.
        // PROVISIONAL(확정 아님): 시험값.
        private static readonly float[] Azimuths = { -95f, -75f, -30f, 5f, 25f, 40f, -30f, -60f, -85f };

        /// <summary>하루 시각(0~1)의 해 방위(도). 그림자가 하루 동안 한쪽에서 반대쪽으로 돈다.</summary>
        public static float SunAzimuthAt(float timeOfDay)
        {
            float t = Mathf.Repeat(timeOfDay, 1f);
            int last = Keys.Length - 1;
            if (t >= Keys[last])
            {
                return Mathf.Lerp(Azimuths[last], Azimuths[0], (t - Keys[last]) / (1f - Keys[last]));
            }

            for (int i = 0; i < last; i++)
            {
                if (t < Keys[i + 1])
                {
                    return Mathf.Lerp(Azimuths[i], Azimuths[i + 1], (t - Keys[i]) / (Keys[i + 1] - Keys[i]));
                }
            }

            return Azimuths[last];
        }

        /// <summary>하루 시각(0~1)의 빛.</summary>
        public static TimeOfDayLook At(float timeOfDay)
        {
            float t = Mathf.Repeat(timeOfDay, 1f);
            int last = Keys.Length - 1;
            if (t >= Keys[last])
            {
                return Lerp(Looks[last], Looks[0], (t - Keys[last]) / (1f - Keys[last]));
            }

            for (int i = 0; i < last; i++)
            {
                if (t < Keys[i + 1])
                {
                    return Lerp(Looks[i], Looks[i + 1], (t - Keys[i]) / (Keys[i + 1] - Keys[i]));
                }
            }

            return Looks[last];
        }

        private static TimeOfDayLook Lerp(TimeOfDayLook a, TimeOfDayLook b, float t)
        {
            return new TimeOfDayLook(
                Color.Lerp(a.SunTint, b.SunTint, t),
                Mathf.Lerp(a.SunScale, b.SunScale, t),
                Mathf.Lerp(a.SunElevation, b.SunElevation, t),
                Color.Lerp(a.SkyTint, b.SkyTint, t),
                Mathf.Lerp(a.Exposure, b.Exposure, t),
                Mathf.Lerp(a.Saturation, b.Saturation, t),
                Mathf.Lerp(a.LocalLight, b.LocalLight, t),
                Color.Lerp(a.AmbientTint, b.AmbientTint, t));
        }
    }
}
