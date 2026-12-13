using System.Collections.Generic;
using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 무기 원화 한 장을 여러 방향으로 돌린 도트 그림으로 구워 캐시한다.
    /// 화면에서 스프라이트를 그냥 돌리면 도트 격자가 기울어져 캐릭터 그림과 어긋나므로, 같은 격자에 다시 찍는다.
    /// </summary>
    public static class RotatedWeaponSprites
    {
        /// <summary>구운 그림의 한 변. 손잡이가 한가운데 오고 32 도트 크기로 그린 원화의 어느 모서리도 잘리지 않는다.</summary>
        public const int Cell = 91;

        private const int Smooth = 4;
        private const int AngleStep = 15;

        private static readonly Dictionary<(string Id, WeaponStage Stage, int Angle, bool Mirrored), Sprite> Cache = new();
        private static readonly Dictionary<(string Id, WeaponStage Stage), (Color32[] Pixels, int Width, int Height)> Sources = new();

        /// <summary>
        /// 무기가 화면에서 <paramref name="degrees"/> 방향(반시계, 0 = 오른쪽)을 가리키는 그림. 손잡이가 중심이다.
        /// </summary>
        /// <param name="mirrored">좌우를 뒤집어 날이 반대쪽을 보게 한다(왼쪽을 볼 때).</param>
        public static Sprite Get(Weapon weapon, float degrees, bool mirrored)
        {
            int angle = Mathf.RoundToInt(Mathf.Repeat(degrees, 360f) / AngleStep) * AngleStep % 360;
            WeaponStage stage = WeaponVisualCatalog.StageOf(weapon);
            var key = (weapon.Id, stage, angle, mirrored);
            if (!Cache.TryGetValue(key, out Sprite sprite) || sprite == null)
            {
                sprite = Bake(weapon, stage, angle, mirrored);
                Cache[key] = sprite;
            }

            return sprite;
        }

        private static Sprite Bake(Weapon weapon, WeaponStage stage, int angle, bool mirrored)
        {
            (Color32[] source, int width, int height) = SourceOf(weapon, stage);
            WeaponHold hold = WeaponHoldCatalog.Of(weapon);
            int axis = mirrored ? 180 - hold.AxisDegrees : hold.AxisDegrees;

            // 원화 좌표는 왼쪽 위 원점이고 읽은 배열은 아래 줄부터다. 손이 도트 한 칸의 가운데를 쥐게 0.5 를 더한다.
            float gripX = (mirrored ? (width / Smooth) - 1 - hold.Grip.x : hold.Grip.x) + 0.5f;
            float gripY = (height / Smooth) - hold.Grip.y - 0.5f;
            float radians = (angle - axis) * Mathf.Deg2Rad;

            // 16px 원화는 한 도트를 두 칸으로 찍어 32px 원화와 같은 크기로 쥔다.
            float perCell = (float)(width / Smooth) / WeaponVisualCatalog.IconWorldPixels;
            float cos = Mathf.Cos(radians) * perCell;
            float sin = Mathf.Sin(radians) * perCell;
            var baked = new Color32[Cell * Cell];
            for (int y = 0; y < Cell; y++)
            {
                for (int x = 0; x < Cell; x++)
                {
                    float dx = x - (Cell / 2);
                    float dy = y - (Cell / 2);
                    int sx = Mathf.FloorToInt((gripX + (dx * cos) + (dy * sin)) * Smooth);
                    int sy = Mathf.FloorToInt((gripY - (dx * sin) + (dy * cos)) * Smooth);
                    if (sx < 0 || sy < 0 || sx >= width || sy >= height)
                    {
                        continue;
                    }

                    baked[(y * Cell) + x] = source[(sy * width) + (mirrored ? width - 1 - sx : sx)];
                }
            }

            var texture = new Texture2D(Cell, Cell, TextureFormat.RGBA32, false)
            {
                name = $"{weapon.Id}#{stage}@{angle}",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.SetPixels32(baked);
            texture.Apply();
            return Sprite.Create(
                texture, new Rect(0f, 0f, Cell, Cell), new Vector2(0.5f, 0.5f), WeaponVisualCatalog.PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        // IconOf 가 이미 단계에 맞는 그림을 준다. 캐시만 단계별로 나눈다.
        private static (Color32[] Pixels, int Width, int Height) SourceOf(Weapon weapon, WeaponStage stage)
        {
            if (Sources.TryGetValue((weapon.Id, stage), out (Color32[], int, int) cached))
            {
                return cached;
            }

            Color[] colors = PixelDisintegration.ReadSprite(WeaponVisualCatalog.IconOf(weapon), out int width, out int height);
            var pixels = new Color32[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                pixels[i] = colors[i];
            }

            // 계단 모서리를 먼저 다듬어 두면 비스듬히 돌려도 얇은 선이 끊기지 않는다.
            for (int scale = 1; scale < Smooth; scale *= 2)
            {
                pixels = DoubleEdges(pixels, width, height);
                width *= 2;
                height *= 2;
            }

            Sources[(weapon.Id, stage)] = (pixels, width, height);
            return (pixels, width, height);
        }

        // Scale2x: 새 색을 만들지 않고 이웃이 같은 모서리만 이어 붙여 두 배로 늘린다.
        private static Color32[] DoubleEdges(Color32[] source, int width, int height)
        {
            var result = new Color32[source.Length * 4];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 center = source[(y * width) + x];
                    Color32 down = y > 0 ? source[((y - 1) * width) + x] : center;
                    Color32 up = y < height - 1 ? source[((y + 1) * width) + x] : center;
                    Color32 left = x > 0 ? source[(y * width) + x - 1] : center;
                    Color32 right = x < width - 1 ? source[(y * width) + x + 1] : center;
                    bool corner = !Same(up, down) && !Same(left, right);
                    int at = (y * 2 * width * 2) + (x * 2);
                    result[at] = corner && Same(left, down) ? left : center;
                    result[at + 1] = corner && Same(down, right) ? right : center;
                    result[at + (width * 2)] = corner && Same(left, up) ? left : center;
                    result[at + (width * 2) + 1] = corner && Same(up, right) ? right : center;
                }
            }

            return result;
        }

        private static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
    }
}
