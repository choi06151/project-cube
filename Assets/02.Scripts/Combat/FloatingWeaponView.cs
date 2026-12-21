using System;
using CUBE.Player;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 부유 무기 표시. 무기별로 구워 둔 아틀라스(몸동작·무기·이펙트·그림자)를 겹쳐 그린다.
    /// 입력과 판정은 갖지 않는다. PROVISIONAL(확정 아님).
    /// </summary>
    public sealed partial class FloatingWeaponView : MonoBehaviour
    {
        private const string ShaderResource = "Weapons/FloatingWeaponSprite";

        // 몸 시트(66도트 칸)와 같은 도트 크기.
        public const float PixelsPerUnit = 28f * 66f / PlayerSheet.FrameSize;
        private const float ShadowAlpha = 0.4f;

        // 카메라 쪽으로 당기는 거리(월드). 음수는 몸 너머. 화면 위치·크기는 유지한 채 깊이만 바꾼다.
        private const float ShadowDepth = 0.15f;
        private const float AfterDepth = -0.15f;
        private const float BackDepth = -0.1f;
        private const float BehindWeaponDepth = -0.06f;
        private const float WeaponDepth = 0.3f;
        private const float FrontDepth = 3f;

        // PROVISIONAL(확정 아님): 대기 검의 부유. 삼면 코어(PlayerCoreView)와 같은 빠르기·지연을 쓰고 위상만 어긋나게 한다.
        private const float BobPixels = 2.2f;
        private const float BobSpeed = 2.2f;
        private const float DriftPixels = 1.4f;
        private const float DriftSpeed = 1.3f;
        private const float FloatPhase = 2f;
        private const float FollowSeconds = 0.14f;
        private const float SettleSeconds = 0.04f;
        private const float SnapDistance = 2f;
        private Vector3 _float;
        private Vector3 _floatVelocity;
        private Vector3 _lastBody;
        private Vector3 _drag;
        private bool _floating;

        private Data _data;
        private Sprite[] _layers;
        private Sprite[] _bodies;
        private Material _material;
        private SpriteRenderer _shadow;
        private SpriteRenderer _after;
        private SpriteRenderer _back;
        private SpriteRenderer _weapon;
        private readonly SpriteRenderer[] _glow = new SpriteRenderer[4];
        private Material _glowMaterial;
        private SpriteRenderer _front;
        private WeaponAuraView _aura;

        /// <summary>무기의 동작 값. <see cref="Load"/> 가 성공한 뒤에만 있다.</summary>
        public WeaponMotionData Motion => _data?.motion;

        /// <summary>자원을 읽었는가. 처음 부를 때 만든다.</summary>
        /// <param name="key">무기 자원 폴더 이름(Resources/Weapons 아래).</param>
        public bool Load(string key)
        {
            if (_data != null)
            {
                return true;
            }

            var atlas = Resources.Load<Texture2D>($"Weapons/{key}/atlas");
            var json = Resources.Load<TextAsset>($"Weapons/{key}/motion");
            var shader = Resources.Load<Shader>(ShaderResource);
            if (atlas == null || json == null || shader == null)
            {
                Debug.LogError($"부유 무기 자원을 찾지 못했습니다: Weapons/{key}");
                return false;
            }

            _data = JsonUtility.FromJson<Data>(json.text);
            _layers = new Sprite[_data.rects.Length];
            _bodies = new Sprite[_data.rects.Length];
            foreach (Clip clip in _data.clips)
            {
                foreach (Frame frame in clip.frames)
                {
                    Cut(atlas, frame.shadow);
                    Cut(atlas, frame.after);
                    Cut(atlas, frame.back);
                    Cut(atlas, frame.weapon);
                    Cut(atlas, frame.front);
                    CutBody(atlas, frame.body);
                }
            }

            CutEffects(atlas);

            _material = new Material(shader);
            _shadow = CreateLayer("WeaponShadow", null);
            _shadow.color = new Color(1f, 1f, 1f, ShadowAlpha);
            _after = CreateLayer("WeaponAfter", _material);
            _back = CreateLayer("WeaponBack", _material);
            _weapon = CreateLayer("WeaponWeapon", _material);
            _glowMaterial = new Material(shader);
            _glowMaterial.SetFloat("_Solid", 1f);
            for (int i = 0; i < _glow.Length; i++)
            {
                _glow[i] = CreateLayer("WeaponGlow", _glowMaterial);
            }

            _front = CreateLayer("WeaponFront", _material);
            _aura = gameObject.AddComponent<WeaponAuraView>();
            _aura.Configure(_material, PixelsPerUnit);
            return true;
        }

        /// <summary>주무기 칸에 보일 검 그림(남쪽 대기 첫 프레임의 검). <see cref="Load"/> 전이거나 없으면 null.</summary>
        public Sprite Icon
        {
            get
            {
                Clip idle = _data == null ? null : Find("Idle", 6);
                Piece weapon = idle == null ? default : idle.frames[0].weapon;
                return weapon.Exists ? _layers[weapon.i] : null;
            }
        }

        // EightWay 순서(오른쪽부터 반시계)와 내보내기 스크립트의 방향 이름을 맞춘다.
        private static readonly string[] Directions = { "E", "NE", "N", "NW", "W", "SW", "S", "SE" };

        /// <summary>동작의 한 방향 클립. 없으면 null.</summary>
        public Clip Find(string clipName, int octant)
        {
            string direction = Directions[((octant % EightWay.Count) + EightWay.Count) % EightWay.Count];
            foreach (Clip clip in _data.clips)
            {
                if (clip.name == clipName && clip.direction == direction)
                {
                    return clip;
                }
            }

            return null;
        }

        /// <summary>플레이어 스프라이트를 배치한 뒤에 호출한다. 몸동작이 있는 프레임이면 몸 그림도 바꾼다.</summary>
        /// <param name="idleIndex">대기 클립이면 프레임 번호, 동작 중이면 -1. 대기 때만 검이 늦게 따라오며 떠다닌다.</param>
        public void Render(Frame frame, SpriteRenderer body, Camera camera, int idleIndex, WeaponPower power)
        {
            if (frame.body.Exists)
            {
                body.sprite = _bodies[frame.body.i];
            }

            Vector3 drift = Float(frame, body, camera, idleIndex);
            Show(_shadow, frame.shadow, body, camera, ShadowDepth, drift);
            Show(_after, frame.after, body, camera, AfterDepth, Vector3.zero);
            Show(_back, frame.back, body, camera, BackDepth, drift);
            // 치기 직전에는 떠오르며 잘게 떨고, 친 뒤에는 겨눈 쪽으로 출렁인다. 검만 움직인다.
            var shake = new Vector2(Mathf.Sign(Mathf.Sin(Time.time * 90f)), Mathf.Sign(Mathf.Cos(Time.time * 70f)));
            Vector2 extra = (power.Aim * power.Wobble) + (shake * (0.6f * power.Tension)) + new Vector2(0f, 4f * power.Tension);
            float unit = body.transform.lossyScale.x / PixelsPerUnit;
            Vector3 moved = drift + (camera.transform.rotation * (Vector3)(extra * unit));
            Show(_weapon, frame.weapon, body, camera, frame.behind ? BehindWeaponDepth : WeaponDepth, moved);
            Show(_front, frame.front, body, camera, FrontDepth, drift);
            ShowGlow(frame, body, camera, power, moved, unit);
            DrawAura(frame, body, camera, power, moved, unit);
        }

        // 검의 행동이 커진 순간인가. 복귀 프레임(약한 줄)과 대기는 아니다.
        private static bool IsActing(WeaponPower power) => power.Thread > 0.5f || power.Tension > 0f || power.Snap > 0.4f;

        // 대기·걷기 몸에는 손 자리 자료가 없어 방향으로 고른다.
        private Vector2 RestHand(Vector2 aim)
        {
            WeaponMotionData.Point point = _data.motion.restHands[EightWay.Index(aim.x, aim.y, 6)];
            return new Vector2(point.x, point.y);
        }

        // 검을 단색으로 1도트 밀어 네 번 뒤에 깔면 테두리에 기운이 씌워진 것처럼 보인다.
        // 평소에는 없고 검이 크게 움직일 때(휘두르기·모으기)만 씌운다. 치는 순간에는 밝은색으로 두꺼워진다.
        private void ShowGlow(Frame frame, SpriteRenderer body, Camera camera, WeaponPower power, Vector3 moved, float unit)
        {
            if (_data.motion.ownGlow || !IsActing(power))
            {
                foreach (SpriteRenderer glow in _glow)
                {
                    glow.enabled = false;
                }

                return;
            }

            Color32 colour = power.Snap > 0.4f ? power.Light : power.Mid;
            float reach = power.Snap > 0.4f || Mathf.Repeat(Time.time * 2f, 1f) > 0.7f ? 2f : 1f;
            float depth = (frame.behind ? BehindWeaponDepth : WeaponDepth) - 0.02f;
            for (int i = 0; i < _glow.Length; i++)
            {
                var step = new Vector3(i == 0 ? reach : i == 1 ? -reach : 0f, i == 2 ? reach : i == 3 ? -reach : 0f, 0f);
                Show(_glow[i], frame.weapon, body, camera, depth, moved + (camera.transform.rotation * (step * unit)));
                _glow[i].color = (Color)colour * body.color;
            }
        }

        private void DrawAura(Frame frame, SpriteRenderer body, Camera camera, WeaponPower power, Vector3 moved, float unit)
        {
            bool acting = IsActing(power);
            Vector2 sword = Vector2.zero;
            if (frame.weapon.Exists)
            {
                Rect size = _data.rects[frame.weapon.i].ToRect();
                Vector3 offset = Quaternion.Inverse(camera.transform.rotation) * moved;
                sword = new Vector2(frame.weapon.x + (size.width * 0.5f), frame.weapon.y + (size.height * 0.5f))
                    + ((Vector2)offset / unit);
            }
            else
            {
                power.Thread = 0f;
                power.Tension = 0f;
            }

            // 공격 프레임은 내보낸 손 자리를 쓴다. 대기·걷기 몸에는 그 자료가 없어 방향으로 고른다.
            Vector2 hand = frame.hand ? new Vector2(frame.handX, frame.handY) : RestHand(power.Aim);
            _aura.Draw(power, hand, sword, frame.behind, acting, body, camera);
        }

        // 구운 자리에서 얼마나 벗어나 그릴지(월드). 자리를 부드럽게 따라가므로 걸으면 뒤따라오고 방향을 돌면 미끄러져 옮겨 간다.
        private Vector3 Float(Frame frame, SpriteRenderer body, Camera camera, int idleIndex)
        {
            if (idleIndex < 0 || !frame.weapon.Exists)
            {
                // 공격을 시작할 때 뒤처져 있던 만큼은 짧게 당겨 온다.
                _floating = false;
                _drag *= Mathf.Exp(-Time.deltaTime / SettleSeconds);
                return _drag;
            }

            float unit = body.transform.lossyScale.x / PixelsPerUnit;
            Quaternion view = camera.transform.rotation;
            Rect size = _data.rects[frame.weapon.i].ToRect();
            var centre = new Vector3(frame.weapon.x + (size.width * 0.5f), frame.weapon.y + (size.height * 0.5f), 0f);
            Vector3 origin =body.transform.position + (view * (centre * unit));
            // 좌우 거리는 구운 자리 대신 삼면 코어와 같게 둔다(어느 쪽인지는 구운 자리를 따른다).
            float rest = _data.motion.restPixels > 0f ? _data.motion.restPixels : PlayerCoreView.RestDistance * PixelsPerUnit;
            centre.x = Mathf.Sign(centre.x) * rest;
            Vector3 target = body.transform.position + (view * (centre * unit));
            if (!_floating || (target - _float).sqrMagnitude > SnapDistance * SnapDistance)
            {
                _float = origin + _drag;
                _floatVelocity = Vector3.zero;
                _floating = true;
                _lastBody = body.transform.position;
            }

            if (Time.deltaTime > 0f)
            {
                _float += (body.transform.position - _lastBody) * PlayerCoreView.CarryRatio;
                _lastBody = body.transform.position;
                _float = Vector3.SmoothDamp(_float, target, ref _floatVelocity, FollowSeconds);
            }

            // 구운 그림에 든 계단식 오르내림(내보내기 스크립트의 I())을 지우고 코어처럼 연속으로 흔든다.
            int baked = idleIndex % 8 is 2 or 6 ? 1 : idleIndex % 8 is 3 or 4 or 5 ? 2 : 0;
            float time = Time.time + FloatPhase;
            var sway = new Vector3(Mathf.Sin(time * DriftSpeed) * DriftPixels, (Mathf.Sin(time * BobSpeed) * BobPixels) - (baked * 2), 0f);
            _drag = (_float - origin) + (view * (sway * unit));
            return _drag;
        }

        /// <summary>검과 이펙트를 감춘다.</summary>
        public void Hide()
        {
            if (_data == null)
            {
                return;
            }

            _floating = false;
            _drag = Vector3.zero;
            _aura.Hide();
            _shadow.enabled = false;
            _after.enabled = false;
            _back.enabled = false;
            _weapon.enabled = false;
            foreach (SpriteRenderer glow in _glow)
            {
                glow.enabled = false;
            }

            _front.enabled = false;
        }

        private void Show(SpriteRenderer layer, Piece piece, SpriteRenderer body, Camera camera, float depth, Vector3 drift) =>
            Show(layer, piece, body.transform.position, body, camera, depth, drift);

        // anchor 는 조각 좌표의 원점(발밑). 크기·정렬·색은 몸을 따른다.
        private void Show(SpriteRenderer layer, Piece piece, Vector3 anchor, SpriteRenderer body, Camera camera, float depth, Vector3 drift)
        {
            layer.enabled = piece.Exists;
            if (!piece.Exists)
            {
                return;
            }

            float scale = body.transform.lossyScale.x;
            Quaternion view = camera.transform.rotation;
            Vector3 at = anchor + (view * (new Vector3(piece.x, piece.y, 0f) * (scale / PixelsPerUnit))) + drift;
            Vector3 eye = camera.transform.position;
            float distance = Vector3.Dot(at - eye, camera.transform.forward);
            float ratio = camera.orthographic || distance <= depth ? 1f : 1f - (depth / distance);
            Vector3 position = camera.orthographic ? at - (camera.transform.forward * depth) : eye + ((at - eye) * ratio);

            layer.sprite = _layers[piece.i];
            layer.sortingOrder = body.sortingOrder + (depth < 0f ? -1 : 1);
            if (layer != _shadow)
            {
                layer.color = body.color;
            }

            layer.transform.SetPositionAndRotation(position, view);
            layer.transform.localScale = Vector3.one * (scale * ratio / transform.lossyScale.x);
        }

        private SpriteRenderer CreateLayer(string layerName, Material material)
        {
            var child = new GameObject(layerName);
            child.transform.SetParent(transform, false);
            var layer = child.AddComponent<SpriteRenderer>();
            if (material != null)
            {
                layer.sharedMaterial = material;
            }

            layer.enabled = false;
            return layer;
        }

        private void Cut(Texture2D atlas, Piece piece)
        {
            if (piece.Exists && _layers[piece.i] == null)
            {
                _layers[piece.i] = Sprite.Create(
                    atlas, _data.rects[piece.i].ToRect(), Vector2.zero, PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
        }

        // 몸 그림은 발밑을 피벗으로 잡아 플레이어 렌더러에 그대로 끼운다.
        private void CutBody(Texture2D atlas, Piece piece)
        {
            if (!piece.Exists || _bodies[piece.i] != null)
            {
                return;
            }

            Rect rect = _data.rects[piece.i].ToRect();
            var pivot = new Vector2(-piece.x / rect.width, -piece.y / rect.height);
            _bodies[piece.i] = Sprite.Create(atlas, rect, pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        private void OnDestroy()
        {
            Destroy(_material);
            Destroy(_glowMaterial);
            if (_data == null)
            {
                return;
            }

            foreach (Sprite sprite in _layers)
            {
                Destroy(sprite);
            }

            foreach (Sprite sprite in _bodies)
            {
                Destroy(sprite);
            }
        }

        // JsonUtility 는 필드 이름을 그대로 읽으므로 내보내기 스크립트(export_game.py)의 키와 같게 둔다.
        [Serializable]
        private sealed class Data
        {
            public WeaponMotionData motion;
            public Area[] rects;
            public Clip[] clips;
            public Effect[] effects;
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

        /// <summary>한 방향의 동작.</summary>
        [Serializable]
        public sealed class Clip
        {
            public string name;
            public string direction;
            public Frame[] frames;
        }

        /// <summary>한 프레임. 조각 좌표는 몸 발밑 기준 도트(위가 +).</summary>
        [Serializable]
        public sealed class Frame
        {
            public int ms;
            public int shake;
            public bool behind;
            public float rootX;
            public float rootY;
            public Piece shadow;
            public Piece after;
            public Piece back;
            public Piece weapon;
            public Piece front;
            public Piece body;
            public bool hand;
            public int handX;
            public int handY;
            /// <summary>이 프레임에 들어갈 때 생기는 효과 번호.</summary>
            public int[] spawns;
        }

        /// <summary>아틀라스 조각 하나.</summary>
        [Serializable]
        public struct Piece
        {
            public int i;
            public int x;
            public int y;
            public bool on;

            public bool Exists => on;
        }
    }
}
