using System;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 큐브 화면의 우주 배경: 화면 전체를 덮는 사각형 하나를 가장 먼저 그린다(별·성운은 셰이더가 만든다).
    /// 카메라나 큐브의 위치와 무관해 층을 돌리거나 확대해도 배경은 제자리이고, 충돌체가 없어 클릭·끌기를 막지 않는다.
    /// 확대 화면(하늘색 배경)에서는 호출한 쪽이 <see cref="SetActive"/> 로 끈다.
    /// </summary>
    public sealed class SpaceBackdropView : IDisposable
    {
        private readonly GameObject _quad;
        private readonly Mesh _mesh;
        private readonly Material _material;

        /// <param name="parent">배경 오브젝트를 붙일 부모.</param>
        public SpaceBackdropView(Transform parent)
        {
            Shader shader = Resources.Load<Shader>("Space/SpaceBackdrop");
            if (shader == null)
            {
                Debug.LogError("Space/SpaceBackdrop 셰이더를 찾지 못해 우주 배경을 그리지 않는다.");
                return;
            }

            _material = new Material(shader);
            _mesh = BuildQuad();
            _quad = new GameObject("SpaceBackdrop");
            _quad.transform.SetParent(parent, false);
            _quad.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var meshRenderer = _quad.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = _material;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
        }

        public void SetActive(bool active)
        {
            if (_quad != null)
            {
                _quad.SetActive(active);
            }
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

        // 정점이 곧 클립 좌표다. 컬링에서 빠지지 않도록 경계는 아주 크게 둔다.
        private static Mesh BuildQuad()
        {
            var mesh = new Mesh { name = "SpaceBackdrop" };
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
