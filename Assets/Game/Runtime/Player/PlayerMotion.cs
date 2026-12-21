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
        // 디렉터 요청(2026-12-09): 대시를 과감하게(5.5 → 14). 점프는 2026-12-11 부터 실제 물리다(<see cref="AirbornePhysics"/>).
        public const float DashDistance = 10f;
        public const float DashTravelSeconds = 0.22f;
        public const float DashCooldown = 0.25f;

        // PROVISIONAL(확정 아님): 조작감 시험값(디렉터 결정 2026-12-11, A안 = 공격 중에도 평소의 약 40% 로 이동).
        /// <summary>멈춘 상태에서 걷기 속도까지 걸리는 시간(초).</summary>
        public const float AccelerationSeconds = 0.07f;

        /// <summary>걷기 속도에서 멈출 때까지 걸리는 시간(초).</summary>
        public const float DecelerationSeconds = 0.06f;

        /// <summary>공격 중 이동 속도(걷기 속도에 대한 비율).</summary>
        public const float AttackMoveRatio = 0.4f;

        /// <summary>공격 한 번에 내딛는 거리.</summary>
        public const float AttackLungeDistance = 0.5f;

        // 공격 시작 뒤 내딛는 구간(초). 타격 프레임(0.18초)에 몸이 실리도록 걸쳐 둔다.
        private const float LungeStartSeconds = 0.07f;
        private const float LungeEndSeconds = 0.22f;

        // 이 프레임부터는 타격·쳐내기가 끝난 후딜이라 이동으로 끊을 수 있다.
        private const int AttackCancelFrame = 4;

        // 이 시간 안에 누른 공격은 지금 동작이 끝나는 대로 나간다.
        private const float AttackBufferSeconds = 0.3f;
        private const float MinAttackSpeed = 0.1f;

        // 달리기 중 걷기 애니메이션 재생 배율.
        private const float RunAnimationRate = 1.45f;
        private const float Epsilon = 0.00001f;

        private bool _running;
        private int _diagonal = -1;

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
        private float _velocityX;
        private float _velocityY;
        private float _attackX;
        private float _attackY;
        private float _lungeDistance;
        private float _attackBuffer;
        private float _attackLock;
        private float _attackSpeed = 1f;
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

        /// <summary>공격 동작 배율(1 = 기본). 준비·타격·후딜이 같은 비율로 짧아지고 내딛는 거리는 그대로다.</summary>
        public float AttackSpeed
        {
            get => _attackSpeed;
            set => _attackSpeed = Math.Max(MinAttackSpeed, value);
        }

        /// <summary>지금까지 시작한 공격 수. 공격이 끊김 없이 이어져도 새 휘두름을 구분하게 해 준다.</summary>
        public int AttackCount { get; private set; }

        /// <summary>달리기 입력으로 걷는 중인지. 뛰는 그림을 고를 때 쓴다.</summary>
        public bool IsRunning => _running && Action == PlayerAction.Walk;

        /// <summary>
        /// 대각선으로 걷거나 대시하거나 그렇게 움직이다 선 상태면 <see cref="EightWay"/> 방향 번호(1·3·5·7), 아니면 -1.
        /// 몸 그림을 고를 때만 쓰고 <see cref="Facing"/> 과 판정은 4방향 그대로다.
        /// </summary>
        public int DiagonalOctant => Action != PlayerAction.Attack ? _diagonal : -1;

        /// <summary>현재 동작의 그림 번호.</summary>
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
            // 게임은 매 프레임 부른다. 돌지 않은 프레임에는 대각선 기억을 건드리지 않는다.
            if (Math.Abs(cameraYawDegrees) <= Epsilon)
            {
                return;
            }

            _heading += cameraYawDegrees;
            double radians = _heading * Math.PI / 180.0;
            float x = (float)Math.Cos(radians);
            float y = (float)Math.Sin(radians);
            Facing = FacingFor(x, y);
            int octant = EightWay.Index(x, y, -1);
            _diagonal = octant % 2 == 1 ? octant : -1;
        }

        /// <summary>화면 기준 (<paramref name="x"/>, <paramref name="y"/>) 쪽을 보게 한다(바깥에서 구동하는 공격 동작용).</summary>
        public void FaceToward(float x, float y)
        {
            _diagonal = -1;
            if (Length(x, y) > Epsilon)
            {
                Face(x, y);
                int octant = EightWay.Index(x, y, -1);
                _diagonal = octant % 2 == 1 ? octant : -1;
            }
        }

        /// <summary>한 프레임 진행한다.</summary>
        public void Tick(PlayerInput input, float deltaTime)
        {
            DeltaX = 0f;
            DeltaY = 0f;
            _cooldown = Math.Max(0f, _cooldown - deltaTime);
            _attackLock = Math.Max(0f, _attackLock - deltaTime);
            _attackBuffer = input.Attack ? AttackBufferSeconds : Math.Max(0f, _attackBuffer - deltaTime);
            float moveLength = Length(input.MoveX, input.MoveY);
            bool moving = moveLength > Epsilon;

            // 대시 후딜은 이동이나 공격 입력으로 바로 끊는다(답답함 해소).
            if (Action == PlayerAction.DashEnd && (_attackBuffer > 0f || moving))
            {
                _cooldown = DashCooldown;
                Enter(PlayerAction.Idle);
                if (moving)
                {
                    // 대시에서 걷기로 이어질 때 멈췄다 다시 출발하지 않는다.
                    _velocityX = input.MoveX / moveLength * WalkSpeed;
                    _velocityY = input.MoveY / moveLength * WalkSpeed;
                }
            }
            else if (Action == PlayerAction.Attack && Frame >= AttackCancelFrame && moving && _attackBuffer <= 0f)
            {
                // 끊어서 빨리 걷되, 다음 공격까지의 간격은 끝까지 휘두른 것과 같게 한다.
                _attackLock = (Total(PlayerAction.Attack, false) - _time) / AttackSpeed;
                Enter(PlayerAction.Walk);
            }

            if (input.Dash && !IsDashing && _cooldown <= Epsilon)
            {
                // 대시는 커서 쪽을 보며 그쪽으로 간다. 조준이 없으면 WASD, 그것도 없으면 바라보는 방향(디렉터 결정 2026-12-21).
                Aim(input, out _dashX, out _dashY);
                Face(_dashX, _dashY);
                Enter(PlayerAction.DashStart);
                int dashOctant = EightWay.Index(_dashX, _dashY, 0);
                _diagonal = dashOctant % 2 == 1 ? dashOctant : -1;
                // 걷던 속도가 남으면 대시 거리가 달라진다.
                _velocityX = 0f;
                _velocityY = 0f;
                _attackBuffer = 0f;
                _attackLock = 0f;
            }
            else if (_attackBuffer > 0f && _attackLock <= Epsilon && (Action == PlayerAction.Idle || Action == PlayerAction.Walk))
            {
                StartAttack(input);
            }

            if (IsDashing)
            {
                AdvanceDash(deltaTime);
            }
            else if (Action == PlayerAction.Attack)
            {
                AdvanceAttack(input, deltaTime);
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

        private void StartAttack(PlayerInput input)
        {
            Aim(input, out _attackX, out _attackY);
            Face(_attackX, _attackY);
            Enter(PlayerAction.Attack);
            _attackBuffer = 0f;
            AttackCount++;

            // 물러나며 때릴 때 앞으로 끌려가지 않게 한다.
            bool backingAway = (input.MoveX * _attackX) + (input.MoveY * _attackY) < -Epsilon;
            _lungeDistance = backingAway ? 0f : AttackLungeDistance;
        }

        private void AdvanceAttack(PlayerInput input, float deltaTime)
        {
            MoveToward(input, WalkSpeed * AttackMoveRatio, deltaTime);

            float before = LungeProgress(_time);
            _time += deltaTime * AttackSpeed;
            float lunge = _lungeDistance * (LungeProgress(_time) - before);
            DeltaX += _attackX * lunge;
            DeltaY += _attackY * lunge;

            float overflow = _time - Total(PlayerAction.Attack, false);
            if (overflow < -Epsilon)
            {
                return;
            }

            if (_attackBuffer > 0f)
            {
                StartAttack(input);
                _time = Math.Min(Math.Max(0f, overflow), LungeStartSeconds);
            }
            else
            {
                Enter(PlayerAction.Idle);
            }
        }

        // 속도를 목표까지 일정한 비율로 바꾸며 움직인 거리를 더한다. 도중에 목표에 닿는 프레임도 나눠 계산해 프레임 길이와 무관하게 한다.
        private void MoveToward(PlayerInput input, float speed, float deltaTime)
        {
            float length = Length(input.MoveX, input.MoveY);
            float targetX = length > Epsilon ? input.MoveX / length * speed : 0f;
            float targetY = length > Epsilon ? input.MoveY / length * speed : 0f;
            float changeX = targetX - _velocityX;
            float changeY = targetY - _velocityY;
            bool slowing = Length(targetX, targetY) < Length(_velocityX, _velocityY) - Epsilon;
            float rate = WalkSpeed / (slowing ? DecelerationSeconds : AccelerationSeconds);
            float rampSeconds = Length(changeX, changeY) / rate;
            if (rampSeconds <= deltaTime)
            {
                DeltaX += ((_velocityX + targetX) * 0.5f * rampSeconds) + (targetX * (deltaTime - rampSeconds));
                DeltaY += ((_velocityY + targetY) * 0.5f * rampSeconds) + (targetY * (deltaTime - rampSeconds));
                _velocityX = targetX;
                _velocityY = targetY;
                return;
            }

            float part = deltaTime / rampSeconds;
            float nextX = _velocityX + (changeX * part);
            float nextY = _velocityY + (changeY * part);
            DeltaX += (_velocityX + nextX) * 0.5f * deltaTime;
            DeltaY += (_velocityY + nextY) * 0.5f * deltaTime;
            _velocityX = nextX;
            _velocityY = nextY;
        }

        private void Locomote(PlayerInput input, float deltaTime)
        {
            float length = Length(input.MoveX, input.MoveY);
            PlayerAction next = length > Epsilon ? PlayerAction.Walk : PlayerAction.Idle;
            if (next != Action)
            {
                Enter(next);
            }

            _running = input.Run && next == PlayerAction.Walk;
            _time += deltaTime * (_running ? RunAnimationRate : 1f);
            MoveToward(input, _running ? RunSpeed : WalkSpeed, deltaTime);

            // 디렉터 결정(2026-12-21): 평소에는 WASD 로 움직이는 쪽을 보고, 마우스 쪽은 공격할 때만 본다(StartAttack).
            if (next == PlayerAction.Walk)
            {
                Face(input.MoveX, input.MoveY);
                int octant = EightWay.Index(input.MoveX, input.MoveY, 0);
                _diagonal = octant % 2 == 1 ? octant : -1;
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

        // 공격 시간 t 까지 내디딘 비율(0~1). 처음에 빨리 나가고 끝에서 줄어든다.
        private static float LungeProgress(float time)
        {
            float p = Math.Min(Math.Max((time - LungeStartSeconds) / (LungeEndSeconds - LungeStartSeconds), 0f), 1f);
            return 1f - ((1f - p) * (1f - p));
        }

        private void Enter(PlayerAction action)
        {
            Action = action;
            _time = 0f;
            if (action == PlayerAction.Attack)
            {
                _diagonal = -1;
            }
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
