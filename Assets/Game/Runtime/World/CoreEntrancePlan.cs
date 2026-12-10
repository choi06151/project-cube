using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>지하 방 안에 숨겨진 최종 코어 입구 1곳.</summary>
    public readonly struct CoreEntranceSpot
    {
        public CoreEntranceSpot(string id, Int3 sourceCell, int slotId)
        {
            Id = id;
            SourceCell = sourceCell;
            SlotId = slotId;
        }

        public string Id { get; }

        public Int3 SourceCell { get; }

        public int SlotId { get; }
    }

    /// <summary>
    /// 코어 인접 슬롯 중 일부 지하 방에 숨은 최종 코어 입구(1~2곳)를 시드로 결정한다(PRD 확정).
    /// 원본 지형 좌표로 저장하므로 층을 회전하면 소속 슬롯과 함께 이동한다.
    /// </summary>
    public sealed class CoreEntrancePlan
    {
        private readonly List<CoreEntranceSpot> _spots;

        private CoreEntrancePlan(List<CoreEntranceSpot> spots)
        {
            _spots = spots;
        }

        public IReadOnlyList<CoreEntranceSpot> Spots => _spots;

        public static CoreEntrancePlan ForTerrain(TerrainField terrain)
        {
            if (terrain == null)
            {
                throw new ArgumentNullException(nameof(terrain));
            }

            var candidates = new List<(Int3 Cell, int SlotId, int Priority)>();
            int size = terrain.SlotSize;
            int max = CubePlacement.AxisLength - 1;

            foreach (CaveRoom room in terrain.CaveRooms)
            {
                Int3 center = room.Center;
                if (!terrain.Contains(center))
                {
                    continue;
                }

                int sx = Math.Max(0, Math.Min(max, center.X / size));
                int sy = Math.Max(0, Math.Min(max, center.Y / size));
                int sz = Math.Max(0, Math.Min(max, center.Z / size));
                int slotId = CubePlacement.IdOf(new Int3(sx, sy, sz));
                bool coreAdjacent = Math.Abs(sx - 1) + Math.Abs(sy - 1) + Math.Abs(sz - 1) <= 1;
                int priority = (coreAdjacent ? 10 : 0) + (room.Kind == CaveRoomKind.Dungeon ? 5 : room.Kind == CaveRoomKind.Queen ? 3 : 1);
                Int3 floorCell = new(center.X, Math.Max(1, room.Min.Y), center.Z);
                candidates.Add((floorCell, slotId, priority));
            }

            candidates.Sort((a, b) => b.Priority.CompareTo(a.Priority));

            var spots = new List<CoreEntranceSpot>();
            int targetCount = Math.Min(2, candidates.Count);
            for (int i = 0; i < targetCount; i++)
            {
                spots.Add(new CoreEntranceSpot($"core-entrance-{i}", candidates[i].Cell, candidates[i].SlotId));
            }

            // 소형 테스트 큐브 등에서 방이 전혀 없으면 코어 인접 안전한 내부 칸 1개를 폴백으로 사용한다.
            if (spots.Count == 0)
            {
                int mid = terrain.WorldSize / 2;
                var fallback = new Int3(mid, Math.Max(1, mid - (size / 2)), mid);
                spots.Add(new CoreEntranceSpot("core-entrance-0", fallback, CubePlacement.CoreSlotId));
            }

            return new CoreEntrancePlan(spots);
        }
    }
}
