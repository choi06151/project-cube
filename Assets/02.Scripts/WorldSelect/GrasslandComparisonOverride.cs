using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 비교용 초원 한 구간에만 파스텔 KUBIKOS 재질과 촘촘한 지형 단차를 시험 적용하기 위한 선택적 설정.
    /// 기본 탐험에서는 null 이며 다른 군계·전체 월드 해상도에는 영향을 주지 않는다.
    /// PROVISIONAL(확정 아님): 대표 스타일 채택 전 비교 후보.
    /// </summary>
    public sealed class GrasslandComparisonOverride
    {
        /// <summary>비교 구간 최소 u(상세 블록 좌표).</summary>
        public int MinU { get; set; }

        /// <summary>비교 구간 최대 u(상세 블록 좌표).</summary>
        public int MaxU { get; set; }

        /// <summary>비교 구간 최소 v(상세 블록 좌표).</summary>
        public int MinV { get; set; }

        /// <summary>비교 구간 최대 v(상세 블록 좌표).</summary>
        public int MaxV { get; set; }

        /// <summary>KUBIKOS 풀 원본에서 파생한 파스텔 픽셀 텍스처.</summary>
        public Texture2D GrassTexture { get; set; }

        /// <summary>KUBIKOS 흙 원본에서 파생한 파스텔 픽셀 텍스처.</summary>
        public Texture2D DirtTexture { get; set; }

        /// <summary>KUBIKOS 바위 원본에서 파생한 파스텔 픽셀 텍스처.</summary>
        public Texture2D StoneTexture { get; set; }

        /// <summary>텍스처 1타일이 차지하는 월드 길이(단차 세분화 전후로 픽셀 크기 고정).</summary>
        public float TileWorldSize { get; set; } = 4f;

        /// <summary>true 이면 경사와 절벽 턱을 2x2·반칸 높이 단차로 세분화한다.</summary>
        public bool FinerSteps { get; set; }

        /// <summary>선택적 복셀 전용 셰이더. null 이면 기본 URP/Lit 을 유지한다.</summary>
        public Shader CustomShader { get; set; }

        /// <summary>
        /// 바닥 소품(꽃·풀·돌·바위·덤불·통나무)의 크기 배율. 1 = 기존 크기.
        /// PROVISIONAL(확정 아님): Graytail 시안에서 큐브 한 변(몸의 약 2/3) 기준으로 소품을 줄이는 시험값.
        /// </summary>
        public float PropSizeFactor { get; set; } = 1f;

        /// <summary>고도 틴트 기준 월드 Y 높이.</summary>
        public float BaseWorldHeight { get; set; } = 191f;

        /// <summary>열 (u, v) 가 비교 구간 안에 있는지 반환한다.</summary>
        public bool Contains(int u, int v)
        {
            return u >= MinU && u <= MaxU && v >= MinV && v <= MaxV;
        }
    }
}
