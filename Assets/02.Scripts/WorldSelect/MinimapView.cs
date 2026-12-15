using CUBE.Shared;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 확대 화면 우측 상단 미니맵: 큐브 전체를 작은 입체 모양(보이는 세 면, 면마다 3×3 슬롯)으로 그리고 내 위치를 점으로 찍는다.
    /// 지금 걷는 면이 위로 오고 확대 카메라와 같은 각도로 돌아가, 화면 위쪽이 지도에서도 위쪽이다. IMGUI 라서 OnGUI 안에서 부른다.
    /// </summary>
    public sealed class MinimapView
    {
        // PROVISIONAL(확정 아님): 미니맵 크기·색. 디렉터 요청 2026-12-09(우측 상단, 큐브 전체 모양과 내 위치).
        private const float PanelSize = 210f;
        private const float Margin = 16f;
        private const float CellShrink = 0.9f;
        private const float Half = CubePlacement.AxisLength * 0.5f;

        // 지도 뒤 어두운 바탕만 남긴다(테두리 없음). PROVISIONAL(확정 아님): 투명도.
        private static readonly Color MapBackdrop = new(0.04f, 0.03f, 0.10f, 0.40f);

        // 안 가 본 칸을 덮는 어둠의 진하기(큰 지도 값에 곱한다). 전장의 시야를 적용하기 전까지 기본이 너무 어두워 옅게 둔다(디렉터 요청 2026-12-15). PROVISIONAL(확정 아님).
        private const float FogStrength = 0.4f;
        private static readonly Color StandingColor = new(1f, 0.78f, 0.22f, 1f);
        private static readonly Color DotColor = new(1f, 0.2f, 0.2f, 1f);

        private static readonly Vector3[] LocalNormals =
        {
            Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back,
        };

        private GUIStyle _lineStyle;
        private Material _lineMaterial;
        private Material _fogMaterial;

        /// <param name="explorer">걷는 중인 탐험.</param>
        /// <param name="cameraYawDegrees">확대 카메라의 방위각(도).</param>
        public void Draw(SlotExplorer explorer, float cameraYawDegrees, ExplorationMap map = null)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            // 디렉터 요청 2026-12-15: 큐브 화면 HUD 와 같은 픽셀 글꼴·외곽선으로 맞춘다.
            Font font = WorldSelectHud.PixelFont();
            if (_lineStyle == null || _lineStyle.font != font)
            {
                _lineStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperRight, richText = true, font = font, wordWrap = false };
            }

            // 디렉터 요청 2026-12-15: 큐브 화면 "지역 정보"와 같은 모양으로 꾸민다(배경 판·테두리 없이 구분선 + 외곽선 글자).
            float u = Mathf.Max(1f, Mathf.Round(Screen.height / 540f));
            int small = Mathf.RoundToInt(11f * u);
            Color accent = WorldSelectHud.BiomeColor(explorer.StandingBiome);
            float headerX = Screen.width - PanelSize - Margin;
            float headerY = Margin;
            float titleH = (small * 2) + (4f * u);
            _lineStyle.fontSize = small * 2; // 디렉터 요청 2026-12-15: 군계 이름은 큰 글자(작게 하면 눈에 안 띈다). 아래 줄 전에 small 로 되돌린다.
            // 디렉터 요청 2026-12-15: "현재 지형" 제목을 빼고 그 자리에 군계 이름을 넣는다.
            _lineStyle.normal.textColor = accent;
            WorldSelectHud.PixelLabel(new Rect(headerX, headerY, PanelSize, titleH), BiomeMap.DisplayName(explorer.StandingBiome), _lineStyle, u);
            WorldSelectHud.DrawDivider(headerX, headerY + titleH + (2f * u), PanelSize, accent, u, alignRight: true); // 큐브 화면 우측 패널과 같이 오른쪽 정렬
            float headerH = titleH + (2f * u) + (2f * u) + (4f * u);

            var panel = new Rect(headerX, headerY + headerH, PanelSize, PanelSize);
            int standing = explorer.StandingFaceSlotId;

            // 디렉터 요청 2026-12-15: 인게임 미니맵은 확대 화면을 위에서 내려다본 평범한 미니맵으로 한다. 큐브 모양은 M 큰 지도에서 보여 준다(DrawCube).
            DrawTopDown(explorer, cameraYawDegrees, map, panel);

            // 디렉터 요청 2026-12-15: 미니맵 위 "Top face" 글자는 지웠다.

            // docs/design/탐험-전투-HUD.md: 미니맵 바로 아래에 군계·날씨·안정도 표시. 군계 이름을 크게, 날씨·안정도를 아래 줄에 둔다.
            float infoY = panel.yMax + (4f * u);
            string weatherName = WeatherMap.DisplayName(explorer.StandingWeather);
            // 디렉터 요청 2026-12-11: 군계·날씨 옆에 현재 지역의 안정도를 함께 표시한다.
            WorldStability stability = explorer.Biomes != null
                ? StabilityJudge.Judge(explorer.Biomes, explorer.Placement, standing)
                : WorldStability.Unstable;
            string stabilityHex = ColorUtility.ToHtmlStringRGB(StabilityColor(stability));
            string weatherHex = ColorUtility.ToHtmlStringRGB(WorldSelectHud.WeatherColor(explorer.StandingWeather));

            _lineStyle.fontSize = small;
            _lineStyle.normal.textColor = WorldSelectHud.DimText;
            float lineH = small + (4f * u);
            WorldSelectHud.PixelLabel(new Rect(headerX, infoY, PanelSize, lineH), $"날씨  <color=#{weatherHex}>{weatherName}</color>", _lineStyle, u);
            WorldSelectHud.PixelLabel(
                new Rect(headerX, infoY + lineH, PanelSize, lineH),
                $"안정도  <color=#{stabilityHex}>{StabilityJudge.DisplayName(stability)}</color>",
                _lineStyle,
                u);
            GUI.color = HudFade.Tint(Color.white);
        }

        /// <summary>큐브 전체를 작은 입체 모양(보이는 세 면, 면마다 3×3 슬롯)으로 그리고 내 위치를 점으로 찍는다. M 큰 지도 화면이 부른다(디렉터 요청 2026-12-15).</summary>
        public void DrawCube(SlotExplorer explorer, float cameraYawDegrees, ExplorationMap map, Rect panel)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            EnsureResources();
            _pixelsPerUnit = panel.width / 5.25f; // 한 변 210 일 때 40
            Vector2 center = new(panel.center.x, panel.center.y + (panel.width * 12f / 210f));
            Quaternion inverseView = Quaternion.Inverse(Quaternion.Euler(SlotExplorer.DetailPitch, cameraYawDegrees, 0f));
            Vector3 towardViewer = Quaternion.Euler(SlotExplorer.DetailPitch, cameraYawDegrees, 0f) * Vector3.back;
            int standing = explorer.StandingFaceSlotId;

            Fill(panel, MapBackdrop);

            _lineMaterial.SetPass(0);
            GL.PushMatrix();
            GL.LoadPixelMatrix();
            GL.Begin(GL.QUADS);
            foreach (Vector3 normal in LocalNormals)
            {
                if (Vector3.Dot(normal, towardViewer) > 0.01f)
                {
                    DrawFace(explorer, normal, standing, center, inverseView, towardViewer);
                }
            }

            GL.End();
            GL.PopMatrix();

            // 지형 그림(2026-12-14): 지금 서 있는 면(미니맵 윗면)에는 군계 색 칸 대신 큰 지도와 같은 지형 그림을 붙인다.
            if (map != null)
            {
                Texture2D terrain = map.TerrainTexture(explorer);
                if (terrain != null)
                {
                    DrawFaceTexture(explorer, terrain, Vector3.up, center, inverseView);
                }
            }

            // 밝히기(2026-12-14): 보이는 면마다 안 간 곳을 어둡게 덮는다. 칸 그림은 그 면의 면 좌표(u, v)로 붙인다.
            if (map != null && map.Reveal != null)
            {
                foreach (Vector3 normal in LocalNormals)
                {
                    if (Vector3.Dot(normal, towardViewer) > 0.01f)
                    {
                        DrawFog(explorer, map, normal, center, inverseView);
                    }
                }
            }

            // 시설 표시(2026-12-14): 지금 면 위 시설을 종류 색 네모로 찍는다. 내 위치 점이 그 위에 오도록 먼저 그린다.
            DrawFeatures(explorer, map, center, inverseView);
            DrawMarkers(explorer, center, inverseView);

            // 디렉터 요청 2026-12-10: 슬롯 번호는 적지 않는다. 걷는 슬롯은 노란 칸과 빨간 점으로 알 수 있다.
            Vector2 fraction = explorer.FaceFraction;
            Vector2 dot = Project(new Vector3((fraction.x * CubePlacement.AxisLength) - Half, Half, (fraction.y * CubePlacement.AxisLength) - Half), center, inverseView);
            if (map != null && map.TryWaypointFraction(explorer, out Vector2 waypoint))
            {
                Vector2 pin = Project(new Vector3((waypoint.x * CubePlacement.AxisLength) - Half, Half, (waypoint.y * CubePlacement.AxisLength) - Half), center, inverseView);
                Fill(new Rect(pin.x - 5f, pin.y - 5f, 10f, 10f), Color.black);
                Fill(new Rect(pin.x - 4f, pin.y - 4f, 8f, 8f), new Color(0.35f, 1f, 0.55f, 1f));
            }

            Fill(new Rect(dot.x - 5f, dot.y - 5f, 10f, 10f), Color.white);
            Fill(new Rect(dot.x - 4f, dot.y - 4f, 8f, 8f), DotColor);
        }

        // 도트 아이콘(5x5 / 7x7). X = 아이콘 색, 바깥은 어두운 외곽선이 자동으로 붙는다. PROVISIONAL(확정 아님): 모양.
        private static readonly string[] StarIcon = { "..X..", ".XXX.", "XXXXX", ".XXX.", "..X.." };
        private static readonly string[] SquareIcon = { "XXXXX", "XXXXX", "XXXXX", "XXXXX", "XXXXX" };
        private static readonly string[] FlameIcon = { "..X..", ".XXX.", ".XXX.", "XXXXX", "XXXXX" };
        private static readonly string[] CrossIcon = { "..X..", "..X..", "XXXXX", "..X..", "..X.." };
        private static readonly Color IconOutline = new(0.13f, 0.09f, 0.27f, 1f);
        private static readonly Color ArrowColor = new(1f, 0.97f, 0.88f, 1f);

        // 슬롯 미니맵(디렉터 요청 2026-12-15): 지금 서 있는 슬롯 하나(면의 3x3 중 한 칸)를 사각형 그대로 보여 주고
        // 내 위치 화살표가 그 안에서 움직인다(가운데 고정 아님). 지도는 돌리지 않고 u = 오른쪽, v = 위(큰 지도와 같은 면 좌표).
        private void DrawTopDown(SlotExplorer explorer, float yaw, ExplorationMap map, Rect panel)
        {
            Fill(panel, new Color(0.04f, 0.03f, 0.10f, 0.85f)); // 아직 안 만든 곳. 게임 화면과 섞이지 않게 거의 불투명.
            const int slots = CubePlacement.AxisLength;
            float faceWidth = Mathf.Max(1, explorer.FaceWidth);
            Vector2 fraction = explorer.FaceFraction;
            int column = Mathf.Clamp(Mathf.FloorToInt(fraction.x * slots), 0, slots - 1);
            int row = Mathf.Clamp(Mathf.FloorToInt(fraction.y * slots), 0, slots - 1);
            var uv = new Rect(column / (float)slots, row / (float)slots, 1f / slots, 1f / slots);

            // 평면색 도트 지형(없으면 큰 지도용 그림으로 대신).
            Texture2D terrain = explorer.MiniMap != null ? explorer.MiniMap : (map != null ? map.TerrainTexture(explorer) : null);
            if (terrain != null)
            {
                GUI.color = HudFade.Tint(Color.white);
                GUI.DrawTextureWithTexCoords(panel, terrain, uv);
            }

            Texture2D fog = map != null && map.Reveal != null ? map.FogTexture(explorer.StandingFace, true) : null;
            if (fog != null)
            {
                // 안 가 본 곳은 지형 실루엣이 비치지 않게 완전히 어둡게 덮는다(디렉터 요청 2026-12-15).
                // 안개 칸이 번져 흐려 보이지 않게 이 그림만 최근접으로 그린다(큰 지도는 그대로 부드럽게).
                FilterMode keep = fog.filterMode;
                fog.filterMode = FilterMode.Point;
                GUI.color = HudFade.Tint(Color.white);
                GUI.DrawTextureWithTexCoords(panel, fog, uv);
                fog.filterMode = keep;
            }

            GUI.color = HudFade.Tint(Color.white);

            // 면 비율(0~1) → 패널 화면 좌표(이 슬롯 밖이면 패널 밖).
            Vector2 Place(Vector2 faceFraction)
            {
                return new Vector2(
                    panel.x + ((faceFraction.x - uv.x) / uv.width * panel.width),
                    panel.yMax - ((faceFraction.y - uv.y) / uv.height * panel.height));
            }

            bool Inside(Vector2 at, float margin) => at.x > panel.x + margin && at.x < panel.xMax - margin && at.y > panel.y + margin && at.y < panel.yMax - margin;

            if (map != null && map.Reveal != null)
            {
                foreach (CUBE.World.GroundFeature feature in map.RevealedFeatures(explorer))
                {
                    Vector2 at = Place(new Vector2(feature.CenterU, feature.CenterV) / faceWidth);
                    if (Inside(at, 4f))
                    {
                        Fill(new Rect(at.x - 3f, at.y - 3f, 6f, 6f), IconOutline);
                        Fill(new Rect(at.x - 2f, at.y - 2f, 4f, 4f), ExplorationMap.FeatureColor(feature.Kind));
                    }
                }
            }

            foreach (MapMarker marker in explorer.Markers.Markers)
            {
                explorer.ToFaceCoords(marker.Position, out float fineU, out float fineV);
                Vector2 at = Place(new Vector2(fineU, fineV) / faceWidth);
                if (Inside(at, 8f))
                {
                    DrawIcon(at, IconOf(marker.Kind), MapMarker.ColorOf(marker.Kind), 2f, 0f);
                }
            }

            if (map != null && map.TryWaypointFraction(explorer, out Vector2 waypoint))
            {
                Vector2 pin = Place(waypoint);
                pin.x = Mathf.Clamp(pin.x, panel.x + 6f, panel.xMax - 6f); // 슬롯 밖이어도 가장자리에 붙여 방향을 알려 준다.
                pin.y = Mathf.Clamp(pin.y, panel.y + 6f, panel.yMax - 6f);
                Fill(new Rect(pin.x - 5f, pin.y - 5f, 10f, 10f), Color.black);
                Fill(new Rect(pin.x - 4f, pin.y - 4f, 8f, 8f), new Color(0.35f, 1f, 0.55f, 1f));
            }

            // 내 위치: 실제로 움직이는 방향을 가리키는 삼각형. 서 있으면 마지막 방향을 유지한다. 지도는 돌리지 않으므로 면 좌표(u 오른쪽, v 위)의 이동을 그대로 쓴다.
            Vector2 heading = UpdateHeading(explorer, fraction, faceWidth, yaw);
            float angle = Mathf.Atan2(heading.x, -heading.y) * Mathf.Rad2Deg; // 위(0,-1)에서 시계 방향
            Vector2 me = Place(fraction);
            me.x = Mathf.Clamp(me.x, panel.x + 8f, panel.xMax - 8f);
            me.y = Mathf.Clamp(me.y, panel.y + 8f, panel.yMax - 8f);
            DrawTriangle(me, angle, 9f + 2f, IconOutline); // 외곽선(한 겹 크게)
            DrawTriangle(me, angle, 9f, ArrowColor);

            // 지도 테두리: 군계 색 얇은 선 + 네 모서리 꺾쇠.
            DrawFrame(panel, WorldSelectHud.BiomeColor(explorer.StandingBiome));
        }

        // 이동 방향 추적: 프레임마다 면 위 위치 변화를 읽어 부드럽게 따라간다. 면을 바꾸거나 순간이동하면 이어 붙이지 않는다.
        // PROVISIONAL(확정 아님): 최소 이동량·따라가는 속도.
        private const float HeadingMinMoveBlocks = 0.004f;
        private const float HeadingFollowPerSecond = 18f;
        private Vector2 _lastFraction;
        private int _lastFractionFace = -1;
        private int _headingFrame = -1;
        private Vector2 _heading;
        private bool _hasHeading;

        private Vector2 UpdateHeading(SlotExplorer explorer, Vector2 fraction, float faceWidth, float yaw)
        {
            if (!_hasHeading)
            {
                // 아직 움직인 적 없으면 4방향 바라보기로 시작한다.
                Vector2 start = FacingVector(explorer.Facing);
                float r = yaw * Mathf.Deg2Rad;
                _heading = new Vector2((start.x * Mathf.Cos(r)) - (start.y * Mathf.Sin(r)), (start.x * Mathf.Sin(r)) + (start.y * Mathf.Cos(r)));
                _hasHeading = true;
            }

            if (_headingFrame == Time.frameCount)
            {
                return _heading;
            }

            _headingFrame = Time.frameCount;
            int face = explorer.StandingFace;
            if (face == _lastFractionFace)
            {
                Vector2 delta = fraction - _lastFraction;
                float blocks = delta.magnitude * faceWidth;
                // 한 프레임에 면의 1/5 넘게 움직였으면 이동이 아니라 순간이동(진입·면 전환)으로 본다.
                if (blocks >= HeadingMinMoveBlocks && delta.magnitude < 0.2f)
                {
                    var target = new Vector2(delta.x, -delta.y).normalized; // v 가 위, GUI y 는 아래
                    float follow = 1f - Mathf.Exp(-HeadingFollowPerSecond * Time.unscaledDeltaTime);
                    Vector2 blended = Vector2.Lerp(_heading, target, follow);
                    _heading = blended.sqrMagnitude > 0.0001f ? blended.normalized : target;
                }
            }

            _lastFraction = fraction;
            _lastFractionFace = face;
            return _heading;
        }

        // 내 위치 표시: 단순한 이등변 세모(꼭짓점이 바라보는 쪽). degrees 는 위에서 시계 방향. radius 는 중심에서 꼭짓점까지 화면 픽셀.
        private static void DrawTriangle(Vector2 center, float degrees, float radius, Color color)
        {
            float rad = degrees * Mathf.Deg2Rad;
            var forward = new Vector2(Mathf.Sin(rad), -Mathf.Cos(rad)); // GUI 좌표(y 아래)
            var side = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            Vector2 tip = center + (forward * radius);
            Vector2 back = center - (forward * radius * 0.7f);
            Vector2 left = back - (side * radius * 0.75f);
            Vector2 right = back + (side * radius * 0.75f);

            // GL 로 그리면 IMGUI 사각형들 뒤에 깔려서, 같은 IMGUI 순서로 한 줄(1px)씩 채운다.
            float top = Mathf.Min(tip.y, Mathf.Min(left.y, right.y));
            float bottom = Mathf.Max(tip.y, Mathf.Max(left.y, right.y));
            for (float y = Mathf.Floor(top); y < bottom; y += 1f)
            {
                float sample = y + 0.5f;
                float minX = float.MaxValue;
                float maxX = float.MinValue;
                AccumulateEdge(tip, right, sample, ref minX, ref maxX);
                AccumulateEdge(right, left, sample, ref minX, ref maxX);
                AccumulateEdge(left, tip, sample, ref minX, ref maxX);
                if (maxX > minX)
                {
                    float x0 = Mathf.Round(minX);
                    Fill(new Rect(x0, y, Mathf.Max(1f, Mathf.Round(maxX) - x0), 1f), color);
                }
            }
        }

        private static void AccumulateEdge(Vector2 a, Vector2 b, float y, ref float minX, ref float maxX)
        {
            if ((a.y <= y && b.y > y) || (b.y <= y && a.y > y))
            {
                float x = a.x + ((y - a.y) / (b.y - a.y) * (b.x - a.x));
                minX = Mathf.Min(minX, x);
                maxX = Mathf.Max(maxX, x);
            }
        }

        // 화면 기준 방향 → GUI 좌표(y 아래) 방향 벡터.
        private static Vector2 FacingVector(CUBE.Player.PlayerFacing facing)
        {
            switch (facing)
            {
                case CUBE.Player.PlayerFacing.East: return new Vector2(1f, 0f);
                case CUBE.Player.PlayerFacing.North: return new Vector2(0f, -1f);
                case CUBE.Player.PlayerFacing.West: return new Vector2(-1f, 0f);
                default: return new Vector2(0f, 1f);
            }
        }

        private static string[] IconOf(MapMarkerKind kind)
        {
            switch (kind)
            {
                case MapMarkerKind.Signature: return StarIcon;
                case MapMarkerKind.Smithy: return SquareIcon;
                case MapMarkerKind.Campfire:
                case MapMarkerKind.CampfireLit: return FlameIcon;
                default: return CrossIcon;
            }
        }

        // 비트맵 아이콘을 도트 한 칸 = px 화면 픽셀로 그린다. degrees 만큼 시계 방향으로 돌리고(0이면 그대로), 바깥 한 칸은 어두운 외곽선.
        private static void DrawIcon(Vector2 center, string[] bitmap, Color color, float px, float degrees)
        {
            int n = bitmap.Length;
            int m = bitmap[0].Length;
            float half = (n - 1) * 0.5f;
            float halfM = (m - 1) * 0.5f;
            float rad = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            bool turned = Mathf.Abs(degrees % 90f) > 0.01f;
            float cellSize = turned ? px * 1.4f : px; // 비스듬히 돌릴 때 칸 사이 틈을 메운다.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int rr = 0; rr < n; rr++)
                {
                    for (int cc = 0; cc < m; cc++)
                    {
                        if (bitmap[rr][cc] != 'X')
                        {
                            continue;
                        }

                        float dx = cc - halfM;
                        float dy = rr - half;
                        float x = center.x + (((dx * cos) - (dy * sin)) * px);
                        float y = center.y + (((dx * sin) + (dy * cos)) * px);
                        x = Mathf.Round(x / px) * px; // 도트 격자에 맞춘다.
                        y = Mathf.Round(y / px) * px;
                        if (pass == 0)
                        {
                            float o = cellSize + px; // 외곽선: 한 칸 더 크게
                            Fill(new Rect(x - (o * 0.5f), y - (o * 0.5f), o, o), IconOutline);
                        }
                        else
                        {
                            Fill(new Rect(x - (cellSize * 0.5f), y - (cellSize * 0.5f), cellSize, cellSize), color);
                        }
                    }
                }
            }
        }

        // 도트 느낌의 테두리: 옅은 한 줄 + 네 모서리의 짧은 꺾쇠. PROVISIONAL(확정 아님): 두께·길이·투명도.
        private static void DrawFrame(Rect rect, Color accent)
        {
            var soft = new Color(accent.r, accent.g, accent.b, 0.55f);
            Fill(new Rect(rect.x, rect.y, rect.width, 1f), soft);
            Fill(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), soft);
            Fill(new Rect(rect.x, rect.y, 1f, rect.height), soft);
            Fill(new Rect(rect.xMax - 1f, rect.y, 1f, rect.height), soft);
            const float Arm = 8f;
            const float Thick = 2f;
            var bright = new Color(accent.r, accent.g, accent.b, 1f);
            foreach (float cx in new[] { rect.x, rect.xMax - Thick })
            {
                foreach (float cy in new[] { rect.y, rect.yMax - Thick })
                {
                    bool left = cx == rect.x;
                    bool top = cy == rect.y;
                    Fill(new Rect(left ? cx : cx - (Arm - Thick), cy, Arm, Thick), bright);
                    Fill(new Rect(cx, top ? cy : cy - (Arm - Thick), Thick, Arm), bright);
                }
            }
        }

        private void EnsureResources()
        {
            if (_lineMaterial != null)
            {
                return;
            }

            _lineMaterial = new Material(Shader.Find("Hidden/Internal-Colored")) { hideFlags = HideFlags.HideAndDontSave };
            _lineMaterial.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
            _lineMaterial.SetInt(ShaderIds.Cull, (int)UnityEngine.Rendering.CullMode.Off);
        }

        // 면 하나의 밝히기 그림. 미니맵 면 좌표(지금 면이 위)의 네 꼭짓점을 큐브 좌표로 바꾼 뒤 그 면의 면 좌표 비율을 텍스처 좌표로 쓴다.
        private void DrawFog(SlotExplorer explorer, ExplorationMap map, Vector3 normal, Vector2 center, Quaternion inverseView)
        {
            Int3 worldNormal = ToWorldNormal(explorer, normal);
            int face = FaceSlots.FaceOfNormal(worldNormal);
            Texture2D fog = map.FogTexture(face);
            if (fog == null)
            {
                return;
            }

            DrawFaceTexture(explorer, fog, normal, center, inverseView, FogStrength);
        }

        // 면 하나에 텍스처를 얹는다(꼭짓점의 면 좌표 비율을 텍스처 좌표로 쓴다).
        private void DrawFaceTexture(SlotExplorer explorer, Texture2D texture, Vector3 normal, Vector2 center, Quaternion inverseView, float alpha = 1f)
        {
            Int3 worldNormal = ToWorldNormal(explorer, normal);
            if (_fogMaterial == null)
            {
                Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default");
                _fogMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            }

            FaceFrame frame = FaceFrame.ForNormal(worldNormal, CubePlacement.AxisLength);
            Vector3 axisA = normal.y != 0f ? Vector3.right : normal.x != 0f ? Vector3.up : Vector3.right;
            Vector3 axisB = normal.y != 0f ? Vector3.forward : normal.x != 0f ? Vector3.forward : Vector3.up;
            Vector3 faceCenter = normal * Half;
            _fogMaterial.mainTexture = texture;
            _fogMaterial.SetPass(0);
            GL.PushMatrix();
            GL.LoadPixelMatrix();
            GL.Begin(GL.QUADS);
            GL.Color(new Color(1f, 1f, 1f, alpha));
            float h = Half;
            foreach (Vector2 corner in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
            {
                Vector3 local = faceCenter + (axisA * (corner.x * h)) + (axisB * (corner.y * h));
                Vector3 world = ToCube(explorer, local);
                float u = (Dot(world, frame.Right) + Half) / CubePlacement.AxisLength;
                float v = (Dot(world, frame.Forward) + Half) / CubePlacement.AxisLength;
                GL.TexCoord2(u, v);
                Vertex(local, center, inverseView);
            }

            GL.End();
            GL.PopMatrix();
        }

        // 미니맵 면 좌표계의 점 → 큐브 중심 원점 좌표(한 변 3).
        private static Vector3 ToCube(SlotExplorer explorer, Vector3 local)
        {
            Int3 right = explorer.FaceRight;
            Int3 up = explorer.FaceNormal;
            Int3 forward = explorer.FaceForward;
            return new Vector3(
                (right.X * local.x) + (up.X * local.y) + (forward.X * local.z),
                (right.Y * local.x) + (up.Y * local.y) + (forward.Y * local.z),
                (right.Z * local.x) + (up.Z * local.y) + (forward.Z * local.z));
        }

        private static float Dot(Vector3 a, Int3 b) => (a.x * b.X) + (a.y * b.Y) + (a.z * b.Z);

        // 화면 규모 지형물(2026-12-14): 가 본 칸 안의 것만 작은 점으로. 지형 그림 캐시는 큰 지도와 같이 쓴다.
        private void DrawFeatures(SlotExplorer explorer, ExplorationMap map, Vector2 center, Quaternion inverseView)
        {
            if (map == null || map.Reveal == null)
            {
                return;
            }

            float width = Mathf.Max(1, explorer.FaceWidth);
            foreach (CUBE.World.GroundFeature feature in map.RevealedFeatures(explorer))
            {
                Vector2 at = Project(new Vector3((feature.CenterU / width * CubePlacement.AxisLength) - Half, Half, (feature.CenterV / width * CubePlacement.AxisLength) - Half), center, inverseView);
                Fill(new Rect(at.x - 2f, at.y - 2f, 4f, 4f), ExplorationMap.FeatureColor(feature.Kind));
            }
        }

        private void DrawMarkers(SlotExplorer explorer, Vector2 center, Quaternion inverseView)
        {
            float width = Mathf.Max(1, explorer.FaceWidth);
            foreach (MapMarker marker in explorer.Markers.Markers)
            {
                explorer.ToFaceCoords(marker.Position, out float fineU, out float fineV);
                float fx = Mathf.Clamp01(fineU / width);
                float fy = Mathf.Clamp01(fineV / width);
                Vector2 at = Project(new Vector3((fx * CubePlacement.AxisLength) - Half, Half, (fy * CubePlacement.AxisLength) - Half), center, inverseView);
                float size = marker.Kind == MapMarkerKind.Signature ? 9f : 7f;
                Fill(new Rect(at.x - (size * 0.5f) - 1f, at.y - (size * 0.5f) - 1f, size + 2f, size + 2f), new Color(0f, 0f, 0f, 0.85f));
                Fill(new Rect(at.x - (size * 0.5f), at.y - (size * 0.5f), size, size), MapMarker.ColorOf(marker.Kind));
            }
        }

        /// <summary>안정도 글자 색(어두운 패널 위). 큐브 화면 HUD 도 같은 색을 쓴다.</summary>
        public static Color StabilityColor(WorldStability stability)
        {
            switch (stability)
            {
                case WorldStability.Perfect:
                    return new Color(0.55f, 0.85f, 1f);
                case WorldStability.Stable:
                    return new Color(0.42f, 0.88f, 0.56f);
                case WorldStability.PartiallyStable:
                    return new Color(1f, 0.85f, 0.4f);
                default:
                    return new Color(1f, 0.5f, 0.45f);
            }
        }

        // 면 좌표계(u = x, 높이 = y, v = z, 큐브 중심이 원점, 한 변 3)에서 normal 쪽 바깥면을 3×3 칸으로 칠한다.
        private void DrawFace(SlotExplorer explorer, Vector3 normal, int standing, Vector2 center, Quaternion inverseView, Vector3 towardViewer)
        {
            Vector3 axisA = normal.y != 0f ? Vector3.right : normal.x != 0f ? Vector3.up : Vector3.right;
            Vector3 axisB = normal.y != 0f ? Vector3.forward : normal.x != 0f ? Vector3.forward : Vector3.up;
            float shade = 0.62f + (0.38f * Mathf.Clamp01(Vector3.Dot(normal, towardViewer)));
            Vector3 faceCenter = normal * Half;
            Int3 worldNormal = ToWorldNormal(explorer, normal);

            for (int i = 0; i < CubePlacement.AxisLength; i++)
            {
                for (int j = 0; j < CubePlacement.AxisLength; j++)
                {
                    Vector3 cellCenter = faceCenter + (axisA * (i + 0.5f - Half)) + (axisB * (j + 0.5f - Half));
                    // 칸 하나 = 슬롯(작은 큐브의 노출 면) 하나. 그린 면의 바깥 방향으로 그 슬롯을 읽는다.
                    int slotId = explorer.FaceSlotIdAtGrid(ToGrid(explorer, cellCenter - (normal * 0.1f)), worldNormal);
                    Color color = slotId == standing
                        ? StandingColor
                        : explorer.Biomes != null
                            ? BiomePalette.MinimapColor(explorer.Biomes.OfFaceSlot(slotId), slotId)
                            : SlotTint(slotId);
                    GL.Color(new Color(color.r * shade, color.g * shade, color.b * shade, 1f)); // 2026-12-15: 글자와 밝기를 맞추려고 HudTone 뮤트를 거치지 않는다.
                    float h = 0.5f * CellShrink;
                    Vertex(cellCenter - (axisA * h) - (axisB * h), center, inverseView);
                    Vertex(cellCenter + (axisA * h) - (axisB * h), center, inverseView);
                    Vertex(cellCenter + (axisA * h) + (axisB * h), center, inverseView);
                    Vertex(cellCenter - (axisA * h) + (axisB * h), center, inverseView);
                }
            }
        }

        // 면 좌표계의 축 단위 법선 → 월드 법선.
        private static Int3 ToWorldNormal(SlotExplorer explorer, Vector3 local)
        {
            Int3 right = explorer.FaceRight;
            Int3 up = explorer.FaceNormal;
            Int3 forward = explorer.FaceForward;
            return new Int3(
                Mathf.RoundToInt((right.X * local.x) + (up.X * local.y) + (forward.X * local.z)),
                Mathf.RoundToInt((right.Y * local.x) + (up.Y * local.y) + (forward.Y * local.z)),
                Mathf.RoundToInt((right.Z * local.x) + (up.Z * local.y) + (forward.Z * local.z)));
        }

        // 면 좌표계의 점 → 월드 슬롯 격자 위치(0~2).
        private static Int3 ToGrid(SlotExplorer explorer, Vector3 local)
        {
            Int3 right = explorer.FaceRight;
            Int3 up = explorer.FaceNormal;
            Int3 forward = explorer.FaceForward;
            float x = (right.X * local.x) + (up.X * local.y) + (forward.X * local.z);
            float y = (right.Y * local.x) + (up.Y * local.y) + (forward.Y * local.z);
            float z = (right.Z * local.x) + (up.Z * local.y) + (forward.Z * local.z);
            int max = CubePlacement.AxisLength - 1;
            return new Int3(
                Mathf.Clamp(Mathf.FloorToInt(x + Half), 0, max),
                Mathf.Clamp(Mathf.FloorToInt(y + Half), 0, max),
                Mathf.Clamp(Mathf.FloorToInt(z + Half), 0, max));
        }

        // 슬롯마다 풀색 안에서 조금씩 달라 보이게 해 이웃과 구분한다.
        private static Color SlotTint(int slotId)
        {
            float t = (slotId * 37 % 100) / 100f;
            return Color.Lerp(new Color(0.42f, 0.62f, 0.42f), new Color(0.62f, 0.72f, 0.5f), t);
        }

        private static float _pixelsPerUnit = 40f;

        private static Vector2 Project(Vector3 local, Vector2 center, Quaternion inverseView)
        {
            Vector3 view = inverseView * local;
            return new Vector2(center.x + (view.x * _pixelsPerUnit), center.y - (view.y * _pixelsPerUnit));
        }

        private static void Vertex(Vector3 local, Vector2 center, Quaternion inverseView)
        {
            Vector2 p = Project(local, center, inverseView);
            GL.Vertex3(p.x, p.y, 0f);
        }

        private static void Fill(Rect rect, Color color)
        {
            Color saved = GUI.color;
            GUI.color = HudFade.Tint(color);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = saved;
        }
    }
}
