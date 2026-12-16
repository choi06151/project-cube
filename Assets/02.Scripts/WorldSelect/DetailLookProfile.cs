using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 탐험 화면(상세 지면)의 모습 설정: 군계별 재질 묶음·셰이더·조명 색·초원 배치·랜턴 등. 탐험 화면이 실제로 쓰는 룩이다.
    /// 03.Art 의 탐험 룩 컨트롤러가 채워 <see cref="SlotExplorer.SetLookProfile"/> 로 넣는다. null 이면 기본 URP 재질로 그린다.
    /// 2026-12-13 정리: 이전 이름은 GrasslandComparisonOverride(초원 비교 구간용 시안 설정)였다. 범위(MinU~MaxV)는 면 전체로 쓴다.
    /// PROVISIONAL(확정 아님): 개별 수치는 시험값이다.
    /// </summary>
    public sealed class DetailLookProfile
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

        /// <summary>선택적 복셀 전용 셰이더. null 이면 기본 URP/Lit 을 유지한다.</summary>
        public Shader CustomShader { get; set; }

        /// <summary>동굴 진입 시 위 지형을 넓게 비우고 외곽만 반투명 실루엣으로 남기는 지붕 셰이더. null 이면 기본 반투명 재질을 쓴다.</summary>
        public Shader RoofGhostShader { get; set; }

        /// <summary>
        /// true 이면 초원 시안 v2(사각 도트): 옆면 칸당 타일, 풀 처마 옆면, 직육면체 덩어리 나무·바위·풀·꽃을 쓴다.
        /// 구역(<see cref="Contains"/>) 안의 초원 군계 열에만 적용된다. PROVISIONAL(확정 아님): 비교 후보.
        /// </summary>
        public bool Meadow { get; set; }

        /// <summary>풀 처마가 있는 흙 옆면 텍스처(<see cref="Meadow"/>).</summary>
        public Texture2D GrassSideTexture { get; set; }

        /// <summary>나무껍질 텍스처(<see cref="Meadow"/>).</summary>
        public Texture2D BarkTexture { get; set; }

        /// <summary>잎 텍스처(<see cref="Meadow"/>).</summary>
        public Texture2D LeafTexture { get; set; }

        /// <summary>윗면 큐브 격자 하이라이트 강도(0 = 없음). PROVISIONAL(확정 아님).</summary>
        public float TopEdgeHighlight { get; set; }

        /// <summary>햇빛이 닿는 면의 색 보정(따뜻함). null 이면 셰이더 기본값. PROVISIONAL(확정 아님).</summary>
        public Color? HighlightTint { get; set; }

        /// <summary>그늘 면의 색 보정(서늘함). null 이면 셰이더 기본값. PROVISIONAL(확정 아님).</summary>
        public Color? ShadowTint { get; set; }

        /// <summary>이 반경(상세 블록) 안에는 새 군집 장식을 놓지 않아 시작 지점 주변을 비운다. 0 이면 끈다.</summary>
        public int ClearRadius { get; set; }

        /// <summary>비운 지점의 면 좌표 u.</summary>
        public int ClearU { get; set; }

        /// <summary>비운 지점의 면 좌표 v.</summary>
        public int ClearV { get; set; }

        /// <summary>고도 틴트 기준 월드 Y 높이.</summary>
        public float BaseWorldHeight { get; set; } = 191f;

        /// <summary>
        /// null 이 아니면 이 법선의 면에서만 구역이 적용된다(이웃 면은 면 좌표가 겹쳐도 영향받지 않는다).
        /// </summary>
        public Int3? FaceNormal { get; set; }

        /// <summary>
        /// true 이면 초원 시안 v3(Graytail 분위기): <see cref="Meadow"/> 의 구역 규칙 위에 구름 그림자·국소 광원 셰이더, 두툼한 절벽 단,
        /// 2D 도트 빌보드 소품, 접지 그림자, 랜턴을 쓴다. PROVISIONAL(확정 아님): 비교 후보.
        /// </summary>
        public bool Graytail { get; set; }

        /// <summary>
        /// true 이면 <see cref="Graytail"/> 의 초원 열을 빈터·나무 그늘·턱 아래로 나눠 바닥과 식생을 다르게 놓는다.
        /// false 면 이전 배치(전후 비교용). PROVISIONAL(확정 아님).
        /// </summary>
        public bool MeadowPlaces { get; set; }

        /// <summary>
        /// true 이면 <see cref="MeadowPlaces"/> 를 쓰는 초원의 턱 벽·디딤면에 잔디·흙·돌 구간을 입힌다. 높이·충돌은 그대로다.
        /// false 면 이전 모습(전후 비교용). PROVISIONAL(확정 아님).
        /// </summary>
        public bool MeadowLedges { get; set; }

        /// <summary>true 이면 대표 환경 모델(초원 나무·화산 현무암 기둥)을 새 모양으로 그린다. false 면 이전 모양(전후 비교용). PROVISIONAL(확정 아님).</summary>
        public bool ShapedLandmarks { get; set; }

        /// <summary>true 이면 새 모양 나무의 수관을 잎 빌보드 대신 3D 복셀 잎 덩어리로 그린다(그림자·광원 가림용). PROVISIONAL(확정 아님).</summary>
        public bool VoxelCrowns { get; set; }

        /// <summary>
        /// 시안 재질·소품·빌보드를 입힐 군계. 기본은 초원이며 시안 v3 는 서 있는 군계로 바꾼다(그 군계의 열에만 적용, 이웃 군계 열은 기존 모습).
        /// PROVISIONAL(확정 아님).
        /// </summary>
        public BiomeKind LookBiome { get; set; } = BiomeKind.Grass;

        /// <summary>
        /// 군계 번호(<see cref="BiomeKind"/> 정수값)별 재질 묶음. null 이 아니면 <see cref="Graytail"/> 가 열마다 그 열 군계의 묶음을 써서
        /// 서 있는 군계가 바뀌어도 슬롯 경계 양쪽이 같은 방식으로 이어진다. 비어 있는 항목은 이 객체의 단일 재질을 쓴다.
        /// </summary>
        public BiomeLookSet[] BiomeLooks { get; set; }

        /// <summary>이 설정을 복사하고 재질 여섯 장·틴트만 한 군계 묶음으로 바꾼 설정.</summary>
        public DetailLookProfile ForBiome(BiomeLookSet look)
        {
            var copy = (DetailLookProfile)MemberwiseClone();
            copy.GrassTexture = look.Grass;
            copy.GrassSideTexture = look.GrassSide;
            copy.DirtTexture = look.Dirt;
            copy.StoneTexture = look.Stone;
            copy.BarkTexture = look.Bark;
            copy.LeafTexture = look.Leaf;
            copy.HighlightTint = look.HighlightTint;
            copy.ShadowTint = look.ShadowTint;
            return copy;
        }

        /// <summary>구역 안 초원 열의 높이를 두툼한 단으로 묶는 규칙(<see cref="Graytail"/>). null 이면 원본 높이.</summary>
        public TerraceHeights Terrace { get; set; }

        /// <summary>2D 도트 빌보드용 컷아웃 재질(<see cref="Graytail"/>).</summary>
        public Material BillboardMaterial { get; set; }

        /// <summary>접지 그림자용 알파 재질(<see cref="Graytail"/>).</summary>
        public Material ShadowDecalMaterial { get; set; }

        /// <summary>랜턴 기둥을 세울 면 좌표(u, v).</summary>
        public Vector2Int[] Lanterns { get; set; }

        /// <summary>평지 큰 패치 색 변화 강도(0~1).</summary>
        public float PatchStrength { get; set; }

        /// <summary>절벽 윗모서리 다크 라인 강도(0~1).</summary>
        public float LipStrength { get; set; }

        /// <summary>처마 아래 음영 강도(0~1).</summary>
        public float OverhangAO { get; set; } = 0.55f;

        /// <summary>벽·바닥 접선 접촉 음영 강도(0~1).</summary>
        public float ContactAO { get; set; } = 0.62f;

        /// <summary>열 (u, v) 가 비교 구간 안에 있고, 지정한 면이면 그 면인지 반환한다.</summary>
        public bool ContainsOnFace(Int3 face, int u, int v)
        {
            return Contains(u, v) && (!FaceNormal.HasValue || FaceNormal.Value.Equals(face));
        }

        /// <summary>열 (u, v) 가 비교 구간 안에 있는지 반환한다(면 구분 없음).</summary>
        public bool Contains(int u, int v)
        {
            return u >= MinU && u <= MaxU && v >= MinV && v <= MaxV;
        }
    }
}
