using System.Collections.Generic;
using CUBE.DioramaTest;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CUBE.Art
{
    /// <summary>
    /// <see cref="DioramaTestView"/>가 만든 큐브 맵에 KUBIKOS 외관과 화면 보정을 덧입힌다. 같은 오브젝트에 붙이기만 하면 된다.
    /// 이동·충돌·컷어웨이는 원래 코드가 그대로 맡는다.
    /// </summary>
    [RequireComponent(typeof(DioramaTestView))]
    public sealed class DioramaSkin : MonoBehaviour
    {
        [SerializeField] private VoxelSkinProfile _profile;
        [SerializeField] private Camera _camera;
        [SerializeField] private bool _lowRes = true;

        private VolumeProfile _volumeProfile;
        private bool _applied;
        private Light _sun;
        private Color _previousSunColor;
        private UniversalAdditionalCameraData _cameraData;
        private bool _previousPostProcessing;

        private void Start()
        {
            Apply();
            if (_lowRes)
            {
                GetComponent<DioramaTestView>().SetLowRes(true);
            }
        }

        private void OnDestroy()
        {
            Restore();
        }

        /// <summary>맵이 만들어진 뒤 외관을 입힌다. 두 번째 호출부터는 아무것도 하지 않는다.</summary>
        public void Apply()
        {
            if (_applied)
            {
                return;
            }

            if (_profile == null)
            {
                _profile = Resources.Load<VoxelSkinProfile>("VoxelSkinProfile");
            }

            Transform voxels = transform.Find("Voxels");
            Transform decor = transform.Find("Decor");
            if (_profile == null || voxels == null || decor == null)
            {
                Debug.LogWarning("DioramaSkin: 프로필 또는 맵이 없어 외관을 입히지 않았다.", this);
                return;
            }

            _applied = true;
            var props = new GameObject("KubikosProps").transform;
            props.SetParent(transform, false);
            DressVoxels(voxels, props);
            ReplaceDecor(decor, props);
            ApplyLook();
        }

        /// <summary>햇빛 색·후처리를 원래대로 돌린다(큐브 화면과 카메라를 나눠 쓰기 때문).</summary>
        public void Restore()
        {
            if (_volumeProfile == null)
            {
                return;
            }

            if (_sun != null)
            {
                _sun.color = _previousSunColor;
            }

            if (_cameraData != null)
            {
                _cameraData.renderPostProcessing = _previousPostProcessing;
            }

            DestroyAny(_volumeProfile);
            _volumeProfile = null;
        }

        // PROVISIONAL(확정 아님): 시험 맵은 칸 종류를 밖에 알려 주지 않으므로 색으로 되짚는다.
        // 기능 쪽 지형이 연결되면 이 함수 대신 지형 데이터에서 SkinKind 를 바로 정한다.
        private static SkinKind Classify(Color color)
        {
            if (color.r < 0.25f)
            {
                return SkinKind.Keep;
            }

            if (color.r > 0.9f && color.b > 0.9f)
            {
                return SkinKind.Snow;
            }

            if (color.r <= 0.52f && color.g > 0.65f)
            {
                return SkinKind.Leaf;
            }

            if (color.g > color.r && color.g > color.b + 0.2f)
            {
                return SkinKind.Grass;
            }

            if (color.b >= color.r)
            {
                return SkinKind.Rock;
            }

            if (color.g <= 0.51f)
            {
                return SkinKind.Trunk;
            }

            return color.b >= 0.555f ? SkinKind.DeepSoil : SkinKind.Soil;
        }

        private static int Hash(Vector3 position)
        {
            Vector3Int cell = Vector3Int.FloorToInt(position);
            return (cell.x * 73856093 ^ cell.y * 19349663 ^ cell.z * 83492791) & 0x7fffffff;
        }

        private static void DestroyAny(Object target)
        {
            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }

        private void DressVoxels(Transform voxels, Transform props)
        {
            var trunkBases = new Dictionary<Vector2Int, Vector3>();
            var grassTops = new List<Vector3>();
            var occupied = new HashSet<Vector3Int>();
            foreach (Transform voxel in voxels)
            {
                occupied.Add(Vector3Int.FloorToInt(voxel.position));
            }

            foreach (Transform voxel in voxels)
            {
                var voxelRenderer = voxel.GetComponent<MeshRenderer>();
                Vector3 center = voxel.position;
                int hash = Hash(center);
                SkinKind kind = Classify(voxelRenderer.sharedMaterial.GetColor("_BaseColor"));

                if (kind == SkinKind.Trunk || kind == SkinKind.Leaf)
                {
                    voxelRenderer.enabled = false;
                    if (kind == SkinKind.Trunk)
                    {
                        var column = new Vector2Int(Mathf.FloorToInt(center.x), Mathf.FloorToInt(center.z));
                        if (!trunkBases.TryGetValue(column, out Vector3 lowest) || center.y - 0.5f < lowest.y)
                        {
                            trunkBases[column] = center + Vector3.down * 0.5f;
                        }
                    }

                    continue;
                }

                if (kind == SkinKind.Grass && !occupied.Contains(Vector3Int.FloorToInt(center) + Vector3Int.up))
                {
                    grassTops.Add(center + Vector3.up * 0.5f);
                }

                _profile.Dress(voxelRenderer, kind, hash);
            }

            foreach (Vector3 foot in trunkBases.Values)
            {
                int hash = Hash(foot);
                Spawn(_profile.Trees, hash, foot, 3.1f + hash % 5 * 0.15f, props);
            }

            foreach (Vector3 top in grassTops)
            {
                int hash = Hash(top);
                if (hash % 9 == 2)
                {
                    Spawn(_profile.Tufts, hash / 9, top, 0.7f, props);
                }
            }
        }

        // 원래의 큐브 꽃·바위 자리를 그대로 쓴다. 수정(자식 광원)과 구름(큰 크기)은 남긴다.
        private void ReplaceDecor(Transform decor, Transform props)
        {
            foreach (Transform piece in decor)
            {
                float size = piece.localScale.x;
                if (piece.childCount > 0 || size > 0.6f)
                {
                    continue;
                }

                piece.GetComponent<MeshRenderer>().enabled = false;
                Vector3 foot = piece.position + Vector3.down * (size * 0.5f);
                int hash = Hash(piece.position);
                bool isFlower = size < 0.4f;
                Spawn(isFlower ? _profile.Flowers : _profile.Stones, hash, foot, isFlower ? 1.1f : 0.75f, props);
            }
        }

        private void Spawn(GameObject[] set, int hash, Vector3 position, float scale, Transform parent)
        {
            if (set == null || set.Length == 0)
            {
                return;
            }

            GameObject source = set[hash % set.Length];
            if (source == null)
            {
                return;
            }

            Quaternion rotation = Quaternion.Euler(0f, hash % 4 * 90f, 0f);
            GameObject instance = Instantiate(source, position, rotation, parent);
            instance.transform.localScale *= scale;
            foreach (Renderer part in instance.GetComponentsInChildren<Renderer>())
            {
                part.sharedMaterial = _profile.Soft(part.sharedMaterial);
            }
        }

        // PROVISIONAL(확정 아님): 색 보정 수치는 시험값이다. 거리 안개는 직교 카메라에서 화면 전체를 덮어 쓰지 않는다.
        private void ApplyLook()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
            }

            if (_camera == null)
            {
                return;
            }

            _cameraData = _camera.GetUniversalAdditionalCameraData();
            _previousPostProcessing = _cameraData.renderPostProcessing;
            _cameraData.renderPostProcessing = true;

            _sun = RenderSettings.sun;
            foreach (Light candidate in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (_sun == null && candidate.type == LightType.Directional)
                {
                    _sun = candidate;
                }
            }

            if (_sun != null)
            {
                _previousSunColor = _sun.color;
                _sun.color = new Color(1f, 0.94f, 0.82f);
            }

            _volumeProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            ColorAdjustments color = _volumeProfile.Add<ColorAdjustments>(true);
            color.postExposure.value = -0.05f;
            color.contrast.value = 3f;
            color.saturation.value = -8f;
            ShadowsMidtonesHighlights tones = _volumeProfile.Add<ShadowsMidtonesHighlights>(true);
            tones.shadows.value = new Vector4(0.9f, 0.92f, 1.15f, 0f);
            tones.highlights.value = new Vector4(1.05f, 1.01f, 0.95f, 0f);
            Bloom bloom = _volumeProfile.Add<Bloom>(true);
            bloom.threshold.value = 1f;
            bloom.intensity.value = 0.35f;
            Vignette vignette = _volumeProfile.Add<Vignette>(true);
            vignette.intensity.value = 0.18f;

            var volumeObject = new GameObject("LookVolume");
            volumeObject.transform.SetParent(transform, false);
            var volume = volumeObject.AddComponent<Volume>();
            volume.priority = 10f;
            volume.sharedProfile = _volumeProfile;
        }
    }
}
