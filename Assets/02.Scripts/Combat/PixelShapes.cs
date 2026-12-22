using System;
using System.Collections.Generic;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>무기 효과에 쓰는 흰 도트 도형(원판·고리·부채꼴·촉)을 만들어 캐시한다. 색은 그리는 쪽이 입힌다.</summary>
    public static class PixelShapes
    {
        private const int RadiusStep = 3;

        private static readonly Dictionary<(string Shape, int Radius, int Angle), Sprite> Cache = new();

        /// <summary>가장자리가 또렷한 옅은 원판.</summary>
        public static Sprite Disc(float radius)
        {
            return Round("disc", radius, 0, (x, y, r) =>
            {
                float d = Mathf.Sqrt((x * x) + (y * y));
                return d > r ? 0f : d > r - 1.6f ? 0.8f : 0.22f;
            });
        }

        /// <summary>가운데가 밝고 바깥으로 갈수록 점으로 흩어지는 빛.</summary>
        public static Sprite Glow(float radius)
        {
            return Round("glow", radius, 0, (x, y, r) =>
            {
                float t = 1f - (Mathf.Sqrt((x * x) + (y * y)) / r);

                // 두 칸 체커로 단계를 섞어 도트 그림처럼 번지게 한다.
                float threshold = ((Mathf.FloorToInt(x) + Mathf.FloorToInt(y)) & 1) == 0 ? 0f : 0.12f;
                return t <= threshold * 0.7f ? 0f : t > 0.62f + threshold ? 0.6f : t > 0.3f + threshold ? 0.38f : 0.18f;
            });
        }

        /// <summary>속이 빈 고리.</summary>
        public static Sprite Ring(float radius, int thickness = 3)
        {
            return Round("ring", radius, thickness, (x, y, r) =>
            {
                float d = Mathf.Sqrt((x * x) + (y * y));
                return d > r || d < r - thickness ? 0f : 0.9f;
            });
        }

        /// <summary>위쪽(+y)으로 벌어진 부채꼴. 끝날이 밝고 안쪽은 비친다.</summary>
        public static Sprite Fan(float radius, float halfAngle)
        {
            int angle = Mathf.RoundToInt(halfAngle);
            return Round("fan", radius, angle, (x, y, r) =>
            {
                float d = Mathf.Sqrt((x * x) + (y * y));
                if (d > r || Mathf.Abs(Mathf.Atan2(x, y) * Mathf.Rad2Deg) > angle)
                {
                    return 0f;
                }

                float t = d / r;
                return t > 0.93f ? 0.95f : t > 0.8f ? 0.5f : t > 0.45f ? 0.22f : 0f;
            });
        }

        /// <summary>가로로 긴 촉(파편·화살).</summary>
        public static Sprite Bolt(int length, int width)
        {
            return Drawn("bolt", length, width, length, width, (x, y) =>
            {
                float half = width * 0.5f;
                float reach = (length * 0.5f) - Mathf.Abs(y - half) - 0.5f;
                float dx = x - (length * 0.5f);
                return dx <= reach && dx >= -length * 0.5f + Mathf.Abs(y - half) ? 1f : 0f;
            });
        }

        /// <summary>테두리가 어두운 둥근 덩어리(말불 미끼).</summary>
        public static Sprite Ball(int size)
        {
            return Drawn("ball", size, 0, size, size, (x, y) =>
            {
                float half = size * 0.5f;
                return new Vector2(x - half, y - half).magnitude <= half ? 1f : 0f;
            });
        }

        /// <summary>바깥 띠가 옅고 안쪽이 짙은 두 단계 바닥 그림자. 번지는 가장자리 없이 칸으로 끊어진다.</summary>
        public static Sprite Plinth(int size)
        {
            return Drawn("plinth", size, 0, size, size, (x, y) =>
            {
                float half = size * 0.5f;
                float d = new Vector2(x - half, y - half).magnitude / half;
                return d <= 0.58f ? 1f : d <= 1f ? 0.45f : 0f;
            });
        }

        /// <summary>한 칸짜리 흰 점. 늘려서 선으로 쓴다.</summary>
        public static Sprite Dot() => Drawn("dot", 1, 1, 1, 1, (_, _) => 1f);

        private static Sprite Round(string shape, float radius, int angle, Func<float, float, float, float> alphaAt)
        {
            int pixels = Mathf.Max(RadiusStep, Mathf.RoundToInt(radius * WeaponVisualCatalog.PixelsPerUnit / RadiusStep) * RadiusStep);
            return Drawn(shape, pixels, angle, pixels * 2, pixels * 2, (x, y) => alphaAt(x - pixels, y - pixels, pixels));
        }

        private static Sprite Drawn(string shape, int size, int variant, int width, int height, Func<float, float, float> alphaAt)
        {
            var key = (shape, size, variant);
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[(y * width) + x] = new Color(1f, 1f, 1f, alphaAt(x + 0.5f, y + 0.5f));
                }
            }

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = $"{shape}-{size}-{variant}",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(pixels);
            texture.Apply();
            Sprite sprite = Sprite.Create(
                texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), WeaponVisualCatalog.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            Cache[key] = sprite;
            return sprite;
        }
    }
}
