using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 진화·각성한 무기 원화를 아주 조금 바꾼다. 크기와 쥐는 자리가 그대로이도록 원화 안쪽 도트만 칠한다.
    /// 진화: 바깥 테두리를 짙은 파랑으로, 그 안쪽 한 줄을 살짝 밝게. 각성: 테두리를 짙은 금색으로, 안쪽 줄을 금빛으로, 끝에 반짝이.
    /// 테두리는 어두운 색을 유지해 실루엣이 흐려지지 않게 한다.
    /// </summary>
    public static class WeaponStageArt
    {
        // PROVISIONAL(확정 아님): 색과 물들이는 정도.
        private const float RimTint = 0.75f;
        private const float OutlineLuminance = 0.4f;
        private const float EvolvedInnerTint = 0.2f;
        private const float AwakenedInnerTint = 0.3f;
        private static readonly Color EvolvedRim = new(0.12f, 0.36f, 0.66f, 1f);
        private static readonly Color EvolvedInner = new(0.75f, 0.9f, 1f, 1f);
        private static readonly Color AwakenedRim = new(0.55f, 0.32f, 0.04f, 1f);
        private static readonly Color AwakenedInner = new(1f, 0.9f, 0.5f, 1f);
        private static readonly Color Sparkle = new(1f, 0.98f, 0.85f, 1f);

        // 끝 도트 기준 반짝이 자리(아래 줄부터 세는 좌표).
        private static readonly Vector2Int[] SparkleOffsets = { new(1, 1), new(-2, 1), new(1, -2) };

        /// <summary>
        /// 단계에 맞게 칠한 새 도트 배열. <paramref name="pixels"/> 는 아래 줄부터 읽은 배열이다(<see cref="Texture2D.GetPixels()"/> 순서).
        /// </summary>
        public static Color[] Apply(Color[] pixels, int width, int height, WeaponStage stage)
        {
            var result = (Color[])pixels.Clone();
            if (stage == WeaponStage.Base)
            {
                return result;
            }

            bool awakened = stage == WeaponStage.Awakened;
            Color rim = awakened ? AwakenedRim : EvolvedRim;
            Color inner = awakened ? AwakenedInner : EvolvedInner;
            float innerTint = awakened ? AwakenedInnerTint : EvolvedInnerTint;
            int tipX = -1;
            int tipY = -1;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (!IsSolid(pixels, width, height, x, y))
                    {
                        continue;
                    }

                    int i = (y * width) + x;
                    Color source = pixels[i];
                    // 어두운 외곽선만 물들인다. 밝은 장식선(불꽃 줄기 등)은 원래 색을 지킨다.
                    if (IsRim(pixels, width, height, x, y) && Luminance(source) < OutlineLuminance)
                    {
                        result[i] = Keep(source, Color.Lerp(source, rim, RimTint));
                    }
                    else if (!IsRim(pixels, width, height, x, y) && (IsRim(pixels, width, height, x - 1, y) || IsRim(pixels, width, height, x + 1, y)
                        || IsRim(pixels, width, height, x, y - 1) || IsRim(pixels, width, height, x, y + 1)))
                    {
                        result[i] = Keep(source, Color.Lerp(source, inner, innerTint));
                    }

                    // 오른쪽 위로 가장 먼 도트를 끝으로 본다(원화는 대부분 끝이 오른쪽 위를 향한다).
                    if (tipX < 0 || x + y > tipX + tipY)
                    {
                        tipX = x;
                        tipY = y;
                    }
                }
            }

            if (awakened && tipX >= 0)
            {
                foreach (Vector2Int offset in SparkleOffsets)
                {
                    int x = tipX + offset.x;
                    int y = tipY + offset.y;
                    if (x >= 0 && y >= 0 && x < width && y < height && !IsSolid(pixels, width, height, x, y))
                    {
                        result[(y * width) + x] = Sparkle;
                    }
                }
            }

            return result;
        }

        private static bool IsSolid(Color[] pixels, int width, int height, int x, int y)
        {
            return x >= 0 && y >= 0 && x < width && y < height && pixels[(y * width) + x].a >= 0.5f;
        }

        private static bool IsRim(Color[] pixels, int width, int height, int x, int y)
        {
            return IsSolid(pixels, width, height, x, y)
                && (!IsSolid(pixels, width, height, x - 1, y) || !IsSolid(pixels, width, height, x + 1, y)
                    || !IsSolid(pixels, width, height, x, y - 1) || !IsSolid(pixels, width, height, x, y + 1));
        }

        private static float Luminance(Color c) => (0.299f * c.r) + (0.587f * c.g) + (0.114f * c.b);

        private static Color Keep(Color source, Color tinted) => new(tinted.r, tinted.g, tinted.b, source.a);
    }
}
