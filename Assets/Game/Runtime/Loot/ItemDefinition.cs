using System;

namespace CUBE.Loot
{
    /// <summary>상자 추첨에 필요한 아이템 정보. 이름·효과 같은 표시용 내용은 여기 두지 않는다.</summary>
    public sealed class ItemDefinition
    {
        public ItemDefinition(string id, ItemPool pool, string biomeId)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("id is required", nameof(id));
            }

            if (pool == ItemPool.Biome && string.IsNullOrEmpty(biomeId))
            {
                throw new ArgumentException("a biome item needs a biome id", nameof(biomeId));
            }

            Id = id;
            Pool = pool;
            BiomeId = pool == ItemPool.Biome ? biomeId : null;
        }

        public string Id { get; }

        public ItemPool Pool { get; }

        /// <summary>군계 전용 아이템의 군계 이름. 공용이면 null.</summary>
        public string BiomeId { get; }
    }
}
