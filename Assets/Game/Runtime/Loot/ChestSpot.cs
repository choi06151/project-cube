using CUBE.World;

namespace CUBE.Loot
{
    /// <summary>상자를 놓을 곳 하나. 칸은 원본 지형 좌표라 슬롯이 돌아가도 상자가 슬롯과 함께 움직인다.</summary>
    public readonly struct ChestSpot
    {
        public ChestSpot(string id, Int3 sourceCell, ChestPlace place, string slotKey, string biomeId = "grass")
        {
            Id = id;
            SourceCell = sourceCell;
            Place = place;
            SlotKey = slotKey;
            BiomeId = string.IsNullOrEmpty(biomeId) ? "grass" : biomeId;
        }

        /// <summary>열림 기록과 추첨의 기준 번호(같은 시드면 항상 같다).</summary>
        public string Id { get; }

        /// <summary>상자가 서 있는 칸(상자 바로 아래가 땅이다).</summary>
        public Int3 SourceCell { get; }

        public ChestPlace Place { get; }

        /// <summary>상자가 속한 원본 슬롯("x,y,z").</summary>
        public string SlotKey { get; }

        /// <summary>상자가 속한 슬롯의 군계 식별자("grass", "forest", "snow").</summary>
        public string BiomeId { get; }
    }
}
