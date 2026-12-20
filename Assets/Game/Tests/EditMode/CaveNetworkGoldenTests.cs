using System.Text;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 동굴 망 생성 고정값(2026-12-13 최적화 전 결과). 생성 속도를 높여도 같은 시드는 같은 칸·방·입구여야 한다.
    /// 규칙을 바꿔 결과가 달라지는 것이 의도라면 이 값을 새로 기록한다.
    /// </summary>
    public class CaveNetworkGoldenTests
    {
        [TestCase(1, "open=3834700 hash=FBFEC9B95626DF4E rooms=172 entrances=69:-4659774195949517588 naturals=54")]
        [TestCase(7, "open=4313882 hash=6E77CAF9BA342614 rooms=189 entrances=70:3995417538196476508 naturals=54")]
        public void Caves_DefaultSlotSize_MatchRecordedFingerprint(int seed, string expected)
        {
            RunLayout layout = RunLayout.ForSeed(seed);
            var terrain = new TerrainField(seed, SlotScale.DefaultSlotCells, layout.Biomes);

            CaveNetwork caves = terrain.Caves;

            var actual = new StringBuilder();
            actual.Append($"open={caves.OpenCellCount} hash={caves.Fingerprint():X16} rooms={caves.Rooms.Count}");
            long entranceSum = 0;
            foreach (Int3 entrance in caves.Entrances)
            {
                entranceSum = (entranceSum * 31) + entrance.X + (entrance.Y * 1301L) + (entrance.Z * 1692601L);
            }

            actual.Append($" entrances={caves.Entrances.Count}:{entranceSum} naturals={caves.NaturalCaves.Count}");
            Assert.AreEqual(expected, actual.ToString(), $"실제 지문: {actual}");
        }
    }
}
