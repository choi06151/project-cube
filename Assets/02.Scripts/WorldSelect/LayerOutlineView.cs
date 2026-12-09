using System;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 지금 돌아가는 층의 실제 외곽선. 상자 틀이 아니라 층 지형의 화면 실루엣을 따서 긋는다.
    /// 방법: 전용 보조 카메라가 레이어 <see cref="MaskLayer"/> 의 마스크 메시(슬롯 지형과 같은 메시)만 렌더 텍스처에 그린다 —
    /// 돌아가는 층은 흰색, 나머지 층은 검은색(가림막). 화면 전체 사각형(LayerOutline 셰이더)이 그 텍스처의 윤곽을 도트 격자에 맞춰 덧그린다.
    /// 드래그 중, 드래그를 놓고 90° 로 맞춰지는 동안, 키 회전 중에만 켜진다.
    /// </summary>
    public sealed class LayerOutlineView : IDisposable
    {
        // 마스크 메시가 쓰는 Unity 레이어. 이름 없는 빈 레이어이고, 메인 카메라는 이 레이어를 그리지 않는다.
        public const int MaskLayer = 30;

        private readonly Camera _main;
        private readonly Camera _maskCamera;
        private readonly Material _outlineMaterial;
        private readonly Material _whiteMaterial;
        private readonly Material _blackMaterial;
        private readonly GameObject _quad;
        private readonly Mesh _quadMesh;
        private readonly Mesh[] _meshes = new Mesh[CubePlacement.SlotCount];
        private readonly MeshRenderer[] _renderers = new MeshRenderer[CubePlacement.SlotCount];
        private readonly int[] _materialCounts = new int[CubePlacement.SlotCount];
        private readonly bool[] _inLayer = new bool[CubePlacement.SlotCount];
        private RenderTexture _target;
        private bool _shown;

        /// <param name="camera">메인 카메라. 보조 카메라는 이 카메라와 같은 자리·크기로 맞춘다.</param>
        /// <param name="parent">외곽선 사각형을 붙일 부모.</param>
        /// <param name="slots">슬롯 Transform(마스크 메시가 슬롯의 자식이라 층과 함께 돈다).</param>
        /// <param name="terrain">슬롯 지형 메시의 출처(같은 메시를 공유하므로 새 시드에도 따라간다).</param>
        public LayerOutlineView(Camera camera, Transform parent, Transform[] slots, CubeTerrainRenderer terrain)
        {
            _main = camera;
            _main.cullingMask &= ~(1 << MaskLayer);

            Shader maskShader = Resources.Load<Shader>("Outline/LayerMask");
            _whiteMaterial = new Material(maskShader);
            _whiteMaterial.SetFloat("_Value", 1f);
            _blackMaterial = new Material(maskShader);
            _blackMaterial.SetFloat("_Value", 0f);

            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                var mask = new GameObject("LayerMask") { layer = MaskLayer };
                mask.transform.SetParent(slots[id], false);
                _meshes[id] = terrain.MeshOf(id);
                mask.AddComponent<MeshFilter>().sharedMesh = _meshes[id];
                _renderers[id] = mask.AddComponent<MeshRenderer>();
                _renderers[id].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _renderers[id].receiveShadows = false;
                _renderers[id].enabled = false;
            }

            var cameraObject = new GameObject("LayerMaskCamera");
            cameraObject.transform.SetParent(camera.transform, false);
            _maskCamera = cameraObject.AddComponent<Camera>();
            _maskCamera.clearFlags = CameraClearFlags.SolidColor;
            _maskCamera.backgroundColor = Color.black;
            _maskCamera.cullingMask = 1 << MaskLayer;
            _maskCamera.allowMSAA = false;
            _maskCamera.allowHDR = false;
            _maskCamera.enabled = false;

            _outlineMaterial = new Material(Resources.Load<Shader>("Outline/LayerOutline"));
            _quadMesh = BuildQuad();
            _quad = new GameObject("LayerOutline");
            _quad.transform.SetParent(parent, false);
            _quad.AddComponent<MeshFilter>().sharedMesh = _quadMesh;
            var quadRenderer = _quad.AddComponent<MeshRenderer>();
            quadRenderer.sharedMaterial = _outlineMaterial;
            quadRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            quadRenderer.receiveShadows = false;
            _quad.SetActive(false);
        }

        /// <summary>돌아가는 층이 있으면 그 외곽선을 켜고 마스크를 갱신한다. 없으면 모두 끈다.</summary>
        public void Refresh(CubeRig rig)
        {
            // 벌려 보기에서는 슬롯이 흩어져 있어 층의 윤곽이 의미 없다.
            bool active = rig.LayerActive && !rig.Exploded;
            if (!active)
            {
                if (_shown)
                {
                    SetShown(false);
                }

                return;
            }

            EnsureTarget();
            SyncCamera();
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                ApplyMask(id, rig.IsInActiveLayer(id));
            }

            if (!_shown)
            {
                SetShown(true);
            }
        }

        public void Dispose()
        {
            if (_main != null)
            {
                _main.cullingMask |= 1 << MaskLayer;
            }

            if (_maskCamera != null)
            {
                _maskCamera.targetTexture = null;
                UnityEngine.Object.Destroy(_maskCamera.gameObject);
            }

            if (_target != null)
            {
                _target.Release();
                UnityEngine.Object.Destroy(_target);
            }

            UnityEngine.Object.Destroy(_quadMesh);
            UnityEngine.Object.Destroy(_outlineMaterial);
            UnityEngine.Object.Destroy(_whiteMaterial);
            UnityEngine.Object.Destroy(_blackMaterial);
            UnityEngine.Object.Destroy(_quad);
        }

        private void SetShown(bool shown)
        {
            _shown = shown;
            _maskCamera.enabled = shown;
            _quad.SetActive(shown);
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                _renderers[id].enabled = shown;
            }
        }

        // 화면 크기와 같은 렌더 텍스처. 창 크기가 바뀌면 다시 만든다.
        private void EnsureTarget()
        {
            int width = Mathf.Max(Screen.width, 16);
            int height = Mathf.Max(Screen.height, 16);
            if (_target != null && _target.width == width && _target.height == height)
            {
                return;
            }

            if (_target != null)
            {
                _maskCamera.targetTexture = null;
                _target.Release();
                UnityEngine.Object.Destroy(_target);
            }

            _target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                name = "LayerOutlineMask",
                filterMode = FilterMode.Point,
                useMipMap = false,
                antiAliasing = 1,
            };
            _target.Create();
            _maskCamera.targetTexture = _target;
            _outlineMaterial.SetTexture("_MaskTex", _target);
        }

        // 보조 카메라는 메인 카메라의 자식이라 위치·회전은 따라온다. 직교 크기와 클립 거리는 매 프레임 맞춘다.
        private void SyncCamera()
        {
            _maskCamera.orthographic = _main.orthographic;
            _maskCamera.orthographicSize = _main.orthographicSize;
            _maskCamera.fieldOfView = _main.fieldOfView;
            _maskCamera.nearClipPlane = _main.nearClipPlane;
            _maskCamera.farClipPlane = _main.farClipPlane;
            _maskCamera.depth = _main.depth - 1f;
        }

        // 마스크 메시의 재질을 슬롯이 돌아가는 층에 속하는지에 맞춘다. 서브메시 수는 시드마다 다르므로 바뀔 때만 배열을 새로 만든다.
        private void ApplyMask(int id, bool inLayer)
        {
            int count = _meshes[id].subMeshCount;
            if (_materialCounts[id] == count && _inLayer[id] == inLayer)
            {
                return;
            }

            Material source = inLayer ? _whiteMaterial : _blackMaterial;
            var materials = new Material[count];
            for (int i = 0; i < count; i++)
            {
                materials[i] = source;
            }

            _renderers[id].sharedMaterials = materials;
            _materialCounts[id] = count;
            _inLayer[id] = inLayer;
        }

        // 정점이 곧 클립 좌표다. 컬링에서 빠지지 않도록 경계는 아주 크게 둔다.
        private static Mesh BuildQuad()
        {
            var mesh = new Mesh { name = "LayerOutlineQuad" };
            mesh.SetVertices(new[]
            {
                new Vector3(-1f, -1f, 0f),
                new Vector3(-1f, 1f, 0f),
                new Vector3(1f, 1f, 0f),
                new Vector3(1f, -1f, 0f),
            });
            mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
            return mesh;
        }
    }
}
