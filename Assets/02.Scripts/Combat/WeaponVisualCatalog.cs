using System.Collections.Generic;
using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 주무기 54종의 아이콘과 효과 색 조회.
    /// `Resources/Weapons/<id>` PNG가 있으면(다른 Orca 워크스페이스가 생성한 픽셀 에셋 포함) 그대로 쓰고,
    /// 없으면 프로토타입용 16×16 단색 도트 실루엣 아이콘을 런타임 생성한다.
    /// </summary>
    public static class WeaponVisualCatalog
    {
        /// <summary>무기 원화와 효과 도형의 도트 크기. 플레이어 시트와 같다.</summary>
        public const float PixelsPerUnit = 28f;

        private static readonly Dictionary<string, Sprite> IconCache = new();
        private static readonly Dictionary<string, Color> Colors = new()
        {
            ["W001"] = new Color(0.58f, 0.58f, 0.62f, 1f),
            ["W002"] = new Color(0.58f, 0.42f, 0.26f, 1f),
            ["W003"] = new Color(0.74f, 0.60f, 0.40f, 1f),
            ["W004"] = new Color(0.78f, 0.82f, 0.88f, 1f),
            ["W005"] = new Color(0.42f, 0.44f, 0.48f, 1f),
            ["W006"] = new Color(0.36f, 0.62f, 0.82f, 1f),
            ["W007"] = new Color(0.48f, 0.56f, 0.72f, 1f),
            ["W008"] = new Color(0.90f, 0.94f, 1.00f, 1f),
            ["W009"] = new Color(0.92f, 0.86f, 0.72f, 1f),
            ["W010"] = new Color(0.91f, 0.77f, 0.36f, 1f),
            ["W011"] = new Color(0.44f, 0.66f, 0.91f, 1f),
            ["W012"] = new Color(0.94f, 0.85f, 0.63f, 1f),
            ["W013"] = new Color(1.00f, 0.60f, 0.24f, 1f),
            ["W014"] = new Color(0.72f, 0.91f, 0.38f, 1f),
            ["W015"] = new Color(0.73f, 0.54f, 0.35f, 1f),
            ["W016"] = new Color(0.75f, 0.48f, 0.24f, 1f),
            ["W017"] = new Color(1.00f, 0.82f, 0.29f, 1f),
            ["W018"] = new Color(0.85f, 0.77f, 0.60f, 1f),
            ["W019"] = new Color(0.85f, 0.71f, 0.42f, 1f),
            ["W020"] = new Color(0.81f, 0.88f, 0.93f, 1f),
            ["W021"] = new Color(0.95f, 0.78f, 0.82f, 1f),
            ["W022"] = new Color(0.56f, 0.82f, 1.00f, 1f),
            ["W023"] = new Color(0.87f, 0.95f, 1.00f, 1f),
            ["W024"] = new Color(0.75f, 0.94f, 1.00f, 1f),
            ["W025"] = new Color(0.50f, 0.82f, 0.96f, 1f),
            ["W026"] = new Color(0.66f, 0.85f, 0.94f, 1f),
            ["W027"] = new Color(0.42f, 0.76f, 0.94f, 1f),
            ["W028"] = new Color(0.71f, 0.86f, 1.00f, 1f),
            ["W029"] = new Color(0.38f, 0.90f, 0.88f, 1f),
            ["W030"] = new Color(0.90f, 0.82f, 0.69f, 1f),
            ["W031"] = new Color(1.00f, 0.35f, 0.24f, 1f),
            ["W032"] = new Color(0.60f, 0.53f, 0.85f, 1f),
            ["W033"] = new Color(1.00f, 0.54f, 0.17f, 1f),
            ["W034"] = new Color(1.00f, 0.48f, 0.14f, 1f),
            ["W035"] = new Color(0.88f, 0.77f, 0.54f, 1f),
            ["W036"] = new Color(0.53f, 0.72f, 0.86f, 1f),
            ["W037"] = new Color(0.27f, 0.78f, 0.85f, 1f),
            ["W038"] = new Color(0.62f, 0.91f, 0.93f, 1f),
            ["W039"] = new Color(1.00f, 0.71f, 0.28f, 1f),
            ["W040"] = new Color(0.88f, 0.67f, 0.41f, 1f),
            ["W041"] = new Color(0.88f, 0.48f, 0.24f, 1f),
            ["W042"] = new Color(1.00f, 0.83f, 0.35f, 1f),
            ["W043"] = new Color(0.95f, 0.69f, 0.19f, 1f),
            ["W044"] = new Color(1.00f, 0.81f, 0.40f, 1f),
            ["W045"] = new Color(0.55f, 0.78f, 0.96f, 1f),
            ["W046"] = new Color(0.62f, 0.83f, 0.91f, 1f),
            ["W047"] = new Color(0.34f, 0.82f, 0.80f, 1f),
            ["W048"] = new Color(0.56f, 0.71f, 1.00f, 1f),
            ["W049"] = new Color(0.60f, 0.49f, 1.00f, 1f),
            ["W050"] = new Color(0.94f, 0.54f, 0.36f, 1f),
            ["W051"] = new Color(0.37f, 0.94f, 0.75f, 1f),
            ["W052"] = new Color(0.94f, 0.86f, 0.72f, 1f),
            ["W053"] = new Color(0.71f, 0.53f, 0.94f, 1f),
            ["W054"] = new Color(0.94f, 0.90f, 1.00f, 1f),
        };

        public static Color ColorOf(Weapon weapon)
        {
            if (weapon != null && Colors.TryGetValue(weapon.Id, out Color color))
            {
                return color;
            }

            return new Color(0.8f, 0.8f, 0.8f, 1f);
        }

        public static Sprite IconOf(Weapon weapon, Sprite branchFallback = null)
        {
            if (weapon == null || weapon == Weapon.BareHands)
            {
                return null;
            }

            if (IconCache.TryGetValue(weapon.Id, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Texture2D tex = Resources.Load<Texture2D>($"Weapons/{weapon.Id}");
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                Sprite loaded = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), PixelsPerUnit);
                IconCache[weapon.Id] = loaded;
                return loaded;
            }

            if (weapon.Id == "W002" && branchFallback != null)
            {
                IconCache[weapon.Id] = branchFallback;
                return branchFallback;
            }

            Sprite generated = BuildPlaceholderIcon(weapon);
            IconCache[weapon.Id] = generated;
            return generated;
        }

        private static Sprite BuildPlaceholderIcon(Weapon weapon)
        {
            const int Size = 16;
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            Color fill = ColorOf(weapon);
            Color outline = Color.Lerp(fill, Color.black, 0.65f);
            Color clear = new Color(0f, 0f, 0f, 0f);
            var pixels = new Color[Size * Size];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = clear;
            }

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    bool inside = weapon.AttackKind == WeaponAttackKind.Throw
                        ? ((x - 7.5f) * (x - 7.5f)) + ((y - 7.5f) * (y - 7.5f)) <= 24f
                        : Mathf.Abs(x - y) <= 2 && x >= 2 && x <= 13 && y >= 2 && y <= 13;
                    if (inside)
                    {
                        pixels[(y * Size) + x] = fill;
                    }
                }
            }

            for (int y = 1; y < Size - 1; y++)
            {
                for (int x = 1; x < Size - 1; x++)
                {
                    if (pixels[(y * Size) + x].a > 0f)
                    {
                        continue;
                    }

                    if (pixels[((y - 1) * Size) + x].a > 0f || pixels[((y + 1) * Size) + x].a > 0f
                        || pixels[(y * Size) + x - 1].a > 0f || pixels[(y * Size) + x + 1].a > 0f)
                    {
                        pixels[(y * Size) + x] = outline;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), PixelsPerUnit);
        }
    }
}
