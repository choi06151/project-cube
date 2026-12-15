using CUBE.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using CUBE.Inventory;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 화면 왼쪽 세로 시너지 줄(PRD 2026-12-14, 전략적 팀 전투의 특성 표시처럼). 성립한 시너지마다 효과 용어 칸 하나를 두고,
    /// 마우스를 올리면 '일으키는 장비 → 효과 → 반응하는 아이템 → 결과' 순서를 <see cref="HudTooltip"/> 으로 보인다.
    /// 아이콘 그림은 아직 없어 용어 첫 글자로 대신한다. OnGUI 안에서 부른다.
    /// </summary>
    public static class SynergyHud
    {
        // PROVISIONAL(확정 아님): 칸 크기·간격·위치·색은 시험값이다.
        private const float SlotSize = 30f;
        private const float Gap = 6f;
        private const float Left = 12f;
        private const float Top = 120f;

        private static readonly Color SlotColor = new(0.16f, 0.13f, 0.22f, 0.82f);
        private static readonly Color EdgeColor = new(1f, 0.78f, 0.35f, 1f);

        private static GUIStyle _letterStyle;
        private static GUIStyle _labelStyle;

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
            Color saved = GUI.color;
            for (int i = 0; i < synergies.Count; i++)
            {
                Synergy synergy = synergies[i];
                var slot = new Rect(Left * scale, (Top * scale) + (i * (size + gap)), size, size);
                GUI.color = HudFade.Tint(EdgeColor);
                GUI.DrawTexture(new Rect(slot.x - scale, slot.y - scale, slot.width + (2f * scale), slot.height + (2f * scale)), Texture2D.whiteTexture);
                GUI.color = HudFade.Tint(SlotColor);
                GUI.DrawTexture(slot, Texture2D.whiteTexture);
                GUI.color = HudFade.Tint(Color.white);
                _letterStyle.fontSize = Mathf.RoundToInt(14f * scale);
                GUI.Label(slot, synergy.Term.Substring(0, 1), _letterStyle);
                _labelStyle.fontSize = Mathf.RoundToInt(11f * scale);
                GUI.Label(new Rect(slot.xMax + (4f * scale), slot.y, 120f * scale, size), $"{synergy.Term} ×{synergy.Reactors.Count}", _labelStyle);
                if (HudTooltip.IsUnderCursor(slot))
                {
                    HudTooltip.Offer($"{synergy.Term} 시너지", ChainText(synergy, nameOf), slot);
                }
            }

            GUI.color = saved;
        }

        private static string ChainText(Synergy synergy, Func<string, string> nameOf)
        {
            var text = new StringBuilder();
            text.Append(Join(synergy.Sources, nameOf));
            text.Append($"\n  → {synergy.Term}\n  → ");
            text.Append(Join(synergy.Reactors, nameOf));
            if (synergy.Results.Count > 0)
            {
                text.Append("\n  → ");
                text.Append(string.Join(", ", synergy.Results));
            }

            return text.ToString();
        }

        private static string Join(IReadOnlyList<string> ids, Func<string, string> nameOf)
        {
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
            _labelStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold };
            _labelStyle.normal.textColor = Color.white;
        }
    }
}
