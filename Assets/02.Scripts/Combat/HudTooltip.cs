using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// HUD 아이콘 위에 마우스를 올렸을 때 그 아이콘 칸 바로 위에 뜨는 설명 패널. 아이콘을 그리는 쪽이 커서가 올라왔을 때 <see cref="Offer"/> 로 글과 칸을 맡기고,
    /// HUD 를 다 그린 뒤 <see cref="DrawPending"/> 을 한 번 불러 맨 위에 그린다(다른 칸에 가려지지 않게).
    /// 패널은 왼쪽이 진하고 오른쪽으로 옅어지는 어두운 그라데이션에 왼쪽 강조선·윗선을 두고, 칸과는 짧은 연결선으로 잇는다.
    /// </summary>
    public static class HudTooltip
    {
        // PROVISIONAL(확정 아님): 패널 폭·색·간격·그라데이션 단계는 시험값이다.
        private const float MaxWidth = 280f;
        private const float MinWidth = 150f;
        private const float AnchorGap = 10f;
        private const int FadeSteps = 28;

        private static readonly Color PanelColor = new(0.03f, 0.05f, 0.1f, 0.86f);
        private static readonly Color ShadowColor = new(0f, 0f, 0f, 0.85f);
        private static readonly Color AccentColor = new(0.62f, 0.78f, 1f, 1f);
        private static readonly Color TitleColor = new(1f, 0.93f, 0.7f, 1f);
        private static readonly Color BodyColor = new(0.8f, 0.88f, 1f, 1f);

        private static string _title;
        private static string _body;
        private static Rect _anchor;
        private static TooltipSide _side;
        private static GUIStyle _titleStyle;
        private static GUIStyle _bodyStyle;

        /// <summary>커서가 <paramref name="area"/> 안에 있는가. 설명 글을 매 프레임 만들지 않도록 먼저 묻는다.</summary>
        public static bool IsUnderCursor(Rect area)
        {
            return area.Contains(Event.current.mousePosition);
        }

        /// <summary>이번 프레임의 설명으로 맡긴다. 나중에 맡긴 것이 이긴다(겹친 아이콘은 위에 그린 쪽).</summary>
        public static void Offer(string title, string body, Rect anchor, TooltipSide side = TooltipSide.Above)
        {
            _title = title;
            _body = body;
            _anchor = anchor;
            _side = side;
        }

        /// <summary>맡겨진 설명이 있으면 칸 위에 그리고 비운다.</summary>
        public static void DrawPending()
        {
            if (string.IsNullOrEmpty(_title) && string.IsNullOrEmpty(_body))
            {
                return;
            }

            EnsureStyles();
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            _titleStyle.fontSize = Mathf.RoundToInt(14f * scale);
            _bodyStyle.fontSize = Mathf.RoundToInt(11f * scale);
            float padX = 12f * scale;
            float padY = 9f * scale;
            float accent = 2f * scale;
            float maxText = MaxWidth * scale - padX * 2f - accent;
            var title = new GUIContent(_title ?? string.Empty);
            var body = new GUIContent(_body ?? string.Empty);

            // 글자 길이에 맞춰 폭을 줄이되 최대 폭에서 줄바꿈한다.
            float wanted = Mathf.Max(
                string.IsNullOrEmpty(_title) ? 0f : _titleStyle.CalcSize(title).x,
                string.IsNullOrEmpty(_body) ? 0f : Mathf.Min(_bodyStyle.CalcSize(body).x, maxText));
            float textWidth = Mathf.Clamp(wanted, MinWidth * scale - padX * 2f, maxText);
            float width = textWidth + padX * 2f + accent;
            float titleHeight = string.IsNullOrEmpty(_title) ? 0f : _titleStyle.CalcHeight(title, textWidth);
            float bodyHeight = string.IsNullOrEmpty(_body) ? 0f : _bodyStyle.CalcHeight(body, textWidth);
            float gap = titleHeight > 0f && bodyHeight > 0f ? 5f * scale : 0f;
            float height = padY * 2f + titleHeight + gap + bodyHeight;

            // 커서를 따라다니지 않고 아이콘 칸 바로 위에 고정한다(디렉터 요청 2026-12-16). 왼쪽 끝을 칸에 맞추고 화면 안으로 밀어 넣는다.
            TooltipSide side = _side;
            float x;
            float y;
            if (side == TooltipSide.Right && _anchor.xMax + AnchorGap * scale + width <= Screen.width)
            {
                // 왼쪽 열 칸: 칸 오른쪽에 붙이고 칸 가운데 높이에 맞춘다.
                x = _anchor.xMax + AnchorGap * scale;
                y = _anchor.center.y - height * 0.5f;
            }
            else
            {
                if (side == TooltipSide.Right)
                {
                    side = TooltipSide.Below;
                }

                x = Mathf.Clamp(_anchor.x, 0f, Mathf.Max(0f, Screen.width - width));
                y = side == TooltipSide.Below ? _anchor.yMax + AnchorGap * scale : _anchor.y - AnchorGap * scale - height;
                if (side == TooltipSide.Above && y < 0f)
                {
                    // 위에 자리가 없으면 칸 아래로 내린다.
                    y = _anchor.yMax + AnchorGap * scale;
                    side = TooltipSide.Below;
                }
                else if (side == TooltipSide.Below && y + height > Screen.height)
                {
                    y = _anchor.y - AnchorGap * scale - height;
                    side = TooltipSide.Above;
                }
            }

            y = Mathf.Clamp(y, 0f, Mathf.Max(0f, Screen.height - height));
            var box = new Rect(x, y, width, height);

            DrawFadingPanel(box);
            Fill(new Rect(box.x, box.y, accent, box.height), AccentColor);
            DrawFadingLine(new Rect(box.x + accent, box.y, box.width - accent, Mathf.Max(1f, scale)), AccentColor, 0.9f);
            DrawConnector(box, side, scale);

            float textX = box.x + accent + padX;
            float textTop = box.y + padY;
            if (titleHeight > 0f)
            {
                ShadowLabel(new Rect(textX, textTop, textWidth, titleHeight), title, _titleStyle, TitleColor, scale);
            }

            if (bodyHeight > 0f)
            {
                ShadowLabel(new Rect(textX, textTop + titleHeight + gap, textWidth, bodyHeight), body, _bodyStyle, BodyColor, scale);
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

            _titleStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = false };
            _bodyStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
        }

        /// <summary>왼쪽이 진하고 오른쪽 끝에서 거의 사라지는 어두운 바닥.</summary>
        private static void DrawFadingPanel(Rect box)
        {
            Color previous = GUI.color;
            // 조각이 겹치면 이음매가 줄무늬로 보이므로 정수 경계로 빈틈·겹침 없이 나눈다.
            for (int i = 0; i < FadeSteps; i++)
            {
                float left = Mathf.Round(box.x + box.width * i / FadeSteps);
                float right = Mathf.Round(box.x + box.width * (i + 1) / FadeSteps);
                float t = i / (float)(FadeSteps - 1);
                float alpha = PanelColor.a * (1f - t * t * 0.92f);
                GUI.color = new Color(PanelColor.r, PanelColor.g, PanelColor.b, alpha);
                GUI.DrawTexture(new Rect(left, Mathf.Round(box.y), right - left, Mathf.Round(box.height)), Texture2D.whiteTexture);
            }

            GUI.color = previous;
        }

        /// <summary>패널에서 아이콘 칸 쪽으로 내려가는 짧은 선과 끝점(어느 칸의 설명인지 이어 보이게).</summary>
        private static void DrawConnector(Rect box, TooltipSide side, float scale)
        {
            float thickness = Mathf.Max(1f, scale);
            float dot = 3f * scale;
            if (side == TooltipSide.Right)
            {
                float lineY = Mathf.Clamp(_anchor.center.y, box.y + 6f * scale, box.yMax - 6f * scale);
                Fill(new Rect(_anchor.xMax, lineY - thickness * 0.5f, box.x - _anchor.xMax, thickness), new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.75f));
                Fill(new Rect(_anchor.xMax, lineY - dot * 0.5f, dot, dot), AccentColor);
                return;
            }

            bool below = side == TooltipSide.Below;
            float lineX = Mathf.Clamp(_anchor.center.x, box.x + 6f * scale, box.xMax - 6f * scale);
            float from = below ? _anchor.yMax : box.yMax;
            float to = below ? box.y : _anchor.y;
            float top = Mathf.Min(from, to);
            Fill(new Rect(lineX - thickness * 0.5f, top, thickness, Mathf.Abs(to - from)), new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.75f));
            float dotY = below ? _anchor.yMax : _anchor.y - dot;
            Fill(new Rect(lineX - dot * 0.5f, dotY, dot, dot), AccentColor);
        }

        private static void ShadowLabel(Rect rect, GUIContent content, GUIStyle style, Color color, float scale)
        {
            float offset = Mathf.Max(1f, scale);
            style.normal.textColor = ShadowColor;
            GUI.Label(new Rect(rect.x + offset, rect.y + offset, rect.width, rect.height), content, style);
            GUI.Label(new Rect(rect.x - offset, rect.y + offset, rect.width, rect.height), content, style);
            GUI.Label(new Rect(rect.x, rect.y + offset * 1.5f, rect.width, rect.height), content, style);
            style.normal.textColor = color;
            GUI.Label(rect, content, style);
        }

        private static void DrawFadingLine(Rect rect, Color color, float strength)
        {
            Color previous = GUI.color;
            const int Steps = 16;
            for (int i = 0; i < Steps; i++)
            {
                float fade = 1f - (i / (float)Steps);
                GUI.color = new Color(color.r, color.g, color.b, color.a * strength * fade);
                float left = Mathf.Round(rect.x + rect.width * i / Steps);
                float right = Mathf.Round(rect.x + rect.width * (i + 1) / Steps);
                GUI.DrawTexture(new Rect(left, rect.y, right - left, rect.height), Texture2D.whiteTexture);
            }

            GUI.color = previous;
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
