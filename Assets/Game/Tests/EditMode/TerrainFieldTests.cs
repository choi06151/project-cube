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
        public void IsSolid_OutsideTheCube_IsAlwaysAir()
        {
            var field = new TerrainField(12345, Slot);
            int size = field.WorldSize;
            Int3[] outside =
            {
                new Int3(-1, 5, 5), new Int3(5, -1, 5), new Int3(5, 5, -1),
                new Int3(size, 5, 5), new Int3(5, size, 5), new Int3(5, 5, size), new Int3(-40, 99, 3),
            };

            foreach (Int3 cell in outside)
            {
                Assert.IsFalse(field.IsSolid(cell), $"{cell}");
            }
        }

        [Test]
        public void Terrain_IsMostlySolidInside_WithCavesAndSurfaceRelief()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, Slot);
                int solid = 0;
                int outerSolid = 0;
                int outerTotal = 0;
                foreach (Int3 cell in AllCells(field.WorldSize))
                {
                    bool isSolid = field.IsSolid(cell);
                    solid += isSolid ? 1 : 0;
                    if (field.DepthOf(cell) == 0)
                    {
                        outerTotal++;
                        outerSolid += isSolid ? 1 : 0;
                    }
                }

                double total = field.WorldSize * field.WorldSize * (double)field.WorldSize;
                Assert.That(solid / total, Is.InRange(0.6, 0.97), $"시드 {seed}: 고체 비율");
                Assert.That(outerSolid / (double)outerTotal, Is.InRange(0.1, 0.9), $"시드 {seed}: 가장 바깥 칸의 고체 비율(기복이 있어야 한다)");
            }
        }

        [Test]
        public void ReliefAt_IsWithinRange_AndNeverStepsMoreThanOneBetweenNeighbors()
        {
            var field = new TerrainField(12345, Slot);
            var directions = new[] { new Int3(1, 0, 0), new Int3(0, 1, 0), new Int3(0, 0, 1) };
            foreach (Int3 cell in AllCells(field.WorldSize))
            {
                int relief = field.ReliefAt(cell);
                Assert.That(relief, Is.InRange(0, TerrainField.MaxRelief), $"{cell}");
                foreach (Int3 step in directions)
                {
                    Int3 next = cell + step;
                    if (field.Contains(next))
                    {
                        Assert.That(System.Math.Abs(relief - field.ReliefAt(next)), Is.LessThanOrEqualTo(1), $"{cell} → {next} 사이에 인공 단차");
                    }
                }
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

            // 슬롯 경계(16, 32 칸)를 가로지르는 이웃 사이의 기복 차가 경계가 아닌 곳과 같은 상한을 지킨다.
            for (int seam = Slot; seam < field.WorldSize; seam += Slot)
            {
                foreach (Int3 cell in AllCells(field.WorldSize))
                {
                    if (cell.X != seam - 1)
                    {
                        continue;
                    }

                    int step = System.Math.Abs(field.ReliefAt(cell) - field.ReliefAt(new Int3(seam, cell.Y, cell.Z)));
                    Assert.That(step, Is.LessThanOrEqualTo(1), $"X 경계 {seam}, 칸 {cell}");
                }
            }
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
        public void Caves_ConnectTheSurfaceToTheInterior()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, Slot);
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
                    if (field.DepthOf(current) > TerrainField.MaxRelief)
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
                    if (field.DepthOf(cell) > TerrainField.MaxRelief)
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
