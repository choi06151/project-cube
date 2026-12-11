using System;
using System.Collections.Generic;
using CUBE.World;

namespace CUBE.Loot
{
    /// <summary>
    /// 월드 시드에서 상자 자리를 모두 정한다(지상 + 던전 방, 디렉터 결정 2026-12-10).
    /// 슬롯마다 <see cref="ChestCountPolicy"/> 개수를 정하고, 던전 방이 있는 슬롯은 방마다 한 개씩 먼저 놓는다(개수의 절반까지).
    /// 나머지는 그 슬롯의 바깥면 위(지상)에 놓는다. 바깥면이 없는 슬롯(가운데 코어)은 던전 방에만 놓는다.
    /// </summary>
    public static class ChestPlanner
    {
        // PROVISIONAL(확정 아님): 지상 후보를 뽑는 시도 횟수, 바깥면 모서리에서 떨어지는 여유, 이웃 열과의 지면 차 한계.
        private const int SurfaceAttempts = 80;
        private const int EdgeMargin = 2;
        private const int MaxNeighborStep = 1;

        public static IReadOnlyList<ChestSpot> Plan(TerrainField terrain, BiomeMap biomes = null)
        {
            if (terrain == null)
            {
                throw new ArgumentNullException(nameof(terrain));
            }

            var spots = new List<ChestSpot>();
            var taken = new HashSet<Int3>();
            int size = terrain.SlotSize;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                Int3 position = CubePlacement.OriginalPositionOf(id);
                string key = $"{position.X},{position.Y},{position.Z}";
                int wanted = ChestCountPolicy.CountFor(terrain.Seed, key);
                var random = new LootRandom(terrain.Seed, key, 3);
                List<(int Axis, int Side)> faces = OuterFaces(position);

                var floors = new List<Int3>();
                foreach (CaveRoom room in terrain.CaveRooms)
                {
                    Int3 center = room.Center;
                    if (room.Kind == CaveRoomKind.Dungeon
                        && center.X / size == position.X && center.Y / size == position.Y && center.Z / size == position.Z
                        && TryFindFloor(terrain, room, taken, out Int3 floor))
                    {
                        floors.Add(floor);
                        taken.Add(floor);
                    }
                }

                Shuffle(floors, ref random);
                int dungeon = Math.Min(floors.Count, faces.Count > 0 ? (wanted + 1) / 2 : wanted);
                for (int i = 0; i < floors.Count; i++)
                {
                    if (i < dungeon)
                    {
                        spots.Add(new ChestSpot(IdOf(floors[i]), floors[i], ChestPlace.Dungeon, key, BiomeIdAt(terrain, biomes, floors[i])));
                    }
                    else
                    {
                        taken.Remove(floors[i]);
                    }
                }

                int surface = faces.Count > 0 ? wanted - dungeon : 0;
                for (int i = 0; i < surface; i++)
                {
                    if (TryFindSurface(terrain, position, faces, taken, ref random, out Int3 stand))
                    {
                        taken.Add(stand);
                        spots.Add(new ChestSpot(IdOf(stand), stand, ChestPlace.Surface, key, BiomeIdAt(terrain, biomes, stand)));
                    }
                }
            }

            return spots;
        }

        // 상자의 군계는 그 칸이 속한 슬롯(큰 면에 노출된 작은 큐브 면)의 군계다.
        private static string BiomeIdAt(TerrainField terrain, BiomeMap biomes, Int3 cell)
        {
            return biomes != null ? BiomeMap.IdOf(terrain.BiomeAt(cell, biomes)) : "grass";
        }

        private static string IdOf(Int3 cell)
        {
            return $"chest-{cell.X}-{cell.Y}-{cell.Z}";
        }

        private static List<(int Axis, int Side)> OuterFaces(Int3 slot)
        {
            var faces = new List<(int Axis, int Side)>();
            int[] c = { slot.X, slot.Y, slot.Z };
            for (int axis = 0; axis < 3; axis++)
            {
                if (c[axis] == 0)
                {
                    faces.Add((axis, 0));
                }
                else if (c[axis] == CubePlacement.AxisLength - 1)
                {
                    faces.Add((axis, 1));
                }
            }

            return faces;
        }

