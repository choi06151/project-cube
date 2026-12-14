using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 플레이어 둘레에 입자(빗줄기·떠다니는 먼지 등)를 그리는 메시 하나. 입자 위치·흐름은 셰이더가 시간으로 계산하므로
    /// 프레임마다 하는 일은 기준점과 면 방향을 넘기는 것뿐이다(할당 없음).
    /// </summary>
    public sealed class AmbientParticleField : IDisposable
    {
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int ColorBId = Shader.PropertyToID("_ColorB");
        private static readonly int AreaId = Shader.PropertyToID("_Area");
        private static readonly int VelocityId = Shader.PropertyToID("_Velocity");
        private static readonly int LengthId = Shader.PropertyToID("_Length");
        private static readonly int WidthId = Shader.PropertyToID("_Width");
        private static readonly int WobbleId = Shader.PropertyToID("_Wobble");
        private static readonly int TwinkleId = Shader.PropertyToID("_Twinkle");
        private static readonly int DensityId = Shader.PropertyToID("_Density");
        private static readonly int AnchorId = Shader.PropertyToID("_Anchor");
        private static readonly int SrcBlendId = Shader.PropertyToID("_SrcBlend");
        private static readonly int DstBlendId = Shader.PropertyToID("_DstBlend");

        private readonly GameObject _object;
        private readonly Mesh _mesh;
        private readonly Material _material;
        private readonly MeshRenderer _renderer;
        // 모양이 바뀔 때(군계 경계) 입자를 서서히 줄였다가 새 모양으로 서서히 늘린다. PROVISIONAL(확정 아님).
        private const float LookFadeSeconds = 1.2f;
        private AmbientParticleLook _look;
        private AmbientParticleLook _pendingLook;
        private float _fade = 1f;

        /// <param name="parent">붙일 부모(월드 뷰).</param>
        /// <param name="name">오브젝트 이름.</param>
        /// <param name="count">입자 수(밀도는 모양 값으로 줄인다).</param>
        /// <param name="seed">입자 배치 난수 시드.</param>
        public AmbientParticleField(Transform parent, string name, int count, int seed)
        {
            Shader shader = Resources.Load<Shader>("Graytail/AmbientParticles");
            _object = new GameObject(name);
            _object.transform.SetParent(parent, false);
            _mesh = BuildMesh(count, seed);
            _object.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _renderer = _object.AddComponent<MeshRenderer>();
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            if (shader != null && shader.isSupported)
            {
                _material = new Material(shader) { name = name };
                _renderer.sharedMaterial = _material;
            }

            _object.SetActive(false);
        }

        /// <summary>입자 모양을 바꾼다(같은 모양이면 아무 일도 하지 않는다).</summary>
        public void SetLook(AmbientParticleLook look)
        {
            if (_material == null)
            {
                return;
            }

            if (_look != null && !ReferenceEquals(look, _look) && _object.activeSelf)
            {
                // 이미 보이는 중이면 옛 모양을 서서히 지우고 나서 바꾼다(Tick 이 이어서 처리).
                _pendingLook = look;
                return;
            }

            _pendingLook = null;
            ApplyLook(look);
        }

        private void ApplyLook(AmbientParticleLook look)
        {
            if (ReferenceEquals(look, _look))
            {
                return;
            }

            _look = look;
            _material.SetColor(ColorId, look.ColorA);
            _material.SetColor(ColorBId, look.ColorB);
            _material.SetVector(AreaId, new Vector4(look.HalfWidth, look.Height, look.Lift, 0f));
            _material.SetVector(VelocityId, look.Velocity);
            _material.SetFloat(LengthId, look.Length);
            _material.SetFloat(WidthId, look.Width);
            _material.SetVector(WobbleId, new Vector4(look.Wobble, look.WobbleSpeed, 0f, 0f));
            _material.SetFloat(TwinkleId, look.Twinkle);
            _material.SetFloat(DensityId, look.Density * _fade);
            _material.SetFloat(SrcBlendId, (float)BlendMode.SrcAlpha);
            _material.SetFloat(DstBlendId, look.Additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
        }

        /// <summary>기준점(플레이어 발)과 서 있는 면 방향을 넘기고 보이기를 정한다.</summary>
        public void Tick(Vector3 focus, Quaternion faceBasis, bool visible)
        {
            bool show = visible && _material != null && _look != null;
            if (_object.activeSelf != show)
            {
                _object.SetActive(show);
            }

            if (!show)
            {
                return;
            }

            if (_pendingLook != null)
            {
                _fade = Mathf.MoveTowards(_fade, 0f, Time.unscaledDeltaTime / LookFadeSeconds);
                if (_fade <= 0f)
                {
                    AmbientParticleLook next = _pendingLook;
                    _pendingLook = null;
                    ApplyLook(next);
                }
            }
            else if (_fade < 1f)
            {
                _fade = Mathf.MoveTowards(_fade, 1f, Time.unscaledDeltaTime / LookFadeSeconds);
            }

            if (_look != null)
            {
                _material.SetFloat(DensityId, _look.Density * _fade);
            }

            // 오브젝트는 월드 원점에 두고 면 방향으로만 돌린다. 입자는 면 좌표계의 월드 위치에 붙어 흐르고 상자만 기준점을 따라간다.
            _object.transform.SetPositionAndRotation(Vector3.zero, faceBasis);
            Vector3 anchor = Quaternion.Inverse(faceBasis) * focus;
            _material.SetVector(AnchorId, anchor);
        }

        /// <summary>숨긴다.</summary>
        public void Hide()
        {
            if (_object != null && _object.activeSelf)
            {
                _object.SetActive(false);
            }
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_mesh);
            if (_material != null)
            {
                UnityEngine.Object.Destroy(_material);
            }

            if (_object != null)
            {
                UnityEngine.Object.Destroy(_object);
            }
        }

        private static Mesh BuildMesh(int count, int seed)
        {
            var random = new System.Random(seed);
            var vertices = new List<Vector3>(count * 4);
            var corners = new List<Vector2>(count * 4);
            var seeds = new List<Vector4>(count * 4);
            var indices = new int[count * 6];
            Vector2[] quad = { new(-0.5f, 0f), new(0.5f, 0f), new(0.5f, 1f), new(-0.5f, 1f) };
            for (int i = 0; i < count; i++)
            {
                var s = new Vector4((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
                for (int k = 0; k < 4; k++)
                {
                    vertices.Add(Vector3.zero);
                    corners.Add(quad[k]);
                    seeds.Add(s);
                }

                int v = i * 4;
                int t = i * 6;
                indices[t] = v;
                indices[t + 1] = v + 1;
                indices[t + 2] = v + 2;
                indices[t + 3] = v;
                indices[t + 4] = v + 2;
                indices[t + 5] = v + 3;
            }

            var mesh = new Mesh { name = "AmbientParticles" };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, corners);
            mesh.SetUVs(1, seeds);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0);
            // 정점은 셰이더가 옮기므로 경계를 크게 잡아 잘려 나가지 않게 한다.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);
            return mesh;
        }
    }
}
