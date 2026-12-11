using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 상호작용할 수 있는 물건 옆에 "F - 나뭇가지 장착" 같은 안내를 띄운다(OnGUI 안에서 <see cref="Draw"/> 호출).
    /// 바닥 무기의 등급선은 놓일 때부터 보이며(<see cref="GradeOutlineSprites"/>), 손이 닿을 때는 이 안내에 등급 이름이 붙는다.
    /// </summary>
    public static class InteractPrompt
    {
        // PROVISIONAL(확정 아님): 글자 크기·오프셋은 시험값이다.
        private const int FontSize = 16;
        private const float PaddingX = 10f;
        private const float Height = 28f;
        private const float OffsetRight = 26f;

        private static GUIStyle _style;
        private static Texture2D _background;

        /// <summary>월드 좌표 <paramref name="world"/> 의 오른쪽 옆에 <paramref name="text"/> 를 그린다.</summary>
        public static void Draw(Camera camera, Vector3 world, string text)
        {
            if (camera == null)
            {
                return;
            }

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = FontSize,
                    alignment = TextAnchor.MiddleLeft,
                    wordWrap = false,
                };
                _style.normal.textColor = Color.white;
                _background = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
                _background.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.7f));
                _background.Apply();
            }

            Vector3 screen = camera.WorldToScreenPoint(world);
            if (screen.z <= 0f)
            {
                return;
            }

            var content = new GUIContent(text);
            Vector2 size = _style.CalcSize(content);
            float width = size.x + PaddingX * 2f;
            float height = Mathf.Max(Height, size.y + 10f);
            var box = new Rect(screen.x + OffsetRight, Screen.height - screen.y - height * 0.5f, width, height);
            GUI.DrawTexture(box, _background);
            GUI.Label(new Rect(box.x + PaddingX, box.y, width, height), content, _style);
        }
    }
}