        private static void Shuffle(List<Int3> list, ref LootRandom random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        // 방 가운데에서 가까운 열부터 위에서 아래로 훑어, 발 밑이 땅이고 머리 위가 빈 첫 칸을 찾는다.
        private static bool TryFindFloor(TerrainField terrain, CaveRoom room, HashSet<Int3> taken, out Int3 floor)
        {
            Int3 center = room.Center;
            int reach = Math.Max(Math.Max(room.Max.X - room.Min.X, room.Max.Y - room.Min.Y), room.Max.Z - room.Min.Z);
            for (int ring = 0; ring <= reach; ring++)
            {
                for (int dx = -ring; dx <= ring; dx++)
                {
                    for (int dz = -ring; dz <= ring; dz++)
                    {
                        if (Math.Max(Math.Abs(dx), Math.Abs(dz)) != ring)
                        {
                            continue;
                        }

                        int x = center.X + dx;
                        int z = center.Z + dz;
                        if (x < room.Min.X || x > room.Max.X || z < room.Min.Z || z > room.Max.Z)
                        {
                            continue;
                        }

                        for (int y = room.Max.Y; y >= room.Min.Y; y--)
                        {
                            var cell = new Int3(x, y, z);
                            if (!terrain.IsSolid(cell)
                                && !terrain.IsSolid(new Int3(x, y + 1, z))
                                && terrain.IsSolid(new Int3(x, y - 1, z))
                                && !taken.Contains(cell))
                            {
                                floor = cell;
                                return true;
                            }
                        }
                    }
                }
            }

            floor = default;
            return false;
        }

        private static bool TryFindSurface(
            TerrainField terrain,
            Int3 slot,
            List<(int Axis, int Side)> faces,
            HashSet<Int3> taken,
            ref LootRandom random,
            out Int3 stand)
        {
            int size = terrain.SlotSize;
            int last = terrain.WorldSize - 1;
            int margin = terrain.EdgeRadius + EdgeMargin;
            int[] slotCoordinate = { slot.X, slot.Y, slot.Z };
            for (int attempt = 0; attempt < SurfaceAttempts; attempt++)
            {
                (int axis, int side) = faces[random.Next(faces.Count)];
                int u = PickInSlot(slotCoordinate[(axis + 1) % 3], size, margin, last, ref random);
                int v = PickInSlot(slotCoordinate[(axis + 2) % 3], size, margin, last, ref random);
                if (u < 0 || v < 0 || !TryGroundDepth(terrain, axis, side, u, v, out int depth))
                {
                    continue;
                }

                if (!NeighborsAreLevel(terrain, axis, side, u, v, depth))
                {
                    continue;
                }

                Int3 cell = FaceCell(terrain, axis, side, depth - 1, u, v);
                Int3 ground = FaceCell(terrain, axis, side, depth, u, v);
                // 산이 상자 밖으로 솟은 곳은 원본 칸 좌표가 월드 밖이라 슬롯 변환이 안 된다: 상자 안에 있는 지면만 쓴다.
                if (!terrain.Contains(cell) || !terrain.Contains(ground)
                    || taken.Contains(cell) || terrain.CaveKindAt(cell) != CaveKind.None || terrain.CaveKindAt(ground) != CaveKind.None)
                {
                    continue;
                }

                stand = cell;
                return true;
            }

            stand = default;
            return false;
        }

        private static int PickInSlot(int slotIndex, int size, int margin, int last, ref LootRandom random)
        {
            int low = Math.Max(slotIndex * size, margin);
            int high = Math.Min(((slotIndex + 1) * size) - 1, last - margin);
            return low > high ? -1 : low + random.Next(high - low + 1);
        }

        // 바깥에서 안쪽으로 훑어 처음 만나는 땅의 깊이(바깥 면 칸이 0, 산은 음수).
        private static bool TryGroundDepth(TerrainField terrain, int axis, int side, int u, int v, out int depth)
        {
            for (int d = -terrain.MaxProtrusion; d <= terrain.MaxRelief + 1; d++)
            {
                if (terrain.IsSolid(FaceCell(terrain, axis, side, d, u, v)))
                {
                    depth = d;
                    return true;
                }
            }

            depth = 0;
            return false;
        }

        // 굴 입구 구덩이나 벼랑 끝에 놓이지 않게, 이웃 네 열의 지면 깊이가 거의 같을 때만 쓴다.
        private static bool NeighborsAreLevel(TerrainField terrain, int axis, int side, int u, int v, int depth)
        {
            int[][] steps = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
            foreach (int[] step in steps)
            {
                if (!TryGroundDepth(terrain, axis, side, u + step[0], v + step[1], out int neighbor)
                    || Math.Abs(neighbor - depth) > MaxNeighborStep)
                {
                    return false;
                }
            }

            return true;
        }

        // 바깥면(axis, side)에서 안쪽으로 depth 칸 들어간, 면 좌표 (u, v) 의 원본 칸.
        private static Int3 FaceCell(TerrainField terrain, int axis, int side, int depth, int u, int v)
        {
            int along = side == 0 ? depth : terrain.WorldSize - 1 - depth;
            int[] c = new int[3];
            c[axis] = along;
            c[(axis + 1) % 3] = u;
            c[(axis + 2) % 3] = v;
            return new Int3(c[0], c[1], c[2]);
        }
    }
}
