using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원 시안 v3의 2D 도트 빌보드(나뭇잎 층·수풀·들꽃·바위 이끼 덤불)와 접지 그림자를 코드로 그린다. 에셋 파일은 만들지 않는다.
    /// 모든 스프라이트는 월드 1당 16도트(지형 텍셀과 같은 밀도)이고, 채움색보다 어두운 같은 계열 한 줄 외곽선(톤온톤)을 두른다.
    /// PROVISIONAL(확정 아님): 모양·색·크기는 시험값이다.
    /// </summary>
    public static class MeadowBillboardSprites
    {
        /// <summary>월드 1당 도트 수(지형 텍스처 16텍셀/월드 1과 같다).</summary>
        public const float PixelsPerUnit = 16f;

        private static readonly Dictionary<BiomeKind, Sprite[]> LeafCache = new();
        private static readonly Dictionary<BiomeKind, Sprite[]> TuftCache = new();
        private static readonly Dictionary<BiomeKind, Sprite[]> FlowerCache = new();
        private static readonly Dictionary<BiomeKind, Sprite[]> BushCache = new();
        private static readonly Dictionary<BiomeKind, Sprite[]> ShortTuftCache = new();
        private static readonly Dictionary<BiomeKind, Sprite[]> TallTuftCache = new();
        private static readonly Dictionary<BiomeKind, Sprite[]> FernCache = new();
        private static readonly Dictionary<BiomeKind, Sprite[]> BellCache = new();
        private static Sprite _shadowBlob;

        // 빌보드를 만들 때 쓰는 군계 색. 시안 v3 가 서 있는 군계에 맞춰 바꾼다. 기본은 초원(원본 색).
        private static BiomeKind _look = BiomeKind.Grass;

        /// <summary>지금 빌보드 색을 정하는 군계. 바꾸면 이후 만드는 스프라이트부터 그 군계 색이다.</summary>
        public static BiomeKind Look
        {
            get => _look;
            set => _look = value;
        }

        /// <summary>수관 잎 층 스프라이트(3종). 피벗 가운데.</summary>
        public static Sprite[] LeafClusters => Cached(LeafCache, BuildLeafClusters);

        /// <summary>풀 포기(3종). 피벗 아래 가운데.</summary>
        public static Sprite[] Tufts => Cached(TuftCache, BuildTufts);

        /// <summary>빈터의 짧은 잔디(3종, 높이 약 0.35 월드). 바닥색에 가까워 발과 드롭을 가리지 않는다.</summary>
        public static Sprite[] ShortTufts => Cached(ShortTuftCache, BuildShortTufts);

        /// <summary>턱 아래의 긴 풀 포기(3종, 높이 약 1.2 월드).</summary>
        public static Sprite[] TallTufts => Cached(TallTuftCache, BuildTallTufts);

        /// <summary>들꽃 다발(4색). 피벗 아래 가운데.</summary>
        public static Sprite[] Flowers => Cached(FlowerCache, BuildFlowers);

        /// <summary>절벽 모서리·바위 곁 수풀(2종). 피벗 아래 가운데.</summary>
        public static Sprite[] Bushes => Cached(BushCache, BuildBushes);

        /// <summary>숲 바닥의 고사리(3종, 부챗살로 휘는 잎). 피벗 아래 가운데.</summary>
        public static Sprite[] Ferns => Cached(FernCache, BuildFerns);

        /// <summary>숲 바닥의 방울꽃(흰색·연보라·연파랑 3색, 휘어진 줄기 끝에 늘어진 종). 피벗 아래 가운데.</summary>
        public static Sprite[] Bells => Cached(BellCache, BuildBells);

        /// <summary>부드럽고 진한 접지 그림자(바닥에 눕혀 쓴다). 피벗 가운데.</summary>
        public static Sprite ShadowBlob => _shadowBlob != null ? _shadowBlob : (_shadowBlob = BuildShadowBlob());

        // 플레이 모드를 끝내면 Unity 가 스프라이트를 파괴하지만 정적 캐시(도메인 리로드 끔)는 남는다: 살아 있는지 확인한다.
        private static Sprite[] Cached(Dictionary<BiomeKind, Sprite[]> cache, System.Func<GraytailBiomeLook, Sprite[]> build)
        {
            if (!cache.TryGetValue(_look, out Sprite[] sprites) || sprites == null || sprites.Length == 0 || sprites[0] == null)
            {
                sprites = build(GraytailBiomeLook.For(_look));
                cache[_look] = sprites;
            }

            return sprites;
        }

        private static Sprite[] BuildLeafClusters(GraytailBiomeLook look)
        {
            var result = new Sprite[3];
            for (int i = 0; i < result.Length; i++)
            {
                var canvas = new Canvas(64, 44);
                var random = new SeededRandom(1000 + (i * 37));
                int circles = 7 + i;
                for (int c = 0; c < circles; c++)
                {
                    float cx = 14f + (random.Next(36));
                    float cy = 12f + (random.Next(20));
                    float radius = 8f + random.Next(6);
                    canvas.AddEllipse(cx, cy, radius * 1.25f, radius * 0.9f);
                }

                canvas.Roughen(random, 0.22f);
                canvas.ShadeLeaves(random, look.BbDark, look.BbMid, look.BbLight, look.BbOutline);
                result[i] = canvas.ToSprite(new Vector2(0.5f, 0.5f));
            }

            return result;
        }

        private static Sprite[] BuildTufts(GraytailBiomeLook look)
        {
            var result = new Sprite[3];
            for (int i = 0; i < result.Length; i++)
            {
                var canvas = new Canvas(20, 16);
                var random = new SeededRandom(2000 + (i * 53));
                int blades = 4 + i;
                for (int b = 0; b < blades; b++)
                {
                    int x = 3 + random.Next(14);
                    int height = 6 + random.Next(8);
                    int lean = random.Next(5) - 2;
                    for (int y = 0; y < height; y++)
                    {
                        int px = x + ((lean * y) / Mathf.Max(1, height));
                        canvas.Set(px, y, 1);
                        if (y < height / 2)
                        {
                            canvas.Set(px + 1, y, 1);
                        }
                    }
                }

                if (_look == BiomeKind.Forest)
                {
                    // 숲 풀: 군계 어두운 색 + 외곽선색이라 밝은 숲 바닥에서 검은 얼룩으로 떠서(디렉터 2026-12-20) 고사리와 같이 밝힌다. PROVISIONAL.
                    canvas.ShadeBlades(random, Warm(look.BbLight, 1.1f), Warm(look.BbLight, 1.45f), Warm(look.BbLight, 1.85f), look.BbMid, 0.92f);
                }
                else
                {
                    canvas.ShadeBlades(random, look.BbDark, look.BbMid, look.BbLight, look.BbOutline);
                }

                result[i] = canvas.ToSprite(new Vector2(0.5f, 0f));
            }

            return result;
        }

        private static Sprite[] BuildShortTufts(GraytailBiomeLook look)
        {
            // 빌보드는 지면보다 햇빛 보정이 약해 같은 색이면 푸르고 어둡게 뜬다. 바닥 잔디보다 살짝 밝고 따뜻하게 맞춘다.
            return BuildGrass(5000, 18, 7, 8, 3, 4, 0.90f, Warm(look.Top[2], 1.05f), Warm(look.Top[0], 1.16f), Warm(look.Top[1], 1.18f), Warm(look.Top[2], 0.92f));
        }

        private static Sprite[] BuildTallTufts(GraytailBiomeLook look)
        {
            return BuildGrass(6000, 26, 21, 9, 9, 11, 0.80f, look.BbDark, look.BbMid, look.BbLight, look.BbDark);
        }

        private static Color Warm(Color color, float gain)
        {
            return new Color(Mathf.Clamp01(color.r * gain * 1.08f), Mathf.Clamp01(color.g * gain), Mathf.Clamp01(color.b * gain * 0.82f), 1f);
        }

        // 잎끝이 휘는 풀 포기 3종. 1도트 잎이 온통 외곽선색이 되지 않게 가장자리 어둡기를 따로 받는다.
        private static Sprite[] BuildGrass(int seed, int width, int height, int blades, int minBlade, int bladeRange, float edge, Color dark, Color mid, Color light, Color root)
        {
            var result = new Sprite[3];
            for (int i = 0; i < result.Length; i++)
            {
                var canvas = new Canvas(width, height);
                var random = new SeededRandom(seed + (i * 61));
                for (int b = 0; b < blades + i; b++)
                {
                    int x = 3 + random.Next(width - 6);
                    int tall = minBlade + random.Next(bladeRange);
                    int lean = random.Next(7) - 3;
                    for (int y = 0; y < tall; y++)
                    {
                        float t = y / (float)tall;
                        // 밑동은 가운데로 모으고 끝에서 벌어지게 해 네모난 덩어리로 보이지 않게 한다.
                        float spread = 0.55f + (0.45f * Mathf.Sqrt(t));
                        int px = Mathf.RoundToInt((width * 0.5f) + ((x - (width * 0.5f)) * spread) + (lean * t * t));
                        canvas.Set(px, y, 1);
                        if (y < tall / 3)
                        {
                            canvas.Set(px + 1, y, 1);
                        }
                    }
                }

                canvas.ShadeBlades(random, dark, mid, light, root, edge);
                result[i] = canvas.ToSprite(new Vector2(0.5f, 0f));
            }

            return result;
        }

        private static Sprite[] BuildFlowers(GraytailBiomeLook look)
        {
            Color[] petals = look.Petals;
            var result = new Sprite[petals.Length];
            for (int i = 0; i < result.Length; i++)
            {
                var canvas = new Canvas(22, 18);
                var random = new SeededRandom(3000 + (i * 71));
                int stems = 3;
                for (int s = 0; s < stems; s++)
                {
                    int x = 4 + (s * 6) + random.Next(3);
                    int top = 7 + random.Next(7);
                    for (int y = 0; y < top; y++)
                    {
                        canvas.Set(x, y, 1);
                    }

                    // 줄기 끝의 꽃(작은 십자 + 가운데). 값 2 = 꽃잎, 3 = 꽃 가운데.
                    canvas.Set(x, top, 3);
                    canvas.Set(x - 1, top, 2);
                    canvas.Set(x + 1, top, 2);
                    canvas.Set(x, top + 1, 2);
                    canvas.Set(x, top - 1, 2);
                }

                canvas.ShadeFlowers(look.BbDark, look.BbMid, petals[i], Rgb(0.90f, 0.78f, 0.45f), look.BbOutline);
                result[i] = canvas.ToSprite(new Vector2(0.5f, 0f));
            }

            return result;
        }

        // 고사리: 밑동 한 점에서 좌우로 부챗살처럼 뻗어 끝이 처지는 잎 여섯~여덟 장, 잎마다 양옆 작은 잎. 숲 퀄리티 업(2026-12-20) PROVISIONAL.
        private static Sprite[] BuildFerns(GraytailBiomeLook look)
        {
            var result = new Sprite[3];
            for (int i = 0; i < result.Length; i++)
            {
                const int Width = 26;
                const int Height = 17;
                var canvas = new Canvas(Width, Height);
                var random = new SeededRandom(7000 + (i * 47));
                int fronds = 6 + i;
                for (int f = 0; f < fronds; f++)
                {
                    float spreadT = fronds == 1 ? 0.5f : f / (float)(fronds - 1);
                    float angle = Mathf.Lerp(-72f, 72f, spreadT) + (random.Next(11) - 5);
                    float length = 8f + random.Next(6) - (Mathf.Abs(angle) * 0.03f);
                    float sin = Mathf.Sin(angle * Mathf.Deg2Rad);
                    float cos = Mathf.Cos(angle * Mathf.Deg2Rad);
                    for (int s = 0; s <= (int)length * 2; s++)
                    {
                        float t = s / (length * 2f);
                        float x = (Width * 0.5f) + (sin * t * length * 1.15f);
                        float y = (cos * t * length) - (t * t * length * 0.45f) + 1f;
                        int px = Mathf.RoundToInt(x);
                        int py = Mathf.RoundToInt(y);
                        canvas.Set(px, py, 1);
                        // 잎자루 위쪽으로는 작은 잎이 양옆에 붙는다(끝으로 갈수록 짧다).
                        if (t > 0.25f && s % 2 == 0)
                        {
                            canvas.Set(px - 1, py, 1);
                            canvas.Set(px + 1, py, 1);
                        }
                    }
                }

                // 바닥 풀보다 한 단 밝게: 어두운 색 그대로면 바닥 그늘에 묻혀 납작한 검은 얼룩으로 보인다.
                // 잎이 1~3도트라 전부 가장자리로 읽혀 어둡게 눌리니, 눌림을 줄이고 밝은 노랑 초록 바닥(숲 색 지대)에 어울리게 한층 더 밝힌다.
                canvas.ShadeBlades(random, Warm(look.BbLight, 1.1f), Warm(look.BbLight, 1.45f), Warm(look.BbLight, 1.85f), look.BbMid, 0.92f);
                result[i] = canvas.ToSprite(new Vector2(0.5f, 0f));
            }

            return result;
        }

        // 방울꽃: 휘어진 줄기 셋, 줄기 끝 가까이 늘어진 종 서너 개. 값 2 = 종, 3 = 종 입구.
        private static Sprite[] BuildBells(GraytailBiomeLook look)
        {
            Color[] petals = { Rgb(0.95f, 0.96f, 0.90f), Rgb(0.70f, 0.62f, 0.92f), Rgb(0.52f, 0.66f, 0.94f) };
            var result = new Sprite[petals.Length];
            for (int i = 0; i < result.Length; i++)
            {
                var canvas = new Canvas(22, 19);
                var random = new SeededRandom(8000 + (i * 59));
                for (int s = 0; s < 3; s++)
                {
                    int x0 = 4 + (s * 6) + random.Next(3);
                    int top = 10 + random.Next(6);
                    int lean = random.Next(2) == 0 ? 1 : -1;
                    int x = x0;
                    for (int y = 0; y < top; y++)
                    {
                        // 위로 갈수록 한쪽으로 휜다.
                        if (y > top / 2 && y % 3 == 0)
                        {
                            x += lean;
                        }

                        canvas.Set(x, y, 1);
                    }

                    // 끝 가까이 줄기 옆에 종이 매달린다.
                    int bells = 3 + random.Next(2);
                    for (int b = 0; b < bells; b++)
                    {
                        int by = top - 2 - (b * 2);
                        if (by < 4)
                        {
                            break;
                        }

                        int bx = x + (lean * (b % 2 == 0 ? 1 : -1));
                        canvas.Set(bx, by, 2);
                        canvas.Set(bx, by - 1, 2);
                        canvas.Set(bx + 1, by - 1, 2);
                        canvas.Set(bx, by - 2, 3);
                    }
                }

                canvas.ShadeFlowers(look.BbDark, look.BbMid, petals[i], Rgb(0.78f, 0.84f, 0.62f), look.BbOutline);
                result[i] = canvas.ToSprite(new Vector2(0.5f, 0f));
            }

            return result;
        }

        private static Sprite[] BuildBushes(GraytailBiomeLook look)
        {
            var result = new Sprite[2];
            for (int i = 0; i < result.Length; i++)
            {
                var canvas = new Canvas(40, 26);
                var random = new SeededRandom(4000 + (i * 29));
                for (int c = 0; c < 5; c++)
                {
                    canvas.AddEllipse(8f + random.Next(24), 7f + random.Next(8), 6f + random.Next(4), 5f + random.Next(3));
                }

                canvas.Roughen(random, 0.2f);
                canvas.ShadeLeaves(random, look.BbDark, look.BbMid, look.BbLight, look.BbOutline);
                result[i] = canvas.ToSprite(new Vector2(0.5f, 0.1f));
            }

            return result;
        }

        private static Sprite BuildShadowBlob()
        {
            const int Size = 32;
            var texture = NewTexture(Size, Size);
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float dx = (x - ((Size - 1) * 0.5f)) / (Size * 0.5f);
                    float dy = (y - ((Size - 1) * 0.5f)) / (Size * 0.5f);
                    float d = Mathf.Sqrt((dx * dx) + (dy * dy));
                    float alpha = Mathf.Clamp01(1f - d);
                    alpha = alpha * alpha * (3f - (2f * alpha));
                    pixels[(y * Size) + x] = new Color(0.05f, 0.05f, 0.09f, alpha * 0.8f);
                }
            }

            texture.SetPixels32(pixels);
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size, 0, SpriteMeshType.FullRect);
        }

        private static Texture2D NewTexture(int width, int height)
        {
            return new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave,
            };
        }

        private static Color Rgb(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }

        private sealed class SeededRandom
        {
            private uint _state;

            public SeededRandom(int seed)
            {
                _state = (uint)(seed * 2654435761u) | 1u;
            }

            public int Next(int exclusiveMax)
            {
                _state ^= _state << 13;
                _state ^= _state >> 17;
                _state ^= _state << 5;
                return (int)(_state % (uint)exclusiveMax);
            }

            public float Value()
            {
                return Next(10000) / 10000f;
            }
        }

        // 작은 도트 캔버스: 칸마다 0 = 비움, 1 = 채움(잎·줄기), 2 = 꽃잎, 3 = 꽃 가운데. 원점은 왼쪽 아래.
        private sealed class Canvas
        {
            private readonly int _width;
            private readonly int _height;
            private readonly byte[] _cells;

            public Canvas(int width, int height)
            {
                _width = width;
                _height = height;
                _cells = new byte[width * height];
            }

            public void Set(int x, int y, byte value)
            {
                if ((uint)x < _width && (uint)y < _height)
                {
                    _cells[(y * _width) + x] = value;
                }
            }

            private byte Get(int x, int y)
            {
                return (uint)x < _width && (uint)y < _height ? _cells[(y * _width) + x] : (byte)0;
            }

            public void AddEllipse(float cx, float cy, float rx, float ry)
            {
                for (int y = 0; y < _height; y++)
                {
                    for (int x = 0; x < _width; x++)
                    {
                        float dx = (x - cx) / rx;
                        float dy = (y - cy) / ry;
                        if ((dx * dx) + (dy * dy) <= 1f)
                        {
                            _cells[(y * _width) + x] = 1;
                        }
                    }
                }
            }

            // 가장자리 도트를 무작위로 깎아 들쭉날쭉한 잎 끝을 만든다.
            public void Roughen(SeededRandom random, float chance)
            {
                var copy = (byte[])_cells.Clone();
                for (int y = 0; y < _height; y++)
                {
                    for (int x = 0; x < _width; x++)
                    {
                        if (copy[(y * _width) + x] == 0)
                        {
                            continue;
                        }

                        bool edge = Neighbor(copy, x - 1, y) == 0 || Neighbor(copy, x + 1, y) == 0 || Neighbor(copy, x, y - 1) == 0 || Neighbor(copy, x, y + 1) == 0;
                        if (edge && random.Value() < chance)
                        {
                            _cells[(y * _width) + x] = 0;
                        }
                    }
                }
            }

            private byte Neighbor(byte[] cells, int x, int y)
            {
                return (uint)x < _width && (uint)y < _height ? cells[(y * _width) + x] : (byte)0;
            }

            public void ShadeLeaves(SeededRandom random, Color dark, Color mid, Color light, Color outline)
            {
                Color[] colors = new Color[_cells.Length];
                for (int y = 0; y < _height; y++)
                {
                    for (int x = 0; x < _width; x++)
                    {
                        int index = (y * _width) + x;
                        if (_cells[index] == 0)
                        {
                            continue;
                        }

                        bool edge = Get(x - 1, y) == 0 || Get(x + 1, y) == 0 || Get(x, y - 1) == 0 || Get(x, y + 1) == 0;
                        if (edge)
                        {
                            colors[index] = outline;
                            continue;
                        }

                        // 위(밝음)에서 아래(어두움)로 떨어지는 명암 + 잎 덩어리 얼룩.
                        float t = (y / (float)_height) + ((random.Value() - 0.5f) * 0.35f);
                        colors[index] = t > 0.62f ? light : t > 0.34f ? mid : dark;
                    }
                }

                _colors = colors;
            }

            public void ShadeBlades(SeededRandom random, Color dark, Color mid, Color light, Color outline, float edge = 0.62f)
            {
                Color[] colors = new Color[_cells.Length];
                for (int y = 0; y < _height; y++)
                {
                    for (int x = 0; x < _width; x++)
                    {
                        int index = (y * _width) + x;
                        if (_cells[index] == 0)
                        {
                            continue;
                        }

                        float t = y / (float)_height;
                        colors[index] = t > 0.7f ? light : t > 0.3f ? mid : dark;
                        if (y == 0)
                        {
                            colors[index] = outline;
                        }
                    }
                }

                _colors = DarkenEdges(colors, edge);
            }

            public void ShadeFlowers(Color stemDark, Color stemMid, Color petal, Color center, Color outline)
            {
                Color[] colors = new Color[_cells.Length];
                for (int y = 0; y < _height; y++)
                {
                    for (int x = 0; x < _width; x++)
                    {
                        int index = (y * _width) + x;
                        byte cell = _cells[index];
                        if (cell == 0)
                        {
                            continue;
                        }

                        colors[index] = cell == 1 ? (y < 3 ? stemDark : stemMid) : cell == 2 ? petal : center;
                    }
                }

                _colors = DarkenEdges(colors, 0.58f);
            }

            private Color[] _colors;

            // 가장자리 도트를 같은 색 계열로 어둡게 눌러 톤온톤 외곽선을 만든다(순수 검정은 쓰지 않는다).
            private Color[] DarkenEdges(Color[] colors, float factor)
            {
                var result = (Color[])colors.Clone();
                for (int y = 0; y < _height; y++)
                {
                    for (int x = 0; x < _width; x++)
                    {
                        int index = (y * _width) + x;
                        if (_cells[index] == 0)
                        {
                            continue;
                        }

                        bool edge = Get(x - 1, y) == 0 || Get(x + 1, y) == 0 || Get(x, y + 1) == 0;
                        if (edge)
                        {
                            Color c = colors[index];
                            result[index] = new Color(c.r * factor, c.g * factor * 1.02f, c.b * factor * 1.06f, 1f);
                        }
                    }
                }

                return result;
            }

            public Sprite ToSprite(Vector2 pivot)
            {
                Texture2D texture = NewTexture(_width, _height);
                var pixels = new Color32[_width * _height];
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = _cells[i] == 0 ? new Color32(0, 0, 0, 0) : (Color32)_colors[i];
                }

                texture.SetPixels32(pixels);
                texture.Apply(false, true);
                return Sprite.Create(texture, new Rect(0, 0, _width, _height), pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
        }
    }
}
