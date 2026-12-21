namespace CUBE.Player
{
    /// <summary>한 프레임의 입력. 좌표는 화면 기준(오른쪽 +X, 위 +Y).</summary>
    public struct PlayerInput
    {
        public float MoveX;
        public float MoveY;

        /// <summary>이번 프레임에 눌렸는가(좌클릭).</summary>
        public bool Attack;

        /// <summary>좌클릭을 누르고 있는가. 모으는 무기의 차징이 읽는다.</summary>
        public bool AttackHeld;

        /// <summary>이번 프레임에 눌렸는가(우클릭).</summary>
        public bool Dash;

        /// <summary>달리기 키(Shift)를 누르고 있는가. 이동 입력이 있을 때만 속도가 오른다.</summary>
        public bool Run;

        /// <summary>이번 프레임에 Space 를 눌렀는가. 동작 계산(<see cref="PlayerMotion"/>)은 읽지 않고, 물리(<see cref="AirbornePhysics"/>)가 실제 점프로 바꾼다.</summary>
        public bool Jump;

        /// <summary>Space 를 누르고 있는가. 활강 파츠(포자 우산)가 읽는다.</summary>
        public bool JumpHeld;

        /// <summary>공격 조준 방향. 0 이면 이동 입력, 그것도 없으면 현재 방향을 쓴다. 대시는 쓰지 않는다.</summary>
        public float AimX;
        public float AimY;
    }
}
