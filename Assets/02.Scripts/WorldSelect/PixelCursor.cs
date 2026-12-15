using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 월드 선택 화면의 마우스 커서(디렉터 요청 2026-12-15): HUD 의 픽셀 글꼴, 우주 배경, 시작 빛의 금빛에 어울리는 크림색 도트 화살표.
    /// 코드로 그린 16x16 도트를 2배로 키운 32x32 텍스처다(최근접, 도트가 뭉개지지 않는다).
    /// PROVISIONAL(확정 아님): 모양·색. 대표 스타일이 정해지면 다시 그린다.
    /// </summary>
    public static class PixelCursor
    {
        // o = 짙은 남보라 외곽선, w = 크림색, b = 금빛 음영(시작 빛과 같은 따뜻한 색), . = 투명. 화살촉 끝이 왼쪽 위(0, 0)이다.
        private static readonly string[] Art =
        {
            "o...............",
            "oo..............",
            "owo.............",
            "owbo............",
            "owwbo...........",
            "owwwbo..........",
            "owwwwbo.........",
            "owwwwwbo........",
            "owwwwwwbo.......",
            "owwwwwwwbo......",
            "owwwwwoooo......",
            "owwowwo.........",
            "owo.owwo........",
            "oo..owwo........",
            "o....owwo.......",
            ".....oooo.......",
        };

        private const int Scale = 2;

        private static readonly Color Outline = new(0.13f, 0.09f, 0.27f, 1f);
        private static readonly Color White = new(1f, 0.97f, 0.88f, 1f);
        private static readonly Color Gold = new(1f, 0.80f, 0.42f, 1f);

        private static Texture2D _texture;

        /// <summary>도트 커서를 쓴다.</summary>
        public static void Apply()
        {
            if (_texture == null)
            {
                _texture = Build();
            }

            Cursor.SetCursor(_texture, Vector2.zero, CursorMode.Auto);
        }

        /// <summary>기본 커서로 되돌린다.</summary>
        public static void Restore()
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }

        private static Texture2D Build()
        {
            int size = Art.Length * Scale;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "PixelCursor",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };

            var pixels = new Color[size * size];
            for (int row = 0; row < Art.Length; row++)
            {
                for (int column = 0; column < Art[row].Length; column++)
                {
                    Color color = Art[row][column] switch
                    {
                        'o' => Outline,
                        'w' => White,
                        'b' => Gold,
                        _ => Color.clear,
                    };

                    // 텍스처는 아래가 0 행이라 위아래를 뒤집어 넣는다.
                    int baseY = (Art.Length - 1 - row) * Scale;
                    for (int dy = 0; dy < Scale; dy++)
                    {
                        for (int dx = 0; dx < Scale; dx++)
                        {
                            pixels[((baseY + dy) * size) + (column * Scale) + dx] = color;
                        }
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, false);
            return texture;
        }
    }
}
