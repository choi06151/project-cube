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
        public const float WalkSpeed = 5f;
        public const float DashDistance = 4f;
        public const float DashTravelSeconds = 0.24f;
        public const float DashCooldown = 0.6f;

        private const float Epsilon = 0.00001f;

        private static readonly float[][] FrameSeconds =
        {
            new[] { 0.22f, 0.22f, 0.22f, 0.22f },
            new[] { 0.09f, 0.09f, 0.09f, 0.09f, 0.09f, 0.09f, 0.09f, 0.09f },
            new[] { 0.07f, 0.11f, 0.04f, 0.07f, 0.09f, 0.07f },
            new[] { 0.05f, 0.04f, 0.04f, 0.04f, 0.04f },
            new[] { 0.05f, 0.05f, 0.05f, 0.05f, 0.05f, 0.05f },
            new[] { 0.04f, 0.04f, 0.04f, 0.04f, 0.07f, 0.08f },
        };

        private float _time;
        private float _cooldown;
        private float _dashX;
        private float _dashY;

        /// <summary>현재 동작.</summary>
        public PlayerAction Action { get; private set; } = PlayerAction.Idle;

        /// <summary>바라보는 방향.</summary>
        public PlayerFacing Facing { get; private set; } = PlayerFacing.South;

        /// <summary>마지막 <see cref="Tick"/> 에서 움직인 화면 가로 거리.</summary>
        public float DeltaX { get; private set; }

        /// <summary>마지막 <see cref="Tick"/> 에서 움직인 화면 세로 거리.</summary>
        public float DeltaY { get; private set; }

        /// <summary>현재 동작 안의 프레임 번호.</summary>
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

        /// <summary>한 프레임 진행한다.</summary>
        public void Tick(PlayerInput input, float deltaTime)
        {
            DeltaX = 0f;
            DeltaY = 0f;
            _cooldown = Math.Max(0f, _cooldown - deltaTime);

            if (input.Dash && !IsDashing && _cooldown <= Epsilon)
            {
                // 대시는 커서 조준을 쓰지 않고 WASD(없으면 바라보는 방향)를 따른다(디렉터 결정 2026-12-09).
                PlayerInput keys = input;
                keys.AimX = 0f;
                keys.AimY = 0f;
                Aim(keys, out _dashX, out _dashY);
                Facing = FacingFor(_dashX, _dashY);
                Enter(PlayerAction.DashStart);
            }
            else if (input.Attack && (Action == PlayerAction.Idle || Action == PlayerAction.Walk))
            {
                Aim(input, out float x, out float y);
                Facing = FacingFor(x, y);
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

            _time += deltaTime;
            if (next == PlayerAction.Walk)
            {
                Facing = FacingFor(input.MoveX, input.MoveY);
                DeltaX = input.MoveX / length * WalkSpeed * deltaTime;
                DeltaY = input.MoveY / length * WalkSpeed * deltaTime;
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
                    DeltaX += _dashX * DashDistance * used / DashTravelSeconds;
                    DeltaY += _dashY * DashDistance * used / DashTravelSeconds;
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
