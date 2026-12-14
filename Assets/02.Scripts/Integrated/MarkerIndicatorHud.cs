using System.Collections.Generic;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 시설 표시(2026-12-14 디렉터 요청 "표시 추가"): 화면 안 시설은 머리 위 작은 이름표, 화면 밖 시설은 그 방향의 화면 가장자리에
    /// 화살표·이름·거리를 그린다. 방향은 지면 위 카메라 오른쪽·위쪽 축으로 재서 아주 먼 곳(카메라 뒤)도 맞는다. OnGUI 안에서 부른다.
    /// PROVISIONAL(확정 아님): 크기·여백·개수 제한·색.
    /// </summary>
    internal static class MarkerIndicatorHud
    {
        private const float EdgeMargin = 46f;
        private const float OnScreenInset = 30f;
        private const float TagLift = 2.4f;
        private const int MaxOffscreenCampfires = 2;

        private static readonly List<(MapMarker Marker, float Distance)> Sorted = new();
        private static readonly List<Rect> Placed = new();
        private static GUIStyle _text;
        private static GUIStyle _arrow;

        public static void Draw(Camera camera, Vector3 player, MapMarkerBoard board)
        {
            if (camera == null || board == null || Event.current.type != EventType.Repaint)
            {
                return;
            }

            EnsureStyles();
            Sorted.Clear();
            foreach (MapMarker marker in board.Markers)
            {
                Vector3 flat = marker.Position - player;
                flat.y = 0f;
                Sorted.Add((marker, flat.magnitude));
            }

            Sorted.Sort((a, b) => a.Distance.CompareTo(b.Distance));
            Placed.Clear();
            Vector3 right = ViewBasis.Right(camera);
            Vector3 up = ViewBasis.Up(camera);
            var screen = new Rect(OnScreenInset, OnScreenInset, Screen.width - (2f * OnScreenInset), Screen.height - (2f * OnScreenInset));
            int campfiresShown = 0;
            foreach ((MapMarker marker, float distance) in Sorted)
            {
                Vector3 sp = camera.WorldToScreenPoint(marker.Position + (Vector3.up * TagLift));
                var gui = new Vector2(sp.x, Screen.height - sp.y);
                if (sp.z > 0f && screen.Contains(gui))
                {
                    DrawTag(gui, marker);
                    continue;
                }

                bool campfire = marker.Kind == MapMarkerKind.Campfire || marker.Kind == MapMarkerKind.CampfireLit;
                if (campfire && ++campfiresShown > MaxOffscreenCampfires)
                {
                    continue;
                }

                Vector3 offset = marker.Position - player;
                var dir = new Vector2(Vector3.Dot(offset, right), -Vector3.Dot(offset, up));
                if (dir.sqrMagnitude < 0.0001f)
                {
                    continue;
                }

                DrawEdge(dir.normalized, marker, distance);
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

        // 화면 가운데에서 dir 쪽으로 가다 가장자리(여백 안)에 닿는 점에 화살표와 글자를 둔다.
        private static void DrawEdge(Vector2 dir, MapMarker marker, float distance)
        {
            var center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            float halfW = (Screen.width * 0.5f) - EdgeMargin;
            float halfH = (Screen.height * 0.5f) - EdgeMargin;
            float scale = Mathf.Min(halfW / Mathf.Max(Mathf.Abs(dir.x), 0.0001f), halfH / Mathf.Max(Mathf.Abs(dir.y), 0.0001f));
            Vector2 at = center + (dir * scale);
            Color color = MapMarker.ColorOf(marker.Kind);

            float angle = (Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg) + 90f;
            Matrix4x4 saved = GUI.matrix;
            Color savedColor = GUI.color;
            GUIUtility.RotateAroundPivot(angle, at);
            GUI.color = new Color(0f, 0f, 0f, 0.7f);
            GUI.Label(new Rect(at.x - 13f, at.y - 13f, 28f, 28f), "▲", _arrow);
            GUI.color = color;
            GUI.Label(new Rect(at.x - 14f, at.y - 14f, 28f, 28f), "▲", _arrow);
            GUI.matrix = saved;
            GUI.color = savedColor;

            string text = $"{marker.Label} {distance:0}m";
            Vector2 size = _text.CalcSize(new GUIContent(text));
            // 글자는 화살표보다 화면 안쪽에 둔다.
            Vector2 inward = at - (dir * 30f);
            var box = new Rect(Mathf.Clamp(inward.x - (size.x * 0.5f) - 5f, 4f, Screen.width - size.x - 14f), Mathf.Clamp(inward.y - (size.y * 0.5f), 4f, Screen.height - size.y - 6f), size.x + 10f, size.y + 2f);

            // 같은 가장자리에 몰린 이름표가 겹치면 가장자리를 따라 비켜 놓는다(좌우 가장자리는 세로로, 위아래는 가로로).
            bool sideEdge = Mathf.Abs(at.x - center.x) >= halfW - 1f;
            for (int tries = 0; tries < 8 && Overlaps(box); tries++)
            {
                if (sideEdge)
                {
                    box.y = Mathf.Clamp(box.y + box.height + 3f, 4f, Screen.height - box.height - 4f);
                }
                else
                {
                    box.x = Mathf.Clamp(box.x - box.width - 6f, 4f, Screen.width - box.width - 4f);
                }
            }

            Placed.Add(box);
            Fill(box, new Color(0f, 0f, 0f, 0.55f));
            Fill(new Rect(box.x, box.y, 3f, box.height), color);
            GUI.Label(box, text, _text);
        }

        private static bool Overlaps(Rect box)
        {
            foreach (Rect other in Placed)
            {
                if (other.Overlaps(box))
                {
                    return true;
                }
            }

            return false;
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
            _arrow = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22 };
            _arrow.normal.textColor = Color.white;
        }
    }
}
