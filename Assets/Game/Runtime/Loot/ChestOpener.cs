using System;
using System.Collections.Generic;
using CUBE.Inventory;

namespace CUBE.Loot
{
    /// <summary>
    /// 상자 열기 확정 절차: 이미 열렸는지 확인 → 추첨 → 보유 목록에 등록 → 열림 기록. 연출은 이 결과를 받아 보여 주기만 한다.
    /// </summary>
    public sealed class ChestOpener
    {
        private readonly HashSet<string> _opened = new();

        private readonly ItemCatalog _catalog;
        private readonly int _worldSeed;
        private readonly CollectedItems _inventory;

        public ChestOpener(ItemCatalog catalog, int worldSeed, CollectedItems inventory)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _worldSeed = worldSeed;
        }

        public bool IsOpened(string chestId)
        {
            return _opened.Contains(chestId);
        }

        /// <summary>상자를 연다. 결과는 이 호출에서 확정되며 보유 목록에도 바로 들어간다. 열린 상자는 다시 열 수 없다.</summary>
        public ChestOpenResult Open(string chestId, string biomeId)
        {
            if (string.IsNullOrEmpty(chestId))
            {
                throw new ArgumentException("chest id is required", nameof(chestId));
            }

            if (!_opened.Add(chestId))
            {
                return new ChestOpenResult(ChestOpenStatus.AlreadyOpened, null);
            }

            ItemDefinition item = LootRoller.Roll(_catalog, _worldSeed, chestId, biomeId, _inventory);
            if (item == null)
            {
                return new ChestOpenResult(ChestOpenStatus.PoolExhausted, null);
            }

            _inventory.Add(item.Id);
            return new ChestOpenResult(ChestOpenStatus.Opened, item);
        }
    }
}
