using System.Collections.Generic;
using CUBE.Shared;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 오른쪽 아래 삼면 코어 패널(디렉터 요청 2026-12-21, 2026-12-16 레벨·스탯 패널을 대체). 위에서부터 제목, 세 면의 파츠, 스킬 대기 막대다.
    /// 주무기 정보 패널(<see cref="WeaponInfoHud"/>)과 같은 도트 글꼴·외곽선·막대를 쓰고, 맨 아래는 주무기 패널 맨 아래와 맞춘다.
    /// 누적 아이템 줄(<see cref="ItemStackHud"/>)은 이 패널 왼쪽에서 끝난다. OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class PlayerStatHud
    {
        // PROVISIONAL(확정 아님): 폭·여백·색·표시 스탯 목록은 시험값이다.
                        private const float SideGap = 14f;
        private const float GlyphPad = 0f; // 줄 상자 아래쪽 여백(글자 아래 끝과 상자 아래 끝의 차이)

        private static readonly Color CoreColor = new(0.62f, 0.88f, 1.00f);
        private static readonly Color ReadyColor = new(1.00f, 0.85f, 0.35f);

        /// <summary>코어 패널의 한 면.</summary>
        public readonly struct CoreHudFace
        {
            public CoreHudFace(string faceName, string partName, CoreRamp ramp, bool filled, string description)
            {
                FaceName = faceName;
                PartName = partName;
                Ramp = ramp;
                Filled = filled;
                Description = description;
            }

            public string FaceName { get; }

            public string PartName { get; }

            public CoreRamp Ramp { get; }

            public bool Filled { get; }

            public string Description { get; }
        }

        // 큐브 그림: 64x64 도트, 면 번호(0 윗면·1 왼면·2 오른면, -1 바깥)를 한 번만 계산한다.
        private const int CubeGrid = 64;
        private static readonly sbyte[] FaceMap = BuildFaceMap();
        private static readonly Color32 Ink = new(0x1a, 0x14, 0x26, 255);
        private static readonly Color32 Ink2 = new(0x33, 0x2a, 0x45, 255);
        private static readonly Color32 ReadyInk = new(0xff, 0xe2, 0x7a, 255);
        private static readonly Color32[] Pixels = new Color32[CubeGrid * CubeGrid];
        private static Texture2D _cube;
        private static int _cubeKey = int.MinValue;

        private static sbyte[] BuildFaceMap()
        {
            var map = new sbyte[CubeGrid * CubeGrid];
            for (int y = 0; y < CubeGrid; y++)
            {
                for (int x = 0; x < CubeGrid; x++)
                {
                    float fx = x + 0.5f;
                    float fy = y + 0.5f;
                    float u = Mathf.Min(fx, CubeGrid - fx);
                    sbyte face = -1;
                    if (fy >= 16f - (u * 0.5f) && fy < 16f + (u * 0.5f))
                    {
                        face = 0;
                    }
                    else if (fy >= 16f + (u * 0.5f) && fy < 48f + (u * 0.5f))
                    {
                        face = (sbyte)(fx < CubeGrid * 0.5f ? 1 : 2);
                    }

                    map[(y * CubeGrid) + x] = face;
                }
            }

            return map;
        }

        private static GUIStyle _label;
        private static GUIStyle _value;

        private static float Unit => Mathf.Max(1f, Mathf.Round(Screen.height / 540f));

        /// <summary>패널 폭(GUI 좌표).</summary>
        public static float Width => WeaponInfoHud.PanelWidth();

        /// <summary>마지막 글자 줄("공격 속도")의 글자 아래 끝 y. 누적 아이템 첫 줄의 아래 끝을 여기에 맞춘다.</summary>
        public static float TextBottom => EquipSlotHud.Area().yMax + (2f * Unit) + (Mathf.RoundToInt(11f * Unit) + (4f * Unit)) - (GlyphPad * Unit);

        /// <summary>아이템 줄이 오른쪽 끝에서 비워 둘 폭(패널 + 간격).</summary>
        public static float ReservedWidth => Width + (SideGap * Unit);

        /// <summary>
        /// 패널을 그린다. 왼쪽 주무기 패널의 좌우 반전(데칼코마니, 디렉터 요청 2026-12-21)이다: 선 → 큰 제목 → 그림 칸 자리의 큐브
        /// (액티브가 하나뿐이라 큐브 전체가 표시판) → 큐브 왼쪽 면별 파츠 글 → 맨 아래 스킬 줄과 막대(오른쪽에서 차오른다).
        /// 스킬 대기 중에는 큐브가 아래에서부터 차오른다. 면에 마우스를 올리면 파츠 설명이 뜬다.
        /// </summary>
        /// <param name="faces">윗면·왼면·오른면 순서의 세 칸.</param>
        /// <param name="resonanceName">이룬 공명의 이름. 없으면 null.</param>
        /// <param name="resonanceEffect">공명 효과 문구(호버).</param>
        /// <param name="skillName">스킬 파츠가 있을 때 스킬 이름. 없으면 null.</param>
        /// <param name="cooldownLeft">스킬 남은 대기 시간(초).</param>
        /// <param name="cooldownTotal">스킬 전체 대기 시간(초).</param>
        public static void Draw(IReadOnlyList<CoreHudFace> faces, string resonanceName, string resonanceEffect, string skillName, float cooldownLeft, float cooldownTotal)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            float u = Unit;
            EnsureStyles();
            int small = Mathf.RoundToInt(11f * u);
            float bigH = (small * 2) + (4f * u);
            float width = Width;
            Rect slot = EquipSlotHud.Area();
            float x = Screen.width - slot.x - width;

            float y = WeaponInfoHud.Top();
            WorldSelectHud.DrawDivider(x, y, width, CoreColor, u, alignRight: true);
            y += (2f * u) + (3f * u);

            _value.fontSize = small * 2;
            _value.normal.textColor = CoreColor;
            WorldSelectHud.PixelLabel(new Rect(x, y, width, bigH), "삼면 코어", _value, u);

            // 큐브: 주무기 그림 칸의 좌우 반전 자리. 칸 한 변이 64 x 배율이라 64 도트 큐브가 정수 배율로 딱 맞는다.
            bool hasSkill = !string.IsNullOrEmpty(skillName);
            bool ready = hasSkill && cooldownLeft <= 0f;
            int k = Mathf.Max(1, Mathf.RoundToInt(slot.width / CubeGrid));
            float size = CubeGrid * k;
            var cube = new Rect(x + width - size, slot.y, size, size);
            float fraction = !hasSkill || cooldownTotal <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldownTotal);
            PaintCube(faces, fraction, ready);
            Vector2 squash = SquashScale(hasSkill, cooldownLeft);
            Matrix4x4 savedMatrix = GUI.matrix;
            if (squash != Vector2.one)
            {
                // 큐브 바닥 가운데를 붙잡고 눌렀다 튀어 오른다.
                GUIUtility.ScaleAroundPivot(squash, new Vector2(cube.center.x, cube.y + (56f * k)));
            }

            GUI.color = HudFade.Tint(Color.white);
            GUI.DrawTexture(cube, _cube, ScaleMode.StretchToFill);

            // 대기 중에는 왼면(스킬)의 정가운데(도트 16, 40)에 남은 초.
            if (hasSkill && !ready)
            {
                _value.alignment = TextAnchor.MiddleCenter;
                _value.fontSize = small * 2;
                _value.normal.textColor = Color.white;
                float box = 24f * k;
                WorldSelectHud.PixelLabel(new Rect(cube.x + (16f * k) - (box * 0.5f), cube.y + (40f * k) - (box * 0.5f), box, box), Mathf.CeilToInt(cooldownLeft).ToString(), _value, u);
                _value.alignment = TextAnchor.UpperRight;
            }

            GUI.matrix = savedMatrix;

            // 큐브 왼쪽: 면별 파츠(주무기 효과 글 자리, 아래 맞춤 오른쪽 맞춤).
            var lines = new System.Text.StringBuilder();
            if (resonanceName != null)
            {
                lines.Append($"<color=#{ColorUtility.ToHtmlStringRGB(ReadyColor)}>공명  {resonanceName}</color>\n");
            }

            for (int i = 0; i < faces.Count; i++)
            {
                CoreHudFace face = faces[i];
                string hex = face.Filled ? ColorUtility.ToHtmlStringRGB(PlayerCoreView.RampColor(face.Ramp, 2)) : "6a7390";
                if (i > 0)
                {
                    lines.Append('\n');
                }

                lines.Append($"{face.FaceName}  <color=#{hex}>{face.PartName}</color>");
            }

            float gap = 8f * u;
            _label.fontSize = small;
            _label.wordWrap = true;
            _label.alignment = TextAnchor.LowerRight;
            _label.normal.textColor = WorldSelectHud.DimText;
            var text = new Rect(x, slot.y, Mathf.Max(1f, width - size - gap), slot.height);
            WorldSelectHud.PixelLabel(text, lines.ToString(), _label, u);
            if (HudTooltip.IsUnderCursor(text))
            {
                HudTooltip.Offer(resonanceName ?? "공명 없음", resonanceEffect, text);
            }

            _label.wordWrap = false;
            _label.alignment = TextAnchor.UpperLeft;

            GUI.color = HudFade.Tint(Color.white);

            if (HudTooltip.IsUnderCursor(cube))
            {
                Vector2 mouse = Event.current.mousePosition;
                int px = Mathf.Clamp(Mathf.FloorToInt((mouse.x - cube.x) / k), 0, CubeGrid - 1);
                int py = Mathf.Clamp(Mathf.FloorToInt((mouse.y - cube.y) / k), 0, CubeGrid - 1);
                int face = FaceMap[(py * CubeGrid) + px];
                if (face >= 0 && face < faces.Count)
                {
                    CoreHudFace hovered = faces[face];
                    HudTooltip.Offer($"{hovered.FaceName} · {hovered.PartName}", hovered.Description, cube);
                }
            }
        }

        // 스킬 사용·대기 완료 연출. 값이 바뀐 순간을 잡아 감쇠 진동으로 스쿼시/스트레치를 만든다(PROVISIONAL: 시간·세기).
        private const float PopSeconds = 0.42f;
        private static float _prevLeft = -1f;
        private static bool _prevValid;
        private static float _popStart = -10f;
        private static float _popSign = 1f; // +1 사용(먼저 납작), -1 완료(먼저 길쭉)

        private static Vector2 SquashScale(bool hasSkill, float cooldownLeft)
        {
            float now = Time.unscaledTime;
            if (!hasSkill)
            {
                _prevValid = false;
                return Vector2.one;
            }

            if (_prevValid)
            {
                if (cooldownLeft > _prevLeft + 0.05f)
                {
                    _popStart = now;
                    _popSign = 1f;
                }
                else if (_prevLeft > 0f && cooldownLeft <= 0f)
                {
                    _popStart = now;
                    _popSign = -1f;
                }
            }

            _prevLeft = cooldownLeft;
            _prevValid = true;
            float t = (now - _popStart) / PopSeconds;
            if (t < 0f || t >= 1f)
            {
                return Vector2.one;
            }

            // 감쇠 코사인: 처음엔 크게 눌리고(또는 늘어나고) 반대로 튀며 가라앉는다. 세로·가로는 부피 보존 방향.
            float wave = Mathf.Cos(t * Mathf.PI * 3f) * Mathf.Pow(1f - t, 2f) * _popSign;
            float amount = _popSign > 0f ? 0.30f : 0.24f;
            return new Vector2(1f + (wave * amount * 0.6f), 1f - (wave * amount));
        }

        // 큐브 그리기: 도트 원본(CoreCubeArt)의 단계 글자를 면마다 끼운 파츠의 군계 램프로 칠한다.
        // 파츠를 끼운 면에는 문양(윗면 판·왼면 스킬 판·오른면 주사위)을 덮는다. 스킬 대기 중에는 큐브 전체가 아래에서부터 차오르고
        // 안 찬 부분은 어둡게 눌린다. 준비되면 바깥 테두리가 노랗게 바뀐다.
        private static void PaintCube(IReadOnlyList<CoreHudFace> faces, float fraction, bool ready)
        {
            int step = Mathf.RoundToInt(Mathf.Clamp01(fraction) * CubeGrid);
            int key = (((((int)faces[0].Ramp * 16) + (int)faces[1].Ramp) * 16) + (int)faces[2].Ramp) * 4096
                + (step * 32) + (ready ? 16 : 0) + (faces[0].Filled ? 1 : 0) + (faces[1].Filled ? 2 : 0) + (faces[2].Filled ? 4 : 0);
            if (_cube != null && key == _cubeKey)
            {
                return;
            }

            if (_cube == null)
            {
                _cube = new Texture2D(CubeGrid, CubeGrid, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            }

            _cubeKey = key;
            Color32 edge = ReadyInk;
            for (int y = 0; y < CubeGrid; y++)
            {
                string plate = CoreCubeArt.Base[y];
                string socket = CoreCubeArt.Empty[y];
                string glyph = CoreCubeArt.Glyph[y];
                for (int x = 0; x < CubeGrid; x++)
                {
                    // 텍스처는 아래가 0 이라 세로를 뒤집어 쓴다.
                    int target = ((CubeGrid - 1 - y) * CubeGrid) + x;
                    int owner = FaceMap[(y * CubeGrid) + x];
                    bool filled = owner >= 0 && faces[owner].Filled;
                    char c = filled ? plate[x] : socket[x];
                    if (c == '.')
                    {
                        Pixels[target] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    Color32 colour;
                    bool outline = c == 'k' || c == 'n';
                    if (ready && IsOuter(x, y))
                    {
                        colour = edge;
                    }
                    else if (c < 'a' || c > 'i')
                    {
                        colour = SocketColour(c);
                    }
                    else
                    {
                        int face = (c - 'a') / 3;
                        int tone = (c - 'a') % 3;
                        CoreRamp ramp = faces[face].Ramp;
                        colour = PlayerCoreView.RampColor(ramp, tone);
                        if (glyph[x] == 'i')
                        {
                            colour = EmblemColour(face, ramp, x, y, colour);
                        }
                    }

                    // 아직 안 찬 부분(위쪽)은 어둡게. 먹선은 그대로. 차오르는 경계 두 줄은 밝게 빛낸다(PROVISIONAL).
                    int boundary = CubeGrid - step;
                    if (!outline && c != 'w' && y < boundary)
                    {
                        colour = new Color32((byte)(colour.r * 0.30f), (byte)(colour.g * 0.30f), (byte)((colour.b * 0.30f) + 14f), 255);
                    }
                    else if (!outline && !ready && step > 0 && step < CubeGrid && y < boundary + 2)
                    {
                        colour = new Color32(
                            (byte)Mathf.Min(255, (colour.r * 1.25f) + 40f),
                            (byte)Mathf.Min(255, (colour.g * 1.25f) + 40f),
                            (byte)Mathf.Min(255, (colour.b * 1.25f) + 40f),
                            255);
                    }

                    Pixels[target] = colour;
                }
            }

            _cube.SetPixels32(Pixels);
            _cube.Apply(false);
        }

        // 파츠 문양(CoreEmblemArt 16x16)을 면에 사상한다. 윗면은 45도 돌려 세로로 절반 눌러 마름모 위에 올리고,
        // 왼면·오른면은 열마다 반 칸씩 세로로 기울인다(면의 2:1 선과 같은 방향).
        private static Color32 EmblemColour(int face, CoreRamp ramp, int x, int y, Color32 plate)
        {
            char[] relief = CoreEmblemArt.Relief((int)ramp, face);
            if (relief == null)
            {
                return plate;
            }

            float u;
            float v;
            if (face == 0)
            {
                float xp = x + 0.5f - 32f;
                float yp = y + 0.5f - 16f;
                u = ((xp + (2f * yp)) * 0.5f) + 8f;
                v = (((2f * yp) - xp) * 0.5f) + 8f;
            }
            else if (face == 1)
            {
                u = x - 16f + 8f;
                v = y - 40f + 8f - Mathf.FloorToInt((x - 16f) * 0.5f);
            }
            else
            {
                u = x - 48f + 8f;
                v = y - 40f + 8f + Mathf.FloorToInt((x - 48f) * 0.5f);
            }

            int ui = Mathf.FloorToInt(u);
            int vi = Mathf.FloorToInt(v);
            if (ui < 0 || vi < 0 || ui >= CoreEmblemArt.Size || vi >= CoreEmblemArt.Size)
            {
                return plate;
            }

            switch (relief[(vi * CoreEmblemArt.Size) + ui])
            {
                case 'b':
                    return PlayerCoreView.RampColor(ramp, face == 0 ? 0 : 2);
                case 's':
                    return face == 0 ? PlayerCoreView.RampColor(ramp, 1) : face == 1 ? PlayerCoreView.RampColor(ramp, 0) : Ink;
                case 'w':
                    return face == 0 ? PlayerCoreView.RampColor(ramp, 0) : new Color32(0xf4, 0xf1, 0xe4, 255);
                default:
                    return plate;
            }
        }

        // 빈 슬롯 색(디렉터 선택 2026-12-21, P1 그림자 그릇): 플레이어 몸처럼 어두운 보랏빛 프레임과 금빛 눈 같은 클립. 모두 weapon-palette-v1 색.
        private static Color32 SocketColour(char c)
        {
            return c switch
            {
                'p' => Ink2,
                'q' => new Color32(0x5b, 0x5f, 0x94, 255),
                'r' or 'w' => new Color32(0xa3, 0xa8, 0xd6, 255),
                'y' => new Color32(0xff, 0xe2, 0x7a, 255),
                'z' => new Color32(0xe0, 0xa8, 0x3a, 255),
                _ => Ink,
            };
        }

        private static bool IsOuter(int x, int y)
        {
            return IsClear(x - 1, y) || IsClear(x + 1, y) || IsClear(x, y - 1) || IsClear(x, y + 1);
        }

        private static bool IsClear(int x, int y)
        {
            return x < 0 || y < 0 || x >= CubeGrid || y >= CubeGrid || CoreCubeArt.Base[y][x] == '.';
        }

        private static void EnsureStyles()
        {
            Font font = WorldSelectHud.PixelFont();
            if (_label != null && _label.font == font)
            {
                return;
            }

            _label = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.UpperLeft, wordWrap = false, font = font };
            _value = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.UpperRight, wordWrap = false, font = font };
        }
    }
}
