using System;
using System.Collections.Generic;
using CUBE.Inventory;
using CUBE.Loot;
using CUBE.Shared;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 화면 왼쪽 세로 "군계 시너지" 열(디렉터 결정 2026-12-16, 롤체 특성 방식). 모은 아이템이 하나라도 있는 군계마다 줄 하나를 두고,
    /// 왼쪽에 군계 아이콘, 오른쪽에 시너지 이름(군계 이름)과 모은 수/다음 단계 수를 적는다.
    /// 다른 HUD(하트·상태 줄·주무기 패널)와 같은 느낌으로 바탕 없이 아이콘 그림자와 글자 외곽선만 쓰고, 왼쪽 끝은 하트 왼쪽 끝에 맞춘다.
    /// 단계가 열리면 아이콘이 또렷해지고 글자가 군계 색이 된다. 줄에 마우스를 올리면 단계 숫자와 모은 아이템 이름을 <see cref="HudTooltip"/> 으로 보여 준다.
    /// 열은 플레이어 상태 줄(<see cref="PlayerStatusHud"/>) 바로 아래에서 시작하고 주무기 정보 패널 위에서 끝난다. OnGUI 안에서 부른다.
    /// 단계별 효과는 아직 정해지지 않았다(기획 대기).
    /// </summary>
    public static class BiomeSynergyHud
    {
        // PROVISIONAL(확정 아님): 간격·글자 크기·꺼진 아이콘 투명도는 시험값이다. 아이콘 도안은 HudGlyphs 의 "biome-군계" 도안(원화 없음).
        // 디렉터 요청 2026-12-16: 상태 줄 아이콘보다 1.2배, 이어서 전체를 1.3배 더(= 1.56배). 글자·줄 간격은 아이콘 높이에 비례. PROVISIONAL(확정 아님)
        private const float IconScale = 1.2f * 1.3f;
        private const float TopGap = 10f;
        private const float BottomGap = 12f;
        private const int RowGapDots = 2;
        private const int TextGapDots = 2;
        private const float IdleAlpha = 0.5f;

        private static GUIStyle _nameStyle;
        private static GUIStyle _infoStyle;

        /// <summary>열을 그린다.</summary>
        public static void Draw(CollectedItems items)
        {
            if (items == null || items.Count == 0)
            {
                return;
            }

            IReadOnlyList<BiomeSynergyEntry> standing = BiomeSynergy.Standing(items, BiomeOfItem);
            if (standing.Count == 0)
            {
                return;
            }

            EnsureStyles();
            float scale = Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);
            int factor = PlayerStatusHud.PixelFactor; // 상태 줄 아이콘과 같은 도트 크기
            float icon = HudGlyphs.TextureSize * factor * IconScale;
            float gap = RowGapDots * factor;
            float top = PlayerStatusHud.Bottom + (TopGap * scale);
            float bottom = WeaponInfoHud.Top() - (BottomGap * scale);
            for (int i = 0; i < standing.Count; i++)
            {
                float y = top + (i * (icon + gap));
                if (y + icon > bottom)
                {
                    break;
                }

                DrawRow(new Rect(HeartHud.Left, y, icon, icon), standing[i], items, factor);
            }
        }

        private static string BiomeOfItem(string itemId)
        {
            return ThreeBiomeCatalogData.Catalog.Find(itemId)?.BiomeId;
        }

        private static BiomeKind KindOf(string biomeId)
        {
            foreach (BiomeKind kind in Enum.GetValues(typeof(BiomeKind)))
            {
                if (BiomeMap.IdOf(kind) == biomeId)
                {
                    return kind;
                }
            }

            return BiomeKind.Grass;
        }

        private static void DrawRow(Rect iconRect, BiomeSynergyEntry entry, CollectedItems items, int factor)
        {
            BiomeKind kind = KindOf(entry.BiomeId);
            Color biomeColor = WorldSelectHud.BiomeColor(kind);
            bool active = entry.Tier > 0;

            // 아이콘: 상태 줄과 같은 도트 그림 + 그림자. 아직 단계가 없으면 흐리게.
            HudGlyphs.Draw(iconRect, $"biome-{entry.BiomeId}", _nameStyle, dropShadow: true, alpha: active ? 1f : IdleAlpha);

            // 글자: 주무기 패널과 같은 도트 글꼴·외곽선. 줄 높이는 아이콘 높이의 절반.
            float line = iconRect.height * 0.5f;
            float outline = Mathf.Max(1f, Mathf.Floor(factor * 0.5f));
            int fontSize = Mathf.Max(10, Mathf.RoundToInt(iconRect.height * 0.36f));
            _nameStyle.fontSize = fontSize;
            _infoStyle.fontSize = fontSize;
            _nameStyle.normal.textColor = active ? biomeColor : WorldSelectHud.DimText;
            _infoStyle.normal.textColor = WorldSelectHud.DimText;
            float textX = iconRect.xMax + (TextGapDots * factor);
            float textWidth = Mathf.Max(90f, iconRect.height * 3.2f);
            WorldSelectHud.PixelLabel(new Rect(textX, iconRect.y, textWidth, line), BiomeMap.DisplayName(kind), _nameStyle, outline);
            string progress = entry.Next > 0 ? $"{entry.Count}/{entry.Next}" : $"{entry.Count} 최고";
            Rect infoRect = new(textX, iconRect.y + line, textWidth, line);
            WorldSelectHud.PixelLabel(infoRect, progress, _infoStyle, outline);

            // 열린 단계 네모는 디렉터 요청(2026-12-16)으로 뺐다. 단계는 호버 툴팁과 "n/다음" 숫자로 알린다.
            var hit = new Rect(iconRect.x, iconRect.y, (textX + textWidth) - iconRect.x, iconRect.height);
            if (HudTooltip.IsUnderCursor(hit))
            {
                HudTooltip.Offer($"{BiomeMap.DisplayName(kind)} 시너지", TooltipBody(entry, items), hit, TooltipSide.Right);
            }
        }

        private static string TooltipBody(BiomeSynergyEntry entry, CollectedItems items)
        {
            var text = new System.Text.StringBuilder();
            IReadOnlyList<int> thresholds = BiomeSynergy.TierThresholds;
            for (int i = 0; i < thresholds.Count; i++)
            {
                text.Append(i + 1 == entry.Tier ? "▶ " : string.Empty).Append(thresholds[i]).Append("종: 효과 미정\n");
            }

            text.Append("\n모은 아이템 ").Append(entry.Count).Append("종");
            foreach (string id in BiomeSynergy.ItemsOf(entry.BiomeId, items, BiomeOfItem))
            {
                text.Append("\n· ").Append(ThreeBiomeCatalogData.NameOf(id));
            }

            return text.ToString();
        }

        private static void EnsureStyles()
        {
            Font font = WorldSelectHud.PixelFont();
            if (_nameStyle != null && _nameStyle.font == font)
            {
                return;
            }

            _nameStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = false, font = font };
            _infoStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = false, font = font };
        }
    }
}
