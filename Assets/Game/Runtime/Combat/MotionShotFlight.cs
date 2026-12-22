namespace CUBE.Combat
{
    /// <summary>동작 무기가 쏜 것의 비행 값. <see cref="Speed"/> 가 0이면 놓인 자리에 <see cref="Life"/> 초 머문다.</summary>
    public struct MotionShotFlight
    {
        public float Speed;
        public float Range;

        /// <summary>제자리에 머무는 시간(초). 날아가는 것은 끝에 닿은 뒤 머무는 시간이다.</summary>
        public float Life;

        /// <summary>1초에 도는 각도. 양수는 화면 반시계.</summary>
        public float Curve;

        /// <summary>대상 쪽으로 1초에 돌 수 있는 각도.</summary>
        public float Homing;
        public int Bounces;
        public bool Returns;
    }
}
