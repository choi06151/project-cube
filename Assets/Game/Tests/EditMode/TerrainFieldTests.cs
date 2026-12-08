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
                // 산이 솟은 만큼 나머지 땅이 깊이 파여서(산 지형 도입, 2026-12-08) 하한을 0.6 → 0.35, 가장 바깥 칸 하한을 0.1 → 0.001 로 낮췄다.
                // PROVISIONAL(확정 아님): 시험용 기준이다. 정상(기복 0)만 가장 바깥 칸이 고체라서 그 비율이 작다(시드 777 은 약 0.005).
                Assert.That(solid / total, Is.InRange(0.35, 0.97), $"시드 {seed}: 고체 비율");
                Assert.That(outerSolid / (double)outerTotal, Is.InRange(0.001, 0.9), $"시드 {seed}: 가장 바깥 칸의 고체 비율(기복이 있어야 한다)");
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
        public void SurfaceRelief_HasMountainPeaksAndLowlands_ForEverySeed()
        {
            // 겉면 칸의 기복이 작을수록 높은 땅이다. 0 이면 큐브 원래 겉면 높이까지 솟은 정상이다.
            // PROVISIONAL(확정 아님): 아래 기준 수치는 시험용이다.
            foreach (int seed in new[] { 12345, 1, 777, 2024, 31337 })
            {
                var field = new TerrainField(seed, Slot);
                int total = 0;
                int peak = 0;
                int lowland = 0;
                int minRelief = TerrainField.MaxRelief;
                int maxRelief = 0;
                foreach (Int3 cell in AllCells(field.WorldSize))
                {
                    if (field.DepthOf(cell) != 0)
                    {
                        continue;
                    }

                    int relief = field.ReliefAt(cell);
                    total++;
                    peak += relief <= 1 ? 1 : 0;
                    lowland += relief >= TerrainField.MaxRelief / 2 ? 1 : 0;
                    minRelief = System.Math.Min(minRelief, relief);
                    maxRelief = System.Math.Max(maxRelief, relief);
                }

                Assert.AreEqual(0, minRelief, $"시드 {seed}: 정상이 원래 겉면 높이까지 솟은 곳이 없다");
                Assert.That(maxRelief - minRelief, Is.GreaterThanOrEqualTo(6), $"시드 {seed}: 가장 높은 곳과 낮은 곳의 차(칸)가 산이라 하기엔 작다");
                // 봉우리가 큐브 밖으로 솟는 모델(2026-12-08)로 바뀌며 산 비율 상한 0.30 → 0.75, 낮은 땅 비율 하한 0.40 → 0.10 으로 풀었다(PROVISIONAL).
                Assert.That(peak / (double)total, Is.InRange(0.02, 0.75), $"시드 {seed}: 산(기복 ≤1) 비율");
                Assert.That(lowland / (double)total, Is.GreaterThanOrEqualTo(0.10), $"시드 {seed}: 낮은 땅(기복 ≥ 최대의 절반) 비율이 너무 적다");
            }
        }

        private static readonly Int3[] FaceNormals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        // 면 위의 칸(a, b)에서 가장 바깥 칸(깊이 0)을 돌려준다. 법선 축이 아닌 두 축에 a, b 를 차례로 넣는다.
        private static Int3 SurfaceCell(Int3 normal, int a, int b, int size)
        {
            int last = size - 1;
            if (normal.X != 0)
            {
                return new Int3(normal.X > 0 ? last : 0, a, b);
            }

            if (normal.Y != 0)
            {
                return new Int3(a, normal.Y > 0 ? last : 0, b);
            }

            return new Int3(a, b, normal.Z > 0 ? last : 0);
        }

        private static int FloorDiv(int value, int divisor)
        {
            int quotient = value / divisor;
            return (value % divisor != 0 && (value < 0) != (divisor < 0)) ? quotient - 1 : quotient;
        }

        [Test]
        public void Peaks_StickOutOfTheCube_AndAreSolidColumnsStandingOnSolidGround()
        {
            // PROVISIONAL(확정 아님): 시험용 기준. 봉우리는 큐브 원래 겉면 밖으로 솟아도 된다(디렉터 결정 2026-12-08).
            foreach (int seed in new[] { 12345, 1, 777, 2024, 31337 })
            {
                var field = new TerrainField(seed, Slot);
                int size = field.WorldSize;
                int columns = 0;
                int tallest = 0;
                foreach (Int3 normal in FaceNormals)
                {
                    for (int a = 0; a < size; a++)
                    {
                        for (int b = 0; b < size; b++)
                        {
                            Int3 surface = SurfaceCell(normal, a, b, size);
                            int peak = field.ProtrusionAt(surface, normal);
                            Assert.That(peak, Is.InRange(0, TerrainField.MaxProtrusion), $"시드 {seed} {surface}");
                            if (peak == 0)
                            {
                                continue;
                            }

                            columns++;
                            tallest = System.Math.Max(tallest, peak);
                            Assert.IsTrue(field.IsSolid(surface), $"시드 {seed} {surface}: 봉우리 발치가 비어 있다(공중에 뜬 봉우리)");
                            for (int k = 1; k <= peak; k++)
                            {
                                Assert.IsTrue(field.IsSolidExtended(surface + Scale(normal, k)), $"시드 {seed} {surface} 위 {k}칸");
                            }

                            Assert.IsFalse(field.IsSolidExtended(surface + Scale(normal, peak + 1)), $"시드 {seed} {surface}: 봉우리 위가 비어야 한다");
                        }
                    }
                }

                Assert.That(columns, Is.GreaterThanOrEqualTo(40), $"시드 {seed}: 솟은 열이 너무 적다");
                Assert.That(tallest, Is.GreaterThanOrEqualTo(4), $"시드 {seed}: 가장 높은 봉우리(칸)가 낮다");
            }
        }

        [Test]
        public void Peaks_NeverStepMoreThanOneBetweenNeighbors_AndShrinkToZeroAtTheCubeEdge()
        {
            var field = new TerrainField(12345, Slot);
            int size = field.WorldSize;
            foreach (Int3 normal in FaceNormals)
            {
                for (int a = 0; a < size; a++)
                {
                    for (int b = 0; b < size; b++)
                    {
                        int peak = field.ProtrusionAt(SurfaceCell(normal, a, b, size), normal);
                        if (a == 0 || b == 0 || a == size - 1 || b == size - 1)
                        {
                            Assert.AreEqual(0, peak, $"면 {normal} 가장자리 ({a},{b}): 큐브 모서리에서는 솟지 않는다");
                        }

                        if (a + 1 < size)
                        {
                            Assert.That(System.Math.Abs(peak - field.ProtrusionAt(SurfaceCell(normal, a + 1, b, size), normal)), Is.LessThanOrEqualTo(1), $"면 {normal} ({a},{b})");
                        }

                        if (b + 1 < size)
                        {
                            Assert.That(System.Math.Abs(peak - field.ProtrusionAt(SurfaceCell(normal, a, b + 1, size), normal)), Is.LessThanOrEqualTo(1), $"면 {normal} ({a},{b})");
                        }
                    }
                }
            }
        }

        [Test]
        public void IsSolidExtended_IsEmptyBeyondTheCubeEdgesAndAboveTheMaximumPeak()
        {
            var field = new TerrainField(12345, Slot);
            int size = field.WorldSize;
            for (int a = 0; a < size; a++)
            {
                Assert.IsFalse(field.IsSolidExtended(new Int3(-1, -1, a)), "모서리 밖(두 축이 바깥)은 비어 있다");
                Assert.IsFalse(field.IsSolidExtended(new Int3(size, a, size)), "모서리 밖(두 축이 바깥)은 비어 있다");
                Assert.IsFalse(field.IsSolidExtended(new Int3(a, size + TerrainField.MaxProtrusion, 5)), "최대 봉우리 높이 위는 비어 있다");
            }
        }

        [Test]
        public void InitialPlacement_ExtendedWorld_ReadsTheSameAsTheSourceTerrain()
        {
            var field = new TerrainField(12345, Slot);
            CubePlacement placement = CubePlacement.CreateInitial();
            int margin = TerrainField.MaxProtrusion;
            int outsideSolid = 0;
            for (int z = -margin; z < field.WorldSize + margin; z++)
            {
                for (int y = -margin; y < field.WorldSize + margin; y++)
                {
                    for (int x = -margin; x < field.WorldSize + margin; x++)
                    {
                        var cell = new Int3(x, y, z);
                        bool direct = field.IsSolidExtended(cell);
                        Assert.AreEqual(direct, field.IsSolidInWorldExtended(placement, cell), $"{cell}");
                        outsideSolid += direct && !field.Contains(cell) ? 1 : 0;
                    }
                }
            }

            Assert.That(outsideSolid, Is.GreaterThan(100), "큐브 밖으로 솟은 칸이 거의 없다");
        }

        [Test]
        public void RotateLayer_PeaksTurnWithTheirSlot_ForEveryAxisAndLayer()
        {
            // 슬롯 8칸 월드(24)는 산 주기(48)보다 작아 봉우리가 안 생길 수 있어서 실제 크기(16)와 봉우리가 많은 시드를 쓴다.
            var field = new TerrainField(12345, Slot);
            CubePlacement before = CubePlacement.CreateInitial();
            int size = field.WorldSize;
            int offset = size - 1;
            int margin = TerrainField.MaxProtrusion;
            int totalMoved = 0;

            foreach (Axis axis in new[] { Axis.X, Axis.Y, Axis.Z })
            {
                for (int layer = 0; layer < CubePlacement.AxisLength; layer++)
                {
                    CubePlacement after = before.RotateLayer(axis, layer, 1);
                    Orientation turn = Orientation.Rotation(axis, 1);
                    int movedOutside = 0;

                    for (int z = -margin; z < size + margin; z++)
                    {
                        for (int y = -margin; y < size + margin; y++)
                        {
                            for (int x = -margin; x < size + margin; x++)
                            {
                                var cell = new Int3(x, y, z);
                                int layerOfCell = System.Math.Min(CubePlacement.AxisLength - 1, System.Math.Max(0, FloorDiv(cell.Get(axis), Slot)));
                                Int3 expectedCell = cell;
                                if (layerOfCell == layer)
                                {
                                    Int3 centered = new Int3((2 * cell.X) - offset, (2 * cell.Y) - offset, (2 * cell.Z) - offset);
                                    Int3 rotated = turn.Apply(centered);
                                    expectedCell = new Int3((rotated.X + offset) / 2, (rotated.Y + offset) / 2, (rotated.Z + offset) / 2);
                                }

                                bool was = field.IsSolidInWorldExtended(before, cell);
                                Assert.AreEqual(was, field.IsSolidInWorldExtended(after, expectedCell), $"{axis} 축 {layer}층 회전: {cell} 의 봉우리가 {expectedCell} 로 가지 않았다");
                                movedOutside += was && !field.Contains(cell) && expectedCell != cell ? 1 : 0;
                            }
                        }
                    }

                    totalMoved += movedOutside;
                }
            }

            // 아무것도 안 하는 구현을 거른다: 층을 돌리면 큐브 밖 봉우리 중 일부는 실제로 다른 자리로 옮겨 가야 한다.
            Assert.That(totalMoved, Is.GreaterThan(100), "회전으로 옮겨 간 큐브 밖 봉우리가 거의 없다");
        }

        [Test]
        public void ManyRandomTurns_ExtendedWorld_NeverHasFloatingPeaks_AndRestoresAfterReversing()
        {
            var field = new TerrainField(12345, Slot);
            CubePlacement start = CubePlacement.CreateInitial();
            var moves = ScrambleHelper.CreateMoves(5, 20);
            CubePlacement scrambled = ScrambleHelper.Apply(start, moves);
            CubePlacement restored = ScrambleHelper.ApplyReversed(scrambled, moves);
            int size = field.WorldSize;
            int margin = TerrainField.MaxProtrusion;
            int outsideSolid = 0;

            for (int z = -margin; z < size + margin; z++)
            {
                for (int y = -margin; y < size + margin; y++)
                {
                    for (int x = -margin; x < size + margin; x++)
                    {
                        var cell = new Int3(x, y, z);
                        Assert.AreEqual(field.IsSolidInWorldExtended(start, cell), field.IsSolidInWorldExtended(restored, cell), $"되돌렸는데 {cell} 가 다르다");

                        if (field.Contains(cell) || !field.IsSolidInWorldExtended(scrambled, cell))
                        {
                            continue;
                        }

                        outsideSolid++;

                        // 큐브 밖의 고체는 바로 안쪽(큐브 쪽) 칸으로 이어져 있어야 한다.
                        Int3 inward = cell;
                        if (x < 0 || x >= size)
                        {
                            inward = new Int3(x < 0 ? x + 1 : x - 1, y, z);
                        }
                        else if (y < 0 || y >= size)
                        {
                            inward = new Int3(x, y < 0 ? y + 1 : y - 1, z);
                        }
                        else
                        {
                            inward = new Int3(x, y, z < 0 ? z + 1 : z - 1);
                        }

                        Assert.IsTrue(field.IsSolidInWorldExtended(scrambled, inward), $"섞은 뒤 {cell} 의 봉우리가 공중에 떠 있다");
                    }
                }
            }

            Assert.That(outsideSolid, Is.GreaterThan(50), "섞은 뒤 큐브 밖 봉우리가 거의 없다");
        }

        private static Int3 Scale(Int3 direction, int amount)
        {
            return new Int3(direction.X * amount, direction.Y * amount, direction.Z * amount);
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
