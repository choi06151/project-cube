using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 싸울 자리: 둥근 모서리 면적을 제외하고도 지면에 넓은 평지(<see cref="Arena"/>×<see cref="Arena"/> 블록)가 충분해야 한다.
    /// </summary>
    public class CombatSpaceTests
    {
        // PROVISIONAL(확정 아님): 캐릭터 키(2블록)의 6배 폭을 싸움터 한 칸으로 본다. 평지 비율은 이전 9~10% 에서 약 2.5배로 늘린 값이며, 더 늘리면 능선·골짜기 규칙과 부딪힌다.
        private const int Arena = 12;
        private const int Slot = 88;

        [TestCase(12345)]
        [TestCase(1)]
        [TestCase(777)]
        public void WideFlatGround_CoversMuchOfTheFace(int seed)
        {
            var surface = new DetailSurface(new TerrainField(seed, Slot), CubePlacement.CreateInitial(), new Int3(0, 1, 0));

            Assert.That(FlatShare(surface), Is.GreaterThanOrEqualTo(0.12), $"시드 {seed}: {Arena}×{Arena} 평지에 속한 지면 비율");
        }

        private static double FlatShare(DetailSurface surface)
        {
            int width = surface.Width;
            var covered = new bool[width * width];

            // sizes[u, v] = (u, v) 를 먼 모서리로 하는 같은 높이 정사각형의 한 변.
            var sizes = new int[width * width];
            for (int u = 0; u < width; u++)
            {
                for (int v = 0; v < width; v++)
                {
                    int height = surface.HeightAt(u, v);
                    int size = 1;
                    if (u > 0 && v > 0
                        && surface.HeightAt(u - 1, v) == height
                        && surface.HeightAt(u, v - 1) == height
                        && surface.HeightAt(u - 1, v - 1) == height)
                    {
                        int left = sizes[((u - 1) * width) + v];
                        int back = sizes[(u * width) + v - 1];
                        int corner = sizes[((u - 1) * width) + v - 1];
                        size = 1 + System.Math.Min(corner, System.Math.Min(left, back));
                    }

                    sizes[(u * width) + v] = size;
                    if (size < Arena)
                    {
                        continue;
                    }

                    for (int du = 0; du < Arena; du++)
                    {
                        for (int dv = 0; dv < Arena; dv++)
                        {
                            covered[((u - du) * width) + v - dv] = true;
                        }
                    }
                }
            }

            int count = 0;
            foreach (bool flat in covered)
            {
                count += flat ? 1 : 0;
            }

            return count / (double)covered.Length;
        }
    }
}
