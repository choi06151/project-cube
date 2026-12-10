using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// Graytail 시안용 큐브 타일 텍스처를 코드로 만든다. 한 장이 큐브 한 변(월드 1.0)이며 테두리 명암이 있어 칸 하나가 큐브로 읽힌다.
    /// PROVISIONAL(확정 아님): 대표 스타일 채택 전 비교 후보. 에셋 파일을 만들지 않는다.
    /// </summary>
    public static class GraytailCubeTextures
    {
        /// <summary>타일 한 변의 텍셀 수. PROVISIONAL(확정 아님).</summary>
        public const int TileTexels = 16;

        /// <summary>풀 윗면 타일.</summary>
        public static Texture2D Grass()
        {
            return Build("Graytail_Grass", new Color(0.56f, 0.76f, 0.42f), 0.07f, 0.13f, 0.20f, 11, false);
        }

        /// <summary>흙 옆면 타일. 가로 지층이 보인다.</summary>
        public static Texture2D Dirt()
        {
            return Build("Graytail_Dirt", new Color(0.72f, 0.55f, 0.40f), 0.06f, 0.12f, 0.18f, 23, true);
        }

        /// <summary>바위 타일.</summary>
        public static Texture2D Stone()
        {
            return Build("Graytail_Stone", new Color(0.62f, 0.62f, 0.68f), 0.05f, 0.12f, 0.18f, 37, false);
        }

        private static Texture2D Build(string name, Color baseColor, float noise, float highlight, float shade, int seed, bool strata)
        {
            var texture = new Texture2D(TileTexels, TileTexels, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
            };

            var pixels = new Color[TileTexels * TileTexels];
            for (int y = 0; y < TileTexels; y++)
            {
                for (int x = 0; x < TileTexels; x++)
                {
                    int hash = ((x * 73856093) ^ (y * 19349663) ^ (seed * 83492791)) & 0x7fffffff;
                    float jitter = ((hash % 100) / 100f - 0.5f) * 2f * noise;
                    float level = jitter;
                    if (strata && y % 5 == 0)
                    {
                        level -= 0.05f;
                    }

                    // 위·왼쪽 테두리는 밝게, 아래·오른쪽 테두리는 어둡게 해 큐브 모서리가 읽히게 한다.
                    if (x == 0 || y == TileTexels - 1)
                    {
                        level += highlight;
                    }

                    if (x == TileTexels - 1 || y == 0)
                    {
                        level -= shade;
                    }

                    pixels[(y * TileTexels) + x] = new Color(
                        Mathf.Clamp01(baseColor.r + level),
                        Mathf.Clamp01(baseColor.g + level),
                        Mathf.Clamp01(baseColor.b + level),
                        1f);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }
    }
}
