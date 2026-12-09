using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>바닥에 놓인 나뭇가지. 줍기 판정은 <see cref="CombatArena"/> 가 한다.</summary>
    public sealed class WeaponPickup : MonoBehaviour
    {
        // PROVISIONAL(확정 아님)
        private const float Lift = 0.03f;

        [SerializeField] private Sprite _sprite;

        private SpriteRenderer _renderer;

        /// <summary>런타임 통합 장면에서 나뭇가지 그림을 연결한다.</summary>
        public void Configure(Sprite sprite)
        {
            _sprite = sprite;
        }

        /// <summary>아직 바닥에 놓여 있다.</summary>
        public bool Available => _renderer != null && _renderer.enabled;

        public void Place()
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
        }

        public void Take()
        {
            _renderer.enabled = false;
        }
    }
}
