using System.Collections.Generic;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원 시안 v3의 2D 도트 빌보드를 매 프레임 카메라 쪽으로 돌리고, 플레이어 앞을 가리는 큰 잎 층은 디더로 비워 준다.
    /// 평평하게 눕힌 접지 그림자는 돌리지 않는다. PROVISIONAL(확정 아님): 페이드 반경·최소 농도는 시험값.
    /// </summary>
    public sealed class MeadowBillboardField : MonoBehaviour
    {
        private const float FadeRadius = 0.16f;
        private const float MinimumAlpha = 0.28f;

        private readonly List<Entry> _entries = new();
        private readonly List<TreeFadeGroup> _trees = new();

        /// <summary>플레이어 몸통 중심(월드). 나무가 플레이어를 가리는지 볼 때 쓴다. 없으면 발 위치를 쓴다.</summary>
        public static Vector3? HeroChest { get; set; }

        /// <summary>플레이어 몸 크기(월드). 가림 판정 여유로 쓴다.</summary>
        public static float HeroHeight { get; set; }

        /// <summary>나무 한 그루를 등록한다. 플레이어를 가리면 통째로 반투명해진다.</summary>
        public void RegisterTree(TreeFadeGroup tree)
        {
            _trees.Add(tree);
        }

        /// <summary>플레이어 발 위치(월드). 이 값이 있으면 가리는 빌보드를 비운다.</summary>
        public static Vector3? FadeTarget { get; set; }

        /// <summary>빌보드 하나를 등록한다.</summary>
        /// <param name="facing">true 면 카메라를 향해 돌린다(눕힌 그림자는 false).</param>
        /// <param name="fades">true 면 플레이어 앞을 가릴 때 디더로 비운다(수관 층).</param>
        /// <param name="tint">스프라이트 색 보정(알파는 무시한다).</param>
        public void Register(SpriteRenderer sprite, bool facing, bool fades, Color tint)
        {
            sprite.color = tint;
            _entries.Add(new Entry { Sprite = sprite, Facing = facing, Fades = fades, Alpha = 1f, Tint = tint });
        }

        private void LateUpdate()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            Quaternion rotation = camera.transform.rotation;
            TickTrees(camera);
            bool hasTarget = FadeTarget.HasValue;
            Vector3 targetViewport = hasTarget ? camera.WorldToViewportPoint(FadeTarget.Value) : Vector3.zero;
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                Entry entry = _entries[i];
                if (entry.Sprite == null)
                {
                    _entries.RemoveAt(i);
                    continue;
                }

                if (entry.Facing)
                {
                    entry.Sprite.transform.rotation = rotation;
                }

                if (!entry.Fades)
                {
                    continue;
                }

                float alpha = 1f;
                if (hasTarget)
                {
                    Vector3 viewport = camera.WorldToViewportPoint(entry.Sprite.transform.position);
                    // 카메라에 더 가까운(= 플레이어를 가릴 수 있는) 층만, 화면에서 플레이어와 가까울수록 비운다.
                    if (viewport.z > 0f && viewport.z < targetViewport.z + 1.5f)
                    {
                        float dx = (viewport.x - targetViewport.x) * aspect;
                        float dy = viewport.y - targetViewport.y;
                        float distance = Mathf.Sqrt((dx * dx) + (dy * dy));
                        alpha = Mathf.Lerp(MinimumAlpha, 1f, Mathf.Clamp01((distance - (FadeRadius * 0.5f)) / FadeRadius));
                    }
                }

                if (!Mathf.Approximately(alpha, entry.Alpha))
                {
                    entry.Alpha = alpha;
                    entry.Sprite.color = new Color(entry.Tint.r, entry.Tint.g, entry.Tint.b, alpha);
                }
            }
        }

        private void TickTrees(Camera camera)
        {
            if (_trees.Count == 0)
            {
                return;
            }

            Vector3? chest = HeroChest ?? FadeTarget;
            Vector3 toCamera = Vector3.back;
            if (chest.HasValue)
            {
                toCamera = camera.orthographic
                    ? -camera.transform.forward
                    : (camera.transform.position - chest.Value).normalized;
            }

            float pad = Mathf.Max(0.1f, HeroHeight) * 0.4f;
            for (int i = _trees.Count - 1; i >= 0; i--)
            {
                TreeFadeGroup tree = _trees[i];
                if (!tree.IsAlive)
                {
                    _trees.RemoveAt(i);
                    continue;
                }

                tree.Tick(Time.deltaTime, chest.HasValue && tree.Occludes(chest.Value, toCamera, pad));
            }
        }

        private sealed class Entry
        {
            public SpriteRenderer Sprite;
            public bool Facing;
            public bool Fades;
            public float Alpha;
            public Color Tint;
        }
    }
}
