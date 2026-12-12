using System.Collections.Generic;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 스프라이트에서 실제로 칠해진 칸의 범위. 원화마다 여백이 달라 프레임 크기만으로는 발밑과 가운데를 맞출 수 없다.
    /// 단위는 월드이고 기준점은 스프라이트 피벗이다.
    /// </summary>
    public readonly struct SpriteFootprint
    {
        // PROVISIONAL(확정 아님): GradeOutlineSprites 와 같은 불투명 기준.
        private const float OpaqueAlpha = 0.1f;

        private static readonly Dictionary<int, SpriteFootprint> Cache = new();

        private SpriteFootprint(float bottom, float centerX, float width)
        {
            Bottom = bottom;
            CenterX = centerX;
            Width = width;
        }

        /// <summary>피벗에서 가장 아래 칸 밑변까지(아래쪽이 음수).</summary>
        public float Bottom { get; }

        /// <summary>피벗에서 칠해진 범위의 가로 가운데까지.</summary>
        public float CenterX { get; }

        /// <summary>칠해진 범위의 가로 폭.</summary>
        public float Width { get; }

        /// <summary><paramref name="sprite"/> 의 범위. 처음 한 번만 픽셀을 읽는다.</summary>
        public static SpriteFootprint Of(Sprite sprite)
        {
            int key = sprite.GetInstanceID();
            if (!Cache.TryGetValue(key, out SpriteFootprint footprint))
            {
                footprint = Measure(sprite);
                Cache[key] = footprint;
            }

            return footprint;
        }

        private static SpriteFootprint Measure(Sprite sprite)
        {
            Color[] pixels = PixelDisintegration.ReadSprite(sprite, out int width, out int height);
            int left = width;
            int right = -1;
            int bottom = height;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a < OpaqueAlpha)
                {
                    continue;
                }

                left = Mathf.Min(left, i % width);
                right = Mathf.Max(right, i % width);
                bottom = Mathf.Min(bottom, i / width);
            }

            if (right < 0)
            {
                return default;
            }

            float unit = 1f / sprite.pixelsPerUnit;
            return new SpriteFootprint(
                (bottom - sprite.pivot.y) * unit,
                (((left + right + 1) * 0.5f) - sprite.pivot.x) * unit,
                (right + 1 - left) * unit);
        }
    }
}
