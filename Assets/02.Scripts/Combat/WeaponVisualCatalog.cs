using System;
using System.Collections.Generic;
using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 주무기 54종의 아이콘과 효과 색 조회. 색은 16px 원화의 대표색을 잰 값(import_weapons16.py)이다.
    /// `Resources/Weapons/<id>` PNG가 있으면(다른 Orca 워크스페이스가 생성한 픽셀 에셋 포함) 그대로 쓰고,
    /// 없으면 프로토타입용 16×16 단색 도트 실루엣 아이콘을 런타임 생성한다.
    /// </summary>
    public static class WeaponVisualCatalog
    {
        /// <summary>무기 원화와 효과 도형의 도트 크기. 플레이어 시트와 같다.</summary>
        public const float PixelsPerUnit = 28f;

        /// <summary>
        /// 무기 원화가 차지하는 화면 크기(32 도트 = 32/28 유닛). 16px 원화(디렉터 채택 2026-12-12)는 한 도트를 두 칸으로 그려
        /// 예전 32px 원화와 같은 크기로 보인다. PROVISIONAL(확정 아님).
        /// </summary>
        public const int IconWorldPixels = 32;

        private static readonly Dictionary<string, Sprite> IconCache = new();
        private static readonly Dictionary<string, Color> Colors = new()
        {
            ["W001"] = new Color(0.48f, 0.50f, 0.53f, 1f),
            ["W002"] = new Color(0.58f, 0.38f, 0.18f, 1f),
            ["W003"] = new Color(0.60f, 0.25f, 0.13f, 1f),
            ["W004"] = new Color(0.58f, 0.63f, 0.68f, 1f),
            ["W005"] = new Color(0.45f, 0.49f, 0.57f, 1f),
            ["W006"] = new Color(0.88f, 0.64f, 0.39f, 1f),
            ["W007"] = new Color(0.79f, 0.60f, 0.37f, 1f),
            ["W008"] = new Color(0.64f, 0.68f, 0.73f, 1f),
            ["W009"] = new Color(0.88f, 0.29f, 0.23f, 1f),
            ["W010"] = new Color(0.35f, 0.29f, 0.25f, 1f),
            ["W011"] = new Color(0.27f, 0.33f, 0.48f, 1f),
            ["W012"] = new Color(1.00f, 0.90f, 0.50f, 1f),
            ["W013"] = new Color(0.18f, 0.44f, 0.54f, 1f),
            ["W014"] = new Color(0.92f, 0.64f, 0.11f, 1f),
            ["W015"] = new Color(0.52f, 0.33f, 0.18f, 1f),
            ["W016"] = new Color(0.31f, 0.58f, 0.21f, 1f),
            ["W017"] = new Color(0.93f, 0.86f, 0.69f, 1f),
            ["W018"] = new Color(0.49f, 0.53f, 0.60f, 1f),
            ["W019"] = new Color(0.25f, 0.60f, 0.28f, 1f),
            ["W020"] = new Color(0.36f, 0.49f, 0.61f, 1f),
            ["W021"] = new Color(0.54f, 0.32f, 0.19f, 1f),
            ["W022"] = new Color(0.14f, 0.27f, 0.42f, 1f),
            ["W023"] = new Color(0.12f, 0.29f, 0.47f, 1f),
            ["W024"] = new Color(0.50f, 0.84f, 0.94f, 1f),
            ["W025"] = new Color(0.94f, 0.90f, 0.78f, 1f),
            ["W026"] = new Color(0.49f, 0.78f, 0.93f, 1f),
            ["W027"] = new Color(0.49f, 0.78f, 0.90f, 1f),
            ["W028"] = new Color(0.42f, 0.75f, 0.91f, 1f),
            ["W029"] = new Color(0.31f, 0.64f, 0.88f, 1f),
            ["W030"] = new Color(0.48f, 0.15f, 0.08f, 1f),
            ["W031"] = new Color(0.28f, 0.25f, 0.31f, 1f),
            ["W032"] = new Color(1.00f, 0.55f, 0.16f, 1f),
            ["W033"] = new Color(0.95f, 0.54f, 0.11f, 1f),
            ["W034"] = new Color(1.00f, 0.48f, 0.10f, 1f),
            ["W035"] = new Color(0.60f, 0.42f, 0.24f, 1f),
            ["W036"] = new Color(0.29f, 0.53f, 0.77f, 1f),
            ["W037"] = new Color(0.88f, 0.66f, 0.31f, 1f),
            ["W038"] = new Color(0.11f, 0.24f, 0.48f, 1f),
            ["W039"] = new Color(0.29f, 0.33f, 0.41f, 1f),
            ["W040"] = new Color(0.48f, 0.29f, 0.17f, 1f),
            ["W041"] = new Color(0.54f, 0.23f, 0.72f, 1f),
            ["W042"] = new Color(1.00f, 0.60f, 0.18f, 1f),
            ["W043"] = new Color(0.96f, 0.86f, 0.48f, 1f),
            ["W044"] = new Color(0.96f, 0.84f, 0.35f, 1f),
            ["W045"] = new Color(0.54f, 0.33f, 0.82f, 1f),
            ["W046"] = new Color(0.37f, 0.85f, 1.00f, 1f),
            ["W047"] = new Color(0.14f, 0.25f, 0.42f, 1f),
            ["W048"] = new Color(0.71f, 0.94f, 1.00f, 1f),
            ["W049"] = new Color(0.18f, 0.14f, 0.40f, 1f),
            ["W050"] = new Color(0.95f, 0.89f, 0.75f, 1f),
            ["W051"] = new Color(0.89f, 0.77f, 0.55f, 1f),
            ["W052"] = new Color(0.55f, 0.08f, 0.16f, 1f),
            ["W053"] = new Color(0.97f, 0.94f, 0.85f, 1f),
            ["W054"] = new Color(0.66f, 0.25f, 0.43f, 1f),
        };

        public static Color ColorOf(Weapon weapon)
        {
            if (weapon != null && Colors.TryGetValue(weapon.Id, out Color color))
            {
                return color;
            }

            return new Color(0.8f, 0.8f, 0.8f, 1f);
        }

        /// <summary>무기 종류의 지금 단계. 전투 세션이 판마다 채운다. 비어 있으면 모두 기본 단계로 그린다.</summary>
        public static Func<string, WeaponStage> StageLookup { get; set; }

        /// <summary>그릴 때 쓰는 단계.</summary>
        public static WeaponStage StageOf(Weapon weapon)
        {
            return weapon == null || StageLookup == null ? WeaponStage.Base : StageLookup(weapon.Id);
        }

        /// <summary>무기 아이콘. 진화·각성했으면 <see cref="WeaponStageArt"/> 로 조금 바꾼 그림이다.</summary>
        public static Sprite IconOf(Weapon weapon, Sprite branchFallback = null)
        {
            if (weapon == null || weapon == Weapon.BareHands)
            {
                return null;
            }

            WeaponStage stage = StageOf(weapon);
            Sprite plain = PlainIconOf(weapon, branchFallback);
            if (stage == WeaponStage.Base || plain == null)
            {
                return plain;
            }

            string key = $"{weapon.Id}#{stage}";
            if (IconCache.TryGetValue(key, out Sprite staged) && staged != null)
            {
                return staged;
            }

            Color[] pixels = PixelDisintegration.ReadSprite(plain, out int width, out int height);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = key,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels(WeaponStageArt.Apply(pixels, width, height, stage));
            texture.Apply();
            staged = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), plain.pixelsPerUnit);
            IconCache[key] = staged;
            return staged;
        }

        /// <summary>주무기 칸에 보이는 맨손 주먹 그림(<c>Resources/Weapons/W000</c>). 바닥 무기·회전 그림에는 쓰지 않는다. 파일이 없으면 null.</summary>
        public static Sprite BareHandsIcon()
        {
            string id = Weapon.BareHands.Id;
            if (IconCache.TryGetValue(id, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Texture2D tex = Resources.Load<Texture2D>($"Weapons/{id}");
            if (tex == null)
            {
                return null;
            }

            tex.filterMode = FilterMode.Point;
            Sprite sprite = Sprite.Create(
                tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), PixelsPerUnit * tex.width / IconWorldPixels);
            IconCache[id] = sprite;
            return sprite;
        }

        private static Sprite PlainIconOf(Weapon weapon, Sprite branchFallback)
        {
            if (IconCache.TryGetValue(weapon.Id, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Texture2D tex = Resources.Load<Texture2D>($"Weapons/{weapon.Id}");
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                Sprite loaded = Sprite.Create(
                    tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), PixelsPerUnit * tex.width / IconWorldPixels);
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
