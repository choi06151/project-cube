using CUBE.Inventory;
using CUBE.Relics;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 시험용 유물 판. 만든 유물을 눌러서 얻고 다시 눌러서 버린다. 조합을 비교하려고 두었고 정식 획득 화면이 아니다. PROVISIONAL(확정 아님).
    /// OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// </summary>
    public static class RelicTestHud
    {
        private const int Columns = 6;
        private const float Slot = 48f;
        private const float Gap = 8f;
        private const float Pad = 12f;
        private const float Header = 24f;
        private const float Button = 22f;

        private static readonly Color Panel = new(0.03f, 0.05f, 0.1f, 0.88f);
        private static readonly Color Off = new(1f, 1f, 1f, 0.32f);
        private static GUIStyle _title;
        private static GUIStyle _button;

        private static float Scale => Mathf.Clamp(Mathf.Round(Screen.height / 720f), 1f, 3f);

        private static int Rows => (RelicCatalog.All.Count + Columns - 1) / Columns;

        /// <summary>마우스(화면 좌표, 아래가 0)가 판 위에 있는가. 그 위의 클릭은 공격으로 쓰지 않는다.</summary>
        public static bool Covers(Vector2 mouse) => Area().Contains(new Vector2(mouse.x, Screen.height - mouse.y));

        /// <summary>판을 그리고, 눌린 유물을 목록에 넣거나 뺀다.</summary>
        public static void Draw(CollectedItems items)
        {
            float scale = Scale;
            _title ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            _button ??= new GUIStyle(GUI.skin.button);
            _title.fontSize = Mathf.RoundToInt(13f * scale);
            _button.fontSize = Mathf.RoundToInt(11f * scale);

            Rect area = Area();
            Fill(area, Panel);
            GUI.Label(new Rect(area.x + (Pad * scale), area.y + (4f * scale), area.width, Header * scale), "유물 시험판 (U 로 닫기)", _title);
            for (int i = 0; i < RelicCatalog.All.Count; i++)
            {
                DrawSlot(RelicCatalog.All[i], items, SlotAt(area, i, scale), scale);
            }

            float y = area.yMax - ((Button + 8f) * scale);
            float width = 84f * scale;
            if (GUI.Button(new Rect(area.x + (Pad * scale), y, width, Button * scale), "전부 얻기", _button))
            {
                SetAll(items, true);
            }

            if (GUI.Button(new Rect(area.x + (Pad * scale) + width + (Gap * scale), y, width, Button * scale), "전부 버리기", _button))
            {
                SetAll(items, false);
            }
        }

        private static void DrawSlot(RelicEntry entry, CollectedItems items, Rect slot, float scale)
        {
            bool held = items.Contains(entry.Id);
            Color grade = GradePalette.ColorOf(entry.Grade);
            Fill(slot, held ? new Color(grade.r, grade.g, grade.b, 0.35f) : new Color(1f, 1f, 1f, 0.05f));
            if (held)
            {
                Fill(new Rect(slot.x, slot.yMax - (2f * scale), slot.width, 2f * scale), grade);
            }

            var icon = Resources.Load<Texture2D>($"Items/{entry.Id}");
            if (icon != null)
            {
                Color saved = GUI.color;
                GUI.color = held ? Color.white : Off;
                float side = 32f * scale;
                GUI.DrawTexture(new Rect(slot.center.x - (side * 0.5f), slot.center.y - (side * 0.5f), side, side), icon);
                GUI.color = saved;
            }

            if (HudTooltip.IsUnderCursor(slot))
            {
                HudTooltip.Offer(entry.Name, $"{entry.Effect}\n태그: {entry.Tags}", slot, TooltipSide.Below);
            }

            if (GUI.Button(slot, GUIContent.none, GUIStyle.none))
            {
                Set(items, entry.Id, !held);
            }
        }

        private static void SetAll(CollectedItems items, bool on)
        {
            foreach (RelicEntry entry in RelicCatalog.All)
            {
                Set(items, entry.Id, on);
            }
        }

        private static void Set(CollectedItems items, string id, bool on)
        {
            if (on && !items.Contains(id))
            {
                items.Add(id);
            }

            while (!on && items.Remove(id))
            {
            }
        }

        private static Rect Area()
        {
            float scale = Scale;
            float width = ((Columns * (Slot + Gap)) - Gap + (Pad * 2f)) * scale;
            float height = (Header + 6f + (Rows * (Slot + Gap)) + Button + 12f) * scale;
            return new Rect((Screen.width - width) * 0.5f, 56f * scale, width, height);
        }

        private static Rect SlotAt(Rect area, int index, float scale)
        {
            float pitch = (Slot + Gap) * scale;
            return new Rect(
                area.x + (Pad * scale) + (index % Columns * pitch), area.y + ((Header + 6f) * scale) + (index / Columns * pitch), Slot * scale, Slot * scale);
        }

        private static void Fill(Rect rect, Color colour)
        {
            Color saved = GUI.color;
            GUI.color = colour;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = saved;
        }
    }
}
