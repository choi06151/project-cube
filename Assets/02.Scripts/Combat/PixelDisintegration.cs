using System.Collections.Generic;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 모든 적이 소멸할 때 쓰는 공통 효과: 몸이 네모난 도트 조각으로 양자화되어 위쪽부터 흩어지고,
    /// 땅에 떨어져 쌓인 뒤 단계적으로 작아지며 가루가 되어 사라진다.
    /// 시간은 호출하는 쪽이 준 "죽은 뒤 경과 시간"만 쓰는 닫힌 식이라 프레임 간격과 무관하다.
    /// 외형은 도트 비트맵만 넘기면 되므로 2D 시트·3D 복셀 어느 쪽이든 같은 모습이 된다.
    /// </summary>
    public sealed class PixelDisintegration
    {
        // PROVISIONAL(확정 아님): 모든 시간·속도·크기는 시험값이다.
        private const float QuantizeSeconds = 0.16f;
        private const float ReleaseSpread = 0.45f;
        private const float Gravity = 16f;
        private const float RestMinimum = 0.45f;
        private const float RestSpread = 0.45f;
        private const float DustSeconds = 0.55f;
        private const int DustSteps = 4;
        // PROVISIONAL(확정 아님): 모든 적에 공통으로 쓰는 중성 회색 조각 색.
        private static readonly Color FragmentColor = new(0.71f, 0.71f, 0.70f);
        private static readonly Color DustColor = new(0.86f, 0.82f, 0.72f);

        private static Sprite _square;

        private readonly List<Piece> _pieces = new();
        private Transform _root;
        private float _totalSeconds;

        /// <summary>효과가 시작되어 조각이 남아 있는가.</summary>
        public bool Active => _pieces.Count > 0;

        /// <summary>효과 전체 길이(초). <see cref="Active"/> 일 때만 의미가 있다.</summary>
        public float TotalSeconds => _totalSeconds;

        /// <summary>스프라이트 한 장의 픽셀을 읽는다(읽기 불가 텍스처도 된다).</summary>
        public static Color[] ReadSprite(Sprite sprite, out int width, out int height)
        {
            Rect rect = sprite.rect;
            int x = Mathf.RoundToInt(rect.x);
            int y = Mathf.RoundToInt(rect.y);
            width = Mathf.RoundToInt(rect.width);
            height = Mathf.RoundToInt(rect.height);
            Texture2D texture = sprite.texture;
            if (texture.isReadable)
            {
                return texture.GetPixels(x, y, width, height);
            }

            RenderTexture previous = RenderTexture.active;
            RenderTexture temporary = RenderTexture.GetTemporary(
                texture.width, texture.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(texture, temporary);
            RenderTexture.active = temporary;
            var copy = new Texture2D(width, height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(x, y, width, height), 0, 0);
            copy.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(temporary);
            Color[] pixels = copy.GetPixels();
            Object.Destroy(copy);
            return pixels;
        }

        /// <summary>
        /// 조각을 만들고 시작한다. <paramref name="pixels"/> 는 아래 줄부터 가로로 채운 RGBA 비트맵,
        /// <paramref name="pivotPixels"/> 는 비트맵 안에서 <paramref name="pivotWorld"/> 에 놓일 점이다.
        /// </summary>
        public void Begin(
            Transform parent, Color[] pixels, int width, int height, int blockPixels, float pixelsPerUnit,
            Vector2 pivotPixels, Vector3 pivotWorld, Quaternion view, Vector3 viewOffset, float groundY, int seed)
        {
            Clear();
            _root = new GameObject("Disintegration").transform;
            _root.SetParent(parent, false);

            float size = blockPixels / pixelsPerUnit;
            Vector3 right = view * Vector3.right;
            Vector3 up = view * Vector3.up;
            Vector3 flatOffset = new(viewOffset.x, 0f, viewOffset.z);
            var random = new System.Random(seed);
            float longest = 0f;

            for (int by = 0; by + blockPixels <= height; by += blockPixels)
            {
                for (int bx = 0; bx + blockPixels <= width; bx += blockPixels)
                {
                    if (!TryReadOccupied(pixels, width, bx, by, blockPixels))
                    {
                        continue;
                    }

                    float local = ((bx + blockPixels * 0.5f) - pivotPixels.x) / pixelsPerUnit;
                    float lift = ((by + blockPixels * 0.5f) - pivotPixels.y) / pixelsPerUnit;
                    Vector3 start = pivotWorld + right * local + up * lift + viewOffset;
                    float topness = Mathf.Clamp01((by + blockPixels * 0.5f) / height);

                    // 위쪽 조각부터 떨어져 나가, 몸이 위에서부터 풀려 내려가는 모양이 된다.
                    float delay = QuantizeSeconds + (1f - topness) * ReleaseSpread + (float)random.NextDouble() * 0.08f;
                    Vector3 outward = new(start.x - pivotWorld.x - flatOffset.x, 0f, start.z - pivotWorld.z - flatOffset.z);
                    outward = outward.sqrMagnitude > 0.0001f ? outward.normalized : Vector3.zero;
                    float spread = 0.25f + (float)random.NextDouble() * 0.9f;
                    var velocity = new Vector3(
                        outward.x * spread + ((float)random.NextDouble() - 0.5f) * 0.5f,
                        0.3f + (float)random.NextDouble() * 1.4f,
                        outward.z * spread + ((float)random.NextDouble() - 0.5f) * 0.5f);

                    // 떨어진 자리에서 드문드문 한 칸 높이로 쌓여 가루 더미처럼 보인다.
                    float landY = groundY + size * 0.5f + (random.NextDouble() < 0.22 ? size : 0f);
                    float fall = start.y > landY
                        ? (velocity.y + Mathf.Sqrt(velocity.y * velocity.y + 2f * Gravity * (start.y - landY))) / Gravity
                        : 0f;
                    float rest = RestMinimum + (float)random.NextDouble() * RestSpread;
                    var piece = new Piece
                    {
                        Start = start,
                        FlatOffset = flatOffset,
                        Velocity = velocity,
                        Color = FragmentColor,
                        Delay = delay,
                        Fall = fall,
                        LandY = landY,
                        DustStart = delay + fall + rest,
                        Drift = ((float)random.NextDouble() - 0.5f) * 0.3f,
                        Size = size,
                        Renderer = CreatePiece(size),
                    };
                    _pieces.Add(piece);
                    longest = Mathf.Max(longest, piece.DustStart + DustSeconds);
                }
            }

            _totalSeconds = longest;
        }

        /// <summary>죽은 뒤 <paramref name="seconds"/> 초 시점의 모습으로 조각을 놓는다.</summary>
        public void Render(float seconds, Camera camera)
        {
            Quaternion view = camera.transform.rotation;
            foreach (Piece piece in _pieces)
            {
                float flight = Mathf.Clamp(seconds - piece.Delay, 0f, piece.Fall);
                float landed = piece.Fall > 0f ? flight / piece.Fall : 1f;
                Vector3 position = piece.Start + new Vector3(piece.Velocity.x, 0f, piece.Velocity.z) * flight;
                position -= piece.FlatOffset * landed;
                position.y = flight >= piece.Fall
                    ? piece.LandY
                    : piece.Start.y + piece.Velocity.y * flight - 0.5f * Gravity * flight * flight;

                Color color = piece.Color;
                float scale = 1f;
                float dust = Mathf.Clamp01((seconds - piece.DustStart) / DustSeconds);
                if (seconds >= piece.DustStart + DustSeconds)
                {
                    piece.Renderer.enabled = false;
                    continue;
                }

                if (dust > 0f)
                {
                    // 가루: 칸 단위로 줄어들고 색이 바래며 살짝 떠올라 흩어진다.
                    scale = 1f - Mathf.Floor(dust * DustSteps) / DustSteps;
                    color = Color.Lerp(piece.Color, DustColor, Mathf.Min(1f, dust * 2f));
                    color.a = 1f - dust * dust;
                    position += new Vector3(piece.Drift * dust, 0.18f * dust, 0f);
                }

                if (seconds < QuantizeSeconds)
                {
                    // 양자화되는 순간: 흰빛으로 번쩍였다가 조각 색으로 돌아온다.
                    color = Color.Lerp(Color.white, color, seconds / QuantizeSeconds);
                }

                piece.Renderer.enabled = true;
                piece.Renderer.color = color;
                Transform t = piece.Renderer.transform;
                t.SetPositionAndRotation(position, view);
                t.localScale = Vector3.one * (piece.Size * scale);
                piece.Renderer.sortingOrder = GroundSorting.Order(position, camera);
            }
        }

        /// <summary>죽은 뒤 <paramref name="seconds"/> 초에 효과가 모두 끝났는가.</summary>
        public bool IsFinished(float seconds) => Active && seconds >= _totalSeconds;

        /// <summary>조각을 모두 지운다(다시 태어날 때).</summary>
        public void Clear()
        {
            _pieces.Clear();
            _totalSeconds = 0f;
            if (_root != null)
            {
                Object.Destroy(_root.gameObject);
                _root = null;
            }
        }

        private SpriteRenderer CreatePiece(float size)
        {
            if (_square == null)
            {
                var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();
                _square = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            }

            var go = new GameObject("Piece");
            go.transform.SetParent(_root, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = _square;
            go.transform.localScale = Vector3.one * size;
            return renderer;
        }

        // 칸 안에서 보이는 픽셀이 절반 넘을 때만 조각으로 만들고, 색은 평균을 8단계로 거칠게 줄인다(양자화).
        private static bool TryReadOccupied(Color[] pixels, int width, int x, int y, int block)
        {
            int count = 0;
            for (int dy = 0; dy < block; dy++)
            {
                for (int dx = 0; dx < block; dx++)
                {
                    Color pixel = pixels[(y + dy) * width + x + dx];
                    if (pixel.a > 0.5f)
                    {
                        count++;
                    }
                }
            }

            if (count * 2 < block * block)
            {
                return false;
            }

            return true;
        }

        private sealed class Piece
        {
            public Vector3 Start;
            public Vector3 FlatOffset;
            public Vector3 Velocity;
            public Color Color;
            public float Delay;
            public float Fall;
            public float LandY;
            public float DustStart;
            public float Drift;
            public float Size;
            public SpriteRenderer Renderer;
        }
    }
}
