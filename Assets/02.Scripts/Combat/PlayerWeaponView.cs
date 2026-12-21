using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Player;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 휘두르는 손(오른손)에 주무기를 쥐여 그린다. 플레이어 시트와 <c>PlayerController</c> 는 그대로 두고,
    /// 프레임별 손 위치에 무기를 얹은 뒤 손 부분을 한 번 더 덮어 쥔 것처럼 보이게 한다.
    /// 쥐는 자리와 움직임은 <see cref="WeaponHoldCatalog"/>, 돌린 그림은 <see cref="RotatedWeaponSprites"/> 가 준다.
    /// </summary>
    public sealed class PlayerWeaponView : MonoBehaviour
    {
        private const int HandPatch = 12;
        private const float PixelsPerUnit = 28f;
        private const float FeetPivotPixels = 6f;
        private const int FirstArcFrame = 2;
        private const int LastArcFrame = 3;
        // 발보다 아래로 뻗는 가지·궤적이 바닥에 잘리지 않게 카메라 쪽으로 더 당긴다(직교 카메라라 화면 위치는 같고, 앞뒤는 sortingOrder 가 정한다).
        private const float GroundClearance = 2f;

        // 몸은 깊이를 쓰는 전용 셰이더라 sortingOrder 만 낮춰서는 가려지지 않는다. 몸 너머에 있을 때는 실제로 몸보다 멀리 둔다.
        private const float BehindClearance = -0.12f;

        // PROVISIONAL(확정 아님): 몸 너머로 뻗은 손은 화면에서 더 위에 있다. 무기 끝이 머리 위로 보일 만큼 올린 도트 수.
        private const float BehindLift = 20f;

        // PROVISIONAL(확정 아님): 부유 무기 자리. 쉴 때는 등 뒤 어깨 위, 공격 때는 손 궤적을 몸 바깥으로 넓혀 따라간다.
        private const float FloatRestBack = 21f;
        private const float FloatRestY = 17f;
        private const float FloatReachScale = 1.4f;
        private const float FloatBobPixels = 1.5f;
        private const float FloatBobSpeed = 2.6f;

        private const float PieceSeconds = 0.55f;
        private const float PieceGravity = 7f;

        // PROVISIONAL(확정 아님): 손 위치는 player_sheet_chickxel.png 및 explorer_hood.png 에서 잰 칸 좌표(왼쪽 위 원점),
        // 각도는 가지 끝 방향(화면 반시계, 0 = 오른쪽). 행 = PlayerFacing(S, E, N, W). 시트가 바뀌면 다시 잰다.
        private static readonly float[] IdleHandY = { 35f, 34f, 35f, 36f };
        private static readonly float[] WalkHandY = { 34f, 34f, 36f, 36f, 34f, 35f, 36f, 35f };
        private static readonly float[] RestHandX = { 41.5f, 41.5f, 41.5f, 14.5f };
        private static readonly int[] RestAngle = { 45, 45, 45, 135 };

        private static readonly Vector2[][] AttackHand =
        {
            new[] { new Vector2(45.5f, 31f), new Vector2(48f, 25f), new Vector2(39.5f, 41f), new Vector2(26.5f, 42f), new Vector2(36.5f, 43f), new Vector2(43f, 37f) },
            new[] { new Vector2(39.5f, 33f), new Vector2(34f, 29f), new Vector2(47f, 37f), new Vector2(50f, 39f), new Vector2(45f, 38f), new Vector2(43f, 35.5f) },
            new[] { new Vector2(45.5f, 31f), new Vector2(48f, 25f), new Vector2(39.5f, 41f), new Vector2(26.5f, 42f), new Vector2(36.5f, 43f), new Vector2(43f, 37f) },
            new[] { new Vector2(16.5f, 33f), new Vector2(22f, 29f), new Vector2(9f, 37f), new Vector2(6f, 39f), new Vector2(11f, 38f), new Vector2(13f, 35.5f) },
        };

        private static readonly int[][] AttackAngle =
        {
            new[] { 45, 90, 315, 225, 225, 45 },
            new[] { 90, 135, 0, 315, 315, 45 },
            new[] { 45, 0, 90, 135, 135, 45 },
            new[] { 90, 45, 180, 225, 225, 135 },
        };

        // 바라보는 쪽(화면 반시계 각도). 행 = PlayerFacing(S, E, N, W).
        private static readonly int[] FacingAngle = { 270, 0, 90, 180 };

        // PROVISIONAL(확정 아님): 찌르거나 내밀 때 손에서 앞으로 나가는 도트 수(공격 프레임별). 음수는 당김.
        private static readonly float[] ThrustReach = { -3f, -5f, 8f, 6f, 2f, 0f };

        // 궤적 그림은 동쪽용이라 방향만큼 돌린다.
        private static readonly float[] ArcRotation = { 270f, 0f, 90f, 180f };

        [SerializeField] private Texture2D _arcTexture;
        [SerializeField] private Texture2D _playerSheet;

        private bool _built;
        private bool _floating;
        private Weapon _shown;
        private Material _plainMaterial;
        private Material _flashMaterial;

        // 몸이 찌그러질 때 손과 무기가 몸에서 떨어지지 않게 같은 배율로 옮긴다.
        private Vector3 _bodyScale = Vector3.one;
        private SpriteRenderer _weapon;
        private SpriteRenderer _hand;
        private SpriteRenderer _arc;
        private Sprite _handSprite;
        private Rect _handRect;
        private readonly List<SpriteRenderer> _pieces = new();
        private Vector2[] _pieceVelocity;
        private Vector3 _breakOrigin;
        private float _pieceTime;

        /// <summary>런타임 통합 장면에서 도트 무기 에셋을 연결한다.</summary>
        public void Configure(Texture2D arcTexture, Texture2D playerSheet)
        {
            _arcTexture = arcTexture;
            _playerSheet = playerSheet;
        }

        /// <summary>
        /// 무기를 쥐는 손의 칸 좌표(왼쪽 위 원점, 56px 칸). 다른 외형 시트도 이 자리에 손을 그려야 무기가 맞는다.
        /// </summary>
        public static Vector2 HandPixel(PlayerAction action, int facing, int frame)
        {
            if (action == PlayerAction.Attack)
            {
                return AttackHand[facing][frame];
            }

            return new Vector2(RestHandX[facing], action == PlayerAction.Walk ? WalkHandY[frame] : IdleHandY[frame]);
        }

        /// <summary>
        /// 외형 시트를 바꾼다(탐험가 후보 전환용). 손 부분 덧그림이 새 시트에서 잘리도록 캐시한 손 조각을 비운다.
        /// </summary>
        public void SetPlayerSheet(Texture2D playerSheet)
        {
            _playerSheet = playerSheet;
            _handRect = default;
            if (_handSprite != null)
            {
                Destroy(_handSprite);
                _handSprite = null;
            }
        }

        /// <summary>무기를 손에 쥐지 않고 몸 옆에 띄운다. 켜면 손 덧그림도 그리지 않는다(표시만 바뀌고 판정은 그대로).</summary>
        public void SetFloating(bool floating) => _floating = floating;

        /// <summary>맞은 순간 무기와 손을 몸과 같은 색으로 물들인다. 알파가 0 이면 평소대로 그린다.</summary>
        public void SetFlash(Color color)
        {
            if (!_built)
            {
                Build();
            }

            bool on = color.a > 0f && _flashMaterial != null;
            if (on)
            {
                HitFlashMaterial.SetColor(_flashMaterial, color);
            }

            _weapon.sharedMaterial = on ? _flashMaterial : _plainMaterial;
            _hand.sharedMaterial = on ? _flashMaterial : _plainMaterial;
        }

        /// <summary>튀는 조각을 지운다.</summary>
        public void Clear()
        {
            foreach (SpriteRenderer piece in _pieces)
            {
                piece.enabled = false;
            }
        }

        /// <summary>플레이어 스프라이트를 배치한 뒤에 호출한다.</summary>
        /// <param name="held">손에 있는 무기. 맨손이거나 무기가 손을 떠나 있으면 null.</param>
        public void Render(PlayerMotion motion, SpriteRenderer body, Camera camera, Weapon held)
        {
            if (!_built)
            {
                Build();
            }

            FlyPieces(body, camera.transform.rotation);

            bool visible = held != null && motion.Action <= PlayerAction.Attack;
            bool attacking = motion.Action == PlayerAction.Attack;
            _weapon.enabled = visible;
            _arc.enabled = visible && attacking && motion.Frame >= FirstArcFrame && motion.Frame <= LastArcFrame;
            _hand.enabled = false;
            if (!visible)
            {
                return;
            }

            _shown = held;
            WeaponHold hold = WeaponHoldCatalog.Of(held);
            _arc.enabled &= hold.Style == WeaponHoldStyle.Swing;
            int facing = (int)motion.Facing;
            int frame = motion.Frame;
            bool tucked = body.sprite.rect.xMin == PlayerSheet.Columns * body.sprite.rect.width;
            Vector2 hand = tucked ? HandPixel(PlayerAction.Idle, facing, 3) : HandPixel(motion.Action, facing, frame);
            int angle = RestAngle[facing];
            bool mirrored = motion.Facing == PlayerFacing.West;
            if (attacking)
            {
                angle = hold.Style == WeaponHoldStyle.Swing ? AttackAngle[facing][frame] : FacingAngle[facing];

                // 북쪽을 볼 때는 오른쪽에서 왼쪽으로 휘둘러 날이 반대를 본다.
                mirrored |= hold.Style == WeaponHoldStyle.Swing && motion.Facing == PlayerFacing.North;
                if (hold.Style != WeaponHoldStyle.Swing)
                {
                    float radians = angle * Mathf.Deg2Rad;
                    hand += new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians)) * ThrustReach[frame];
                }
            }

            if (hold.Style == WeaponHoldStyle.Carry)
            {
                // 방패·공·그물은 기울이지 않는다.
                angle = mirrored ? 180 : 0;
            }

            // 등을 보이고 내려칠 때는 무기가 몸 너머(카메라 반대쪽)에 있다.
            bool behind = attacking && motion.Facing == PlayerFacing.North && frame >= 2 && frame <= 4;
            if (behind)
            {
                hand.y -= BehindLift;
            }

            if (_floating)
            {
                hand = FloatingPosition(hand, attacking, mirrored);
            }

            Quaternion view = camera.transform.rotation;
            _bodyScale = body.transform.localScale;

            _weapon.sprite = RotatedWeaponSprites.Get(held, angle, mirrored);
            _weapon.color = body.color;
            // 몸과 떨어져 뜨는 무기는 깊이를 기록하는 몸 재질을 빌려야 화면 후처리가 배경으로 보고 흐리지 않는다.
            if (_floating && body.sharedMaterial.shader != _plainMaterial.shader)
            {
                _weapon.sharedMaterial = body.sharedMaterial;
            }

            _weapon.sortingOrder = body.sortingOrder + (behind ? -1 : 1);
            _weapon.transform.SetPositionAndRotation(World(body.transform.position, view, hand, behind ? BehindClearance : GroundClearance), view);

            if (!_floating && !behind && hold.Style != WeaponHoldStyle.Carry)
            {
                ShowHand(body, view, hand);
            }

            if (_arc.enabled)
            {
                _arc.sortingOrder = body.sortingOrder + (motion.Facing == PlayerFacing.North ? -2 : 3);
                _arc.color = new Color(1f, 1f, 1f, frame == FirstArcFrame ? 1f : 0.55f);
                _arc.transform.SetPositionAndRotation(
                    World(body.transform.position, view, new Vector2(28f, behind ? 36f - BehindLift : 36f), behind ? BehindClearance : GroundClearance),
                    view * Quaternion.Euler(0f, 0f, ArcRotation[facing]));
            }
        }

        // 쉴 때는 바라보는 방향의 등 뒤에 머문다(아트가 오른쪽을 보므로 서쪽만 반대).
        private static Vector2 FloatingPosition(Vector2 hand, bool attacking, bool facingWest)
        {
            var centre = new Vector2(PlayerSheet.FrameSize * 0.5f, 36f);
            if (attacking)
            {
                return centre + ((hand - centre) * FloatReachScale);
            }

            float x = centre.x + (facingWest ? FloatRestBack : -FloatRestBack);
            return new Vector2(x, FloatRestY + (Mathf.Sin(Time.time * FloatBobSpeed) * FloatBobPixels));
        }

        private void OnDestroy()
        {
            Destroy(_flashMaterial);
        }

        private void FlyPieces(SpriteRenderer body, Quaternion view)
        {
            if (!_pieces[0].enabled)
            {
                return;
            }

            _pieceTime += Time.deltaTime;
            float progress = _pieceTime / PieceSeconds;
            if (progress >= 1f)
            {
                Clear();
                return;
            }

            for (int i = 0; i < _pieces.Count; i++)
            {
                var offset = new Vector3(
                    _pieceVelocity[i].x * _pieceTime,
                    _pieceVelocity[i].y * _pieceTime - 0.5f * PieceGravity * _pieceTime * _pieceTime,
                    0f);
                _pieces[i].transform.SetPositionAndRotation(
                    _breakOrigin + view * offset,
                    view * Quaternion.Euler(0f, 0f, (i == 0 ? 540f : -720f) * _pieceTime));
                _pieces[i].color = new Color(1f, 1f, 1f, 1f - progress * progress);
                _pieces[i].sortingOrder = body.sortingOrder + 4;
            }
        }

        private Vector3 World(Vector3 feet, Quaternion view, Vector2 pixel, float clearance)
        {
            const int Size = PlayerSheet.FrameSize;
            return feet + view * new Vector3(
                (pixel.x - Size * 0.5f) / PixelsPerUnit * transform.lossyScale.x * _bodyScale.x,
                (Size - FeetPivotPixels - pixel.y) / PixelsPerUnit * transform.lossyScale.x * _bodyScale.y,
                -clearance);
        }

        private void ShowHand(SpriteRenderer body, Quaternion view, Vector2 hand)
        {
            const int Size = PlayerSheet.FrameSize;
            int left = Mathf.Clamp(Mathf.RoundToInt(hand.x) - HandPatch / 2, 0, Size - HandPatch);
            int top = Mathf.Clamp(Mathf.RoundToInt(hand.y) - HandPatch / 2, 0, Size - HandPatch);
            var rect = new Rect(
                body.sprite.rect.xMin + left,
                body.sprite.rect.yMin + Size - top - HandPatch,
                HandPatch,
                HandPatch);
            if (rect != _handRect || _handSprite == null)
            {
                Destroy(_handSprite);
                _handRect = rect;
                _handSprite = Sprite.Create(
                    _playerSheet, rect, new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }

            _hand.enabled = true;
            _hand.sprite = _handSprite;
            _hand.color = body.color;
            _hand.sortingOrder = body.sortingOrder + 2;
            var center = new Vector2(left + HandPatch * 0.5f, top + HandPatch * 0.5f);
            _hand.transform.SetPositionAndRotation(World(body.transform.position, view, center, GroundClearance), view);
        }

        private void Build()
        {
            _built = true;
            _pieceVelocity = new[] { new Vector2(-1.6f, 1.8f), new Vector2(1.9f, 2.8f) };
            for (int i = 0; i < _pieceVelocity.Length; i++)
            {
                _pieces.Add(Child("BrokenPiece"));
            }

            _weapon = Child("Weapon");
            _hand = Child("WeaponHand");
            _plainMaterial = _weapon.sharedMaterial;
            _flashMaterial = HitFlashMaterial.Create();
            _arc = Child("SwingArc");
            _arc.sprite = Sprite.Create(
                _arcTexture, new Rect(0f, 0f, _arcTexture.width, _arcTexture.height), new Vector2(0.5f, 0.5f),
                PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        // 원화를 손잡이 쪽(아래)과 끝 쪽(위)으로 나눠 부러진 조각으로 쓴다.
        private void SplitPieces(Sprite icon)
        {
            Rect whole = icon.rect;
            for (int i = 0; i < _pieces.Count; i++)
            {
                Destroy(_pieces[i].sprite);
                var half = new Rect(whole.x, whole.y + (i * whole.height * 0.5f), whole.width, whole.height * 0.5f);
                _pieces[i].sprite = Sprite.Create(
                    icon.texture, half, new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
        }

        private SpriteRenderer Child(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            var renderer = child.AddComponent<SpriteRenderer>();
            renderer.enabled = false;
            return renderer;
        }
    }
}
