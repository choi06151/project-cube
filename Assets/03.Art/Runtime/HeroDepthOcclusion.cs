using System.Collections.Generic;
using CUBE.WorldSelect;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.Art
{
    /// <summary>
    /// 픽셀 패스에서 플레이어 도트 캐릭터를 오버레이 카메라가 아니라 메인 패스(깊이 버퍼 포함)에 그리게 하고,
    /// 동굴 안에서는 지형 셰이더가 플레이어 + 마우스 조준 방향 주변을 넓은 캡슐형 Bayer 도트 망점으로 비우도록 전역 값을 넣고,
    /// 지상에서는 가려진 캐릭터 부분을 반투명하게 덧그린다(<c>_GtHeroXRay</c>).
    /// 후처리는 캐릭터 픽셀(알파 0 표식)을 건너뛰므로 원본 도트 선명도는 유지된다.
    /// PROVISIONAL(확정 아님): 아래 상수는 모두 시험값이다.
    /// </summary>
    public sealed class HeroDepthOcclusion
    {
        // 벽·기둥 가림에서 완전히 열리는 타원의 가로 반폭(캐릭터 키 배수). 옆벽에 불필요한 망점 구멍이 나지 않도록 몸 둘레만 깔끔하게 연다. PROVISIONAL(확정 아님).
        private const float InnerRadius = 0.78f;

        // 벽·기둥 망점이 끝나는 바깥 경계(열린 타원 = 1 대비 배율). 좁을수록 망점 띠가 깨끗하다. PROVISIONAL(확정 아님).
        private const float OuterRadius = 1.14f;

        // 반투명 지붕(GraytailRoofGhost)에서 완전히 열리는 넓은 시야 캡슐 반폭(캐릭터 키 배수)과 바깥 반투명 전환 배율.
        // 화면 중앙의 이어진 통로·전투 공간은 맑게 비우고 화면 바깥 둘레에만 반투명 산 지붕 윤곽이 걸리게 한다. PROVISIONAL(확정 아님).
        private const float CaveRoofInnerRadius = 5.10f;
        private const float CaveRoofOuterScale = 1.65f;

        // 동굴에서 마우스 커서 쪽으로 반투명 지붕 시야 캡슐을 늘리는 최대 거리(캐릭터 키 배수)와 따라가는 속도. PROVISIONAL(확정 아님).

        // 플레이어보다 이만큼(캐릭터 키 배수) 이상 카메라에 가까워야 "가리는 앞 물체"로 본다. 바닥 오작동 방지 여유. PROVISIONAL(확정 아님).
        private const float DepthBias = 0.25f;

        // 발 높이에서 이 안쪽(캐릭터 키 배수)의 윗면은 바닥으로 보고 뚫지 않는다. PROVISIONAL(확정 아님).
        private const float FloorTolerance = 0.32f;

        // 망점 한 칸의 월드 크기: 지형 도트 격자(월드 1당 16칸)와 맞춘다. PROVISIONAL(확정 아님).
        private const float DotWorld = 1f / 16f;

        // 옆면(단 벽)이 발 높이에서 이만큼(캐릭터 키 배수) 위부터 뚫린다. 낮은 단·계단 벽을 뚫어 검은 속이 비치는 것을 막는다. PROVISIONAL(확정 아님).
        private const float WallTolerance = 0.92f;

        // 지상에서 앞 물체에 가려진 캐릭터 부분을 비추는 농도(0 = 끔). 앞 물체가 이만큼 투명해 보인다. PROVISIONAL(확정 아님).
        private const float XRayAlpha = 0.6f;

        // 열린 원 바깥 반투명 띠: 앞 지형 픽셀을 이 비율만 남기고(망점) 바깥 경계는 열린 타원 대비 이 배율이다. 지형은 메시를 걷지 않고 셰이더로만 비운다(디렉터 2026-12-16). PROVISIONAL(확정 아님).
        private const float GhostKeep = 0.55f;
        private const float GhostOuterRadius = 1.9f;

        // 입구 구덩이 안(하늘 열림)은 띠를 조금 넓힌다. 입구 가짜 벽은 복셀 읽기(MouthVoxelRadius)로 고쳤으므로 4.5 에서 줄였다. 넓은 망점은 길·바닥 경계를 가려 읽기 어려워 동굴 안 띠도 좁혔다(2026-12-16). PROVISIONAL(확정 아님).
        private const float PitGhostKeep = 0.45f;
        private const float PitGhostOuterRadius = 3.2f;

        // 플레이어 주변 원형 망점("창문 디더링")과 반투명 띠를 켤지. 디렉터 요청으로 끔(2026-12-16). 다시 켜려면 true.
        private const bool DitherCutoutEnabled = false;

        private static readonly int GhostId = Shader.PropertyToID("_GtOccGhost");
        private static readonly int XRayId = Shader.PropertyToID("_GtHeroXRay");
        private static readonly int HeroId = Shader.PropertyToID("_GtOccHeroWS");
        private static readonly int UpId = Shader.PropertyToID("_GtOccUp");
        private static readonly int ParamsId = Shader.PropertyToID("_GtOccParams");
        private static readonly int DotId = Shader.PropertyToID("_GtOccDot");

        private readonly Transform _worldRoot;
        private readonly Material _heroMaterial;
        private readonly List<SpriteRenderer> _sprites = new();
        private readonly List<Material> _originalMaterials = new();
        private readonly Material _xrayMaterial;
        private SpriteRenderer _xray;
        private readonly Material _shadowMaterial;
        private SpriteRenderer _shadow;
        private MeshRenderer _contact;

        // Cast = 햇빛 반대쪽으로 눕는 실루엣(본 그림자), Contact = 발바닥에만 까는 작은 접지 그림자.
        // 접지 그림자를 크게·진하게 하면 그림자가 두 개로 보인다(디렉터 2026-12-21).
        private static readonly bool CastShadowEnabled = true;
        private static readonly bool ContactShadowEnabled = true;

        // PROVISIONAL(확정 아님): 발밑 접지 그림자의 지름(월드). 높이 뜨면 이 비율까지 줄다가 사라진다.
        private const float ContactSize = 0.95f;
        private const float ContactMinScale = 0.5f;

        // PROVISIONAL(확정 아님): 이 높이(m)만큼 뜨면 그림자가 사라진다.
        private const float ShadowFadeHeight = 6f;
        private const float SpritePullHeight = 0.25f;
        private static readonly int ShadowPivotId = Shader.PropertyToID("_ShadowPivot");
        private static readonly int ShadowGroundId = Shader.PropertyToID("_ShadowGround");
        private static readonly int ShadowUpId = Shader.PropertyToID("_ShadowUp");
        private float _nextScan;
        private BillboardFocus _focus;

        /// <param name="worldRoot">플레이어 스프라이트를 찾을 월드 뷰 루트.</param>
        /// <param name="heroShader">플레이어 스프라이트 셰이더(알파 0 표식 + 깊이 기록).</param>
        public HeroDepthOcclusion(Transform worldRoot, Shader heroShader)
        {
            _worldRoot = worldRoot;
            _heroMaterial = heroShader != null
                ? new Material(heroShader) { name = "Graytail_HeroSprite", hideFlags = HideFlags.HideAndDontSave }
                : null;
            Shader shadowShader = Resources.Load<Shader>("Graytail/GraytailHeroShadow");
            _shadowMaterial = shadowShader != null
                ? new Material(shadowShader) { name = "Graytail_HeroShadow", hideFlags = HideFlags.HideAndDontSave }
                : null;
            Shader xrayShader = Resources.Load<Shader>("Graytail/GraytailHeroXRay");
            _xrayMaterial = xrayShader != null
                ? new Material(xrayShader) { name = "Graytail_HeroXRay", hideFlags = HideFlags.HideAndDontSave }
                : null;
        }

        /// <summary>플레이어 스프라이트에 메인 패스용 재질을 입히고 지형 컷아웃 전역 값을 갱신한다.</summary>
        /// <param name="camera">메인 카메라.</param>
        /// <param name="faceUp">서 있는 큐브 면의 위쪽(월드).</param>
        /// <param name="cutoutOn">가림 처리를 켤지(시안 v3 일 때만).</param>
        /// <param name="inCave">
        /// 동굴 안이면 지형을 원형 망점으로 비우고, 지상이면 지형은 그대로 두고 가려진 캐릭터를 반투명하게 비춘다
        /// (디렉터 결정 2026-12-13: 원형은 동굴 안에서만, 지상은 반투명).
        /// </param>
        /// <param name="focus">플레이어 몸통 위치를 알려 줄 빌보드 상태(탐험 화면의 <see cref="SlotExplorer.BillboardFocus"/>).</param>
        public void Tick(Camera camera, Vector3 faceUp, bool cutoutOn, bool inCave, BillboardFocus focus, bool inPit = false, Vector3? ground = null)
        {
            if (_focus != focus && _focus != null)
            {
                _focus.HeroChest = null;
            }

            _focus = focus;
            if (Time.unscaledTime >= _nextScan)
            {
                _nextScan = Time.unscaledTime + 0.25f;
                ApplyMaterials();
            }

            SpriteRenderer hero = ActiveHero();
            SyncShadow(hero, faceUp, ground);
            if (!cutoutOn || hero == null || hero.sprite == null || camera == null)
            {
                Shader.SetGlobalVector(DotId, new Vector4(DotWorld, 0f, 0f, 0f));
                Shader.SetGlobalVector(GhostId, Vector4.zero);
                Shader.SetGlobalFloat(XRayId, 0f);
                SyncXRay(hero, false);
                if (_focus != null)
                {
                    _focus.HeroChest = null;
                }

                return;
            }

            Shader.SetGlobalFloat(XRayId, inCave ? 0f : XRayAlpha);
            SyncXRay(hero, !inCave);

            Vector3 up = faceUp.sqrMagnitude > 0.01f ? faceUp.normalized : Vector3.up;
            Bounds local = hero.sprite.bounds;
            Transform t = hero.transform;
            float height = Mathf.Max(0.05f, local.size.y * Mathf.Abs(t.lossyScale.y));
            Vector3 chest = t.TransformPoint(local.center);
            if (_focus != null)
            {
                _focus.HeroChest = chest;
                _focus.HeroHeight = height;
            }

            Shader.SetGlobalVector(HeroId, new Vector4(chest.x, chest.y, chest.z, height * 0.5f));
            Shader.SetGlobalVector(UpId, new Vector4(up.x, up.y, up.z, Vector3.Dot(t.position, up)));
            Shader.SetGlobalVector(ParamsId, new Vector4(InnerRadius, OuterRadius, DepthBias * height, FloorTolerance * height));
            Shader.SetGlobalVector(DotId, new Vector4(DotWorld, inCave ? 1f : 0f, WallTolerance * height, DitherCutoutEnabled ? 1f : 0f));
            Shader.SetGlobalVector(GhostId, inPit
                ? new Vector4(PitGhostKeep, PitGhostOuterRadius, 0f, 0f)
                : new Vector4(GhostKeep, GhostOuterRadius, 0f, 0f));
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
            if (_focus != null)
            {
                _focus.HeroChest = null;
                _focus = null;
            }

            Shader.SetGlobalVector(DotId, new Vector4(DotWorld, 0f, 0f, 0f));
            Shader.SetGlobalVector(GhostId, Vector4.zero);
            Shader.SetGlobalFloat(XRayId, 0f);
            SyncXRay(null, false);
            SyncShadow(null, Vector3.up, null);
        }

        /// <summary>재질 정리.</summary>
        public void Dispose()
        {
            Release();
            if (_heroMaterial != null)
            {
                Object.Destroy(_heroMaterial);
            }

            if (_xrayMaterial != null)
            {
                Object.Destroy(_xrayMaterial);
            }

            if (_shadowMaterial != null)
            {
                Object.Destroy(_shadowMaterial);
            }
        }

        // 햇빛 반대쪽 바닥에 눕는 그림자. 높이 뜰수록 조금 작고 옅어진다.
        private void SyncShadow(SpriteRenderer hero, Vector3 faceUp, Vector3? ground)
        {
            SyncContact(hero, faceUp, ground);
            if (_shadow != null && (hero == null || _shadow.transform.parent != hero.transform))
            {
                Object.Destroy(_shadow.gameObject);
                _shadow = null;
            }

            if (!CastShadowEnabled || hero == null || hero.sprite == null || _shadowMaterial == null)
            {
                return;
            }

            if (_shadow == null)
            {
                // 이름 "Bb": 시안 v3 조명 보정이 색을 덮어쓰지 않는다.
                var go = new GameObject("Bb");
                go.transform.SetParent(hero.transform, false);
                _shadow = go.AddComponent<SpriteRenderer>();
                _shadow.sharedMaterial = _shadowMaterial;
                _shadow.sortingOrder = 1; // 정렬 0 인 지형보다 뒤에 그려야 바닥에 곱해진다.
                _shadow.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _shadow.receiveShadows = false;
            }

            Vector3 up = faceUp.sqrMagnitude > 0.01f ? faceUp.normalized : Vector3.up;
            Transform t = hero.transform;
            // 지면을 받지 못한 평평한 방에서는 뿌리가 발밑에 있다.
            Vector3 floor = ground ?? (t.parent != null ? t.parent.position : t.position);
            // 스프라이트는 카메라 쪽으로 살짝 당겨 놓아 서 있어도 조금 떠 있는 것으로 읽힌다. 그만큼은 뜬 높이에서 뺀다.
            float lift = Mathf.Max(0f, Vector3.Dot(t.position - floor, up) - SpritePullHeight);
            Vector3 feet = floor;
            float height = Mathf.Max(0.05f, hero.sprite.bounds.max.y * Mathf.Abs(t.lossyScale.y));
            _shadowMaterial.SetVector(ShadowPivotId, t.position);
            _shadowMaterial.SetVector(ShadowGroundId, new Vector4(feet.x, feet.y, feet.z, height));
            _shadowMaterial.SetVector(ShadowUpId, new Vector4(up.x, up.y, up.z, Mathf.Clamp01(1f - (lift / ShadowFadeHeight))));

            _shadow.enabled = hero.enabled;
            _shadow.sprite = hero.sprite;
            _shadow.flipX = hero.flipX;
            _shadow.sortingLayerID = hero.sortingLayerID;
        }

        // 발바닥 바로 밑의 둥근 그림자. 햇빛 그림자는 옆으로 누워서 이것이 없으면 캐릭터가 떠 보인다.
        // 플레이어 뿌리는 원점에 머물고 그림만 움직이므로 뿌리의 자식으로 두지 않고 직접 옮긴다.
        private void SyncContact(SpriteRenderer hero, Vector3 faceUp, Vector3? ground)
        {
            if (!ContactShadowEnabled || hero == null || hero.sprite == null)
            {
                if (_contact != null)
                {
                    Object.Destroy(_contact.gameObject);
                    _contact = null;
                }

                return;
            }

            if (_contact == null)
            {
                _contact = ContactShadow.CreateFree("Bb");
                if (_contact == null)
                {
                    return;
                }

                _contact.transform.SetParent(_worldRoot, false);
                _contact.sortingOrder = 1;
            }

            Vector3 up = faceUp.sqrMagnitude > 0.01f ? faceUp.normalized : Vector3.up;
            Transform t = hero.transform;
            Vector3 floor = ground ?? (t.parent != null ? t.parent.position : t.position);
            float near = Mathf.Clamp01(1f - (Mathf.Max(0f, Vector3.Dot(t.position - floor, up) - SpritePullHeight) / ShadowFadeHeight));
            float size = ContactSize * Mathf.Lerp(ContactMinScale, 1f, near);
            _contact.transform.SetPositionAndRotation(floor + (up * 0.03f), Quaternion.FromToRotation(Vector3.up, up));
            _contact.transform.localScale = new Vector3(size, 1f, size);
            _contact.enabled = hero.enabled && near > 0f;
        }

        // 가려진 부분 비추기용 복제 스프라이트를 플레이어에 붙여 같은 그림·뒤집기·색으로 맞춘다.
        // 플레이어의 정렬 순서는 지면 높이로 정해져 음수일 수도 있다(지형보다 먼저 그려지면 가림을 알 수 없다). 복제본은 최댓값으로 둬 모든 불투명 물체 다음에 그린다.
        private void SyncXRay(SpriteRenderer hero, bool on)
        {
            if (_xray != null && (hero == null || _xray.transform.parent != hero.transform))
            {
                Object.Destroy(_xray.gameObject);
                _xray = null;
            }

            if (!on || hero == null || _xrayMaterial == null)
            {
                if (_xray != null)
                {
                    _xray.enabled = false;
                }

                return;
            }

            if (_xray == null)
            {
                // 이름 "Bb": 시안 v3 조명 보정(MeadowV3Rig.ScanSprites)이 건너뛰어 색을 덮어쓰지 않는다(색은 여기서 플레이어와 맞춘다).
                var go = new GameObject("Bb");
                go.transform.SetParent(hero.transform, false);
                _xray = go.AddComponent<SpriteRenderer>();
                _xray.sharedMaterial = _xrayMaterial;
                _xray.sortingOrder = short.MaxValue;
                _xray.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _xray.receiveShadows = false;
            }

            _xray.enabled = hero.enabled;
            _xray.sprite = hero.sprite;
            _xray.flipX = hero.flipX;
            _xray.flipY = hero.flipY;
            _xray.color = hero.color;
            _xray.sortingLayerID = hero.sortingLayerID;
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
