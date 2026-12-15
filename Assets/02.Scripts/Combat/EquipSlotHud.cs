using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 좌측 하단 고유 장착 칸. 한 번에 하나만 쓰는 주무기를 테두리 없이 아이콘만 크게 그리고, 아래에 내구도 막대를 둔다.
    /// 이름·스탯은 마우스를 올렸을 때만 보인다. OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class EquipSlotHud
    {
        // PROVISIONAL(확정 아님): 크기·색·여백·그림자는 시험값이다.
        private const float SlotSize = 64f;
        private const float Margin = 16f;
        private const float ShadowOffset = 2f;

        private static readonly Color ShadowColor = new(0f, 0f, 0f, 0.55f);
        private static readonly Color BarBack = new(0f, 0f, 0f, 0.7f);
        private static readonly Color BarFull = new(0.45f, 0.9f, 0.55f, 1f);
        private static readonly Color BarLow = new(0.95f, 0.35f, 0.3f, 1f);

        /// <summary>
        /// 칸을 그린다. <paramref name="icon"/> 이 null 이면(맨손) 아무것도 그리지 않지만 마우스를 올리면 설명은 뜬다.
        /// <paramref name="durability"/> 는 0~1(막대), 음수면 막대를 그리지 않는다(닳지 않는 장비).
        /// 무기 이름 <paramref name="weaponLabel"/> 과 <paramref name="statsText"/> 는 마우스를 올렸을 때 <see cref="HudTooltip"/> 으로 보인다.
        /// </summary>
        public static void Draw(Sprite icon, float durability, string weaponLabel = null, string statsText = null)
        {
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            Rect area = Area();
            float barHeight = 4f * scale;
            float barGap = 3f * scale;
            var iconArea = new Rect(area.x, area.y, area.width, area.height - barHeight - barGap);

            if (icon != null)
            {
                DrawIcon(iconArea, icon, scale);
                if (durability >= 0f)
                {
                    var back = new Rect(area.x + 6f * scale, area.yMax - barHeight, area.width - 12f * scale, barHeight);
                    Fill(back, BarBack);
                    float fraction = Mathf.Clamp01(durability);
                    Fill(new Rect(back.x, back.y, back.width * fraction, back.height), fraction > 0.34f ? BarFull : BarLow);
                }
            }

            if (HudTooltip.IsUnderCursor(area))
            {
                HudTooltip.Offer(string.IsNullOrEmpty(weaponLabel) ? "맨손" : weaponLabel, statsText, area);
            }
        }

        /// <summary>주무기 칸이 차지하는 화면 영역(GUI 좌표). 누적 아이템 줄이 이 오른쪽에 붙는다.</summary>
        public static Rect Area()
        {
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            float size = SlotSize * scale;
            return new Rect(Margin * scale, Screen.height - Margin * scale - size, size, size);
        }

        private static void DrawIcon(Rect room, Sprite icon, float scale)
        {
            Texture2D texture = icon.texture;
            texture.filterMode = FilterMode.Point;
            Rect pixels = icon.textureRect;
            var uv = new Rect(pixels.x / texture.width, pixels.y / texture.height, pixels.width / texture.width, pixels.height / texture.height);
            float fit = Mathf.Min(room.width / pixels.width, room.height / pixels.height);
            // 도트 굵기가 칸마다 달라지지 않게 정수 배율로 내린다(아트 QA 픽셀 밀도).
            fit = fit >= 1f ? Mathf.Floor(fit) : fit;
            float w = pixels.width * fit;
            float h = pixels.height * fit;
            var rect = new Rect(Mathf.Round(room.center.x - w * 0.5f), Mathf.Round(room.center.y - h * 0.5f), w, h);
            float shadow = ShadowOffset * scale;
            Color previous = GUI.color;
            GUI.color = ShadowColor;
            GUI.DrawTextureWithTexCoords(new Rect(rect.x + shadow, rect.y + shadow, w, h), texture, uv);
            GUI.color = HudTone.Tint;
            GUI.DrawTextureWithTexCoords(rect, texture, uv);
            GUI.color = previous;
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
