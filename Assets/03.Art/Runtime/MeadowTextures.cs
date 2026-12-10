using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 초원 시안 v2(사각·굵은 도트)용 재질 텍스처를 코드로 만든다. 모두 16x16 Point 타일이며 색 얼룩은 4~5텍셀 덩어리 소수(3톤)만 쓴다.
    /// 타일 한 장 = 월드 1.0(큐브 한 변). 옆면 재질은 타일의 한 사분면(8x8)을 칸 하나(0.5)에 붙여 윗면과 도트 크기를 맞춘다.
    /// PROVISIONAL(확정 아님): 대표 스타일 채택 전 비교 후보이며 에셋 파일을 만들지 않는다.
    /// </summary>
    public static class MeadowTextures
    {
        /// <summary>타일 한 변의 텍셀 수.</summary>
        public const int TileTexels = 16;

        // PROVISIONAL(확정 아님): 색은 모두 시험값.
        private static readonly Color[] GrassTones = { C(0.54f, 0.77f, 0.36f), C(0.60f, 0.82f, 0.40f), C(0.49f, 0.72f, 0.34f) };
        private static readonly Color[] DirtTones = { C(0.68f, 0.53f, 0.38f), C(0.74f, 0.58f, 0.42f), C(0.61f, 0.47f, 0.35f) };
        private static readonly Color[] StoneTones = { C(0.62f, 0.62f, 0.70f), C(0.68f, 0.68f, 0.75f), C(0.55f, 0.55f, 0.64f) };
        private static readonly Color[] BarkTones = { C(0.50f, 0.43f, 0.37f), C(0.57f, 0.49f, 0.42f), C(0.42f, 0.36f, 0.32f) };
        private static readonly Color[] LeafTones = { C(0.35f, 0.62f, 0.34f), C(0.42f, 0.70f, 0.38f), C(0.28f, 0.53f, 0.31f) };

        /// <summary>풀 윗면: 4텍셀 덩어리 얼룩.</summary>
        public static Texture2D Grass()
        {
            return Build("Meadow_Grass", (x, y) => Clump(GrassTones, x, y, 4, 4, 11, 0.74f, 0.14f));
        }

        /// <summary>풀 옆면: 위 2텍셀은 풀 처마(들쭉날쭉 한 줄 더), 아래는 흙 층. 칸 하나에 위쪽 사분면을 쓴다.</summary>
        public static Texture2D GrassSide()
        {
            return Build("Meadow_GrassSide", (x, y) =>
            {
                if (y < 2)
                {
                    return GrassTones[y == 0 ? 1 : 0];
                }

                if (y == 2 && ((x / 2) + 1) % 3 != 0)
                {
                    return GrassTones[2];
                }

                return DirtLayer(x, y);
            });
        }

        /// <summary>흙 옆면: 가로 층(2텍셀 높이) 안에서 덩어리 색이 바뀐다.</summary>
        public static Texture2D Dirt()
        {
            return Build("Meadow_Dirt", DirtLayer);
        }

        /// <summary>바위·절벽 깊은 곳: 큰 면(5x4 덩어리).</summary>
        public static Texture2D Stone()
        {
            return Build("Meadow_Stone", (x, y) => Clump(StoneTones, x, y, 5, 4, 37, 0.5f, 0.28f));
        }

        /// <summary>나무껍질: 세로로 긴 2텍셀 줄.</summary>
        public static Texture2D Bark()
        {
            return Build("Meadow_Bark", (x, y) =>
            {
                int column = x / 2;
                int run = (y + (column * 5)) / 6;
                int hash = Hash(column, run, 53);
                return BarkTones[hash % 5 == 0 ? 1 : hash % 4 == 0 ? 2 : 0];
            });
        }

        /// <summary>잎: 4텍셀 덩어리 얼룩.</summary>
        public static Texture2D Leaf()
        {
            return Build("Meadow_Leaf", (x, y) => Clump(LeafTones, x, y, 4, 4, 71, 0.5f, 0.3f));
        }

        private static Color DirtLayer(int x, int y)
        {
            int row = y / 2;
            int run = x / 5;
            int hash = Hash(run, row, 23);
            return DirtTones[hash % 4 == 0 ? 1 : hash % 3 == 0 ? 2 : 0];
        }

        private static Color Clump(Color[] tones, int x, int y, int sizeX, int sizeY, int seed, float baseShare, float lightShare)
        {
            int hash = Hash(x / sizeX, y / sizeY, seed) % 100;
            float roll = hash / 100f;
            if (roll < baseShare)
            {
                return tones[0];
            }

            return roll < baseShare + lightShare ? tones[1] : tones[2];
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
                    // 텍스처는 아래쪽 행이 0이므로 위에서 센 행 번호를 뒤집어 넣는다.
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
