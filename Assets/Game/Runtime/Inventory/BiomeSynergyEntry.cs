namespace CUBE.Inventory
{
    /// <summary>군계 시너지 한 줄의 현황: 어느 군계에서 몇 종을 모았고 몇 단계인지.</summary>
    public readonly struct BiomeSynergyEntry
    {
        public BiomeSynergyEntry(string biomeId, int count, int tier, int next)
        {
            BiomeId = biomeId;
            Count = count;
            Tier = tier;
            Next = next;
        }

        /// <summary>군계 식별 문자열(예: "forest").</summary>
        public string BiomeId { get; }

        /// <summary>모은 서로 다른 아이템 수.</summary>
        public int Count { get; }

        /// <summary>열린 단계(0 = 아직 없음).</summary>
        public int Tier { get; }

        /// <summary>다음 단계가 열리는 개수(최고 단계면 0).</summary>
        public int Next { get; }
    }
}
