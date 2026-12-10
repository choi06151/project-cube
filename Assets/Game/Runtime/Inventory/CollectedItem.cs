namespace CUBE.Inventory
{
    /// <summary>누적 아이템 한 칸: 아이템 id 와 개수.</summary>
    public readonly struct CollectedItem
    {
        public CollectedItem(string id, int count)
        {
            Id = id;
            Count = count;
        }

        public string Id { get; }

        public int Count { get; }
    }
}
