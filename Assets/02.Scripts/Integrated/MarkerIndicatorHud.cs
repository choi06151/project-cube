using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 시설 이름표: 화면 안에 들어온 시설(시그니처 건물·모닥불·강화 시설·제단) 머리 위에 작은 이름표를 그린다. OnGUI 안에서 부른다.
    /// 화면 밖 가장자리 화살표는 디렉터 결정(2026-12-14)으로 뺐다. 먼 곳은 M 큰 지도와 GPS 목적지(<see cref="ExplorationMap"/>)로 찾는다.
    /// PROVISIONAL(확정 아님): 크기·여백·색.
    /// </summary>
    internal static class MarkerIndicatorHud
    {
        private const float OnScreenInset = 30f;
        private const float TagLift = 2.4f;

        // 디렉터 결정 2026-12-15: 시설 이름은 코앞에 다가갔을 때만 보인다. PROVISIONAL(확정 아님): 거리(월드 단위).
        private const float NearRadius = 6f;

        private static GUIStyle _text;

        public static void Draw(Camera camera, MapMarkerBoard board, Vector3 playerPosition)
        {
            if (camera == null || board == null || Event.current.type != EventType.Repaint)
            {
                return;
            }

            EnsureStyles();
            var screen = new Rect(OnScreenInset, OnScreenInset, Screen.width - (2f * OnScreenInset), Screen.height - (2f * OnScreenInset));
            foreach (MapMarker marker in board.Markers)
            {
                if ((marker.Position - playerPosition).sqrMagnitude > NearRadius * NearRadius)
                {
                    continue;
                }

                Vector3 sp = camera.WorldToScreenPoint(marker.Position + (Vector3.up * TagLift));
                var gui = new Vector2(sp.x, Screen.height - sp.y);
                if (sp.z > 0f && screen.Contains(gui))
                {
                    DrawTag(gui, marker);
                }
            }
        }

        private static void DrawTag(Vector2 at, MapMarker marker)
        {
            string text = marker.Label;
            Vector2 size = _text.CalcSize(new GUIContent(text));
            var box = new Rect(at.x - (size.x * 0.5f) - 6f, at.y - size.y - 4f, size.x + 12f, size.y + 2f);
            Fill(box, new Color(0f, 0f, 0f, 0.55f));
            Fill(new Rect(box.x, box.yMax - 2f, box.width, 2f), MapMarker.ColorOf(marker.Kind));
            GUI.Label(box, text, _text);
        }

        private static void Fill(Rect rect, Color color)
        {
            Color saved = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = saved;
        }

        private static void EnsureStyles()
        {
            if (_text != null)
            {
                return;
            }

            _text = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold };
            _text.normal.textColor = Color.white;
        }
    }
}
