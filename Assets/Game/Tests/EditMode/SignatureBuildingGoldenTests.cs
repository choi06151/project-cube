using System.Text;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 시그니처 건물 자리 고정값(2026-12-13 최적화 전 결과). 자리 찾기를 빠르게 바꿔도 같은 시드는 같은 자리여야 한다.
    /// 규칙을 바꿔 자리가 달라지는 것이 의도라면 이 값을 새로 기록한다.
    /// </summary>
    public class SignatureBuildingGoldenTests
    {
        [TestCase(1, "sig-volcano-12|12|198,612,603; sig-forest-10|10|585,22,594; sig-snow-4|4|594,594,7; sig-ice-14|14|1164,594,594; sig-lake-16|16|594,1179,594; sig-grass-22|22|594,594,1170; ")]
        [TestCase(7, "sig-lake-12|12|10,585,603; sig-desert-10|10|594,20,594; sig-grass-4|4|594,594,16; sig-crystal-14|14|1170,594,594; sig-mushroom-16|16|594,1178,585; sig-snow-22|22|594,594,1167; ")]
        public void ForTerrain_DefaultSlotSize_MatchesRecordedSpots(int seed, string expected)
        {
            RunLayout layout = RunLayout.CompletedForSeed(seed);
            var terrain = new TerrainField(seed, SlotScale.DefaultSlotCells, layout.Biomes);

            SignatureBuildingPlan plan = SignatureBuildingPlan.ForTerrain(terrain, layout.Biomes);

            var actual = new StringBuilder();
            foreach (SignatureBuildingSpot spot in plan.Buildings)
            {
                actual.Append($"{spot.Id}|{spot.SlotId}|{spot.SourceCell.X},{spot.SourceCell.Y},{spot.SourceCell.Z}; ");
            }

            Assert.AreEqual(expected, actual.ToString());
        }
    }
}
