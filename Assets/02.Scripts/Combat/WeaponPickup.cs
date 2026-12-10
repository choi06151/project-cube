using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>바닥에 놓인 나뭇가지. 줍기 판정은 <see cref="CombatArena"/> 가 한다.</summary>
    public sealed class WeaponPickup : MonoBehaviour
    {
        // PROVISIONAL(확정 아님)
        private const float Lift = 0.03f;

        [SerializeField] private Sprite _sprite;

        private static readonly Color OutlineColor = new(1f, 0.93f, 0.45f, 1f); // PROVISIONAL(확정 아님)

        private SpriteRenderer _renderer;
        private GameObject _outline;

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
            SetHighlighted(false);
        }

        /// <summary>가까이 갔을 때 그림 둘레에 한 픽셀 아웃라인을 켜고 끈다.</summary>
        public void SetHighlighted(bool on)
        {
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
