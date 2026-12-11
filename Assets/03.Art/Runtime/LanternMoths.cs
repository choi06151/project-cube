using System.Collections.Generic;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 켜진 랜턴 머리 둘레에서만 맴도는 소수의 날벌레(2x2 도트). 드롭 아이템·공격 예고와 헷갈리지 않게
    /// 땅에서 높이 떠 있고(랜턴 머리 높이), 작고 흐린 크림색이며, 번쩍이지 않고 천천히 숨 쉬듯 밝기가 바뀐다.
    /// PROVISIONAL(확정 아님): 수·반경·속도·색은 시험값이다.
    /// </summary>
    internal sealed class LanternMoths
    {
        private const int PerLantern = 4;
        private const float PixelsPerUnit = 16f;

        // 랜턴 머리(빛 위치) 기준 맴도는 반경과 높이 폭(월드).
        private const float OrbitMin = 0.35f;
        private const float OrbitMax = 0.85f;
        private const float BobHeight = 0.30f;

        // 한 바퀴 각속도(라디안/초). 걷는 캐릭터보다 느리게 보여 시선을 끌지 않는다.
        private const float SpinMin = 0.9f;
        private const float SpinMax = 1.8f;

        private static readonly Color Body = new(1.00f, 0.93f, 0.74f, 1f);
        private const float AlphaLow = 0.45f;
        private const float AlphaHigh = 0.80f;

        private readonly List<Moth> _moths = new();
        private Sprite _sprite;
        private Material _material;
        private int _lightCount = -1;

        /// <summary>한 프레임. 랜턴이 바뀌면 다시 만들고, 꺼진(비활성·세기 0) 랜턴에는 숨긴다.</summary>
        public void Tick(IReadOnlyList<Light> lights, bool enabled, Camera camera, Transform host, Material material, float deltaTime)
        {
            if (!enabled || camera == null || material == null)
            {
                Clear();
                return;
            }

            // 랜턴을 다시 만들면(시안 재적용) 예전 빛은 파괴된다. 같은 수라도 다시 묶는다.
            if (_lightCount != lights.Count || (_moths.Count > 0 && (_moths[0].Renderer == null || _moths[0].Light == null)))
            {
                Build(lights, host, material);
            }

            float time = Time.time;
            Quaternion facing = camera.transform.rotation;
            foreach (Moth moth in _moths)
            {
                Light light = moth.Light;
                bool lit = light != null && light.isActiveAndEnabled && light.intensity > 0.01f;
                moth.Renderer.enabled = lit;
                if (!lit)
                {
                    continue;
                }

                // 두 주기가 섞인 타원 궤도 + 위아래 흔들림: 같은 원을 반복하지 않고 가끔 등불에 다가붙는다.
                float a = (time * moth.Spin) + moth.Phase;
                float radius = Mathf.Lerp(OrbitMin, OrbitMax, 0.5f + (0.5f * Mathf.Sin((time * 0.7f) + moth.Phase * 1.7f)));
                var offset = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin((a * 1.9f) + moth.Phase) * BobHeight, Mathf.Sin(a) * radius * 0.8f);
                moth.Renderer.transform.SetPositionAndRotation(light.transform.position + offset, facing);
                float glow = Mathf.Lerp(AlphaLow, AlphaHigh, 0.5f + (0.5f * Mathf.Sin((time * 2.3f) + moth.Phase)));
                moth.Renderer.color = new Color(Body.r, Body.g, Body.b, glow);
            }
        }

        /// <summary>모두 지운다.</summary>
        public void Clear()
        {
            foreach (Moth moth in _moths)
            {
                if (moth.Renderer != null)
                {
                    Object.Destroy(moth.Renderer.gameObject);
                }
            }

            _moths.Clear();
            _lightCount = -1;
        }

        private void Build(IReadOnlyList<Light> lights, Transform host, Material material)
        {
            Clear();
            _sprite ??= MakeSprite();
            for (int l = 0; l < lights.Count; l++)
            {
                for (int i = 0; i < PerLantern; i++)
                {
                    var go = new GameObject("LanternMoth");
                    go.transform.SetParent(host, false);
                    var renderer = go.AddComponent<SpriteRenderer>();
                    renderer.sprite = _sprite;
                    // 랜턴 번짐(LanternGlow)과 같은 재질을 쓰면 스프라이트 묶음 그리기에서 번짐 사각형이 날벌레 텍스처로 그려졌다(화면에 큰 크림색 사각형). 재질을 따로 둔다.
                    _material ??= new Material(material) { name = "LanternMoth", hideFlags = HideFlags.HideAndDontSave };
                    renderer.sharedMaterial = _material;
                    renderer.sortingOrder = 5;
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                    float seed = (l * 7.31f) + (i * 2.17f);
                    _moths.Add(new Moth
                    {
                        Light = lights[l],
                        Renderer = renderer,
                        Phase = seed,
                        Spin = Mathf.Lerp(SpinMin, SpinMax, Mathf.Repeat(seed * 0.618f, 1f)) * (i % 2 == 0 ? 1f : -1f),
                    });
                }
            }

            _lightCount = lights.Count;
        }

        private static Sprite MakeSprite()
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "LanternMoth", hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixels32(new[] { new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 255) });
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private sealed class Moth
        {
            public Light Light;
            public SpriteRenderer Renderer;
            public float Phase;
            public float Spin;
        }
    }
}
