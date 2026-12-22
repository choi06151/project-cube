using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 바닥 위에 떠 있는 코어 파츠의 그림(디렉터 요청 2026-12-21). HUD 삼면 코어 큐브처럼 파츠는 끼워질 면이 바라보는
    /// 방향 그대로 석판(얇은 판)으로 떠 있다: 위 면 파츠는 위를 보고 눕고, 왼 면 파츠는 왼쪽 앞을, 오른 면 파츠는 오른쪽 앞을 본다.
    /// 판은 두께 <see cref="Thickness"/> 픽셀(정사각 버튼처럼 도톰하다)의 상자이고 큐브와 같은 2:1 등각으로 한 픽셀씩 광선을 쏴 그린다(위=밝음, 왼=기본, 오른=어둠).
    /// 문양은 판 앞면에 면 경사 그대로 눕는다. 네 장 프레임 중 1~3번은 대각선 빛줄기가 앞면을 훑는 장면이다.
    /// 피벗은 앞면 가운데다.
    /// </summary>
    public static class CorePlateArt
    {
        private const int Edge = 32;

        // 표시 크기를 줄이려고 스프라이트 PPU 를 두 배로 둔다(디렉터 요청 2026-12-21). 32 PPU 도트 밀도 규칙의 예외이며 PROVISIONAL(확정 아님).
        private const float PixelsPerUnit = 80f;
        private const int Thickness = 8;
        private const int Canvas = (Edge * 2) + 2;
        private const int Origin = Edge + 1;
        private const int FrameCount = 4;
        private static readonly Sprite[][] Cache = new Sprite[9 * 3][];
        private static readonly Hit[][] Maps = new Hit[3][];

        private struct Hit
        {
            public int Solid; // 0 없음, 1 위, 2 왼(+y), 3 오른(+x)
            public float U;
            public float V;
        }

        /// <summary>바닥 빛의 색: 군계 램프의 가장 밝은 단계.</summary>
        public static Color32 Glow(CoreRamp ramp) => Mute(PlayerCoreView.RampColor(ramp, 2));

        // 맵에 놓인 물건답게 램프 색을 가라앉힌다: 채도를 줄이고 조금 어둡게, 맵의 어시 회색 쪽으로 살짝 끈다.
        // PROVISIONAL(확정 아님): 2026-12-22 "스티커 같다" 평가에 따른 시험값. HUD 의 코어 색(RampColor)은 그대로다.
        private const float MuteSaturation = 0.68f;
        private const float MuteValue = 0.90f;
        private const float MuteToAsh = 0.12f;
        private static readonly Color Ash = new(0.50f, 0.49f, 0.47f);

        private static Color32 Mute(Color32 colour)
        {
            Color source = colour;
            float luma = (source.r * 0.299f) + (source.g * 0.587f) + (source.b * 0.114f);
            Color grey = new(luma, luma, luma);
            Color muted = Color.Lerp(grey, source, MuteSaturation) * MuteValue;
            muted = Color.Lerp(muted, Ash * luma * 2f, MuteToAsh);
            return new Color32(
                (byte)Mathf.RoundToInt(Mathf.Clamp01(muted.r) * 255f),
                (byte)Mathf.RoundToInt(Mathf.Clamp01(muted.g) * 255f),
                (byte)Mathf.RoundToInt(Mathf.Clamp01(muted.b) * 255f),
                colour.a);
        }

        /// <summary>네 장 프레임. 피벗은 판 앞면 가운데.</summary>
        public static Sprite[] Frames(CoreRamp ramp, int face)
        {
            int index = ((int)ramp * 3) + face;
            // 도메인 리로드 없이 Play 를 다시 시작하면 정적 캐시의 스프라이트가 파괴된 채 남는다. 그때는 다시 만든다.
            if (Cache[index] != null && Cache[index][0] != null)
            {
                return Cache[index];
            }

            var frames = new Sprite[FrameCount];
            for (int f = 0; f < FrameCount; f++)
            {
                frames[f] = Build(ramp, face, f);
            }

            Cache[index] = frames;
            return frames;
        }

        // 한 면 판의 광선 결과(어느 면이 보이는지, 앞면이면 문양 좌표)를 한 번만 계산한다.
        private static Hit[] Map(int face)
        {
            if (Maps[face] != null)
            {
                return Maps[face];
            }

            // 상자 범위: 위 면 판은 납작하게, 왼·오른 면 판은 서서 해당 면 쪽으로 얇다.
            float xLo = 0f, xHi = Edge, yLo = 0f, yHi = Edge, zLo = 0f, zHi = Edge;
            if (face == 0)
            {
                zHi = Thickness;
            }
            else if (face == 1)
            {
                yLo = Edge - Thickness;
            }
            else
            {
                xLo = Edge - Thickness;
            }

            var map = new Hit[Canvas * Canvas];
            for (int py = 0; py < Canvas; py++)
            {
                for (int px = 0; px < Canvas; px++)
                {
                    float sx = px - Origin + 0.5f;
                    float sy = py - Origin + 0.5f;
                    // 화면 한 점을 지나는 시선: y = x - sx, z = x - sx/2 - sy. 보는 쪽(큰 x)에서 처음 만나는 면이 보인다.
                    float hiX = xHi;
                    int side = 3;
                    float cand = yHi + sx;
                    if (cand < hiX)
                    {
                        hiX = cand;
                        side = 2;
                    }

                    cand = zHi + (sx * 0.5f) + sy;
                    if (cand < hiX)
                    {
                        hiX = cand;
                        side = 1;
                    }

                    float loX = Mathf.Max(xLo, Mathf.Max(yLo + sx, zLo + (sx * 0.5f) + sy));
                    if (hiX < loX)
                    {
                        continue;
                    }

                    float x = hiX;
                    float y = x - sx;
                    float z = x - (sx * 0.5f) - sy;
                    var hit = new Hit { Solid = side };
                    if (side == face + 1)
                    {
                        // 문양 좌표(0..Edge): 위 면은 마름모, 왼·오른 면은 세로 경사.
                        if (face == 0)
                        {
                            hit.U = (x - y + Edge) * 0.5f;
                            hit.V = ((2f * Edge) - x - y) * 0.5f;
                        }
                        else if (face == 1)
                        {
                            hit.U = x;
                            hit.V = Edge - z;
                        }
                        else
                        {
                            hit.U = Edge - y;
                            hit.V = Edge - z;
                        }
                    }

                    map[(py * Canvas) + px] = hit;
                }
            }

            Maps[face] = map;
            return map;
        }

        private static Sprite Build(CoreRamp ramp, int face, int frame)
        {
            Color32 dark = Mute(PlayerCoreView.RampColor(ramp, 0));
            Color32 mid = Mute(PlayerCoreView.RampColor(ramp, 1));
            Color32 light = Mute(PlayerCoreView.RampColor(ramp, 2));
            var ink = new Color32(0x1a, 0x14, 0x26, 255);
            var white = new Color32(0xe8, 0xe4, 0xd4, 255);
            Hit[] map = Map(face);
            char[] relief = CoreEmblemArt.Relief((int)ramp, face);
            int streak = frame == 0 ? -100 : (frame * 14) - 20;
            var pixels = new Color32[Canvas * Canvas];
            for (int py = 0; py < Canvas; py++)
            {
                for (int px = 0; px < Canvas; px++)
                {
                    Hit hit = map[(py * Canvas) + px];
                    if (hit.Solid == 0)
                    {
                        continue;
                    }

                    Color32 colour;
                    bool silhouette = Solid(map, px + 1, py) == 0 || Solid(map, px - 1, py) == 0
                        || Solid(map, px, py + 1) == 0 || Solid(map, px, py - 1) == 0;
                    if (silhouette)
                    {
                        colour = ink;
                    }
                    else
                    {
                        colour = hit.Solid == 1 ? light : hit.Solid == 2 ? mid : dark;
                        if (hit.Solid == face + 1)
                        {
                            colour = Front(relief, hit, face, px + py - streak, colour, dark, light, white);
                        }
                    }

                    // 텍스처는 아래가 0 이라 세로를 뒤집어 쓴다.
                    pixels[((Canvas - 1 - py) * Canvas) + px] = colour;
                }
            }

            var texture = new Texture2D(Canvas, Canvas, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontUnloadUnusedAsset,
            };
            texture.SetPixels32(pixels);
            texture.Apply();
            Vector2 centre = FrontCentre(face);
            var pivot = new Vector2(centre.x / Canvas, (Canvas - centre.y) / Canvas);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, Canvas, Canvas), pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return sprite;
        }

        private static int Solid(Hit[] map, int x, int y)
        {
            return x < 0 || y < 0 || x >= Canvas || y >= Canvas ? 0 : map[(y * Canvas) + x].Solid;
        }

        // 앞면 가운데의 화면 좌표(픽셀, 위가 0).
        private static Vector2 FrontCentre(int face)
        {
            float h = Edge * 0.5f;
            if (face == 0)
            {
                return new Vector2(Origin, Origin + h - Thickness);
            }

            float x = face == 1 ? h : Edge - Thickness;
            float y = face == 1 ? Edge : h;
            float z = h;
            return new Vector2(Origin + x - y, Origin + ((x + y) * 0.5f) - z);
        }

        private static Color32 Front(char[] relief, Hit hit, int face, int beam, Color32 plate, Color32 dark, Color32 light, Color32 white)
        {
            int ui = Mathf.FloorToInt(hit.U * CoreEmblemArt.Size / Edge);
            int vi = Mathf.FloorToInt(hit.V * CoreEmblemArt.Size / Edge);
            if (relief != null && ui >= 0 && vi >= 0 && ui < CoreEmblemArt.Size && vi < CoreEmblemArt.Size)
            {
                switch (relief[(vi * CoreEmblemArt.Size) + ui])
                {
                    case 'b':
                        return face == 0 ? dark : light;
                    case 'w':
                        return white;
                }
            }

            return beam is 0 or 1 ? (face == 0 ? white : light) : plate;
        }
    }
}
