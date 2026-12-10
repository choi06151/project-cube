using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>바닥에 놓인 주무기. 줍기 판정은 <see cref="CombatArena"/> 또는 통합 진행자가 한다.</summary>
    public sealed class WeaponPickup : MonoBehaviour
    {
        // PROVISIONAL(확정 아님)
        private const float Lift = 0.03f;

        [SerializeField] private Sprite _sprite;

        private static readonly Color OutlineColor = new(1f, 0.93f, 0.45f, 1f); // PROVISIONAL(확정 아님)

        private SpriteRenderer _renderer;
        private GameObject _outline;
        private GameObject _cubeFallback;
        private Material _cubeMaterial;

        /// <summary>이 바닥 픽업이 대표하는 주무기(기본값 나뭇가지).</summary>
        public Weapon Weapon { get; private set; } = Weapon.Branch;

        /// <summary>교체 드롭 시 보존된 잔여 내구도(-1이면 최대 내구도).</summary>
        public int Durability { get; private set; } = -1;

        /// <summary>런타임 통합 장면에서 나뭇가지 그림을 연결한다.</summary>
        public void Configure(Sprite sprite)
        {
            _sprite = sprite;
            Weapon = Weapon.Branch;
            Durability = -1;
        }

        /// <summary>임의의 주무기 도감 항목으로 픽업을 구성한다. Resources/Weapons/&lt;id&gt;가 없으면 큐브 폴백을 쓴다.</summary>
        public void Configure(Weapon weapon, Sprite branchFallback = null, int durability = -1)
        {
            Weapon = weapon ?? Weapon.Branch;
            Durability = durability;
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

        /// <summary>아직 바닥에 놓여 있다.</summary>
        public bool Available => (_renderer != null && _renderer.enabled) || (_cubeFallback != null && _cubeFallback.activeSelf);

        public void Place()
        {
            if (_sprite != null)
            {
                if (_renderer == null)
                {
                    var child = new GameObject("Sprite");
                    child.transform.SetParent(transform, false);
                    child.transform.SetPositionAndRotation(transform.position + Vector3.up * Lift, Quaternion.Euler(90f, 0f, 0f));
                    _renderer = child.AddComponent<SpriteRenderer>();
                    _renderer.sprite = _sprite;
                    _renderer.sortingOrder = GroundSorting.GroundLayer + 3;
                }

                _renderer.enabled = true;
                if (_cubeFallback != null)
                {
                    _cubeFallback.SetActive(false);
                }

                return;
            }

            if (_cubeFallback == null)
            {
                _cubeFallback = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _cubeFallback.name = $"CubeWeapon_{Weapon.Id}";
                Destroy(_cubeFallback.GetComponent<Collider>());
                _cubeFallback.transform.SetParent(transform, false);
                _cubeFallback.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                _cubeFallback.transform.localScale = Weapon.AttackKind == WeaponAttackKind.Throw
                    ? new Vector3(0.32f, 0.32f, 0.32f)
                    : new Vector3(0.16f, 0.16f, 0.65f);
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                _cubeMaterial = new Material(shader);
                Color color = WeaponVisualCatalog.ColorOf(Weapon);
                _cubeMaterial.SetColor("_BaseColor", color);
                _cubeMaterial.color = color;
                _cubeFallback.GetComponent<Renderer>().sharedMaterial = _cubeMaterial;
            }

            _cubeFallback.SetActive(true);
        }

        public void Take()
        {
            if (_renderer != null)
            {
                _renderer.enabled = false;
            }

            if (_cubeFallback != null)
            {
                _cubeFallback.SetActive(false);
            }

            SetHighlighted(false);
        }

        private void OnDestroy()
        {
            if (_cubeMaterial != null)
            {
                Destroy(_cubeMaterial);
            }
        }

        /// <summary>가까이 갔을 때 그림 둘레에 한 픽셀 아웃라인을 켜고 끈다.</summary>
        public void SetHighlighted(bool on)
        {
            if (_cubeMaterial != null)
            {
                Color baseColor = WeaponVisualCatalog.ColorOf(Weapon);
                Color tinted = on ? Color.Lerp(baseColor, OutlineColor, 0.55f) : baseColor;
                _cubeMaterial.SetColor("_BaseColor", tinted);
                _cubeMaterial.color = tinted;
            }

            if (on && _outline == null)
            {
                BuildOutline();
            }

            if (_outline != null && _outline.activeSelf != on)
            {
                _outline.SetActive(on);
            }
        }

        private void BuildOutline()
        {
            if (_renderer == null || _renderer.sprite == null)
            {
                return;
            }

            Sprite source = _renderer.sprite;
            Color[] pixels = PixelDisintegration.ReadSprite(source, out int width, out int height);
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color(1f, 1f, 1f, pixels[i].a > 0.1f ? 1f : 0f);
            }

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            texture.SetPixels(pixels);
            texture.Apply();
            Vector2 pivot = new(source.pivot.x / width, source.pivot.y / height);
            Sprite silhouette = Sprite.Create(texture, new Rect(0f, 0f, width, height), pivot, source.pixelsPerUnit);

            _outline = new GameObject("Outline");
            _outline.transform.SetParent(_renderer.transform, false);
            float texel = 1f / source.pixelsPerUnit;
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0)
                    {
                        continue;
                    }

                    var piece = new GameObject("Piece");
                    piece.transform.SetParent(_outline.transform, false);
                    piece.transform.localPosition = new Vector3(dx * texel, dy * texel, 0f);
                    SpriteRenderer pieceRenderer = piece.AddComponent<SpriteRenderer>();
                    pieceRenderer.sprite = silhouette;
                    pieceRenderer.color = OutlineColor;
                    pieceRenderer.sortingOrder = _renderer.sortingOrder - 1;
                }
            }

            _outline.SetActive(false);
        }
    }
}
