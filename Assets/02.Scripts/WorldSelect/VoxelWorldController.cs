using System.Collections;
using System.IO;
using System.Text;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 복셀 지형 프리셋 적용기. 기본은 전체 월드(<see cref="VoxelPreset.World"/>)이고, 탐험자가 생기면 스스로 적용한다.
    /// 에디터·개발 빌드에서는 인스펙터의 <see cref="Preset"/> 을 바꾸거나 F4 로 순환한다(끔 → 모서리 → 동굴 입구 → 월드 → 끔).
    /// 끄면 기존 방식으로 정상 복귀한다. 플레이 시작 때 스스로 생긴다.
    /// </summary>
    public sealed class VoxelWorldController : MonoBehaviour
    {
        /// <summary>시험 영역 종류.</summary>
        public enum VoxelPreset
        {
            Off,
            CornerEdge,
            CaveEntrance,

            /// <summary>전체 월드: 플레이어 둘레 구획을 스트리밍한다(정식 채택 방향).</summary>
            World,
        }

        // PROVISIONAL(확정 아님): 영역 반지름(칸). 큰 값일수록 한 번에 만들 구획이 늘어난다.
        private const int CornerHalfSize = 48;
        private const int CaveHalfSize = 36;

        // 기본값은 전체 월드 복셀이다(디렉터 결정 2026-12-18). F4 로 다른 프리셋·끔(기존 방식)으로 바꿀 수 있다.
        [SerializeField] private VoxelPreset _preset = VoxelPreset.World;
        [SerializeField] private bool _cutEnabled = true;

        private VoxelPreset _applied;
        private WorldSelectView _view;
        private SlotExplorer _appliedExplorer;
        private Vector2 _autoDirection;
        private float _autoUntil;
        private float _autoBlocksPerSecond = 40f;

        /// <summary>현재 프리셋(인스펙터 값).</summary>
        public VoxelPreset Preset
        {
            get => _preset;
            set => _preset = value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            if (FindFirstObjectByType<VoxelWorldController>() != null)
            {
                return;
            }

            var host = new GameObject("VoxelWorldController");
            DontDestroyOnLoad(host);
            host.AddComponent<VoxelWorldController>();
        }

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f4Key.wasPressedThisFrame)
            {
                _preset = (VoxelPreset)(((int)_preset + 1) % 4);
            }
