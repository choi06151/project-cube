using System.Collections.Generic;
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
        private static readonly Color BarBack = new(0f, 0f, 0f, 0.55f);

        private static GUIStyle _style;

        /// <summary>그림 칸 아래 부분(숙련)의 높이(GUI 좌표). 맨손이어도 같은 높이를 써서 그림 칸이 움직이지 않게 한다.</summary>
        public static float PanelHeight()
        {
            float u = Mathf.Max(1f, Mathf.Round(Screen.height / 540f));
            int small = Mathf.RoundToInt(11f * u);
            float lineH = small + (4f * u);
            float barH = 3f * u;
            return (2f * u) + lineH + barH + (2f * u);
        }

        /// <summary>패널 폭(GUI 좌표). 누적 아이템 줄은 이 오른쪽에서 시작한다.</summary>
        public static float PanelWidth() => 120f * Mathf.Max(1f, Mathf.Round(Screen.height / 540f)) * 2f;

        /// <summary>패널 맨 위(등급색 선)의 화면 y(GUI 좌표). 그 위에 다른 HUD 를 쌓을 때 쓴다.</summary>
        public static float Top()
        {
            return EquipSlotHud.Area().y - TopHeight(Mathf.Max(1f, Mathf.Round(Screen.height / 540f)));
        }

        // 그림 칸 위 부분(선 + 이름)의 높이.
        private static float TopHeight(float u)
        {
            int small = Mathf.RoundToInt(11f * u);
            float bigH = (small * 2) + (4f * u);
            return (2f * u) + (3f * u) + bigH + (2f * u);
        }

        /// <summary>
        /// 패널을 그린다. <paramref name="weaponName"/> 은 접두어 없는 무기 이름, <paramref name="masteryName"/> 은 숙련 접두어,
        /// <paramref name="masteryText"/> 는 "12/30" 같은 처치 진행(최고 단계는 "최고"), <paramref name="masteryProgress"/> 는 다음 단계까지 0~1.
        /// 맨손이면 <paramref name="masteryName"/> 을 null 로 둔다(숙련 줄 없음). <paramref name="lineColor"/> 는 등급색 구분선.
        /// </summary>
        public static void Draw(string weaponName, string masteryName, int masteryLevel, string masteryText, float masteryProgress, Color lineColor, string effectText, IReadOnlyList<bool> conditionDots = null, int stageLevel = 0)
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

            // 그림 칸 위: 등급색 선 → 이름. 그림 칸 아래: 숙련 → 레벨.
            float y = slot.y - TopHeight(u);

            WorldSelectHud.DrawDivider(x, y, width, lineColor, u);
            y += (2f * u) + (3f * u);

            _style.fontSize = small * 2;
            _style.normal.textColor = lineColor;
            string shownName = string.IsNullOrEmpty(weaponName) ? "맨손" : weaponName;
            // 진화·각성하면 글자 외곽선 색이 바뀐다(디렉터 요청 2026-12-16). 기본 단계는 기존 검은 외곽선.
            Color? stageOutline = stageLevel == 1 ? EvolvedOutline : stageLevel >= 2 ? AwakenedOutline : null;
            WorldSelectHud.PixelLabel(new Rect(x, y, width, bigH), shownName, _style, u, stageOutline);

            _style.fontSize = small;
            DrawConditionDots(slot, conditionDots, u);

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

            GUI.color = HudFade.Tint(Color.white);
        }

        // 단계별 이름 외곽선 색. 등급색(회·파랑·보라·빨강·금)과 겹치지 않게 청록(진화)·진분홍(각성)으로 골랐다. PROVISIONAL(확정 아님).
        private static readonly Color EvolvedOutline = new(0.05f, 0.80f, 0.70f, 1f);
        private static readonly Color AwakenedOutline = new(0.95f, 0.15f, 0.65f, 1f);

        // 다음 단계 조건 동그라미(디렉터 요청 2026-12-16): 무기 그림 오른쪽 아래에 조건 하나당 하나, 갖추면 회색에서 초록으로 채운다.
        // PROVISIONAL(확정 아님): 크기·간격·색.
        private static readonly Color DotEmpty = new(0.55f, 0.57f, 0.60f, 0.85f);
        private static readonly Color DotDone = new(0.36f, 0.88f, 0.50f, 1f);
        private static Texture2D _dotTexture;

        private static void DrawConditionDots(Rect slot, IReadOnlyList<bool> dots, float u)
        {
            if (dots == null || dots.Count == 0)
            {
                return;
            }

            EnsureDotTexture();
            float diameter = 14f * u;
            float gap = 3f * u;
            float inset = 2f * u;
            float y = slot.yMax - inset - diameter;
            float x = slot.xMax - inset - diameter;
            for (int i = dots.Count - 1; i >= 0; i--)
            {
                var rect = new Rect(x, y, diameter, diameter);
                GUI.color = HudFade.Tint(dots[i] ? DotDone : DotEmpty);
                GUI.DrawTexture(rect, _dotTexture);
                x -= diameter + gap;
            }

            GUI.color = HudFade.Tint(Color.white);
        }

        // 11x11 도트 원: 안쪽은 흰색(그릴 때 색을 곱한다), 바깥 한 겹은 어두운 외곽선.
        private static void EnsureDotTexture()
        {
            if (_dotTexture != null)
            {
                return;
            }

            const int size = 11;
            _dotTexture = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            float center = (size - 1) * 0.5f;
            for (int py = 0; py < size; py++)
            {
                for (int px = 0; px < size; px++)
                {
                    float distance = Mathf.Sqrt(((px - center) * (px - center)) + ((py - center) * (py - center)));
                    Color color = distance <= 3.6f ? Color.white : distance <= 5.1f ? new Color(0.08f, 0.07f, 0.12f, 0.9f) : Color.clear;
                    _dotTexture.SetPixel(px, py, color);
                }
            }

            _dotTexture.Apply();
        }

        internal static void Bar(Rect rect, float fraction, Color color, bool fromRight = false)
        {
            GUI.color = HudFade.Tint(BarBack);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(color);
            float filled = Mathf.Round(rect.width * Mathf.Clamp01(fraction));
            GUI.DrawTexture(new Rect(fromRight ? rect.xMax - filled : rect.x, rect.y, filled, rect.height), Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(Color.white);
        }
    }
}
