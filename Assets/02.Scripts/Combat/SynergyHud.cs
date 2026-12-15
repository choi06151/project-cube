using CUBE.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using CUBE.Inventory;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 화면 왼쪽 세로 시너지 열(PRD 2026-12-14, 전략적 팀 전투의 특성 표시처럼). 성립한 시너지마다 효과 용어 아이콘 칸 하나를 두고,
    /// 칸 모서리에 그 시너지에 얽힌 장비·아이템 개수를 적는다. 마우스를 올리면 칸 오른쪽에 <see cref="HudTooltip"/> 으로
    /// 일으키는 장비 / 반응하는 아이템 / 결과를 항목별로 나열한다(디렉터 요청 2026-12-16).
    /// 열은 플레이어 상태 줄(<see cref="PlayerStatusHud"/>) 바로 아래에서 시작한다. OnGUI 안에서 부른다.
    /// </summary>
    public static class SynergyHud
    {
        // PROVISIONAL(확정 아님): 칸 크기·간격·위치·색은 시험값이다.
        private const float SlotSize = 30f;
        private const float Gap = 6f;
        private const float Left = 12f;
        private const float TopGap = 10f;

        private static readonly Color SlotColor = new(0.05f, 0.06f, 0.1f, 0.72f);
        private static readonly Color EdgeColor = new(1f, 0.78f, 0.35f, 1f);

        private static GUIStyle _letterStyle;
        private static GUIStyle _countStyle;

        /// <summary>시너지 목록을 그린다. <paramref name="nameOf"/> 는 장비 id → 표시 이름.</summary>
        public static void Draw(IReadOnlyList<Synergy> synergies, Func<string, string> nameOf)
        {
            if (synergies == null || synergies.Count == 0)
            {
                return;
            }

            EnsureStyles();
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            float size = SlotSize * scale;
            float gap = Gap * scale;
            float top = PlayerStatusHud.Bottom + (TopGap * scale);
            for (int i = 0; i < synergies.Count; i++)
            {
                Synergy synergy = synergies[i];
                var slot = new Rect(Left * scale, top + (i * (size + gap)), size, size);
                DrawSlot(slot, synergy, scale);
                if (HudTooltip.IsUnderCursor(slot))
                {
                    HudTooltip.Offer($"{synergy.Term} 시너지", ChainText(synergy, nameOf), slot, TooltipSide.Right);
                }
            }
        }

        /// <summary>시너지에 얽힌 장비·아이템 개수(일으키는 쪽 + 반응하는 쪽).</summary>
        public static int CountOf(Synergy synergy)
        {
            return synergy.Sources.Count + synergy.Reactors.Count;
        }

        private static void DrawSlot(Rect slot, Synergy synergy, float scale)
        {
            float line = Mathf.Max(1f, scale);
            Color saved = GUI.color;
            GUI.color = HudFade.Tint(SlotColor);
            GUI.DrawTexture(slot, Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(EdgeColor);
            GUI.DrawTexture(new Rect(slot.x, slot.y, slot.width, line), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(slot.x, slot.yMax - line, slot.width, line), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(slot.x, slot.y, line, slot.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(slot.xMax - line, slot.y, line, slot.height), Texture2D.whiteTexture);
            GUI.color = saved;

            _letterStyle.fontSize = Mathf.RoundToInt(14f * scale);
            HudGlyphs.Draw(slot, synergy.Term, _letterStyle);

            _countStyle.fontSize = Mathf.RoundToInt(11f * scale);
            string count = CountOf(synergy).ToString();
            var rect = new Rect(slot.x, slot.y, slot.width - (2f * scale), slot.height - scale);
            GUI.color = HudFade.Tint(Color.black);
            GUI.Label(new Rect(rect.x + scale, rect.y + scale, rect.width, rect.height), count, _countStyle);
            GUI.color = HudFade.Tint(Color.white);
            GUI.Label(rect, count, _countStyle);
            GUI.color = saved;
        }

        private static string ChainText(Synergy synergy, Func<string, string> nameOf)
        {
            var text = new StringBuilder();
            text.Append($"일으키는 장비  {Join(synergy.Sources, nameOf)}");
            text.Append($"\n반응하는 아이템  {Join(synergy.Reactors, nameOf)}");
            if (synergy.Results.Count > 0)
            {
                text.Append($"\n결과  {string.Join(", ", synergy.Results)}");
            }

            return text.ToString();
        }

        private static string Join(IReadOnlyList<string> ids, Func<string, string> nameOf)
        {
            if (ids.Count == 0)
            {
                return "없음";
            }

            var parts = new string[ids.Count];
            for (int i = 0; i < ids.Count; i++)
            {
                parts[i] = nameOf != null ? nameOf(ids[i]) : ids[i];
            }

            return string.Join(", ", parts);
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
