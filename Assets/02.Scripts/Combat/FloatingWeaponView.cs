using System;
using System.Collections.Generic;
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
        // 검 궤적은 주인공 몸(AlphaTest-10)보다 먼저 그려야 뒤쪽 궤적이 몸을 덮지 않는다.
        private const int SlashQueue = 2439;

        // 카메라 쪽으로 당기는 거리(월드). 음수는 몸 너머. 화면 위치·크기는 유지한 채 깊이만 바꾼다.
        private const float ShadowDepth = 0.15f;
        private const float AfterDepth = -0.15f;
        private const float BackDepth = -0.1f;
        private const float BehindWeaponDepth = -0.06f;
        private const float WeaponDepth = 0.3f;
        private const float FrontDepth = 3f;

        // 그림 사이를 화면 주사율대로 잇는 한계. 이보다 크게 도는·뛰는 컷은 베는 순간이라 잇지 않는다.
        private const float MaxBlendTurn = 75f;
        private const float MaxBlendPixels = 110f;

        // 커진 무기의 그림이 벌어지는 중심(발밑 기준 도트). 몸 가운데다.
        private static readonly Vector2 GrowCentre = new(0f, 20f);

        private readonly WeaponFloat _floating = new();
        private readonly List<GameObject> _children = new();

        private Data _data;
        private Texture2D _atlas;
        private Sprite[] _layers;
        private Sprite[] _bodies;
        private Material _material;
        private Material _slashMaterial;
        private Material _weaponMaterial;
        private SpriteRenderer _shadow;
        private SpriteRenderer _after;
        private SpriteRenderer _back;
        private SpriteRenderer _weapon;
        private readonly SpriteRenderer[] _glow = new SpriteRenderer[4];
        private Material _glowMaterial;
        private SpriteRenderer _front;
        private WeaponAuraView _aura;

        /// <summary>무기와 궤적의 크기 배율(거인의 벨트). 몸은 그대로다.</summary>
        public float Grow { get; set; } = 1f;

        // 무기 본체는 제 크기만큼 다 벌리면 손에서 너무 멀어져 절반만 벌린다.
        private float WeaponSpread => (1f + Grow) * 0.5f;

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

            _atlas = atlas;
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

            foreach (ShotArt art in _data.shotArts ?? Array.Empty<ShotArt>())
            {
                foreach (Piece piece in art.pieces)
                {
                    Cut(atlas, piece);
                }
            }

            if (_data.hasIcon)
            {
                Cut(atlas, new Piece { i = _data.icon, on = true });
            }

            _material = new Material(shader);
            _shadow = CreateLayer("WeaponShadow", null);
            _shadow.color = new Color(1f, 1f, 1f, ShadowAlpha);
            _after = CreateLayer("WeaponAfter", _material);
            // 궤적은 화면을 향한 평면이라 앞의 블록이 뚫고 나오면 그 모양대로 잘린다. 깊이 검사 없이 그린다.
            _slashMaterial = new Material(shader) { renderQueue = SlashQueue };
            _slashMaterial.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.Always);
            _back = CreateLayer("WeaponBack", _slashMaterial);
            // 무기 본체 층만 플레이어 도트와 같은 군계 색·입체 조명을 받는다(배경과 따로 놀지 않게). 직검은 그림에 이미 담겨 있어 제외. PROVISIONAL(확정 아님).
            _weaponMaterial = new Material(shader);
            _weaponMaterial.SetFloat("_Lit", key == "ShadowDaggers" || key == "SunGreatsword" || _data.motion.lit ? 1f : 0f);
            _weapon = CreateLayer("WeaponWeapon", _weaponMaterial);
            _glowMaterial = new Material(shader);
            _glowMaterial.SetFloat("_Solid", 1f);
            for (int i = 0; i < _glow.Length; i++)
            {
                _glow[i] = CreateLayer("WeaponGlow", _glowMaterial);
            }

            _front = CreateLayer("WeaponFront", _slashMaterial);
            _aura = gameObject.AddComponent<WeaponAuraView>();
            _aura.Configure(_material, PixelsPerUnit);
            return true;
        }

        /// <summary>주무기 칸에 보일 그림(따로 둔 아이콘, 없으면 남쪽 대기 첫 프레임의 검). <see cref="Load"/> 전이거나 없으면 null.</summary>
        public Sprite Icon
        {
            get
            {
                if (_data != null && _data.hasIcon)
                {
                    return _layers[_data.icon];
                }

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

        /// <summary>다음 대기 프레임부터 검이 바깥에서 날아와 자리를 잡는다.</summary>
        public void Arrive() => _floating.Arrive();

        /// <summary>플레이어 스프라이트를 배치한 뒤에 호출한다. 몸동작이 있는 프레임이면 몸 그림도 바꾼다.</summary>
        /// <param name="idleIndex">대기 클립이면 프레임 번호, 동작 중이면 -1. 대기 때만 검이 늦게 따라오며 떠다닌다.</param>
        /// <param name="next">다음에 보일 프레임. 있으면 검의 자리·각도를 <paramref name="blend"/>(0~1)만큼 그쪽으로 잇는다.</param>
        public void Render(Frame frame, SpriteRenderer body, Camera camera, int idleIndex, WeaponPower power, Frame next, float blend)
        {
            if (frame.body.Exists)
            {
                body.sprite = _bodies[frame.body.i];
            }

            float unit = body.transform.lossyScale.x / PixelsPerUnit;
            float rest = _data.motion.restPixels > 0f ? _data.motion.restPixels : PlayerCoreView.RestDistance * PixelsPerUnit;
            Vector2 centre = frame.weapon.Exists ? Centre(frame.weapon) : default;
            Vector3 drift = _floating.Drift(frame.weapon.Exists ? idleIndex : -1, centre, rest, frame.angle, body, camera, unit);
            Vector2 slide = default;
            Vector2 shadowSlide = default;
            float turn = 0f;
            if (next != null && frame.weapon.Exists && next.weapon.Exists)
            {
                float toward = Mathf.DeltaAngle(frame.angle, next.angle);
                Vector2 step = Centre(next.weapon) - Centre(frame.weapon);
                if (Mathf.Abs(toward) <= MaxBlendTurn && step.sqrMagnitude <= MaxBlendPixels * MaxBlendPixels)
                {
                    turn = toward * blend;
                    slide = step * blend;
                    if (frame.shadow.Exists && next.shadow.Exists)
                    {
                        shadowSlide = (Centre(next.shadow) - Centre(frame.shadow)) * blend;
                    }
                }
            }
            else if (idleIndex >= 0)
            {
                turn = _floating.IdleTurn;
            }

            Show(_shadow, frame.shadow, body, camera, ShadowDepth, drift - _floating.Lift + (camera.transform.rotation * (Vector3)(shadowSlide * unit)), 0f, Grow);
            Show(_after, frame.after, body, camera, AfterDepth, Vector3.zero, 0f, Grow, Grow);
            Show(_back, frame.back, body, camera, BackDepth, drift, 0f, Grow, Grow);
            // 치기 직전에는 떠오르며 잘게 떨고, 친 뒤에는 겨눈 쪽으로 출렁인다. 검만 움직인다.
            var shake = new Vector2(Mathf.Sign(Mathf.Sin(Time.time * 90f)), Mathf.Sign(Mathf.Cos(Time.time * 70f)));
            Vector2 extra = (power.Aim * power.Wobble) + (shake * (0.6f * power.Tension)) + new Vector2(0f, 4f * power.Tension);
            Vector3 moved = drift + (camera.transform.rotation * (Vector3)((extra + slide) * unit));
            Show(_weapon, frame.weapon, body, camera, frame.behind ? BehindWeaponDepth : WeaponDepth, moved, turn, Grow, WeaponSpread);
            if (frame.weapon.Exists)
            {
                _floating.Shown((camera.transform.rotation * (Vector3)(centre * unit)) + moved, frame.angle + turn);
            }
            Show(_front, frame.front, body, camera, FrontDepth, drift, 0f, Grow, Grow);
            ShowGlow(frame, body, camera, power, moved, unit, turn);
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
        private void ShowGlow(Frame frame, SpriteRenderer body, Camera camera, WeaponPower power, Vector3 moved, float unit, float turn)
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
                Show(_glow[i], frame.weapon, body, camera, depth, moved + (camera.transform.rotation * (step * unit)), turn, Grow, WeaponSpread);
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

        /// <summary>검과 이펙트를 감춘다.</summary>
        public void Hide()
        {
            if (_data == null)
            {
                return;
            }

            _floating.Reset();
            HideEcho();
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

        // 조각 가운데(발밑 기준 도트).
        private Vector2 Centre(Piece piece)
        {
            Area size = _data.rects[piece.i];
            return new Vector2(piece.x + (size.w * 0.5f), piece.y + (size.h * 0.5f));
        }

        private void Show(SpriteRenderer layer, Piece piece, SpriteRenderer body, Camera camera, float depth, Vector3 drift, float turn = 0f, float grow = 1f, float spread = 1f) =>
            Show(layer, piece, body.transform.position, body, camera, depth, drift, turn, grow, spread, GrowCentre);

        // anchor 는 조각 좌표의 원점(발밑). 크기·정렬·색은 몸을 따른다.
        // grow 는 조각 크기, spread 는 조각 가운데가 about 에서 벌어지는 배율이다.
        private void Show(SpriteRenderer layer, Piece piece, Vector3 anchor, SpriteRenderer body, Camera camera, float depth, Vector3 drift, float turn, float grow, float spread, Vector2 about)
        {
            layer.enabled = piece.Exists;
            if (!piece.Exists)
            {
                return;
            }

            float scale = body.transform.lossyScale.x;
            Quaternion view = camera.transform.rotation;
            Area size = _data.rects[piece.i];
            Vector2 half = new Vector2(size.w, size.h) * (0.5f * grow);
            Vector2 corner = about + ((Centre(piece) - about) * spread) - half;
            Vector3 at = anchor + (view * ((Vector3)corner * (scale / PixelsPerUnit))) + drift;
            Quaternion facing = view;
            if (turn != 0f)
            {
                // 피벗이 왼쪽 아래라, 가운데 둘레로 돌리려면 자리도 함께 돌려야 한다.
                Vector3 middle = at + (view * ((Vector3)half * (scale / PixelsPerUnit)));
                facing = view * Quaternion.Euler(0f, 0f, turn);
                at = middle + (facing * (Quaternion.Inverse(view) * (at - middle)));
            }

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

            layer.transform.SetPositionAndRotation(position, facing);
            layer.transform.localScale = Vector3.one * (scale * grow * ratio / transform.lossyScale.x);
        }

        private SpriteRenderer CreateLayer(string layerName, Material material)
        {
            var child = new GameObject(layerName);
            child.transform.SetParent(transform, false);
            _children.Add(child);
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
            Destroy(_weaponMaterial);
            Destroy(_slashMaterial);
            Destroy(_glowMaterial);
            foreach (GameObject child in _children)
            {
                Destroy(child);
            }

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

            // 무기를 바꿔 들 때마다 큰 그림판이 쌓이지 않게 돌려준다.
            Resources.UnloadAsset(_atlas);
        }

        // JsonUtility 는 필드 이름을 그대로 읽으므로 내보내기 스크립트(export_game.py)의 키와 같게 둔다.
        [Serializable]
        private sealed class Data
        {
            public WeaponMotionData motion;
            /// <summary>주무기 칸 그림을 따로 둔 무기면 true. 아니면 남쪽 대기 첫 프레임의 무기를 보인다.</summary>
            public bool hasIcon;
            public int icon;
            public Area[] rects;
            public Clip[] clips;
            public ShotArt[] shotArts;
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

        /// <summary>쏘거나 깔아 두는 것의 그림. 조각은 방향(8 또는 1) × 프레임 순서이고 좌표는 가운데 기준이다.</summary>
        [Serializable]
        private sealed class ShotArt
        {
            public string name;
            public int directions;
            public int frames;
            public float fps;
            public bool loop;
            /// <summary>몸보다 먼저 땅바닥에 깐다.</summary>
            public bool ground;
            public Piece[] pieces;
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
            /// <summary>검끝이 가리키는 화면 각도(도, 반시계).</summary>
            public float angle;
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
