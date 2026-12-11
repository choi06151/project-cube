using System.Collections.Generic;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 픽셀 패스에서 플레이어 도트 캐릭터를 오버레이 카메라가 아니라 메인 패스(깊이 버퍼 포함)에 그리게 하고,
    /// 지형 셰이더가 플레이어 주변을 원형 Bayer 도트 망점으로 비우도록 전역 값을 넣는다.
    /// 후처리는 캐릭터 픽셀(알파 0 표식)을 건너뛰므로 원본 도트 선명도는 유지된다.
    /// PROVISIONAL(확정 아님): 아래 상수는 모두 시험값이다.
    /// </summary>
    public sealed class HeroDepthOcclusion
    {
        // 완전히 열리는 안쪽 반경(캐릭터 키 배수). PROVISIONAL(확정 아님).
        private const float InnerRadius = 1.15f;

        // 망점이 끝나 원래 지형과 이어지는 바깥 반경(캐릭터 키 배수). PROVISIONAL(확정 아님).
        private const float OuterRadius = 2.3f;

        // 플레이어보다 이만큼(캐릭터 키 배수) 이상 카메라에 가까워야 "가리는 앞 물체"로 본다. 바닥 오작동 방지 여유. PROVISIONAL(확정 아님).
        private const float DepthBias = 0.22f;

        // 발 높이에서 이 안쪽(캐릭터 키 배수)의 윗면은 바닥으로 보고 뚫지 않는다. PROVISIONAL(확정 아님).
        private const float FloorTolerance = 0.28f;

        // 망점 한 칸의 월드 크기: 지형 도트 격자(월드 1당 16칸)와 맞춘다. PROVISIONAL(확정 아님).
        private const float DotWorld = 1f / 16f;

        // 옆면(단 벽)이 발 높이에서 이만큼(캐릭터 키 배수) 위부터 뚫린다. 낮은 단 벽을 뚫으면 껍데기 뒤 빈 공간(배경색)이 보여서, 키 절반쯤 되는 낮은 단은 보호한다. PROVISIONAL(확정 아님).
        private const float WallTolerance = 0.6f;

        private static readonly int HeroId = Shader.PropertyToID("_GtOccHeroWS");
        private static readonly int UpId = Shader.PropertyToID("_GtOccUp");
        private static readonly int ParamsId = Shader.PropertyToID("_GtOccParams");
        private static readonly int DotId = Shader.PropertyToID("_GtOccDot");

        private readonly Transform _worldRoot;
        private readonly Material _heroMaterial;
        private readonly List<SpriteRenderer> _sprites = new();
        private readonly List<Material> _originalMaterials = new();
        private float _nextScan;

        /// <param name="worldRoot">플레이어 스프라이트를 찾을 월드 뷰 루트.</param>
        /// <param name="heroShader">플레이어 스프라이트 셰이더(알파 0 표식 + 깊이 기록).</param>
        public HeroDepthOcclusion(Transform worldRoot, Shader heroShader)
        {
            _worldRoot = worldRoot;
            _heroMaterial = heroShader != null
                ? new Material(heroShader) { name = "Graytail_HeroSprite", hideFlags = HideFlags.HideAndDontSave }
                : null;
        }

        /// <summary>플레이어 스프라이트에 메인 패스용 재질을 입히고 지형 컷아웃 전역 값을 갱신한다.</summary>
        /// <param name="camera">메인 카메라.</param>
        /// <param name="faceUp">서 있는 큐브 면의 위쪽(월드).</param>
        /// <param name="cutoutOn">지형 컷아웃을 켤지(시안 v3 일 때만).</param>
        public void Tick(Camera camera, Vector3 faceUp, bool cutoutOn)
        {
            if (Time.unscaledTime >= _nextScan)
            {
                _nextScan = Time.unscaledTime + 0.25f;
                ApplyMaterials();
            }

            SpriteRenderer hero = ActiveHero();
            if (!cutoutOn || hero == null || hero.sprite == null || camera == null)
            {
                Shader.SetGlobalVector(DotId, new Vector4(DotWorld, 0f, 0f, 0f));
                MeadowBillboardField.HeroChest = null;
                return;
            }

            Vector3 up = faceUp.sqrMagnitude > 0.01f ? faceUp.normalized : Vector3.up;
            Bounds local = hero.sprite.bounds;
            Transform t = hero.transform;
            float height = Mathf.Max(0.05f, local.size.y * Mathf.Abs(t.lossyScale.y));
            Vector3 chest = t.TransformPoint(local.center);
            MeadowBillboardField.HeroChest = chest;
            MeadowBillboardField.HeroHeight = height;
            Shader.SetGlobalVector(HeroId, new Vector4(chest.x, chest.y, chest.z, height * 0.5f));
            Shader.SetGlobalVector(UpId, new Vector4(up.x, up.y, up.z, Vector3.Dot(t.position, up)));
            Shader.SetGlobalVector(ParamsId, new Vector4(InnerRadius, OuterRadius, DepthBias * height, FloorTolerance * height));
            Shader.SetGlobalVector(DotId, new Vector4(DotWorld, 1f, WallTolerance * height, 0f));
        }

        /// <summary>원래 재질로 되돌리고 컷아웃을 끈다.</summary>
        public void Release()
        {
            for (int i = 0; i < _sprites.Count; i++)
            {
                if (_sprites[i] != null)
                {
                    _sprites[i].sharedMaterial = _originalMaterials[i];
                }
            }

            _sprites.Clear();
            _originalMaterials.Clear();
            MeadowBillboardField.HeroChest = null;
            Shader.SetGlobalVector(DotId, new Vector4(DotWorld, 0f, 0f, 0f));
        }

        /// <summary>재질 정리.</summary>
        public void Dispose()
        {
            Release();
            if (_heroMaterial != null)
            {
                Object.Destroy(_heroMaterial);
            }
        }

        private void ApplyMaterials()
        {
            if (_worldRoot == null || _heroMaterial == null)
            {
                return;
            }

            for (int i = _sprites.Count - 1; i >= 0; i--)
            {
                if (_sprites[i] == null)
                {
                    _sprites.RemoveAt(i);
                    _originalMaterials.RemoveAt(i);
                }
            }

            Apply(_worldRoot.Find("DetailPlayer/Sprite"));
            Apply(_worldRoot.Find("Explorer/Sprite"));
        }

        private void Apply(Transform target)
        {
            if (target == null || !target.TryGetComponent(out SpriteRenderer sprite) || sprite.sharedMaterial == _heroMaterial)
            {
                return;
            }

            _sprites.Add(sprite);
            _originalMaterials.Add(sprite.sharedMaterial);
            sprite.sharedMaterial = _heroMaterial;
        }

        private SpriteRenderer ActiveHero()
        {
            for (int i = 0; i < _sprites.Count; i++)
            {
                SpriteRenderer sprite = _sprites[i];
                if (sprite != null && sprite.enabled && sprite.gameObject.activeInHierarchy)
                {
                    return sprite;
                }
            }

            return null;
        }
    }
}
