using CUBE.Shared;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 오른쪽 아래 플레이어 정보 패널(디렉터 요청 2026-12-16). 위에서부터 레벨 줄과 경험치 막대, 공격력·이동 속도·공격 속도 줄이다.
    /// 주무기 정보 패널(<see cref="WeaponInfoHud"/>)과 같은 도트 글꼴·외곽선·막대를 쓰고, 맨 아래는 주무기 패널 맨 아래와 맞춘다.
    /// 누적 아이템 줄(<see cref="ItemStackHud"/>)은 이 패널 왼쪽에서 끝난다. OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class PlayerStatHud
    {
        // PROVISIONAL(확정 아님): 폭·여백·색·표시 스탯 목록은 시험값이다.
        private const float PanelWidthUnits = 100f;
        private const float RightMargin = 16f;
        private const float SideGap = 14f;
        private const float GlyphPad = 0f; // 줄 상자 아래쪽 여백(글자 아래 끝과 상자 아래 끝의 차이)

        private static readonly Color LevelColor = new(0.62f, 0.88f, 1.00f);
        private static readonly Color AttackColor = new(1.00f, 0.62f, 0.50f);
        private static readonly Color MoveColor = new(0.55f, 0.90f, 0.62f);
        private static readonly Color SpeedColor = new(1.00f, 0.85f, 0.35f);

        private static GUIStyle _label;
        private static GUIStyle _value;

        private static float Unit => Mathf.Max(1f, Mathf.Round(Screen.height / 540f));

        /// <summary>패널 폭(GUI 좌표).</summary>
        public static float Width => PanelWidthUnits * Unit;

        /// <summary>마지막 글자 줄("공격 속도")의 글자 아래 끝 y. 누적 아이템 첫 줄의 아래 끝을 여기에 맞춘다.</summary>
        public static float TextBottom => EquipSlotHud.Area().yMax + (2f * Unit) + (Mathf.RoundToInt(11f * Unit) + (4f * Unit)) - (GlyphPad * Unit);

        /// <summary>아이템 줄이 오른쪽 끝에서 비워 둘 폭(패널 + 간격).</summary>
        public static float ReservedWidth => Width + (SideGap * Unit);

        /// <summary>패널을 그린다. 공격력은 무기·아이템이 더해진 값, 속도는 배율(1.00 = 기본)이다.</summary>
        public static void Draw(int level, float levelProgress, int attackPower, float moveSpeed, float attackSpeed)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            float u = Unit;
            EnsureStyles();
            int small = Mathf.RoundToInt(11f * u);
            float bigH = (small * 2) + (4f * u);
            float lineH = small + (4f * u);
            float barH = 3f * u;
            float width = Width;
            float x = Screen.width - (RightMargin * u) - width;

            // 왼쪽 주무기 패널의 좌우 반전(데칼코마니): 같은 높이에 선 → 큰 제목 → 본문(그림 칸 높이) → 한 줄 + 막대,
            // 글자는 오른쪽 맞춤, 막대는 오른쪽에서 차오른다.
            Rect slot = EquipSlotHud.Area();
            float y = WeaponInfoHud.Top();
            WorldSelectHud.DrawDivider(x, y, width, LevelColor, u, alignRight: true);
            y += (2f * u) + (3f * u);

            _value.fontSize = small * 2;
            _value.normal.textColor = LevelColor;
            WorldSelectHud.PixelLabel(new Rect(x, y, width, bigH), $"Lv.{level}", _value, u);

            // 본문: 그림 칸과 같은 높이, 아래에 붙여 오른쪽 맞춤으로 스탯 줄.
            _value.fontSize = small;
            float rowsHeight = lineH * 3f;
            float rowY = slot.yMax - rowsHeight;
            DrawStat(x, ref rowY, width, lineH, u, "공격력", attackPower.ToString(), AttackColor);
            DrawStat(x, ref rowY, width, lineH, u, "이동 속도", $"{moveSpeed:0.00}", MoveColor);
            DrawStat(x, ref rowY, width, lineH, u, "공격 속도", $"{attackSpeed:0.00}", SpeedColor);

            // 맨 아래: 경험치 줄 + 막대(주무기의 숙련 줄·막대 자리).
            y = slot.yMax + (2f * u);
            _label.fontSize = small;
            _label.normal.textColor = WorldSelectHud.DimText;
            WorldSelectHud.PixelLabel(new Rect(x, y, width, lineH), "경험치", _label, u); // 막대 왼쪽 끝에 맞춘다. 퍼센트 글자는 뺐다(디렉터 요청 2026-12-16).
            y += lineH;
            WeaponInfoHud.Bar(new Rect(x, y, width, barH), levelProgress, LevelColor);
            GUI.color = HudFade.Tint(Color.white);
        }

        private static void DrawStat(float x, ref float y, float width, float lineH, float u, string name, string value, Color color)
        {
            // 이름은 왼쪽 줄, 수치는 오른쪽 줄에 맞춰 두 열이 가지런하게 선다.
            var rect = new Rect(x, y, width, lineH);
            _label.fontSize = _value.fontSize;
            _label.normal.textColor = WorldSelectHud.DimText;
            WorldSelectHud.PixelLabel(rect, name, _label, u);
            _value.normal.textColor = color;
            WorldSelectHud.PixelLabel(rect, value, _value, u);
            y += lineH;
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
