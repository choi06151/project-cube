using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Loot;
using CUBE.Shared;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 바닥에 놓인 주무기. 줍기 판정은 <see cref="CombatArena"/> 또는 통합 진행자가 한다.
    /// 그림은 화면을 보고 서고 발밑에 그림자를 둔다(땅에 눕히면 납작하게 눌려 무슨 무기인지 읽히지 않는다).
    /// 큐브 옆면에서는 땅의 바깥 방향이 세계 위쪽이 아니므로, 놓는 쪽이 이 오브젝트의 위쪽을 땅 법선에 맞춘다.
    /// 등급이 있는 무기는 놓이는 순간부터 등급선을 입힌 그림(<see cref="GradeOutlineSprites"/>)으로 보인다.
    /// </summary>
    public sealed class WeaponPickup : MonoBehaviour
    {
        // PROVISIONAL(확정 아님)
        private const float HoverHeight = 0.12f;
        private const float BobSpeed = 2.2f;
        private const float FloatHeight = 0.38f;
        private const float FloatBobHeight = 0.09f;
        private const float ShadowLift = 0.015f;
        private const float PartShadowLift = 0.07f; // 경사진 복셀 윗면에 그림자가 묻히지 않게 조금 더 띄운다.
        private const float ShadowAlpha = 0.28f;
        private const float ShadowWidthShare = 0.7f;
        // 코어 파츠: 무기보다 높이, 느리고 크게 떠서 의젓해 보이게 한다. 높이 뜰수록 바닥 빛은 작고 옅어진다.
        private const float PartFloatHeight = 0.48f;
        private const float PartBobHeight = 0.05f;
        private const float PartBobSpeed = 1.3f;
        private const float PartShadowAlpha = 0.34f;
        private const float PartShadowWidthShare = 0.5f;
        private const float PartContactSize = 0.75f;
        private const float PartGlintPeriod = 3.4f;
        private const float PartGlintStep = 0.1f;

        // 플레이어(DetailPlayer)와 같은 값이어야 몸과 겹칠 때 깊이로 앞뒤가 맞는다.
        private const float DepthLift = 0.4f;

        // 파츠 판은 맵 셰이더(깊이 기록)로 그려서 아래쪽이 앞 복셀에 파묻혀 보이기 쉽다. 카메라 쪽으로 더 당겨 띄운다.
        private const float PartDepthLift = 0.2f;
        private const float PartDepthPull = 4f;
        private static readonly int DepthPullId = Shader.PropertyToID("_DepthPull");

        [SerializeField] private Sprite _sprite;

        private static readonly Color HighlightColor = new(1f, 0.93f, 0.45f, 1f); // PROVISIONAL(확정 아님)

        // PROVISIONAL(확정 아님): 땅에 박히는 도트 수, 새 그림의 여백, 접지 그림자 지름(월드).
        private const int PlantedDots = 9;
        private const int Padding = 8;
        private const float ContactSize = 0.5f;

        private static readonly Dictionary<int, Sprite> PlantedCache = new();
        private static readonly int HeroFlashId = Shader.PropertyToID("_CubeHeroFlash");
        private static readonly int ShadowPivotId = Shader.PropertyToID("_ShadowPivot");
        private static readonly int ShadowGroundId = Shader.PropertyToID("_ShadowGround");
        private static readonly int ShadowUpId = Shader.PropertyToID("_ShadowUp");

        private bool _planted;
        private Sprite[] _hologram;
        private Color _hologramGlow;
        private bool _floating;
        private Material _heroMaterial;
        private float _partExtraLift;
        private Material _castMaterial;
        private SpriteRenderer _cast;
        private MeshRenderer _contact;

        private SpriteRenderer _renderer;
        private SpriteRenderer _shadow;
        private Camera _camera;
        private SpriteFootprint _footprint;
        private GameObject _cubeFallback;
        private Material _cubeMaterial;
        private ItemGrade? _previewGrade;

        /// <summary>이 바닥 픽업이 대표하는 주무기(기본값 나뭇가지).</summary>
        public Weapon Weapon { get; private set; } = Weapon.Branch;

        /// <summary>런타임 통합 장면에서 나뭇가지 그림을 연결한다.</summary>
        public void Configure(Sprite sprite)
        {
            _sprite = sprite;
            Weapon = Weapon.Branch;
            _previewGrade = null;
            _floating = false;
        }

        /// <summary>임의의 주무기 도감 항목으로 픽업을 구성한다. Resources/Weapons/&lt;id&gt;가 없으면 큐브 폴백을 쓴다.</summary>
        public void Configure(Weapon weapon, Sprite branchFallback = null)
        {
            Weapon = weapon ?? Weapon.Branch;
            _previewGrade = null;
            _floating = false;
            Texture2D realTex = Resources.Load<Texture2D>($"Weapons/{Weapon.Id}");
            if (realTex != null)
            {
                _sprite = WeaponVisualCatalog.IconOf(Weapon, branchFallback);
            }
            else if (Weapon.Id == "W002" && branchFallback != null)
            {
                _sprite = branchFallback;
            }
            else
            {
                _sprite = null;
            }
        }

        /// <summary>무기가 아닌 물건(코어 파츠)을 주어진 그림으로 띄워 놓는다.</summary>
        public void ConfigureSprite(Sprite sprite)
        {
            Weapon = Weapon.BareHands;
            _previewGrade = null;
            _planted = false;
            _floating = true;
            _sprite = sprite;
        }

        /// <summary>
        /// 코어 파츠를 문양판으로 높이 띄운다(디렉터 요청 2026-12-21). 프레임 0은 기본이고 나머지는 주기적으로
        /// 지나가는 빛줄기이며, 발밑에는 검은 그림자 대신 <paramref name="glow"/> 색의 은은한 빛이 맺힌다.
        /// </summary>
        public void ConfigureFloatingPart(Sprite[] frames, Color glow, float extraLift = 0f)
        {
            _partExtraLift = extraLift;
            Weapon = Weapon.BareHands;
            _previewGrade = null;
            _planted = false;
            _floating = true;
            _hologram = frames;
            _hologramGlow = glow;
            _sprite = frames != null && frames.Length > 0 ? frames[0] : null;
        }

        /// <summary>
        /// 무기 목록에 없는 무기(여행자의 직검)를 땅에 꽂힌 모습으로 구성한다. 등급선과 뜬 높이가 있으면 3D 바닥에
        /// 스티커처럼 보여서(디렉터 2026-12-21) 둘 다 빼고, 주인공과 같은 햇빛 셰이더·그림자를 쓴다.
        /// </summary>
        public void ConfigureIcon(Sprite icon)
        {
            Weapon = Weapon.BareHands;
            _previewGrade = null;
            _sprite = icon == null ? null : Planted(icon);
            _planted = _sprite != null;
        }

        // 검 끝 도트를 잘라 땅에 박힌 것처럼 만든다. 셰이더가 실루엣에서 굴곡을 만들므로 다른 조각이 섞이지 않게 여백을 둔 새 그림을 쓴다.
        private static Sprite Planted(Sprite icon)
        {
            if (PlantedCache.TryGetValue(icon.GetInstanceID(), out Sprite cached) && cached != null)
            {
                return cached;
            }

            Color[] pixels = PixelDisintegration.ReadSprite(icon, out int width, out int height);
            int tip = 0;
            while (tip < height && !RowHasDot(pixels, width, tip))
            {
                tip++;
            }

            int from = Mathf.Min(height - 1, tip + PlantedDots);
            int paddedWidth = width + (Padding * 2);
            int paddedHeight = height - from + Padding;
            var output = new Color[paddedWidth * paddedHeight];
            float sum = 0f;
            int count = 0;
            for (int y = from; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color pixel = pixels[(y * width) + x];
                    output[((y - from) * paddedWidth) + x + Padding] = pixel;
                    if (y == from && pixel.a >= 0.5f)
                    {
                        sum += x + Padding + 0.5f;
                        count++;
                    }
                }
            }

            var texture = new Texture2D(paddedWidth, paddedHeight, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontUnloadUnusedAsset,
            };
            texture.SetPixels(output);
            texture.Apply();
            // 피벗은 땅에 박힌 줄의 가운데다.
            float pivotX = count > 0 ? sum / count / paddedWidth : 0.5f;
            var sprite = Sprite.Create(
                texture, new Rect(0f, 0f, paddedWidth, paddedHeight), new Vector2(pivotX, 0f), icon.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            PlantedCache[icon.GetInstanceID()] = sprite;
            return sprite;
        }

        private static bool RowHasDot(Color[] pixels, int width, int y)
        {
            for (int x = 0; x < width; x++)
            {
                if (pixels[(y * width) + x].a >= 0.5f)
                {
                    return true;
                }
            }

            return false;
        }

        private void DressPlanted()
        {
            if (_heroMaterial == null)
            {
                Shader hero = Resources.Load<Shader>("Graytail/GraytailHeroSprite");
                Shader cast = Resources.Load<Shader>("Graytail/GraytailHeroShadow");
                if (hero != null)
                {
                    _heroMaterial = new Material(hero);
                    _renderer.sharedMaterial = _heroMaterial;
                    // 주인공이 맞을 때 번쩍이는 전역 색이 바닥의 검에는 묻지 않게 한다.
                    var block = new MaterialPropertyBlock();
                    block.SetVector(HeroFlashId, Vector4.zero);
                    _renderer.SetPropertyBlock(block);
                }

                if (cast != null)
                {
                    _castMaterial = new Material(cast);
                    _cast = Child("CastShadow");
                    _cast.sharedMaterial = _castMaterial;
                    _cast.sortingOrder = 1;
                }
            }

            if (_contact == null)
            {
                _contact = ContactShadow.CreateFree("Contact");
                if (_contact != null)
                {
                    _contact.transform.SetParent(transform, false);
                    _contact.transform.localPosition = new Vector3(0f, 0.03f, 0f);
                    _contact.transform.localScale = new Vector3(ContactSize, 1f, ContactSize);
                    _contact.sortingOrder = 1;
                }
            }
        }

        // 파츠도 주인공·꽂힌 검과 같은 군계 햇빛 셰이더로 그려 맵의 빛·그늘·안개를 받게 한다(스티커 같다는 평가, 2026-12-22).
        private void DressPart()
        {
            if (_heroMaterial != null)
            {
                return;
            }

            Shader hero = Resources.Load<Shader>("Graytail/GraytailHeroSprite");
            if (hero == null)
            {
                return;
            }

            _heroMaterial = new Material(hero);
            _renderer.sharedMaterial = _heroMaterial;
            var block = new MaterialPropertyBlock();
            block.SetVector(HeroFlashId, Vector4.zero);
            block.SetFloat(DepthPullId, PartDepthPull);
            _renderer.SetPropertyBlock(block);

            // 지면 그림자: 꽂힌 검이 쓰는 접지 그림자 판(복셀 지형에 묻히지 않는다)을 파츠 바로 아래에 깐다.
            if (_contact == null)
            {
                _contact = ContactShadow.CreateFree("Contact");
                if (_contact != null)
                {
                    _contact.transform.SetParent(transform, false);
                    _contact.transform.localPosition = new Vector3(0f, 0.03f, 0f);
                    _contact.transform.localScale = new Vector3(PartContactSize, 1f, PartContactSize);
                    _contact.sortingOrder = 1;
                }
            }
        }

        /// <summary>작업장 견본:
        /// <summary>작업장 견본: 카탈로그 등급 대신 <paramref name="grade"/> 로 칠한다. 다음 <see cref="Place"/> 부터 적용된다.</summary>
        public void PreviewGrade(ItemGrade grade)
        {
            _previewGrade = grade;
        }

        /// <summary>아직 바닥에 놓여 있다.</summary>
        public bool Available => (_renderer != null && _renderer.enabled) || (_cubeFallback != null && _cubeFallback.activeSelf);

        public void Place()
        {
            if (_planted)
            {
                if (_renderer == null)
                {
                    _renderer = Child("Sprite");
                    _shadow = Child("Shadow");
                }

                _renderer.sprite = _sprite;
                DressPlanted();
                SetSpriteVisible(true);
                Stand();
                return;
            }

            if (_sprite != null)
            {
                if (_renderer == null)
                {
                    _renderer = Child("Sprite");
                    _shadow = Child("Shadow");
                    _shadow.color = new Color(0f, 0f, 0f, ShadowAlpha);
                    _shadow.sortingOrder = GroundSorting.GroundLayer;
                }

                // 같은 픽업을 다른 무기로 다시 놓을 수 있으므로 매번 지금 무기의 표시 그림을 넣는다.
                _renderer.sprite = _hologram != null ? _sprite : GradeOutlineSprites.ForWeapon(_sprite, Weapon.Id, _previewGrade);
                _footprint = SpriteFootprint.Of(_sprite);
                if (_hologram != null)
                {
                    DressPart();
                    // 파츠: 판 폭보다 작게, 두 단계로 끊어진 어두운 그림자(색은 군계색을 살짝 섞는다).
                    _shadow.sprite = PixelShapes.Plinth(
                        Mathf.Max(8, Mathf.RoundToInt(_footprint.Width * PartShadowWidthShare * WeaponVisualCatalog.PixelsPerUnit)));
                    _shadow.color = PartShadowColor(1f);
                }
                else
                {
                    _shadow.sprite = PixelShapes.Ball(
                        Mathf.Max(4, Mathf.RoundToInt(_footprint.Width * ShadowWidthShare * WeaponVisualCatalog.PixelsPerUnit)));
                }

                SetSpriteVisible(true);
                Stand();
                if (_cubeFallback != null)
                {
                    _cubeFallback.SetActive(false);
                }

                return;
            }

            SetSpriteVisible(false);

            if (_cubeFallback == null)
            {
                _cubeFallback = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(_cubeFallback.GetComponent<Collider>());
                _cubeFallback.transform.SetParent(transform, false);
                _cubeFallback.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                Shader shader = PipelineShaders.Lit;
                _cubeMaterial = new Material(shader);
                _cubeFallback.GetComponent<Renderer>().sharedMaterial = _cubeMaterial;
            }

            _cubeFallback.name = $"CubeWeapon_{Weapon.Id}";
            _cubeFallback.transform.localScale = Weapon.AttackKind == WeaponAttackKind.Throw
                ? new Vector3(0.32f, 0.32f, 0.32f)
                : new Vector3(0.16f, 0.16f, 0.65f);
            SetCubeColor(WeaponVisualCatalog.ColorOf(Weapon));
            _cubeFallback.SetActive(true);
        }

        public void Take()
        {
            SetSpriteVisible(false);

            if (_cubeFallback != null)
            {
                _cubeFallback.SetActive(false);
            }

            SetHighlighted(false);
        }

        private void LateUpdate()
        {
            if (_renderer != null && _renderer.enabled)
            {
                if (_hologram != null && _hologram.Length > 0)
                {
                    // 평소엔 기본 프레임, 몇 초에 한 번 빛줄기가 판을 훑는다.
                    float phase = Time.time % PartGlintPeriod;
                    int frame = phase < PartGlintStep * 3f ? 1 + Mathf.FloorToInt(phase / PartGlintStep) : 0;
                    _renderer.sprite = _hologram[Mathf.Min(frame, _hologram.Length - 1)];
                    // 높이에 따라 바닥 빛의 크기와 농도가 변한다(AGENTS §3.3 바닥 그림자 규칙).
                    float lift = 0.5f + (0.5f * Mathf.Sin((Time.time * PartBobSpeed) + transform.position.x));
                    _shadow.transform.localScale = Vector3.one * (1f - (0.18f * lift));
                    if (_contact != null)
                    {
                        float size = PartContactSize * (1f - (0.25f * lift));
                        _contact.transform.localScale = new Vector3(size, 1f, size);
                    }

                    _shadow.color = PartShadowColor(1f - (0.4f * lift));
                }

                Stand();
            }
        }

        // 화면이 돌아도 늘 정면을 보게 세운다. 칠해진 부분의 가운데 아래가 그림자 위에 온다.
        private void Stand()
        {
            Vector3 ground = transform.position;
            _shadow.transform.SetPositionAndRotation(ground + (transform.up * (_hologram != null ? PartShadowLift : ShadowLift)), transform.rotation * Quaternion.Euler(90f, 0f, 0f));
            if (_camera == null)
            {
                _camera = Camera.main;
                if (_camera == null)
                {
                    return;
                }
            }

            Quaternion view = _camera.transform.rotation;
            if (_planted)
            {
                _renderer.transform.SetPositionAndRotation(ground + (view * new Vector3(0f, 0f, -DepthLift)), view);
                _renderer.sortingOrder = GroundSorting.Order(ground, _camera);
                if (_cast != null)
                {
                    Vector3 up = transform.up;
                    _cast.sprite = _sprite;
                    _castMaterial.SetVector(ShadowPivotId, _renderer.transform.position);
                    _castMaterial.SetVector(ShadowGroundId, new Vector4(ground.x, ground.y, ground.z, _sprite.bounds.max.y));
                    _castMaterial.SetVector(ShadowUpId, new Vector4(up.x, up.y, up.z, 1f));
                }

                return;
            }

            var offset = new Vector3(-_footprint.CenterX, -_footprint.Bottom, _hologram != null ? -PartDepthLift : -DepthLift);
            float height = _hologram != null
                ? PartFloatHeight + _partExtraLift + (Mathf.Sin((Time.time * PartBobSpeed) + ground.x) * PartBobHeight)
                : _floating ? FloatHeight + (Mathf.Sin((Time.time * BobSpeed) + ground.x) * FloatBobHeight) : HoverHeight;
            _renderer.transform.SetPositionAndRotation(ground + (transform.up * height) + (view * offset), view);
            _renderer.sortingOrder = GroundSorting.Order(ground, _camera);
        }

        private Color PartShadowColor(float strength)
        {
            Color tint = Color.Lerp(Color.black, _hologramGlow, 0.18f);
            return new Color(tint.r, tint.g, tint.b, PartShadowAlpha * strength);
        }

        private void SetSpriteVisible(bool visible)
        {
            if (_renderer != null)
            {
                _renderer.enabled = visible;
                // 꽂힌 검은 둥근 그림자 대신 접지·햇빛 그림자를 쓴다.
                bool part = _hologram != null && _contact != null;
                _shadow.enabled = visible && !_planted && !part;
            }

            if (_cast != null)
            {
                _cast.enabled = visible && _planted;
            }

            if (_contact != null)
            {
                _contact.enabled = visible && (_planted || _hologram != null);
            }
        }

        private SpriteRenderer Child(string childName)
        {
            var child = new GameObject(childName);
            child.transform.SetParent(transform, false);
            return child.AddComponent<SpriteRenderer>();
        }

        private void OnDestroy()
        {
            // 등급선 그림은 GradeOutlineSprites 캐시가 소유하므로 여기서 지우지 않는다.
            if (_cubeMaterial != null)
            {
                Destroy(_cubeMaterial);
            }

            if (_heroMaterial != null)
            {
                Destroy(_heroMaterial);
            }

            if (_castMaterial != null)
            {
                Destroy(_castMaterial);
            }
        }

        /// <summary>
        /// 손이 닿을 때의 물건 쪽 표시. 그림의 등급선은 그대로 두고(안내 문구에 등급 이름이 붙는다),
        /// 개발용 큐브 대체 표시만 밝게 물들인다. 예전 노란 1도트 선은 신화 노란색과 겹쳐 쓰지 않는다.
        /// </summary>
        public void SetHighlighted(bool on)
        {
            if (_cubeMaterial != null)
            {
                Color baseColor = WeaponVisualCatalog.ColorOf(Weapon);
                SetCubeColor(on ? Color.Lerp(baseColor, HighlightColor, 0.55f) : baseColor);
            }
        }

        private void SetCubeColor(Color color)
        {
            _cubeMaterial.SetColor(ShaderIds.BaseColor, color);
            _cubeMaterial.color = color;
        }
    }
}
