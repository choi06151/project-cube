using CUBE.Shared;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CUBE.Art
{
    /// <summary>
    /// 탐험 화면의 분리 픽셀 패스. 메인 카메라를 화면 크기 렌더 텍스처에 그리고, 후처리 재질로 한 번 거른 결과를
    /// 별도 카메라 앞의 쿼드로 화면에 띄운다(배경만 도트로 거르고 2D 캐릭터는 원래 선명도로 남기기 위해서).
    /// 탐험 화면과 전투 공방(<see cref="FlatArenaLook"/>)이 같이 쓴다.
    /// </summary>
    internal sealed class GraytailPixelPass
    {
        private const int BlitQuadLayer = 30;

        private readonly Transform _host;
        private RenderTexture _bgRT;
        private RenderTexture _postRT;
        private Material _quadMat;
        private Camera _blitCamera;
        private Transform _blitQuad;
        private int _savedCullingMask;
        private bool _cullingSaved;

        /// <param name="host">표시용 카메라·쿼드를 붙일 부모.</param>
        public GraytailPixelPass(Transform host)
        {
            _host = host;
        }

        /// <summary>패스가 켜져 메인 카메라가 렌더 텍스처에 그리고 있는가.</summary>
        public bool IsActive { get; private set; }

        /// <summary>배경 렌더 텍스처를 화면 텍스처로 거르는 후처리 재질. null 이면 거르지 않는다.</summary>
        public Material PostMaterial { get; set; }

        /// <summary>렌더 텍스처에 그릴 카메라. null 이면 <see cref="Camera.main"/>.</summary>
        public Camera TargetCamera { get; set; }

        private Camera MainCamera => TargetCamera != null ? TargetCamera : Camera.main;

        /// <summary>패스를 켜고 끈다. 메인 카메라가 없거나 후처리 재질이 없으면 켜지 않는다.</summary>
        public void SetActive(bool active)
        {
            if (active == IsActive)
            {
                return;
            }

            Camera mainCam = MainCamera;
            if (active)
            {
                if (mainCam == null || PostMaterial == null)
                {
                    return;
                }

                EnsureObjects();
                EnsureRenderTextures();
                if (!_cullingSaved)
                {
                    _savedCullingMask = mainCam.cullingMask;
                    _cullingSaved = true;
                }

                mainCam.cullingMask = _savedCullingMask & ~(1 << BlitQuadLayer);
                mainCam.targetTexture = _bgRT;
                _blitCamera.enabled = true;
                RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
                IsActive = true;
                return;
            }

            IsActive = false;
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            if (mainCam != null)
            {
                mainCam.targetTexture = null;
                if (_cullingSaved)
                {
                    mainCam.cullingMask = _savedCullingMask;
                    _cullingSaved = false;
                }
            }

            if (_blitCamera != null)
            {
                _blitCamera.enabled = false;
            }
        }

        /// <summary>LateUpdate 에서 부른다. 화면 크기가 바뀌면 텍스처를 다시 만들고 쿼드 비율을 맞춘다.</summary>
        public void LateTick()
        {
            if (!IsActive)
            {
                return;
            }

            Camera mainCam = MainCamera;
            if (mainCam == null || _blitCamera == null)
            {
                return;
            }

            EnsureRenderTextures();
            if (mainCam.targetTexture != _bgRT)
            {
                mainCam.targetTexture = _bgRT;
            }

            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            _blitQuad.localScale = new Vector3(aspect, 1f, 1f);
        }

        /// <summary>패스를 끄고 만든 텍스처·재질을 지운다. 후처리 재질은 넘겨준 쪽 소유라 지우지 않는다.</summary>
        public void Dispose()
        {
            SetActive(false);
            ReleaseTexture(ref _bgRT);
            ReleaseTexture(ref _postRT);
            if (_quadMat != null)
            {
                Object.Destroy(_quadMat);
                _quadMat = null;
            }
        }

        private static void ReleaseTexture(ref RenderTexture texture)
        {
            if (texture == null)
            {
                return;
            }

            texture.Release();
            Object.Destroy(texture);
            texture = null;
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (!IsActive || renderingCamera != _blitCamera)
            {
                return;
            }

            if (_bgRT != null && _postRT != null && PostMaterial != null)
            {
                Graphics.Blit(_bgRT, _postRT, PostMaterial);
            }
        }

        private void EnsureObjects()
        {
            if (_blitCamera != null)
            {
                return;
            }

            var blitObj = new GameObject("PixelBgDisplayCamera");
            blitObj.transform.SetParent(_host, false);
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
            Object.Destroy(quad.GetComponent<Collider>());
            quad.layer = BlitQuadLayer;
            quad.transform.SetParent(blitObj.transform, false);
            quad.transform.localPosition = new Vector3(0f, 0f, 1f);
            _quadMat = new Material(PipelineShaders.Unlit);
            _quadMat.SetColor(ShaderIds.BaseColor, Color.white);
            quad.GetComponent<Renderer>().sharedMaterial = _quadMat;
            _blitQuad = quad.transform;

            UniversalAdditionalCameraData blitData = _blitCamera.GetUniversalAdditionalCameraData();
            blitData.renderType = CameraRenderType.Base;
            blitData.renderPostProcessing = false;
        }

        private void EnsureRenderTextures()
        {
            int w = Mathf.Max(64, Screen.width);
            int h = Mathf.Max(64, Screen.height);
            if (_bgRT != null && _bgRT.width == w && _bgRT.height == h)
            {
                return;
            }

            ReleaseTexture(ref _bgRT);
            ReleaseTexture(ref _postRT);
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
                _quadMat.SetTexture(ShaderIds.BaseMap, _postRT);
            }
        }
    }
}
