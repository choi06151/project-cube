using System.Collections.Generic;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 큰 블록 시험(F11)에서 주인공·적·바닥 무기·빌보드 도트를 한 배율로 줄이고, 끄면 원래 크기로 되돌린다.
    /// 전투 코드가 새로 만드는 개체도 따라가도록 몇 초마다 장면을 다시 훑는다. PROVISIONAL(확정 아님): 시험 전용.
    /// </summary>
    internal sealed class EntityDotScaler
    {
        private const float ScanSeconds = 0.4f;
        // 바닥 무기(드롭)가 먼 카메라에서도 읽히도록 발밑에 까는 고리. PROVISIONAL(확정 아님): 색·크기.
        private const float ItemMarkerDiameter = 1.5f;

        private readonly Dictionary<Transform, Vector3> _scaled = new();
        // 적 몸을 줄일 때 바닥 공격 예고 화살표는 실제 사거리를 그려야 하므로 줄이지 않고 루트로 옮긴다.
        private readonly List<KeyValuePair<Transform, Transform>> _detachedArrows = new();
        private readonly List<GameObject> _itemMarkers = new();
        private Sprite _markerSprite;
        private float _activeScale;
        private float _nextScan;

        /// <summary>배율을 맞춘다. 0 이하면 모두 원래 크기로 되돌린다.</summary>
        public void Sync(float scale)
        {
            if (!Mathf.Approximately(scale, _activeScale))
            {
                Restore();
                _activeScale = scale;
                _nextScan = 0f;
            }

            if (scale <= 0f)
            {
                return;
            }

            Scan();
        }

        /// <summary>원래 크기로 되돌리고 고리 스프라이트를 지운다.</summary>
        public void Dispose()
        {
            Restore();
            _activeScale = 0f;
            if (_markerSprite != null)
            {
                Object.Destroy(_markerSprite.texture);
                Object.Destroy(_markerSprite);
                _markerSprite = null;
            }
        }

        private void Restore()
        {
            foreach (KeyValuePair<Transform, Vector3> entry in _scaled)
            {
                if (entry.Key != null)
                {
                    entry.Key.localScale = entry.Value;
                }
            }

            _scaled.Clear();
            foreach (KeyValuePair<Transform, Transform> arrow in _detachedArrows)
            {
                if (arrow.Key != null && arrow.Value != null)
                {
                    arrow.Key.SetParent(arrow.Value, true);
                }
            }

            _detachedArrows.Clear();
            foreach (GameObject marker in _itemMarkers)
            {
                if (marker != null)
                {
                    Object.Destroy(marker);
                }
            }

            _itemMarkers.Clear();
        }

        private void Scan()
        {
            if (Time.unscaledTime < _nextScan)
            {
                return;
            }

            _nextScan = Time.unscaledTime + ScanSeconds;
            foreach (SpriteRenderer sprite in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                Transform parent = sprite.transform.parent;
                if (parent == null)
                {
                    continue;
                }

                string parentName = parent.name;
                Transform target = parentName == "Look2D" || parentName == "DetailPlayer" || parentName.StartsWith("Weapon_") ? parent
                    : parentName == "Billboards" ? sprite.transform
                    : null;
                if (target == null || _scaled.ContainsKey(target))
                {
                    continue;
                }

                _scaled[target] = target.localScale;
                target.localScale *= _activeScale;
                if (parentName.StartsWith("Weapon_"))
                {
                    AddItemMarker(target);
                }

                if (parentName == "Look2D" && target.parent != null)
                {
                    foreach (Transform child in target.GetComponentsInChildren<Transform>(true))
                    {
                        if (child.name == "ArrowShaft" || child.name == "ArrowHead")
                        {
                            _detachedArrows.Add(new KeyValuePair<Transform, Transform>(child, child.parent));
                            child.SetParent(target.parent, true);
                        }
                    }
                }
            }
        }

        private void AddItemMarker(Transform item)
        {
            if (_markerSprite == null)
            {
                const int Size = 32;
                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "ItemMarker" };
                var pixels = new Color[Size * Size];
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = x - ((Size - 1) * 0.5f);
                        float dy = y - ((Size - 1) * 0.5f);
                        float r = Mathf.Sqrt((dx * dx) + (dy * dy));
                        bool ring = r > 13f && r <= 15.5f;
                        pixels[(y * Size) + x] = ring ? new Color(1f, 0.96f, 0.62f, 0.95f) : Color.clear;
                    }
                }

                texture.SetPixels(pixels);
                texture.Apply(false, true);
                _markerSprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size / ItemMarkerDiameter, 0, SpriteMeshType.FullRect);
            }

            var marker = new GameObject("GraytailItemMarker");
            marker.transform.SetParent(item, false);
            marker.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            marker.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            SpriteRenderer renderer = marker.AddComponent<SpriteRenderer>();
            renderer.sprite = _markerSprite;
            renderer.sortingOrder = -1;
            _itemMarkers.Add(marker);
        }
    }
}
