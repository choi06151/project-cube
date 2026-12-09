namespace CUBE.World
{
    /// <summary>회전하는 지면 샘플을 위한 작은 엔진 독립 3차원 벡터.</summary>
    public readonly struct SurfaceVector3
    {
        /// <summary>벡터 성분을 초기화한다.</summary>
        public SurfaceVector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>X 성분.</summary>
        public float X { get; }

        /// <summary>Y 성분.</summary>
        public float Y { get; }

        /// <summary>Z 성분.</summary>
        public float Z { get; }
    }
}
