namespace CUBE.World
{
    /// <summary>엄폐물 통나무(스텁).</summary>
    public readonly struct CoverLog
    {
        public CoverLog(float centerX, float centerZ, float halfLength, float halfThickness, float angleRadians)
        {
            CenterX = centerX;
            CenterZ = centerZ;
            HalfLength = halfLength;
            HalfThickness = halfThickness;
            AngleRadians = angleRadians;
        }

        public float CenterX { get; }

        public float CenterZ { get; }

        public float HalfLength { get; }

        public float HalfThickness { get; }

        public float AngleRadians { get; }
    }
}
