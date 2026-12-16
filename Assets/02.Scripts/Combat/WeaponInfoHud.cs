using CUBE.Shared;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 좌측 하단 주무기 정보. 위에서부터 등급색 선, 큰 이름, 무기 그림(<see cref="EquipSlotHud"/>), 숙련 단계, 플레이어 레벨 순이다.
    /// OnGUI 안에서 <see cref="Draw"/> 를 부른다. 그림 칸은 아래 두 줄 높이만큼 위로 올라가 있다.
    /// </summary>
    public static class WeaponInfoHud
    {
        // PROVISIONAL(확정 아님): 색·크기·여백·문구.
        // 숙련 단계(어색한 → 적응된 → 능숙한 → 숙련된)별 색. PROVISIONAL(확정 아님).
        private static readonly Color[] MasteryColors =
        {
            new(0.78f, 0.79f, 0.80f),
            new(0.55f, 0.90f, 0.62f),
            new(0.40f, 0.78f, 1.00f),
            new(1.00f, 0.85f, 0.35f),
        };
        private static readonly Color LevelColor = new(0.62f, 0.88f, 1.00f);
        private static readonly Color BarBack = new(0f, 0f, 0f, 0.55f);

        private static GUIStyle _style;

        // 조건 문구가 차지한 높이(GUI 좌표). 줄 수가 달라지므로 그릴 때 재서 두고, Top() 이 다음 프레임부터 쓴다.
        private static float _conditionHeight;

        /// <summary>그림 칸 아래 부분(숙련 + 레벨)의 높이(GUI 좌표). 맨손이어도 같은 높이를 써서 그림 칸이 움직이지 않게 한다.</summary>
        public static float PanelHeight()
        {
            float u = Mathf.Max(1f, Mathf.Round(Screen.height / 540f));
            int small = Mathf.RoundToInt(11f * u);
            float lineH = small + (4f * u);
            float barH = 3f * u;
            return (2f * u) + lineH + barH + (2f * u) + lineH + barH;
        }

        /// <summary>패널 폭(GUI 좌표). 누적 아이템 줄은 이 오른쪽에서 시작한다.</summary>
        public static float PanelWidth() => 120f * Mathf.Max(1f, Mathf.Round(Screen.height / 540f)) * 2f;

        /// <summary>패널 맨 위(등급색 선)의 화면 y(GUI 좌표). 그 위에 다른 HUD 를 쌓을 때 쓴다.</summary>
        public static float Top()
        {
            return EquipSlotHud.Area().y - TopHeight(Mathf.Max(1f, Mathf.Round(Screen.height / 540f)));
        }

        // 그림 칸 위 부분(선 + 이름 + 조건 문구)의 높이. 조건 문구는 줄바꿈된 만큼 늘어난다.
        private static float TopHeight(float u)
        {
            int small = Mathf.RoundToInt(11f * u);
            float bigH = (small * 2) + (4f * u);
            float lineH = small + (4f * u);
            return (2f * u) + (3f * u) + bigH + Mathf.Max(lineH, _conditionHeight) + (2f * u);
        }

        /// <summary>
        /// 패널을 그린다. <paramref name="weaponName"/> 은 접두어 없는 무기 이름, <paramref name="masteryName"/> 은 숙련 접두어,
        /// <paramref name="masteryText"/> 는 "12/30" 같은 처치 진행(최고 단계는 "최고"), <paramref name="masteryProgress"/> 는 다음 단계까지 0~1.
        /// 맨손이면 <paramref name="masteryName"/> 을 null 로 둔다(숙련 줄 없음). <paramref name="lineColor"/> 는 등급색 구분선.
        /// </summary>
        public static void Draw(string weaponName, string masteryName, int masteryLevel, string masteryText, float masteryProgress, int playerLevel, float levelProgress, Color lineColor, string effectText, string conditionText = null)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            float u = Mathf.Max(1f, Mathf.Round(Screen.height / 540f));
            Font font = WorldSelectHud.PixelFont();
            if (_style == null || _style.font != font)
            {
                _style = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.UpperLeft, wordWrap = false, font = font };
            }

            int small = Mathf.RoundToInt(11f * u);
            float width = PanelWidth();
            float bigH = (small * 2) + (4f * u);
            float lineH = small + (4f * u);
            float barH = 3f * u;
            bool hasMastery = !string.IsNullOrEmpty(masteryName);

            Rect slot = EquipSlotHud.Area();
            float x = slot.x;

            // 조건 문구는 여러 줄이고 폭을 넘으면 줄바꿈하므로 먼저 높이를 잰다.
            _style.fontSize = small;
            _style.wordWrap = true;
            _conditionHeight = string.IsNullOrEmpty(conditionText) ? lineH : Mathf.Max(lineH, _style.CalcHeight(new GUIContent(conditionText), width));
            _style.wordWrap = false;

            // 그림 칸 위: 등급색 선 → 이름 → 조건. 그림 칸 아래: 숙련 → 레벨.
            float y = slot.y - TopHeight(u);

            WorldSelectHud.DrawDivider(x, y, width, lineColor, u);
            y += (2f * u) + (3f * u);

            _style.fontSize = small * 2;
            _style.normal.textColor = lineColor;
            WorldSelectHud.PixelLabel(new Rect(x, y, width, bigH), string.IsNullOrEmpty(weaponName) ? "맨손" : weaponName, _style, u);

            // 진화·각성·강화 조건: 이름 바로 아래. 갖춘 조건은 색으로 구분한다(문구에 rich text 로 담겨 온다).
            _style.fontSize = small;
            if (!string.IsNullOrEmpty(conditionText))
            {
                _style.normal.textColor = WorldSelectHud.DimText;
                _style.wordWrap = true;
                WorldSelectHud.PixelLabel(new Rect(x, y + bigH, width, _conditionHeight), conditionText, _style, u);
                _style.wordWrap = false;
            }

            // 무기 효과: 그림 오른쪽, 그림 아래쪽에 맞춰(숙련 줄 바로 위) 자동 줄바꿈해 적는다.
            if (!string.IsNullOrEmpty(effectText))
            {
                float gap = 8f * u;
                _style.wordWrap = true;
                _style.alignment = TextAnchor.LowerLeft;
                _style.normal.textColor = WorldSelectHud.DimText;
                WorldSelectHud.PixelLabel(new Rect(slot.xMax + gap, slot.y, Mathf.Max(1f, width - slot.width - gap), slot.height), effectText, _style, u);
                _style.wordWrap = false;
                _style.alignment = TextAnchor.UpperLeft;
            }

            y = slot.yMax + (2f * u);
            _style.normal.textColor = WorldSelectHud.DimText;
            if (hasMastery)
            {
                Color masteryColor = MasteryColors[Mathf.Clamp(masteryLevel, 0, MasteryColors.Length - 1)];
                string hex = ColorUtility.ToHtmlStringRGB(masteryColor);
                WorldSelectHud.PixelLabel(new Rect(x, y, width, lineH), $"숙련  <color=#{hex}>{masteryName}  {masteryText}</color>", _style, u);
                y += lineH;
                Bar(new Rect(x, y, width, barH), masteryProgress, masteryColor);
                y += barH + (2f * u);
            }
            else
            {
                y += lineH + barH + (2f * u);
            }

            string levelHex = ColorUtility.ToHtmlStringRGB(LevelColor);
            WorldSelectHud.PixelLabel(new Rect(x, y, width, lineH), $"레벨  <color=#{levelHex}>Lv.{playerLevel}</color>", _style, u);
            y += lineH;
            Bar(new Rect(x, y, width, barH), levelProgress, LevelColor);
            GUI.color = HudFade.Tint(Color.white);
        }

        private static void Bar(Rect rect, float fraction, Color color)
        {
            GUI.color = HudFade.Tint(BarBack);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(color);
            GUI.DrawTexture(new Rect(rect.x, rect.y, Mathf.Round(rect.width * Mathf.Clamp01(fraction)), rect.height), Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(Color.white);
        }
    }
}
