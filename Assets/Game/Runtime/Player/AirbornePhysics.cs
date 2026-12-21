using System;

namespace CUBE.Player
{
    /// <summary>
    /// 3D 캡슐 이동의 수직 계산: 중력·점프·코요테 타임·점프 버퍼·천장 충돌·낙하 높이. 엔진을 모르며 "위쪽 축" 길이만 다룬다
    /// (위쪽 = 서 있는 면의 법선). 거리는 월드 단위(큐브 칸 하나 = 1, 상세 블록 하나 = 0.5)다.
    /// 캡슐이 실제로 어디에 닿았는지(바닥·천장)는 화면 쪽 모터가 물리 검사로 알려 준다.
    /// </summary>
    public sealed class AirbornePhysics
    {
        // PROVISIONAL(확정 아님): 모든 수치는 시험값이다. 점프 높이는 큐브 칸 하나(1.0)의 턱을 오르고 1.5칸 이상은 못 오르는 값으로 잡았다.
        /// <summary>중력 가속도(월드 단위/초²).</summary>
        public const float Gravity = 32f;

        /// <summary>점프 정점 높이(월드 단위). 칸 하나(1.0)보다 높고 두 칸(2.0)에는 못 미친다.</summary>
        public const float JumpApexHeight = 1.6f;

        /// <summary>낙하 속도 상한(월드 단위/초).</summary>
        public const float MaxFallSpeed = 40f;

        /// <summary>발이 땅에서 떨어진 뒤에도 점프를 받아 주는 시간(초).</summary>
        public const float CoyoteSeconds = 0.08f;

        /// <summary>착지 직전에 누른 점프를 기억하는 시간(초).</summary>
        public const float JumpBufferSeconds = 0.1f;

        /// <summary>걸어서 자동으로 오르는 단차 최대 높이: 상세 블록 하나(칸의 절반).</summary>
        public const float StepUpHeight = 0.5f;

        /// <summary>점프로 턱 위에 올라서려면 정점이 턱 높이보다 이만큼은 더 높아야 한다.</summary>
        public const float JumpClearance = 0.1f;

        /// <summary>갓을 펴고 떨어질 때의 낙하 속도 상한(월드 단위/초). PROVISIONAL(확정 아님).</summary>
        public const float GlideFallSpeed = 2.5f;

        /// <summary>내리꽂는 속도(월드 단위/초). PROVISIONAL(확정 아님).</summary>
        public const float PlungeSpeed = 24f;

        private const float Epsilon = 0.00001f;

        private float _coyote;
        private float _buffer;
        private float _peak;
        private bool _wasGrounded = true;
        private int _airJumpsUsed;

        /// <summary>점프를 시작하는 초기 수직 속도.</summary>
        public static float JumpSpeed => (float)Math.Sqrt(2f * Gravity * JumpApexHeight);

        /// <summary>위쪽 축 속도(양수 = 상승).</summary>
        public float VerticalSpeed { get; private set; }

        /// <summary>공중에서 더 뛸 수 있는 횟수(바람 도약). 땅에 닿으면 다시 채워진다.</summary>
        public int MaxAirJumps { get; set; }

        /// <summary>갓을 펴고 천천히 떨어지는 중인가(우산버섯 창). 오르는 동안에는 상관없다.</summary>
        public bool Gliding { get; set; }

        /// <summary>내리꽂는다: 펴 둔 갓을 접고 곧장 떨어진다.</summary>
        public void Plunge()
        {
            Plunging = true;
            Grounded = false;
            _wasGrounded = false;
            VerticalSpeed = -PlungeSpeed;
        }

        /// <summary>내리꽂는 중인가. 땅에 닿으면 풀린다.</summary>
        public bool Plunging { get; private set; }

        /// <summary>땅에서 <paramref name="height"/> 만큼 튀어 오른다(튕김 창).</summary>
        public void Bounce(float height)
        {
            Plunging = false;
            Grounded = false;
            _wasGrounded = false;
            _coyote = 0f;
            VerticalSpeed = (float)Math.Sqrt(2f * Gravity * Math.Max(0f, height));
        }

        /// <summary>이번 <see cref="Tick"/> 에서 땅에 서 있다고 판정됐는가.</summary>
        public bool Grounded { get; private set; }

        /// <summary>이번 <see cref="Tick"/> 에서 공중에서 땅으로 내려앉았는가(한 번만 true).</summary>
        public bool JustLanded { get; private set; }

        /// <summary>마지막 착지의 낙하 높이(정점 높이 - 착지 높이, 월드 단위).</summary>
        public float LastLandingDrop { get; private set; }

