namespace CUBE.World
{
    /// <summary>
    /// 지하 동굴 망의 방 하나. 원본 칸 좌표의 경계 상자(양 끝 포함)이고, 개미굴 방은 바닥이 평평한 타원이라 상자 모서리는 막혀 있을 수 있다.
    /// 던전 내용물(적·보물·문)을 정할 때 이 목록을 기준으로 삼는다.
    /// </summary>
    public readonly struct CaveRoom
    {
        public CaveRoom(int id, CaveRoomKind kind, int colonyId, Int3 min, Int3 max)
        {
            Id = id;
            Kind = kind;
            ColonyId = colonyId;
            Min = min;
            Max = max;
        }

        /// <summary>방 번호(시드와 월드 크기가 같으면 항상 같다).</summary>
        public int Id { get; }

        /// <summary>방 종류.</summary>
        public CaveRoomKind Kind { get; }

        /// <summary>이 방이 속한 개미굴 번호(<see cref="CaveNetwork.ColonyEntrances"/> 의 순서와 같다). 던전 구역의 방은 -1.</summary>
        public int ColonyId { get; }

        /// <summary>경계 상자의 가장 작은 칸(포함).</summary>
        public Int3 Min { get; }

        /// <summary>경계 상자의 가장 큰 칸(포함).</summary>
        public Int3 Max { get; }

        /// <summary>경계 상자의 가운데 칸.</summary>
        public Int3 Center => new Int3((Min.X + Max.X) / 2, (Min.Y + Max.Y) / 2, (Min.Z + Max.Z) / 2);
    }
}
