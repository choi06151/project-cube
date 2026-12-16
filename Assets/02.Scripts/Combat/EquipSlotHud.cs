using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 좌측 하단 고유 장착 칸. 한 번에 하나만 쓰는 주무기를 테두리 없이 아이콘만 크게 그린다.
    /// 이름·스탯은 마우스를 올렸을 때만 보인다. OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class EquipSlotHud
    {
        // PROVISIONAL(확정 아님): 크기·색·여백·그림자는 시험값이다.
        private const float SlotSize = 64f;
        private const float Margin = 16f;
        private const float ShadowOffset = 2f;

        private static readonly Color ShadowColor = new(0f, 0f, 0f, 0.55f);

        /// <summary>
        /// 칸을 그린다. <paramref name="icon"/> 이 null 이면(맨손) 아무것도 그리지 않지만 마우스를 올리면 설명은 뜬다.
        /// 무기 이름 <paramref name="weaponLabel"/> 과 <paramref name="statsText"/> 는 마우스를 올렸을 때 <see cref="HudTooltip"/> 으로 보인다.
        /// </summary>
        public static void Draw(Sprite icon, string weaponLabel = null, string statsText = null)
        {
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            Rect area = Area();
            if (icon != null)
            {
                DrawIcon(area, icon, scale);
            }

            // 마우스를 올리면 다음 단계 조건을 자세히 보여 준다(디렉터 요청 2026-12-16).
            if (!string.IsNullOrEmpty(statsText) && HudTooltip.IsUnderCursor(area))
            {
                HudTooltip.Offer(string.IsNullOrEmpty(weaponLabel) ? "맨손" : weaponLabel, statsText, area);
            }
        }

        /// <summary>주무기 칸이 차지하는 화면 영역(GUI 좌표). 누적 아이템 줄이 이 오른쪽에 붙는다.</summary>
        public static Rect Area()
        {
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            float size = SlotSize * scale;
            // 정보 패널(WeaponInfoHud)이 그림 아래에 붙으므로 그 높이만큼 칸을 위로 올린다.
            return new Rect(Margin * scale, Screen.height - Margin * scale - WeaponInfoHud.PanelHeight() - size, size, size);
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
            GUI.color = HudFade.Tint(ShadowColor);
            GUI.DrawTextureWithTexCoords(new Rect(rect.x + shadow, rect.y + shadow, w, h), texture, uv);
            GUI.color = HudFade.Tint(HudTone.Tint);
            GUI.DrawTextureWithTexCoords(rect, texture, uv);
            GUI.color = previous;
        }
    }
}
