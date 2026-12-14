using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>자연 생성 후보 위치 하나: 장소 가림, 플레이어와의 거리, 켜진 모닥불 구역 안인지.</summary>
    public readonly struct SpawnCandidate
    {
        public SpawnCandidate(PlaceCover cover, float distanceToPlayer, bool inSafeZone)
        {
            Cover = cover;
            DistanceToPlayer = distanceToPlayer;
            InSafeZone = inSafeZone;
        }

        /// <summary>장소가 하늘빛을 가리는 정도.</summary>
        public PlaceCover Cover { get; }

        /// <summary>플레이어와의 지면 거리(m).</summary>
        public float DistanceToPlayer { get; }

        /// <summary>켜진 모닥불 구역 안인가.</summary>
        public bool InSafeZone { get; }
    }
}
