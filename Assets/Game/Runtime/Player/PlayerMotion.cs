using System;

namespace CUBE.Player
{
    /// <summary>
    /// 플레이어의 이동·공격·분해 대시 상태 계산. 좌표는 화면 기준(오른쪽 +X, 위 +Y), 거리는 미터.
    /// 프레임 길이는 아트 생성기(player_v4.lua)와 같은 값이다.
    /// </summary>
    public sealed class PlayerMotion
    {
        // PROVISIONAL(확정 아님): 속도·거리·재사용 시간은 시험값이다.
        // 디렉터 요청(2026-12-09): 걷기 거의 2배(5 → 9.5), Shift 달리기, 대시는 선딜·후딜·재사용 시간을 줄이고 이동을 앞쪽에 몰아 가볍게.
        public const float WalkSpeed = 9.5f;
        public const float RunSpeed = 14f;
        // 디렉터 요청(2026-12-09): 대시·점프를 과감하게(대시 5.5 → 14, 점프 높이 0.75 → 2.4).
        public const float DashDistance = 14f;
        public const float DashTravelSeconds = 0.22f;
        public const float DashCooldown = 0.25f;
        // 달리기 중 걷기 애니메이션 재생 배율.
        private const float RunAnimationRate = 1.45f;
        // PROVISIONAL: temporary visual hop duration and height; grounded movement and hit checks stay active.
        public const float JumpDuration = 0.6f;
        public const float JumpHeight = 2.4f;

        private const float Epsilon = 0.00001f;

        private static readonly float[][] FrameSeconds =
        {
            new[] { 0.22f, 0.22f, 0.22f, 0.22f },
            new[] { 0.09f, 0.09f, 0.09f, 0.09f, 0.09f, 0.09f, 0.09f, 0.09f },
            new[] { 0.07f, 0.11f, 0.04f, 0.07f, 0.09f, 0.07f },
            // 대시 선딜 0.10초(이전 0.21), 이동 중 모양 0.20초 한 바퀴, 후딜 0.14초(이전 0.31, 이동·공격으로 끊을 수 있다).
            new[] { 0.02f, 0.02f, 0.02f, 0.02f, 0.02f },
            new[] { 0.037f, 0.037f, 0.037f, 0.037f, 0.036f, 0.036f },
            new[] { 0.02f, 0.02f, 0.02f, 0.02f, 0.03f, 0.03f },
        };

        private float _time;
        private float _cooldown;
        private float _dashX;
        private float _dashY;
        private float _jumpElapsed = -1f;
        // 몸이 월드에서 바라보는 방향을 화면 각도(도, 0 = 오른쪽, 반시계)로 이어서 기억한다. 카메라가 도는 만큼 보정한다.
        private float _heading = -90f;

        /// <summary>현재 동작.</summary>
        public PlayerAction Action { get; private set; } = PlayerAction.Idle;

        /// <summary>바라보는 방향.</summary>
        public PlayerFacing Facing { get; private set; } = PlayerFacing.South;

        /// <summary>마지막 <see cref="Tick"/> 에서 움직인 화면 가로 거리.</summary>
        public float DeltaX { get; private set; }

        /// <summary>마지막 <see cref="Tick"/> 에서 움직인 화면 세로 거리.</summary>
        public float DeltaY { get; private set; }

        /// <summary>Vertical visual offset of the short hop, in meters.</summary>
        public float JumpOffset => _jumpElapsed < 0f
            ? 0f
            : (float)Math.Sin(Math.PI * Math.Min(_jumpElapsed / JumpDuration, 1f)) * JumpHeight;

        public int Frame
        {
            get
            {
                float[] frames = FrameSeconds[(int)Action];
                float time = _time;
                bool loops = Action == PlayerAction.Idle || Action == PlayerAction.Walk || Action == PlayerAction.Cloud;
                if (loops)
                {
                    time %= Total(Action, true);
                }

                for (int i = 0; i < frames.Length; i++)
                {
                    if (time < frames[i] - Epsilon)
                    {
                        return i;
                    }

                    time -= frames[i];
                }

                return loops ? 0 : frames.Length - 1;
            }
        }

        private bool IsDashing => Action >= PlayerAction.DashStart;

        /// <summary>
        /// 카메라가 위에서 볼 때 시계 방향으로 <paramref name="cameraYawDegrees"/> 만큼 돌았을 때 호출한다.
        /// 몸은 월드의 같은 방향을 보고 있으므로 화면 기준 방향이 그만큼 반시계로 돈다. 4방향 스프라이트 중 가까운 것을 고른다.
        /// </summary>
        public void RotateView(float cameraYawDegrees)
        {
            _heading += cameraYawDegrees;
            double radians = _heading * Math.PI / 180.0;
            Facing = FacingFor((float)Math.Cos(radians), (float)Math.Sin(radians));
        }

