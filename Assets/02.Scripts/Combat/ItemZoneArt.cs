using System.Collections.Generic;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>누적 아이템이 땅·적에게 남긴 것의 색과 그림. 그림은 상자·HUD 와 같은 아이템 아이콘을 쓴다.</summary>
    public static class ItemZoneArt
    {
        // PROVISIONAL(확정 아님): 효과 갈래별 임시 색.
        private static readonly Color Water = new(0.38f, 0.72f, 1f);
        private static readonly Color Spark = new(0.62f, 0.95f, 1f);
        private static readonly Color Force = new(1f, 0.93f, 0.72f);
        private static readonly Color Earth = new(0.82f, 0.62f, 0.34f);
        private static readonly Color Scent = new(1f, 0.42f, 0.45f);
        private static readonly Color Other = new(0.92f, 0.88f, 0.8f);

        private static readonly Dictionary<string, Color> Colors = new()
        {
            ["032"] = Water,
            ["069"] = Water,
            ["072"] = Water,
            ["037"] = Water,
            ["006"] = Spark,
            ["034"] = Spark,
            ["G081"] = Spark,
            ["G025"] = Spark,
            ["005"] = Force,
            ["022"] = Force,
            ["G017"] = Force,
            ["004"] = Force,
            ["098"] = Force,
            ["112"] = Earth,
            ["016"] = Earth,
            ["042"] = new Color(0.5f, 0.36f, 0.24f),
            ["116"] = Scent,
            ["G094"] = Scent,
            ["G021"] = Scent,
        };

        private static readonly Dictionary<string, Sprite> Icons = new();

        /// <summary>이 아이템 효과의 색.</summary>
        public static Color ColorOf(string itemId) => Colors.TryGetValue(itemId, out Color color) ? color : Other;

        /// <summary>땅 위에 세울 아이템 그림. 원화가 없으면 작은 공 모양.</summary>
        public static Sprite IconOf(string itemId)
        {
            if (Icons.TryGetValue(itemId, out Sprite sprite) && sprite != null)
            {
                return sprite;
            }

            Texture2D texture = Resources.Load<Texture2D>($"Items/{itemId}");
            sprite = texture != null
                ? Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), WeaponVisualCatalog.PixelsPerUnit)
                : PixelShapes.Ball(9);
            Icons[itemId] = sprite;
            return sprite;
        }
    }
}
