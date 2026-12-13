using System;
using System.Collections.Generic;

namespace CUBE.Inventory
{
    /// <summary>
    /// 지금까지 모은 아이템 목록(좌측 누적 줄의 데이터). 먹은 순서대로 칸이 늘고, 같은 id 는 한 칸에 개수로 합쳐진다.
    /// </summary>
    public sealed class CollectedItems
    {
        private readonly List<CollectedItem> _items = new();

        public int Count => _items.Count;

        public CollectedItem this[int index] => _items[index];

        /// <summary><paramref name="id"/> 아이템을 <paramref name="amount"/> 개 더한다. 0 이하면 아무것도 하지 않는다.</summary>
        public void Add(string id, int amount = 1)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("id is required", nameof(id));
            }

            if (amount <= 0)
            {
                return;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id)
                {
                    _items[i] = new CollectedItem(id, _items[i].Count + amount);
                    return;
                }
            }

            _items.Add(new CollectedItem(id, amount));
        }

        /// <summary><paramref name="id"/> 아이템을 한 개라도 가지고 있는가.</summary>
        public bool Contains(string id)
        {
            foreach (CollectedItem item in _items)
            {
                if (item.Id == id)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary><paramref name="id"/> 아이템을 한 개 뺀다. 없으면 false.</summary>
        public bool Remove(string id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id != id)
                {
                    continue;
                }

                if (_items[i].Count > 1)
                {
                    _items[i] = new CollectedItem(id, _items[i].Count - 1);
                }
                else
                {
                    _items.RemoveAt(i);
                }

                return true;
            }

            return false;
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}
