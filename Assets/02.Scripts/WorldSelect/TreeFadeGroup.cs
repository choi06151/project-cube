using System.Collections.Generic;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 나무 한 그루(줄기·수관 심 메시 + 잎 빌보드)를 하나로 묶어, 카메라와 플레이어 사이를 가릴 때 통째로 같은 농도로 반투명하게 만든다.
    /// 겹친 부분이 진해지지 않도록 "깊이 선기록 → 가장 앞 면만 알파 블렌딩" 두 단계로 그린다:
    /// 원본 렌더러는 색 없이 깊이만 쓰고(깊이 선기록 재질), 같은 모양의 복제 렌더러가 알파 블렌딩으로 색을 입힌다.
    /// PROVISIONAL(확정 아님): 목표 농도·속도·가림 판정 여유는 시험값이다.
    /// </summary>
    public sealed class TreeFadeGroup
    {
        /// <summary>반투명일 때 나무의 불투명도. 30% 는 주인공이 탁하게 비쳐 낮췄다(2026-12-13). PROVISIONAL(확정 아님).</summary>
        public const float TargetAlpha = 0.18f;

        /// <summary>블록 나무(초원·숲 외 군계)가 반투명일 때의 불투명도. 색이 밝아 같은 농도면 주인공이 묻힌다. PROVISIONAL(확정 아님).</summary>
        public const float BlockTargetAlpha = 0.10f;

        /// <summary>
        /// 카메라 쪽(화면에서 플레이어보다 아래)에 선 나무의 불투명도. 가리는 나무보다 덜 비워 앞쪽 틀은 남기고 땅은 보이게 한다. PROVISIONAL(확정 아님).
        /// </summary>
        public const float ForegroundAlpha = 0.45f;

        /// <summary>불투명도가 바뀌는 속도(1/초). PROVISIONAL(확정 아님).</summary>
        public const float FadeRate = 3.5f;

        // 잎 스프라이트 한 변 대비 가림 구 반지름. PROVISIONAL(확정 아님).
        private const float LeafSphereShare = 0.5f;

        // 깊이 선기록 렌더러의 정렬 순서. 렌더러 정렬(sortingOrder)이 렌더 큐보다 먼저라, 플레이어(지면 높이로 정한 큰 값)보다 뒤에 그려지게 최댓값을 쓴다.
        private const int PrepassSortingOrder = short.MaxValue;

        private static readonly int FadeAlphaId = Shader.PropertyToID("_FadeAlpha");
        private static readonly int OccCutId = Shader.PropertyToID("_OccCut");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private readonly List<Sphere> _spheres = new();
        private readonly List<SpriteRenderer> _leaves = new();
        private readonly List<Color> _leafTints = new();
        private readonly List<SpriteRenderer> _leafClones = new();
        private readonly MaterialPropertyBlock _block = new();
        private MeshRenderer _mesh;
        private MeshRenderer _meshClone;
        private Material[] _meshOriginal;
        private Bounds _reach;
        private bool _fading;
        private float _alpha = 1f;
        private float _targetAlpha = TargetAlpha;

        /// <summary>현재 불투명도(1 = 불투명).</summary>
        public float Alpha => _alpha;

        /// <summary>나무가 땅에 선 자리(월드). 화면에서 카메라 쪽인지 볼 때 쓴다. 없으면 가림 구 전체의 중심을 쓴다.</summary>
        public Vector3? Anchor { get; set; }

        /// <summary>카메라 쪽 판정에 쓰는 자리: 밑동이 있으면 밑동, 없으면 가림 구 전체의 중심.</summary>
        public Vector3 GroundPoint => Anchor ?? _reach.center;

        /// <summary>그룹이 아직 살아 있는가(청크가 지워지면 false).</summary>
        public bool IsAlive => _mesh != null || (_leaves.Count > 0 && _leaves[0] != null);

        /// <summary>가림 판정용 구(월드). 줄기와 수관을 몇 개의 구로 덮는다.</summary>
        public void AddSphere(Vector3 center, float radius)
        {
            var bounds = new Bounds(center, Vector3.one * (radius * 2f));
            if (_spheres.Count == 0)
            {
                _reach = bounds;
            }
            else
            {
                _reach.Encapsulate(bounds);
            }

            _spheres.Add(new Sphere(center, radius));
        }

        /// <summary>줄기·수관 심 메시 렌더러를 묶는다. 청크 지형의 플레이어 컷아웃은 끄고 통째 반투명 경로만 쓴다.</summary>
        public void SetMesh(MeshRenderer mesh)
        {
            _mesh = mesh;
            _meshOriginal = mesh.sharedMaterials;
            if (!System.Array.Exists(_meshOriginal, TreeFadeMaterials.HasFadeAlpha))
            {
                _targetAlpha = BlockTargetAlpha;

                // 컷아웃이 없는 재질뿐이면 속성 블록을 걸지 않는다(걸면 SRP Batcher 에서 빠진다).
                return;
            }

            _block.Clear();
            _block.SetFloat(OccCutId, 0f);
            mesh.SetPropertyBlock(_block);
        }

        /// <summary>잎 빌보드 하나를 묶는다.</summary>
        public void AddLeaf(SpriteRenderer sprite, Color tint)
        {
            // 잎 한 장의 실제 크기대로 가림 판정 구를 더한다(수관이 어림 구보다 넓어서 가리는데도 반투명이 안 되는 일을 막는다).
            Vector3 scale = sprite.transform.lossyScale;
            Vector3 size = sprite.sprite.bounds.size;
            // 구는 지형과 같은 내부(큐브) 좌표로 둔다. 잎은 빌보드 루트(지형 루트와 같은 좌표) 바로 아래에 놓인다.
            AddSphere(sprite.transform.localPosition, Mathf.Max(size.x * scale.x, size.y * scale.y) * LeafSphereShare);
            _leaves.Add(sprite);
            _leafTints.Add(tint);
            _leafClones.Add(null);
        }

        /// <summary>플레이어 몸통에서 카메라로 향하는 선이 이 나무를 지나는가.</summary>
        /// <param name="heroChest">플레이어 몸통 중심(월드).</param>
        /// <param name="towardCamera">플레이어에서 카메라로 향하는 단위 방향.</param>
        /// <param name="pad">플레이어 몸 크기만큼 넉넉히 보는 여유(월드).</param>
        public bool Occludes(Vector3 heroChest, Vector3 towardCamera, float pad)
        {
            // 나무가 수백 그루라 대부분은 전체 크기만 보고 거른다.
            if (!Crosses(new Sphere(_reach.center, _reach.extents.magnitude), heroChest, towardCamera, pad))
            {
                return false;
            }

            foreach (Sphere sphere in _spheres)
            {
                if (Crosses(sphere, heroChest, towardCamera, pad))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Crosses(Sphere sphere, Vector3 heroChest, Vector3 towardCamera, float pad)
        {
            Vector3 toSphere = sphere.Center - heroChest;
            float along = Vector3.Dot(toSphere, towardCamera);
            if (along < -sphere.Radius * 0.25f)
            {
                return false;
            }

            Vector3 offset = toSphere - (towardCamera * Mathf.Max(0f, along));
            float reach = sphere.Radius + pad;
            return offset.sqrMagnitude < reach * reach;
        }

        /// <summary>목표를 향해 불투명도를 옮기고 렌더러 상태를 맞춘다.</summary>
        public void Tick(float deltaTime, bool occluding)
        {
            Tick(deltaTime, occluding, false);
        }

        /// <summary>목표를 향해 불투명도를 옮긴다. foreground 면 가리지 않아도 카메라 쪽 나무 농도(<see cref="ForegroundAlpha"/>)로 비운다.</summary>
        public void Tick(float deltaTime, bool occluding, bool foreground)
        {
            float target = occluding ? _targetAlpha : (foreground ? Mathf.Max(_targetAlpha, ForegroundAlpha) : 1f);
            _alpha = Mathf.MoveTowards(_alpha, target, FadeRate * deltaTime);
            if (_alpha >= 0.999f)
            {
                if (_fading)
                {
                    EndFade();
                }

                return;
            }

            if (!_fading)
            {
                BeginFade();
            }

            ApplyAlpha();
        }

        /// <summary>복제 렌더러·재질을 정리한다.</summary>
        public void Dispose()
        {
            if (_fading)
            {
                EndFade();
            }
        }

        private void BeginFade()
        {
            _fading = true;
            if (_mesh != null)
            {
                if (_meshClone == null)
                {
                    _meshClone = CloneMesh(_mesh);
                }

                _meshClone.sharedMaterials = TreeFadeMaterials.ForMeshes(_meshOriginal, TreeFadeMaterials.Mode.Color);
                _mesh.sharedMaterials = TreeFadeMaterials.ForMeshes(_meshOriginal, TreeFadeMaterials.Mode.Prepass);
                _meshOrder = _mesh.sortingOrder;
                _mesh.sortingOrder = PrepassSortingOrder;
                _meshClone.enabled = true;
            }

            for (int i = 0; i < _leaves.Count; i++)
            {
                SpriteRenderer leaf = _leaves[i];
                if (leaf == null)
                {
                    continue;
                }

                if (_leafClones[i] == null)
                {
                    _leafClones[i] = CloneLeaf(leaf);
                    _leafClones[i].color = _leafTints[i];
                }

                _leafClones[i].sharedMaterial = TreeFadeMaterials.For(leaf.sharedMaterial, TreeFadeMaterials.Mode.Color);
                _leafClones[i].enabled = true;
                _leafOriginals[leaf] = leaf.sharedMaterial;
                _leafOrders[leaf] = leaf.sortingOrder;
                leaf.sortingOrder = PrepassSortingOrder;
                leaf.sharedMaterial = TreeFadeMaterials.For(leaf.sharedMaterial, TreeFadeMaterials.Mode.Prepass);
            }
        }

        private readonly Dictionary<SpriteRenderer, Material> _leafOriginals = new();
        private readonly Dictionary<SpriteRenderer, int> _leafOrders = new();
        private int _meshOrder;

        private void EndFade()
        {
            _fading = false;
            if (_mesh != null)
            {
                _mesh.sharedMaterials = _meshOriginal;
                _mesh.sortingOrder = _meshOrder;
                if (_meshClone != null)
                {
                    _meshClone.enabled = false;
                }
            }

            for (int i = 0; i < _leaves.Count; i++)
            {
                SpriteRenderer leaf = _leaves[i];
                if (leaf != null && _leafOriginals.TryGetValue(leaf, out Material original))
                {
                    leaf.sharedMaterial = original;
                    leaf.sortingOrder = _leafOrders[leaf];
                }

                if (_leafClones[i] != null)
                {
                    _leafClones[i].enabled = false;
                }
            }

            _leafOriginals.Clear();
            _leafOrders.Clear();
        }

        private void ApplyAlpha()
        {
            if (_meshClone != null)
            {
                for (int i = 0; i < _meshOriginal.Length; i++)
                {
                    _block.Clear();
                    if (TreeFadeMaterials.HasFadeAlpha(_meshOriginal[i]))
                    {
                        _block.SetFloat(FadeAlphaId, _alpha);
                        _block.SetFloat(OccCutId, 0f);
                    }
                    else
                    {
                        Color color = _meshOriginal[i].GetColor(BaseColorId);
                        color.a = _alpha;
                        _block.SetColor(BaseColorId, color);
                    }

                    _meshClone.SetPropertyBlock(_block, i);
                }
            }

            for (int i = 0; i < _leafClones.Count; i++)
            {
                if (_leafClones[i] != null)
                {
                    // 스프라이트가 스스로 넣은 값(텍스처)을 지키려고 읽어 와서 농도만 더한다.
                    _leafClones[i].GetPropertyBlock(_block);
                    _block.SetFloat(FadeAlphaId, _alpha);
                    _leafClones[i].SetPropertyBlock(_block);
                }
            }
        }

        private static MeshRenderer CloneMesh(MeshRenderer source)
        {
            var go = new GameObject("TreeFade");
            go.transform.SetParent(source.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            MeshRenderer clone = go.AddComponent<MeshRenderer>();
            clone.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            clone.receiveShadows = true;
            return clone;
        }

        private static SpriteRenderer CloneLeaf(SpriteRenderer source)
        {
            // 이름을 "Bb" 로 둔다: 시안 v3 조명 보정(MeadowV3Rig.ScanSprites)이 "Bb" 는 건너뛰어, 이 스프라이트의 알파를 덮어쓰지 않는다.
            var go = new GameObject("Bb");
            go.transform.SetParent(source.transform, false);
            SpriteRenderer clone = go.AddComponent<SpriteRenderer>();
            clone.sprite = source.sprite;
            clone.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            clone.receiveShadows = false;
            return clone;
        }

        private readonly struct Sphere
        {
            public Sphere(Vector3 center, float radius)
            {
                Center = center;
                Radius = radius;
            }

            public Vector3 Center { get; }

            public float Radius { get; }
        }
    }
}
