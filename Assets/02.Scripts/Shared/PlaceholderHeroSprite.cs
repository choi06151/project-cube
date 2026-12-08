using System.Collections.Generic;
using UnityEngine;

namespace CUBE.Shared
{
    /// <summary>
    /// 시험용 도트 캐릭터 스프라이트(자리표시자). 채택된 캐릭터 아트가 아니다. 월드 선택 장면의 탐험 화면과 디오라마 시험 장면이 같이 쓴다.
    /// 1 스프라이트 픽셀 = 월드 0.05m = 저해상도(B) 렌더의 1 픽셀(240px 높이, 줌 6 기준 20px/m)이다.
    /// </summary>
    public static class PlaceholderHeroSprite
    {
        /// <summary>16x21 도트 도안으로 스프라이트를 만든다(호출할 때마다 새 텍스처).</summary>
        public static Sprite Create()
        {
            string[] rows =
            {
                "................",
                ".....OOOOOO.....",
                "....OGGGGGGO....",
                "...OGGGhGGGGO...",
                "..OGGGGGGGGGGO..",
                "..OOOOOOOOOOOO..",
                "...OSSSSSSSSO...",
                "...OSESSSSESO...",
                "...OSESSSSESO...",
                "...OPSSSSSSPO...",
                "...OSSSMMSSSO...",
                "....OOSSSSOO....",
                "....OCCCCCCO....",
                "...OTTTTTTTTO...",
                "...OTTTttTTTO...",
                "...OSTTttTTSO...",
                "....OTTTTTTO....",
                "....OLLLLLLO....",
                "....OLLOOLLO....",
                "....OBBOOBBO....",
                "....OOOOOOOO....",
            };
            var palette = new Dictionary<char, Color32>
            {
                ['O'] = new Color32(0x4a, 0x3b, 0x5c, 255),
                ['G'] = new Color32(0x8f, 0xd9, 0xa8, 255),
                ['h'] = new Color32(0xc4, 0xf0, 0xd2, 255),
                ['S'] = new Color32(0xff, 0xdc, 0xbf, 255),
                ['E'] = new Color32(0x3a, 0x2f, 0x4a, 255),
                ['P'] = new Color32(0xff, 0xaa, 0xb4, 255),
                ['M'] = new Color32(0xd9, 0x7a, 0x7a, 255),
                ['C'] = new Color32(0xff, 0x9a, 0x8c, 255),
                ['T'] = new Color32(0xff, 0xf3, 0xd6, 255),
                ['t'] = new Color32(0xe8, 0xd5, 0xb8, 255),
                ['L'] = new Color32(0xc9, 0xa6, 0x7e, 255),
                ['B'] = new Color32(0x8a, 0x62, 0x55, 255),
            };

            int height = rows.Length;
            int width = rows[0].Length;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "HeroPlaceholder",
            };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char key = rows[height - 1 - y][x];
                    pixels[y * width + x] = palette.TryGetValue(key, out Color32 color) ? color : new Color32(0, 0, 0, 0);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0f), 20f);
        }
    }
}
