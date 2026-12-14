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
        private const float PixelsPerUnit = 40f;
        private const float Margin = 16f;
        private const float CellShrink = 0.9f;
        private const float Half = CubePlacement.AxisLength * 0.5f;

        private static readonly Color PanelColor = new(0.05f, 0.07f, 0.13f, 0.72f);
        private static readonly Color StandingColor = new(1f, 0.78f, 0.22f, 1f);
        private static readonly Color DotColor = new(1f, 0.2f, 0.2f, 1f);

        private static readonly Vector3[] LocalNormals =
        {
            Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back,
        };

        private GUIStyle _label;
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

            if (_label == null)
            {
                _label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, richText = true };
                _label.normal.textColor = Color.white;
            }

            if (_lineMaterial == null)
            {
                _lineMaterial = new Material(Shader.Find("Hidden/Internal-Colored")) { hideFlags = HideFlags.HideAndDontSave };
                _lineMaterial.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
                _lineMaterial.SetInt(ShaderIds.Cull, (int)UnityEngine.Rendering.CullMode.Off);
            }

            var panel = new Rect(Screen.width - PanelSize - Margin, Margin, PanelSize, PanelSize);
            Vector2 center = new(panel.center.x, panel.center.y + 12f);
            Quaternion inverseView = Quaternion.Inverse(Quaternion.Euler(SlotExplorer.DetailPitch, cameraYawDegrees, 0f));
            Vector3 towardViewer = Quaternion.Euler(SlotExplorer.DetailPitch, cameraYawDegrees, 0f) * Vector3.back;
            int standing = explorer.StandingFaceSlotId;

            Fill(panel, PanelColor);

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

            GUI.Label(new Rect(panel.x, panel.y + 4f, panel.width, 18f), $"<b>{FaceName(explorer.FaceNormal)}</b> face", _label);

            // docs/design/탐험-전투-HUD.md: 미니맵 바로 아래에 "군계 · 날씨" 문구 표시.
            var infoBar = new Rect(panel.x, panel.yMax + 6f, panel.width, 28f);
            Fill(infoBar, PanelColor);
            string biomeName = BiomeMap.DisplayName(explorer.StandingBiome);
            string weatherName = WeatherMap.DisplayName(explorer.StandingWeather);
            // 디렉터 요청 2026-12-11: 군계·날씨 옆에 현재 지역의 안정도를 함께 표시한다.
            WorldStability stability = explorer.Biomes != null
                ? StabilityJudge.Judge(explorer.Biomes, explorer.Placement, standing)
                : WorldStability.Unstable;
            string stabilityHex = ColorUtility.ToHtmlStringRGB(StabilityColor(stability));
            GUI.Label(infoBar, $"<b>{biomeName} · {weatherName} · <color=#{stabilityHex}>{StabilityJudge.DisplayName(stability)}</color></b>", _label);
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

            DrawFaceTexture(explorer, fog, normal, center, inverseView);
        }

        // 면 하나에 텍스처를 얹는다(꼭짓점의 면 좌표 비율을 텍스처 좌표로 쓴다).
        private void DrawFaceTexture(SlotExplorer explorer, Texture2D texture, Vector3 normal, Vector2 center, Quaternion inverseView)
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
            GL.Color(Color.white);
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
                    GL.Color(HudTone.Apply(new Color(color.r * shade, color.g * shade, color.b * shade, 1f)));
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

        private static Vector2 Project(Vector3 local, Vector2 center, Quaternion inverseView)
        {
            Vector3 view = inverseView * local;
            return new Vector2(center.x + (view.x * PixelsPerUnit), center.y - (view.y * PixelsPerUnit));
        }

        private static void Vertex(Vector3 local, Vector2 center, Quaternion inverseView)
        {
            Vector2 p = Project(local, center, inverseView);
            GL.Vertex3(p.x, p.y, 0f);
        }

        private static string FaceName(Int3 normal)
        {
            if (normal.Y != 0)
            {
                return normal.Y > 0 ? "Top" : "Bottom";
            }

            if (normal.X != 0)
            {
                return normal.X > 0 ? "East" : "West";
            }

            return normal.Z > 0 ? "North" : "South";
        }

        private static void Fill(Rect rect, Color color)
        {
            Color saved = GUI.color;
            GUI.color = HudTone.Apply(color);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = saved;
        }
    }
}
