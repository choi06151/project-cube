using System;
using System.Collections.Generic;
using CUBE.Player;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 유물·공명 효과 그림. 구워 둔 시트(<see cref="Folder"/>)를 무기와 같은 도트 크기로 그린다. 무엇을 어디에 그릴지는 매 프레임 부르는 쪽이 정한다.
    /// PROVISIONAL(확정 아님).
    /// </summary>
    public sealed class RelicFxView : MonoBehaviour
    {
        private const string ShaderResource = "Weapons/FloatingWeaponSprite";
        private const int GroundQueue = 2438;
        private const int FrontQueue = 2445;
        private const float OctantDegrees = 45f;
        // 카메라 쪽으로 당겨 발밑 블록에 묻히지 않게 한다(월드).
        private const float StandDepth = 1.1f;
        // 앞에 선 큰 적의 몸보다도 카메라에 가깝다.
        private const float AboveDepth = 5f;
        // 그림자는 주인공보다 앞으로 나오지 않게 조금만 당긴다.
        private const float ShadowDepth = 0.15f;

        private readonly List<SpriteRenderer> _layers = new();
        private readonly Dictionary<string, Art> _arts = new();
        private Data _data;
        private Sprite[] _sprites;
        private Material _standing;
        private Material _ground;
        private Material _front;
        private Material _outline;
        private SpriteRenderer _body;
        private Camera _camera;
        private int _shown;

        /// <summary>시트가 있는 Resources 아래 폴더. 처음 그리기 전에 정한다.</summary>
        public string Folder { get; set; } = "Relics";

        /// <summary>도트 한 칸의 월드 크기. <see cref="Begin"/> 뒤에만 쓴다.</summary>
        public float Unit => _body.transform.lossyScale.x / FloatingWeaponView.PixelsPerUnit;

        /// <summary>이번 프레임을 시작한다. 자원이 없으면 false.</summary>
        /// <param name="body">도트 크기와 그리기 순서를 빌려 올 주인공 몸.</param>
        public bool Begin(SpriteRenderer body, Camera camera)
        {
            _body = body;
            _camera = camera;
            _shown = 0;
            return _data != null || Load();
        }

        /// <summary>그림 하나를 그린다. 되풀이하지 않는 그림이 끝났으면 아무것도 그리지 않는다.</summary>
        /// <param name="ground">그림의 원점이 놓일 땅.</param>
        /// <param name="direction">방향이 있는 그림이 바라볼 쪽(땅 위). 한 방향 그림은 왼쪽이면 <paramref name="flips"/> 일 때 뒤집는다.</param>
        /// <param name="offset">화면에서 옮길 거리(도트).</param>
        /// <param name="frame">0 이상이면 나이 대신 이 칸을 그린다.</param>
        /// <param name="above">터지는 순간처럼 큰 적의 몸 앞에 그려야 하는가.</param>
        public void Show(string name, Vector3 ground, float age, Vector3 direction = default, Vector2 offset = default, float scale = 1f, bool flips = false, int frame = -1, bool standing = false, bool above = false)
        {
            if (age < 0f || !_arts.TryGetValue(name, out Art art))
            {
                return;
            }

            if (frame < 0)
            {
                frame = (int)(age * art.fps);
                if (frame >= art.frames && !art.loop)
                {
                    return;
                }
            }

            Quaternion view = _camera.transform.rotation;
            var screen = new Vector2(Vector3.Dot(direction, view * Vector3.right), Vector3.Dot(direction, view * Vector3.up));
            int octant = 0;
            float turn = 0f;
            if (art.directions == EightWay.Count)
            {
                float heading = Mathf.Atan2(screen.y, screen.x) * Mathf.Rad2Deg;
                int nearest = Mathf.RoundToInt(heading / OctantDegrees);
                turn = heading - (nearest * OctantDegrees);
                octant = ((nearest % EightWay.Count) + EightWay.Count) % EightWay.Count;
            }

            Piece piece = art.pieces[(octant * art.frames) + (frame % art.frames)];
            if (piece.i < 0)
            {
                return;
            }

            // 조각의 피벗을 그림 원점에 맞춰 잘라 두어 뒤집기·돌리기·키우기가 모두 원점을 중심으로 된다.
            if (_sprites[piece.i] == null)
            {
                _sprites[piece.i] = Cut(piece);
            }

            SpriteRenderer layer = Next(art.ground ? _ground : standing ? _standing : _front);
            layer.sprite = _sprites[piece.i];
            layer.color = Color.white;
            layer.flipX = flips && screen.x < 0f;
            layer.sortingOrder = _body.sortingOrder + (art.ground ? -1 : 3);
            Place(layer, ground + (view * (Vector3)(offset * Unit)), view * Quaternion.Euler(0f, 0f, turn), _body.transform.lossyScale.x * scale, above ? AboveDepth : standing ? StandDepth : 0f);
        }

        /// <summary>두 자리를 잇는 광선. 한 토막 그림을 화면에서 재어 이어 붙인다.</summary>
        /// <param name="height">땅에서 띄울 높이(도트).</param>
        public void ShowBeam(string name, Vector3 from, Vector3 to, float height, float age)
        {
            if (!_arts.TryGetValue(name, out Art art))
            {
                return;
            }

            Piece piece = art.pieces[(int)(age * art.fps) % art.frames];
            _sprites[piece.i] ??= Cut(piece);
            Quaternion view = _camera.transform.rotation;
            Vector3 way = to - from;
            var screen = new Vector2(Vector3.Dot(way, view * Vector3.right), Vector3.Dot(way, view * Vector3.up));
            float length = _data.rects[piece.i].w * Unit;
            if (screen.magnitude < length)
            {
                return;
            }

            Quaternion turned = view * Quaternion.Euler(0f, 0f, Mathf.Atan2(screen.y, screen.x) * Mathf.Rad2Deg);
            float step = length / screen.magnitude;
            Vector3 lift = view * new Vector3(0f, height * Unit, 0f);
            for (float t = 0f; t < 1f; t += step)
            {
                // 마지막 토막은 끝을 넘지 않게 당겨 겹친다.
                SpriteRenderer layer = Next(_front);
                layer.sprite = _sprites[piece.i];
                layer.color = Color.white;
                layer.flipX = false;
                layer.sortingOrder = _body.sortingOrder + 2;
                Place(layer, from + (way * Mathf.Min(t, 1f - step)) + lift, turned, _body.transform.lossyScale.x, AboveDepth);
            }
        }

        /// <summary>쓰러진 적의 그림을 그림자 색으로 세운다.</summary>
        /// <param name="sprite">쓰러질 때의 그림.</param>
        /// <param name="scale">그 적의 월드 크기.</param>
        public void ShowShadow(Sprite sprite, Vector3 ground, bool flip, float scale, Color colour, Color outline)
        {
            if (sprite == null)
            {
                return;
            }

            // 어두운 적은 물들여도 보이지 않으므로 밝은 테두리를 두른다. 주인공보다 뒤에 두어 큰 그림자가 주인공을 가리지 않게 한다.
            Quaternion view = _camera.transform.rotation;
            float dot = scale / sprite.pixelsPerUnit;
            for (int i = 0; i < 4; i++)
            {
                var step = new Vector3(i == 0 ? dot : i == 1 ? -dot : 0f, i == 2 ? dot : i == 3 ? -dot : 0f, 0f);
                Figure(_outline, outline, ground + (view * step), ShadowDepth - 0.03f);
            }

            Figure(_standing, colour, ground, ShadowDepth);

            void Figure(Material material, Color tint, Vector3 at, float depth)
            {
                SpriteRenderer layer = Next(material);
                layer.sprite = sprite;
                layer.color = tint;
                layer.flipX = flip;
                layer.sortingOrder = _body.sortingOrder - 2;
                Place(layer, at, view, scale, depth);
            }
        }

        /// <summary>남은 그림 칸을 감춘다.</summary>
        public void End()
        {
            for (int i = _shown; i < _layers.Count; i++)
            {
                _layers[i].enabled = false;
            }
        }

        private void Place(SpriteRenderer layer, Vector3 at, Quaternion rotation, float scale, float depth)
        {
            float ratio = 1f;
            if (depth > 0f)
            {
                Transform eye = _camera.transform;
                float distance = Vector3.Dot(at - eye.position, eye.forward);
                ratio = _camera.orthographic || distance <= depth ? 1f : 1f - (depth / distance);
                at = _camera.orthographic ? at - (eye.forward * depth) : eye.position + ((at - eye.position) * ratio);
            }

            layer.transform.SetPositionAndRotation(at, rotation);
            layer.transform.localScale = Vector3.one * (scale * ratio / transform.lossyScale.x);
        }

        private Sprite Cut(Piece piece)
        {
            Rect rect = _data.rects[piece.i].ToRect();
            var pivot = new Vector2(-piece.x / rect.width, -piece.y / rect.height);
            return Sprite.Create(_data.atlas, rect, pivot, FloatingWeaponView.PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private SpriteRenderer Next(Material material)
        {
            if (_shown == _layers.Count)
            {
                var child = new GameObject("RelicFx");
                child.transform.SetParent(transform, false);
                _layers.Add(child.AddComponent<SpriteRenderer>());
            }

            SpriteRenderer layer = _layers[_shown++];
            layer.enabled = true;
            layer.sharedMaterial = material;
            return layer;
        }

        private bool Load()
        {
            var atlas = Resources.Load<Texture2D>($"{Folder}/atlas");
            var json = Resources.Load<TextAsset>($"{Folder}/effects");
            var shader = Resources.Load<Shader>(ShaderResource);
            if (atlas == null || json == null || shader == null)
            {
                Debug.LogError($"효과 자원을 찾지 못했습니다: {Folder}");
                enabled = false;
                return false;
            }

            _data = JsonUtility.FromJson<Data>(json.text);
            _data.atlas = atlas;
            _sprites = new Sprite[_data.rects.Length];
            foreach (Art art in _data.arts)
            {
                _arts.Add(art.name, art);
            }

            _standing = new Material(shader);
            _outline = new Material(shader);
            _outline.SetFloat("_Solid", 1f);
            _ground = Unhidden(shader, GroundQueue);
            _front = Unhidden(shader, FrontQueue);
            return true;
        }

        // 하늘에서 떨어지거나 크게 터지는 것은 지형에 잘리지 않아야 읽힌다.
        private static Material Unhidden(Shader shader, int queue)
        {
            var material = new Material(shader) { renderQueue = queue };
            material.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
            return material;
        }

        private void OnDestroy()
        {
            Destroy(_standing);
            Destroy(_ground);
            Destroy(_front);
            Destroy(_outline);
            foreach (Sprite sprite in _sprites ?? Array.Empty<Sprite>())
            {
                if (sprite != null)
                {
                    Destroy(sprite);
                }
            }
        }

        // JsonUtility 는 필드 이름을 그대로 읽으므로 production/art/relics/export.py 의 키와 같게 둔다.
        [Serializable]
        private sealed class Data
        {
            public Area[] rects;
            public Art[] arts;
            [NonSerialized] public Texture2D atlas;
        }

        [Serializable]
        private struct Area
        {
            public int x;
            public int y;
            public int w;
            public int h;

            public Rect ToRect() => new(x, y, w, h);
        }

        [Serializable]
        private sealed class Art
        {
            public string name;
            public int directions;
            public int frames;
            public float fps;
            public bool loop;
            public bool ground;
            public Piece[] pieces;
        }

        [Serializable]
        private struct Piece
        {
            public int i;
            public int x;
            public int y;
        }
    }
}
