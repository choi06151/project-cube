using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 초원 시안 v2 비교 구역과 구도 후보의 저장값. 같은 화면을 다시 만들 수 있게 시드·슬롯·구역·카메라를 한곳에 둔다.
    /// 값은 모두 PROVISIONAL(확정 아님)이며 PRD 의 확정 기획이 아니다. 최종 채택은 게임 디렉터가 정한다.
    /// </summary>
    public static class MeadowCandidateSpec
    {
        /// <summary>재현용 시드.</summary>
        public const int Seed = 12345;

        /// <summary>재현용 초원 슬롯 번호.</summary>
        public const int SlotId = 24;

        /// <summary>재현용 진입 면 법선(+Y).</summary>
        public static readonly Vector3Int FaceNormal = new(0, 1, 0);

        // 구역(+Y 면 좌표, 상세 블록). 슬롯 24 안, 평지·+4칸 고원과 계단 경사·나무 그늘이 함께 있는 곳. 240x240 블록 = 120x120 월드.
        public const int ZoneMinU = 152;
        public const int ZoneMaxU = 392;
        public const int ZoneMinV = 1943;
        public const int ZoneMaxV = 2183;

        /// <summary>주인공을 세우는 면 좌표(시드 12345 슬롯 24 진입 직후 자리, 월드 (-457.75, 576, 437.75)).</summary>
        public const int HeroU = 272;

        /// <summary>주인공을 세우는 면 좌표 v.</summary>
        public const int HeroV = 2063;

        /// <summary>시작 지점 주변에 군집 장식을 놓지 않는 반경(블록 = 7 월드).</summary>
        public const int ClearRadius = 14;

        /// <summary>구도 후보 이름.</summary>
        /// <summary>
        /// 큰 블록 시험(F11): 주인공·적·드롭·카메라 반높이·이동 속도에 곱하는 배율. 지형 데이터는 그대로이고 화면에서 블록이 1/값 배로 커 보인다.
        /// 주인공 키가 블록 한 변의 약 1.35배가 되도록 잡았다(레퍼런스 1~1.3배). PROVISIONAL(확정 아님).
        /// </summary>
        public const float BigBlockScale = 0.45f;

        public enum CameraShot
        {
            /// <summary>A 현재 구도(전후 비교 기준).</summary>
            Current,

            /// <summary>B 같은 각도에서 더 넓게.</summary>
            Wide,

            /// <summary>C 전경 가림을 줄이고 이동 공간이 더 잘 보이게.</summary>
            Open,

            /// <summary>D 수평 쿼터뷰(Yaw 0°, Pitch 38°): 절벽과 길이 가로축에 놓여 계단 톱니가 줄어든다. PROVISIONAL(확정 아님).</summary>
            Level,

            /// <summary>E 약비대칭 쿼터뷰(Yaw 18°, Pitch 38°): 수평에 가까우면서 옆면이 조금 보인다. PROVISIONAL(확정 아님).</summary>
            Oblique,
        }

        /// <summary>구도 후보 개수(F7 순환 길이).</summary>
        public const int CameraShotCount = 5;

        /// <summary>구도 후보의 카메라 피치(도).</summary>
        public static float PitchOf(CameraShot shot)
        {
            switch (shot)
            {
                case CameraShot.Open:
                    return 42f;
                case CameraShot.Level:
                case CameraShot.Oblique:
                    return 38f;
                default:
                    return 30f;
            }
        }

        /// <summary>구도 후보의 화면 반높이(월드 단위).</summary>
        public static float HalfHeightOf(CameraShot shot)
        {
            switch (shot)
            {
                case CameraShot.Wide:
                    return 10.7f;
                case CameraShot.Open:
                    return 9.0f;
                case CameraShot.Level:
                case CameraShot.Oblique:
                    return 7.2f;
                default:
                    return 6.4f;
            }
        }

        /// <summary>구도 후보의 방위각(도). 45가 기본.</summary>
        public static float YawOf(CameraShot shot)
        {
            switch (shot)
            {
                case CameraShot.Level:
                    return 0f;
                case CameraShot.Oblique:
                    return 18f;
                default:
                    return 45f;
            }
        }

        /// <summary>따뜻한 햇빛 색. PROVISIONAL(확정 아님).</summary>
        public static readonly Color SunColor = new(1.00f, 0.95f, 0.84f);

        /// <summary>햇빛 세기.</summary>
        public const float SunIntensity = 1.25f;

        /// <summary>햇빛이 닿는 면 색 보정(따뜻함).</summary>
        public static readonly Color HighlightTint = new(1.06f, 1.03f, 0.94f);

        /// <summary>그늘 면 색 보정(서늘함).</summary>
        public static readonly Color ShadowTint = new(0.74f, 0.82f, 0.95f);

        // ── 초원 시안 v3(Graytail 분위기) ── 모두 PROVISIONAL(확정 아님)

        /// <summary>v3 햇빛 색(약간 따뜻하고 채도를 누른 빛).</summary>
        public static readonly Color V3SunColor = new(1.00f, 0.93f, 0.80f);

        /// <summary>v3 햇빛 세기(노출을 v2보다 낮춘다).</summary>
        public const float V3SunIntensity = 1.05f;

        /// <summary>v3 햇빛이 닿는 면 색 보정(채도를 눌렀다).</summary>
        public static readonly Color V3HighlightTint = new(1.08f, 0.99f, 0.82f);

        /// <summary>v3 그늘 면 색 보정. 명도 약 0.50(요구 0.45~0.55).</summary>
        public static readonly Color V3ShadeTint = new(0.44f, 0.50f, 0.58f);

        /// <summary>v3 하늘(배경) 색.</summary>
        public static readonly Color V3Sky = new(0.55f, 0.63f, 0.67f);

        /// <summary>구름 그림자 안의 햇빛 비율(0 = 완전한 그늘).</summary>
        public const float CloudShadeShare = 0.10f;

        /// <summary>구름 그림자 한 칸 크기의 역수(월드 1당). 0.055 → 지름 약 18 월드의 덩어리.</summary>
        public const float CloudScale = 0.06f;

        /// <summary>구름이 흐르는 속도(노이즈 좌표/초).</summary>
        public const float CloudSpeed = 0.012f;

        /// <summary>구름 문턱: 아래는 그늘, 위는 햇빛(사이는 부드럽게). PROVISIONAL(확정 아님): 2026-12-14 그늘이 화면을 덮는 비율을 줄이려 낮춤.</summary>
        public const float CloudLow = 0.38f;

        /// <summary>구름 문턱 위쪽.</summary>
        public const float CloudHigh = 0.50f;

        /// <summary>두툼한 절벽 단 높이(블록, 1블록 = 0.5 월드). 3 = 1.5 월드(캐릭터 키 정도).</summary>
        public const int TerraceStepBlocks = 3;

        // 걸어 오르내리는 비탈 통로(+Y 면, 상세 블록). 평지(원래 높이 0)에서 동쪽 고원(+4)으로 1블록씩 오르는 계단이다.
        public const int RampMinU = 296;
        public const int RampMaxU = 315;
        public const int RampMinV = 2050;
        public const int RampMaxV = 2064;

        /// <summary>통로가 이어 주는 두 단의 원래 높이 차(시드 12345 구역 실측: 평지 → 고원 +4).</summary>
        public const int RampRawRise = 4;

        /// <summary>랜턴(국소 광원) 기둥 면 좌표 (u, v). 길가·통로 곁·고원 위.</summary>
        public static readonly Vector2Int[] Lanterns =
        {
            new(286, 2052),
            new(250, 2082),
            new(330, 2070),
        };

        /// <summary>랜턴 점광원 색(따뜻한 주황).</summary>
        public static readonly Color LanternColor = new(1.00f, 0.60f, 0.26f);

        /// <summary>랜턴 점광원 세기.</summary>
        public const float LanternIntensity = 2.4f;

        /// <summary>랜턴 점광원 반경(월드).</summary>
        public const float LanternRange = 9.0f;

        /// <summary>HUD 활성 시 비네트 세기(요구 0.35~0.45).</summary>
        public const float V3Vignette = 0.40f;
    }
}
