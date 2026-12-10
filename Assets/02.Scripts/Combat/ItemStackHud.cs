using CUBE.Shared;
using CUBE.Inventory;
using CUBE.Loot;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 좌측 누적 아이템 줄(양식). 하트 바로 아래에서 위→아래로 칸이 쌓이고, 한 열이 10칸이 차면 오른쪽 새 열로 넘어간다
    /// (배치 규칙은 <see cref="ItemStackLayout"/>). OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// 아이콘은 <c>Resources/Items/&lt;id&gt;</c> 텍스처를 찾고, 없으면 id 첫 글자로 대신한다.
    /// </summary>
    public static class ItemStackHud
    {
        // PROVISIONAL(확정 아님): 칸 크기·간격·바탕색은 시험값이다.
        private const float SlotSize = 36f;
        private const float Gap = 6f;
        private const float Margin = 12f;

        private static GUIStyle _letterStyle;
        private static GUIStyle _countStyle;
        private static GUIStyle _descStyle;
        private static Texture2D _background;
        private static Texture2D _descBackground;

        /// <summary>목록을 그린다. 하트 줄 아래에서 시작하며, 각 아이템 오른편에 이름과 설명을 함께 표시한다.</summary>
        public static void Draw(CollectedItems items)
        {
            if (items == null || items.Count == 0)
            {
                return;
            }

            EnsureStyles();
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            float size = SlotSize * scale;
            float pitch = size + Gap * scale;
            // PROVISIONAL(확정 아님): 누적 아이템 오른편 설명 칸 폭.
            float descWidth = 230f * scale;
            float columnStep = size + descWidth + 14f * scale;
            float top = HeartHud.Height;
            for (int i = 0; i < items.Count; i++)
            {
                ItemStackLayout.Locate(i, out int column, out int row);
                var slot = new Rect(Margin + column * columnStep, top + row * pitch, size, size);
                DrawSlot(slot, items[i], scale, descWidth);
            }
        }

        private static void DrawSlot(Rect slot, CollectedItem item, float scale, float descWidth)
        {
            Color savedColor = GUI.color;
            GUI.color = HudTone.Tint;
            DrawSlotBody(slot, item, scale, descWidth);
            GUI.color = savedColor;
        }

        private static void DrawSlotBody(Rect slot, CollectedItem item, float scale, float descWidth)
        {
            GUI.DrawTexture(slot, _background);
            Texture2D icon = Resources.Load<Texture2D>($"Items/{item.Id}");
            if (icon != null)
            {
                icon.filterMode = FilterMode.Point;
                float pad = 4f * scale;
                GUI.DrawTexture(new Rect(slot.x + pad, slot.y + pad, slot.width - pad * 2f, slot.height - pad * 2f), icon, ScaleMode.ScaleToFit);
            }
            else
            {
                _letterStyle.fontSize = Mathf.RoundToInt(18f * scale);
                GUI.Label(slot, item.Id.Substring(0, 1).ToUpperInvariant(), _letterStyle);
            }

            if (item.Count > 1)
            {
                _countStyle.fontSize = Mathf.RoundToInt(13f * scale);
                GUI.Label(new Rect(slot.x, slot.y, slot.width - 3f * scale, slot.height - 1f * scale), item.Count.ToString(), _countStyle);
            }

            string itemName = ThreeBiomeCatalogData.NameOf(item.Id);
            string itemDesc = ThreeBiomeCatalogData.DescriptionOf(item.Id);
            var descRect = new Rect(slot.xMax + 5f * scale, slot.y, descWidth, slot.height);
            GUI.DrawTexture(descRect, _descBackground);
            _descStyle.fontSize = Mathf.RoundToInt(11f * scale);
            float textPad = 6f * scale;
            GUI.Label(
                new Rect(descRect.x + textPad, descRect.y, descRect.width - textPad * 2f, descRect.height),
                $"{itemName} — {itemDesc}",
                _descStyle);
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
            _descStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, wordWrap = true };
            _descStyle.normal.textColor = new Color(0.93f, 0.95f, 1f, 1f);
            _background = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            _background.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.55f));
            _background.Apply();
            _descBackground = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            _descBackground.SetPixel(0, 0, new Color(0.04f, 0.05f, 0.09f, 0.72f));
            _descBackground.Apply();
        }
    }
}
