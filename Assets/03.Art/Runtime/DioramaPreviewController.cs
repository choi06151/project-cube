using System.Collections.Generic;
using CUBE.Integrated;
using CUBE.Shared;
using CUBE.WorldSelect;
using CUBE.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CUBE.Art
{
    /// <summary>
    /// 탐험 화면에서 픽셀 배경(2x·3x 분리 패스)과 차분한 3D 디오라마 시안을 실시간으로 전환해 체험할 수 있는 컨트롤러.
    /// 탐험 중 F6 키로 [픽셀 배경 2x(6번) → 픽셀 배경 3x(7번) → 차분한 3D 디오라마(9번) → 기본 원본] 을 순환한다.
    /// PROVISIONAL(확정 아님): 대표 스타일 채택 전 체험용 후보.
    /// </summary>
    public sealed class DioramaPreviewController : MonoBehaviour
    {
        private enum PreviewPreset
        {
            PixelBg2x,
            PixelBg3x,
            CalmDiorama,
            Original,
            Graytail,
            Meadow,
            MeadowV3,
        }

        private const string ResourceRoot = "CalmDiorama/";
        private const int BlitQuadLayer = 30;
        // 군계 경계를 넘을 때 하늘·해 색이 따라가는 속도(1/초). PROVISIONAL(확정 아님).
        private const float AtmosphereBlendRate = 3f;

        [SerializeField] private WorldSelectView _worldView;

        // 모든 군계가 v3 룩을 갖췄으므로 탐험에 들어가면 처음부터 v3 가 적용된다. F6 으로는 다른 시안과 비교만 한다.
        private PreviewPreset _preset = PreviewPreset.MeadowV3;
        private SlotExplorer _appliedExplorer;
        private WorldSelectMode _lastMode = WorldSelectMode.Overview;

        private Texture2D _calmGrass;
        private Texture2D _calmDirt;
        private Texture2D _calmStone;
        private Shader _calmShader;

        private Texture2D _pastelGrass;
        private Texture2D _pastelDirt;
        private Texture2D _pastelStone;
        private Shader _pastelShader;
        private Shader _pixelPostShader;
        private Texture2D _graytailGrass;
        private Texture2D _graytailDirt;
        private Texture2D _graytailStone;

        // PROVISIONAL(확정 아님): Graytail 시안의 바닥 소품 크기 배율(기존 대비).
        private const float GraytailPropSize = 0.5f;

        // 초원 시안 v2(Meadow) 후보 자원. PROVISIONAL(확정 아님).
        private Texture2D _meadowGrass;
        private Texture2D _meadowGrassSide;
        private Texture2D _meadowDirt;
        private Texture2D _meadowStone;
        private Texture2D _meadowBark;
        private Texture2D _meadowLeaf;
        private Texture2D _explorerSheet;
        private Texture2D _explorerSheetV3;
        private Shader _gtShader;
        private Shader _gtPostShader;
        private Material _gtPostMat;
        // 거리 안개·군계 색 보정(시안 v3). F5 로 화면 후처리를 켜고 끈다(비교용).
        private readonly GraytailAtmosphereDriver _atmosphere = new();
        private bool _postBypass;

        // 무드 조명(F12, Graytail 비교 시안): 주변을 누르고 발광 구역 광원·모서리 하이라이트·강한 피사계 심도를 켠다.
        // PROVISIONAL(확정 아님): 채택은 디렉터 결정이다. 켜고 끌 때 MoodBlendRate 로 서서히 옮긴다.
        private bool _mood = true;
        private float _moodAmount;
        private const float MoodBlendRate = 4f;
        private readonly GraytailMoodLights _moodLights = new();
        private static readonly int PostBypassId = Shader.PropertyToID("_Bypass");
        private MeadowV3Rig _v3Rig;
        private bool _terraceWasActive;
        private bool _explorerSheetOff;
        private MeadowCandidateSpec.CameraShot _shot = MeadowCandidateSpec.CameraShot.Current;
        private Light _sun;
        private bool _sunSaved;
        private Color _savedSunColor;
        private float _savedSunIntensity;
        private bool _characterIsCandidate;

        private Volume _volume;
        private VolumeProfile _calmProfile;
        private UniversalAdditionalCameraData _cameraData;
        private bool _savedPostProcessing;
        private bool _postSaved;

        // 배경 전용 풀스크린 픽셀화 + 원본 선명도 2D 캐릭터 분리 패스용 리소스
        private bool _pixelPassActive;
        private RenderTexture _bgRT;
        private RenderTexture _postRT;
        private Material _pixelPostMat;
        private Material _quadMat;
        private Camera _blitCamera;
        private HeroDepthOcclusion _heroOcclusion;
        private OverviewPostLook _overviewLook;
        private Shader _heroShader;
        private Transform _blitQuad;
        private int _savedCullingMask;
        private bool _cullingSaved;

        private GUIStyle _pillStyle;

        // PROVISIONAL(확정 아님): Graytail 시안에서 적·바닥 무기의 도트 크기를 주인공(배율 0.8)과 같은 격자에 맞춘다.
        private const float GraytailEntityDotScale = SlotExplorer.ExplorationScale;
        private const float EntityScanSeconds = 0.4f;
        private readonly Dictionary<Transform, Vector3> _dotScaled = new();
        private float _dotScaleActive;
        // 시안 v3 가 입힌 군계(서 있는 슬롯의 군계). 군계가 바뀌면 재질·빌보드·빛·하늘을 그 군계 색으로 다시 입힌다.
        private BiomeKind _lookBiome = BiomeKind.Grass;
        private readonly Dictionary<BiomeKind, Texture2D[]> _gtTextureSets = new();
        // 초원 풀·흙 재질 후보(F8): false = 기존 v3(A), true = 후보 B. 초원 군계의 풀 윗면·풀 옆면·흙 텍스처 세 장만 바뀐다.
        private bool _meadowMaterialB;

        // 초원을 빈터·나무 그늘·턱 아래로 나누는 바닥·식생 배치. 끄면 이전 배치다(전후 비교용). PROVISIONAL(확정 아님).
        private bool _meadowPlaces = true;

        // 초원 턱의 잔디·흙·돌 구간. 끄면 이전 턱이다(전후 비교용). PROVISIONAL(확정 아님).
        private bool _meadowLedges = true;

        // 대표 환경 모델(초원 나무·화산 현무암 기둥) 새 모양. 끄면 이전 모양이다(전후 비교용). PROVISIONAL(확정 아님).
        private bool _shapedLandmarks = true;
        private bool _voxelCrowns = true;
        private Color _sunSetColor;
        private float _sunSetIntensity;
        private bool _sunSetByUs;
        private Quaternion _savedSunRotation;
        // 큰 블록 시험(F11): 시안 v3 위에서만 적용된다. 시험 전용이라 규칙에는 쓰이지 않는다.
        private bool _bigBlock;
        private bool _bigBlockApplied;
        // 적 몸을 줄일 때 바닥 공격 예고 화살표는 실제 사거리를 그려야 하므로 줄이지 않고 루트로 옮긴다.
        private readonly List<KeyValuePair<Transform, Transform>> _detachedArrows = new();
        // 바닥 무기(드롭)가 먼 카메라에서도 읽히도록 발밑에 까는 고리. PROVISIONAL(확정 아님): 색·크기.
        private readonly List<GameObject> _itemMarkers = new();
        private Sprite _markerSprite;
        private const float ItemMarkerDiameter = 1.5f;
        private float _nextEntityScan;

        private void Awake()
        {
            if (_worldView == null)
            {
                _worldView = FindFirstObjectByType<WorldSelectView>();
            }

            LoadAssets();
        }

        private void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
            // 전역 셰이더 값은 플레이 종료 뒤에도 남으므로 큰 블록 격자를 꺼진 상태로 초기화한다.
            Shader.SetGlobalFloat("_GtBlockGrid", 0f);
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            SetPixelPassActive(false);
            _atmosphere.Disable();
            RestorePostProcessing();
        }

        private void OnDestroy()
        {
            SetPixelPassActive(false);
            RestorePostProcessing();
            if (_calmProfile != null)
            {
                Destroy(_calmProfile);
                _calmProfile = null;
            }

            _v3Rig?.Dispose();
            _heroOcclusion?.Dispose();
            _overviewLook?.Dispose();
            ReleasePixelPassResources();
        }

        private void Update()
        {
            if (_worldView == null)
            {
                return;
            }

            WorldSelectMode mode = _worldView.Mode;
            SlotExplorer explorer = _worldView.ActiveExplorer;
            bool inSlot = mode == WorldSelectMode.InSlot && explorer != null;
            _overviewLook ??= new OverviewPostLook(transform);
            _overviewLook.Tick(Camera.main, mode != WorldSelectMode.InSlot);

            if (inSlot)
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null && keyboard.f7Key.wasPressedThisFrame)
                {
                    ApplyCameraShot((MeadowCandidateSpec.CameraShot)(((int)_shot + 1) % MeadowCandidateSpec.CameraShotCount), explorer);
                }

                // F8 단독은 IntegratedCombatController 의 코어 보스 바로가기다(같은 장면). 재질 A/B 비교는 Shift+F8 로 옮겨 한 번에 둘이 일어나지 않게 한다.
                if (keyboard != null && keyboard.f8Key.wasPressedThisFrame && keyboard.shiftKey.isPressed)
                {
                    SetMeadowMaterialCandidate(!_meadowMaterialB);
                }

                if (keyboard != null && keyboard.f11Key.wasPressedThisFrame)
                {
                    _bigBlock = !_bigBlock;
                }

                if (keyboard != null && keyboard.f5Key.wasPressedThisFrame)
                {
                    SetPostBypass(!_postBypass);
                }

                if (keyboard != null && keyboard.f12Key.wasPressedThisFrame)
                {
                    SetMood(!_mood);
                }

                if (keyboard != null && keyboard.f10Key.wasPressedThisFrame)
                {
                    _explorerSheetOff = !_explorerSheetOff;
                    ApplyCharacter();
                }

                if (keyboard != null && keyboard.f6Key.wasPressedThisFrame)
                {
                    _preset = (PreviewPreset)(((int)_preset + 1) % 7);
                    ApplyToExplorer(explorer);
                    ApplyLook(true);
                }
                else if (_appliedExplorer != explorer || _lastMode != WorldSelectMode.InSlot)
                {
                    ApplyToExplorer(explorer);
                    ApplyLook(true);
                }
                else if (_preset == PreviewPreset.MeadowV3)
                {
                    BlendAtmosphere(explorer);
                }

                if (_pixelPassActive)
                {
                    // 플레이어는 메인 패스(깊이 포함)에 그려 앞 물체에 가려지고, 시안 v3 에서는 지형이 플레이어 주변을 도트 망점으로 비운다.
                    _heroOcclusion ??= new HeroDepthOcclusion(_worldView.transform, _heroShader);
                    _heroOcclusion.Tick(
                        Camera.main,
                        new Vector3(explorer.FaceNormal.X, explorer.FaceNormal.Y, explorer.FaceNormal.Z),
                        _preset == PreviewPreset.MeadowV3,
                        explorer.InCave);
                }

                if (_preset == PreviewPreset.MeadowV3 && _sun != null && _sunSetByUs)
                {
                    // 햇빛은 서 있는 큐브 면의 "위"에서 비스듬히 온다(+Y 면의 기본 각도를 그 면으로 돌린다). 옆·아래 면도 같은 분위기로 비춘다.
                    var faceUp = new Vector3(explorer.FaceNormal.X, explorer.FaceNormal.Y, explorer.FaceNormal.Z);
                    _sun.transform.rotation = Quaternion.FromToRotation(Vector3.up, faceUp) * Quaternion.Euler(50f, -30f, 0f);
                }

                ApplyBigBlock(explorer, _bigBlock && _preset == PreviewPreset.MeadowV3);
                SyncEntityDots(_preset == PreviewPreset.Graytail ? GraytailEntityDotScale
                    : _bigBlockApplied ? MeadowCandidateSpec.BigBlockScale : 0f);
                TickMood(explorer);
                _v3Rig?.Tick(Camera.main, explorer);
            }
            else if (_lastMode == WorldSelectMode.InSlot)
            {
                ApplyBigBlock(_worldView.ActiveExplorer, false);
                SyncEntityDots(0f);
                _v3Rig?.SetActive(false, Camera.main);
                _appliedExplorer = null;
                ApplyLook(false);
                _atmosphere.Disable();
                _moodLights.Clear();
                _moodAmount = 0f;
                RestoreLighting();
                _characterIsCandidate = false;
                if (_worldView.ActiveExplorer != null)
                {
                    ApplyCameraShot(MeadowCandidateSpec.CameraShot.Current, _worldView.ActiveExplorer);
                }
            }

            _lastMode = mode;
        }

        // 큰 블록 시험을 켜거나 끈다. 켜면 주인공·적·드롭 도트, 카메라 반높이, 이동 속도를 BigBlockScale 만큼 줄여 블록이 커 보이게 한다.
        private void ApplyBigBlock(SlotExplorer explorer, bool want)
        {
            if (want == _bigBlockApplied)
            {
                return;
            }

            _bigBlockApplied = want;
            Shader.SetGlobalFloat("_GtBlockGrid", want ? 1f : 0f);
            if (_v3Rig != null)
            {
                _v3Rig.OverhangScale = want ? MeadowCandidateSpec.BigBlockScale : 1f;
            }
            FindFirstObjectByType<IntegratedCombatController>()?.SetPreviewSpeedScale(want ? MeadowCandidateSpec.BigBlockScale : 1f);
            if (explorer != null)
            {
                explorer.ViewLimitScale = want ? MeadowCandidateSpec.BigBlockScale : 1f;
                ApplyCameraShot(_shot, explorer);
            }
        }

        private void SyncEntityDots(float scale)
        {
            if (!Mathf.Approximately(scale, _dotScaleActive))
            {
                RestoreEntityDots();
                _dotScaleActive = scale;
                _nextEntityScan = 0f;
            }

            if (scale <= 0f)
            {
                return;
            }

            ScanEntityDots();
        }

        private void RestoreEntityDots()
        {
            foreach (KeyValuePair<Transform, Vector3> entry in _dotScaled)
            {
                if (entry.Key != null)
                {
                    entry.Key.localScale = entry.Value;
                }
            }

            _dotScaled.Clear();
            foreach (KeyValuePair<Transform, Transform> arrow in _detachedArrows)
            {
                if (arrow.Key != null && arrow.Value != null)
                {
                    arrow.Key.SetParent(arrow.Value, true);
                }
            }

            _detachedArrows.Clear();
            foreach (GameObject marker in _itemMarkers)
            {
                if (marker != null)
                {
                    Destroy(marker);
                }
            }

            _itemMarkers.Clear();
        }

        private void ScanEntityDots()
        {
            if (Time.unscaledTime < _nextEntityScan)
            {
                return;
            }

            _nextEntityScan = Time.unscaledTime + EntityScanSeconds;
            foreach (SpriteRenderer sprite in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                Transform parent = sprite.transform.parent;
                if (parent == null)
                {
                    continue;
                }

                Transform target = parent.name == "Look2D" ? parent
                    : parent.name.StartsWith("Weapon_") ? parent
                    : parent.name == "DetailPlayer" && _bigBlockApplied ? parent
                    : parent.name == "Billboards" && _bigBlockApplied ? sprite.transform
                    : null;
                if (target != null && !_dotScaled.ContainsKey(target))
                {
                    _dotScaled[target] = target.localScale;
                    target.localScale = target.localScale * _dotScaleActive;
                    if (target.name.StartsWith("Weapon_"))
                    {
                        AddItemMarker(target);
                    }

                    if (target.name == "Look2D" && target.parent != null)
                    {
                        foreach (Transform child in target.GetComponentsInChildren<Transform>(true))
                        {
                            if (child.name == "ArrowShaft" || child.name == "ArrowHead")
                            {
                                _detachedArrows.Add(new KeyValuePair<Transform, Transform>(child, child.parent));
                                child.SetParent(target.parent, true);
                            }
                        }
                    }
                }
            }
        }

        private void AddItemMarker(Transform item)
        {
            if (_markerSprite == null)
            {
                const int Size = 32;
                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "ItemMarker" };
                var pixels = new Color[Size * Size];
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = x - ((Size - 1) * 0.5f);
                        float dy = y - ((Size - 1) * 0.5f);
                        float r = Mathf.Sqrt((dx * dx) + (dy * dy));
                        bool ring = r > 13f && r <= 15.5f;
                        pixels[(y * Size) + x] = ring ? new Color(1f, 0.96f, 0.62f, 0.95f) : Color.clear;
                    }
                }

                texture.SetPixels(pixels);
                texture.Apply(false, true);
                _markerSprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size / ItemMarkerDiameter, 0, SpriteMeshType.FullRect);
            }

            var marker = new GameObject("GraytailItemMarker");
            marker.transform.SetParent(item, false);
            // 부모(드롭 뿌리)가 0.8배라 월드 지름이 ItemMarkerDiameter 가 되도록 보정하지 않고 그대로 둔다(시험값).
            marker.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            marker.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            SpriteRenderer renderer = marker.AddComponent<SpriteRenderer>();
            renderer.sprite = _markerSprite;
            renderer.sortingOrder = -1;
            _itemMarkers.Add(marker);
        }

        private void LateUpdate()
        {
            if (!_pixelPassActive)
            {
                return;
            }

            Camera mainCam = Camera.main;
            if (mainCam == null || _blitCamera == null)
            {
                return;
            }

            EnsureRenderTextures();
            if (mainCam.targetTexture != _bgRT)
            {
                mainCam.targetTexture = _bgRT;
            }

            // 화면 비율에 맞춰 배경 쿼드 크기를 맞춘다.
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            _blitQuad.localScale = new Vector3(aspect, 1f, 1f);
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (!_pixelPassActive || renderingCamera != _blitCamera)
            {
                return;
            }

            Material post = _preset == PreviewPreset.MeadowV3 && _gtPostMat != null ? _gtPostMat : _pixelPostMat;
            if (_bgRT != null && _postRT != null && post != null)
            {
                Graphics.Blit(_bgRT, _postRT, post);
            }
        }

        private void OnGUI()
        {
            if (_worldView == null || _worldView.Mode != WorldSelectMode.InSlot)
            {
                return;
            }

            if (_pillStyle == null)
            {
                _pillStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 13,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = new Color(0.95f, 0.97f, 0.98f, 0.95f) },
                };
            }

            string label = _preset switch
            {
                PreviewPreset.PixelBg2x => "[F6] 시안: 픽셀 배경 2x (6번)",
                PreviewPreset.PixelBg3x => "[F6] 시안: 픽셀 배경 3x (7번)",
                PreviewPreset.CalmDiorama => "[F6] 시안: 차분한 3D 디오라마 (9번)",
                PreviewPreset.Graytail => "[F6] 시안: Graytail 비율",
                PreviewPreset.MeadowV3 => $"[F6] 초원 시안 v3 (Graytail 분위기) · [F7] 구도 {ShotLabel(_shot)} · [F10] 탐험가 {(_characterIsCandidate ? "후보" : "기존")} · [Shift+F8] 풀·흙 재질 A/B · [F11] 큰 블록 {(_bigBlock ? "켬" : "끔")} · [F5] 후처리 {(_postBypass ? "끔" : "켬")} · [F12] 무드 조명 {(_mood ? "켬" : "끔")}",
                PreviewPreset.Meadow => $"[F6] 초원 시안 v2 · [F7] 구도 {ShotLabel(_shot)} · [F10] 탐험가 {(_characterIsCandidate ? "후보" : "기존")}",
                _ => "[F6] 시안: 기본 원본",
            };

            const float Width = 560f;
            const float Height = 28f;
            GUI.Box(new Rect(Screen.width - Width - 14f, 14f, Width, Height), label, _pillStyle);
        }

        private void LoadAssets()
        {
            _calmGrass = Resources.Load<Texture2D>($"{ResourceRoot}Grassland_Calm_Grass");
            _calmDirt = Resources.Load<Texture2D>($"{ResourceRoot}Grassland_Calm_Dirt");
            _calmStone = Resources.Load<Texture2D>($"{ResourceRoot}Grassland_Calm_Stone");
            _calmShader = Resources.Load<Shader>($"{ResourceRoot}VoxelDioramaCalm");

            _pastelGrass = Resources.Load<Texture2D>($"{ResourceRoot}Grassland_Pastel_Grass");
            _pastelDirt = Resources.Load<Texture2D>($"{ResourceRoot}Grassland_Pastel_Dirt");
            _pastelStone = Resources.Load<Texture2D>($"{ResourceRoot}Grassland_Pastel_Stone");
            _pastelShader = Resources.Load<Shader>($"{ResourceRoot}VoxelDiorama");
            _pixelPostShader = Resources.Load<Shader>($"{ResourceRoot}VoxelScreenPost");

            _meadowGrass = MeadowTextures.Grass();
            _meadowGrassSide = MeadowTextures.GrassSide();
            _meadowDirt = MeadowTextures.Dirt();
            _meadowStone = MeadowTextures.Stone();
            _meadowBark = MeadowTextures.Bark();
            _meadowLeaf = MeadowTextures.Leaf();
            _gtShader = Resources.Load<Shader>("Graytail/VoxelDioramaGraytail");
            _gtPostShader = Resources.Load<Shader>("Graytail/GraytailScreenPost");
            _heroShader = Resources.Load<Shader>("Graytail/GraytailHeroSprite");

            if (_pastelGrass != null) _pastelGrass.filterMode = FilterMode.Point;
            if (_pastelDirt != null) _pastelDirt.filterMode = FilterMode.Point;
            if (_pastelStone != null) _pastelStone.filterMode = FilterMode.Point;
            if (_calmGrass != null) _calmGrass.filterMode = FilterMode.Bilinear;
            if (_calmDirt != null) _calmDirt.filterMode = FilterMode.Bilinear;
            if (_calmStone != null) _calmStone.filterMode = FilterMode.Bilinear;
        }

        private void ApplyToExplorer(SlotExplorer explorer)
        {
            _appliedExplorer = explorer;
            int maxCoord = Mathf.Max(1, explorer.SurfaceWidth - 1);
            float baseHeight = explorer.Focus.y;

            if (_preset == PreviewPreset.CalmDiorama && _calmGrass != null && _calmShader != null)
            {
                explorer.SetComparisonOverride(new GrasslandComparisonOverride
                {
                    MinU = 0,
                    MaxU = maxCoord,
                    MinV = 0,
                    MaxV = maxCoord,
                    GrassTexture = _calmGrass,
                    DirtTexture = _calmDirt,
                    StoneTexture = _calmStone,
                    TileWorldSize = 5.5f,
                    FinerSteps = true,
                    CustomShader = _calmShader,
                    BaseWorldHeight = baseHeight,
                });
            }
            else if (_preset == PreviewPreset.MeadowV3 && _gtShader != null && _gtShader.isSupported)
            {
                // 고도 틴트 기준: 서 있는 면의 위쪽 축 높이(+Y 면에서는 월드 y).
                float faceBase = Vector3.Dot(explorer.Focus, new Vector3(explorer.FaceNormal.X, explorer.FaceNormal.Y, explorer.FaceNormal.Z));
                GrasslandComparisonOverride v3 = BuildMeadowV3Override(explorer, maxCoord, faceBase);
                explorer.SetComparisonOverride(v3);
                _v3Rig.PlaceLanterns(explorer, v3.Lanterns);
            }
            else if (_preset == PreviewPreset.Meadow && _pastelShader != null)
            {
                explorer.SetComparisonOverride(BuildMeadowOverride(explorer, maxCoord, baseHeight));
            }
            else if (_preset == PreviewPreset.Graytail && _pastelShader != null)
            {
                _graytailGrass ??= GraytailCubeTextures.Grass();
                _graytailDirt ??= GraytailCubeTextures.Dirt();
                _graytailStone ??= GraytailCubeTextures.Stone();
                explorer.SetComparisonOverride(new GrasslandComparisonOverride
                {
                    MinU = 0,
                    MaxU = maxCoord,
                    MinV = 0,
                    MaxV = maxCoord,
                    GrassTexture = _graytailGrass,
                    DirtTexture = _graytailDirt,
                    StoneTexture = _graytailStone,
                    // 한 타일 = 큐브 한 변 = 월드 1.0(주인공 몸의 약 2/3). PROVISIONAL(확정 아님).
                    TileWorldSize = 1.0f,
                    FinerSteps = false,
                    CustomShader = _pastelShader,
                    BaseWorldHeight = baseHeight,
                    PropSizeFactor = GraytailPropSize,
                });
            }
            else if ((_preset == PreviewPreset.PixelBg2x || _preset == PreviewPreset.PixelBg3x)
                && _pastelGrass != null && _pastelShader != null)
            {
                explorer.SetComparisonOverride(new GrasslandComparisonOverride
                {
                    MinU = 0,
                    MaxU = maxCoord,
                    MinV = 0,
                    MaxV = maxCoord,
                    GrassTexture = _pastelGrass,
                    DirtTexture = _pastelDirt,
                    StoneTexture = _pastelStone,
                    TileWorldSize = 5.0f,
                    FinerSteps = true,
                    CustomShader = _pastelShader,
                    BaseWorldHeight = baseHeight,
                });
            }
            else
            {
                explorer.SetComparisonOverride(null);
            }

            bool terraceNow = _preset == PreviewPreset.MeadowV3 && explorer.HasTerrace;
            if (terraceNow != _terraceWasActive)
            {
                _terraceWasActive = terraceNow;
                FindFirstObjectByType<IntegratedCombatController>()?.ReseatOnTerrainChange();
            }
        }

        private GrasslandComparisonOverride BuildMeadowOverride(SlotExplorer explorer, int maxCoord, float baseHeight)
        {
            int width = explorer.SurfaceWidth;
            bool fixedZone = _worldView.Run != null && _worldView.Run.Seed == MeadowCandidateSpec.Seed;
            int heroU = MeadowCandidateSpec.HeroU;
            int heroV = MeadowCandidateSpec.HeroV;
            int minU = MeadowCandidateSpec.ZoneMinU;
            int maxU = MeadowCandidateSpec.ZoneMaxU;
            int minV = MeadowCandidateSpec.ZoneMinV;
            int maxV = MeadowCandidateSpec.ZoneMaxV;
            if (!fixedZone)
            {
                // 다른 시드에서는 지금 서 있는 자리 둘레를 같은 크기로 구역으로 삼는다.
                heroU = Mathf.FloorToInt(explorer.FaceFraction.x * width);
                heroV = Mathf.FloorToInt(explorer.FaceFraction.y * width);
                int half = (MeadowCandidateSpec.ZoneMaxU - MeadowCandidateSpec.ZoneMinU) / 2;
                minU = Mathf.Max(0, heroU - half);
                maxU = Mathf.Min(maxCoord, heroU + half);
                minV = Mathf.Max(0, heroV - half);
                maxV = Mathf.Min(maxCoord, heroV + half);
            }

            return new GrasslandComparisonOverride
            {
                MinU = minU,
                MaxU = maxU,
                MinV = minV,
                MaxV = maxV,
                GrassTexture = _meadowGrass,
                GrassSideTexture = _meadowGrassSide,
                DirtTexture = _meadowDirt,
                StoneTexture = _meadowStone,
                BarkTexture = _meadowBark,
                LeafTexture = _meadowLeaf,
                // 한 타일 = 큐브 한 변 = 월드 1.0. 칸(데이터)은 0.5, 소품은 원래 크기. PROVISIONAL(확정 아님).
                TileWorldSize = 1.0f,
                FinerSteps = false,
                CustomShader = _pastelShader,
                BaseWorldHeight = baseHeight,
                Meadow = true,
                FaceNormal = fixedZone ? new CUBE.World.Int3(0, 1, 0) : explorer.FaceNormal,
                TopEdgeHighlight = 0.08f,
                ClearU = heroU,
                ClearV = heroV,
                ClearRadius = MeadowCandidateSpec.ClearRadius,
                HighlightTint = MeadowCandidateSpec.HighlightTint,
                ShadowTint = MeadowCandidateSpec.ShadowTint,
            };
        }

        private GrasslandComparisonOverride BuildMeadowV3Override(SlotExplorer explorer, int maxCoord, float baseHeight)
        {
            BiomeKind biome = explorer.StandingBiome;
            _lookBiome = biome;
            GraytailBiomeLook look = GraytailBiomeLook.For(biome);
            MeadowBillboardSprites.Look = biome;

            // 모든 군계의 재질 묶음을 미리 만든다. 지형은 열마다 자기 군계의 묶음을 쓰므로 슬롯 경계를 넘어 이웃이 보여도 같은 룩이다.
            var biomeLooks = new BiomeLookSet[BiomeMap.BiomeCount];
            for (int b = 0; b < biomeLooks.Length; b++)
            {
                biomeLooks[b] = BuildBiomeLookSet((BiomeKind)b);
            }

            _v3Rig ??= new MeadowV3Rig(transform, _worldView.transform);

            GrasslandComparisonOverride o = BuildMeadowOverride(explorer, maxCoord, baseHeight);
            BiomeLookSet standing = biomeLooks[(int)biome];
            o.GrassTexture = standing.Grass;
            o.GrassSideTexture = standing.GrassSide;
            o.DirtTexture = standing.Dirt;
            o.StoneTexture = standing.Stone;
            o.BarkTexture = standing.Bark;
            o.LeafTexture = standing.Leaf;
            o.BiomeLooks = biomeLooks;
            o.CustomShader = _gtShader;
            o.Graytail = true;
            o.LookBiome = biome;
            o.MeadowPlaces = _meadowPlaces;
            o.MeadowLedges = _meadowPlaces && _meadowLedges;
            o.ShapedLandmarks = _shapedLandmarks;
            o.VoxelCrowns = _voxelCrowns;
            o.PatchStrength = 0.55f;
            o.LipStrength = 0.85f;
            o.HighlightTint = look.Highlight;
            o.ShadowTint = look.Shade;
            o.BillboardMaterial = _v3Rig.BillboardMaterial;
            o.ShadowDecalMaterial = _v3Rig.DecalMaterial;

            // 시드 12345 의 초원 +Y 면 비교 구역만 기존 고정 구역·테라스·랜턴을 쓴다. 그 밖의 모든 군계·면은 면 전체에 같은 룩을 입힌다.
            bool fixedZone = _worldView.Run != null && _worldView.Run.Seed == MeadowCandidateSpec.Seed
                && biome == BiomeKind.Grass && explorer.FaceNormal.Equals(new CUBE.World.Int3(0, 1, 0));
            if (fixedZone)
            {
                o.Lanterns = MeadowCandidateSpec.Lanterns;
                // 지형 높이 데이터는 그대로 두고, 읽는 높이만 두꺼운 단으로 양자화한다(통로 한 곳은 1블록 계단).
                int baseBlocks = explorer.SurfaceHeightAt(MeadowCandidateSpec.HeroU, MeadowCandidateSpec.HeroV);
                var ramp = new TerraceRamp(MeadowCandidateSpec.RampMinU, MeadowCandidateSpec.RampMaxU, MeadowCandidateSpec.RampMinV, MeadowCandidateSpec.RampMaxV, true, true, baseBlocks, baseBlocks + MeadowCandidateSpec.RampRawRise);
                o.Terrace = new TerraceHeights(baseBlocks, MeadowCandidateSpec.TerraceStepBlocks, new[] { ramp });
            }
            else
            {
                o.MinU = 0;
                o.MaxU = maxCoord;
                o.MinV = 0;
                o.MaxV = maxCoord;
                o.FaceNormal = null;
                int heroU = Mathf.FloorToInt(explorer.FaceFraction.x * explorer.SurfaceWidth);
                int heroV = Mathf.FloorToInt(explorer.FaceFraction.y * explorer.SurfaceWidth);
                o.ClearU = heroU;
                o.ClearV = heroV;
                // 서 있는 자리 둘레에 랜턴 둘(국소 광원): 시작 지점 정리 반경 밖.
                int clear = MeadowCandidateSpec.ClearRadius;
                o.Lanterns = new[]
                {
                    new Vector2Int(Mathf.Clamp(heroU + clear + 8, 0, maxCoord), Mathf.Clamp(heroV + 6, 0, maxCoord)),
                    new Vector2Int(Mathf.Clamp(heroU - clear - 10, 0, maxCoord), Mathf.Clamp(heroV + clear + 4, 0, maxCoord)),
                };
            }

            return o;
        }

        private BiomeLookSet BuildBiomeLookSet(BiomeKind biome)
        {
            GraytailBiomeLook look = GraytailBiomeLook.For(biome);
            if (!_gtTextureSets.TryGetValue(biome, out Texture2D[] set) || set == null || set[0] == null)
            {
                set = new[]
                {
                    GraytailMeadowTextures.Grass(look),
                    GraytailMeadowTextures.GrassSide(look),
                    GraytailMeadowTextures.Dirt(look),
                    GraytailMeadowTextures.Stone(look),
                    GraytailMeadowTextures.Bark(look),
                    GraytailMeadowTextures.Leaf(look),
                };
                _gtTextureSets[biome] = set;
            }

            return new BiomeLookSet
            {
                Grass = set[0],
                GrassSide = set[1],
                Dirt = set[2],
                Stone = set[3],
                Bark = set[4],
                Leaf = set[5],
                HighlightTint = look.Highlight,
                ShadowTint = look.Shade,
            };
        }

        /// <summary>초원 군계의 풀·흙 재질을 A(기존 v3)/B(후보)로 전환한다. 지형·소품·빛·카메라는 그대로다.</summary>
        public void SetMeadowMaterialCandidate(bool candidateB)
        {
            _meadowMaterialB = candidateB;
            if (_gtTextureSets.TryGetValue(BiomeKind.Grass, out Texture2D[] set) && set != null && set[0] != null)
            {
                GraytailMeadowTextures.WriteGrassMaterial(set[0], set[1], set[2], GraytailBiomeLook.For(BiomeKind.Grass), candidateB);
            }
        }

        /// <summary>초원을 빈터·나무 그늘·턱 아래로 나누는 배치를 켜고 끈다(같은 세션의 전후 비교용). 지형을 다시 그린다.</summary>
        public void SetMeadowPlaces(bool enabled)
        {
            _meadowPlaces = enabled;
            if (_appliedExplorer != null)
            {
                ApplyToExplorer(_appliedExplorer);
            }
        }

        /// <summary>초원 턱의 잔디·흙·돌 구간을 켜고 끈다(같은 세션의 전후 비교용). 지형을 다시 그린다.</summary>
        public void SetMeadowLedges(bool enabled)
        {
            _meadowLedges = enabled;
            if (_appliedExplorer != null)
            {
                ApplyToExplorer(_appliedExplorer);
            }
        }

        /// <summary>대표 환경 모델의 새 모양을 켜고 끈다(같은 세션의 전후 비교용). 지형을 다시 그린다.</summary>
        public void SetShapedLandmarks(bool enabled)
        {
            _shapedLandmarks = enabled;
            if (_appliedExplorer != null)
            {
                ApplyToExplorer(_appliedExplorer);
            }
        }

        /// <summary>나무 수관을 3D 복셀 잎(true)과 잎 빌보드(false) 사이에서 바꾼다(전후 비교용). 지형을 다시 그린다.</summary>
        public void SetVoxelCrowns(bool enabled)
        {
            _voxelCrowns = enabled;
            if (_appliedExplorer != null)
            {
                ApplyToExplorer(_appliedExplorer);
            }
        }

        /// <summary>무드 조명 때 바닥 잔무늬를 켜고 끈다(전후 비교용).</summary>
        public void SetGroundDetail(bool enabled)
        {
            _atmosphere.GroundDetail = enabled;
        }

        /// <summary>무드 조명 광원 그림자를 켜고 끈다(전후 비교용).</summary>
        public void SetMoodShadows(bool enabled)
        {
            if (_v3Rig != null)
            {
                _v3Rig.MoodShadows = enabled;
            }
        }

        /// <summary>그늘 가독성 조명 조정을 켜고 끈다(전후 비교용). 셰이더 전역값과 캐릭터 그늘 빛만 바뀐다.</summary>
        public void SetLightingTuned(bool enabled)
        {
            if (_v3Rig != null)
            {
                _v3Rig.LightingTuned = enabled;
            }
        }

        /// <summary>환경 VFX(풀 바람 흔들림·랜턴 날벌레)를 켜고 끈다(전후 비교용).</summary>
        public void SetAmbientVfx(bool enabled)
        {
            MeadowBillboardField.WindEnabled = enabled;
            if (_v3Rig != null)
            {
                _v3Rig.MothsEnabled = enabled;
            }
        }

        /// <summary>현재 초원 풀·흙 재질이 후보 B 인가.</summary>
        public bool MeadowMaterialIsCandidate => _meadowMaterialB;

        // 서 있는 군계가 바뀌어도 지형은 다시 만들지 않는다(열마다 군계 재질을 이미 쓴다). 하늘·해만 서서히 새 군계 색으로 옮긴다.
        private void BlendAtmosphere(SlotExplorer explorer)
        {
            BiomeKind biome = explorer.StandingBiome;
            if (biome != _lookBiome)
            {
                _lookBiome = biome;
                MeadowBillboardSprites.Look = biome;
            }

            GraytailBiomeLook look = GraytailBiomeLook.For(_lookBiome);
            float t = 1f - Mathf.Exp(-AtmosphereBlendRate * Time.unscaledDeltaTime);
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = Color.Lerp(cam.backgroundColor, look.Sky, t);
            }

            _atmosphere.Tick(explorer, _lookBiome, cam != null ? cam.backgroundColor : look.Sky, _gtPostMat, t);
            if (_sun != null && _sunSetByUs)
            {
                _sun.color = Color.Lerp(_sun.color, look.Sun, t);
                _sun.intensity = Mathf.Lerp(_sun.intensity, look.SunIntensity, t);
                _sunSetColor = _sun.color;
                _sunSetIntensity = _sun.intensity;
            }
        }

        /// <summary>화면 후처리를 끄고(원본 화면) 켠다. 비교용이며 시안 v3 에서만 의미가 있다.</summary>
        public void SetPostBypass(bool bypass)
        {
            _postBypass = bypass;
            if (_gtPostMat != null)
            {
                _gtPostMat.SetFloat(PostBypassId, bypass ? 1f : 0f);
            }
        }

        /// <summary>무드 조명(Graytail 비교 시안)을 켜고 끈다. 시안 v3 탐험 화면에서만 적용된다.</summary>
        public void SetMood(bool enabled)
        {
            _mood = enabled;
        }

        /// <summary>무드 조명을 바로(서서히 옮기지 않고) 목표값으로 맞춘다. 캡처 비교용.</summary>
        public void SnapMood()
        {
            _moodAmount = _mood ? 1f : 0f;
        }

        /// <summary>무드 조명이 켜져 있는가.</summary>
        public bool MoodEnabled => _mood;

        // 무드 세기를 목표로 옮기고, 켜져 있으면 둘레 발광 구역 광원을 골라 v3 연출(랜턴 뒤 칸)에 넘긴다.
        private void TickMood(SlotExplorer explorer)
        {
            bool want = _mood && _preset == PreviewPreset.MeadowV3;
            float target = want ? 1f : 0f;
            _moodAmount = Mathf.MoveTowards(_moodAmount, target, MoodBlendRate * Time.unscaledDeltaTime);
            _atmosphere.Mood = _moodAmount;
            _atmosphere.BaseVignette = MeadowCandidateSpec.V3Vignette;
            if (_moodAmount > 0f)
            {
                _moodLights.Tick(explorer, 0);
                ScaleMoodLights(_moodAmount);
            }
            else
            {
                _moodLights.Clear();
            }

            if (_v3Rig != null)
            {
                _v3Rig.MoodLights = _moodAmount > 0f ? _moodLights : null;
            }
        }

        // 켜고 끄는 사이에는 광원 세기도 같이 옮긴다.
        private void ScaleMoodLights(float amount)
        {
            if (amount >= 1f)
            {
                return;
            }

            Vector4[] colors = _moodLights.Colors;
            for (int i = 0; i < _moodLights.Count; i++)
            {
                colors[i] *= amount;
            }
        }

        /// <summary>거리 안개를 켜고 끈다(비교용).</summary>
        public void SetFogEnabled(bool enabled)
        {
            _atmosphere.FogEnabled = enabled;
        }

        /// <summary>군계 색 보정을 켜고 끈다(비교용). 끄면 초원 값이다.</summary>
        public void SetGradeEnabled(bool enabled)
        {
            _atmosphere.GradeEnabled = enabled;
        }

        private static string ShotLabel(MeadowCandidateSpec.CameraShot shot)
        {
            return shot switch
            {
                MeadowCandidateSpec.CameraShot.Current => "A 현재",
                MeadowCandidateSpec.CameraShot.Wide => "B 넓게",
                MeadowCandidateSpec.CameraShot.Open => "C 열린",
                MeadowCandidateSpec.CameraShot.Level => "D 수평",
                _ => "E 비스듬",
            };
        }

        /// <summary>구도 후보를 적용한다(피치·화면 반높이). 규칙·이동 계산에는 영향이 없다.</summary>
        private void ApplyCameraShot(MeadowCandidateSpec.CameraShot shot, SlotExplorer explorer)
        {
            _shot = shot;
            explorer.PitchDegrees = MeadowCandidateSpec.PitchOf(shot);
            explorer.OverrideViewHalfHeight(MeadowCandidateSpec.HalfHeightOf(shot) * (_bigBlockApplied ? MeadowCandidateSpec.BigBlockScale : 1f));
            if (_worldView != null)
            {
                _worldView.DetailCameraYaw = MeadowCandidateSpec.YawOf(shot);
            }

            if (_preset == PreviewPreset.MeadowV3)
            {
                _v3Rig?.RequestOverhang();
            }
        }

        // 탐험가 후보는 초원 시안 v2 에서만 쓴다(F8 로 기존 캐릭터와 번갈아 본다). 다른 시안으로 가면 기존 캐릭터로 복원한다.
        private void ApplyCharacter()
        {
            bool inSlot = _worldView != null && _worldView.Mode == WorldSelectMode.InSlot;
            bool v3 = _preset == PreviewPreset.MeadowV3;
            bool wantCandidate = inSlot && ((_preset == PreviewPreset.Meadow && !_explorerSheetOff) || (v3 && _explorerSheetOff));
            IntegratedCombatController combat = FindFirstObjectByType<IntegratedCombatController>();
            if (combat == null)
            {
                return;
            }

            if (wantCandidate)
            {
                if (v3)
                {
                    _explorerSheetV3 ??= ExplorerCandidateSheet.Build(true);
                    combat.SetPlayerAppearance(_explorerSheetV3);
                }
                else
                {
                    _explorerSheet ??= ExplorerCandidateSheet.Build();
                    combat.SetPlayerAppearance(_explorerSheet);
                }
            }
            else
            {
                combat.SetPlayerAppearance(null);
            }

            _characterIsCandidate = wantCandidate;
        }

        // 따뜻한 햇빛과 서늘한 그늘. 그늘색은 재질(ShadowTint)이 맡고, 여기서는 해의 색과 세기만 건드려 나갈 때 복원한다.
        private void ApplyMeadowLighting(bool on)
        {
            if (!on)
            {
                RestoreLighting();
                return;
            }

            if (_sun == null)
            {
                foreach (Light candidate in FindObjectsByType<Light>(FindObjectsSortMode.None))
                {
                    if (candidate.type == LightType.Directional)
                    {
                        _sun = candidate;
                        break;
                    }
                }
            }

            if (_sun == null)
            {
                return;
            }

            if (!_sunSaved)
            {
                _savedSunColor = _sun.color;
                _savedSunIntensity = _sun.intensity;
                _savedSunRotation = _sun.transform.rotation;
                _sunSaved = true;
            }

            bool v3Sun = _preset == PreviewPreset.MeadowV3;
            GraytailBiomeLook look = GraytailBiomeLook.For(_lookBiome);
            _sun.color = v3Sun ? look.Sun : MeadowCandidateSpec.SunColor;
            _sun.intensity = v3Sun ? look.SunIntensity : MeadowCandidateSpec.SunIntensity;
            _sunSetColor = _sun.color;
            _sunSetIntensity = _sun.intensity;
            _sunSetByUs = true;
        }

        // 다른 곳이 이미 바꿨으면(예: 큐브 화면 조명 복원) 그 값을 덮어쓰지 않는다.
        private void RestoreLighting()
        {
            if (!_sunSaved || _sun == null)
            {
                _sunSaved = false;
                return;
            }

            if (_sunSetByUs && _sun.color == _sunSetColor)
            {
                _sun.color = _savedSunColor;
            }

            if (_sunSetByUs && Mathf.Approximately(_sun.intensity, _sunSetIntensity))
            {
                _sun.intensity = _savedSunIntensity;
            }

            if (_sunSetByUs)
            {
                _sun.transform.rotation = _savedSunRotation;
            }

            _sunSetByUs = false;
            _sunSaved = false;
        }

        private void ApplyLook(bool active)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            bool isV3 = active && _preset == PreviewPreset.MeadowV3;
            if (!isV3)
            {
                _atmosphere.Disable();
            }

            ApplyMeadowLighting(active && (_preset == PreviewPreset.Meadow || isV3));
            if (_v3Rig != null)
            {
                _v3Rig.SetActive(isV3, cam);
                if (isV3)
                {
                    _v3Rig.RequestOverhang();
                }
            }

            ApplyCharacter();
            if (active && _preset == PreviewPreset.Original && _worldView != null && _worldView.ActiveExplorer != null)
            {
                ApplyCameraShot(MeadowCandidateSpec.CameraShot.Current, _worldView.ActiveExplorer);
            }

            bool isPixel = active && (_preset == PreviewPreset.PixelBg2x || _preset == PreviewPreset.PixelBg3x || isV3);
            bool isCalm = active && (_preset == PreviewPreset.CalmDiorama || _preset == PreviewPreset.Graytail || _preset == PreviewPreset.Meadow);
            if (isV3)
            {
                isCalm = false;
            }


            if (isPixel)
            {
                cam.backgroundColor = new Color(0.74f, 0.88f, 0.98f);
                if (_volume != null)
                {
                    _volume.enabled = false;
                }

                SetPixelPassActive(true);
                if (_pixelPostMat != null)
                {
                    _pixelPostMat.SetFloat("_PixelBlock", _preset == PreviewPreset.PixelBg2x ? 2.0f : 3.0f);
                }

                if (isV3)
                {
                    cam.backgroundColor = GraytailBiomeLook.For(_lookBiome).Sky;
                    if (_gtPostMat == null && _gtPostShader != null && _gtPostShader.isSupported)
                    {
                        _gtPostMat = new Material(_gtPostShader) { name = "Graytail_ScreenPost" };
                        _gtPostMat.SetFloat("_Vignette", MeadowCandidateSpec.V3Vignette);
                    }

                    if (_v3Rig != null)
                    {
                        _v3Rig.PostMaterial = _gtPostMat;
                    }
                }
            }
            else
            {
                SetPixelPassActive(false);
                if (isCalm)
                {
                    cam.backgroundColor = new Color(0.80f, 0.89f, 0.96f);
                    EnsureCalmVolume(cam);
                    if (_volume != null)
                    {
                        _volume.enabled = true;
                    }
                }
                else
                {
                    if (isV3)
                    {
                        cam.backgroundColor = GraytailBiomeLook.For(_lookBiome).Sky;
                    }
                    else if (active)
                    {
                        cam.backgroundColor = new Color(0.74f, 0.88f, 0.98f);
                    }

                    if (_volume != null)
                    {
                        _volume.enabled = false;
                    }
                }
            }
        }

        private void SetPixelPassActive(bool active)
        {
            if (active == _pixelPassActive)
            {
                return;
            }

            Camera mainCam = Camera.main;
            if (active)
            {
                if (mainCam == null || _pixelPostShader == null || !_pixelPostShader.isSupported)
                {
                    return;
                }

                EnsurePixelPassObjects();
                EnsureRenderTextures();

                if (!_cullingSaved)
                {
                    _savedCullingMask = mainCam.cullingMask;
                    _cullingSaved = true;
                }

                mainCam.cullingMask = _savedCullingMask & ~(1 << BlitQuadLayer);
                mainCam.targetTexture = _bgRT;
                _blitCamera.enabled = true;
                _pixelPassActive = true;
            }
            else
            {
                _pixelPassActive = false;
                _heroOcclusion?.Release();
                if (mainCam != null)
                {
                    mainCam.targetTexture = null;
                    if (_cullingSaved)
                    {
                        mainCam.cullingMask = _savedCullingMask;
                        _cullingSaved = false;
                    }
                }

                if (_blitCamera != null) _blitCamera.enabled = false;
            }
        }

        private void EnsurePixelPassObjects()
        {
            if (_pixelPostMat == null)
            {
                _pixelPostMat = new Material(_pixelPostShader);
                _pixelPostMat.SetFloat("_PixelBlock", 2.0f);
                _pixelPostMat.SetFloat("_ColorSteps", 20.0f);
                _pixelPostMat.SetFloat("_DitherStrength", 0.35f);
                _pixelPostMat.SetFloat("_OutlineThreshold", 0.085f);
                _pixelPostMat.SetFloat("_OutlineStrength", 0.32f);
                _pixelPostMat.SetFloat("_EdgeRimStrength", 0.08f);
            }

            if (_blitCamera == null)
            {
                var blitObj = new GameObject("PixelBgDisplayCamera");
                blitObj.transform.SetParent(transform, false);
                blitObj.transform.position = new Vector3(0f, -5000f, 0f);
                _blitCamera = blitObj.AddComponent<Camera>();
                _blitCamera.orthographic = true;
                _blitCamera.orthographicSize = 0.5f;
                _blitCamera.nearClipPlane = 0.1f;
                _blitCamera.farClipPlane = 10f;
                _blitCamera.depth = 5f;
                _blitCamera.cullingMask = 1 << BlitQuadLayer;
                _blitCamera.clearFlags = CameraClearFlags.SolidColor;
                _blitCamera.backgroundColor = Color.black;
                _blitCamera.allowHDR = false;
                _blitCamera.allowMSAA = false;

                var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.name = "PixelBgQuad";
                Destroy(quad.GetComponent<Collider>());
                quad.layer = BlitQuadLayer;
                quad.transform.SetParent(blitObj.transform, false);
                quad.transform.localPosition = new Vector3(0f, 0f, 1f);
                Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
                _quadMat = new Material(unlit);
                _quadMat.SetColor("_BaseColor", Color.white);
                quad.GetComponent<Renderer>().sharedMaterial = _quadMat;
                _blitQuad = quad.transform;

                UniversalAdditionalCameraData blitData = _blitCamera.GetUniversalAdditionalCameraData();
                blitData.renderType = CameraRenderType.Base;
                blitData.renderPostProcessing = false;
            }
        }

        private void EnsureRenderTextures()
        {
            int w = Mathf.Max(64, Screen.width);
            int h = Mathf.Max(64, Screen.height);
            if (_bgRT != null && _bgRT.width == w && _bgRT.height == h)
            {
                return;
            }

            if (_bgRT != null) { _bgRT.Release(); Destroy(_bgRT); }
            if (_postRT != null) { _postRT.Release(); Destroy(_postRT); }

            _bgRT = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                filterMode = FilterMode.Point,
            };
            _bgRT.Create();

            _postRT = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                filterMode = FilterMode.Point,
            };
            _postRT.Create();

            if (_quadMat != null)
            {
                _quadMat.SetTexture("_BaseMap", _postRT);
            }
        }

        private void ReleasePixelPassResources()
        {
            if (_bgRT != null) { _bgRT.Release(); Destroy(_bgRT); _bgRT = null; }
            if (_postRT != null) { _postRT.Release(); Destroy(_postRT); _postRT = null; }
            if (_pixelPostMat != null) { Destroy(_pixelPostMat); _pixelPostMat = null; }
            if (_quadMat != null) { Destroy(_quadMat); _quadMat = null; }
            if (_gtPostMat != null) { Destroy(_gtPostMat); _gtPostMat = null; }
        }

        private void EnsureCalmVolume(Camera cam)
        {
            if (!_postSaved)
            {
                _cameraData = cam.GetUniversalAdditionalCameraData();
                if (_cameraData != null)
                {
                    _savedPostProcessing = _cameraData.renderPostProcessing;
                    _cameraData.renderPostProcessing = true;
                    _postSaved = true;
                }
            }

            if (_volume != null)
            {
                return;
            }

            _calmProfile = ScriptableObject.CreateInstance<VolumeProfile>();

            ColorAdjustments color = _calmProfile.Add<ColorAdjustments>(true);
            color.postExposure.value = -0.02f;
            color.contrast.value = -4f;
            color.saturation.value = -12f;
            color.colorFilter.value = new Color(1.00f, 0.995f, 0.98f);

            ShadowsMidtonesHighlights tones = _calmProfile.Add<ShadowsMidtonesHighlights>(true);
            tones.shadows.value = new Vector4(0.95f, 0.97f, 1.06f, 0.04f);
            tones.highlights.value = new Vector4(1.03f, 1.01f, 0.97f, 0f);

            Bloom bloom = _calmProfile.Add<Bloom>(true);
            bloom.threshold.value = 0.85f;
            bloom.intensity.value = 0.22f;
            bloom.scatter.value = 0.62f;

            Vignette vignette = _calmProfile.Add<Vignette>(true);
            vignette.intensity.value = 0.14f;
            vignette.smoothness.value = 0.45f;

            var holder = new GameObject("CalmDioramaVolume");
            holder.transform.SetParent(transform, false);
            _volume = holder.AddComponent<Volume>();
            _volume.isGlobal = true;
            _volume.priority = 20f;
            _volume.sharedProfile = _calmProfile;
        }

        private void RestorePostProcessing()
        {
            if (_postSaved && _cameraData != null)
            {
                _cameraData.renderPostProcessing = _savedPostProcessing;
                _postSaved = false;
            }
        }
    }
}