#endif

            if (_view == null)
            {
                _view = FindFirstObjectByType<WorldSelectView>();
            }

            SlotExplorer explorer = _view != null ? _view.ActiveExplorer : null;
            bool explorerReady = explorer != null && explorer.ActiveSurface != null;
            bool presetChanged = _preset != _applied;
            bool newExplorer = explorerReady && !ReferenceEquals(explorer, _appliedExplorer);

            // 탐험에 들어가기 전에는 적용할 면이 없으므로 기다린다. 새 탐험자가 생기면 같은 프리셋을 다시 적용한다.
            if ((presetChanged && (_preset == VoxelPreset.Off || explorerReady))
                || (newExplorer && _preset != VoxelPreset.Off))
            {
                Apply(_preset, _cutEnabled);
            }

            if (Time.time < _autoUntil)
            {
                var view = FindFirstObjectByType<WorldSelectView>();
                if (view != null && view.ActiveExplorer != null)
                {
                    // 실제 입력과 같은 화면 기준 걷기: 면을 넘어도 카메라가 이어져 같은 키가 같은 진행 방향이다. 면 좌표 방향 (du, dv) 은 화면 (x, y) 로 바꾼다.
                    var screen = new Vector2((_autoDirection.x - _autoDirection.y) * 0.5f, (_autoDirection.x + _autoDirection.y) * 0.5f);
                    view.ActiveExplorer.Walk(screen, _autoBlocksPerSecond * Time.deltaTime);
                }
            }
        }

        /// <summary>
        /// 시험용 자동 걷기: 면 좌표 방향(u, v)으로 일정 시간 기존 이동 API(<c>WalkWorld</c>)를 매 프레임 부른다.
        /// 입력 시뮬레이터가 키를 못 넣어서 만든 복셀 검증 수단이며 게임 규칙에는 쓰지 않는다.
        /// </summary>
        public void AutoWalk(Vector2 faceDirection, float seconds, float blocksPerSecond)
        {
            _autoDirection = faceDirection;
            _autoUntil = Time.time + seconds;
            _autoBlocksPerSecond = blocksPerSecond;
        }

        /// <summary>
        /// 검증용 순회: 면 가장자리·꼭짓점 쪽으로 걸어 넘으며 0.25초마다 면·위치·접지·프레임 시간을 파일에 적는다. 게임 규칙에는 쓰지 않는다.
        /// 각 구간은 지금 서 있는 면에서 (u, v) 비율 자리에 놓고 방향으로 걷는다. 걷는 방향 이동은 면을 넘어도 이어진다.
        /// </summary>
        public void RunTour(string logPath)
        {
            StartCoroutine(TourRoutine(logPath));
        }

        private static readonly (float U, float V, float DirU, float DirV, float Seconds, string Label)[] TourLegs =
        {
            (0.97f, 0.5f, 1f, 0f, 5f, "+u edge"),
            (0.03f, 0.5f, -1f, 0f, 5f, "-u edge"),
            (0.5f, 0.97f, 0f, 1f, 5f, "+v edge"),
            (0.5f, 0.03f, 0f, -1f, 5f, "-v edge"),
            (0.97f, 0.97f, 1f, 1f, 6f, "+u+v vertex"),
            (0.03f, 0.97f, -1f, 1f, 6f, "-u+v vertex"),
            (0.97f, 0.03f, 1f, -1f, 6f, "+u-v vertex"),
            (0.03f, 0.03f, -1f, -1f, 6f, "-u-v vertex"),
        };

        private IEnumerator TourRoutine(string logPath)
        {
            var log = new StringBuilder();
            var view = FindFirstObjectByType<WorldSelectView>();
            SlotExplorer explorer = view != null ? view.ActiveExplorer : null;
            if (explorer == null)
            {
                File.WriteAllText(logPath, "no explorer");
                yield break;
            }

            int ungrounded = 0;
            int jumps = 0;
            float worstFrame = 0f;
            foreach ((float u, float v, float du, float dv, float seconds, string label) in TourLegs)
            {
                float w = explorer.ActiveSurface.Width;
                explorer.PlaceAtColumn(u * w, v * w, 2);
                log.AppendLine($"== {label} place u={u * w:F0} v={v * w:F0} face={explorer.ActiveSurface.FaceNormal}");
                yield return new WaitForSeconds(2.5f);
                AutoWalk(new Vector2(du, dv).normalized, seconds, 40f);
                float end = Time.time + seconds + 0.5f;
                Vector3 last = explorer.PhysicsPosition;
                float airTime = 0f;
                while (Time.time < end)
                {
                    float t0 = Time.time;
                    float maxFrame = 0f;
                    while (Time.time - t0 < 0.25f)
                    {
                        maxFrame = Mathf.Max(maxFrame, Time.unscaledDeltaTime);
                        yield return null;
                    }

                    worstFrame = Mathf.Max(worstFrame, maxFrame);
                    Vector3 p = explorer.PhysicsPosition;
                    float moved = (p - last).magnitude;
                    last = p;
                    bool grounded = explorer.IsGrounded;
                    airTime = grounded ? 0f : airTime + 0.25f;
                    bool jump = moved > 9f; // 40 블록/초 = 5 유닛/초 → 0.25초 이동 약 2.5 유닛. 크게 넘으면 순간이동
                    if (airTime > 1.5f)
                    {
                        ungrounded++;
                        log.AppendLine($"   DIAG {explorer.DiagnosticState()}");
                        if (ungrounded == 1)
                        {
                            ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(logPath), "tour-stuck.png"));
                        }
                    }

                    if (jump)
                    {
                        jumps++;
                    }

                    log.AppendLine($"{Time.time:F1}s face={explorer.ActiveSurface.FaceNormal} pos=({p.x:F1},{p.y:F1},{p.z:F1}) moved={moved:F1} grounded={grounded} frameMax={maxFrame * 1000f:F0}ms{(jump ? " JUMP" : string.Empty)}{(airTime > 1.5f ? " AIR" : string.Empty)}");
                    if (moved < 0.3f)
                    {
                        log.AppendLine($"   STALL {explorer.DiagnosticState()}");
                    }
                }
            }

            log.AppendLine($"SUMMARY legs={TourLegs.Length} jumps={jumps} airSamples={ungrounded} worstFrame={worstFrame * 1000f:F0}ms");
            log.AppendLine("-- NOTES --");
            log.AppendLine(VoxelWorldNotes.Drain());
            File.WriteAllText(logPath, log.ToString(), Encoding.UTF8);
        }

        /// <summary>프리셋을 적용한다(실행 중 스크립트에서도 부를 수 있다). 영역은 지금 서 있는 자리에서 정한다.</summary>
        public void Apply(VoxelPreset preset, bool cutEnabled)
        {
            _preset = preset;
            _applied = preset;
            _cutEnabled = cutEnabled;
            var view = FindFirstObjectByType<WorldSelectView>();
            SlotExplorer explorer = view != null ? view.ActiveExplorer : null;
            _appliedExplorer = explorer;
            if (preset == VoxelPreset.Off || explorer == null || explorer.ActiveSurface == null)
            {
                VoxelWorldSettings.Disable();
                explorer?.OnVoxelWorldChanged();
                return;
            }

            DetailSurface surface = explorer.ActiveSurface;
            if (preset == VoxelPreset.World)
            {
                int top = surface.CoarseWidthInCells - 1;
                int prot = surface.Terrain.MaxProtrusion;
                VoxelWorldSettings.Enable(new VoxelRegion(new Int3(-prot, -prot, -prot), new Int3(top + prot, top + prot, top + prot)), cutEnabled, default, true);
                explorer.OnVoxelWorldChanged();
                return;
            }

            Int3 center;
            int half;
            if (preset == VoxelPreset.CornerEdge)
            {
                center = NearestEdgeCell(explorer, surface);
                half = CornerHalfSize;
            }
            else
            {
                if (!TryNearestMouth(explorer, surface, out center))
                {
                    VoxelWorldSettings.Disable();
                    _applied = VoxelPreset.Off;
                    _preset = VoxelPreset.Off;
                    return;
                }

                half = CaveHalfSize;
            }

            int max = surface.CoarseWidthInCells - 1;
            var region = new VoxelRegion(
                new Int3(Mathf.Max(0, center.X - half), Mathf.Max(0, center.Y - half), Mathf.Max(0, center.Z - half)),
                new Int3(Mathf.Min(max, center.X + half), Mathf.Min(max, center.Y + half), Mathf.Min(max, center.Z + half)));
            explorer.EnsureVoxelWorldFaces(region);
            VoxelWorldSettings.Enable(region, cutEnabled);
            explorer.OnVoxelWorldChanged();
        }

        // 서 있는 자리에서 가장 가까운 면 가장자리(큐브 모서리) 위의 지표 칸.
        private static Int3 NearestEdgeCell(SlotExplorer explorer, DetailSurface surface)
        {
            Vector2 p = explorer.PlayerColumn;
            float width = surface.Width;
            float toU0 = p.x;
            float toU1 = width - p.x;
            float toV0 = p.y;
            float toV1 = width - p.y;
            float best = Mathf.Min(Mathf.Min(toU0, toU1), Mathf.Min(toV0, toV1));
            float u = p.x;
            float v = p.y;
            if (best == toU0)
            {
                u = 0f;
            }
            else if (best == toU1)
            {
                u = width - 1f;
            }
            else if (best == toV0)
            {
                v = 0f;
            }
            else
            {
                v = width - 1f;
            }

            int cu = Mathf.Clamp(Mathf.FloorToInt(u / DetailWorld.Refine), 0, surface.CoarseWidthInCells - 1);
            int cv = Mathf.Clamp(Mathf.FloorToInt(v / DetailWorld.Refine), 0, surface.CoarseWidthInCells - 1);
            // 가장자리 열의 높이는 모서리 둥근 띠의 투영값이라 엉뚱하다. 서 있는 열의 지표 높이로 가장자리 선 위의 칸을 잡는다.
            int ch = Mathf.Max(0, (surface.HeightAt(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y)) / DetailWorld.Refine) - 1);
            return surface.FaceCellToWorldCell(new Int3(cu, ch, cv));
        }

        private static bool TryNearestMouth(SlotExplorer explorer, DetailSurface surface, out Int3 mouth)
        {
            Int3[] mouths = surface.MouthWorldCells();
            Int3 here = surface.FaceCellToWorldCell(new Int3(
                Mathf.FloorToInt(explorer.PlayerColumn.x / DetailWorld.Refine),
                Mathf.Max(0, explorer.FeetBlock / DetailWorld.Refine),
                Mathf.FloorToInt(explorer.PlayerColumn.y / DetailWorld.Refine)));
            long best = long.MaxValue;
            mouth = default;
            foreach (Int3 m in mouths)
            {
                long dx = m.X - here.X;
                long dy = m.Y - here.Y;
                long dz = m.Z - here.Z;
                long d = (dx * dx) + (dy * dy) + (dz * dz);
                if (d < best)
                {
                    best = d;
                    mouth = m;
                }
            }

            return best != long.MaxValue;
        }
    }
}
