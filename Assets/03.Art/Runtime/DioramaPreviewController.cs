using System.Collections.Generic;
using CUBE.WorldSelect;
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
        }

        private const string ResourceRoot = "CalmDiorama/";
        private const int BlitQuadLayer = 30;
        private const int HeroOverlayLayer = 31;

        [SerializeField] private WorldSelectView _worldView;

        private PreviewPreset _preset = PreviewPreset.PixelBg2x;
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
        private Camera _heroCamera;
        private Transform _blitQuad;
        private int _savedCullingMask;
        private bool _cullingSaved;
        private readonly List<GameObject> _heroLayerObjects = new();
        private readonly List<int> _heroOriginalLayers = new();

        private GUIStyle _pillStyle;

        // PROVISIONAL(확정 아님): Graytail 시안에서 적·바닥 무기의 도트 크기를 주인공(배율 0.8)과 같은 격자에 맞춘다.
        private const float GraytailEntityDotScale = SlotExplorer.ExplorationScale;
        private const float EntityScanSeconds = 0.4f;
        private readonly Dictionary<Transform, Vector3> _dotScaled = new();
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
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            SetPixelPassActive(false);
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

            if (inSlot)
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null && keyboard.f6Key.wasPressedThisFrame)
                {
                    _preset = (PreviewPreset)(((int)_preset + 1) % 5);
                    ApplyToExplorer(explorer);
                    ApplyLook(true);
                }
                else if (_appliedExplorer != explorer || _lastMode != WorldSelectMode.InSlot)
                {
                    ApplyToExplorer(explorer);
                    ApplyLook(true);
                }

                if (_pixelPassActive)
                {
                    EnsureHeroSpritesOnOverlayLayer();
                }

                SyncEntityDots(_preset == PreviewPreset.Graytail);
            }
            else if (_lastMode == WorldSelectMode.InSlot)
            {
                SyncEntityDots(false);
                _appliedExplorer = null;
                ApplyLook(false);
            }

            _lastMode = mode;
        }

        private void SyncEntityDots(bool on)
        {
            if (!on)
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
                return;
            }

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
                    : null;
                if (target != null && !_dotScaled.ContainsKey(target))
                {
                    _dotScaled[target] = target.localScale;
                    target.localScale = target.localScale * GraytailEntityDotScale;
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
            if (mainCam == null || _blitCamera == null || _heroCamera == null)
            {
                return;
            }

            EnsureRenderTextures();
            if (mainCam.targetTexture != _bgRT)
            {
                mainCam.targetTexture = _bgRT;
            }

            // 화면 비율에 맞춰 배경 쿼드 크기를 맞추고, 캐릭터 카메라가 메인 카메라를 정확히 따라가게 한다.
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            _blitQuad.localScale = new Vector3(aspect, 1f, 1f);

            _heroCamera.transform.SetPositionAndRotation(mainCam.transform.position, mainCam.transform.rotation);
            _heroCamera.orthographic = mainCam.orthographic;
            _heroCamera.orthographicSize = mainCam.orthographicSize;
            _heroCamera.fieldOfView = mainCam.fieldOfView;
            _heroCamera.nearClipPlane = mainCam.nearClipPlane;
            _heroCamera.farClipPlane = mainCam.farClipPlane;
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (!_pixelPassActive || renderingCamera != _blitCamera)
            {
                return;
            }

            if (_bgRT != null && _postRT != null && _pixelPostMat != null)
            {
                Graphics.Blit(_bgRT, _postRT, _pixelPostMat);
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
                _ => "[F6] 시안: 기본 원본",
            };

            const float Width = 250f;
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
        }

        private void ApplyLook(bool active)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            bool isPixel = active && (_preset == PreviewPreset.PixelBg2x || _preset == PreviewPreset.PixelBg3x);
            bool isCalm = active && (_preset == PreviewPreset.CalmDiorama || _preset == PreviewPreset.Graytail);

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
                    if (active)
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

                mainCam.cullingMask = _savedCullingMask & ~(1 << BlitQuadLayer) & ~(1 << HeroOverlayLayer);
                mainCam.targetTexture = _bgRT;
                _blitCamera.enabled = true;
                _heroCamera.enabled = true;
                _pixelPassActive = true;
                EnsureHeroSpritesOnOverlayLayer();
            }
            else
            {
                _pixelPassActive = false;
                RestoreHeroLayers();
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
                if (_heroCamera != null) _heroCamera.enabled = false;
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

                var heroObj = new GameObject("CrispHeroOverlayCamera");
                heroObj.transform.SetParent(transform, false);
                _heroCamera = heroObj.AddComponent<Camera>();
                _heroCamera.depth = 10f;
                _heroCamera.cullingMask = 1 << HeroOverlayLayer;
                _heroCamera.clearFlags = CameraClearFlags.Depth;
                _heroCamera.allowHDR = false;
                _heroCamera.allowMSAA = false;

                // URP Overlay 카메라 스택으로 연결해 배경 쿼드 위에 원본 도트 캐릭터만 선명하게 합성한다.
                UniversalAdditionalCameraData heroData = _heroCamera.GetUniversalAdditionalCameraData();
                heroData.renderType = CameraRenderType.Overlay;
                heroData.renderPostProcessing = false;

                UniversalAdditionalCameraData blitData = _blitCamera.GetUniversalAdditionalCameraData();
                blitData.renderType = CameraRenderType.Base;
                blitData.renderPostProcessing = false;
                blitData.cameraStack.Add(_heroCamera);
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

        private void EnsureHeroSpritesOnOverlayLayer()
        {
            if (_worldView == null)
            {
                return;
            }

            Transform root = _worldView.transform;
            MoveChildSpriteToOverlay(root.Find("DetailPlayer/Sprite"));
            MoveChildSpriteToOverlay(root.Find("Explorer/Sprite"));
        }

        private void MoveChildSpriteToOverlay(Transform target)
        {
            if (target == null || target.gameObject.layer == HeroOverlayLayer)
            {
                return;
            }

            GameObject go = target.gameObject;
            _heroLayerObjects.Add(go);
            _heroOriginalLayers.Add(go.layer);
            go.layer = HeroOverlayLayer;
        }

        private void RestoreHeroLayers()
        {
            for (int i = 0; i < _heroLayerObjects.Count; i++)
            {
                if (_heroLayerObjects[i] != null)
                {
                    _heroLayerObjects[i].layer = _heroOriginalLayers[i];
                }
            }

            _heroLayerObjects.Clear();
            _heroOriginalLayers.Clear();
        }

        private void ReleasePixelPassResources()
        {
            if (_bgRT != null) { _bgRT.Release(); Destroy(_bgRT); _bgRT = null; }
            if (_postRT != null) { _postRT.Release(); Destroy(_postRT); _postRT = null; }
            if (_pixelPostMat != null) { Destroy(_pixelPostMat); _pixelPostMat = null; }
            if (_quadMat != null) { Destroy(_quadMat); _quadMat = null; }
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
