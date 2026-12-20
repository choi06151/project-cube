using System;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 탐험 화면의 패럴랙스 원경(산 능선 두 겹 + 구름 띠). 하늘색에서 색을 파생하므로 시간대·군계·날씨를 따라가고,
    /// 서 있는 자리가 움직이면 화면 가로 방향 이동량만큼 먼 층일수록 조금만 밀려 깊이가 느껴진다. 규칙과는 무관한 표시 전용이다.
    /// PROVISIONAL(확정 아님): 모양·색 섞음·시차 계수는 시험값이다.
    /// </summary>
    public sealed class DistantBackdropView : IDisposable
    {
        // 화면 이동 1 대비 층이 밀리는 비율(작을수록 멀다).
        private const float FarParallax = 0.10f;
        private const float NearParallax = 0.22f;
        private const float CloudParallax = 0.05f;
        private const float CloudDriftPixelsPerSecond = 6f;
        // 한 프레임에 이만큼(월드) 넘게 움직이면 순간이동(면 전환·재배치)으로 보고 밀지 않는다.
        private const float JumpDistance = 6f;
        private const float DotPixels = 3f;

        private static readonly int PixelSizeId = Shader.PropertyToID("_PixelSize");
        private static readonly int SkyId = Shader.PropertyToID("_Sky");
        private static readonly int FarColorId = Shader.PropertyToID("_FarColor");
        private static readonly int NearColorId = Shader.PropertyToID("_NearColor");
        private static readonly int RimColorId = Shader.PropertyToID("_RimColor");
        private static readonly int CloudColorId = Shader.PropertyToID("_CloudColor");
        private static readonly int RidgeId = Shader.PropertyToID("_Ridge");
        private static readonly int ScrollId = Shader.PropertyToID("_Scroll");
        private static readonly int Scroll2Id = Shader.PropertyToID("_Scroll2");
        private static readonly int TreesId = Shader.PropertyToID("_Trees");
        private static readonly int MesaId = Shader.PropertyToID("_Mesa");

        private readonly GameObject _quad;
        private readonly Mesh _mesh;
        private readonly Material _material;
        private Vector3 _lastFocus;
        private bool _hasLast;
        private float _farScroll;
        private float _nearScroll;
        private float _cloudScroll;
        private Vector4 _ridge = new(0.05f, 0.3f, 2f, 0.5f);
        private float _horizon = 0.8f;
        private float _trees;
        private float _mesa;
        private static readonly int ConesId = Shader.PropertyToID("_Cones");
        private float _cones;
        private static readonly int SpiresId = Shader.PropertyToID("_Spires");
        private float _spires;
        private static readonly int CapsId = Shader.PropertyToID("_Caps");
        private float _caps;
        private static readonly int MeadowId = Shader.PropertyToID("_Meadow");
        private float _meadow;

        /// <param name="parent">원경 오브젝트를 붙일 부모.</param>
        public DistantBackdropView(Transform parent)
        {
            Shader shader = Resources.Load<Shader>("Graytail/DistantBackdrop");
            if (shader == null)
            {
                Debug.LogError("Graytail/DistantBackdrop 셰이더를 찾지 못해 원경을 그리지 않는다.");
                return;
            }

            _material = new Material(shader);
            _mesh = new Mesh { name = "DistantBackdrop" };
            _mesh.SetVertices(new[] { new Vector3(-1f, -1f, 0f), new Vector3(-1f, 1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(1f, -1f, 0f) });
            _mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
            _quad = new GameObject("DistantBackdrop");
            _quad.transform.SetParent(parent, false);
            _quad.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var meshRenderer = _quad.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = _material;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            // 2D 렌더러는 셰이더 큐가 아니라 정렬 순서로 그린다. 가장 낮게 두지 않으면 플레이어 스프라이트 위에 덮여 단색 실루엣이 된다(2026-12-15 사용자 제보).
            meshRenderer.sortingOrder = short.MinValue;
            _quad.SetActive(false);
        }

        /// <summary>켜고 끈다. 끄면 다음에 켤 때 이동량 기준을 새로 잡는다.</summary>
        public void SetActive(bool active)
        {
            if (_quad == null)
            {
                return;
            }

            _quad.SetActive(active);
            if (!active)
            {
                _hasLast = false;
            }
        }

        /// <summary>한 프레임 갱신.</summary>
        /// <param name="camera">화면 가로축과 확대 배율을 읽을 카메라.</param>
        /// <param name="focus">서 있는 자리(월드).</param>
        /// <param name="sky">지금 하늘색(시간대 반영).</param>
        /// <param name="biome">서 있는 군계.</param>
        /// <param name="neighbor">이웃 군계(경계 근처).</param>
        /// <param name="neighborWeight">이웃 군계 비중(0~1).</param>
        /// <param name="sunColor">해 색(능선 윗선·구름 빛).</param>
        /// <param name="wet">비 정도(0~1). 비 오면 구름이 두꺼워지고 먼 산이 흐려진다.</param>
        /// <param name="faceUp">서 있는 면의 위쪽(수평 앞쪽 방향을 구한다).</param>
        /// <param name="reach">서 있는 자리에서 지형 먼 가장자리까지의 대략 거리(월드).</param>
        public void Tick(Camera camera, Vector3 focus, Vector3 faceUp, float reach, Color sky, BiomeKind biome, BiomeKind neighbor, float neighborWeight, Color sunColor, float wet)
        {
            if (_material == null || camera == null)
            {
                return;
            }

            float pixelsPerUnit = camera.orthographic
                ? Screen.height / (2f * Mathf.Max(0.01f, camera.orthographicSize))
                : Screen.height / 20f;
            if (_hasLast)
            {
                Vector3 delta = focus - _lastFocus;
                if (delta.magnitude < JumpDistance)
                {
                    float moved = Vector3.Dot(delta, camera.transform.right) * pixelsPerUnit;
                    _farScroll += moved * FarParallax;
                    _nearScroll += moved * NearParallax;
                    _cloudScroll += moved * CloudParallax;
                }
            }

            _lastFocus = focus;
            _hasLast = true;
            _cloudScroll += CloudDriftPixelsPerSecond * Time.unscaledDeltaTime;

            Vector4 target = Vector4.Lerp(RidgeFor(biome), RidgeFor(neighbor), neighborWeight);
            target.w = Mathf.Clamp01(target.w + (wet * 0.5f));
            float k = 1f - Mathf.Exp(-3f * Time.unscaledDeltaTime);
            _ridge = Vector4.Lerp(_ridge, target, k);

            GraytailBiomeLook look = GraytailBiomeLook.For(biome);
            GraytailBiomeLook other = GraytailBiomeLook.For(neighbor);
            Color stone = Color.Lerp(look.Stone[2], other.Stone[2], neighborWeight);
            Color leaf = Color.Lerp(look.Leaf[2], other.Leaf[2], neighborWeight);
            // 능선 본색: 돌과 잎을 섞은 어두운 색. 하늘 밝기에 비례해 밤에는 같이 어두워진다.
            float skyLuma = Mathf.Clamp(((sky.r * 0.3f) + (sky.g * 0.59f) + (sky.b * 0.11f)) / 0.6f, 0.12f, 1.2f);
            Color body = Color.Lerp(stone, leaf, 0.35f) * skyLuma;
            body.a = 1f;
            Color far = Color.Lerp(sky, body, 0.42f + (wet * -0.10f));
            Color near = Color.Lerp(sky, body, 0.78f);
            Color rim = Color.Lerp(near, sunColor, 0.45f);
            Color cloud = Color.Lerp(sky, Color.Lerp(Color.white, sunColor, 0.35f) * Mathf.Min(1f, skyLuma + 0.1f), 0.55f);
            far.a = near.a = rim.a = cloud.a = 1f;

            // 능선 기준선: 화면 위쪽 방향으로 지형 먼 가장자리를 투영한 높이. 카메라 샷이 달라도 능선이 지형 끝 바로 뒤에 선다.
            Vector3 ahead = Vector3.ProjectOnPlane(camera.transform.up, faceUp);
            if (ahead.sqrMagnitude < 0.0001f)
            {
                ahead = Vector3.ProjectOnPlane(camera.transform.forward, faceUp);
            }

            float horizon = Mathf.Clamp(camera.WorldToViewportPoint(focus + (ahead.normalized * reach)).y, 0.5f, 0.84f);
            _horizon = Mathf.Lerp(_horizon, horizon, 1f - Mathf.Exp(-8f * Time.unscaledDeltaTime));
            _material.SetVector(Scroll2Id, new Vector4(_horizon, 0f, 0f, 0f));
            _material.SetFloat(PixelSizeId, DotPixels);
            _material.SetColor(SkyId, sky);
            _material.SetColor(FarColorId, far);
            _material.SetColor(NearColorId, near);
            _material.SetColor(RimColorId, rim);
            _material.SetColor(CloudColorId, cloud);
            _material.SetVector(RidgeId, _ridge);
            // 침엽수 띠는 설원·빙원에서만 선다(군계 경계에서는 이웃 비중만큼 섞는다). PROVISIONAL(확정 아님).
            float treesTarget = Mathf.Lerp(TreesFor(biome), TreesFor(neighbor), neighborWeight);
            _trees = Mathf.Lerp(_trees, treesTarget, k);
            _material.SetFloat(TreesId, _trees);
            float mesaTarget = Mathf.Lerp(biome == BiomeKind.Desert ? 1f : 0f, neighbor == BiomeKind.Desert ? 1f : 0f, neighborWeight);
            _mesa = Mathf.Lerp(_mesa, mesaTarget, k);
            _material.SetFloat(MesaId, _mesa);
            float coneTarget = Mathf.Lerp(biome == BiomeKind.Volcano ? 1f : 0f, neighbor == BiomeKind.Volcano ? 1f : 0f, neighborWeight);
            _cones = Mathf.Lerp(_cones, coneTarget, k);
            _material.SetFloat(ConesId, _cones);
            float spireTarget = Mathf.Lerp(biome == BiomeKind.Crystal ? 1f : 0f, neighbor == BiomeKind.Crystal ? 1f : 0f, neighborWeight);
            _spires = Mathf.Lerp(_spires, spireTarget, k);
            _material.SetFloat(SpiresId, _spires);
            float capTarget = Mathf.Lerp(biome == BiomeKind.Mushroom ? 1f : 0f, neighbor == BiomeKind.Mushroom ? 1f : 0f, neighborWeight);
            _caps = Mathf.Lerp(_caps, capTarget, k);
            _material.SetFloat(CapsId, _caps);
            float meadowTarget = Mathf.Lerp(biome == BiomeKind.Grass ? 1f : 0f, neighbor == BiomeKind.Grass ? 1f : 0f, neighborWeight);
            _meadow = Mathf.Lerp(_meadow, meadowTarget, k);
            _material.SetFloat(MeadowId, _meadow);
            _material.SetVector(ScrollId, new Vector4(_farScroll, _nearScroll, _cloudScroll, (int)biome * 7.31f));
        }

        public void Dispose()
        {
            if (_mesh != null)
            {
                UnityEngine.Object.Destroy(_mesh);
            }

            if (_material != null)
            {
                UnityEngine.Object.Destroy(_material);
            }

            if (_quad != null)
            {
                UnityEngine.Object.Destroy(_quad);
            }
        }

        private static float TreesFor(BiomeKind biome)
        {
            return biome == BiomeKind.Snow || biome == BiomeKind.Ice ? 1f : 0f;
        }

        // (높이, 뾰족함, 빈도, 구름). PROVISIONAL(확정 아님).
        private static Vector4 RidgeFor(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Forest: return new Vector4(0.06f, 0.35f, 3.0f, 0.45f);
                case BiomeKind.Lake: return new Vector4(0.03f, 0.15f, 1.5f, 0.55f);
                case BiomeKind.Snow: return new Vector4(0.10f, 0.70f, 2.5f, 0.60f);
                case BiomeKind.Ice: return new Vector4(0.11f, 0.80f, 2.5f, 0.50f);
                case BiomeKind.Volcano: return new Vector4(0.13f, 0.90f, 2.0f, 0.65f);
                case BiomeKind.Desert: return new Vector4(0.035f, 0.10f, 1.2f, 0.15f);
                case BiomeKind.Crystal: return new Vector4(0.10f, 1.00f, 3.5f, 0.35f);
                case BiomeKind.Mushroom: return new Vector4(0.07f, 0.40f, 2.8f, 0.55f);
                default: return new Vector4(0.05f, 0.20f, 2.2f, 0.50f);
            }
        }
    }
}
