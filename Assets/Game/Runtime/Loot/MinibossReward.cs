namespace CUBE.Loot
{
    /// <summary>중간보스 보상 하나.</summary>
    public readonly struct MinibossReward
    {
        public MinibossReward(MinibossRewardKind kind, string id)
        {
            Kind = kind;
            Id = id;
        }

        public MinibossRewardKind Kind { get; }

        /// <summary>주무기 ID 또는 누적 아이템 ID. 보상이 없으면 null.</summary>
        public string Id { get; }
    }
}
