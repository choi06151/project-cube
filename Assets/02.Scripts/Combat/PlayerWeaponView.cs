using System.Collections.Generic;
using CUBE.Player;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 휘두르는 손(오른손)에 나뭇가지를 쥐여 그린다. 플레이어 시트와 <c>PlayerController</c> 는 그대로 두고,
    /// 프레임별 손 위치에 가지를 얹은 뒤 손 부분을 한 번 더 덮어 쥔 것처럼 보이게 한다.
    /// </summary>
    public sealed class PlayerWeaponView : MonoBehaviour
    {
        private const int SwingCell = 57;
        private const int HandPatch = 12;
        private const float PixelsPerUnit = 28f;
        private const float FeetPivotPixels = 6f;
        private const int FirstArcFrame = 2;
        private const int LastArcFrame = 3;
        // 발보다 아래로 뻗는 가지·궤적이 바닥에 잘리지 않게 카메라 쪽으로 더 당긴다(직교 카메라라 화면 위치는 같고, 앞뒤는 sortingOrder 가 정한다).
        private const float GroundClearance = 2f;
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

        // 궤적 그림은 동쪽용이라 방향만큼 돌린다.
        private static readonly float[] ArcRotation = { 270f, 0f, 90f, 180f };

        [SerializeField] private Texture2D _swingSheet;
        [SerializeField] private Texture2D _arcTexture;
        [SerializeField] private Texture2D _playerSheet;

        private Sprite[] _angles;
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
        public void Configure(Texture2D swingSheet, Texture2D arcTexture, Texture2D playerSheet)
        {
            _swingSheet = swingSheet;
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

        /// <summary>마지막으로 그린 손 위치에서 가지가 두 동강 나 튄다.</summary>
        public void Break()
        {
            if (_angles == null)
            {
                return;
            }

            _breakOrigin = _weapon.transform.position;
            _pieceTime = 0f;
            foreach (SpriteRenderer piece in _pieces)
            {
                piece.enabled = true;
            }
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
        public void Render(PlayerMotion motion, SpriteRenderer body, Camera camera, bool armed)
        {
            if (_angles == null)
            {
                Build();
            }

            FlyPieces(body, camera.transform.rotation);

            bool visible = armed && motion.Action <= PlayerAction.Attack;
            bool attacking = motion.Action == PlayerAction.Attack;
            _weapon.enabled = visible;
            _arc.enabled = visible && attacking && motion.Frame >= FirstArcFrame && motion.Frame <= LastArcFrame;
            _hand.enabled = false;
            if (!visible)
            {
                return;
            }

            int facing = (int)motion.Facing;
            int frame = motion.Frame;
            bool tucked = body.sprite.rect.xMin == PlayerSheet.Columns * PlayerSheet.FrameSize;
            Vector2 hand = tucked ? HandPixel(PlayerAction.Idle, facing, 3) : HandPixel(motion.Action, facing, frame);
            int angle = attacking ? AttackAngle[facing][frame] : RestAngle[facing];

            // 등을 보이고 내려칠 때는 가지가 몸 너머(카메라 반대쪽)에 있다.
            bool behind = attacking && motion.Facing == PlayerFacing.North && frame >= 2 && frame <= 4;
            Quaternion view = camera.transform.rotation;

            _weapon.sprite = _angles[angle / 45];
            _weapon.color = body.color;
            _weapon.sortingOrder = body.sortingOrder + (behind ? -1 : 1);
            _weapon.transform.SetPositionAndRotation(World(body.transform.position, view, hand), view);

            if (!behind)
            {
                ShowHand(body, view, hand);
            }

            if (_arc.enabled)
            {
                _arc.sortingOrder = body.sortingOrder + (motion.Facing == PlayerFacing.North ? -2 : 3);
                _arc.color = new Color(1f, 1f, 1f, frame == FirstArcFrame ? 1f : 0.55f);
                _arc.transform.SetPositionAndRotation(
                    World(body.transform.position, view, new Vector2(28f, 36f)),
                    view * Quaternion.Euler(0f, 0f, ArcRotation[facing]));
            }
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

        private Vector3 World(Vector3 feet, Quaternion view, Vector2 pixel)
        {
            const int Size = PlayerSheet.FrameSize;
            return feet + view * new Vector3(
                (pixel.x - Size * 0.5f) / PixelsPerUnit * transform.lossyScale.x,
                (Size - FeetPivotPixels - pixel.y) / PixelsPerUnit * transform.lossyScale.x,
                -GroundClearance);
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
            _hand.transform.SetPositionAndRotation(World(body.transform.position, view, center), view);
        }

        private void Build()
        {
            _angles = new Sprite[8];
            for (int i = 0; i < _angles.Length; i++)
            {
                var rect = new Rect(i * SwingCell, 0f, SwingCell, SwingCell);
                _angles[i] = Sprite.Create(
                    _swingSheet, rect, new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            }

            // 45도 그림을 손잡이 쪽과 끝 쪽으로 나눠 부러진 조각으로 쓴다.
            Rect[] halves = { new Rect(SwingCell + 22f, 22f, 15f, 15f), new Rect(SwingCell + 34f, 35f, 19f, 19f) };
            _pieceVelocity = new[] { new Vector2(-1.6f, 1.8f), new Vector2(1.9f, 2.8f) };
            for (int i = 0; i < halves.Length; i++)
            {
                SpriteRenderer piece = Child("BrokenPiece");
                piece.sprite = Sprite.Create(
                    _swingSheet, halves[i], new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
                _pieces.Add(piece);
            }

            _weapon = Child("Weapon");
            _hand = Child("WeaponHand");
            _arc = Child("SwingArc");
            _arc.sprite = Sprite.Create(
                _arcTexture, new Rect(0f, 0f, _arcTexture.width, _arcTexture.height), new Vector2(0.5f, 0.5f),
                PixelsPerUnit, 0, SpriteMeshType.FullRect);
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
