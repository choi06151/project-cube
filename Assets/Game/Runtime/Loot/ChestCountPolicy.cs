namespace CUBE.Loot
{
    /// <summary>슬롯 하나에 무작위로 놓을 상자 수: 기준 수 ± 오차(디렉터 결정 2026-12-10).</summary>
    public static class ChestCountPolicy
    {
        // PROVISIONAL(확정 아님): 목표 7개 ±3개. 건물·던전의 고정 상자가 이 수에 포함되는지는 미정.
        public const int Target = 7;
        public const int Tolerance = 3;

        public static int CountFor(int worldSeed, string slotKey)
        {
            var random = new LootRandom(worldSeed, slotKey, 2);
            return Target - Tolerance + random.Next(2 * Tolerance + 1);
        }
    }
}
