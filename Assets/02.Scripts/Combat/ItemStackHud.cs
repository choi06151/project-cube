using CUBE.Inventory;
using CUBE.Loot;
using CUBE.Shared;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.CombatView
{
    /// <summary>
    /// 하단 핫바식 누적 아이템 줄(디렉터 요청 2026-12-16: 첫 줄만 보이고 둘째 줄이 그 아래에서 흐릿하게 비친다. <b>Tab</b> 을 누르고 있는 동안 묶음 전체가 위로 올라와 모든 줄이 보인다). 주무기 칸(<see cref="EquipSlotHud"/>) 오른쪽에 먹은 순서대로 아이콘만 가로로 붙이고,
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

        // PROVISIONAL(확정 아님): 올라오고 내려가는 시간(초). Tab 은 누르고 있는 동안만 보인다(토글이 아님).
        private const float SlideSeconds = 0.18f;

        private const float PeekAlpha = 0.3f; // PROVISIONAL(확정 아님): 첫 줄 아래로 비쳐 보이는 둘째 줄의 투명도

        private static float _slide; // 0 = 아래 한 줄만, 1 = 모든 줄
        private static GUIStyle _letterStyle;
        private static GUIStyle _countStyle;

        /// <summary>목록을 그린다. 첫 줄만 보이고 둘째 줄이 아래에서 흐릿하게 비치며, Tab 을 누르는 동안 전체가 위로 올라온다.</summary>
        public static void Draw(CollectedItems items)
        {
            if (Event.current.type == EventType.Repaint)
            {
                bool held = Keyboard.current != null && Keyboard.current.tabKey.isPressed;
                _slide = Mathf.MoveTowards(_slide, held ? 1f : 0f, Time.unscaledDeltaTime / SlideSeconds);
            }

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
            // 오른쪽 아래는 플레이어 스탯 패널(PlayerStatHud)이 쓴다.
            float right = Mathf.Max(left + size, Screen.width - PlayerStatHud.ReservedWidth - RightMargin * scale);
            int perRow = Mathf.Max(1, Mathf.FloorToInt((right - left + gap) / (size + gap)));
            int rows = (items.Count + perRow - 1) / perRow;
            float pitch = size + gap * 2f;
            // 첫 줄이 위, 넘친 줄은 그 아래로 쌓인다. 평소에는 첫 줄만 제자리에 보이고 둘째 줄이 그 아래에서 흐릿하게 비쳐 "더 있다"를 알린다.
            // Tab 을 누르면 묶음 전체(첫 줄 포함)가 위로 올라와 모든 줄이 보인다.
            float baseY = PlayerStatHud.TextBottom - size; // 첫 줄 아래 끝을 오른쪽 스탯 패널 맨 아래 글자("공격 속도")에 맞춘다
            float eased = 1f - ((1f - _slide) * (1f - _slide));
            float lift = (rows - 1) * pitch * eased;
            for (int i = 0; i < items.Count; i++)
            {
                int row = i / perRow;
                int column = i % perRow;
                float restAlpha = row == 0 ? 1f : (row == 1 ? PeekAlpha : 0f);
                float alpha = Mathf.Lerp(restAlpha, 1f, eased);
                if (alpha <= 0.01f)
                {
                    continue;
                }

                var slot = new Rect(left + column * (size + gap), baseY + (row * pitch) - lift, size, size);
                DrawIcon(slot, items[i], scale, alpha);
            }
        }

        private static void DrawIcon(Rect slot, CollectedItem item, float scale, float alpha)
        {
            Texture2D icon = Resources.Load<Texture2D>($"Items/{item.Id}");
            Color savedColor = GUI.color;
            if (icon != null)
            {
                icon.filterMode = FilterMode.Point;
                float shadow = ShadowOffset * scale;
                GUI.color = HudFade.Tint(new Color(ShadowColor.r, ShadowColor.g, ShadowColor.b, ShadowColor.a * alpha));
                GUI.DrawTexture(new Rect(slot.x + shadow, slot.y + shadow, slot.width, slot.height), icon, ScaleMode.ScaleToFit);
                GUI.color = HudFade.Tint(WithAlpha(HudTone.Tint, alpha));
                GUI.DrawTexture(slot, icon, ScaleMode.ScaleToFit);
            }
            else
            {
                GUI.color = HudFade.Tint(WithAlpha(HudTone.Tint, alpha));
                _letterStyle.fontSize = Mathf.RoundToInt(14f * scale);
                GUI.Label(slot, item.Id.Substring(0, 1).ToUpperInvariant(), _letterStyle);
            }

            if (item.Count > 1)
            {
                _countStyle.fontSize = Mathf.RoundToInt(11f * scale);
                GUI.Label(new Rect(slot.x, slot.y, slot.width - 3f * scale, slot.height - 1f * scale), item.Count.ToString(), _countStyle);
            }

            GUI.color = HudFade.Tint(savedColor);
            if (alpha >= 1f && HudTooltip.IsUnderCursor(slot))
            {
                HudTooltip.Offer(TitleOf(item), BodyOf(item.Id), slot);
            }
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a *= alpha;
            return color;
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
