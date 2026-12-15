using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 마우스를 움직일 때 커서 뒤에 남는 별가루(디렉터 요청 2026-12-15, 같은 날 "게임 분위기에 맞게" 보완).
    /// 시작 빛의 따뜻한 금빛, 맑은 하늘색, 버섯 숲의 분홍을 닮은 파스텔 반짝임이 동화처럼 천천히 떠오르며 깜박인다.
    /// 큰 것은 십자 모양 반짝이, 작은 것은 한 점이고 모두 옅은 빛무리를 달고 있다.
    /// 미리 잡아 둔 배열만 쓰므로 프레임마다 메모리를 새로 할당하지 않고, IMGUI 로 그려 HUD 와 같은 도트 배율을 쓴다.
    /// PROVISIONAL(확정 아님): 개수·수명·색·간격·모양.
    /// </summary>
    public sealed class MouseTrail
    {
        private const int Capacity = 56;
        private const float SpawnDistance = 22f; // 화면 높이 540 기준 픽셀. 이만큼 움직일 때마다 하나 생긴다.
        private const int MaxSpawnPerFrame = 2;
        private const float Lifetime = 0.65f;

        // 금빛(시작 빛), 크림, 하늘, 분홍. 어두운 우주 배경에서 부드럽게 빛나도록 파스텔로 잡았다.
        private static readonly Color[] Palette =
        {
            new(1f, 0.86f, 0.45f),
            new(1f, 0.97f, 0.88f),
            new(0.62f, 0.88f, 1f),
            new(1f, 0.66f, 0.80f),
        };

        private readonly float[] _x = new float[Capacity];
        private readonly float[] _y = new float[Capacity];
        private readonly float[] _vx = new float[Capacity];
        private readonly float[] _vy = new float[Capacity];
        private readonly float[] _age = new float[Capacity];
        private readonly float[] _phase = new float[Capacity];
        private readonly int[] _color = new int[Capacity];
        private readonly bool[] _cross = new bool[Capacity];
        private readonly bool[] _alive = new bool[Capacity];

        private Vector2 _lastPosition;
        private bool _hasLast;
        private float _carry;

        /// <summary>마우스 위치를 읽어 새 반짝임을 만들고 있는 것들을 움직인다. 화면 좌표는 위가 0 인 GUI 좌표다.</summary>
        public void Update(Mouse mouse, float deltaTime)
        {
            float u = Scale();
            if (mouse != null)
            {
                Vector2 raw = mouse.position.ReadValue();
                var position = new Vector2(raw.x, Screen.height - raw.y);
                if (_hasLast)
                {
                    _carry += Vector2.Distance(position, _lastPosition);
                    int spawned = 0;
                    while (_carry >= SpawnDistance * u && spawned < MaxSpawnPerFrame)
                    {
                        _carry -= SpawnDistance * u;
                        Spawn(Vector2.Lerp(_lastPosition, position, Random.value), u);
                        spawned++;
                    }

                    if (spawned == MaxSpawnPerFrame)
                    {
                        _carry = 0f;
                    }
                }

                _lastPosition = position;
                _hasLast = true;
            }

            for (int i = 0; i < Capacity; i++)
            {
                if (!_alive[i])
                {
                    continue;
                }

                _age[i] += deltaTime;
                if (_age[i] >= Lifetime)
                {
                    _alive[i] = false;
                    continue;
                }

                // 가볍게 떠오르며 좌우로 살랑인다(가라앉지 않는다).
                _vy[i] -= 8f * u * deltaTime;
                _x[i] += (_vx[i] + (Mathf.Sin((_age[i] * 5f) + _phase[i]) * 6f * u)) * deltaTime;
                _y[i] += _vy[i] * deltaTime;
            }
        }

        /// <summary>OnGUI 의 Repaint 에서 부른다. 도트 위치는 배율 단위로 맞춰 픽셀 느낌을 지킨다.</summary>
        public void Draw()
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            float u = Scale() * 2f; // 반짝이 한 점의 크기(HUD 한 도트의 두 배)
            Color keep = GUI.color;
            for (int i = 0; i < Capacity; i++)
            {
                if (!_alive[i])
                {
                    continue;
                }

                float t = _age[i] / Lifetime;
                // 깜박임: 빠르게 밝았다 어두워지고, 끝으로 갈수록 옅어진다.
                float twinkle = 0.65f + (0.35f * Mathf.Sin((_age[i] * 22f) + _phase[i]));
                float alpha = (1f - (t * t)) * twinkle * 0.55f;
                float cx = Mathf.Round(_x[i] / u) * u;
                float cy = Mathf.Round(_y[i] / u) * u;
                Color color = Palette[_color[i]];

                // 빛무리: 크고 옅은 정사각형.
                int halo = _cross[i] ? 5 : 3;
                color.a = alpha * 0.10f;
                GUI.color = color;
                float haloSide = halo * u;
                GUI.DrawTexture(new Rect(cx - (haloSide * 0.5f), cy - (haloSide * 0.5f), haloSide, haloSide), Texture2D.whiteTexture);

                color.a = alpha;
                GUI.color = color;
                DrawDot(cx, cy, u);
                if (_cross[i] && t < 0.8f)
                {
                    // 십자 반짝이: 가운데 점 + 네 방향 한 칸씩.
                    DrawDot(cx - u, cy, u);
                    DrawDot(cx + u, cy, u);
                    DrawDot(cx, cy - u, u);
                    DrawDot(cx, cy + u, u);
                }
            }

            GUI.color = keep;
        }

        private static void DrawDot(float x, float y, float u)
        {
            GUI.DrawTexture(new Rect(x - (u * 0.5f), y - (u * 0.5f), u, u), Texture2D.whiteTexture);
        }

        private static float Scale()
        {
            return Mathf.Max(1f, Mathf.Round(Screen.height / 540f));
        }

        private void Spawn(Vector2 position, float u)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (_alive[i])
                {
                    continue;
                }

                _alive[i] = true;
                _age[i] = 0f;
                _x[i] = position.x + (Random.Range(-4f, 4f) * u);
                _y[i] = position.y + (Random.Range(-4f, 4f) * u);
                _vx[i] = Random.Range(-10f, 10f) * u;
                _vy[i] = Random.Range(-26f, -10f) * u; // 위로 떠오른다.
                _phase[i] = Random.value * 6.2832f;
                _color[i] = Random.Range(0, Palette.Length);
                _cross[i] = Random.value < 0.15f;
                return;
            }
        }
    }
}
