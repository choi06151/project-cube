using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 지하 화면의 높이 지도(<see cref="CaveMap"/>): 걸어서 이어진 통로는 오르내려도 바닥이 모두 드러나고, 안 이어진 굴은 가려진다.
    /// </summary>
    public class CaveMapTests
    {
        private const int Size = 24;
        private const int Rock = 20;

        [Test]
        public void ConnectedTunnel_ShowsEveryFloor_EvenWhenItClimbsFarAboveTheStart()
        {
            var cave = new Cave();
            CaveMap map = cave.MapFrom(2, 5, 10);

            foreach (KeyValuePair<(int U, int V), int> cell in cave.Tunnel)
            {
                Assert.AreEqual(cell.Value, map.FloorAt(cell.Key.U, cell.Key.V), $"{cell.Key} 통로 바닥");
                Assert.AreEqual(cell.Value, map.DrawHeight(cell.Key.U, cell.Key.V, Rock), $"{cell.Key} 그리는 높이");
            }
        }

        [Test]
        public void DisconnectedPocket_IsFilledWithRock()
        {
            var cave = new Cave();
            CaveMap map = cave.MapFrom(2, 5, 10);

            Assert.IsNull(map.FloorAt(4, 18));
            Assert.That(map.DrawHeight(4, 18, Rock), Is.GreaterThan(5), "안 이어진 굴 바닥(5)이 보이면 안 된다");
        }

        [Test]
        public void WallBehindATunnel_StandsAboveItsFloor_AndWallInFrontStaysLow()
        {
            var cave = new Cave();
            CaveMap map = cave.MapFrom(2, 5, 10);

            // 카메라는 +u, +v 쪽을 본다: v 가 작은 쪽이 앞벽, 큰 쪽이 뒷벽이다.
            Assert.AreEqual(5 + CaveMap.BackWall, map.DrawHeight(4, 11, Rock), "뒷벽");
            Assert.AreEqual(5 + CaveMap.FrontWall, map.DrawHeight(4, 9, Rock), "앞벽");
        }

        [Test]
        public void GroundFarFromTheTunnel_KeepsItsRealHeight_InsteadOfBeingFlattenedToTheFloor()
        {
            var cave = new Cave();
            CaveMap map = cave.MapFrom(2, 5, 10);

            // 통로(v 10)에서 12열 떨어진 땅. 예전에는 지도 범위 전체가 통로 바닥 + 뒷벽 높이로 깎여 땅이 비어 보였다(디렉터 2026-12-16).
            Assert.AreEqual(Rock, map.DrawHeight(10, 22, Rock), "먼 땅은 실제 높이 그대로");

            // 통로에 가까울수록 낮게 깎여 통로 바닥이 보이고, 멀어질수록 비탈로 올라간다.
            int near = map.DrawHeight(10, 13, Rock);
            int mid = map.DrawHeight(10, 17, Rock);
            Assert.That(mid, Is.GreaterThan(near), "멀수록 높다");
        }

        [Test]
        public void Rock_NeverRisesAboveTheRealGround()
        {
            var cave = new Cave();
            CaveMap map = cave.MapFrom(2, 5, 10);

            Assert.AreEqual(3, map.DrawHeight(4, 11, 3));
            Assert.AreEqual(3, map.DrawHeight(23, 23, 3));
        }

        [Test]
        public void DeferredMap_KnowsOnlyTheStartUntilAdvanced_ThenMatchesTheImmediateMap()
        {
            var cave = new Cave();
            CaveMap immediate = cave.MapFrom(2, 5, 10);
            CaveMap deferred = cave.MapFrom(2, 5, 10, deferred: true);

            Assert.IsFalse(deferred.IsComplete);
            Assert.AreEqual(5, deferred.FloorAt(2, 10), "시작 열은 바로 안다");
            Assert.IsNull(deferred.FloorAt(18, 10), "아직 안 퍼졌다");

            int calls = 0;
            while (!deferred.Advance(7))
            {
                Assert.Less(++calls, 10000, "끝나야 한다");
            }

            Assert.IsTrue(deferred.IsComplete);
            Assert.Greater(calls, 1, "여러 번에 나눠 진행됐다");
            foreach (KeyValuePair<(int U, int V), int> cell in cave.Tunnel)
            {
                Assert.AreEqual(immediate.FloorAt(cell.Key.U, cell.Key.V), deferred.FloorAt(cell.Key.U, cell.Key.V), $"{cell.Key}");
            }

            Assert.IsNull(deferred.FloorAt(4, 18), "안 이어진 굴");
            Assert.AreEqual(immediate.DrawHeight(10, 17, Rock), deferred.DrawHeight(10, 17, Rock));
        }

        [Test]
        public void ImmediateMap_IsCompleteAtOnce_AndAdvanceDoesNothing()
        {
            CaveMap map = new Cave().MapFrom(2, 5, 10);

            Assert.IsTrue(map.IsComplete);
            Assert.IsTrue(map.Advance(100));
        }

        // 높이 Rock 까지 찬 암반에 판 굴. 통로는 (u 2~7, v 10)에서 평평하게 가다가 한 칸씩 올라 바닥 5 → 13 이 된다.
        private sealed class Cave
        {
            private readonly HashSet<Int3> _air = new HashSet<Int3>();

            public Cave()
            {
                for (int u = 2; u <= 18; u++)
                {
                    int floor = u <= 7 ? 5 : System.Math.Min(13, 5 + (u - 7));
                    Tunnel[(u, 10)] = floor;
                    Carve(u, floor, 10);
                }

                for (int u = 3; u <= 5; u++)
                {
                    Carve(u, 5, 18);
                }
            }

            public Dictionary<(int U, int V), int> Tunnel { get; } = new Dictionary<(int, int), int>();

            public CaveMap MapFrom(int u, int feet, int v, bool deferred = false)
            {
                var walker = new FaceWalker(FaceFrame.ForNormal(new Int3(0, 1, 0), Size), IsSolid);
                return new CaveMap(walker, (x, h, z) => true, new Int3(u, feet, v), 20, deferred);
            }

            private bool IsSolid(Int3 cell)
            {
                return cell.Y < Rock && !_air.Contains(cell);
            }

            private void Carve(int u, int floor, int v)
            {
                for (int h = floor; h < floor + 3; h++)
                {
                    _air.Add(new Int3(u, h, v));
                }
            }
        }
    }
}