        /// <summary>
        /// 한 프레임 진행하고 위쪽 축으로 움직일 거리(월드 단위, 양수 = 위)를 돌려준다.
        /// </summary>
        /// <param name="onGround">캡슐 아래에 딛을 바닥이 있고 오르는 중이 아닌가(모터의 검사 결과).</param>
        /// <param name="jumpPressed">이번 프레임에 점프를 눌렀는가.</param>
        /// <param name="ceilingHit">캡슐 머리가 천장에 닿았는가.</param>
        /// <param name="height">지금 발 높이(위쪽 축 좌표). 낙하 높이를 재는 데 쓴다.</param>
        public float Tick(float deltaTime, bool onGround, bool jumpPressed, bool ceilingHit, float height)
        {
            JustLanded = false;
            if (jumpPressed)
            {
                _buffer = JumpBufferSeconds;
            }
            else
            {
                _buffer = Math.Max(0f, _buffer - deltaTime);
            }

            bool standing = onGround && VerticalSpeed <= Epsilon;
            if (standing)
            {
                if (!_wasGrounded)
                {
                    JustLanded = true;
                    LastLandingDrop = Math.Max(0f, _peak - height);
                }

                Grounded = true;
                _wasGrounded = true;
                _coyote = CoyoteSeconds;
                VerticalSpeed = 0f;
                _peak = height;
                _airJumpsUsed = 0;
            }
            else
            {
                Grounded = false;
                _wasGrounded = false;
                _coyote = Math.Max(0f, _coyote - deltaTime);
            }

            bool canJump = standing || _coyote > 0f;
            if (_buffer > 0f && canJump)
            {
                VerticalSpeed = JumpSpeed;
                _buffer = 0f;
                _coyote = 0f;
                Grounded = false;
                _wasGrounded = false;
                _peak = height;
            }
            else if (jumpPressed && !standing && !Plunging && _airJumpsUsed < MaxAirJumps)
            {
                VerticalSpeed = JumpSpeed;
                _airJumpsUsed++;
                _buffer = 0f;
            }
            else if (!standing)
            {
                VerticalSpeed = Math.Max(-MaxFallSpeed, VerticalSpeed - (Gravity * deltaTime));
                if (Plunging)
                {
                    VerticalSpeed = Math.Min(VerticalSpeed, -PlungeSpeed);
                }
                else if (Gliding && VerticalSpeed < -GlideFallSpeed)
                {
                    VerticalSpeed = -GlideFallSpeed;
                }
            }

            if (standing)
            {
                Plunging = false;
            }

            if (ceilingHit && VerticalSpeed > 0f)
            {
                VerticalSpeed = 0f;
            }

            if ((Gliding || Plunging) && VerticalSpeed < 0f)
            {
                // 갓을 펴고 내려오거나 내리꽂는 낙하는 다치지 않는다.
                _peak = height;
            }

            _peak = Math.Max(_peak, height);
            return Grounded ? 0f : VerticalSpeed * deltaTime;
        }

        /// <summary>시작·순간이동 뒤 상태를 비운다. <paramref name="height"/> 에 서 있는 것으로 본다.</summary>
        public void Reset(float height)
        {
            VerticalSpeed = 0f;
            Plunging = false;
            Grounded = true;
            JustLanded = false;
            LastLandingDrop = 0f;
            _coyote = CoyoteSeconds;
            _buffer = 0f;
            _peak = height;
            _wasGrounded = true;
            _airJumpsUsed = 0;
        }

        /// <summary>단차 <paramref name="ledgeHeight"/> 를 걸어서 자동으로 오를 수 있는가.</summary>
        public static bool CanAutoStep(float ledgeHeight) => ledgeHeight <= StepUpHeight + Epsilon;

        /// <summary>단차 <paramref name="ledgeHeight"/> 위에 점프로 올라설 수 있는가(걸어서 되는 높이도 포함).</summary>
        public static bool CanJumpOnto(float ledgeHeight) => ledgeHeight <= JumpApexHeight - JumpClearance + Epsilon;

        /// <summary>월드 단위 낙하 높이를 상세 블록 수로 바꾼다(<c>FallDamage.ForDrop</c> 입력). 음수는 0.</summary>
        public static int DropToBlocks(float worldDrop, float blockSize)
        {
            if (blockSize <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(blockSize));
            }

            return worldDrop <= 0f ? 0 : (int)Math.Round(worldDrop / blockSize);
        }
    }
}
