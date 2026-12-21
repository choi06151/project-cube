using System.Collections.Generic;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 구워 둔 시트(Resources/Fx)를 한 칸씩 넘겨 한 번 그리는 효과. 어디에 언제 낼지는 부르는 쪽이 정한다.
    /// 그림은 부유 무기와 같은 도트 크기로 그리고 지형에 가려지지 않는다. PROVISIONAL(확정 아님): 시트·크기·높이 모두 시험값.
    /// </summary>
    public sealed class SheetFxView : MonoBehaviour
    {
        private const string ShaderResource = "Weapons/FloatingWeaponSprite";
        private const int Columns = 5;
        // 무기 궤적(2439)과 몸(2440)·검(2441) 뒤에 그려 맨 위에 보이게 한다.
        private const int RenderQueue = 2445;
        private const int MaxPlaying = 32;

        /// <summary>벤 적 자리에 한 번 터지는 금빛 타격(터지는 중심 기준).</summary>
        public static readonly Sheet HitSpark = new("Fx/HitSparkGold", 216, 136, 19, 84, 106);

        private const float FramesPerSecond = 30f;

        private readonly List<Handle> _playing = new();
        private readonly Stack<SpriteRenderer> _idle = new();
        private readonly Dictionary<string, Sprite[]> _frames = new();
        private Material _material;

        /// <summary>시트 규격. 터지는 중심은 칸의 위에서 센 도트 좌표다.</summary>
        public readonly struct Sheet
        {
            public readonly string Resource;
            public readonly int FrameWidth;
            public readonly int FrameHeight;
            public readonly int Count;
            public readonly int PivotX;
            public readonly int PivotYFromTop;

            public Sheet(string resource, int frameWidth, int frameHeight, int count, int pivotX, int pivotYFromTop)
            {
                Resource = resource;
                FrameWidth = frameWidth;
                FrameHeight = frameHeight;
                Count = count;
                PivotX = pivotX;
                PivotYFromTop = pivotYFromTop;
            }
        }

        /// <summary>틀어 둔 효과 하나. 자리와 돌림은 틀어 두는 동안 바꿀 수 있다.</summary>
        public sealed class Handle
        {
            internal Sheet Sheet;
            internal SpriteRenderer Renderer;
            internal float Age;

            /// <summary>월드 자리.</summary>
            public Vector3 Position;

            /// <summary>화면 안에서 돌리는 각도(도). 시트의 오른쪽이 이 방향을 본다.</summary>
            public float Degrees;

            /// <summary>좌우를 뒤집는가.</summary>
            public bool Flip;
        }

        /// <summary>효과 하나를 건다.</summary>
        /// <param name="body">도트 크기와 그리기 순서를 빌려 올 주인공 몸.</param>
        /// <param name="delay">틀기 전에 기다릴 시간(초).</param>
        public Handle Spawn(Sheet sheet, Vector3 position, SpriteRenderer body, float degrees, bool flip, float delay = 0f)
        {
            Sprite[] frames = FramesOf(sheet);
            if (frames == null)
            {
                return null;
            }

            if (_playing.Count >= MaxPlaying)
            {
                Recycle(0);
            }

            SpriteRenderer layer = _idle.Count > 0 ? _idle.Pop() : CreateLayer();
            layer.sortingOrder = body.sortingOrder + 5;
            layer.transform.localScale = Vector3.one * (body.transform.lossyScale.x / transform.lossyScale.x);
            var handle = new Handle { Sheet = sheet, Renderer = layer, Age = -delay, Position = position, Degrees = degrees, Flip = flip };
            _playing.Add(handle);
            return handle;
        }

        /// <summary>효과를 한 번에 치운다(장면이 바뀔 때).</summary>
        public void Clear()
        {
            for (int i = _playing.Count - 1; i >= 0; i--)
            {
                Recycle(i);
            }
        }

        private void LateUpdate()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            for (int i = _playing.Count - 1; i >= 0; i--)
            {
                Handle play = _playing[i];
                play.Age += Time.deltaTime;
                int frame = (int)(play.Age * FramesPerSecond);
                if (frame >= play.Sheet.Count)
                {
                    Recycle(i);
                    continue;
                }

                SpriteRenderer layer = play.Renderer;
                layer.enabled = frame >= 0;
                if (frame < 0)
                {
                    continue;
                }

                layer.sprite = _frames[play.Sheet.Resource][frame];
                layer.flipX = play.Flip;
                layer.transform.SetPositionAndRotation(play.Position, camera.transform.rotation * Quaternion.Euler(0f, 0f, play.Degrees));
            }
        }

        private void OnDestroy()
        {
            if (_material != null)
            {
                Destroy(_material);
            }
        }

        private Sprite[] FramesOf(Sheet sheet)
        {
            if (_frames.TryGetValue(sheet.Resource, out Sprite[] cached))
            {
                return cached;
            }

            var texture = Resources.Load<Texture2D>(sheet.Resource);
            var shader = Resources.Load<Shader>(ShaderResource);
            if (texture == null || shader == null)
            {
                Debug.LogError($"효과 자원을 찾지 못했습니다: {sheet.Resource}");
                return null;
            }

            if (_material == null)
            {
                _material = new Material(shader) { renderQueue = RenderQueue };
                _material.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
            }

            var frames = new Sprite[sheet.Count];
            var pivot = new Vector2(sheet.PivotX / (float)sheet.FrameWidth, (sheet.FrameHeight - sheet.PivotYFromTop) / (float)sheet.FrameHeight);
            for (int i = 0; i < sheet.Count; i++)
            {
                int row = i / Columns;
                var rect = new Rect((i % Columns) * sheet.FrameWidth, texture.height - ((row + 1) * sheet.FrameHeight), sheet.FrameWidth, sheet.FrameHeight);
                frames[i] = Sprite.Create(texture, rect, pivot, FloatingWeaponView.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }

            _frames[sheet.Resource] = frames;
            return frames;
        }

        private void Recycle(int index)
        {
            SpriteRenderer layer = _playing[index].Renderer;
            layer.enabled = false;
            _idle.Push(layer);
            _playing.RemoveAt(index);
        }

        private SpriteRenderer CreateLayer()
        {
            var child = new GameObject("SheetFx");
            child.transform.SetParent(transform, false);
            var layer = child.AddComponent<SpriteRenderer>();
            layer.sharedMaterial = _material;
            layer.enabled = false;
            return layer;
        }
    }
}
