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
        private static readonly float[] Keys = { 0.00f, 0.08f, 0.45f, 0.56f, 0.63f, 0.70f, 0.90f, 0.96f };

        private static readonly TimeOfDayLook[] Looks =
        {
            // 아침: 따뜻하고 낮은 해, 약간 분홍 안개.
            new(new Color(1.00f, 0.86f, 0.74f), 0.85f, 24f, new Color(1.00f, 0.90f, 0.86f), 0.96f, 0.95f, 1.0f),
            // 낮.
            new(Color.white, 1.00f, 50f, Color.white, 1.00f, 1.00f, 1.0f),
            new(Color.white, 1.00f, 50f, Color.white, 1.00f, 1.00f, 1.0f),
            // 저녁 노을: 주황 해, 낮게 깔려 그림자가 길다.
            new(new Color(1.00f, 0.66f, 0.42f), 0.95f, 16f, new Color(1.00f, 0.74f, 0.60f), 0.95f, 1.08f, 1.25f),
            // 해 질 녘: 보라빛, 어두워지기 시작.
            new(new Color(0.84f, 0.58f, 0.72f), 0.55f, 8f, new Color(0.62f, 0.50f, 0.72f), 0.80f, 0.92f, 1.60f),
            // 밤: 푸른 달빛, 국소 광원이 화면을 이끈다.
            new(new Color(0.55f, 0.66f, 1.00f), 0.32f, 38f, new Color(0.20f, 0.26f, 0.44f), 0.62f, 0.70f, 2.10f),
            new(new Color(0.55f, 0.66f, 1.00f), 0.32f, 38f, new Color(0.20f, 0.26f, 0.44f), 0.62f, 0.70f, 2.10f),
            // 새벽: 푸른빛이 걷히고 분홍이 든다.
            new(new Color(0.86f, 0.74f, 0.86f), 0.55f, 10f, new Color(0.70f, 0.62f, 0.78f), 0.82f, 0.85f, 1.40f),
        };

        public TimeOfDayLook(Color sunTint, float sunScale, float sunElevation, Color skyTint, float exposure, float saturation, float localLight)
        {
            SunTint = sunTint;
            SunScale = sunScale;
            SunElevation = sunElevation;
            SkyTint = skyTint;
            Exposure = exposure;
            Saturation = saturation;
            LocalLight = localLight;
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
                Mathf.Lerp(a.LocalLight, b.LocalLight, t));
        }
    }
}
