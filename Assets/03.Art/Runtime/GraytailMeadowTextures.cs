using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 초원 시안 v3(Graytail 분위기)용 재질 텍스처를 코드로 만든다. 모두 16x16 Point 타일(타일 한 장 = 월드 1.0).
    /// 평지 윗면은 색 덩어리 없이 한 색면 + 드문 한 칸 얼룩만 쓰고(큰 패치 변화는 셰이더가 월드 좌표로 한다),
    /// 옆면은 위쪽에 들쭉날쭉한 풀 처마와 어두운 도트 경계선을 그린다. 색은 채도를 눌러 가라앉힌 어시 톤이다.
    /// PROVISIONAL(확정 아님): 대표 스타일 채택 전 비교 후보이며 에셋 파일을 만들지 않는다.
    /// </summary>
    public static class GraytailMeadowTextures
    {
        /// <summary>타일 한 변의 텍셀 수.</summary>
        public const int TileTexels = 16;

        // PROVISIONAL(확정 아님): 색은 모두 시험값(올리브·세이지 풀, 깊은 황토 흙, 웜그레이 슬레이트, 짙은 껍질).
        private static readonly Color[] GrassTones = { C(0.42f, 0.50f, 0.30f), C(0.46f, 0.54f, 0.33f), C(0.37f, 0.45f, 0.27f) };
        private static readonly Color GrassRimDark = C(0.20f, 0.25f, 0.15f);
        private static readonly Color[] DirtTones = { C(0.46f, 0.34f, 0.26f), C(0.52f, 0.39f, 0.29f), C(0.38f, 0.28f, 0.22f) };
        private static readonly Color DirtPebble = C(0.50f, 0.46f, 0.42f);
        private static readonly Color[] StoneTones = { C(0.50f, 0.49f, 0.50f), C(0.57f, 0.55f, 0.54f), C(0.42f, 0.42f, 0.45f) };
        private static readonly Color Moss = C(0.36f, 0.44f, 0.28f);
        private static readonly Color[] BarkTones = { C(0.35f, 0.28f, 0.23f), C(0.42f, 0.34f, 0.28f), C(0.28f, 0.22f, 0.19f) };
        private static readonly Color[] LeafTones = { C(0.26f, 0.37f, 0.23f), C(0.31f, 0.43f, 0.26f), C(0.20f, 0.30f, 0.20f) };

        /// <summary>풀 윗면: 한 색면 + 드문 한 칸 얼룩. 체스판·덩어리 반복이 없다.</summary>
        public static Texture2D Grass()
        {
            return Build("Graytail_Grass", (x, y) =>
            {
                int roll = Hash(x, y, 91) % 100;
                return roll < 5 ? GrassTones[1] : roll < 10 ? GrassTones[2] : GrassTones[0];
            });
        }

        /// <summary>풀 옆면(위 사분면 사용): 위 2텍셀 풀 처마 + 한 줄 짙은 경계선 + 흙 층.</summary>
        public static Texture2D GrassSide()
        {
            return Build("Graytail_GrassSide", (x, y) =>
            {
                int jag = Hash(x, 0, 17) % 3;
                if (y == 0)
                {
                    return jag == 0 ? GrassTones[1] : GrassTones[0];
                }

                if (y == 1)
                {
                    return jag == 1 ? GrassRimDark : GrassTones[2];
                }

                if (y == 2)
                {
                    // 처마 바로 아래 어두운 경계선(들쭉날쭉: 일부 칸은 풀이 한 줄 더 처진다).
                    return jag == 2 ? GrassTones[2] : GrassRimDark;
                }

                return DirtLayer(x, y);
            });
        }

        /// <summary>흙 옆면: 가로 층 + 드문 자갈.</summary>
        public static Texture2D Dirt()
        {
            return Build("Graytail_Dirt", DirtLayer);
        }

        /// <summary>바위·절벽 깊은 곳: 웜그레이 큰 면 + 드문 이끼 칸.</summary>
        public static Texture2D Stone()
        {
            return Build("Graytail_Stone", (x, y) =>
            {
                int hash = Hash(x / 4, y / 3, 37) % 100;
                int fleck = Hash(x, y, 63) % 100;
                if (fleck < 7)
                {
                    return Moss;
                }

                return hash < 55 ? StoneTones[0] : hash < 80 ? StoneTones[1] : StoneTones[2];
            });
        }

        /// <summary>나무껍질: 세로 줄 + 아래쪽 이끼.</summary>
        public static Texture2D Bark()
        {
            return Build("Graytail_Bark", (x, y) =>
            {
                int column = x / 2;
                int run = (y + (column * 5)) / 6;
                int hash = Hash(column, run, 53);
                if (y > 11 && hash % 3 == 0)
                {
                    return Moss;
                }

                return BarkTones[hash % 5 == 0 ? 1 : hash % 4 == 0 ? 2 : 0];
            });
        }

        /// <summary>수관 심(3D 덩어리) 잎: 어두운 톤 얼룩.</summary>
        public static Texture2D Leaf()
        {
            return Build("Graytail_Leaf", (x, y) =>
            {
                int hash = Hash(x / 3, y / 3, 71) % 100;
                return hash < 50 ? LeafTones[0] : hash < 75 ? LeafTones[1] : LeafTones[2];
            });
        }

        private static Color DirtLayer(int x, int y)
        {
            int row = y / 2;
            int run = x / 5;
            int hash = Hash(run, row, 23);
            if (Hash(x, y, 29) % 100 < 4)
            {
                return DirtPebble;
            }

            return DirtTones[hash % 4 == 0 ? 1 : hash % 3 == 0 ? 2 : 0];
        }

        private static Texture2D Build(string name, System.Func<int, int, Color> pixelAtTopLeft)
        {
            var texture = new Texture2D(TileTexels, TileTexels, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                anisoLevel = 0,
            };

            var pixels = new Color[TileTexels * TileTexels];
            for (int y = 0; y < TileTexels; y++)
            {
                for (int x = 0; x < TileTexels; x++)
                {
                    pixels[((TileTexels - 1 - y) * TileTexels) + x] = pixelAtTopLeft(x, y);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static int Hash(int a, int b, int seed)
        {
            unchecked
            {
                uint h = ((uint)a * 73856093u) ^ ((uint)b * 19349663u) ^ ((uint)seed * 83492791u);
                h ^= h >> 13;
                h *= 0x85EBCA6Bu;
                h ^= h >> 16;
                return (int)(h & 0x7fffffffu);
            }
        }

        private static Color C(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }
    }
}
