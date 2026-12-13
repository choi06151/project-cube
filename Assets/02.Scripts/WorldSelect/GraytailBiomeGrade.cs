using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 탐험 화면 후처리의 군계별 색 보정과 거리 안개 농도. 서 있는 군계가 바뀌면 DioramaPreviewController 가 이 값으로 서서히 옮겨 간다.
    /// 초원 값은 기존 후처리 기본값 그대로다.
    /// PROVISIONAL(확정 아님): 모든 값은 시험값이다.
    /// </summary>
    public sealed class GraytailBiomeGrade
    {
        private static readonly GraytailBiomeGrade[] Table = BuildTable();

        /// <summary>어두운 쪽 색 곱(감마 공간).</summary>
        public Color ShadowTone { get; private set; }

        /// <summary>밝은 쪽 색 곱(감마 공간).</summary>
        public Color HighlightTone { get; private set; }

        /// <summary>채도(1 = 그대로).</summary>
        public float Saturation { get; private set; }

        /// <summary>대비(1 = 그대로).</summary>
        public float Contrast { get; private set; }

        /// <summary>노출(1 = 그대로).</summary>
        public float Exposure { get; private set; }

        /// <summary>가장 먼 곳의 안개 농도(0~1).</summary>
        public float FogStrength { get; private set; }

        /// <summary>군계의 색 보정. 범위 밖 값은 초원으로 본다.</summary>
        public static GraytailBiomeGrade For(BiomeKind biome)
        {
            int index = (int)biome;
            return index >= 0 && index < Table.Length && Table[index] != null ? Table[index] : Table[(int)BiomeKind.Grass];
        }

        /// <summary>두 보정 사이를 t 로 섞은 값을 돌려준다(새 객체를 만들지 않도록 결과를 채울 대상을 받는다).</summary>
        public static void Lerp(GraytailBiomeGrade from, GraytailBiomeGrade to, float t, GraytailBiomeGrade result)
        {
            result.ShadowTone = Color.Lerp(from.ShadowTone, to.ShadowTone, t);
            result.HighlightTone = Color.Lerp(from.HighlightTone, to.HighlightTone, t);
            result.Saturation = Mathf.Lerp(from.Saturation, to.Saturation, t);
            result.Contrast = Mathf.Lerp(from.Contrast, to.Contrast, t);
            result.Exposure = Mathf.Lerp(from.Exposure, to.Exposure, t);
            result.FogStrength = Mathf.Lerp(from.FogStrength, to.FogStrength, t);
        }

        /// <summary>섞기 결과를 담을 빈 보정(초원 값으로 시작).</summary>
        public static GraytailBiomeGrade CreateWorking()
        {
            var working = new GraytailBiomeGrade();
            Lerp(Table[(int)BiomeKind.Grass], Table[(int)BiomeKind.Grass], 0f, working);
            return working;
        }

        private static GraytailBiomeGrade[] BuildTable()
        {
            var table = new GraytailBiomeGrade[9];

            // 초원: 기존 후처리 기본값.
            table[(int)BiomeKind.Grass] = G(C(0.90f, 0.97f, 1.08f), C(1.07f, 1.00f, 0.90f), 0.92f, 1.12f, 0.94f, 0.30f);
            // 숲: 습하고 푸른 그늘.
            table[(int)BiomeKind.Forest] = G(C(0.86f, 0.98f, 1.04f), C(1.04f, 1.02f, 0.88f), 0.90f, 1.12f, 0.92f, 0.34f);
            // 설원: 차갑고 밝게, 채도를 눌러 눈이 하얗게.
            table[(int)BiomeKind.Snow] = G(C(0.88f, 0.96f, 1.14f), C(1.02f, 1.02f, 1.04f), 0.84f, 1.08f, 0.98f, 0.38f);
            // 빙원: 청록 그늘, 맑은 하이라이트.
            table[(int)BiomeKind.Ice] = G(C(0.86f, 0.98f, 1.14f), C(1.00f, 1.03f, 1.06f), 0.88f, 1.10f, 0.96f, 0.36f);
            // 화산: 어둡고 대비 강하게, 붉은 그늘과 주황 하이라이트.
            table[(int)BiomeKind.Volcano] = G(C(1.04f, 0.90f, 0.92f), C(1.12f, 0.96f, 0.82f), 0.94f, 1.20f, 0.88f, 0.26f);
            // 호수: 촉촉한 청록.
            table[(int)BiomeKind.Lake] = G(C(0.88f, 0.98f, 1.08f), C(1.03f, 1.02f, 0.94f), 0.92f, 1.10f, 0.94f, 0.34f);
            // 사막: 따뜻하고 메마르게, 보랏빛 그늘.
            table[(int)BiomeKind.Desert] = G(C(0.98f, 0.92f, 1.06f), C(1.10f, 1.00f, 0.84f), 0.88f, 1.08f, 0.97f, 0.30f);
            // 수정: 서늘한 보라 그늘, 맑은 하이라이트.
            table[(int)BiomeKind.Crystal] = G(C(0.94f, 0.94f, 1.06f), C(1.04f, 1.01f, 1.02f), 0.86f, 1.12f, 0.94f, 0.34f);
            // 버섯숲: 분홍빛 그늘, 몽환적으로 조금 부드럽게.
            table[(int)BiomeKind.Mushroom] = G(C(0.96f, 0.94f, 1.04f), C(1.06f, 1.00f, 0.94f), 0.84f, 1.08f, 0.95f, 0.32f);
            return table;
        }

        private static GraytailBiomeGrade G(Color shadow, Color highlight, float saturation, float contrast, float exposure, float fog)
        {
            return new GraytailBiomeGrade
            {
                ShadowTone = shadow,
                HighlightTone = highlight,
                Saturation = saturation,
                Contrast = contrast,
                Exposure = exposure,
                FogStrength = fog,
            };
        }

        private static Color C(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }
    }
}
