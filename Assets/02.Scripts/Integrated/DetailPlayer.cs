using System;
using CUBE.CombatView;
using CUBE.Player;
using CUBE.WorldSelect;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 통합 장면의 플레이어. 이동·공격·대시 계산은 <see cref="PlayerMotion"/>, 지형 충돌·나무·굴·화면 흐름은 <see cref="SlotExplorer"/> 가 맡고,
    /// 여기서는 그 사이를 잇고 도트 스프라이트(<see cref="PlayerController"/> 와 같은 시트·배율)를 그린다.
    /// <see cref="PlayerController"/> 는 카메라를 직접 움직이므로 월드 선택 카메라와 싸워서 쓰지 않는다.
    /// </summary>
    public sealed class DetailPlayer : IDisposable
    {
        // PROVISIONAL(확정 아님): PlayerController 와 같은 값. 1 블록 ≈ 1m 로 보고 그대로 쓴다.
        private const float PixelsPerUnit = 28f;
        private const float FeetPivotPixels = 6f;
        private const float DepthLift = 0.4f;
        // 대시처럼 한 프레임에 멀리 가도 벽을 통과하지 않게 이 거리(블록)마다 충돌을 확인한다.
        private const float MaxStep = 0.3f;

        private PlayerMotion _motion = new();
        private Vector3 _up = Vector3.up;
        private int _pendingFallDamage;
        private float _lastYaw;
        private bool _hasYaw;
        private readonly Sprite[] _sprites;
        private readonly SpriteRenderer _renderer;
        private readonly GameObject _root;

        public DetailPlayer(Transform parent, Texture2D sheet)
        {
            _root = new GameObject("DetailPlayer");
            _root.transform.SetParent(parent, false);
            _root.transform.localScale = Vector3.one * SlotExplorer.ExplorationScale;
            _sprites = new Sprite[PlayerSheet.Rows * PlayerSheet.Columns];
            const int Size = PlayerSheet.FrameSize;
            var pivot = new Vector2(0.5f, FeetPivotPixels / Size);
            for (int row = 0; row < PlayerSheet.Rows; row++)
            {
                for (int column = 0; column < PlayerSheet.Columns; column++)
                {
                    var rect = new Rect(column * Size, (PlayerSheet.Rows - 1 - row) * Size, Size, Size);
                    _sprites[(row * PlayerSheet.Columns) + column] =
                        Sprite.Create(sheet, rect, pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
            }

            _renderer = new GameObject("Sprite").AddComponent<SpriteRenderer>();
            _renderer.transform.SetParent(_root.transform, false);
        }

        /// <summary>이동·공격·대시 상태.</summary>
        public PlayerMotion Motion => _motion;

        /// <summary>발 위치(상세 공간).</summary>
        public Vector3 Position { get; private set; }

        /// <summary>플레이어 스프라이트. 무기 표시가 이 위치를 기준으로 그린다.</summary>
        public SpriteRenderer Body => _renderer;

        /// <summary>입력을 읽을 수 있는가(쓰러지면 false).</summary>
        public bool Enabled { get; set; } = true;

        public bool Visible
        {
            set => _root.SetActive(value);
        }

        /// <summary>착지하며 쌓인 낙하 피해(하트 수)를 꺼낸다. 한 번 꺼내면 비운다.</summary>
        public int TakeFallDamage()
        {
            int damage = _pendingFallDamage;
            _pendingFallDamage = 0;
            return damage;
        }

        /// <summary>시작 위치를 정하고 동작을 처음으로 돌린다.</summary>
        public void Reset(Vector3 position)
        {
            Position = position;
            Enabled = true;
            _motion = new PlayerMotion();
            _hasYaw = false;
            _pendingFallDamage = 0;
            _renderer.color = Color.white;
        }

        /// <summary>
        /// 한 프레임 진행: 동작 계산 → 이동량만큼 <paramref name="explorer"/> 를 걷게 함(막히면 미끄러짐) → 탐험자를 갱신 → 발 위치를 받아 그린다.
        /// </summary>
        public void Tick(PlayerInput input, float deltaTime, SlotExplorer explorer, Camera camera)
        {
            // 카메라가 돈 만큼 몸 방향을 보정한다(월드의 같은 방향을 계속 보게).
            float yaw = camera.transform.eulerAngles.y;
            if (_hasYaw)
            {
                _motion.RotateView(Mathf.DeltaAngle(_lastYaw, yaw));
            }

            _lastYaw = yaw;
            _hasYaw = true;

            _motion.Tick(Enabled ? input : default, deltaTime);
            var delta = new Vector2(_motion.DeltaX, _motion.DeltaY);
            float distance = delta.magnitude;
            if (distance > 0.00001f)
            {
                int steps = Mathf.CeilToInt(distance / MaxStep);
                // 화면 기준 입력을 현재 면의 접선 좌표(u, v)로 바꾼다. x/z 투영은 윗면에서만 맞다.
                Vector3 world = (camera.transform.right * delta.x) + (camera.transform.up * delta.y);
                world = Vector3.ProjectOnPlane(world, explorer.SurfaceNormal).normalized;
                Vector3 faceRight = Vector3.ProjectOnPlane(ToVector(explorer.FaceRight), explorer.SurfaceNormal).normalized;
                Vector3 faceForward = Vector3.ProjectOnPlane(ToVector(explorer.FaceForward), explorer.SurfaceNormal).normalized;
                var direction = new Vector2(Vector3.Dot(world, faceRight), Vector3.Dot(world, faceForward)).normalized;
                for (int i = 0; i < steps; i++)
                {
                    explorer.WalkWorld(direction, distance / steps);
                }
            }

            // 키보드를 넘기지 않아 탐험자는 입력을 읽지 않고 지형 스트리밍·굴 처리만 한다.
            explorer.Tick(deltaTime, null);
            Position = explorer.Focus;
            _up = explorer.SurfaceNormal;
            _pendingFallDamage += explorer.TakeFallDamage();
            Render(camera);
        }

        /// <summary>현재 위치·동작을 스프라이트에 반영한다.</summary>
        public void Render(Camera camera)
        {
            int column = PlayerSheet.Column(_motion.Action, _motion.Frame);
            _renderer.sprite = _sprites[((int)_motion.Facing * PlayerSheet.Columns) + column];
            Quaternion view = camera.transform.rotation;
            _renderer.transform.rotation = view;
            // 직교 카메라라 화면 위치는 그대로이고, 기울인 스프라이트의 발 아래 픽셀이 바닥에 파묻히지 않는다.
            // 점프는 서 있는 면의 바깥쪽(법선)으로 뛴다. 월드 위쪽으로 뛰면 옆면에서는 옆으로 뛴다.
            _renderer.transform.position = Position + _up * _motion.JumpOffset + (view * (Vector3.back * DepthLift));
            _renderer.sortingOrder = GroundSorting.Order(Position, camera);
        }

        public void Dispose()
        {
            foreach (Sprite sprite in _sprites)
            {
                UnityEngine.Object.Destroy(sprite);
            }

            UnityEngine.Object.Destroy(_root);
        }

        private static Vector3 ToVector(CUBE.World.Int3 direction)
        {
            return new Vector3(direction.X, direction.Y, direction.Z);
        }
    }
}
