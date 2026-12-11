using CUBE.Combat;
using CUBE.Loot;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 바닥에 놓인 주무기. 줍기 판정은 <see cref="CombatArena"/> 또는 통합 진행자가 한다.
    /// 등급이 있는 무기는 놓이는 순간부터 등급선을 입힌 그림(<see cref="GradeOutlineSprites"/>)으로 보인다.
    /// </summary>
    public sealed class WeaponPickup : MonoBehaviour
    {
        // PROVISIONAL(확정 아님)
        private const float Lift = 0.03f;

        [SerializeField] private Sprite _sprite;

        private static readonly Color HighlightColor = new(1f, 0.93f, 0.45f, 1f); // PROVISIONAL(확정 아님)

        private SpriteRenderer _renderer;
        private GameObject _cubeFallback;
        private Material _cubeMaterial;
        private ItemGrade? _previewGrade;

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
            _previewGrade = null;
        }

        /// <summary>임의의 주무기 도감 항목으로 픽업을 구성한다. Resources/Weapons/&lt;id&gt;가 없으면 큐브 폴백을 쓴다.</summary>
        public void Configure(Weapon weapon, Sprite branchFallback = null, int durability = -1)
        {
            Weapon = weapon ?? Weapon.Branch;
            Durability = durability;
            _previewGrade = null;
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

        /// <summary>작업장 견본: 카탈로그 등급 대신 <paramref name="grade"/> 로 칠한다. 다음 <see cref="Place"/> 부터 적용된다.</summary>
        public void PreviewGrade(ItemGrade grade)
        {
            _previewGrade = grade;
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
                    _renderer.sortingOrder = GroundSorting.GroundLayer + 3;
                }

                // 같은 픽업을 다른 무기로 다시 놓을 수 있으므로 매번 지금 무기의 표시 그림을 넣는다.
                _renderer.sprite = GradeOutlineSprites.ForWeapon(_sprite, Weapon.Id, _previewGrade);
                _renderer.enabled = true;
                if (_cubeFallback != null)
                {
                    _cubeFallback.SetActive(false);
                }

                return;
            }

            if (_renderer != null)
            {
                _renderer.enabled = false;
            }

            if (_cubeFallback == null)
            {
                _cubeFallback = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(_cubeFallback.GetComponent<Collider>());
                _cubeFallback.transform.SetParent(transform, false);
                _cubeFallback.transform.localPosition = new Vector3(0f, 0.25f, 0f);
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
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
            // 등급선 그림은 GradeOutlineSprites 캐시가 소유하므로 여기서 지우지 않는다.
            if (_cubeMaterial != null)
            {
                Destroy(_cubeMaterial);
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
            _cubeMaterial.SetColor("_BaseColor", color);
            _cubeMaterial.color = color;
        }
    }
}
