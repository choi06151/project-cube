using System.Collections.Generic;
using CUBE.Loot;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 등급선을 입힌 표시 스프라이트 캐시. 원본 프레임·등급·팔레트 색마다 처음 쓸 때 한 번 만들고 계속 재사용한다.
    /// 원본 그림 둘레에 사방 1도트 여백을 더하고(선이 프레임 끝에서 잘리지 않게) 기존 피벗과 월드 크기를 그대로 둔다.
    /// 만든 스프라이트·텍스처는 이 캐시가 소유한다. 쓰는 쪽(바닥 무기·상자)은 개별로 지우지 않는다.
    /// </summary>
    public static class GradeOutlineSprites
    {
        // PROVISIONAL(확정 아님): 이 알파 이상을 원화의 불투명 칸으로 본다.
        private const float OpaqueAlpha = 0.1f;

        private static readonly Dictionary<(int Source, int Color), Sprite> Outlined = new();
        private static readonly Dictionary<(int Texture, float PixelsPerUnit), Sprite> Plain = new();

        /// <summary>
        /// 바닥 무기 표시 스프라이트. <paramref name="previewGrade"/> 가 있으면 그 등급으로(작업장 견본),
        /// 없으면 <see cref="ItemGradeCatalog"/> 의 등급으로 칠한다. 등급이 없으면 원본을 그대로 돌려준다.
        /// </summary>
        public static Sprite ForWeapon(Sprite source, string weaponId, ItemGrade? previewGrade = null)
        {
            if (source == null)
            {
                return null;
            }

            if (previewGrade.HasValue)
            {
                return Outline(source, previewGrade.Value);
            }

            return ItemGradeCatalog.TryGetWeaponGrade(weaponId, out ItemGrade grade) ? Outline(source, grade) : source;
        }

        /// <summary>
        /// 텍스처 한 장(상자 보상 아이콘)의 표시 스프라이트. 피벗은 가운데. <paramref name="grade"/> 가 없으면 선 없이 만든다.
        /// </summary>
        public static Sprite ForTexture(Texture2D texture, float pixelsPerUnit, ItemGrade? grade)
        {
            if (texture == null)
            {
                return null;
            }

            (int, float) key = (texture.GetInstanceID(), pixelsPerUnit);
            if (!Plain.TryGetValue(key, out Sprite plain) || plain == null)
            {
                texture.filterMode = FilterMode.Point;
                plain = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
                plain.hideFlags = HideFlags.DontUnloadUnusedAsset;
                Plain[key] = plain;
            }

            return grade.HasValue ? Outline(plain, grade.Value) : plain;
        }

        /// <summary><paramref name="source"/> 에 <paramref name="grade"/> 색 1도트 바깥선을 입힌 스프라이트.</summary>
        public static Sprite Outline(Sprite source, ItemGrade grade)
        {
            Color32 color = GradePalette.ColorOf(grade);
            (int, int) key = (source.GetInstanceID(), (color.r << 24) | (color.g << 16) | (color.b << 8) | color.a);
            if (Outlined.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Sprite built = Build(source, color);
            Outlined[key] = built;
            return built;
        }

        private static Sprite Build(Sprite source, Color32 color)
        {
            // 원화 PNG 는 읽기 불가(isReadable 0)·sRGB 로 임포트되어 있어 PixelDisintegration.ReadSprite 가 GPU 로 복사해 읽는다.
            Color[] pixels = PixelDisintegration.ReadSprite(source, out int width, out int height);
            var opaque = new bool[pixels.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                opaque[i] = pixels[i].a >= OpaqueAlpha;
            }

            bool[] outline = GradeOutlineMask.Build(opaque, width, height);
            int paddedWidth = width + 2;
            int paddedHeight = height + 2;
            var output = new Color32[paddedWidth * paddedHeight];
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = outline[i] ? color : new Color32(0, 0, 0, 0);
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color pixel = pixels[(y * width) + x];
                    if (pixel.a > 0f)
                    {
                        output[((y + 1) * paddedWidth) + x + 1] = pixel;
                    }
                }
            }

            var texture = new Texture2D(paddedWidth, paddedHeight, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = $"{source.name}_grade",
                hideFlags = HideFlags.DontUnloadUnusedAsset,
            };
            texture.SetPixels32(output);
            texture.Apply(false, true);

            // 원본 피벗 칸에서 여백 1칸만큼 밀린 자리가 새 피벗이다. 픽셀당 유닛이 같으므로 원화의 월드 크기는 그대로다.
            var pivot = new Vector2((source.pivot.x + 1f) / paddedWidth, (source.pivot.y + 1f) / paddedHeight);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, paddedWidth, paddedHeight), pivot, source.pixelsPerUnit);
            sprite.name = texture.name;
            sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return sprite;
        }
    }
}
