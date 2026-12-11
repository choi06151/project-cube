using CUBE.WorldSelect;
using CUBE.World;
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

        /// <summary>풀 윗면: 한 색면 + 드문 한 칸 얼룩. 체스판·덩어리 반복이 없다.</summary>
        public static Texture2D Grass(GraytailBiomeLook look = null)
        {
            look ??= GraytailBiomeLook.For(BiomeKind.Grass);
            return Build("Graytail_Grass", (x, y) =>
            {
                int roll = Hash(x, y, 91) % 100;
                return roll < 5 ? look.Top[1] : roll < 10 ? look.Top[2] : look.Top[0];
            });
        }

        /// <summary>풀 옆면(위 사분면 사용): 위 2텍셀 풀 처마 + 한 줄 짙은 경계선 + 흙 층.</summary>
        public static Texture2D GrassSide(GraytailBiomeLook look = null)
        {
            look ??= GraytailBiomeLook.For(BiomeKind.Grass);
            return Build("Graytail_GrassSide", (x, y) =>
            {
                int jag = Hash(x, 0, 17) % 3;
                if (y == 0)
                {
                    return jag == 0 ? look.Top[1] : look.Top[0];
                }

                if (y == 1)
                {
                    return jag == 1 ? look.TopRim : look.Top[2];
                }

                if (y == 2)
                {
                    // 처마 바로 아래 어두운 경계선(들쭉날쭉: 일부 칸은 풀이 한 줄 더 처진다).
                    return jag == 2 ? look.Top[2] : look.TopRim;
                }

                return DirtLayer(look, x, y);
            });
        }

        /// <summary>흙 옆면: 가로 층 + 드문 자갈.</summary>
        public static Texture2D Dirt(GraytailBiomeLook look = null)
        {
            look ??= GraytailBiomeLook.For(BiomeKind.Grass);
            return Build("Graytail_Dirt", (x, y) => DirtLayer(look, x, y));
        }

        /// <summary>바위·절벽 깊은 곳: 웜그레이 큰 면 + 드문 이끼 칸.</summary>
        public static Texture2D Stone(GraytailBiomeLook look = null)
        {
            look ??= GraytailBiomeLook.For(BiomeKind.Grass);
            return Build("Graytail_Stone", (x, y) =>
            {
                int hash = Hash(x / 4, y / 3, 37) % 100;
                int fleck = Hash(x, y, 63) % 100;
                if (fleck < 7)
                {
                    return look.Fleck;
                }

                return hash < 55 ? look.Stone[0] : hash < 80 ? look.Stone[1] : look.Stone[2];
            });
        }

        /// <summary>나무껍질: 세로 줄 + 아래쪽 이끼.</summary>
        public static Texture2D Bark(GraytailBiomeLook look = null)
        {
            look ??= GraytailBiomeLook.For(BiomeKind.Grass);
            return Build("Graytail_Bark", (x, y) =>
            {
                int column = x / 2;
                int run = (y + (column * 5)) / 6;
                int hash = Hash(column, run, 53);
                if (y > 11 && hash % 3 == 0)
                {
                    return look.Fleck;
                }

                return look.Bark[hash % 5 == 0 ? 1 : hash % 4 == 0 ? 2 : 0];
            });
        }

        /// <summary>수관 심(3D 덩어리) 잎: 어두운 톤 얼룩.</summary>
        public static Texture2D Leaf(GraytailBiomeLook look = null)
        {
            look ??= GraytailBiomeLook.For(BiomeKind.Grass);
            return Build("Graytail_Leaf", (x, y) =>
            {
                int hash = Hash(x / 3, y / 3, 71) % 100;
                return hash < 50 ? look.Leaf[0] : hash < 75 ? look.Leaf[1] : look.Leaf[2];
            });
        }

        /// <summary>
        /// 초원 풀·흙 재질 후보 B 를 이미 만들어 둔 텍스처 세 장에 그대로 덮어쓴다(같은 객체라 지형을 다시 만들지 않는다).
        /// false 면 기존 v3(A)로 되돌린다. 바위·나무·잎·다른 군계 텍스처는 건드리지 않는다. PROVISIONAL(확정 아님): 비교 후보.
        /// </summary>
        public static void WriteGrassMaterial(Texture2D grass, Texture2D grassSide, Texture2D dirt, GraytailBiomeLook look, bool candidateB)
        {
            if (candidateB)
            {
                Fill(grass, (x, y) => GrassTopB(look, x, y));
                Fill(grassSide, (x, y) => GrassSideB(look, x, y));
                Fill(dirt, (x, y) => DirtLayerB(look, x, y));
            }
            else
            {
                Fill(grass, (x, y) => GrassTopA(look, x, y));
                Fill(grassSide, (x, y) => GrassSideA(look, x, y));
                Fill(dirt, (x, y) => DirtLayer(look, x, y));
            }
        }

        // B 윗면: 올리브 기본색은 같고, 드문 얼룩(밝/어두)의 차이만 A 의 약 35% 로 줄인다.
        private static Color GrassTopB(GraytailBiomeLook look, int x, int y)
        {
            int roll = Hash(x, y, 91) % 100;
            return roll < 5 ? Color.Lerp(look.Top[0], look.Top[1], 0.35f)
                : roll < 10 ? Color.Lerp(look.Top[0], look.Top[2], 0.35f)
                : look.Top[0];
        }

        // B 옆면: 위 2~4텍셀의 얇고 불규칙한 잔디층(맨 윗줄 밝게, 맨 아랫줄 어두운 올리브) → 바로 아래 한 줄 짙은 흙 그림자 → 따뜻한 흙.
        // A 의 거의 검은 경계선(TopRim)을 쓰지 않아 잔디층과 흙층이 색상(초록 ↔ 주황 갈색)으로 갈린다.
        private static Color GrassSideB(GraytailBiomeLook look, int x, int y)
        {
            int roll = Hash(x, 0, 17) % 100;
            int depth = roll < 45 ? 2 : roll < 85 ? 3 : 4;
            if (y < depth)
            {
                return y == 0 ? look.Top[1] : y == depth - 1 ? look.Top[2] : look.Top[0];
            }

            if (y == depth)
            {
                return Color.Lerp(WarmDirt(look.Dirt[2]), Color.black, 0.12f);
            }

            return DirtLayerB(look, x, y);
        }

        private static Color DirtLayerB(GraytailBiomeLook look, int x, int y)
        {
            int row = y / 2;
            int run = x / 5;
            int hash = Hash(run, row, 23);
            if (Hash(x, y, 29) % 100 < 4)
            {
                return look.Pebble;
            }

            return WarmDirt(look.Dirt[hash % 4 == 0 ? 1 : hash % 3 == 0 ? 2 : 0]);
        }

        // 흙 색을 따뜻한 쪽(빨강↑ 파랑↓)으로 옮긴다. 기본 흙(0.46,0.34,0.26) → 약 (0.53,0.36,0.23).
        private static Color WarmDirt(Color c)
        {
            return new Color(Mathf.Min(1f, c.r * 1.15f), Mathf.Min(1f, c.g * 1.05f), c.b * 0.88f, 1f);
        }

        private static Color GrassTopA(GraytailBiomeLook look, int x, int y)
        {
            int roll = Hash(x, y, 91) % 100;
            return roll < 5 ? look.Top[1] : roll < 10 ? look.Top[2] : look.Top[0];
        }

        private static Color GrassSideA(GraytailBiomeLook look, int x, int y)
        {
            int jag = Hash(x, 0, 17) % 3;
            if (y == 0)
            {
                return jag == 0 ? look.Top[1] : look.Top[0];
            }

            if (y == 1)
            {
                return jag == 1 ? look.TopRim : look.Top[2];
            }

            if (y == 2)
            {
                return jag == 2 ? look.Top[2] : look.TopRim;
            }

            return DirtLayer(look, x, y);
        }

        private static void Fill(Texture2D texture, System.Func<int, int, Color> pixelAtTopLeft)
        {
            var pixels = new Color[TileTexels * TileTexels];
            for (int y = 0; y < TileTexels; y++)
            {
                for (int x = 0; x < TileTexels; x++)
                {
                    pixels[((TileTexels - 1 - y) * TileTexels) + x] = pixelAtTopLeft(x, y);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, false);
        }

        private static Color DirtLayer(GraytailBiomeLook look, int x, int y)
        {
            int row = y / 2;
            int run = x / 5;
            int hash = Hash(run, row, 23);
            if (Hash(x, y, 29) % 100 < 4)
            {
                return look.Pebble;
            }

            return look.Dirt[hash % 4 == 0 ? 1 : hash % 3 == 0 ? 2 : 0];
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
            texture.Apply(false, false); // 후보 A/B 전환이 같은 텍스처에 다시 쓰므로 읽기 가능으로 둔다(16x16).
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
