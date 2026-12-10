using System.Collections.Generic;
using System.Linq;
using CUBE.Loot;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 상자 배치(디렉터 요청 2026-12-10: 지하 던전 방과 지상 둘 다). 슬롯마다 <see cref="ChestCountPolicy"/> 개수를 지상·던전에 나눠 놓는다.
    /// 나누는 비율·간격은 PROVISIONAL 이다.
    /// </summary>
    public class ChestPlannerTests
    {
        private const int Slot = 40;
        private static readonly int[] Seeds = { 1, 12345, 99999 };

        [Test]
        public void SourceToWorld_UndoesWorldToSource_AfterLayerRotations()
        {
            CubePlacement placement = CubePlacement.CreateInitial()
                .RotateLayer(Axis.Y, 2, 1)
                .RotateLayer(Axis.X, 0, 3)
                .RotateLayer(Axis.Z, 1, 2);
            const int size = 5;
            int total = size * CubePlacement.AxisLength;
            for (int x = 0; x < total; x += 2)
            {
                for (int y = 0; y < total; y += 3)
                {
                    for (int z = 0; z < total; z++)
                    {
                        var world = new Int3(x, y, z);
                        Int3 source = SlotCellMapper.WorldCellToSourceCell(placement, world, size);
                        Assert.AreEqual(world, SlotCellMapper.SourceCellToWorldCell(placement, source, size), $"{world}");
                    }
                }
            }
        }

        [Test]
        public void Plan_IsDeterministic_AndSeedsDiffer()
        {
            string first = string.Join(";", ChestPlanner.Plan(new TerrainField(1, Slot)).Select(s => s.Id));
            string again = string.Join(";", ChestPlanner.Plan(new TerrainField(1, Slot)).Select(s => s.Id));
            string other = string.Join(";", ChestPlanner.Plan(new TerrainField(2, Slot)).Select(s => s.Id));
            Assert.IsNotEmpty(first);
            Assert.AreEqual(first, again);
            Assert.AreNotEqual(first, other);
        }

        [Test]
        public void Plan_IdsAndCellsAreUnique()
        {
            foreach (int seed in Seeds)
            {
                IReadOnlyList<ChestSpot> spots = ChestPlanner.Plan(new TerrainField(seed, Slot));
                Assert.AreEqual(spots.Count, spots.Select(s => s.Id).Distinct().Count(), $"시드 {seed}: 번호 중복");
                Assert.AreEqual(spots.Count, spots.Select(s => s.SourceCell).Distinct().Count(), $"시드 {seed}: 칸 중복");
            }
        }

        [Test]
        public void Plan_NeverExceedsTheCountPolicy_AndFillsOuterSlots()
        {
            foreach (int seed in Seeds)
            {
                var terrain = new TerrainField(seed, Slot);
                IReadOnlyList<ChestSpot> spots = ChestPlanner.Plan(terrain);
                for (int id = 0; id < CubePlacement.SlotCount; id++)
                {
                    Int3 position = CubePlacement.OriginalPositionOf(id);
                    string key = $"{position.X},{position.Y},{position.Z}";
                    int wanted = ChestCountPolicy.CountFor(seed, key);
                    int placed = spots.Count(s => s.SlotKey == key);
                    Assert.LessOrEqual(placed, wanted, $"시드 {seed} 슬롯 {key}: 정책보다 많다");
                    bool outer = position.X != 1 || position.Y != 1 || position.Z != 1;
                    if (outer)
                    {
                        Assert.AreEqual(wanted, placed, $"시드 {seed} 슬롯 {key}: 바깥 슬롯은 정책 개수를 다 채운다");
                    }
                }
            }
        }

        [Test]
        public void SurfaceSpots_StandOnOpenGround_OnTheOuterShell()
        {
            int count = 0;
            foreach (int seed in Seeds)
            {
                var terrain = new TerrainField(seed, Slot);
                foreach (ChestSpot spot in ChestPlanner.Plan(terrain).Where(s => s.Place == ChestPlace.Surface))
                {
                    count++;
                    Int3 cell = spot.SourceCell;
                    FaceDown(terrain, cell, out Int3 down);
                    Assert.IsFalse(terrain.IsSolid(cell), $"{spot.Id}: 서 있는 칸이 막혀 있다");
                    Assert.IsTrue(terrain.IsSolid(cell + down), $"{spot.Id}: 발 밑이 땅이 아니다");
                    Assert.AreEqual(CaveKind.None, terrain.CaveKindAt(cell), $"{spot.Id}: 굴 속이다");
                    Assert.AreEqual(CaveKind.None, terrain.CaveKindAt(cell + down), $"{spot.Id}: 굴 입구 위다");
                    Assert.LessOrEqual(terrain.DepthOf(cell + down), terrain.MaxRelief + 1, $"{spot.Id}: 겉이 아니라 깊은 곳이다");
                }
            }

            Assert.Greater(count, 20, "지상 상자가 너무 적다");
        }

        [Test]
        public void Plan_KeepsEveryChestInsideTheWorldBox_EvenOnMountainSeeds()
        {
            // 산이 상자 밖으로 솟은 곳에 놓으면 슬롯 칸 변환이 월드 밖 칸을 받아 터진다(게임에서 확인된 오류).
            for (int seed = 1; seed <= 40; seed++)
            {
                var terrain = new TerrainField(seed, Slot);
                foreach (ChestSpot spot in ChestPlanner.Plan(terrain))
                {
                    Assert.IsTrue(terrain.Contains(spot.SourceCell), $"시드 {seed}: {spot.Id} 가 월드 밖이다");
                    Assert.IsTrue(
                        terrain.Contains(spot.SourceCell + new Int3(0, -1, 0)) || spot.Place == ChestPlace.Surface,
                        $"시드 {seed}: {spot.Id}");
                }
            }
        }

        [Test]
        public void DungeonSpots_StandOnTheFloorOfADungeonRoom()
        {
            int count = 0;
            foreach (int seed in Seeds)
            {
                var terrain = new TerrainField(seed, Slot);
                foreach (ChestSpot spot in ChestPlanner.Plan(terrain).Where(s => s.Place == ChestPlace.Dungeon))
                {
                    count++;
                    Int3 cell = spot.SourceCell;
                    Assert.IsFalse(terrain.IsSolid(cell), $"{spot.Id}: 서 있는 칸이 막혀 있다");
                    Assert.IsFalse(terrain.IsSolid(cell + new Int3(0, 1, 0)), $"{spot.Id}: 머리 위가 막혀 있다");
                    Assert.IsTrue(terrain.IsSolid(cell + new Int3(0, -1, 0)), $"{spot.Id}: 발 밑이 땅이 아니다");
                    Assert.IsTrue(
                        terrain.CaveRooms.Any(r => r.Kind == CaveRoomKind.Dungeon && Inside(r, cell)),
                        $"{spot.Id}: 던전 방 안이 아니다");
                }
            }

            Assert.Greater(count, 5, "던전 상자가 너무 적다");
        }

        [Test]
        public void EverySlotWithDungeonRooms_GetsADungeonChest()
        {
            var terrain = new TerrainField(12345, Slot);
            IReadOnlyList<ChestSpot> spots = ChestPlanner.Plan(terrain);
            var roomSlots = new HashSet<string>();
            foreach (CaveRoom room in terrain.CaveRooms.Where(r => r.Kind == CaveRoomKind.Dungeon))
            {
                Int3 c = room.Center;
                roomSlots.Add($"{c.X / Slot},{c.Y / Slot},{c.Z / Slot}");
            }

            Assert.IsNotEmpty(roomSlots, "던전 방이 없다");
            foreach (string key in roomSlots)
            {
                Assert.IsTrue(spots.Any(s => s.SlotKey == key && s.Place == ChestPlace.Dungeon), $"슬롯 {key} 에 던전 상자가 없다");
            }
        }

        private static bool Inside(CaveRoom room, Int3 cell)
        {
            return cell.X >= room.Min.X && cell.X <= room.Max.X
                && cell.Y >= room.Min.Y && cell.Y <= room.Max.Y
                && cell.Z >= room.Min.Z && cell.Z <= room.Max.Z;
        }

        // 가장 가까운 바깥 면이 위쪽이다. 그 반대(발 밑) 방향을 돌려준다.
        private static void FaceDown(TerrainField terrain, Int3 cell, out Int3 down)
        {
            int last = terrain.WorldSize - 1;
            int[] c = { cell.X, cell.Y, cell.Z };
            int bestAxis = 0;
            int bestDistance = int.MaxValue;
            int bestSign = 1;
            for (int axis = 0; axis < 3; axis++)
            {
                if (c[axis] < bestDistance)
                {
                    bestDistance = c[axis];
                    bestAxis = axis;
                    bestSign = -1;
                }

                if (last - c[axis] < bestDistance)
                {
                    bestDistance = last - c[axis];
                    bestAxis = axis;
                    bestSign = 1;
                }
            }

            down = new Int3(
                bestAxis == 0 ? -bestSign : 0,
                bestAxis == 1 ? -bestSign : 0,
                bestAxis == 2 ? -bestSign : 0);
        }
    }
}
