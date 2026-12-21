using System.Collections.Generic;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 부유 검의 힘 표현: 망토에서 검으로 이어지는 염력줄, 치기 직전의 고리, 떠오르는 돌.
    /// 전부 도트 덩어리(반투명 없음)로 그린다. PROVISIONAL(확정 아님).
    /// </summary>
    public sealed class IlseomAuraView : MonoBehaviour
    {
        private const float DotSpacing = 7f;
        private const int MaxThreadDots = 20;
        private const float BendSeconds = 0.07f;
        private const int RingDots = 14;
        private const int HandRingDots = 10;
        private const int HandSparks = 3;
        private const float RubblePerSecond = 45f;
        private const int MaxRubble = 40;
        private const float FrontDepth = 0.35f;
        private const float BehindDepth = -0.08f;

        private static readonly Color32 StoneDark = new(0x4a, 0x4f, 0x66, 255);
        private static readonly Color32 StoneLight = new(0x7d, 0x87, 0x9e, 255);

        private struct Rubble
        {
            public Vector2 Position;
            public float Speed;
            public float Age;
            public float Life;
            public int Size;
        }

        private readonly List<SpriteRenderer> _dots = new();
        private readonly List<Rubble> _rubble = new();
        private Material _material;
        private Texture2D _texture;
        private Sprite _pixel;
        private float _pixelsPerUnit;
        private float _spawn;
        private int _used;
        private Vector2 _bend;
        private Vector2 _bendVelocity;
        private bool _bending;

        // 이번 프레임의 화면 기준.
        private SpriteRenderer _body;
        private Camera _camera;

        public void Configure(Material material, float pixelsPerUnit)
        {
            _material = material;
            _pixelsPerUnit = pixelsPerUnit;
            _texture = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            _texture.SetPixel(0, 0, Color.white);
            _texture.Apply();
            _pixel = Sprite.Create(_texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        /// <param name="hand">손 자리(몸 발밑 기준 도트).</param>
        /// <param name="sword">검 가운데(몸 발밑 기준 도트).</param>
        /// <param name="behind">검이 몸 너머에 있는가.</param>
        /// <param name="acting">공격 중이라 손에 염력이 씌워지는가. 검 조각이 없는 프레임에도 손에는 남는다.</param>
        public void Draw(IlseomPower power, Vector2 hand, Vector2 sword, bool behind, bool acting, SpriteRenderer body, Camera camera)
        {
            _body = body;
            _camera = camera;
            _used = 0;
            float depth = behind ? BehindDepth : FrontDepth;
            if (power.Thread > 0f)
            {
                DrawThread(power, hand, sword, depth);
            }
            else
            {
                _bending = false;
            }

            if (power.Tension > 0f)
            {
                DrawRing(power, sword, depth);
            }

            if (acting)
            {
                DrawHand(power, hand);
            }

            DrawRubble(power.Rubble);
            for (int i = _used; i < _dots.Count; i++)
            {
                _dots[i].enabled = false;
            }
        }

        public void Hide()
        {
            _rubble.Clear();
            _bending = false;
            foreach (SpriteRenderer dot in _dots)
            {
                dot.enabled = false;
            }
        }

        // 손에서 검으로 이어지는 가는 염력줄 한 가닥. 눈에 띄는 것은 손과 검의 기운이고 줄은 거든다.
        private void DrawThread(IlseomPower power, Vector2 hand, Vector2 sword, float depth)
        {
            Vector2 line = sword - hand;
            float length = line.magnitude;
            if (length < 1f)
            {
                return;
            }

            // 휘는 점이 검을 늦게 따라와 살짝 끌린다.
            Vector2 middle = ((hand + sword) * 0.5f) + new Vector2(0f, 7f);
            _bend = _bending ? Vector2.SmoothDamp(_bend, middle, ref _bendVelocity, BendSeconds) : middle;
            _bending = true;

            int count = Mathf.Clamp((int)(length / DotSpacing), 3, MaxThreadDots);
            float flow = Mathf.Repeat(Time.time * 3f, 1f);
            for (int i = 0; i < count; i++)
            {
                float t = (i + flow) / count;
                Dot(Curve(hand, _bend, sword, t), i % 4 == 0 ? 2 : 1, i % 4 == 0 ? power.Light : power.Mid, depth);
            }
        }

        // 손에 씌운 염력: 손 그림은 가리지 않고 둘레에 일렁이는 테두리와 위로 피어오르는 불티.
        // 치는 순간과 모으기 끝에는 테두리가 넓어진다. 어두운 망토 위에서 읽히도록 Mid·Light 만 쓴다.
        private void DrawHand(IlseomPower power, Vector2 hand)
        {
            bool strong = power.Snap > 0.4f || power.Tension > 0.8f;
            float radius = strong ? 7f : 5.5f;
            float turn = Time.time * 7f;
            for (int i = 0; i < HandRingDots; i++)
            {
                float angle = turn + (i * Mathf.PI * 2f / HandRingDots);
                float flicker = Mathf.Repeat((Time.time * 9f) + (i * 0.37f), 1f) > 0.6f ? 1.5f : 0f;
                var at = hand + (new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (radius + flicker));
                Dot(at, 2, i % 3 == 0 ? power.Light : power.Mid, FrontDepth);
            }

            for (int i = 0; i < HandSparks; i++)
            {
                float rise = Mathf.Repeat((Time.time * 2.2f) + (i / (float)HandSparks), 1f);
                var at = hand + new Vector2((i - 1) * 4f, radius + (10f * rise));
                Dot(at, rise < 0.5f ? 3 : 2, rise < 0.5f ? power.Light : power.Mid, FrontDepth);
            }
        }

        private static Vector2 Curve(Vector2 from, Vector2 bend, Vector2 to, float t) =>
            Vector2.Lerp(Vector2.Lerp(from, bend, t), Vector2.Lerp(bend, to, t), t);

        // 검을 도는 납작한 고리. 긴장이 커질수록 넓어진다.
        private void DrawRing(IlseomPower power, Vector2 centre, float depth)
        {
            float radius = 9f + (13f * power.Tension);
            float turn = Time.time * 14f;
            for (int i = 0; i < RingDots; i++)
            {
                float angle = turn + (i * Mathf.PI * 2f / RingDots);
                var at = centre + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius * 0.4f);
                Dot(at, i % 3 == 0 ? 3 : 2, i % 2 == 0 ? power.Light : power.Mid, Mathf.Sin(angle) > 0f ? BehindDepth : FrontDepth);
            }
        }

        private void DrawRubble(float strength)
        {
            _spawn += strength * RubblePerSecond * Time.deltaTime;
            while (_spawn >= 1f)
            {
                _spawn -= 1f;
                if (_rubble.Count < MaxRubble)
                {
                    _rubble.Add(new Rubble
                    {
                        Position = new Vector2(Random.Range(-28f, 28f), Random.Range(-5f, 6f)),
                        Speed = Random.Range(30f, 80f),
                        Life = Random.Range(0.3f, 0.55f),
                        Size = Random.Range(2, 5),
                    });
                }
            }

            for (int i = _rubble.Count - 1; i >= 0; i--)
            {
                Rubble stone = _rubble[i];
                stone.Age += Time.deltaTime;
                if (stone.Age >= stone.Life)
                {
                    _rubble.RemoveAt(i);
                    continue;
                }

                stone.Position.y += stone.Speed * Time.deltaTime;
                _rubble[i] = stone;
                int size = stone.Age > stone.Life * 0.65f ? stone.Size - 1 : stone.Size;
                Dot(stone.Position, size, stone.Size > 2 ? StoneDark : StoneLight, stone.Position.x > 0f ? FrontDepth : BehindDepth);
            }
        }

        private void Dot(Vector2 at, int size, Color32 colour, float depth)
        {
            if (_used == _dots.Count)
            {
                var child = new GameObject("IlseomAura");
                child.transform.SetParent(transform, false);
                var created = child.AddComponent<SpriteRenderer>();
                created.sprite = _pixel;
                created.sharedMaterial = _material;
                _dots.Add(created);
            }

            SpriteRenderer dot = _dots[_used++];
            float scale = _body.transform.lossyScale.x;
            Quaternion view = _camera.transform.rotation;

            // 몸과 같은 도트 격자에 맞춘다.
            var snapped = new Vector3(Mathf.Round(at.x), Mathf.Round(at.y), 0f);
            Vector3 world = _body.transform.position + (view * (snapped * (scale / _pixelsPerUnit)));
            Vector3 eye = _camera.transform.position;
            float distance = Vector3.Dot(world - eye, _camera.transform.forward);
            float ratio = _camera.orthographic || distance <= depth ? 1f : 1f - (depth / distance);
            Vector3 position = _camera.orthographic ? world - (_camera.transform.forward * depth) : eye + ((world - eye) * ratio);

            dot.enabled = true;
            dot.color = colour * _body.color;
            dot.sortingOrder = _body.sortingOrder + (depth < 0f ? -1 : 2);
            dot.transform.SetPositionAndRotation(position, view);
            dot.transform.localScale = Vector3.one * (size * scale * ratio / transform.lossyScale.x);
        }

        private void OnDestroy()
        {
            Destroy(_pixel);
            Destroy(_texture);
        }
    }
}
