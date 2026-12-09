using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 큐브 원본 3D 지형(<see cref="TerrainField"/>) 검증: 결정성, 겉면 기복, 동굴 입구, 슬롯 경계 연속성, 지형이 슬롯과 함께 이동.
    /// </summary>
    public class TerrainFieldTests
    {
        // PROVISIONAL(확정 아님): 시험용 슬롯 크기. 무거운 검사는 작은 크기(8)를 쓴다.
        private const int Slot = 16;
        private const int SmallSlot = 8;
        private const int CaveSlot = 40; // 굴 망이 들어갈 만큼 큰 슬롯
        private static readonly int[] SampleSeeds = { 12345, 1, 777 };

        private static IEnumerable<Int3> AllCells(int size)
        {
            for (int z = 0; z < size; z++)
            {
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        yield return new Int3(x, y, z);
                    }
                }
            }
        }

        private static bool[] SolidGrid(TerrainField field)
        {
            int size = field.WorldSize;
            var grid = new bool[size * size * size];
            foreach (Int3 cell in AllCells(size))
            {
                grid[cell.X + (size * (cell.Y + (size * cell.Z)))] = field.IsSolid(cell);
            }

            return grid;
        }

        private static bool[] SolidGridInWorld(TerrainField field, CubePlacement placement)
        {
            int size = field.WorldSize;
            var grid = new bool[size * size * size];
            foreach (Int3 cell in AllCells(size))
            {
                grid[cell.X + (size * (cell.Y + (size * cell.Z)))] = field.IsSolidInWorld(placement, cell);
            }

            return grid;
        }

        [Test]
        public void IsSolid_SameSeed_GivesIdenticalGrid()
        {
            foreach (int seed in SampleSeeds)
            {
                CollectionAssert.AreEqual(SolidGrid(new TerrainField(seed, Slot)), SolidGrid(new TerrainField(seed, Slot)), $"시드 {seed}");
            }
        }

        [Test]
        public void IsSolid_DifferentSeeds_GiveDifferentTerrain()
        {
            bool[] a = SolidGrid(new TerrainField(1, Slot));
            bool[] b = SolidGrid(new TerrainField(2, Slot));

            int different = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    different++;
                }
            }

            Assert.That(different, Is.GreaterThan(a.Length / 50), "시드가 달라도 지형이 거의 같다");
        }

        [Test]
        public void IsSolid_BeyondTheHighestPeak_IsAlwaysAir()
        {
            var field = new TerrainField(12345, Slot);
            int size = field.WorldSize;
            int far = field.MaxProtrusion + 1;
            Int3[] outside =
            {
                new Int3(-far, 5, 5), new Int3(5, -far, 5), new Int3(5, 5, -far),
                new Int3(size + far, 5, 5), new Int3(5, size + far, 5), new Int3(5, 5, size + far), new Int3(-400, 999, 3),
            };

            foreach (Int3 cell in outside)
            {
                Assert.IsFalse(field.IsSolid(cell), $"{cell}");
            }
        }
        [Test]
        public void Terrain_IsASolidBodyFloatingInAnAirMargin_WithCaves()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, Slot);
                int solid = 0;
                int marginSolid = 0;
                var topHeights = new HashSet<int>();
                foreach (Int3 cell in AllCells(field.WorldSize))
                {
                    bool isSolid = field.IsSolid(cell);
                    solid += isSolid ? 1 : 0;
                    marginSolid += isSolid && field.DepthOf(cell) < TerrainField.MinRelief && !field.IsMountainCell(cell) ? 1 : 0; // 산은 상자 밖까지 솟는 특수 지형이라 제외
                }

                int last = field.WorldSize - 1;
                for (int x = 0; x < field.WorldSize; x++)
                {
                    for (int z = 0; z < field.WorldSize; z++)
                    {
                        int y = last;
                        while (y >= 0 && !field.IsSolid(new Int3(x, y, z)))
                        {
                            y--;
                        }

                        topHeights.Add(y);
                    }
                }

                double total = field.WorldSize * field.WorldSize * (double)field.WorldSize;
                Assert.That(TerrainField.MinRelief, Is.GreaterThanOrEqualTo(3), "상자 겉에 여유 공간이 없어 지형이 큐브 윗높이에 눌린다");
                Assert.That(solid / total, Is.InRange(0.2, 0.8), $"시드 {seed}: 고체 비율");
                Assert.AreEqual(0, marginSolid, $"시드 {seed}: 큐브 상자 겉(여유 공간)에 땅이 닿았다. 윤곽이 상자로 보인다");
                Assert.That(topHeights.Count, Is.GreaterThanOrEqualTo(6), $"시드 {seed}: 윗면 높이가 다양하지 않다(윤곽이 평평하다)");
            }
        }


        [Test]
        public void ReliefAt_IsWithinRange()
        {
            // 단차 규칙은 지형 성격마다 다르다(SlotTerrainStyleTests).
            var field = new TerrainField(12345, Slot);
            foreach (Int3 cell in AllCells(field.WorldSize))
            {
                Assert.That(field.ReliefAt(cell), Is.InRange(-field.MaxProtrusion, field.MaxRelief), $"{cell}");
            }
        }

        [Test]
        public void InitialPlacement_SlotSeams_HaveNoArtificialStep()
        {
            var field = new TerrainField(12345, Slot);
            CubePlacement placement = CubePlacement.CreateInitial();
            bool[] direct = SolidGrid(field);
            bool[] viaPlacement = SolidGridInWorld(field, placement);

            CollectionAssert.AreEqual(direct, viaPlacement, "최초 배치에서 슬롯별로 읽은 결과가 연속 함수를 그대로 읽은 결과와 다르다");
        }

        [Test]
        public void RotateLayer_TerrainMovesWithItsSlot_ForEveryAxisAndLayer()
        {
            var field = new TerrainField(12345, SmallSlot);
            CubePlacement before = CubePlacement.CreateInitial();
            bool[] gridBefore = SolidGridInWorld(field, before);
            int size = field.WorldSize;
            int offset = size - 1;

            foreach (Axis axis in new[] { Axis.X, Axis.Y, Axis.Z })
            {
                for (int layer = 0; layer < CubePlacement.AxisLength; layer++)
                {
                    CubePlacement after = before.RotateLayer(axis, layer, 1);
                    bool[] gridAfter = SolidGridInWorld(field, after);
                    Orientation turn = Orientation.Rotation(axis, 1);

                    foreach (Int3 cell in AllCells(size))
                    {
                        int axisCoordinate = cell.Get(axis) / SmallSlot;
                        Int3 expectedCell = cell;
                        if (axisCoordinate == layer)
                        {
                            // 큐브 중심을 기준으로 90° 돌린 위치(정수 좌표는 2배 해서 다룬다).
                            Int3 centered = new Int3((2 * cell.X) - offset, (2 * cell.Y) - offset, (2 * cell.Z) - offset);
                            Int3 rotated = turn.Apply(centered);
                            expectedCell = new Int3((rotated.X + offset) / 2, (rotated.Y + offset) / 2, (rotated.Z + offset) / 2);
                        }

                        int fromIndex = cell.X + (size * (cell.Y + (size * cell.Z)));
                        int toIndex = expectedCell.X + (size * (expectedCell.Y + (size * expectedCell.Z)));
                        Assert.AreEqual(gridBefore[fromIndex], gridAfter[toIndex], $"{axis} 축 {layer}층 회전: {cell} 의 지형이 {expectedCell} 로 가지 않았다");
                    }
                }
            }
        }

        [Test]
        public void ManyRandomTurns_ThenReversed_RestoresEveryCell()
        {
            var field = new TerrainField(777, SmallSlot);
            CubePlacement start = CubePlacement.CreateInitial();
            var moves = ScrambleHelper.CreateMoves(11, 25);
            CubePlacement scrambled = ScrambleHelper.Apply(start, moves);
            CubePlacement restored = ScrambleHelper.ApplyReversed(scrambled, moves);

            CollectionAssert.AreEqual(SolidGridInWorld(field, start), SolidGridInWorld(field, restored));
            CollectionAssert.AreNotEqual(SolidGridInWorld(field, start), SolidGridInWorld(field, scrambled), "섞었는데 지형 배치가 그대로다");
        }

        [Test]
        public void Caves_AreRoofedChambersBelowTheSurface_NotJustPits()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, CaveSlot);
                int caveCells = 0;
                int roofed = 0;
                int deepTotal = 0;
                int deepAir = 0;
                foreach (Int3 cell in AllCells(field.WorldSize))
                {
                    if (field.IsMountainCell(cell))
                    {
                        continue; // 산 밑은 지붕 기준이 상자 겉이라 따로 본다.
                    }

                    int depth = field.DepthOf(cell);
                    int relief = field.ReliefAt(cell);
                    bool air = !field.IsSolid(cell);
                    if (air && depth >= relief)
                    {
                        caveCells++;
                        roofed += depth >= relief + 2 ? 1 : 0;
                    }

                    if (depth > field.MaxRelief + 2)
                    {
                        deepTotal++;
                        deepAir += air ? 1 : 0;
                    }
                }

                Assert.That(deepAir / (double)deepTotal, Is.InRange(0.05, 0.35), $"시드 {seed}: 안쪽 동굴 비율");
                Assert.That(roofed / (double)caveCells, Is.GreaterThanOrEqualTo(0.85), $"시드 {seed}: 동굴 대부분이 지붕 없는 구덩이다");
            }
        }

        [Test]
        public void Caves_ConnectTheSurfaceToTheInterior()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, CaveSlot);
                int size = field.WorldSize;
                var visited = new bool[size * size * size];
                var queue = new Queue<Int3>();

                // 바깥(큐브 밖)과 맞닿은 빈 칸에서 출발해 빈 칸만 따라 퍼진다.
                foreach (Int3 cell in AllCells(size))
                {
                    if (field.DepthOf(cell) == 0 && !field.IsSolid(cell))
                    {
                        visited[cell.X + (size * (cell.Y + (size * cell.Z)))] = true;
                        queue.Enqueue(cell);
                    }
                }

                var steps = new[] { new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1) };
                int deepReached = 0;
                while (queue.Count > 0)
                {
                    Int3 current = queue.Dequeue();
                    if (field.DepthOf(current) > field.MaxRelief)
                    {
                        deepReached++;
                    }

                    foreach (Int3 step in steps)
                    {
                        Int3 next = current + step;
                        if (!field.Contains(next) || field.IsSolid(next))
                        {
                            continue;
                        }

                        int index = next.X + (size * (next.Y + (size * next.Z)));
                        if (!visited[index])
                        {
                            visited[index] = true;
                            queue.Enqueue(next);
                        }
                    }
                }

                int deepTotal = 0;
                foreach (Int3 cell in AllCells(size))
                {
                    if (field.DepthOf(cell) > field.MaxRelief)
                    {
                        deepTotal++;
                    }
                }

                Assert.That(deepReached, Is.GreaterThan(100), $"시드 {seed}: 겉면 입구에서 기복보다 깊은 안쪽 동굴로 이어지는 통로가 거의 없다");
                Assert.That(deepReached, Is.LessThan(deepTotal / 2), $"시드 {seed}: 안쪽이 대부분 빈 공간이다(동굴이 아니라 빈 상자)");
            }
        }
    }
}
