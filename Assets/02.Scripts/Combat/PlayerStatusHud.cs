using System.Collections.Generic;
using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 하트 바로 아래 가로 줄: 플레이어에게 지금 걸린 버프·디버프 아이콘(디렉터 요청 2026-12-16).
    /// 칸 테두리 색이 버프(초록)·디버프(붉은색)를 가르고, 겹이 2 이상이면 숫자를 적는다. 설명은 마우스를 올리면 <see cref="HudTooltip"/> 으로 아래에 뜬다.
    /// OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class PlayerStatusHud
    {
        // PROVISIONAL(확정 아님): 칸 크기·간격·색은 시험값이다.
        private const float SlotSize = 24f;
        private const float Gap = 4f;
        private const float Margin = 12f;
        private const float TopGap = 4f;

        private static readonly Color SlotColor = new(0.05f, 0.06f, 0.1f, 0.72f);
        private static readonly Color BuffEdge = new(0.45f, 0.9f, 0.55f, 1f);
        private static readonly Color DebuffEdge = new(0.95f, 0.38f, 0.33f, 1f);

        private static GUIStyle _letterStyle;
        private static GUIStyle _countStyle;

        /// <summary>이 줄이 끝나는 화면 y(px). 상태가 없어도 자리를 비워 두어 아래 HUD 가 흔들리지 않는다.</summary>
        public static float Bottom
        {
            get
            {
                float scale = Scale();
                return HeartHud.Height + (TopGap * scale) + (SlotSize * scale);
            }
        }

        /// <summary>상태 목록을 하트 아래에 가로로 그린다.</summary>
        public static void Draw(IReadOnlyList<PlayerStatusEntry> entries)
        {
            if (entries == null || entries.Count == 0)
            {
                return;
            }

            EnsureStyles();
            float scale = Scale();
            float size = SlotSize * scale;
            float gap = Gap * scale;
            float top = HeartHud.Height + (TopGap * scale);
            for (int i = 0; i < entries.Count; i++)
            {
                PlayerStatusEntry entry = entries[i];
                var slot = new Rect((Margin * scale) + (i * (size + gap)), top, size, size);
                DrawSlot(slot, entry, scale);
                if (HudTooltip.IsUnderCursor(slot))
                {
                    string kind = entry.Kind == PlayerStatusKind.Buff ? "버프" : "디버프";
                    HudTooltip.Offer($"{entry.Term} · {kind}", entry.Description, slot, TooltipSide.Below);
                }
            }
        }

        private static void DrawSlot(Rect slot, PlayerStatusEntry entry, float scale)
        {
            Color edge = entry.Kind == PlayerStatusKind.Buff ? BuffEdge : DebuffEdge;
            float line = Mathf.Max(1f, scale);
            Color saved = GUI.color;
            GUI.color = HudFade.Tint(SlotColor);
            GUI.DrawTexture(slot, Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(edge);
            GUI.DrawTexture(new Rect(slot.x, slot.y, slot.width, line), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(slot.x, slot.yMax - line, slot.width, line), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(slot.x, slot.y, line, slot.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(slot.xMax - line, slot.y, line, slot.height), Texture2D.whiteTexture);
            GUI.color = saved;

            _letterStyle.fontSize = Mathf.RoundToInt(13f * scale);
            HudGlyphs.Draw(slot, entry.Term, _letterStyle);
            if (entry.Count > 1)
            {
                _countStyle.fontSize = Mathf.RoundToInt(10f * scale);
                DrawCount(slot, entry.Count.ToString(), scale);
            }
        }

        private static void DrawCount(Rect slot, string text, float scale)
        {
            var rect = new Rect(slot.x, slot.y, slot.width - (2f * scale), slot.height - scale);
            Color saved = GUI.color;
            GUI.color = HudFade.Tint(Color.black);
            GUI.Label(new Rect(rect.x + scale, rect.y + scale, rect.width, rect.height), text, _countStyle);
            GUI.color = HudFade.Tint(Color.white);
            GUI.Label(rect, text, _countStyle);
            GUI.color = saved;
        }

        private static float Scale()
        {
            return Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
        }

        private static void EnsureStyles()
        {
            if (_letterStyle != null)
            {
                return;
            }

            _letterStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            _letterStyle.normal.textColor = Color.white;
            _countStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerRight, fontStyle = FontStyle.Bold };
            _countStyle.normal.textColor = Color.white;
        }
    }
}
