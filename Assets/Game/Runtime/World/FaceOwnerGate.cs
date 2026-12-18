namespace CUBE.World
{
    /// <summary>
    /// 담당 면을 바꿀지 정하는 여유 규칙. 기본 여유를 넘어야 바꾸고, 방금 떠난 면으로 곧바로 되돌아가는 전환은
    /// 더 큰 여유를 요구해 꼭짓점(세 면이 만나는 곳)에서 면이 번갈아 바뀌는 것을 줄인다. 뒤로 충분히 걸으면 다시 기본 여유다.
    /// </summary>
    public sealed class FaceOwnerGate
    {
        /// <summary>PROVISIONAL(확정 아님): 담당 면을 바꾸기 전 기본 여유(칸).</summary>
        public const float BaseMargin = 6f;

        /// <summary>PROVISIONAL(확정 아님): 방금 떠난 면으로 되돌아갈 때 더해지는 여유(칸).</summary>
        public const float ReturnExtraMargin = 12f;

        /// <summary>PROVISIONAL(확정 아님): 면을 바꾼 자리에서 이만큼(칸) 멀어지면 되돌아가는 전환도 기본 여유로 돌아간다.</summary>
        public const float ReturnLockDistance = 40f;

        private bool _hasPrevious;
        private Int3 _previousFace;
        private float _x;
        private float _y;
        private float _z;

        /// <summary>면을 바꿨음을 알린다. leftFace 는 떠난 면의 바깥 방향, (x, y, z) 는 바꾼 자리다.</summary>
        public void NoteSwitch(Int3 leftFace, float x, float y, float z)
        {
            _hasPrevious = true;
            _previousFace = leftFace;
            _x = x;
            _y = y;
            _z = z;
        }

        /// <summary>기억을 지운다(순간이동·새 탐험).</summary>
        public void Reset()
        {
            _hasPrevious = false;
        }

        /// <summary>
        /// owner 로 담당 면을 바꿔야 하는가. currentAxis 는 지금 면 축 성분, otherAxis 는 owner 축 성분(둘 다 절댓값), (x, y, z) 는 현재 자리다.
        /// </summary>
        public bool ShouldSwitch(Int3 owner, float currentAxis, float otherAxis, float x, float y, float z)
        {
            float margin = BaseMargin;
            if (_hasPrevious && owner.Equals(_previousFace))
            {
                float dx = x - _x;
                float dy = y - _y;
                float dz = z - _z;
                if ((dx * dx) + (dy * dy) + (dz * dz) < ReturnLockDistance * ReturnLockDistance)
                {
                    margin += ReturnExtraMargin;
                }
            }

            return otherAxis > currentAxis + margin;
        }
    }
}
