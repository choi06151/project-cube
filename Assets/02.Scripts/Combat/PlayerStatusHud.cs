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
        // PROVISIONAL(확정 아님): 아이콘 도트 배율(하트 도트 배율의 이 비율)·간격은 시험값이다.
        private const float IconPerHeartPixel = 0.45f;
        private const int GapDots = 2;
        private const int TopGapDots = 2;

        private static GUIStyle _letterStyle;
        private static GUIStyle _countStyle;

        /// <summary>이 줄이 끝나는 화면 y(px). 상태가 없어도 자리를 비워 두어 아래 HUD 가 흔들리지 않는다.</summary>
        public static float Bottom => HeartHud.Height + (TopGapDots * Factor) + (HudGlyphs.TextureSize * Factor);

        /// <summary>아이콘 한 도트의 화면 크기(px). 같은 줄의 다른 아이콘 열(군계 시너지)이 같은 크기를 쓴다.</summary>
        public static int PixelFactor => Factor;

        // 아이콘 한 도트의 화면 크기(px). 하트보다 작게, 같은 도트 격자에 맞춘다.
        private static int Factor => Mathf.Max(2, Mathf.FloorToInt(HeartHud.PixelScale * IconPerHeartPixel));

        /// <summary>상태 목록을 하트 아래에 가로로 그린다.</summary>
        public static void Draw(IReadOnlyList<PlayerStatusEntry> entries)
        {
            if (entries == null || entries.Count == 0)
            {
                return;
            }

            EnsureStyles();
            int factor = Factor;
            float size = HudGlyphs.TextureSize * factor;
            float gap = GapDots * factor;
            float top = HeartHud.Height + (TopGapDots * factor);
            for (int i = 0; i < entries.Count; i++)
            {
                PlayerStatusEntry entry = entries[i];
                // 칸이 아이콘 크기와 같아 보이는 왼쪽 끝이 하트의 왼쪽 끝과 정확히 맞는다.
                var slot = new Rect(HeartHud.Left + (i * (size + gap)), top, size, size);
                DrawSlot(slot, entry, factor);
                if (HudTooltip.IsUnderCursor(slot))
                {
                    string kind = entry.Kind == PlayerStatusKind.Buff ? "버프" : "디버프";
                    HudTooltip.Offer($"{entry.Term} · {kind}", entry.Description, slot, TooltipSide.Below);
                }
            }
        }

        private static void DrawSlot(Rect slot, PlayerStatusEntry entry, int factor)
        {
            _letterStyle.fontSize = factor * 4;
            HudGlyphs.Draw(slot, entry.Term, _letterStyle, dropShadow: true);
            if (entry.Count > 1)
            {
                _countStyle.fontSize = Mathf.RoundToInt(factor * 4.5f);
                DrawCount(slot, entry.Count.ToString(), factor);
            }
        }

        private static void DrawCount(Rect slot, string text, int factor)
        {
            // 숫자는 아이콘 오른쪽 아래 모서리에 살짝 걸친다.
            float shift = Mathf.Max(1f, factor * 0.5f);
            var rect = new Rect(slot.x + shift, slot.y + shift, slot.width, slot.height);
            Color saved = GUI.color;
            GUI.color = HudFade.Tint(Color.black);
            GUI.Label(new Rect(rect.x + (factor * 0.5f), rect.y + (factor * 0.5f), rect.width, rect.height), text, _countStyle);
            GUI.color = HudFade.Tint(Color.white);
            GUI.Label(rect, text, _countStyle);
            GUI.color = saved;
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
