namespace CUBE.World
{
    /// <summary>
    /// 지하 방의 종류. 새 종류는 여기에 한 줄 더하고 <see cref="CaveRoomSpec"/> 표에 한 행을 더하면 된다.
    /// </summary>
    public enum CaveRoomKind
    {
        /// <summary>지하 던전 구역의 방(큐브 가운데 쪽, 네모난 방).</summary>
        Dungeon,

        /// <summary>식량 창고(개미굴 가장 얕은 방).</summary>
        FoodStore,

        /// <summary>육아방.</summary>
        Nursery,

        /// <summary>여왕방(개미굴 가장 깊은 방, 굴마다 하나).</summary>
        Queen,

        /// <summary>쓰레기 방.</summary>
        Waste,
    }
}
