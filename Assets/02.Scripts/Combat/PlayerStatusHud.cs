using System.Collections.Generic;
using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 하트 바로 아래 가로 줄: 플레이어에게 지금 걸린 버프·디버프 아이콘(디렉터 요청 2026-12-16).
    /// 바탕 없이 아이콘만 그리고(그림자만 깐다) 하트 왼쪽 끝에 맞춘다. 겹이 2 이상이면 숫자를 적는다. 버프·디버프는 칸 설명 제목으로 가른다.
    /// 설명은 마우스를 올리면 <see cref="HudTooltip"/> 으로 아래에 뜬다.
    /// OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class PlayerStatusHud
    {
        // PROVISIONAL(확정 아님): 칸 크기·간격·색은 시험값이다.
        private const float SlotSize = 26f;
        private const float Gap = 2f;
        private const float TopGap = 4f;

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
            // 아이콘은 칸 가운데에 정수 배율로 앉으므로, 보이는 왼쪽 끝이 하트와 맞도록 칸 안 여백만큼 당긴다.
            float inset = (size - (Mathf.Max(1, Mathf.FloorToInt(size / HudGlyphs.TextureSize)) * HudGlyphs.TextureSize)) * 0.5f;
            for (int i = 0; i < entries.Count; i++)
            {
                PlayerStatusEntry entry = entries[i];
                var slot = new Rect(HeartHud.Left - inset + (i * (size + gap)), top, size, size);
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
            _letterStyle.fontSize = Mathf.RoundToInt(13f * scale);
            HudGlyphs.Draw(slot, entry.Term, _letterStyle, dropShadow: true);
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
