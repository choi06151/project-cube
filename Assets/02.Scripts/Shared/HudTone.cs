using System.Collections.Generic;
using UnityEngine;

namespace CUBE.Shared
{
    /// <summary>
    /// HUD 색감 전환(시안 v3: 저채도 다크 뮤트 팔레트). <see cref="Muted"/> 가 꺼져 있으면 모든 색·텍스처를 그대로 돌려준다.
    /// PROVISIONAL(확정 아님): 채도 감소 비율·명도·색 편향은 시험값이다.
    /// </summary>
    public static class HudTone
    {
        private const float Desaturate = 0.62f;
        private const float Darken = 0.86f;

        private static readonly Dictionary<Texture2D, Texture2D> MutedCopies = new();

        /// <summary>true 면 HUD 를 뮤트 톤으로 그린다.</summary>
        public static bool Muted { get; set; }

        /// <summary>GUI.color 에 곱해 쓰는 뮤트 색 보정(꺼져 있으면 흰색).</summary>
        public static Color Tint => Muted ? new Color(0.86f, 0.9f, 0.9f, 1f) : Color.white;

        /// <summary>색 하나를 뮤트 톤으로 바꾼다(알파는 그대로).</summary>
        public static Color Apply(Color color)
        {
            if (!Muted)
            {
                return color;
            }

            float gray = (color.r * 0.3f) + (color.g * 0.59f) + (color.b * 0.11f);
            float r = Mathf.Lerp(color.r, gray, Desaturate) * Darken;
            float g = Mathf.Lerp(color.g, gray, Desaturate) * Darken;
            float b = Mathf.Lerp(color.b, gray, Desaturate) * Darken;
            // 서늘한 남회색 쪽으로 아주 조금 기울인다.
            return new Color(r * 0.97f, g * 1.0f, b * 1.04f, color.a);
        }

        /// <summary>텍스처의 뮤트 사본(RenderTexture 로 읽어 읽기 불가 텍스처도 된다). 꺼져 있으면 원본.</summary>
        public static Texture2D Texture(Texture2D source)
        {
            if (!Muted || source == null)
            {
                return source;
            }

            if (MutedCopies.TryGetValue(source, out Texture2D cached) && cached != null)
            {
                return cached;
            }

            var target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(source, target);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = $"{source.name}_Muted" };
            copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Color32[] pixels = copy.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                Color c = Apply(pixels[i]);
                pixels[i] = new Color32((byte)(Mathf.Clamp01(c.r) * 255f), (byte)(Mathf.Clamp01(c.g) * 255f), (byte)(Mathf.Clamp01(c.b) * 255f), pixels[i].a);
            }

            copy.SetPixels32(pixels);
            copy.Apply(false, true);
            MutedCopies[source] = copy;
            return copy;
        }
    }
}
