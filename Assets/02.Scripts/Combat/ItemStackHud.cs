using CUBE.Inventory;
using CUBE.Loot;
using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 하단 핫바식 누적 아이템 줄. 주무기 칸(<see cref="EquipSlotHud"/>) 오른쪽에 먹은 순서대로 아이콘만 가로로 붙이고,
    /// 화면 오른쪽 끝까지 채우면 다음 아이템은 아래 줄로 내려간다(줄이 늘면 전체가 위로 올라가 마지막 줄이 화면 아래에 닿는다). 효과가 이어지는 아이템도 따로 묶지 않는다(디렉터 결정 2026-12-12).
    /// 이름·설명은 아이콘에 마우스를 올리면 <see cref="HudTooltip"/> 으로 뜬다.
    /// OnGUI 안에서 <see cref="Draw"/> 를 부른다. 아이콘은 <c>Resources/Items/&lt;id&gt;</c> 텍스처를 찾고, 없으면 id 첫 글자로 대신한다.
    /// </summary>
    public static class ItemStackHud
    {
        // PROVISIONAL(확정 아님): 아이콘 크기·간격·줄 폭·그림자는 시험값이다.
        private const float SlotSize = 32f;
        private const float Gap = 4f;
        private const float WeaponGap = 14f;
        private const float RightMargin = 16f;
        private const float ShadowOffset = 1.5f;

        private static readonly Color ShadowColor = new(0f, 0f, 0f, 0.55f);

        private static GUIStyle _letterStyle;
        private static GUIStyle _countStyle;

        /// <summary>목록을 그린다. 주무기 칸 오른쪽, 화면 아래에서 시작한다.</summary>
        public static void Draw(CollectedItems items)
        {
            if (items == null || items.Count == 0)
            {
                return;
            }

            EnsureStyles();
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            float size = SlotSize * scale;
            float gap = Gap * scale;
            Rect weapon = EquipSlotHud.Area();
            // 주무기 정보(이름·효과 글) 폭만큼 비워 두고 그 오른쪽에서 시작한다.
            float left = weapon.x + WeaponInfoHud.PanelWidth() + WeaponGap * scale;
            float right = Mathf.Max(left + size, Screen.width - RightMargin * scale);
            int perRow = Mathf.Max(1, Mathf.FloorToInt((right - left + gap) / (size + gap)));
            int rows = (items.Count + perRow - 1) / perRow;
            float pitch = size + gap * 2f;
            // 첫 줄이 위, 넘친 아이템은 아래 줄로 내려간다. 마지막 줄이 화면 아래에 닿도록 묶음 전체를 올린다.
            float top = weapon.yMax - size - (rows - 1) * pitch;
            for (int i = 0; i < items.Count; i++)
            {
                int row = i / perRow;
                int column = i % perRow;
                var slot = new Rect(left + column * (size + gap), top + row * pitch, size, size);
                DrawIcon(slot, items[i], scale);
            }
        }

        private static void DrawIcon(Rect slot, CollectedItem item, float scale)
        {
            Texture2D icon = Resources.Load<Texture2D>($"Items/{item.Id}");
            Color savedColor = GUI.color;
            if (icon != null)
            {
                icon.filterMode = FilterMode.Point;
                float shadow = ShadowOffset * scale;
                GUI.color = HudFade.Tint(ShadowColor);
                GUI.DrawTexture(new Rect(slot.x + shadow, slot.y + shadow, slot.width, slot.height), icon, ScaleMode.ScaleToFit);
                GUI.color = HudFade.Tint(HudTone.Tint);
                GUI.DrawTexture(slot, icon, ScaleMode.ScaleToFit);
            }
            else
            {
                GUI.color = HudFade.Tint(HudTone.Tint);
                _letterStyle.fontSize = Mathf.RoundToInt(14f * scale);
                GUI.Label(slot, item.Id.Substring(0, 1).ToUpperInvariant(), _letterStyle);
            }

            if (item.Count > 1)
            {
                _countStyle.fontSize = Mathf.RoundToInt(11f * scale);
                GUI.Label(new Rect(slot.x, slot.y, slot.width - 3f * scale, slot.height - 1f * scale), item.Count.ToString(), _countStyle);
            }

            GUI.color = HudFade.Tint(savedColor);
            if (HudTooltip.IsUnderCursor(slot))
            {
                HudTooltip.Offer(TitleOf(item), BodyOf(item.Id), slot);
            }
        }

        private static string TitleOf(CollectedItem item)
        {
            string name = ThreeBiomeCatalogData.NameOf(item.Id);
            return item.Count > 1 ? $"{name} ×{item.Count}" : name;
        }

        private static string BodyOf(string id)
        {
            string body = ThreeBiomeCatalogData.DescriptionOf(id);
            string chain = ItemChainTerms.TextOf(id);
            return chain.Length > 0 ? $"{body}\n연계: {chain}" : body;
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
