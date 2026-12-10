namespace CUBE.Loot
{
    /// <summary>상자 열기 결과. <see cref="Item"/> 은 <see cref="ChestOpenStatus.Opened"/> 일 때만 있다.</summary>
    public readonly struct ChestOpenResult
    {
        public ChestOpenResult(ChestOpenStatus status, ItemDefinition item)
        {
            Status = status;
            Item = item;
        }

        public ChestOpenStatus Status { get; }

        public ItemDefinition Item { get; }
    }
}
