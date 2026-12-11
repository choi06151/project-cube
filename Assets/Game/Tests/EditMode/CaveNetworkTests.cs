using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 지하 동굴 망(<see cref="CaveNetwork"/>): 굴은 항상 하나로 이어져 있고(디깅이 없으므로 막힌 주머니가 없다),
    /// 겉에서 들어가는 입구가 면마다 있으며, 깊은 곳에는 던전으로 쓸 수 있는 방이 있다.
    /// </summary>
    public class CaveNetworkTests
    {
        // PROVISIONAL(확정 아님): 시험용 슬롯 크기. 굴 망이 들어갈 만큼 커야 한다.
        private const int Slot = 40;
        private static readonly int[] SampleSeeds = { 12345, 1, 777 };

        private static readonly Int3[] Steps =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private static int IndexOf(TerrainField field, Int3 cell)
        {
            int size = field.WorldSize;
            return cell.X + (size * (cell.Y + (size * cell.Z)));
        }

        // 하늘이 열린 빈칸(지면보다 얕은 칸)에서 빈칸만 따라 퍼뜨린다.
        private static bool[] FloodFromTheSky(TerrainField field)
        {
            int size = field.WorldSize;
            var visited = new bool[size * size * size];
            var queue = new Queue<Int3>();
            for (int z = 0; z < size; z++)
            {
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        var cell = new Int3(x, y, z);
                        if (field.DepthOf(cell) == 0 && !field.IsSolid(cell))
                        {
                            visited[IndexOf(field, cell)] = true;
                            queue.Enqueue(cell);
                        }
                    }
                }
            }

            while (queue.Count > 0)
            {
                Int3 current = queue.Dequeue();
                foreach (Int3 step in Steps)
                {
                    Int3 next = current + step;
                    if (field.Contains(next) && !field.IsSolid(next) && !visited[IndexOf(field, next)])
                    {
                        visited[IndexOf(field, next)] = true;
                        queue.Enqueue(next);
                    }
                }
            }

            return visited;
        }

        [Test]
        public void EveryUndergroundOpening_IsConnectedToTheSurface_NoSealedPockets()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, Slot);
                bool[] reached = FloodFromTheSky(field);
                int caveCells = 0;
                int sealed_ = 0;
                for (int z = 0; z < field.WorldSize; z++)
                {
                    for (int y = 0; y < field.WorldSize; y++)
                    {
                        for (int x = 0; x < field.WorldSize; x++)
                        {
                            var cell = new Int3(x, y, z);
                            if (field.IsSolid(cell) || field.DepthOf(cell) < field.ReliefAt(cell))
                            {
                                continue;
                            }

                            caveCells++;
                            sealed_ += reached[IndexOf(field, cell)] ? 0 : 1;
                        }
                    }
                }

                Assert.That(caveCells, Is.GreaterThan(500), $"시드 {seed}: 동굴이 거의 없다");
                Assert.AreEqual(0, sealed_, $"시드 {seed}: 겉에서 닿지 않는 막힌 굴 칸이 있다(전체 {caveCells})");
            }
        }

        [Test]
        public void EveryOuterFace_HasAnEntranceFromTheSurface()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, Slot);
                var faces = new HashSet<int>();
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    Assert.IsFalse(field.IsSolid(entrance), $"시드 {seed}: 입구 {entrance} 가 막혀 있다");
                    faces.Add(NearestFace(field, entrance));
                }

                Assert.AreEqual(6, faces.Count, $"시드 {seed}: 입구가 없는 면이 있다");
            }
        }

        internal static int NearestFace(TerrainField field, Int3 cell)
        {
            int last = field.WorldSize - 1;
            int best = int.MaxValue;
            int face = 0;
            int[] coords = { cell.X, cell.Y, cell.Z };
            for (int axis = 0; axis < 3; axis++)
            {
                if (coords[axis] < best)
                {
                    best = coords[axis];
                    face = axis * 2;
                }

                if (last - coords[axis] < best)
                {
                    best = last - coords[axis];
                    face = (axis * 2) + 1;
                }
            }

            return face;
        }

        [Test]
        public void Rooms_AreDeepAndOpenAroundTheirCenter_AndNamedByKind()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, Slot);
                IReadOnlyList<CaveRoom> rooms = field.CaveRooms;
                Assert.That(rooms.Count, Is.InRange(6, 400), $"시드 {seed}: 방 개수");
                var kinds = new HashSet<CaveRoomKind>();
                foreach (CaveRoom room in rooms)
                {
                    kinds.Add(room.Kind);
                    Assert.That(field.DepthOf(room.Min), Is.GreaterThan(field.MaxRelief + TerrainField.CaveRoofCells), $"방 {room.Id} 가 지면 가까이에 있다");
                    Assert.AreEqual(CaveKind.Room, field.CaveKindAt(room.Center), $"방 {room.Id} 가운데 종류");
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                var cell = new Int3(room.Center.X + dx, room.Center.Y + dy, room.Center.Z + dz);
                                Assert.IsFalse(field.IsSolid(cell), $"방 {room.Id}({room.Kind}) 가운데 근처 {cell} 가 막혀 있다");
                            }
                        }
                    }
                }

                foreach (CaveRoomKind kind in System.Enum.GetValues(typeof(CaveRoomKind)))
                {
                    Assert.IsTrue(kinds.Contains(kind), $"시드 {seed}: {kind} 방이 하나도 없다");
                }

                for (int colony = 0; colony < field.ColonyEntrances.Count; colony++)
                {
                    int queens = 0;
                    foreach (CaveRoom room in rooms)
                    {
                        queens += room.ColonyId == colony && room.Kind == CaveRoomKind.Queen ? 1 : 0;
                    }

                    Assert.AreEqual(1, queens, $"시드 {seed}: 굴 {colony} 의 여왕방 수");
                }
            }
        }

        [Test]
        public void EveryRoomKind_HasASpec_SoNewKindsOnlyNeedATableRow()
        {
            foreach (CaveRoomKind kind in System.Enum.GetValues(typeof(CaveRoomKind)))
            {
                CaveRoomSpec spec = CaveRoomSpec.For(kind);
                Assert.AreEqual(kind, spec.Kind);
                Assert.IsFalse(string.IsNullOrEmpty(spec.Label), $"{kind} 이름");
                Assert.That(spec.LongRadiusMax, Is.GreaterThanOrEqualTo(spec.LongRadiusMin));
                Assert.That(spec.ShortRadiusMax, Is.GreaterThanOrEqualTo(spec.ShortRadiusMin));
                Assert.That(spec.Height, Is.GreaterThanOrEqualTo(4), $"{kind} 높이");
            }
        }

        [Test]
        public void EveryColony_CanBeWalkedFromItsEntranceToItsQueenRoom()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, Slot);
                Assert.That(field.ColonyEntrances.Count, Is.GreaterThanOrEqualTo(6), $"시드 {seed}: 개미굴 수");
                for (int colony = 0; colony < field.ColonyEntrances.Count; colony++)
                {
                    Int3 entrance = field.ColonyEntrances[colony];
                    CaveRoom queen = default;
                    foreach (CaveRoom room in field.CaveRooms)
                    {
                        if (room.ColonyId == colony && room.Kind == CaveRoomKind.Queen)
                        {
                            queen = room;
                        }
                    }

                    Assert.IsTrue(CanWalk(field, NearestFace(field, entrance), entrance, queen.Center), $"시드 {seed}: 굴 {colony} 입구 {entrance} 에서 여왕방 {queen.Center} 까지 걸어갈 수 없다");
                }
            }
        }

        // 면 바깥쪽이 위인 중력에서, 오르막 1칸·낙차 3칸 이하로 4방향 이동해 목표 근처에 설 수 있는가.
        internal static bool CanWalk(TerrainField field, int face, Int3 start, Int3 goal)
        {
            int axis = face / 2;
            bool far = face % 2 == 1;
            int last = field.WorldSize - 1;
            int[] ToLocal(Int3 cell)
            {
                int[] c = { cell.X, cell.Y, cell.Z };
                return new[] { c[(axis + 1) % 3], c[(axis + 2) % 3], far ? last - c[axis] : c[axis] };
            }

            Int3 ToWorld(int u, int v, int d)
            {
                int[] c = new int[3];
                c[axis] = far ? last - d : d;
                c[(axis + 1) % 3] = u;
                c[(axis + 2) % 3] = v;
                return new Int3(c[0], c[1], c[2]);
            }

            bool Open(int u, int v, int d)
            {
                return !field.IsSolid(ToWorld(u, v, d));
            }

            bool Standing(int u, int v, int d)
            {
                return u >= 0 && v >= 0 && u <= last && v <= last && d >= -2 && Open(u, v, d) && Open(u, v, d - 1) && !Open(u, v, d + 1);
            }

            int[] s = ToLocal(start);
            // 입구 칸 아래로 내려가며 처음 서 있을 수 있는 칸(입구 경사의 첫 바닥)을 찾는다.
            for (int extra = 0; extra < 8 && !Standing(s[0], s[1], s[2]); extra++)
            {
                s[2]++;
            }

            int[] g = ToLocal(goal);
            var seen = new HashSet<(int, int, int)>();
            var queue = new Queue<(int U, int V, int D)>();
            if (!Standing(s[0], s[1], s[2]))
            {
                return false;
            }

            seen.Add((s[0], s[1], s[2]));
            queue.Enqueue((s[0], s[1], s[2]));
            int[][] steps = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
            while (queue.Count > 0)
            {
                (int u, int v, int d) = queue.Dequeue();
                if (System.Math.Abs(u - g[0]) <= 1 && System.Math.Abs(v - g[1]) <= 1 && System.Math.Abs(d - g[2]) <= 6)
                {
                    return true;
                }

                foreach (int[] step in steps)
                {
                    for (int nd = d - 1; nd <= d + 3; nd++)
                    {
                        if (Standing(u + step[0], v + step[1], nd) && seen.Add((u + step[0], v + step[1], nd)))
                        {
                            queue.Enqueue((u + step[0], v + step[1], nd));
                            break;
                        }
                    }
                }
            }

            return false;
        }

        [Test]
        public void CaveKind_DistinguishesRockPassagesAndRooms()
        {
            var field = new TerrainField(12345, Slot);
            var kinds = new HashSet<CaveKind>();
            for (int z = 0; z < field.WorldSize; z++)
            {
                for (int y = 0; y < field.WorldSize; y++)
                {
                    for (int x = 0; x < field.WorldSize; x++)
                    {
                        var cell = new Int3(x, y, z);
                        CaveKind kind = field.CaveKindAt(cell);
                        kinds.Add(kind);
                        if (field.DepthOf(cell) > field.MaxRelief + TerrainField.CaveRoofCells)
                        {
                            Assert.AreEqual(kind == CaveKind.None, field.IsSolid(cell), $"{cell}: 종류와 고체 여부가 어긋난다");
                        }
                    }
                }
            }

            CollectionAssert.AreEquivalent(new[] { CaveKind.None, CaveKind.Passage, CaveKind.Room }, kinds);
        }

        [Test]
        public void Passages_AreWideEnoughToWalkThrough()
        {
            // 좁은 틈(두께 1~2칸)이 아니라 캐릭터가 지나갈 굴이어야 한다: 빈 칸 대부분이 3×3×3 빈 덩어리의 일부다.
            var field = new TerrainField(12345, Slot);
            int open = 0;
            int roomy = 0;
            for (int z = 4; z < field.WorldSize - 4; z++)
            {
                for (int y = 4; y < field.WorldSize - 4; y++)
                {
                    for (int x = 4; x < field.WorldSize - 4; x++)
                    {
                        var cell = new Int3(x, y, z);
                        if (field.CaveKindAt(cell) == CaveKind.None || field.DepthOf(cell) <= field.MaxRelief + TerrainField.CaveRoofCells)
                        {
                            continue;
                        }

                        open++;
                        roomy += HasOpenBlock(field, cell) ? 1 : 0;
                    }
                }
            }

            Assert.That(open, Is.GreaterThan(500));
            Assert.That(roomy / (double)open, Is.GreaterThanOrEqualTo(0.8), "좁은 틈이 많다");
        }

        private static bool HasOpenBlock(TerrainField field, Int3 cell)
        {
            for (int dz = -2; dz <= 0; dz++)
            {
                for (int dy = -2; dy <= 0; dy++)
                {
                    for (int dx = -2; dx <= 0; dx++)
                    {
                        if (BlockIsOpen(field, new Int3(cell.X + dx, cell.Y + dy, cell.Z + dz)))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static bool BlockIsOpen(TerrainField field, Int3 corner)
        {
            for (int z = 0; z < 3; z++)
            {
                for (int y = 0; y < 3; y++)
                {
                    for (int x = 0; x < 3; x++)
                    {
                        if (field.IsSolid(new Int3(corner.X + x, corner.Y + y, corner.Z + z)))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }
    }
}
