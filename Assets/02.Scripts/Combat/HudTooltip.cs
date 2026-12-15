using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// HUD 아이콘 위에 마우스를 올렸을 때 커서 옆에 뜨는 설명 상자. 아이콘을 그리는 쪽이 커서가 올라왔을 때 <see cref="Offer"/> 로 글을 맡기고,
    /// HUD 를 다 그린 뒤 <see cref="DrawPending"/> 을 한 번 불러 맨 위에 그린다(다른 칸에 가려지지 않게).
    /// </summary>
    public static class HudTooltip
    {
        // PROVISIONAL(확정 아님): 상자 폭·색·커서와의 간격은 시험값이다.
        private const float MaxWidth = 260f;
        private const float CursorGap = 18f;

        private static readonly Color BoxColor = new(0.04f, 0.05f, 0.09f, 0.9f);
        private static readonly Color EdgeColor = new(0.55f, 0.6f, 0.72f, 1f);

        private static string _title;
        private static string _body;
        private static GUIStyle _titleStyle;
        private static GUIStyle _bodyStyle;

        /// <summary>커서가 <paramref name="area"/> 안에 있는가. 설명 글을 매 프레임 만들지 않도록 먼저 묻는다.</summary>
        public static bool IsUnderCursor(Rect area)
        {
            return area.Contains(Event.current.mousePosition);
        }

        /// <summary>이번 프레임의 설명으로 맡긴다. 나중에 맡긴 것이 이긴다(겹친 아이콘은 위에 그린 쪽).</summary>
        public static void Offer(string title, string body)
        {
            _title = title;
            _body = body;
        }

        /// <summary>맡겨진 설명이 있으면 커서 옆에 그리고 비운다.</summary>
        public static void DrawPending()
        {
            if (string.IsNullOrEmpty(_title) && string.IsNullOrEmpty(_body))
            {
                return;
            }

            EnsureStyles();
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            _titleStyle.fontSize = Mathf.RoundToInt(13f * scale);
            _bodyStyle.fontSize = Mathf.RoundToInt(11f * scale);
            float pad = 8f * scale;
            float width = MaxWidth * scale;
            float textWidth = width - pad * 2f;
            var title = new GUIContent(_title ?? string.Empty);
            var body = new GUIContent(_body ?? string.Empty);
            float titleHeight = string.IsNullOrEmpty(_title) ? 0f : _titleStyle.CalcHeight(title, textWidth);
            float bodyHeight = string.IsNullOrEmpty(_body) ? 0f : _bodyStyle.CalcHeight(body, textWidth);
            float gap = titleHeight > 0f && bodyHeight > 0f ? 4f * scale : 0f;
            float height = pad * 2f + titleHeight + gap + bodyHeight;

            Vector2 mouse = Event.current.mousePosition;
            float x = mouse.x + CursorGap * scale;
            float y = mouse.y + CursorGap * scale;
            if (x + width > Screen.width)
            {
                x = mouse.x - CursorGap * scale - width;
            }

            if (y + height > Screen.height)
            {
                // 아래로 밀어 올리면 커서 밑 아이콘을 가린다. 커서 위로 띄운다.
                y = mouse.y - CursorGap * scale - height;
            }

            y = Mathf.Clamp(y, 0f, Mathf.Max(0f, Screen.height - height));
            var box = new Rect(Mathf.Max(0f, x), y, width, height);
            Fill(box, BoxColor);
            Fill(new Rect(box.x, box.y, 2f * scale, box.height), EdgeColor);
            if (titleHeight > 0f)
            {
                GUI.Label(new Rect(box.x + pad, box.y + pad, textWidth, titleHeight), title, _titleStyle);
            }

            if (bodyHeight > 0f)
            {
                GUI.Label(new Rect(box.x + pad, box.y + pad + titleHeight + gap, textWidth, bodyHeight), body, _bodyStyle);
            }

            _title = null;
            _body = null;
        }

        private static void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _titleStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = true };
            _titleStyle.normal.textColor = new Color(1f, 0.93f, 0.7f, 1f);
            _bodyStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
            _bodyStyle.normal.textColor = new Color(0.93f, 0.95f, 1f, 1f);
        }

        private static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = HudFade.Tint(color);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
