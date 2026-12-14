namespace CUBE.Combat
{
    /// <summary>자연 생성 후보 위치의 판정 결과.</summary>
    public enum SpawnVerdict
    {
        /// <summary>생성해도 된다.</summary>
        Allowed,

        /// <summary>밝은 곳이라 생성하지 않는다.</summary>
        TooBright,

        /// <summary>플레이어와 너무 가깝다.</summary>
        TooClose,

        /// <summary>플레이어와 너무 멀다.</summary>
        TooFar,

        /// <summary>이미 상한만큼 살아 있다.</summary>
        AtCap,

        /// <summary>켜진 모닥불 구역 안이다.</summary>
        SafeZone,
    }
}
