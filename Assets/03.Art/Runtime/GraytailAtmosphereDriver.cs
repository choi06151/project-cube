using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 탐험 화면(시안 v3)의 거리 안개 전역 값과 화면 후처리의 군계별 색 보정을 매 프레임 넣는다.
    /// 군계가 바뀌면 값이 서서히 옮겨 가고, 비가 오면 화면이 한 단 어두워지고 안개가 짙어진다.
    /// PROVISIONAL(확정 아님): 안개 거리·비 보정 세기는 시험값이다.
    /// </summary>
    public sealed class GraytailAtmosphereDriver
    {
        // 기준점(플레이어 발)보다 이만큼 멀어지면 안개가 시작되고, FogRange 더 가면 최대 농도다(월드).
        private const float FogStart = 9f;
        private const float FogRange = 24f;
        // 발 높이보다 낮은 골짜기에 더하는 안개(최대 농도 비율)와 그 높이 범위(월드).
        private const float ValleyFog = 0.30f;
        private const float ValleyDepth = 3f;
        // 비가 흠뻑 올 때의 보정.
        private const float RainExposure = 0.88f;
        private const float RainSaturation = 0.80f;
        private const float RainFogBoost = 0.14f;
        private static readonly Color RainFogTint = new(0.56f, 0.60f, 0.66f, 1f);

        private static readonly int FogColorId = Shader.PropertyToID("_GtFogColor");
        private static readonly int FogAnchorId = Shader.PropertyToID("_GtFogAnchor");
        private static readonly int FogParamsId = Shader.PropertyToID("_GtFogParams");
        private static readonly int FogUpId = Shader.PropertyToID("_GtFogUp");
        private static readonly int WetnessId = Shader.PropertyToID("_GtWetness");
        private static readonly int ShadowToneId = Shader.PropertyToID("_ShadowTone");
        private static readonly int HighlightToneId = Shader.PropertyToID("_HighlightTone");
        private static readonly int SaturationId = Shader.PropertyToID("_Saturation");
        private static readonly int ContrastId = Shader.PropertyToID("_Contrast");
        private static readonly int ExposureId = Shader.PropertyToID("_Exposure");

        private readonly GraytailBiomeGrade _current = GraytailBiomeGrade.CreateWorking();
        private bool _hasCurrent;

        /// <summary>안개를 켜고 끈다(비교용). 끄면 지형 셰이더가 안개를 건너뛴다.</summary>
        public bool FogEnabled { get; set; } = true;

        /// <summary>군계 색 보정을 켜고 끈다(비교용). 끄면 초원 값(기존 후처리)을 쓴다.</summary>
        public bool GradeEnabled { get; set; } = true;

        /// <summary>서 있는 군계 쪽으로 값을 옮기고 전역 안개·후처리 재질에 넣는다.</summary>
        /// <param name="explorer">탐험자(발 위치·면 위쪽).</param>
        /// <param name="biome">서 있는 군계.</param>
        /// <param name="sky">지금 하늘(배경) 색. 안개 색으로 쓴다.</param>
        /// <param name="post">화면 후처리 재질(없으면 안개만).</param>
        /// <param name="blend">이번 프레임에 목표로 옮겨 갈 비율(0~1).</param>
        public void Tick(SlotExplorer explorer, BiomeKind biome, Color sky, Material post, float blend)
        {
            GraytailBiomeGrade target = GraytailBiomeGrade.For(GradeEnabled ? biome : BiomeKind.Grass);
            GraytailBiomeGrade.Lerp(_current, target, _hasCurrent ? blend : 1f, _current);
            _hasCurrent = true;

            float wet = Mathf.Clamp01(Shader.GetGlobalFloat(WetnessId));
            Vector3 feet = explorer.Focus;
            Vector3 up = explorer.SurfaceNormal;
            Color fogColor = Color.Lerp(sky, RainFogTint, wet * 0.5f);
            fogColor.a = Mathf.Clamp01(_current.FogStrength + (RainFogBoost * wet));
            Shader.SetGlobalColor(FogColorId, fogColor);
            Shader.SetGlobalVector(FogAnchorId, new Vector4(feet.x, feet.y, feet.z, FogEnabled ? 1f : 0f));
            Shader.SetGlobalVector(FogParamsId, new Vector4(FogStart, FogRange, ValleyFog, ValleyDepth));
            Shader.SetGlobalVector(FogUpId, new Vector4(up.x, up.y, up.z, 0f));

            if (post == null)
            {
                return;
            }

            post.SetColor(ShadowToneId, _current.ShadowTone);
            post.SetColor(HighlightToneId, _current.HighlightTone);
            post.SetFloat(SaturationId, _current.Saturation * Mathf.Lerp(1f, RainSaturation, wet));
            post.SetFloat(ContrastId, _current.Contrast);
            post.SetFloat(ExposureId, _current.Exposure * Mathf.Lerp(1f, RainExposure, wet));
        }

        /// <summary>안개를 끈다(탐험 밖, 다른 시안).</summary>
        public void Disable()
        {
            _hasCurrent = false;
            Shader.SetGlobalVector(FogAnchorId, Vector4.zero);
        }
    }
}
