using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 확대 화면에서 가운데 슬롯에서 걸어 출발하면 이웃 슬롯으로 넘어갈 수 있어야 한다(디렉터 보고 2026-12-09: 한 슬롯 안에서만 움직이는 것 같다).
    /// </summary>
    public class SlotCrossingTests
    {
        private const int SlotCells = 132;
        private const int Refine = 2;

        [TestCase(12345)]
        [TestCase(1)]
        [TestCase(777)]
        public void WalkingFromTheCenterSlot_ReachesNeighbourSlots(int seed)
        {
            var terrain = new TerrainField(seed, SlotCells);
            var placement = CubePlacement.CreateInitial();
            var surface = new DetailSurface(terrain, placement, new Int3(0, 1, 0), Refine);
            var walker = new FaceWalker(FaceFrame.ForNormal(new Int3(0, 1, 0), surface.Width), c => surface.IsSolid(c), surface.MaxHeight, Refine);

            int slot = surface.SlotWidth;
            int start = (slot * 1) + (slot / 2);
            Assert.IsTrue(FindStart(surface, walker, start, out int su, out int sv, out int sf), "가운데 슬롯에 설 곳이 없다");

            var seen = new HashSet<int>();
            var queue = new Queue<(int u, int v, int f)>();
            var reachedSlots = new HashSet<int>();
            queue.Enqueue((su, sv, sf));
            seen.Add((su * surface.Width) + sv);
            int[] du = { 1, -1, 0, 0 };
            int[] dv = { 0, 0, 1, -1 };
            while (queue.Count > 0)
            {
                (int u, int v, int f) = queue.Dequeue();
                reachedSlots.Add((u / slot * 3) + (v / slot));
                for (int d = 0; d < 4; d++)
                {
                    int nu = u + du[d];
                    int nv = v + dv[d];
                    if ((uint)nu >= surface.Width || (uint)nv >= surface.Width || !seen.Add((nu * surface.Width) + nv))
                    {
                        continue;
                    }

                    if (walker.TryStand(nu + 0.5f, nv + 0.5f, f, out int nf))
                    {
                        queue.Enqueue((nu, nv, nf));
                    }
                }
            }

            TestContext.WriteLine($"seed {seed}: 도달 칸 {seen.Count}, 도달 슬롯 {reachedSlots.Count}/9, 슬롯 {string.Join(",", reachedSlots)}");
            Assert.GreaterOrEqual(reachedSlots.Count, 4, $"seed {seed}: 도달 슬롯 {reachedSlots.Count}/9");
        }

        private static bool FindStart(DetailSurface surface, FaceWalker walker, int center, out int u, out int v, out int feet)
        {
            for (int r = 0; r < 40; r++)
            {
                for (int a = -r; a <= r; a++)
                {
                    for (int b = -r; b <= r; b++)
                    {
                        u = center + a;
                        v = center + b;
                        if (walker.TryStand(u + 0.5f, v + 0.5f, surface.HeightAt(u, v), out feet))
                        {
                            return true;
                        }
                    }
                }
            }

            u = v = feet = 0;
            return false;
        }
    }
}
