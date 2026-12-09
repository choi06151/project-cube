namespace CUBE.World
{
    /// <summary>둥근 큐브 표면의 위치와 바깥쪽 단위 법선.</summary>
    public readonly struct RoundedSurfacePoint
    {
        /// <summary>샘플 위치와 단위 법선을 초기화한다.</summary>
        public RoundedSurfacePoint(SurfaceVector3 position, SurfaceVector3 normal)
        {
            Position = position;
            Normal = normal;
        }

        /// <summary>큐브 중심 원점 기준 표면 위치(상세 블록 단위).</summary>
        public SurfaceVector3 Position { get; }

        /// <summary>표면의 바깥쪽 단위 법선.</summary>
        public SurfaceVector3 Normal { get; }
    }
}
