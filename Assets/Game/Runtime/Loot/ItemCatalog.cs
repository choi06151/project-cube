using System;
using System.Collections.Generic;

namespace CUBE.Loot
{
    /// <summary>전체 아이템 목록. 등록한 순서가 추첨 순서의 기준이라 같은 목록이면 같은 결과가 나온다.</summary>
    public sealed class ItemCatalog
    {
        private readonly List<ItemDefinition> _common = new();
        private readonly Dictionary<string, List<ItemDefinition>> _byBiome = new();
        private readonly List<ItemDefinition> _all = new();
        private readonly Dictionary<string, ItemDefinition> _byId = new();

        public ItemCatalog(IEnumerable<ItemDefinition> items)
        {
            foreach (ItemDefinition item in items)
            {
                if (_byId.ContainsKey(item.Id))
                {
                    throw new ArgumentException($"duplicate item id {item.Id}", nameof(items));
                }

                _byId.Add(item.Id, item);
                _all.Add(item);

                if (item.Pool == ItemPool.Common)
                {
                    _common.Add(item);
                    continue;
                }

                if (!_byBiome.TryGetValue(item.BiomeId, out List<ItemDefinition> list))
                {
                    list = new List<ItemDefinition>();
                    _byBiome.Add(item.BiomeId, list);
                }

                list.Add(item);
            }
        }

        public IReadOnlyList<ItemDefinition> Common => _common;

        /// <summary>등록 순서대로의 전체 아이템.</summary>
        public IReadOnlyList<ItemDefinition> All => _all;

        /// <summary><paramref name="id"/> 아이템. 목록에 없으면 null.</summary>
        public ItemDefinition Find(string id)
        {
            return id != null && _byId.TryGetValue(id, out ItemDefinition item) ? item : null;
        }

        public IReadOnlyList<ItemDefinition> ForBiome(string biomeId)
        {
            return _byBiome.TryGetValue(biomeId, out List<ItemDefinition> list) ? list : Array.Empty<ItemDefinition>();
        }
    }
}
