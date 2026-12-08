using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// PRD §4 검증 기준 7(지형이 슬롯과 함께 이동)과 3(복원 시 원래 지형)의 칸 대응 계산.
    /// </summary>
    public class SlotCellMapperTests
    {
        // PROVISIONAL(확정 아님): 시험용 슬롯 한 변 칸 수. 작게 잡아 전수 검사한다.
        private const int SlotSize = 4;
        private const int Total = SlotSize * CubePlacement.AxisLength;

        [Test]
        public void InitialPlacement_MapsEveryCellToItself()
        {
            CubePlacement placement = CubePlacement.CreateInitial();

            foreach (Int3 cell in AllCells())
            {
                Assert.AreEqual(cell, SlotCellMapper.WorldCellToSourceCell(placement, cell, SlotSize));
            }
        }

        [Test]
        public void RotatedPlacement_MapsKnownCellToExpectedSourceCell()
        {
            // 슬롯 (0,1,2) 가 X 축 층 0 +90° 로 (0,0,1) 칸으로 간다(CubePlacementTests 와 같은 사례).
            // 새 슬롯 칸 (0,0,1) 의 지역 (0,0,0) = 월드 (0,0,4). 방향의 역변환으로 원본 지역 (0,0,3) → 원본 월드 (0,4,8)+(0,0,3).
            CubePlacement turned = CubePlacement.CreateInitial().RotateLayer(Axis.X, 0, 1);

            Int3 source = SlotCellMapper.WorldCellToSourceCell(turned, new Int3(0, 0, 4), SlotSize);

            Assert.AreEqual(new Int3(0, 4, 11), source);
        }

        [Test]
        public void ScrambledPlacement_MapsCellsOneToOne()
        {
            CubePlacement placement = ScrambleHelper.Apply(CubePlacement.CreateInitial(), ScrambleHelper.CreateMoves(11, 40));

            var seen = new HashSet<Int3>();
            foreach (Int3 cell in AllCells())
            {
                Int3 source = SlotCellMapper.WorldCellToSourceCell(placement, cell, SlotSize);
                Assert.IsTrue(seen.Add(source), $"원본 칸 {source} 이 두 번 쓰였다");
            }

            Assert.AreEqual(Total * Total * Total, seen.Count);
        }

        [Test]
        public void ScrambledPlacement_TerrainMovesWithItsSlot()
        {
            CubePlacement placement = ScrambleHelper.Apply(CubePlacement.CreateInitial(), ScrambleHelper.CreateMoves(23, 40));

            foreach (Int3 cell in AllCells())
            {
                var slotPosition = new Int3(cell.X / SlotSize, cell.Y / SlotSize, cell.Z / SlotSize);
                int slotId = placement.SlotIdAt(slotPosition);
                Int3 source = SlotCellMapper.WorldCellToSourceCell(placement, cell, SlotSize);
                var sourceSlotPosition = new Int3(source.X / SlotSize, source.Y / SlotSize, source.Z / SlotSize);

                Assert.AreEqual(slotId, CubePlacement.IdOf(sourceSlotPosition), $"월드 칸 {cell}");
            }
        }

        [Test]
        public void ScrambledPlacement_KeepsNeighborsInsideASlotAdjacent()
        {
            CubePlacement placement = ScrambleHelper.Apply(CubePlacement.CreateInitial(), ScrambleHelper.CreateMoves(31, 40));

            foreach (Int3 cell in AllCells())
            {
                foreach (Int3 neighbor in new[] { new Int3(cell.X + 1, cell.Y, cell.Z), new Int3(cell.X, cell.Y + 1, cell.Z), new Int3(cell.X, cell.Y, cell.Z + 1) })
                {
                    bool inWorld = neighbor.X < Total && neighbor.Y < Total && neighbor.Z < Total;
                    bool sameSlot = inWorld
                        && cell.X / SlotSize == neighbor.X / SlotSize
                        && cell.Y / SlotSize == neighbor.Y / SlotSize
                        && cell.Z / SlotSize == neighbor.Z / SlotSize;
                    if (!sameSlot)
                    {
                        continue;
                    }

                    Int3 a = SlotCellMapper.WorldCellToSourceCell(placement, cell, SlotSize);
                    Int3 b = SlotCellMapper.WorldCellToSourceCell(placement, neighbor, SlotSize);
                    int distance = System.Math.Abs(a.X - b.X) + System.Math.Abs(a.Y - b.Y) + System.Math.Abs(a.Z - b.Z);

                    Assert.AreEqual(1, distance, $"{cell} 와 {neighbor}");
                }
            }
        }

        [Test]
        public void ScrambledThenRestored_MapsEveryCellToItself()
        {
            List<ScrambleHelper.Move> moves = ScrambleHelper.CreateMoves(5, 50);
            CubePlacement scrambled = ScrambleHelper.Apply(CubePlacement.CreateInitial(), moves);
            CubePlacement restored = ScrambleHelper.ApplyReversed(scrambled, moves);

            foreach (Int3 cell in AllCells())
            {
                Assert.AreEqual(cell, SlotCellMapper.WorldCellToSourceCell(restored, cell, SlotSize), $"월드 칸 {cell}");
            }
        }

        [Test]
        public void WorldCellToSourceCell_OutsideWorld_Throws()
        {
            CubePlacement placement = CubePlacement.CreateInitial();

            Assert.Throws<System.ArgumentOutOfRangeException>(() => SlotCellMapper.WorldCellToSourceCell(placement, new Int3(Total, 0, 0), SlotSize));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => SlotCellMapper.WorldCellToSourceCell(placement, new Int3(0, -1, 0), SlotSize));
        }

        private static IEnumerable<Int3> AllCells()
        {
            for (int z = 0; z < Total; z++)
            {
                for (int y = 0; y < Total; y++)
                {
                    for (int x = 0; x < Total; x++)
                    {
                        yield return new Int3(x, y, z);
                    }
                }
            }
        }
    }
}
