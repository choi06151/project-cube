namespace CUBE.World
{
    /// <summary>슬롯(노출 면)의 현재 자세: 놓인 작은 큐브 칸(각 축 0~2)과 바깥 면 번호(<see cref="FaceSlots"/> 기준).</summary>
    public readonly struct FaceSlotPose
    {
        public FaceSlotPose(Int3 position, int face)
        {
            Position = position;
            Face = face;
        }

        /// <summary>슬롯이 속한 작은 큐브가 놓인 칸.</summary>
        public Int3 Position { get; }

        /// <summary>지금 바깥을 향한 면 번호.</summary>
        public int Face { get; }
    }
}