        /// <summary>한 프레임 진행한다.</summary>
        public void Tick(PlayerInput input, float deltaTime)
        {
            DeltaX = 0f;
            DeltaY = 0f;
            if (input.Jump && _jumpElapsed < 0f)
            {
                _jumpElapsed = 0f;
            }

            if (_jumpElapsed >= 0f)
            {
                _jumpElapsed += deltaTime;
                if (_jumpElapsed >= JumpDuration)
                {
                    _jumpElapsed = -1f;
                }
            }

            _cooldown = Math.Max(0f, _cooldown - deltaTime);

            // 대시 후딜은 이동이나 공격 입력으로 바로 끊는다(답답함 해소).
            if (Action == PlayerAction.DashEnd && (input.Attack || Length(input.MoveX, input.MoveY) > Epsilon))
            {
                _cooldown = DashCooldown;
                Enter(PlayerAction.Idle);
            }

            if (input.Dash && !IsDashing && _cooldown <= Epsilon)
            {
                // 대시는 커서 조준을 쓰지 않고 WASD(없으면 바라보는 방향)를 따른다(디렉터 결정 2026-12-09).
                PlayerInput keys = input;
                keys.AimX = 0f;
                keys.AimY = 0f;
                Aim(keys, out _dashX, out _dashY);
                Face(_dashX, _dashY);
                Enter(PlayerAction.DashStart);
            }
            else if (input.Attack && (Action == PlayerAction.Idle || Action == PlayerAction.Walk))
            {
                Aim(input, out float x, out float y);
                Face(x, y);
                Enter(PlayerAction.Attack);
            }

            if (IsDashing)
            {
                AdvanceDash(deltaTime);
            }
            else if (Action == PlayerAction.Attack)
            {
                _time += deltaTime;
                if (_time >= Total(PlayerAction.Attack, false) - Epsilon)
                {
                    Enter(PlayerAction.Idle);
                }
            }
            else
            {
                Locomote(input, deltaTime);
            }
        }

        private static float Total(PlayerAction action, bool oneLoop)
        {
            if (action == PlayerAction.Cloud && !oneLoop)
            {
                return DashTravelSeconds;
            }

            float total = 0f;
            foreach (float seconds in FrameSeconds[(int)action])
            {
                total += seconds;
            }

            return total;
        }

        private void Locomote(PlayerInput input, float deltaTime)
        {
            float length = Length(input.MoveX, input.MoveY);
            PlayerAction next = length > Epsilon ? PlayerAction.Walk : PlayerAction.Idle;
            if (next != Action)
            {
                Enter(next);
            }

            bool running = input.Run && next == PlayerAction.Walk;
            _time += deltaTime * (running ? RunAnimationRate : 1f);
            if (next == PlayerAction.Walk)
            {
                float speed = running ? RunSpeed : WalkSpeed;
                DeltaX = input.MoveX / length * speed * deltaTime;
                DeltaY = input.MoveY / length * speed * deltaTime;
            }

            // 디렉터 결정(2026-12-10): 마우스 조준이 있으면 평소에도 마우스 방향을 바라보고, 걷는 방향은 WASD 그대로 유지한다.
            if (Length(input.AimX, input.AimY) > Epsilon)
            {
                Face(input.AimX, input.AimY);
            }
            else if (next == PlayerAction.Walk)
            {
                Face(input.MoveX, input.MoveY);
            }
        }

        // 한 프레임이 길어도 단계를 건너뛰며 거리를 잃지 않도록 남은 시간을 다음 단계로 넘긴다.
        private void AdvanceDash(float deltaTime)
        {
            float remaining = deltaTime;
            while (remaining > 0f && IsDashing)
            {
                float duration = Total(Action, false);
                float used = Math.Min(remaining, duration - _time);
                if (Action == PlayerAction.Cloud)
                {
                    // 처음에 빨리 나가고 끝에서 줄어드는 곡선(감속). 진행도 차이로 계산해 프레임 길이와 무관하게 총 거리가 같다.
                    float step = DashProgress(_time + used) - DashProgress(_time);
                    DeltaX += _dashX * DashDistance * step;
                    DeltaY += _dashY * DashDistance * step;
                }

                _time += used;
                remaining -= used;
                if (_time >= duration - Epsilon)
                {
                    if (Action == PlayerAction.DashEnd)
                    {
                        _cooldown = DashCooldown;
                        Enter(PlayerAction.Idle);
                    }
                    else
                    {
                        Enter(Action + 1);
                    }
                }
            }
        }

        // 방향을 정하면서 연속 각도도 함께 기억한다.
        private void Face(float x, float y)
        {
            Facing = FacingFor(x, y);
            _heading = (float)(Math.Atan2(y, x) * 180.0 / Math.PI);
        }

        // 이동 구간 시간 t 까지 간 거리 비율(0~1). 1-(1-p)^2.
        private static float DashProgress(float time)
        {
            float p = Math.Min(Math.Max(time / DashTravelSeconds, 0f), 1f);
            return 1f - ((1f - p) * (1f - p));
        }

        private void Enter(PlayerAction action)
        {
            Action = action;
            _time = 0f;
        }

        private void Aim(PlayerInput input, out float x, out float y)
        {
            x = input.AimX;
            y = input.AimY;
            if (Length(x, y) <= Epsilon)
            {
                x = input.MoveX;
                y = input.MoveY;
            }

            if (Length(x, y) <= Epsilon)
            {
                x = Facing == PlayerFacing.East ? 1f : Facing == PlayerFacing.West ? -1f : 0f;
                y = Facing == PlayerFacing.North ? 1f : Facing == PlayerFacing.South ? -1f : 0f;
            }

            float length = Length(x, y);
            x /= length;
            y /= length;
        }

        // 대각선이면 지금 방향이 그 대각선에 포함될 때 유지하고, 아니면 더 큰 축(같으면 가로)을 따른다.
        private PlayerFacing FacingFor(float x, float y)
        {
            PlayerFacing horizontal = x >= 0f ? PlayerFacing.East : PlayerFacing.West;
            PlayerFacing vertical = y >= 0f ? PlayerFacing.North : PlayerFacing.South;
            float difference = Math.Abs(x) - Math.Abs(y);
            if (Math.Abs(difference) <= 0.001f)
            {
                return Facing == vertical ? vertical : horizontal;
            }

            return difference > 0f ? horizontal : vertical;
        }

        private static float Length(float x, float y) => (float)Math.Sqrt(x * x + y * y);
    }
}
