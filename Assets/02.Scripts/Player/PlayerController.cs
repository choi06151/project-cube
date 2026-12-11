using CUBE.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.PlayerView
{
    /// <summary>
    /// WASD·좌클릭·우클릭 입력을 <see cref="PlayerMotion"/> 에 넘기고, 결과를 위치·스프라이트·카메라에 반영한다.
    /// 지형 충돌은 아직 없다(평평한 시험 바닥용).
    /// </summary>
    public sealed class PlayerController : MonoBehaviour
    {
        // PROVISIONAL(확정 아님): 맵의 px/m 가 정해지면 다시 맞춘다.
        private const float PixelsPerUnit = 28f;
        private const float FeetPivotPixels = 6f;
        private const float CameraDistance = 30f;
        private const float DepthLift = 1.5f;

        [SerializeField] private Texture2D _sheet;
        [SerializeField] private Camera _camera;

        // PROVISIONAL: 공격을 마우스 커서 쪽으로 한다. 끄면 바라보는/이동 방향을 쓴다. 대시는 항상 WASD 방향이다.
        [SerializeField] private bool _aimTowardCursor = true;

        private readonly PlayerMotion _motion = new();
        private readonly AirbornePhysics _air = new();
        private float _flatHeight;
        private Sprite[] _sprites;
        private SpriteRenderer _renderer;

        private static Vector3 ScreenRight => new Vector3(1f, 0f, -1f).normalized;

        private static Vector3 ScreenUp => new Vector3(1f, 0f, 1f).normalized;

        /// <summary>현재 상태(확인·캡처용).</summary>
        public PlayerMotion Motion => _motion;

        private void Awake()
        {
            Initialize();
        }

        private void Update()
        {
            Simulate(ReadInput(), Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_sprites == null)
            {
                return;
            }

            foreach (Sprite sprite in _sprites)
            {
                DestroyImmediate(sprite);
            }
        }

        /// <summary>스프라이트를 잘라 둔다. 편집 모드 캡처에서도 호출한다.</summary>
        public void Initialize()
        {
            if (_sprites != null)
            {
                return;
            }

            if (_camera == null)
            {
                _camera = Camera.main;
            }

            int columns = _sheet.width / PlayerSheet.FrameSize;
            _sprites = new Sprite[PlayerSheet.Rows * columns];
            const int Size = PlayerSheet.FrameSize;
            var pivot = new Vector2(0.5f, FeetPivotPixels / Size);
            for (int row = 0; row < PlayerSheet.Rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    var rect = new Rect(column * Size, (PlayerSheet.Rows - 1 - row) * Size, Size, Size);
                    _sprites[row * columns + column] =
                        Sprite.Create(_sheet, rect, pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
            }

            var child = new GameObject("Sprite");
            child.transform.SetParent(transform, false);
            _renderer = child.AddComponent<SpriteRenderer>();
            Simulate(default, 0f);
        }

        /// <summary>입력 하나로 한 프레임 진행하고 화면에 반영한다.</summary>
        public void Simulate(PlayerInput input, float deltaTime)
        {
            _motion.Tick(input, deltaTime);
            transform.position += ScreenRight * _motion.DeltaX + ScreenUp * _motion.DeltaY;

            // 평지 시험 장면의 점프: 바닥이 평평하므로 충돌 없이 실제 중력·점프 물리(AirbornePhysics)로 높이를 적분한다.
            bool onGround = _flatHeight <= 0f && _air.VerticalSpeed <= 0f;
            _flatHeight = Mathf.Max(0f, _flatHeight + _air.Tick(deltaTime, onGround, input.Jump, false, _flatHeight));

            int columns = _sprites.Length / PlayerSheet.Rows;
            bool tucked = columns > PlayerSheet.Columns && _flatHeight > 0.1f && _motion.Action <= PlayerAction.Walk;
            int column = tucked ? PlayerSheet.Columns : PlayerSheet.Column(_motion.Action, _motion.Frame);
            _renderer.sprite = _sprites[(int)_motion.Facing * columns + column];

            Quaternion view = _camera.transform.rotation;
            _renderer.transform.rotation = view;
            // 직교 카메라라 화면 위치는 그대로이고, 기울인 스프라이트의 발 아래 픽셀이 바닥에 파묻히지 않는다.
            _renderer.transform.position = transform.position + Vector3.up * _flatHeight + view * (Vector3.back * DepthLift);

            int zoom = Mathf.Max(1, Mathf.RoundToInt(_camera.pixelHeight / 200f));
            _camera.orthographicSize = _camera.pixelHeight / (2f * PixelsPerUnit * zoom);
            _camera.transform.position = transform.position + view * (Vector3.back * CameraDistance);
        }

        private PlayerInput ReadInput()
        {
            var input = new PlayerInput();
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                input.MoveX = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
                input.MoveY = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                input.Run = keyboard.shiftKey.isPressed;
                input.Jump = keyboard.spaceKey.wasPressedThisFrame;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return input;
            }

            input.Attack = mouse.leftButton.wasPressedThisFrame;
            input.Dash = mouse.rightButton.wasPressedThisFrame;
            if (_aimTowardCursor && input.Attack)
            {
                Ray ray = _camera.ScreenPointToRay(mouse.position.ReadValue());
                var ground = new Plane(Vector3.up, transform.position);
                if (ground.Raycast(ray, out float distance))
                {
                    Vector3 toCursor = ray.GetPoint(distance) - transform.position;
                    input.AimX = Vector3.Dot(toCursor, ScreenRight);
                    input.AimY = Vector3.Dot(toCursor, ScreenUp);
                }
            }

            return input;
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(10f, 8f, 700f, 24f),
                $"WASD move   Space jump   LMB attack   RMB dash   [{_motion.Action} / {_motion.Facing}]  (test scene)");
        }
    }
}
