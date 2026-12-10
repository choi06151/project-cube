using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 좌측 하단 고유 장착 슬롯(양식). 나뭇가지처럼 한 번에 하나만 끼워 쓰는 장비를, 누적 아이템 칸(<see cref="ItemStackHud"/>)보다
    /// 크게 그린 홈 모양 칸에 끼운 형태로 보여 준다. 칸 안쪽이 움푹 들어간 듯한 그림자와 모서리 고정 핀,
    /// 아래쪽 내구도 막대가 있다. OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class EquipSlotHud
    {
        // PROVISIONAL(확정 아님): 크기·색·여백은 시험값이다. 누적 칸(36)보다 두 배 크다.
        private const float SlotSize = 72f;
        private const float Margin = 16f;
        private const float Frame = 4f;

        private static readonly Color FrameColor = new(0.55f, 0.6f, 0.72f, 1f);
        private static readonly Color FrameShade = new(0.22f, 0.25f, 0.34f, 1f);
        private static readonly Color RecessColor = new(0.05f, 0.06f, 0.1f, 0.9f);
        private static readonly Color RecessShadow = new(0f, 0f, 0f, 0.55f);
        private static readonly Color PinColor = new(0.85f, 0.88f, 0.97f, 1f);
        private static readonly Color BarBack = new(0f, 0f, 0f, 0.7f);
        private static readonly Color BarFull = new(0.45f, 0.9f, 0.55f, 1f);
        private static readonly Color BarLow = new(0.95f, 0.35f, 0.3f, 1f);

        private static GUIStyle _labelStyle;
        private static GUIStyle _statsStyle;

        /// <summary>
        /// 슬롯을 그린다. <paramref name="icon"/> 이 null 이면 빈 홈이다. <paramref name="durability"/> 는 0~1(막대),
        /// 음수면 막대를 그리지 않는다(닳지 않는 장비). <paramref name="statsText"/> 가 있으면 슬롯 오른편에 플레이어 스탯을 함께 표시한다.
        /// </summary>
        public static void Draw(Sprite icon, float durability, string weaponLabel = null, string statsText = null)
        {
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            float size = SlotSize * scale;
            float frame = Frame * scale;
            var outer = new Rect(Margin * scale, Screen.height - Margin * scale - size, size, size);
            var inner = new Rect(outer.x + frame, outer.y + frame, size - frame * 2f, size - frame * 2f);

            Fill(outer, FrameShade);
            Fill(new Rect(outer.x, outer.y, size - frame * 0.5f, size - frame * 0.5f), FrameColor); // 왼쪽 위 밝은 테두리, 오른쪽 아래는 그늘
            Fill(inner, RecessColor);
            // 움푹 들어간 느낌: 안쪽 위·왼쪽 가장자리에 그림자
            Fill(new Rect(inner.x, inner.y, inner.width, frame), RecessShadow);
            Fill(new Rect(inner.x, inner.y, frame, inner.height), RecessShadow);

            // 모서리 고정 핀
            float pin = 3f * scale;
            foreach (Vector2 corner in new[]
            {
                new Vector2(outer.x + pin * 0.5f, outer.y + pin * 0.5f),
                new Vector2(outer.xMax - pin * 1.5f, outer.y + pin * 0.5f),
                new Vector2(outer.x + pin * 0.5f, outer.yMax - pin * 1.5f),
                new Vector2(outer.xMax - pin * 1.5f, outer.yMax - pin * 1.5f),
            })
            {
                Fill(new Rect(corner.x, corner.y, pin, pin), PinColor);
            }

            if (icon != null)
            {
                DrawIcon(inner, icon, scale);
            }

            if (durability >= 0f)
            {
                float barHeight = 5f * scale;
                var back = new Rect(inner.x + 4f * scale, inner.yMax - barHeight - 4f * scale, inner.width - 8f * scale, barHeight);
                Fill(back, BarBack);
                float fraction = Mathf.Clamp01(durability);
                Fill(new Rect(back.x, back.y, back.width * fraction, back.height), fraction > 0.34f ? BarFull : BarLow);
            }

            if (!string.IsNullOrEmpty(weaponLabel))
            {
                if (_labelStyle == null)
                {
                    _labelStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerLeft, fontSize = 13, fontStyle = FontStyle.Bold };
                    _labelStyle.normal.textColor = new Color(0.95f, 0.97f, 1f, 1f);
                }

                GUI.Label(new Rect(outer.x, outer.y - 22f, 200f, 20f), weaponLabel, _labelStyle);
            }

            if (!string.IsNullOrEmpty(statsText))
            {
                if (_statsStyle == null)
                {
                    _statsStyle = new GUIStyle(GUI.skin.label)
                    {
                        alignment = TextAnchor.MiddleLeft,
                        fontStyle = FontStyle.Normal,
                        wordWrap = false,
                    };
                    _statsStyle.normal.textColor = new Color(0.94f, 0.96f, 1f, 1f);
                }

                _statsStyle.fontSize = Mathf.RoundToInt(12f * scale);
                var content = new GUIContent(statsText);
                Vector2 textSize = _statsStyle.CalcSize(content);
                float padX = 10f * scale;
                float boxWidth = Mathf.Max(190f * scale, textSize.x + padX * 2f);
                float boxHeight = Mathf.Max(outer.height, textSize.y + 10f * scale);
                var statsRect = new Rect(outer.xMax + 10f * scale, outer.yMax - boxHeight, boxWidth, boxHeight);
                Fill(statsRect, RecessColor);
                Fill(new Rect(statsRect.x, statsRect.y, statsRect.width, 2f * scale), FrameColor);
                GUI.Label(new Rect(statsRect.x + padX, statsRect.y, statsRect.width - padX * 2f, statsRect.height), content, _statsStyle);
            }
        }

        private static void DrawIcon(Rect inner, Sprite icon, float scale)
        {
            Texture2D texture = icon.texture;
            texture.filterMode = FilterMode.Point;
            Rect pixels = icon.textureRect;
            var uv = new Rect(pixels.x / texture.width, pixels.y / texture.height, pixels.width / texture.width, pixels.height / texture.height);
            float pad = 8f * scale;
            float room = inner.width - pad * 2f;
            float fit = Mathf.Min(room / pixels.width, room / pixels.height);
            float w = pixels.width * fit;
            float h = pixels.height * fit;
            GUI.DrawTextureWithTexCoords(new Rect(inner.center.x - w * 0.5f, inner.center.y - h * 0.5f - 2f * scale, w, h), texture, uv);
        }

        private static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = HudTone.Apply(color);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
