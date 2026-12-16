using System.Collections.Generic;
using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 상태이상·시너지 칸에 쓰는 9x9 도트 아이콘 모음. 그림 파일이 아직 없어 코드의 도트 도안으로 만들고,
    /// 도안 둘레에 어두운 외곽선 한 줄을 자동으로 둘러 11x11 텍스처로 쓴다(최근접 보간, 정수 배율).
    /// 도안 글자: <c>#</c> 기본색, <c>w</c> 밝은 색, <c>x</c> 어두운 색, <c>.</c> 빈 곳.
    /// PROVISIONAL(확정 아님): 도안 모양과 색은 시험값이며 대표 스타일·팔레트가 정해지면 교체한다.
    /// </summary>
    public static class HudGlyphs
    {
        /// <summary>도안 한 변의 도트 수(외곽선 포함 텍스처는 2 더 크다).</summary>
        public const int GlyphSize = 9;

        /// <summary>외곽선까지 포함한 텍스처 한 변의 도트 수.</summary>
        public const int TextureSize = GlyphSize + 2;

        private static readonly Color OutlineColor = new(0.04f, 0.05f, 0.09f, 1f);

        private static readonly Dictionary<string, Glyph> Glyphs = new()
        {
            ["화상"] = new Glyph(
                new Color(1f, 0.55f, 0.18f),
                "....#....", "...##....", "...###...", "..####.#.", ".#######.", ".###w###.", ".##www##.", "..#www#..", "...###..."),
            ["젖음"] = new Glyph(
                new Color(0.38f, 0.68f, 1f),
                "....#....", "....#....", "...###...", "...###...", "..#####..", ".###w###.", ".##w####.", ".#######.", "..#####.."),
            ["동결"] = new Glyph(
                new Color(0.72f, 0.92f, 1f),
                "....#....", ".#..#..#.", "..#.#.#..", "...###...", "#########", "...###...", "..#.#.#..", ".#..#..#.", "....#...."),
            ["둔화"] = new Glyph(
                new Color(0.66f, 0.72f, 0.92f),
                ".#######.", "..#####..", "...###...", "....#....", ".........", ".#######.", "..#####..", "...###...", "....#...."),
            ["보호막"] = new Glyph(
                new Color(0.45f, 0.84f, 1f),
                ".#######.", ".#wwwww#.", ".#wwwww#.", ".#wwwww#.", ".#wwwww#.", "..#www#..", "..#www#..", "...#w#...", "....#...."),
            ["미끄러짐"] = new Glyph(
                new Color(0.72f, 0.92f, 1f),
                ".........", ".##..##..", "#..##..#.", ".........", ".##..##..", "#..##..#.", ".........", ".##..##..", "#..##..#."),
            ["비틀거림"] = new Glyph(
                new Color(1f, 0.85f, 0.35f),
                ".#.....#.", "###...###", ".#..#..#.", "...###...", "..#####..", "...###...", ".#..#..#.", "###...###", ".#.....#."),
            ["고정"] = new Glyph(
                new Color(0.78f, 0.62f, 0.42f),
                "...###...", "..#...#..", "..#...#..", ".#######.", ".#######.", ".###x###.", ".###x###.", ".#######.", ".#######."),
            ["중독"] = new Glyph(
                new Color(0.6f, 0.86f, 0.34f),
                "..#####..", ".#######.", "##.###.##", "#########", ".###.###.", "..#####..", "...#.#...", "...#.#...", "..##.##.."),
            ["방전"] = new Glyph(
                new Color(1f, 0.92f, 0.4f),
                "....###..", "...###...", "..###....", ".#######.", "....###..", "...###...", "..##.....", ".##......", ".#......."),

        // 군계 시너지 열 아이콘(디렉터 결정 2026-12-16). 키는 "biome-" + 군계 id. PROVISIONAL(확정 아님): 모양과 색.
        ["biome-grass"] = new Glyph(
            new Color(0.66f, 0.92f, 0.34f),
            "#...#...#", "##..#..##", "#w#.#.#w#", ".#######.", ".#######.", "x#######x", "xxxxxxxxx", "xxxxxxxxx", "........."),
        ["biome-forest"] = new Glyph(
            new Color(0.30f, 0.78f, 0.46f),
            "....#....", "...###...", "..#####..", ".###w###.", "..#####..", ".#######.", "#########", "....x....", "....x...."),
        ["biome-snow"] = new Glyph(
            new Color(0.86f, 0.94f, 1f),
            "..###....", ".#####.#.", "#######..", "#w#####..", "#########", ".........", "#...#...#", "..#...#..", "#...#...#"),
        ["biome-ice"] = new Glyph(
            new Color(0.5f, 0.86f, 1f),
            "....#....", "...#w#...", "..#www#..", "..#www#..", ".#######.", ".#######.", "..#####..", "...###...", "....#...."),
        ["biome-volcano"] = new Glyph(
            new Color(1f, 0.5f, 0.25f),
            "..#...#..", ".#.#.#.#.", "....w....", "...###...", "..#www#..", "..#####..", ".#######.", "#########", "xxxxxxxxx"),
        ["biome-lake"] = new Glyph(
            new Color(0.36f, 0.62f, 1f),
            ".........", "..##..##.", ".#..##..#", "#........", ".........", "..##..##.", ".#..##..#", "#........", "........."),
        ["biome-desert"] = new Glyph(
            new Color(0.96f, 0.8f, 0.5f),
            "....#....", "#...#..#.", "#..w#..#.", "#..##..#.", "##.##.##.", ".#####.#.", "...##....", "...##....", "#########"),
        ["biome-crystal"] = new Glyph(
            new Color(0.72f, 0.52f, 1f),
            "...#.#...", "...#w#...", "..##w##..", ".###w###.", ".#######.", "#########", ".#######.", "..#####..", "...###..."),
        ["biome-mushroom"] = new Glyph(
            new Color(1f, 0.52f, 0.68f),
            "..#####..", ".#w###w#.", "#########", "#w#####w#", "#########", "...www...", "...www...", "...www...", "...www..."),
        };

        private static readonly Dictionary<string, Texture2D> Textures = new();

        /// <summary>도안이 있는 용어인가.</summary>
        public static bool Has(string term)
        {
            return term != null && Glyphs.ContainsKey(term);
        }

        /// <summary>용어의 대표색(도안이 없으면 흰색).</summary>
        public static Color ColorOf(string term)
        {
            return Has(term) ? Glyphs[term].Color : Color.white;
        }

        /// <summary>
        /// <paramref name="room"/> 가운데에 아이콘을 정수 배율로 그린다. 도안이 없으면 용어 첫 글자로 대신한다.
        /// </summary>
        public static void Draw(Rect room, string term, GUIStyle fallbackStyle, bool dropShadow = false, float alpha = 1f)
        {
            Texture2D texture = TextureOf(term);
            Color saved = GUI.color;
            if (texture == null)
            {
                GUI.color = HudFade.Tint(Color.white);
                if (!string.IsNullOrEmpty(term))
                {
                    GUI.Label(room, term.Substring(0, 1), fallbackStyle);
                }

                GUI.color = saved;
                return;
            }

            int factor = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(room.width, room.height) / TextureSize));
            float size = TextureSize * factor;
            var rect = new Rect(Mathf.Round(room.center.x - (size * 0.5f)), Mathf.Round(room.center.y - (size * 0.5f)), size, size);
            if (dropShadow)
            {
                // 바탕 없이도 밝은 바닥 위에서 읽히도록 도트 한 칸만큼 아래로 어두운 실루엣을 깐다.
                GUI.color = HudFade.Tint(new Color(0f, 0f, 0f, 0.5f * alpha));
                GUI.DrawTexture(new Rect(rect.x, rect.y + factor, size, size), texture, ScaleMode.StretchToFill);
            }

            GUI.color = HudFade.Tint(new Color(1f, 1f, 1f, alpha));
            GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill);
            GUI.color = saved;
        }

        private static Texture2D TextureOf(string term)
        {
            if (term == null || !Glyphs.TryGetValue(term, out Glyph glyph))
            {
                return null;
            }

            if (Textures.TryGetValue(term, out Texture2D cached) && cached != null)
            {
                return cached;
            }

            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = $"HudGlyph_{term}",
                hideFlags = HideFlags.HideAndDontSave,
            };
            var pixels = new Color[TextureSize * TextureSize];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.clear;
            }

            for (int y = 0; y < GlyphSize; y++)
            {
                string row = glyph.Rows[y];
                for (int x = 0; x < GlyphSize; x++)
                {
                    Color color = ColorFor(row[x], glyph.Color);
                    if (color.a > 0f)
                    {
                        // 도안 윗줄이 텍스처 위쪽이므로 y 를 뒤집는다.
                        pixels[((TextureSize - 2 - y) * TextureSize) + x + 1] = color;
                    }
                }
            }

            AddOutline(pixels);
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            Textures[term] = texture;
            return texture;
        }

        private static Color ColorFor(char mark, Color baseColor)
        {
            switch (mark)
            {
                case '#':
                    return baseColor;
                case 'w':
                    return Color.Lerp(baseColor, Color.white, 0.55f);
                case 'x':
                    return Color.Lerp(baseColor, Color.black, 0.45f);
                default:
                    return Color.clear;
            }
        }

        private static void AddOutline(Color[] pixels)
        {
            var edge = new bool[pixels.Length];
            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    if (pixels[(y * TextureSize) + x].a > 0f)
                    {
                        continue;
                    }

                    edge[(y * TextureSize) + x] = Touches(pixels, x - 1, y) || Touches(pixels, x + 1, y) || Touches(pixels, x, y - 1) || Touches(pixels, x, y + 1);
                }
            }

            for (int i = 0; i < pixels.Length; i++)
            {
                if (edge[i])
                {
                    pixels[i] = OutlineColor;
                }
            }
        }

        private static bool Touches(Color[] pixels, int x, int y)
        {
            return x >= 0 && y >= 0 && x < TextureSize && y < TextureSize && pixels[(y * TextureSize) + x].a > 0f;
        }

        private readonly struct Glyph
        {
            public Glyph(Color color, params string[] rows)
            {
                Color = color;
                Rows = rows;
            }

            public Color Color { get; }

            public string[] Rows { get; }
        }
    }
}
