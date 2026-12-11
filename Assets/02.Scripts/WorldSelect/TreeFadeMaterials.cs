using System.Collections.Generic;
using UnityEngine;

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

        private static readonly Dictionary<Material, Material> Prepasses = new();
        private static readonly Dictionary<Material, Material> Colors = new();

        /// <summary>원본 재질의 사본을 돌려준다.</summary>
        public static Material For(Material source, Mode mode)
        {
            Dictionary<Material, Material> cache = mode == Mode.Prepass ? Prepasses : Colors;
            if (!cache.TryGetValue(source, out Material copy) || copy == null)
            {
                copy = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                cache[source] = copy;
            }

            copy.CopyPropertiesFromMaterial(source);
            if (mode == Mode.Prepass)
            {
                copy.SetFloat("_ColorMask", 0f);
                copy.SetFloat("_ZWrite", 1f);
                copy.SetFloat("_SrcBlend", 1f);
                copy.SetFloat("_DstBlend", 0f);
                copy.SetFloat("_FadeBlend", 0f);
                copy.SetFloat("_FadeAlpha", 1f);
                copy.renderQueue = PrepassQueue;
            }
            else
            {
                // SrcAlpha, OneMinusSrcAlpha / RGB 만 쓴다(알파는 플레이어 표식이라 건드리지 않는다).
                copy.SetFloat("_SrcBlend", 5f);
                copy.SetFloat("_DstBlend", 10f);
                copy.SetFloat("_ZWrite", 0f);
                copy.SetFloat("_ColorMask", 14f);
                copy.SetFloat("_OffsetFactor", -1f);
                copy.SetFloat("_OffsetUnits", -1f);
                copy.SetFloat("_FadeBlend", 1f);
                copy.renderQueue = ColorQueue;
            }

            return copy;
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
