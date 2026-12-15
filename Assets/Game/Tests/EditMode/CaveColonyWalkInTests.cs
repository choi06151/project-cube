using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 기획(docs/design/던전-종류와-구성.md)의 개미굴 진입 경험 검증:
    /// 입구 구덩이에서 첫 방(식량 창고)까지 걸어서(한 칸 오르내림, 머리 공간 2칸) 닿아야 하고,
    /// 같은 조건이면 돌아 나올 수도 있다(오르내림이 대칭이라 왕복이 보장된다).
    /// </summary>
    public class CaveColonyWalkInTests
    {
        private const int SlotSize = 132;
        private const int MaxStepUp = 1;
        private const int MaxStepDown = 1;
        private const int Headroom = 2;

        [TestCase(12345)]
        [TestCase(777)]
        public void EveryColonyMouth_CanWalkToAllItsRooms_AndBack(int seed)
        {
            var terrain = new TerrainField(seed, SlotSize);
            CaveNetwork caves = terrain.Caves;
            IReadOnlyList<Int3> mouths = caves.ColonyEntrances;
            Assert.That(mouths.Count, Is.GreaterThan(0), "개미굴 입구가 없다");

            var failures = new List<string>();
            for (int colony = 0; colony < mouths.Count; colony++)
            {
                int roomCount = 0;
                foreach (CaveRoom room in caves.Rooms)
                {
                    if (room.ColonyId != colony)
                    {
                        continue;
                    }

                    roomCount++;
                    if (!CanWalk(caves, mouths[colony], room, out string reason))
                    {
                        failures.Add($"굴 {colony}: 입구 {mouths[colony]} → {room.Kind} {room.Center} 걸어가기 실패 ({reason})");
                    }
                }

                if (roomCount == 0)
                {
                    failures.Add($"굴 {colony}: 방이 없다");
                }
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        // 면 기준 중력으로 선 자리(바닥 위 + 머리 공간)를 BFS 한다. 옆 칸으로는 바닥 높이 차가 ±1 이내일 때만 걷는다.
        private static bool CanWalk(CaveNetwork caves, Int3 mouth, CaveRoom target, out string reason)
        {
            int face = caves.NearestFace(mouth);
            int axis = face / 2;
            bool highSide = (face % 2) == 1;

            Int3? start = FindStart(caves, mouth, axis, highSide);
            if (start == null)
            {
                reason = "입구 칸 주변에 설 자리가 없다";
                return false;
            }

            var seen = new HashSet<Int3>();
            var queue = new Queue<Int3>();
            seen.Add(start.Value);
            queue.Enqueue(start.Value);
            int guard = 0;
            while (queue.Count > 0 && guard++ < 2_000_000)
            {
                Int3 cell = queue.Dequeue();
                if (Inside(cell, target))
                {
                    reason = string.Empty;
                    return true;
                }

                foreach (Int3 next in LateralNeighbors(cell, axis))
                {
                    Int3? stand = StepTo(caves, next, axis, highSide);
                    if (stand != null && seen.Add(stand.Value))
                    {
                        queue.Enqueue(stand.Value);
                    }
                }
            }

            reason = $"닿는 선 자리 {seen.Count}칸 안에 방이 없다";
            return false;
        }

        private static bool Inside(Int3 cell, CaveRoom room)
        {
            return cell.X >= room.Min.X && cell.X <= room.Max.X
                && cell.Y >= room.Min.Y && cell.Y <= room.Max.Y
                && cell.Z >= room.Min.Z && cell.Z <= room.Max.Z;
        }

        private static IEnumerable<Int3> LateralNeighbors(Int3 cell, int axis)
        {
            for (int a = 0; a < 3; a++)
            {
                if (a == axis)
                {
                    continue;
                }

                foreach (int step in new[] { -1, 1 })
                {
                    int[] c = { cell.X, cell.Y, cell.Z };
                    c[a] += step;
                    yield return new Int3(c[0], c[1], c[2]);
                }
            }
        }

        // 옆 칸 열에서 지금 발 높이 기준 한 칸 오르내림 안의 선 자리를 찾는다(오르기 우선).
        private static Int3? StepTo(CaveNetwork caves, Int3 lateral, int axis, bool highSide)
        {
            for (int delta = -MaxStepUp; delta <= MaxStepDown; delta++)
            {
                Int3 cell = Shift(lateral, axis, highSide, delta);
                if (IsStanding(caves, cell, axis, highSide))
                {
                    return cell;
                }
            }

            return null;
        }

        // 입구 칸에서 안쪽(구덩이 바닥)으로 내려가며 첫 선 자리를 찾는다.
        private static Int3? FindStart(CaveNetwork caves, Int3 mouth, int axis, bool highSide)
        {
            for (int depth = 0; depth <= 12; depth++)
            {
                Int3 cell = Shift(mouth, axis, highSide, depth);
                if (IsStanding(caves, cell, axis, highSide))
                {
                    return cell;
                }
            }

            return null;
        }

        // 깊이 방향(면 안쪽)으로 delta 만큼 이동한 칸.
        private static Int3 Shift(Int3 cell, int axis, bool highSide, int delta)
        {
            int inward = highSide ? -1 : 1;
            int[] c = { cell.X, cell.Y, cell.Z };
            c[axis] += inward * delta;
            return new Int3(c[0], c[1], c[2]);
        }

        private static bool IsStanding(CaveNetwork caves, Int3 cell, int axis, bool highSide)
        {
            if (!caves.IsOpen(cell))
            {
                return false;
            }

            for (int h = 1; h < Headroom; h++)
            {
                if (!caves.IsOpen(Shift(cell, axis, highSide, -h)))
                {
                    return false;
                }
            }

            return !caves.IsOpen(Shift(cell, axis, highSide, 1));
        }
    }
}
