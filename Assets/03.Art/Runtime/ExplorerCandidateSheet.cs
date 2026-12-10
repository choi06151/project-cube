using CUBE.CombatView;
using CUBE.Player;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 탐험가 캐릭터 후보 시트를 코드로 만든다(짙은 머리, 밝은 얼굴, 청록색 옷, 갈색 하의).
    /// 기존 플레이어 시트(<see cref="PlayerSheet"/>)와 같은 배치(행 = 방향 S·E·N·W, 열 = 동작 35칸, 칸 56px)라 외형만 바뀌고
    /// 이동·공격·피격 계산과 무기 손 위치(<see cref="PlayerWeaponView.HandPixel"/>)는 그대로다.
    /// 몸은 2px 굵은 도트(28x28 격자)로 그리고 머리·몸·손·발을 덩어리로 나눈다. Graytail 참고용 방식만 가져오고 디자인은 고유하다.
    /// PROVISIONAL(확정 아님): 비교 후보이며 최종 채택이 아니다. 에셋 파일을 만들지 않는다.
    /// </summary>
    public static class ExplorerCandidateSheet
    {
        private const int Dot = 2;
        private const int Grid = PlayerSheet.FrameSize / Dot;
        private const int TopRow = 1;

        // 시안 v3(true): 채도를 낮춘 차분한 의상, 짙은 남회색 외곽선, 모자·목도리, 머리(밝음)에서 발(어두움)로 떨어지는 명암.
        private static bool _graytail;

        private static readonly Color Clear = new(0f, 0f, 0f, 0f);
        private static Color Hair => _graytail ? new(0.21f, 0.16f, 0.19f, 1f) : new(0.20f, 0.14f, 0.17f, 1f);
        private static Color HairLight => _graytail ? new(0.36f, 0.28f, 0.29f, 1f) : new(0.34f, 0.25f, 0.28f, 1f);
        private static Color Skin => _graytail ? new(0.91f, 0.77f, 0.65f, 1f) : new(1.00f, 0.88f, 0.74f, 1f);
        private static Color SkinShade => _graytail ? new(0.78f, 0.62f, 0.52f, 1f) : new(0.90f, 0.72f, 0.60f, 1f);
        private static Color Eye => _graytail ? new(0.16f, 0.13f, 0.17f, 1f) : new(0.13f, 0.10f, 0.14f, 1f);
        private static Color Teal => _graytail ? new(0.31f, 0.47f, 0.47f, 1f) : new(0.16f, 0.68f, 0.66f, 1f);
        private static Color TealLight => _graytail ? new(0.43f, 0.60f, 0.57f, 1f) : new(0.30f, 0.80f, 0.76f, 1f);
        private static Color TealDark => _graytail ? new(0.21f, 0.34f, 0.37f, 1f) : new(0.10f, 0.50f, 0.52f, 1f);
        private static Color Brown => _graytail ? new(0.46f, 0.35f, 0.27f, 1f) : new(0.58f, 0.40f, 0.25f, 1f);
        private static Color BrownDark => _graytail ? new(0.33f, 0.25f, 0.21f, 1f) : new(0.40f, 0.27f, 0.18f, 1f);
        private static Color Boot => _graytail ? new(0.24f, 0.19f, 0.18f, 1f) : new(0.27f, 0.19f, 0.16f, 1f);
        private static Color Outline => _graytail ? new(0.19f, 0.15f, 0.20f, 1f) : new(0.13f, 0.10f, 0.13f, 1f);
        private static readonly Color Dust = new(0.96f, 0.95f, 0.90f, 0.85f);
        private static readonly Color Shadow = new(0.10f, 0.12f, 0.20f, 0.30f);

        /// <summary>35열 x 4행 시트를 만든다. 호출한 쪽이 <see cref="Object.Destroy(Object)"/> 로 지운다.</summary>
        public static Texture2D Build(bool graytail = false)
        {
            _graytail = graytail;
            try
            {
                return BuildSheet();
            }
            finally
            {
                _graytail = false;
            }
        }

        private static Texture2D BuildSheet()
        {
            int width = PlayerSheet.Columns * PlayerSheet.FrameSize;
            int height = PlayerSheet.Rows * PlayerSheet.FrameSize;
            var sheet = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "Explorer_Candidate_Sheet",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };

            var pixels = new Color[width * height];
            for (int facing = 0; facing < PlayerSheet.Rows; facing++)
            {
                foreach (PlayerAction action in System.Enum.GetValues(typeof(PlayerAction)))
                {
                    int frames = FrameCount(action);
                    for (int frame = 0; frame < frames; frame++)
                    {
                        Color[] cells = DrawFrame((PlayerFacing)facing, action, frame);
                        int column = PlayerSheet.Column(action, frame);
                        BlitFrame(pixels, width, cells, column * PlayerSheet.FrameSize, (PlayerSheet.Rows - 1 - facing) * PlayerSheet.FrameSize);
                    }
                }
            }

            if (_graytail)
            {
                ApplyTopDownShade(pixels, width, height);
            }

            sheet.SetPixels(pixels);
            sheet.Apply(false, false);
            return sheet;
        }

        // 칸 안에서 위(머리)는 밝게, 아래(발)는 어둡게. 반투명 그림자는 건드리지 않는다.
        private static void ApplyTopDownShade(Color[] pixels, int width, int height)
        {
            for (int y = 0; y < height; y++)
            {
                float t = (y % PlayerSheet.FrameSize) / (float)(PlayerSheet.FrameSize - 1);
                float factor = Mathf.Lerp(0.80f, 1.08f, t);
                for (int x = 0; x < width; x++)
                {
                    int index = (y * width) + x;
                    Color c = pixels[index];
                    if (c.a < 0.99f)
                    {
                        continue;
                    }

                    pixels[index] = new Color(Mathf.Clamp01(c.r * factor), Mathf.Clamp01(c.g * factor), Mathf.Clamp01(c.b * factor), 1f);
                }
            }
        }

        private static int FrameCount(PlayerAction action)
        {
            switch (action)
            {
                case PlayerAction.Idle:
                    return 4;
                case PlayerAction.Walk:
                    return 8;
                case PlayerAction.Attack:
                    return 6;
                case PlayerAction.DashStart:
                    return 5;
                default:
                    return 6;
            }
        }

        private static void BlitFrame(Color[] pixels, int sheetWidth, Color[] cells, int originX, int originYFromBottom)
        {
            for (int cy = 0; cy < Grid; cy++)
            {
                for (int cx = 0; cx < Grid; cx++)
                {
                    Color color = cells[(cy * Grid) + cx];
                    if (color.a <= 0f)
                    {
                        continue;
                    }

                    for (int py = 0; py < Dot; py++)
                    {
                        for (int px = 0; px < Dot; px++)
                        {
                            int x = originX + (cx * Dot) + px;
                            int yFromTop = (cy * Dot) + py;
                            int y = originYFromBottom + (PlayerSheet.FrameSize - 1 - yFromTop);
                            pixels[(y * sheetWidth) + x] = color;
                        }
                    }
                }
            }
        }

        // 동작·프레임별 자세: 몸 높이 흔들림(칸), 걷는 다리 위상, 앞으로 숙임(칸), 먼지.
        private static void Pose(PlayerAction action, int frame, out int bob, out int stride, out int lean, out bool dust)
        {
            bob = 0;
            stride = 0;
            lean = 0;
            dust = false;
            switch (action)
            {
                case PlayerAction.Idle:
                    bob = frame == 1 || frame == 2 ? 1 : 0;
                    break;
                case PlayerAction.Walk:
                    bob = frame % 4 == 1 || frame % 4 == 3 ? 0 : 1;
                    stride = frame < 4 ? (frame == 0 || frame == 2 ? 0 : (frame == 1 ? 1 : -1)) : (frame == 4 || frame == 6 ? 0 : (frame == 5 ? -1 : 1));
                    break;
                case PlayerAction.Attack:
                    bob = frame == 2 || frame == 3 ? 1 : 0;
                    lean = frame >= 1 && frame <= 3 ? 1 : 0;
                    break;
                case PlayerAction.DashStart:
                    bob = frame < 2 ? frame + 1 : 2;
                    break;
                case PlayerAction.Cloud:
                    bob = 2;
                    lean = 2;
                    stride = frame % 2 == 0 ? 1 : -1;
                    dust = true;
                    break;
                case PlayerAction.DashEnd:
                    bob = frame < 3 ? 2 - (frame / 2) : 0;
                    dust = frame < 2;
                    break;
            }
        }

        private static Color[] DrawFrame(PlayerFacing facing, PlayerAction action, int frame)
        {
            var cells = new Color[Grid * Grid];
            Pose(action, frame, out int bob, out int stride, out int lean, out bool dust);
            bool side = facing == PlayerFacing.East || facing == PlayerFacing.West;
            int y0 = TopRow + bob;

            // 동쪽을 그린 뒤 서쪽은 좌우 반전한다. 손 위치 표(HandPixel)가 좌우 대칭(41.5 ↔ 14.5)이라 그대로 맞는다.
            int hx = side ? lean : 0;
            PlayerFacing drawFacing = facing == PlayerFacing.West ? PlayerFacing.East : facing;
            Vector2 handPixel = PlayerWeaponView.HandPixel(action <= PlayerAction.Attack ? action : PlayerAction.Idle, (int)facing, action == PlayerAction.Attack ? frame : action == PlayerAction.Walk ? frame : frame % 4);
            if (facing == PlayerFacing.West)
            {
                handPixel.x = PlayerSheet.FrameSize - handPixel.x;
            }

            int handCx = Mathf.FloorToInt((handPixel.x / Dot) - 1f + 0.5f);
            int handCy = Mathf.FloorToInt((handPixel.y / Dot) - 1f + 0.5f);

            if (dust)
            {
                DrawDust(cells, drawFacing, frame);
            }

            DrawLegs(cells, drawFacing, y0, stride, hx);
            DrawBody(cells, drawFacing, y0, hx, action, handCx, handCy);
            if (_graytail)
            {
                DrawScarf(cells, drawFacing, y0, hx);
            }

            DrawHead(cells, drawFacing, y0, hx);

            AddOutline(cells);
            DrawShadow(cells, side, hx);

            if (facing == PlayerFacing.West)
            {
                Mirror(cells);
            }

            return cells;
        }

        private static void DrawLegs(Color[] cells, PlayerFacing facing, int y0, int stride, int hx)
        {
            int legTop = y0 + 17;
            if (facing == PlayerFacing.East)
            {
                // 옆모습: 두 다리가 앞뒤로 벌어진다.
                int front = 14 + (stride > 0 ? 1 : 0) + hx;
                int back = 11 - (stride > 0 ? 1 : 0) + hx;
                int frontLift = stride < 0 ? 1 : 0;
                int backLift = stride > 0 ? 1 : 0;
                Fill(cells, back, legTop, 4, 4 - backLift, BrownDark);
                Fill(cells, back, legTop + 4 - backLift, 5, 2, Boot);
                Fill(cells, front, legTop, 4, 4 - frontLift, Brown);
                Fill(cells, front, legTop + 4 - frontLift, 5, 2, Boot);
                return;
            }

            int leftLift = stride > 0 ? 1 : 0;
            int rightLift = stride < 0 ? 1 : 0;
            Fill(cells, 10 + hx, legTop, 4, 4 - leftLift, Brown);
            Fill(cells, 9 + hx, legTop + 4 - leftLift, 5, 2, Boot);
            Fill(cells, 15 + hx, legTop, 4, 4 - rightLift, Brown);
            Fill(cells, 15 + hx, legTop + 4 - rightLift, 5, 2, Boot);
        }

        private static void DrawBody(Color[] cells, PlayerFacing facing, int y0, int hx, PlayerAction action, int handCx, int handCy)
        {
            int top = y0 + 10;
            bool north = facing == PlayerFacing.North;
            if (facing == PlayerFacing.East)
            {
                // 옆모습 몸통과 뒤쪽 팔(몸통 색에 묻힌다).
                Fill(cells, 10 + hx, top, 8, 6, Teal);
                Fill(cells, 10 + hx, top + 4, 8, 2, TealDark);
                Fill(cells, 16 + hx, top, 2, 6, TealLight);
                Fill(cells, 10 + hx, top + 6, 8, 1, BrownDark);
            }
            else
            {
                Fill(cells, 9 + hx, top, 10, 6, Teal);
                Fill(cells, 9 + hx, top + 4, 10, 2, TealDark);
                Fill(cells, 9 + hx, top, 10, 1, TealLight);
                Fill(cells, 9 + hx, top + 6, 10, 1, BrownDark);
                if (!north)
                {
                    Fill(cells, 12 + hx, top, 4, 1, SkinShade);
                }

                // 가방끈(뒷모습) 대신 짙은 등 무늬 한 줄.
                if (north)
                {
                    Fill(cells, 13 + hx, top + 1, 2, 5, TealDark);
                }

                // 왼팔(화면 왼쪽)은 옷소매에 손.
                Fill(cells, 7 + hx, top, 2, 5, Teal);
                Fill(cells, 7 + hx, top + 5, 2, 2, Skin);
            }

            // 오른팔과 손: 무기 손 위치(표)로 소매에서 손까지 이어 그린다.
            int shoulderX = facing == PlayerFacing.East ? 16 + hx : 19 + hx;
            int shoulderY = top;
            DrawArm(cells, shoulderX, shoulderY, handCx, handCy, action);
        }

        private static readonly Color Scarf = new(0.62f, 0.49f, 0.31f, 1f);
        private static readonly Color ScarfShade = new(0.46f, 0.35f, 0.24f, 1f);

        // 시안 v3: 목도리가 몸통 윗줄을 덮어 머리와 몸을 한 덩어리 실루엣으로 이어 준다.
        private static void DrawScarf(Color[] cells, PlayerFacing facing, int y0, int hx)
        {
            int top = y0 + 10;
            int left = facing == PlayerFacing.East ? 10 : 9;
            int width = facing == PlayerFacing.East ? 8 : 10;
            Fill(cells, left + hx, top, width, 1, Scarf);
            Fill(cells, left + hx, top + 1, width, 1, ScarfShade);
        }

        private static void DrawArm(Color[] cells, int shoulderX, int shoulderY, int handCx, int handCy, PlayerAction action)
        {
            // 소매는 어깨에서 손 바로 앞까지, 손은 2x2.
            int steps = Mathf.Max(Mathf.Abs(handCx - shoulderX), Mathf.Abs(handCy - shoulderY));
            steps = Mathf.Max(steps, 1);
            for (int i = 0; i < steps; i++)
            {
                float t = i / (float)steps;
                int x = Mathf.RoundToInt(Mathf.Lerp(shoulderX, handCx, t));
                int y = Mathf.RoundToInt(Mathf.Lerp(shoulderY, handCy, t));
                Fill(cells, x, y, 2, 2, i % 2 == 0 ? Teal : TealLight);
            }

            Fill(cells, handCx, handCy, 2, 2, Skin);
        }

        private static readonly Color HatTone = new(0.50f, 0.31f, 0.27f, 1f);
        private static readonly Color HatBand = new(0.66f, 0.52f, 0.33f, 1f);
        private static readonly Color HatShade = new(0.38f, 0.23f, 0.22f, 1f);

        // 시안 v3: 둥근 털모자(머리 실루엣을 키운다). 이마 위 챙과 윗면 밝은 띠.
        private static void DrawHat(Color[] cells, PlayerFacing facing, int y0, int hx)
        {
            int left = facing == PlayerFacing.East ? 8 : 7;
            int width = facing == PlayerFacing.East ? 12 : 14;
            Fill(cells, left + 2 + hx, y0 - 1, width - 4, 1, HatTone);
            Fill(cells, left + 1 + hx, y0, width - 2, 3, HatTone);
            Fill(cells, left + 3 + hx, y0, width - 6, 1, HatBand);
            Fill(cells, left + hx, y0 + 3, width, 2, HatShade);
        }

        private static void DrawHead(Color[] cells, PlayerFacing facing, int y0, int hx)
        {
            DrawHeadBase(cells, facing, y0, hx);
            if (_graytail)
            {
                DrawHat(cells, facing, y0, hx);
            }
        }

        private static void DrawHeadBase(Color[] cells, PlayerFacing facing, int y0, int hx)
        {
            if (facing == PlayerFacing.South)
            {
                Fill(cells, 8 + hx, y0, 12, 4, Hair);
                Fill(cells, 10 + hx, y0, 5, 1, HairLight);
                Fill(cells, 8 + hx, y0 + 4, 2, 4, Hair);
                Fill(cells, 18 + hx, y0 + 4, 2, 4, Hair);
                Fill(cells, 10 + hx, y0 + 4, 8, 6, Skin);
                Fill(cells, 10 + hx, y0 + 4, 5, 1, Hair);
                Fill(cells, 15 + hx, y0 + 4, 3, 1, Hair);
                Fill(cells, 11 + hx, y0 + 6, 1, 2, Eye);
                Fill(cells, 16 + hx, y0 + 6, 1, 2, Eye);
                Fill(cells, 10 + hx, y0 + 8, 8, 2, Skin);
                Fill(cells, 10 + hx, y0 + 9, 8, 1, SkinShade);
                return;
            }

            if (facing == PlayerFacing.North)
            {
                Fill(cells, 8 + hx, y0, 12, 10, Hair);
                Fill(cells, 10 + hx, y0, 6, 1, HairLight);
                Fill(cells, 10 + hx, y0 + 8, 8, 2, Hair);
                Fill(cells, 11 + hx, y0 + 10, 6, 1, SkinShade);
                return;
            }

            // 동쪽(옆모습): 얼굴이 오른쪽.
            Fill(cells, 9 + hx, y0, 11, 4, Hair);
            Fill(cells, 11 + hx, y0, 5, 1, HairLight);
            Fill(cells, 9 + hx, y0 + 4, 5, 6, Hair);
            Fill(cells, 14 + hx, y0 + 4, 6, 6, Skin);
            Fill(cells, 14 + hx, y0 + 4, 5, 1, Hair);
            Fill(cells, 17 + hx, y0 + 6, 1, 2, Eye);
            Fill(cells, 14 + hx, y0 + 9, 6, 1, SkinShade);
        }

        private static void DrawDust(Color[] cells, PlayerFacing facing, int frame)
        {
            int back = facing == PlayerFacing.East ? 3 : facing == PlayerFacing.North ? 12 : 4;
            int size = 2 + (frame % 3);
            Fill(cells, back, 21, size, 2, Dust);
            Fill(cells, back + 3, 23, size + 1, 2, Dust);
            Fill(cells, back - 1, 24, 2, 1, Dust);
        }

        // 몸 둘레 한 칸 윤곽: 밝은 풀밭·그늘 어디서나 얼굴·손·무기가 읽히게 한다.
        private static void AddOutline(Color[] cells)
        {
            var source = (Color[])cells.Clone();
            for (int y = 0; y < Grid; y++)
            {
                for (int x = 0; x < Grid; x++)
                {
                    if (source[(y * Grid) + x].a > 0f)
                    {
                        continue;
                    }

                    if (Opaque(source, x - 1, y) || Opaque(source, x + 1, y) || Opaque(source, x, y - 1) || Opaque(source, x, y + 1))
                    {
                        cells[(y * Grid) + x] = Outline;
                    }
                }
            }
        }

        private static bool Opaque(Color[] cells, int x, int y)
        {
            if ((uint)x >= Grid || (uint)y >= Grid)
            {
                return false;
            }

            Color color = cells[(y * Grid) + x];
            return color.a >= 0.99f;
        }

        // 발밑 접촉 그림자: 풀 위에서 발이 떠 보이지 않게 납작한 두 줄.
        private static void DrawShadow(Color[] cells, bool side, int hx)
        {
            int left = side ? 8 : 7;
            int width = side ? 12 : 14;
            for (int x = left + hx; x < left + hx + width; x++)
            {
                SetIfClear(cells, x, 25, Shadow);
            }

            for (int x = left + 1 + hx; x < left + hx + width - 1; x++)
            {
                SetIfClear(cells, x, 26, new Color(Shadow.r, Shadow.g, Shadow.b, Shadow.a * 0.7f));
            }
        }

        private static void SetIfClear(Color[] cells, int x, int y, Color color)
        {
            if ((uint)x >= Grid || (uint)y >= Grid)
            {
                return;
            }

            if (cells[(y * Grid) + x].a <= 0f)
            {
                cells[(y * Grid) + x] = color;
            }
        }

        private static void Mirror(Color[] cells)
        {
            for (int y = 0; y < Grid; y++)
            {
                for (int x = 0; x < Grid / 2; x++)
                {
                    int a = (y * Grid) + x;
                    int b = (y * Grid) + (Grid - 1 - x);
                    (cells[a], cells[b]) = (cells[b], cells[a]);
                }
            }
        }

        private static void Fill(Color[] cells, int x, int y, int width, int height, Color color)
        {
            for (int cy = y; cy < y + height; cy++)
            {
                for (int cx = x; cx < x + width; cx++)
                {
                    if ((uint)cx < Grid && (uint)cy < Grid)
                    {
                        cells[(cy * Grid) + cx] = color;
                    }
                }
            }
        }
    }
}
