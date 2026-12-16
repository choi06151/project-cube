using CUBE.Inventory;
using CUBE.Loot;
using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 화면 왼쪽 세로 "발동 아이템" 열(디렉터 결정 2026-12-16, 시너지 열을 대신한다). 효과가 작동하는 누적 아이템마다 칸 하나를 두고,
    /// 그 아이템의 발동 조건이 충족된 순간(<see cref="ItemActivity"/>)에 칸이 밝아지며 테두리가 빛났다가 서서히 꺼진다.
    /// 마우스를 올리면 칸 오른쪽에 <see cref="HudTooltip"/> 으로 이름·설명·발동 조건을 띄운다.
    /// 열은 플레이어 상태 줄(<see cref="PlayerStatusHud"/>) 바로 아래에서 시작하고, 주무기 칸에 닿기 전에 다음 열로 넘어간다. OnGUI 안에서 부른다.
    /// </summary>
    public static class ItemActivityHud
    {
        // PROVISIONAL(확정 아님): 칸 크기·간격·위치·색·꺼져 있을 때의 투명도는 시험값이다.
        private const float SlotSize = 30f;
        private const float Gap = 6f;
        private const float Left = 12f;
        private const float TopGap = 10f;
        private const float BottomGap = 12f;
        private const float IdleAlpha = 0.4f;

        private static readonly Color SlotColor = new(0.05f, 0.06f, 0.1f, 0.72f);
        private static readonly Color EdgeColor = new(1f, 0.78f, 0.35f, 1f);

        private static GUIStyle _letterStyle;
        private static GUIStyle _countStyle;

        /// <summary>열을 그린다. <paramref name="now"/> 는 <see cref="ItemActivity.Mark"/> 와 같은 시계의 현재 시각.</summary>
        public static void Draw(CollectedItems items, ItemActivity activity, float now)
        {
            if (items == null || activity == null || items.Count == 0)
            {
                return;
            }

            EnsureStyles();
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            float size = SlotSize * scale;
            float gap = Gap * scale;
            float top = PlayerStatusHud.Bottom + (TopGap * scale);
            // 주무기 정보 패널(이름·조건 줄) 맨 위에 닿기 전에 끝낸다.
            float bottom = WeaponInfoHud.Top() - (BottomGap * scale);
            int perColumn = Mathf.Max(1, Mathf.FloorToInt((bottom - top + gap) / (size + gap)));
            int shown = 0;
            for (int i = 0; i < items.Count; i++)
            {
                CollectedItem item = items[i];
                if (!ItemActivity.HasEffect(item.Id))
                {
                    continue;
                }

                int column = shown / perColumn;
                int row = shown % perColumn;
                var slot = new Rect((Left * scale) + (column * (size + gap)), top + (row * (size + gap)), size, size);
                DrawSlot(slot, item, activity.Brightness(item.Id, now), scale);
                shown++;
            }
        }

        private static void DrawSlot(Rect slot, CollectedItem item, float brightness, float scale)
        {
            float line = Mathf.Max(1f, scale);
            Color saved = GUI.color;
            GUI.color = HudFade.Tint(SlotColor);
            GUI.DrawTexture(slot, Texture2D.whiteTexture);

            // 켜진 만큼 테두리가 빛나고 아이콘이 또렷해진다. 꺼져 있어도 어떤 아이템인지는 알아볼 만큼 남긴다.
            if (brightness > 0f)
            {
                var edge = new Color(EdgeColor.r, EdgeColor.g, EdgeColor.b, brightness);
                GUI.color = HudFade.Tint(edge);
                GUI.DrawTexture(new Rect(slot.x, slot.y, slot.width, line), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(slot.x, slot.yMax - line, slot.width, line), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(slot.x, slot.y, line, slot.height), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(slot.xMax - line, slot.y, line, slot.height), Texture2D.whiteTexture);
            }

            float alpha = Mathf.Lerp(IdleAlpha, 1f, brightness);
            Color tint = HudTone.Tint;
            tint.a = alpha;
            GUI.color = HudFade.Tint(tint);
            Texture2D icon = Resources.Load<Texture2D>($"Items/{item.Id}");
            if (icon != null)
            {
                icon.filterMode = FilterMode.Point;
                GUI.DrawTexture(slot, icon, ScaleMode.ScaleToFit);
            }
            else
            {
                _letterStyle.fontSize = Mathf.RoundToInt(14f * scale);
                GUI.Label(slot, item.Id.Substring(0, 1).ToUpperInvariant(), _letterStyle);
            }

            if (item.Count > 1)
            {
                _countStyle.fontSize = Mathf.RoundToInt(11f * scale);
                GUI.Label(new Rect(slot.x, slot.y, slot.width - (2f * scale), slot.height - scale), item.Count.ToString(), _countStyle);
            }

            GUI.color = saved;
            if (HudTooltip.IsUnderCursor(slot))
            {
                HudTooltip.Offer(TitleOf(item), BodyOf(item.Id), slot, TooltipSide.Right);
            }
        }

        private static string TitleOf(CollectedItem item)
        {
            string name = ThreeBiomeCatalogData.NameOf(item.Id);
            return item.Count > 1 ? $"{name} ×{item.Count}" : name;
        }

        private static string BodyOf(string id)
        {
            return $"{ThreeBiomeCatalogData.DescriptionOf(id)}\n발동: {ItemChainTerms.TextOf(id)}";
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
