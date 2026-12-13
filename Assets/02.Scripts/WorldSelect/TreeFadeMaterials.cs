using System.Collections.Generic;
using CUBE.Shared;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 나무 통째 반투명용 재질 사본. 원본 재질의 속성을 그대로 복사하고 렌더 상태만 바꾼다(원본은 건드리지 않는다).
    /// 사본은 반투명이 시작될 때마다 원본 속성을 다시 복사해, 재질이 바뀌어도 어긋나지 않는다.
    /// </summary>
    public static class TreeFadeMaterials
    {
        /// <summary>사본 종류.</summary>
        public enum Mode
        {
            /// <summary>색 없이 깊이만 쓴다. 플레이어 스프라이트 뒤에 그려져 플레이어를 지우지 않는다.</summary>
            Prepass,

            /// <summary>알파 블렌딩으로 색을 입힌다. 깊이는 쓰지 않고, 선기록된 가장 앞 면에서만 그려진다.</summary>
            Color,
        }

        // 깊이 선기록 큐: 플레이어 스프라이트(AlphaTest-10) 뒤, 반투명 큐 앞. PROVISIONAL(확정 아님).
        private const int PrepassQueue = 2460;
        private const int ColorQueue = 3000;

        private static readonly int FadeAlphaId = Shader.PropertyToID("_FadeAlpha");
        private static readonly int ColorMaskId = Shader.PropertyToID("_ColorMask");

        private static readonly Dictionary<Material, Material> Prepasses = new();
        private static readonly Dictionary<Material, Material> Colors = new();

        private static readonly List<Material> DeadKeys = new();

        private static void PruneDestroyed(Dictionary<Material, Material> cache)
        {
            DeadKeys.Clear();
            foreach (KeyValuePair<Material, Material> pair in cache)
            {
                if (pair.Key == null)
                {
                    DeadKeys.Add(pair.Key);
                    if (pair.Value != null)
                    {
                        Object.Destroy(pair.Value);
                    }
                }
            }

            foreach (Material key in DeadKeys)
            {
                cache.Remove(key);
            }
        }

        /// <summary>농도 속성이 따로 있는 시안 셰이더인가. 아니면 URP Lit 으로 보고 바탕색 알파를 농도로 쓴다.</summary>
        public static bool HasFadeAlpha(Material material)
        {
            return material.HasProperty(FadeAlphaId);
        }

        /// <summary>원본 재질의 사본을 돌려준다.</summary>
        public static Material For(Material source, Mode mode)
        {
            Dictionary<Material, Material> cache = mode == Mode.Prepass ? Prepasses : Colors;
            if (!cache.TryGetValue(source, out Material copy) || copy == null)
            {
                // 새 사본을 만들 때(드묾) 원본이 지워진 항목의 사본을 함께 정리한다. 슬롯을 나올 때마다 원본 재질이 지워지므로 그대로 두면 사본이 쌓인다.
                PruneDestroyed(cache);
                copy = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                cache[source] = copy;
            }

            copy.CopyPropertiesFromMaterial(source);
            // 시안 셰이더(지형·잎 빌보드)는 색 마스크가 있고 URP Lit 에는 없다.
            if (!source.HasProperty(ColorMaskId))
            {
                ConfigureLit(copy, mode);
                return copy;
            }

            if (mode == Mode.Prepass)
            {
                copy.SetFloat("_ColorMask", 0f);
                copy.SetFloat(ShaderIds.ZWrite, 1f);
                copy.SetFloat(ShaderIds.SrcBlend, 1f);
                copy.SetFloat(ShaderIds.DstBlend, 0f);
                copy.SetFloat("_FadeBlend", 0f);
                copy.SetFloat("_FadeAlpha", 1f);
                copy.renderQueue = PrepassQueue;
            }
            else
            {
                // SrcAlpha, OneMinusSrcAlpha / RGB 만 쓴다(알파는 플레이어 표식이라 건드리지 않는다).
                copy.SetFloat(ShaderIds.SrcBlend, 5f);
                copy.SetFloat(ShaderIds.DstBlend, 10f);
                copy.SetFloat(ShaderIds.ZWrite, 0f);
                copy.SetFloat("_ColorMask", 14f);
                copy.SetFloat("_OffsetFactor", -1f);
                copy.SetFloat("_OffsetUnits", -1f);
                copy.SetFloat("_FadeBlend", 1f);
                copy.renderQueue = ColorQueue;
            }

            return copy;
        }

        // URP Lit 에는 색 마스크가 없어, 선기록은 "새 색 0 + 있던 색 1" 블렌딩으로 색을 남기지 않는다.
        // 알파는 두 단계 모두 있던 값을 지킨다(플레이어 표식).
        private static void ConfigureLit(Material copy, Mode mode)
        {
            bool color = mode == Mode.Color;
            copy.SetFloat(ShaderIds.SrcBlend, (float)(color ? BlendMode.SrcAlpha : BlendMode.Zero));
            copy.SetFloat(ShaderIds.DstBlend, (float)(color ? BlendMode.OneMinusSrcAlpha : BlendMode.One));
            copy.SetFloat("_SrcBlendAlpha", (float)BlendMode.Zero);
            copy.SetFloat("_DstBlendAlpha", (float)BlendMode.One);
            copy.SetFloat(ShaderIds.ZWrite, color ? 0f : 1f);
            if (color)
            {
                copy.SetFloat(ShaderIds.Surface, 1f);
                copy.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }

            copy.renderQueue = color ? ColorQueue : PrepassQueue;
        }

        /// <summary>원본 재질 배열의 사본 배열.</summary>
        public static Material[] ForMeshes(Material[] sources, Mode mode)
        {
            var result = new Material[sources.Length];
            for (int i = 0; i < sources.Length; i++)
            {
                result[i] = For(sources[i], mode);
            }

            return result;
        }
    }
}
