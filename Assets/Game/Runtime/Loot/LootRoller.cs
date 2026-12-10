using System.Collections.Generic;
using CUBE.Inventory;

namespace CUBE.Loot
{
    /// <summary>상자 하나가 줄 아이템을 정한다. 같은 (시드, 상자, 군계, 보유 목록)이면 항상 같은 결과.</summary>
    public static class LootRoller
    {
        // PROVISIONAL(확정 아님): "군계 전용 : 공용 = 4 : 6"(게임 디렉터 2026-12-10)의 군계 전용 쪽 비율.
        public const int BiomePercent = 40;

        /// <summary>보유하지 않은 아이템 중에서 하나. 한쪽 풀이 비면 다른 쪽에서, 둘 다 비면 null.</summary>
        public static ItemDefinition Roll(ItemCatalog catalog, int worldSeed, string chestId, string biomeId, CollectedItems owned)
        {
            var biomeLeft = new List<ItemDefinition>();
            foreach (ItemDefinition item in catalog.ForBiome(biomeId))
            {
                if (!owned.Contains(item.Id))
                {
                    biomeLeft.Add(item);
                }
            }

            var commonLeft = new List<ItemDefinition>();
            foreach (ItemDefinition item in catalog.Common)
            {
                if (!owned.Contains(item.Id))
                {
                    commonLeft.Add(item);
                }
            }

            if (biomeLeft.Count == 0 && commonLeft.Count == 0)
            {
                return null;
            }

            // 상자마다 따로 만든 난수라 열어 본 순서와 무관하다. 풀을 먼저 고르고, 고른 풀 안에서 균등하게 뽑는다.
            var random = new LootRandom(worldSeed, chestId, 1);
            bool fromBiome = random.Next(100) < BiomePercent;
            List<ItemDefinition> pool = (fromBiome && biomeLeft.Count > 0) || commonLeft.Count == 0 ? biomeLeft : commonLeft;
            return pool[random.Next(pool.Count)];
        }
    }
}
