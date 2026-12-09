using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 확대 화면의 지하: 머리 위에 땅이 있는지, 지면에서 걸어서 굴 속에 들어갈 수 있는지.
    /// </summary>
    public class CaveViewTests
    {
        private const int Slot = 40; // 굴 망이 들어갈 만큼 큰 슬롯(16은 지면 기복이 안쪽 공간을 거의 다 차지한다)

        private static DetailSurface TopSurface(int seed)
        {
            return new DetailSurface(new TerrainField(seed, Slot), CubePlacement.CreateInitial(), new Int3(0, 1, 0));
        }

        [Test]
        public void IsCovered_IsTrueOnlyWhenSomethingSolidIsAboveTheFeet()
        {
            DetailSurface surface = TopSurface(12345);
            int covered = 0;
            for (int u = 0; u < surface.Width; u++)
            {
                for (int v = 0; v < surface.Width; v++)
                {
                    int top = surface.HeightAt(u, v);
                    Assert.IsFalse(surface.IsCovered(u, top, v), $"({u},{v}) 지면 위는 하늘이다");
                    for (int feet = top - 1; feet > top - 12 && feet > 0; feet--)
                    {
                        if (!surface.IsSolid(new Int3(u, feet, v)))
                        {
                            Assert.IsTrue(surface.IsCovered(u, feet, v), $"({u},{feet},{v}) 위에 지면이 있다");
                            covered++;
                        }
                    }
                }
            }

            Assert.That(covered, Is.GreaterThan(100), "검사할 지하 빈칸이 거의 없다");
        }

        [Test]
        public void Walking_FromTheSurface_ReachesFloorsUnderARoof()
        {
            foreach (int seed in new[] { 12345, 1, 777 })
            {
                DetailSurface surface = TopSurface(seed);
                var walker = new FaceWalker(FaceFrame.ForNormal(new Int3(0, 1, 0), surface.Width), surface.IsSolid, surface.MaxHeight);
                var seen = new HashSet<Int3>();
                var queue = new Queue<Int3>();
                for (int u = 1; u < surface.Width - 1; u += 3)
                {
                    for (int v = 1; v < surface.Width - 1; v += 3)
                    {
                        if (walker.TryStand(u + 0.5f, v + 0.5f, surface.HeightAt(u, v), out int feet) && seen.Add(new Int3(u, feet, v)))
                        {
                            queue.Enqueue(new Int3(u, feet, v));
                        }
                    }
                }

                var steps = new[] { new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 0, 1), new Int3(0, 0, -1) };
                int underRoof = 0;
                while (queue.Count > 0)
                {
                    Int3 current = queue.Dequeue();
                    underRoof += surface.IsCovered(current.X, current.Y, current.Z) ? 1 : 0;
                    foreach (Int3 step in steps)
                    {
                        Int3 next = current + step;
                        if (walker.TryStand(next.X + 0.5f, next.Z + 0.5f, current.Y, out int feet) && seen.Add(new Int3(next.X, feet, next.Z)))
                        {
                            queue.Enqueue(new Int3(next.X, feet, next.Z));
                        }
                    }
                }

                Assert.That(underRoof, Is.GreaterThan(100), $"시드 {seed}: 걸어서 들어갈 수 있는 지하가 거의 없다");
            }
        }
    }
}
