using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 탐험 지도(디렉터 요청 2026-12-14): 플레이어가 지나간 곳 밝히기(미니맵·큰 지도에서 안 간 곳은 어둡게),
    /// M 키 큰 지도, 큰 지도에서 찍는 GPS 목적지와 필드의 목적지 안내 화살표. 판 단위로 기록하고 새 판에서 비운다.
    /// 밝힌 칸 계산은 Runtime <see cref="ExplorationReveal"/>. IMGUI 그리기는 OnGUI 안에서 부른다.
    /// PROVISIONAL(확정 아님): 밝히는 반경·칸 크기·지도 크기·색·도착 거리.
    /// </summary>
    public sealed class ExplorationMap
    {
        private const int RevealCell = 24;
        private const float TerrainJobBudgetMs = 3f;
        private const float RevealRadiusBlocks = 56f;
        private const float ArriveMeters = 6f;
        private const float GuideRadius = 120f;
        private const float ArrowSize = 36f;

        private static readonly Color Unrevealed = new(0.02f, 0.03f, 0.07f, 0.78f);
        private static readonly Color WaypointColor = new(0.35f, 1f, 0.55f, 1f);

        private static readonly Color UnrevealedOpaque = new(0.02f, 0.03f, 0.07f, 1f);

        private readonly Texture2D[] _fog = new Texture2D[FaceSlots.FaceCount];
        private readonly int[] _fogVersion = new int[FaceSlots.FaceCount];
        private readonly Texture2D[] _fogOpaque = new Texture2D[FaceSlots.FaceCount];
        private readonly int[] _fogOpaqueVersion = new int[FaceSlots.FaceCount];
        private Color32[] _pixels;
        private Texture2D _arrow;
        private GUIStyle _text;
        private GUIStyle _big;
        private int _waypointFace = -1;
        private Vector2 _waypoint;

        /// <summary>판 단위 밝힌 칸. 탐험 화면에 처음 들어올 때 면 너비로 만든다.</summary>
        public ExplorationReveal Reveal { get; private set; }

        /// <summary>큰 지도가 열려 있는가. 열려 있으면 클릭이 공격으로 가지 않게 전투 쪽이 막는다.</summary>
        public bool IsOpen { get; private set; }

        /// <summary>목적지가 있는가.</summary>
        public bool HasWaypoint => _waypointFace >= 0;

        /// <summary>새 판: 밝힌 곳·목적지·큰 지도를 비운다.</summary>
        public void ResetRun()
        {
            Reveal?.Clear();
            _waypointFace = -1;
            IsOpen = false;
        }

        /// <summary>탐험 중 매 프레임: 둘레 밝히기, M 키, 목적지 도착 확인.</summary>
        public void Tick(SlotExplorer explorer, Keyboard keyboard)
        {
            if (explorer == null)
            {
                IsOpen = false;
                return;
            }

            if (Reveal == null || Reveal.CellsPerSide != Mathf.Max(1, explorer.FaceWidth / RevealCell))
            {
                Reveal = new ExplorationReveal(explorer.FaceWidth, RevealCell);
            }

            if (explorer.IsArrivalReady)
            {
                // 미니맵이 뜨기 전에는 예산을 늘려 빨리 띄운다(PROVISIONAL, 확정 아님).
                explorer.StepTerrainJobs(explorer.MiniMap == null ? TerrainJobBudgetMs * 2.5f : TerrainJobBudgetMs);
            }

            Vector2 at = explorer.FaceFraction * explorer.FaceWidth;
            Reveal.Reveal(explorer.StandingFace, at.x, at.y, RevealRadiusBlocks);

            if (keyboard != null && keyboard.mKey.wasPressedThisFrame)
            {
                IsOpen = !IsOpen;
            }

            if (HasWaypoint && _waypointFace == explorer.StandingFace)
            {
                float meters = (_waypoint - at).magnitude * DetailWorld.BlockSize;
                if (meters <= ArriveMeters)
                {
                    _waypointFace = -1;
                }
            }
        }

        /// <summary>Esc: 큰 지도가 열려 있으면 닫고 true(탐험 나가기 대신).</summary>
        public bool TryClose()
        {
            if (!IsOpen)
            {
                return false;
            }

            IsOpen = false;
            return true;
        }

        /// <summary>면의 밝히기 그림(칸 하나 = 화소 하나, 가로 = u, 세로 = v). 안 간 곳은 어두운 반투명, 간 곳은 투명.</summary>
        /// <param name="face">면 번호.</param>
        /// <param name="opaque">true 면 안 간 곳을 지형이 비치지 않게 완전히 덮는다(슬롯 미니맵용).</param>
        public Texture2D FogTexture(int face, bool opaque = false)
        {
            if (Reveal == null || (uint)face >= FaceSlots.FaceCount)
            {
                return null;
            }

            Texture2D[] cache = opaque ? _fogOpaque : _fog;
            int[] versions = opaque ? _fogOpaqueVersion : _fogVersion;
            int side = Reveal.CellsPerSide;
            Texture2D texture = cache[face];
            if (texture == null || texture.width != side)
            {
                texture = new Texture2D(side, side, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                cache[face] = texture;
                versions[face] = -1;
            }

            if (versions[face] != Reveal.Version(face))
            {
                versions[face] = Reveal.Version(face);
                if (_pixels == null || _pixels.Length != side * side)
                {
                    _pixels = new Color32[side * side];
                }

                Color32 dark = opaque ? UnrevealedOpaque : Unrevealed;
                Color32 clear = new(0, 0, 0, 0);
                for (int u = 0; u < side; u++)
                {
                    for (int v = 0; v < side; v++)
                    {
                        _pixels[(v * side) + u] = Reveal.IsRevealed(face, u, v) ? clear : dark;
                    }
                }

                texture.SetPixels32(_pixels);
                texture.Apply(false);
            }

            return texture;
        }

        /// <summary>미니맵이 지금 면 위에 목적지를 찍을 때 쓰는 면 좌표 비율(0~1). 다른 면이면 false.</summary>
        public bool TryWaypointFraction(SlotExplorer explorer, out Vector2 fraction)
        {
            fraction = default;
            if (!HasWaypoint || explorer == null || _waypointFace != explorer.StandingFace)
            {
                return false;
            }

            fraction = _waypoint / Mathf.Max(1, explorer.FaceWidth);
            return true;
        }

        /// <summary>
        /// 큰 지도(M): 화면 가운데에 지금 면을 위에서 본 지도. 카메라 방위에 맞춰 돌려 화면 위 = 지도 위.
        /// 왼쪽 클릭 = 목적지 찍기, 오른쪽 클릭 = 목적지 지우기.
        /// </summary>
        public void DrawExpanded(SlotExplorer explorer, float cameraYawDegrees)
        {
            if (!IsOpen || explorer == null)
            {
                return;
            }

            EnsureStyles();
            // 카메라 방위만큼 돌리므로, 돌린 정사각형의 둘레 상자가 화면 안(짧은 변의 84%)에 들도록 크기를 줄인다.
            float turn = cameraYawDegrees * Mathf.Deg2Rad;
            float spread = Mathf.Abs(Mathf.Cos(turn)) + Mathf.Abs(Mathf.Sin(turn));
            float size = Mathf.Min(Screen.width, Screen.height) * 0.84f / spread;
            var map = new Rect((Screen.width - size) * 0.5f, (Screen.height - size) * 0.5f, size, size);
            Vector2 pivot = map.center;
            GUI.color = HudFade.Tint(new Color(0f, 0f, 0f, 0.55f));
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(Color.white);

            HandleClick(explorer, map, pivot, cameraYawDegrees);

            Matrix4x4 saved = GUI.matrix;
            GUIUtility.RotateAroundPivot(-cameraYawDegrees, pivot);
            int slots = CubePlacement.AxisLength;
            float slotSize = size / slots;
            int face = explorer.StandingFace;
            GUI.color = HudFade.Tint(new Color(0.04f, 0.05f, 0.08f, 1f));
            GUI.DrawTexture(map, Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(Color.white);
            if ((uint)face < FaceSlots.FaceCount)
            {
                // 지형 그림(군계 색 + 물·용암 + 높이 음영)은 Tick이 도착 뒤 조금씩 만든다. 아직이면 어두운 바탕만 보인다.
                Texture2D terrain = explorer.TerrainMap;
                if (terrain != null)
                {
                    GUI.DrawTexture(map, terrain);
                }
            }

            // 슬롯 경계: 큰 덩어리(군계 슬롯)의 구분을 옅은 선으로 남긴다.
            GUI.color = HudFade.Tint(new Color(0f, 0f, 0f, 0.35f));
            for (int k = 1; k < slots; k++)
            {
                GUI.DrawTexture(new Rect(map.x + (k * slotSize) - 1f, map.y, 2f, size), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(map.x, map.y + (k * slotSize) - 1f, size, 2f), Texture2D.whiteTexture);
            }

            GUI.color = HudFade.Tint(Color.white);
            Texture2D fog = FogTexture(explorer.StandingFace);
            if (fog != null)
            {
                GUI.DrawTexture(map, fog);
            }

            DrawFeatureMarkers(explorer, map, face);

            foreach (MapMarker marker in explorer.Markers.Markers)
            {
                explorer.ToFaceCoords(marker.Position, out float fu, out float fv);
                Vector2 p = ToMap(map, new Vector2(fu, fv) / Mathf.Max(1, explorer.FaceWidth));
                Square(p, 12f, MapMarker.ColorOf(marker.Kind));
            }

            if (TryWaypointFraction(explorer, out Vector2 wp))
            {
                Vector2 p = ToMap(map, wp);
                Square(p, 16f, WaypointColor);
                GUI.color = HudFade.Tint(Color.black);
                GUI.DrawTexture(new Rect(p.x - 2f, p.y - 22f, 4f, 16f), Texture2D.whiteTexture);
            }

            Vector2 me = ToMap(map, explorer.FaceFraction);
            Square(me, 14f, Color.white);
            Square(me, 9f, new Color(1f, 0.2f, 0.2f));
            GUI.matrix = saved;
            GUI.color = HudFade.Tint(Color.white);

            GUI.Label(new Rect(0f, 8f, Screen.width, 30f), "<b>지도</b>  왼쪽 클릭: 목적지 찍기 · 오른쪽 클릭: 지우기 · M/Esc: 닫기", _big);
            GUI.Label(new Rect(0f, Screen.height - 52f, Screen.width, 22f), "<color=#EBA85C>■</color> 돌출 암반   <color=#E0E0EB>■</color> 바위 능선   <color=#80BDFA>■</color> 분지   <color=#A87042>■</color> 도랑", _text);
            GUI.Label(new Rect(0f, Screen.height - 30f, Screen.width, 22f), $"밝힌 곳 {Reveal.RevealedFraction(explorer.StandingFace) * 100f:0.0}%", _text);
        }

        private readonly System.Collections.Generic.List<GroundFeature> _revealedScratch = new();

        /// <summary>지금 면의 지형 그림(미니맵 윗면에 붙인다). 아직 만드는 중이면 null.</summary>
        public Texture2D TerrainTexture(SlotExplorer explorer)
        {
            return (uint)explorer.StandingFace >= FaceSlots.FaceCount ? null : explorer.TerrainMap;
        }

        /// <summary>지금 면의 지형물 중 가 본 칸 안에 있는 것(재사용 목록). 지형 그림·목록은 면마다 처음 한 번만 만든다.</summary>
        public System.Collections.Generic.List<GroundFeature> RevealedFeatures(SlotExplorer explorer)
        {
            _revealedScratch.Clear();
            int face = explorer.StandingFace;
            if ((uint)face >= FaceSlots.FaceCount || Reveal == null)
            {
                return _revealedScratch;
            }

            int cells = Reveal.CellsPerSide;
            foreach (GroundFeature feature in explorer.TerrainFeatures())
            {
                int cu = Mathf.Clamp((int)(feature.CenterU / RevealCell), 0, cells - 1);
                int cv = Mathf.Clamp((int)(feature.CenterV / RevealCell), 0, cells - 1);
                if (Reveal.IsRevealed(face, cu, cv))
                {
                    _revealedScratch.Add(feature);
                }
            }

            return _revealedScratch;
        }

        // 가 본 곳(밝힌 칸) 안에 있는 화면 규모 지형물만 찍는다. 안 가 본 곳의 지형물을 지도가 미리 알려 주지 않는다.
        private void DrawFeatureMarkers(SlotExplorer explorer, Rect map, int face)
        {
            if ((uint)face >= FaceSlots.FaceCount || Reveal == null)
            {
                return;
            }

            float width = Mathf.Max(1, explorer.FaceWidth);
            int cells = Reveal.CellsPerSide;
            foreach (GroundFeature feature in explorer.TerrainFeatures())
            {
                int cu = Mathf.Clamp((int)(feature.CenterU / RevealCell), 0, cells - 1);
                int cv = Mathf.Clamp((int)(feature.CenterV / RevealCell), 0, cells - 1);
                if (!Reveal.IsRevealed(face, cu, cv))
                {
                    continue;
                }

                Vector2 p = ToMap(map, new Vector2(feature.CenterU, feature.CenterV) / width);
                Square(p, 9f, FeatureColor(feature.Kind));
            }
        }

        /// <summary>지형물 종류별 지도 표시 색. PROVISIONAL(확정 아님).</summary>
        public static Color FeatureColor(GroundFeatureKind kind)
        {
            switch (kind)
            {
                case GroundFeatureKind.Outcrop: return new Color(0.92f, 0.66f, 0.36f);
                case GroundFeatureKind.Ridge: return new Color(0.88f, 0.88f, 0.92f);
                case GroundFeatureKind.Basin: return new Color(0.50f, 0.74f, 0.98f);
                default: return new Color(0.66f, 0.44f, 0.26f);
            }
        }

        /// <summary>필드의 목적지 안내: 화면 안이면 목적지 위에 표시, 밖이면 캐릭터 둘레에 방향 화살표와 거리.</summary>
        public void DrawGuide(Camera camera, SlotExplorer explorer)
        {
            if (IsOpen || camera == null || explorer == null || !HasWaypoint || Event.current.type != EventType.Repaint)
            {
                return;
            }

            EnsureStyles();
            if (_waypointFace != explorer.StandingFace)
            {
                GUI.Label(new Rect((Screen.width * 0.5f) - 160f, 70f, 320f, 22f), "목적지는 다른 면에 있다 (M 으로 확인)", _text);
                return;
            }

            if (!explorer.TrySurfaceGroundPoint(Mathf.FloorToInt(_waypoint.x), Mathf.FloorToInt(_waypoint.y), out Vector3 target))
            {
                return;
            }

            Vector3 player = explorer.Focus;
            Vector3 offset = target - player;
            offset.y = 0f;
            float meters = offset.magnitude;
            Vector3 screen = camera.WorldToScreenPoint(target + (Vector3.up * 1.5f));
            var gui = new Vector2(screen.x, Screen.height - screen.y);
            if (screen.z > 0f && new Rect(20f, 20f, Screen.width - 40f, Screen.height - 40f).Contains(gui))
            {
                Square(gui, 14f, WaypointColor);
                GUI.Label(new Rect(gui.x - 60f, gui.y - 32f, 120f, 20f), $"목적지 {meters:0}m", _text);
                return;
            }

            Vector3 right = camera.transform.right;
            right.y = 0f;
            Vector3 up = camera.transform.forward;
            up.y = 0f;
            var dir = new Vector2(Vector3.Dot(offset, right.normalized), -Vector3.Dot(offset, up.normalized));
            if (dir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            dir.Normalize();

            // 해상도가 높아도 같은 비율로 보이게 720p 기준으로 키운다.
            float ui = Mathf.Max(1f, Screen.height / 720f);
            float arrowSize = ArrowSize * ui;
            float radius = GuideRadius * ui;
            Vector3 feet = camera.WorldToScreenPoint(player);
            Vector2 center = new(feet.x, Screen.height - feet.y);
            Vector2 at = center + (dir * radius);
            float angle = (Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg) + 90f;
            Texture2D arrow = ArrowTexture();
            Matrix4x4 saved = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, at);
            GUI.color = HudFade.Tint(new Color(0f, 0f, 0f, 0.75f));
            GUI.DrawTexture(new Rect(at.x - (arrowSize * 0.5f) - 3f, at.y - (arrowSize * 0.5f) - 3f, arrowSize + 6f, arrowSize + 6f), arrow);
            GUI.color = HudFade.Tint(WaypointColor);
            GUI.DrawTexture(new Rect(at.x - (arrowSize * 0.5f), at.y - (arrowSize * 0.5f), arrowSize, arrowSize), arrow);
            GUI.matrix = saved;
            GUI.color = HudFade.Tint(Color.white);

            // 거리 글자는 화살표 바깥쪽에 둔다.
            _text.fontSize = Mathf.RoundToInt(13f * ui);
            string text = $"목적지 {meters:0}m";
            Vector2 size = _text.CalcSize(new GUIContent(text));
            Vector2 label = center + (dir * (radius + arrowSize + (size.x * 0.5f * Mathf.Abs(dir.x)) + (size.y * Mathf.Abs(dir.y))));
            var box = new Rect(label.x - (size.x * 0.5f) - 6f, label.y - (size.y * 0.5f) - 2f, size.x + 12f, size.y + 4f);
            GUI.color = HudFade.Tint(new Color(0f, 0f, 0f, 0.6f));
            GUI.DrawTexture(box, Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(Color.white);
            GUI.Label(box, text, _text);
            _text.fontSize = 13;
        }

        // 위를 가리키는 화살표(뾰족한 머리 + 꼬리, 흰색, 바깥 투명). 색은 GUI.color 로 입힌다.
        private Texture2D ArrowTexture()
        {
            if (_arrow != null)
            {
                return _arrow;
            }

            const int Size = 32;
            _arrow = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[Size * Size];
            float mid = (Size - 1) * 0.5f;
            for (int y = 0; y < Size; y++)
            {
                // 텍스처 y 는 아래에서 위. 위쪽 60% 는 뾰족한 머리(위로 갈수록 좁다), 아래쪽은 가는 꼬리.
                bool head = y >= 12;
                float half = head ? (Size - 1 - y) * 0.6f : 3f;
                for (int x = 0; x < Size; x++)
                {
                    bool inside = Mathf.Abs(x - mid) <= half && y >= 1;
                    pixels[(y * Size) + x] = inside ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
                }
            }

            _arrow.SetPixels32(pixels);
            _arrow.Apply(false);
            return _arrow;
        }

        private void HandleClick(SlotExplorer explorer, Rect map, Vector2 pivot, float yaw)
        {
            Event e = Event.current;
            if (e.type != EventType.MouseDown)
            {
                return;
            }

            if (e.button == 1)
            {
                _waypointFace = -1;
                e.Use();
                return;
            }

            if (e.button != 0)
            {
                return;
            }

            // 화면에서 돌린 만큼 되돌려 지도 위 점을 찾는다.
            Vector2 local = Rotate(e.mousePosition - pivot, yaw) + pivot;
            if (!map.Contains(local))
            {
                return;
            }

            float fu = (local.x - map.x) / map.width;
            float fv = 1f - ((local.y - map.y) / map.height);
            _waypoint = new Vector2(fu, fv) * explorer.FaceWidth;
            _waypointFace = explorer.StandingFace;
            e.Use();
        }

        // 면 비율(u 오른쪽, v 위) → 돌리기 전 지도 화면 좌표.
        private static Vector2 ToMap(Rect map, Vector2 fraction)
        {
            return new Vector2(map.x + (Mathf.Clamp01(fraction.x) * map.width), map.yMax - (Mathf.Clamp01(fraction.y) * map.height));
        }

        private static Vector2 Rotate(Vector2 v, float degrees)
        {
            float r = degrees * Mathf.Deg2Rad;
            float c = Mathf.Cos(r);
            float s = Mathf.Sin(r);
            return new Vector2((v.x * c) - (v.y * s), (v.x * s) + (v.y * c));
        }

        private static void Square(Vector2 center, float size, Color color)
        {
            GUI.color = HudFade.Tint(new Color(0f, 0f, 0f, 0.85f));
            GUI.DrawTexture(new Rect(center.x - (size * 0.5f) - 1f, center.y - (size * 0.5f) - 1f, size + 2f, size + 2f), Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(color);
            GUI.DrawTexture(new Rect(center.x - (size * 0.5f), center.y - (size * 0.5f), size, size), Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(Color.white);
        }

        private void EnsureStyles()
        {
            if (_text != null)
            {
                return;
            }

            _text = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold, richText = true };
            _text.normal.textColor = Color.white;
            _big = new GUIStyle(_text) { fontSize = 17 };
        }
    }
}
