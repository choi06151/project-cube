using System;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 깊은 물에 들어간 플레이어가 물에 둥둥 뜬 것처럼 보이게 하는 표시(규칙은 <c>GroundEffect.Floating</c>).
    /// 몸이 살짝 가라앉아 출렁이고, 잠긴 아랫부분을 물빛 띠로 덮고, 발 둘레에 물결 고리가 퍼진다. 게임 규칙에는 관여하지 않는다.
    /// PROVISIONAL(확정 아님): 가라앉는 깊이·출렁임·띠 크기·고리 속도는 시험값이다.
    /// </summary>
    public sealed class PlayerFloatView : IDisposable
    {
        // 늪처럼: 가만히 있으면 서서히 가라앉고(SinkIdleWorld), 움직이면 빠르게 떠오른다(SinkMovingWorld). 디렉터 요청 2026-12-19. PROVISIONAL(확정 아님).
        private const float SinkMovingWorld = 0.09f;
        private const float SinkIdleWorld = 0.32f;
        private const float SettleSeconds = 1.8f;
        private const float RiseSeconds = 0.3f;
        private const float BobWorld = 0.035f;
        private const float BobSpeed = 2.4f;
        private const float BlendSeconds = 0.25f;
        private const float BandWidthPixels = 64f;
        private const float RingSecondsIdle = 1.7f;
        private const float RingSecondsMoving = 0.95f;
        private const int RingCount = 2;
        private const int RingTexels = 24;

        private static readonly Color RingTint = new(0.90f, 0.98f, 1.0f, 1.0f);

        private readonly float _pixelsPerUnit;
        private readonly float _feetPixels;
        private readonly SpriteMask _submergeMask;
        private readonly SpriteRenderer _body;
        private readonly SpriteRenderer[] _rings = new SpriteRenderer[RingCount];
        private readonly SpriteRenderer _reflection;
        // 수면 반사 세기. PROVISIONAL(확정 아님).
        private const float ReflectionAlpha = 0.5f;
        private readonly Texture2D _whiteTexture;
        private readonly Texture2D _ringTexture;
        private readonly Sprite _unitSprite;
        private readonly Sprite _ringSprite;
        private float _blend;
        private float _settle;
        private float _ringClock;

        /// <param name="root">플레이어 루트(가려지면 같이 사라지게 부모로 쓴다).</param>
        /// <param name="body">플레이어 스프라이트. 띠가 이 스프라이트의 자식으로 붙는다.</param>
        /// <param name="pixelsPerUnit">스프라이트 PPU.</param>
        /// <param name="feetPixels">스프라이트 아래에서 발 기준점까지의 픽셀 수.</param>
        public PlayerFloatView(Transform root, SpriteRenderer body, float pixelsPerUnit, float feetPixels)
        {
            _pixelsPerUnit = pixelsPerUnit;
            _feetPixels = feetPixels;

            _whiteTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave };
            _whiteTexture.SetPixel(0, 0, Color.white);
            _whiteTexture.Apply(false, true);
            _unitSprite = Sprite.Create(_whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0f), 1f);

            _ringTexture = BuildRingTexture();
            _ringSprite = Sprite.Create(_ringTexture, new Rect(0, 0, RingTexels, RingTexels), new Vector2(0.5f, 0.5f), RingTexels);

            _body = body;
            // 물에 잠긴 아랫부분은 사각형으로 덮지 않고 마스크로 잘라 낸다(디렉터 결정 2026-12-19). 잘린 몸은 수면 반사가 대신 보여 준다.
            var maskGo = new GameObject("FloatSubmergeMask");
            maskGo.transform.SetParent(body.transform, false);
            _submergeMask = maskGo.AddComponent<SpriteMask>();
            _submergeMask.sprite = _unitSprite;
            for (int i = 0; i < RingCount; i++)
            {
                _rings[i] = CreatePart($"FloatRing{i}", root, _ringSprite);
            }

            _reflection = CreatePart("FloatReflection", root, null);
            // 파낸 호수 바닥 지형에 깊이로 가려지면 안 보이므로 깊이 판정 없이 그린다.
            Shader spriteShader = Shader.Find("Sprites/Default");
            if (spriteShader != null)
            {
                var reflectionMaterial = new Material(spriteShader) { name = "FloatReflection", hideFlags = HideFlags.HideAndDontSave };
                reflectionMaterial.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
                _reflection.sharedMaterial = reflectionMaterial;
            }

            SetVisible(false);
        }

        /// <summary>떠 있는 정도(0 = 땅, 1 = 완전히 뜸). 켜고 끌 때 부드럽게 오간다.</summary>
        public float Blend => _blend;

        /// <summary>
        /// 이번 프레임의 가라앉은 깊이(월드)를 돌려준다. 호출 쪽이 스프라이트를 그만큼 내린 뒤 <see cref="Layout"/> 으로 띠와 고리를 놓는다.
        /// </summary>
        public float Advance(bool floating, bool moving, float deltaTime)
        {
            _blend = Mathf.MoveTowards(_blend, floating ? 1f : 0f, deltaTime / BlendSeconds);
            // 0 = 떠오른 상태(움직이는 중), 1 = 완전히 가라앉은 상태(오래 가만히).
            _settle = Mathf.MoveTowards(_settle, moving || !floating ? 0f : 1f, deltaTime / (moving ? RiseSeconds : SettleSeconds));
            _ringClock += deltaTime / (moving ? RingSecondsMoving : RingSecondsIdle);
            if (_blend <= 0.001f)
            {
                return 0f;
            }

            float sink = Mathf.Lerp(SinkMovingWorld, SinkIdleWorld, _settle);
            return _blend * (sink + (BobWorld * (1f - (0.6f * _settle)) * Mathf.Sin(Time.time * BobSpeed)));
        }

        /// <summary>
        /// 띠(잠긴 아랫부분)와 물결 고리를 놓는다. 스프라이트가 이미 <paramref name="sinkWorld"/> 만큼 내려간 뒤에 부른다.
        /// </summary>
        /// <param name="groundPosition">발이 닿은 수면 위치(월드).</param>
        /// <param name="up">그 자리의 위쪽 법선.</param>
        /// <param name="bodyOrder">플레이어 스프라이트의 정렬 순서.</param>
        public void Layout(float sinkWorld, Vector3 groundPosition, Vector3 up, SpriteRenderer body, int bodyOrder)
        {
            bool visible = _blend > 0.01f;
            SetVisible(visible);
            if (!visible)
            {
                return;
            }

            // 수면은 가라앉기 전 발 높이다. 스프라이트 원점이 sinkWorld 만큼 내려갔으니 수면은 그 위(+sink)에 있다.
            float scaleY = Mathf.Max(0.0001f, body.transform.lossyScale.y);
            float waterTop = sinkWorld / scaleY;
            float bottom = -((_feetPixels + 2f) / _pixelsPerUnit);
            float pixel = 1f / _pixelsPerUnit;
            float width = BandWidthPixels / _pixelsPerUnit;
            float bodyHeight = Mathf.Max(pixel, waterTop - bottom - pixel);

            _submergeMask.transform.localPosition = new Vector3(0f, bottom, 0f);
            _submergeMask.transform.localScale = new Vector3(width, bodyHeight, 1f);
            _body.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;


            // 수면 반사: 수면을 기준으로 몸을 위아래로 뒤집어 옅게 비춘다(디렉터 요청 2026-12-19).
            if (body.sprite != null)
            {
                Vector3 delta = body.transform.position - groundPosition;
                float height = Vector3.Dot(delta, up);
                Vector3 lateral = delta - (up * height);
                Vector3 bodyScale = body.transform.lossyScale;
                _reflection.sprite = body.sprite;
                _reflection.flipX = body.flipX;
                _reflection.transform.rotation = body.transform.rotation;
                _reflection.transform.position = groundPosition + lateral - (up * height);
                _reflection.transform.localScale = new Vector3(bodyScale.x, -bodyScale.y, bodyScale.z);
                float shimmer = 0.85f + (0.15f * Mathf.Sin(Time.time * 3.1f));
                _reflection.color = new Color(0.62f, 0.80f, 0.95f, ReflectionAlpha * _blend * shimmer);
                _reflection.sortingOrder = bodyOrder - 2;
            }

            Quaternion flat = Quaternion.FromToRotation(Vector3.back, up);
            for (int i = 0; i < RingCount; i++)
            {
                float t = Mathf.Repeat(_ringClock + (i / (float)RingCount), 1f);
                SpriteRenderer ring = _rings[i];
                ring.transform.position = groundPosition + (up * 0.05f);
                ring.transform.rotation = flat;
                ring.transform.localScale = Vector3.one * Mathf.Lerp(0.8f, 2.6f, t);
                ring.color = new Color(RingTint.r, RingTint.g, RingTint.b, (1f - t) * (1f - t) * 0.85f * _blend);
                ring.sortingOrder = bodyOrder - 1;
            }
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_unitSprite);
            UnityEngine.Object.Destroy(_ringSprite);
            UnityEngine.Object.Destroy(_whiteTexture);
            UnityEngine.Object.Destroy(_ringTexture);
        }

        private void SetVisible(bool visible)
        {
            _submergeMask.enabled = visible;
            if (!visible)
            {
                _body.maskInteraction = SpriteMaskInteraction.None;
            }

            _reflection.enabled = visible;
            foreach (SpriteRenderer ring in _rings)
            {
                ring.enabled = visible;
            }
        }

        private static SpriteRenderer CreatePart(string name, Transform parent, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            return renderer;
        }

        // 도트 고리: 한 칸 두께의 원. 점 필터링이라 확대해도 도트로 남는다.
        private static Texture2D BuildRingTexture()
        {
            var texture = new Texture2D(RingTexels, RingTexels, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };
            float center = (RingTexels - 1) * 0.5f;
            var pixels = new Color32[RingTexels * RingTexels];
            for (int y = 0; y < RingTexels; y++)
            {
                for (int x = 0; x < RingTexels; x++)
                {
                    float distance = Mathf.Sqrt(((x - center) * (x - center)) + ((y - center) * (y - center)));
                    bool on = distance >= 9.0f && distance <= 11.2f;
                    pixels[(y * RingTexels) + x] = on ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }
    }
}
