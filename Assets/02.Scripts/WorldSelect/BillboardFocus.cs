using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 빌보드 필드(<see cref="MeadowBillboardField"/>)가 매 프레임 읽는 플레이어·날씨 상태. 탐험 화면(<see cref="SlotExplorer"/>)이 하나를 갖고
    /// 그 화면의 모든 빌보드 필드가 같이 읽는다. 전에는 정적 전역이라 플레이 모드를 다시 켜도 지난 판의 값이 남을 수 있었다.
    /// </summary>
    public sealed class BillboardFocus
    {
        /// <summary>돌풍 세기 배율(맑음 1, 비 1.4, 폭풍 2.2 등). WeatherView 가 날씨에 맞춰 넣는다.</summary>
        public float GustScale { get; set; } = 1f;

        /// <summary>풀 무리 바람 흔들림을 켜고 끈다(시안 v3 전용 연출).</summary>
        public bool WindEnabled { get; set; } = true;

        /// <summary>플레이어 몸통 중심(월드). 나무가 플레이어를 가리는지 볼 때 쓴다. 없으면 발 위치를 쓴다.</summary>
        public Vector3? HeroChest { get; set; }

        /// <summary>카메라 쪽(화면에서 플레이어 발보다 아래에 밑동이 있는) 나무도 반투명하게 할지. PROVISIONAL(확정 아님).</summary>
        public bool ForegroundFade { get; set; } = true;

        /// <summary>플레이어 몸 크기(월드). 가림 판정 여유로 쓴다.</summary>
        public float HeroHeight { get; set; }

        /// <summary>플레이어 발 위치(월드). 이 값이 있으면 가리는 빌보드를 비운다.</summary>
        public Vector3? FadeTarget { get; set; }

        /// <summary>
        /// 점프로 지면에서 뜬 만큼(월드 벡터, 실제 위치 - 지면 기준 위치). 가림 판정은 플레이어가 땅에 선 것처럼 재야
        /// 점프할 때 나무가 같이 비었다 찼다 하지 않는다(사용자 제보 2026-12-15).
        /// </summary>
        public Vector3 AirLift { get; set; }
    }
}
