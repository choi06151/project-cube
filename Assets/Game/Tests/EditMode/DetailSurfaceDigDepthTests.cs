using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 파인 깊이가 실제 화면 좌표에 반영되는가(디렉터 확인 2026-12-15: 데이터는 파였는데 WorldPosition 이
    /// 오프셋을 "그 열의 현재 높이" 기준으로 재서, 파인 바닥이 파기 전 지표 위치로 되돌아가 평지로 보였다).
    /// 기존 테스트는 데이터가 파였는지만 봤고, 좌표 변환까지는 보지 않았다.
    /// </summary>
    public class DetailSurfaceDigDepthTests
    {
        [Test]
        public void DugPitFloor_MapsBelowAnEqualReliefRimColumn_ByTheDugDepth()
        {
            var field = new TerrainField(12345, SlotScale.DefaultSlotCells);
            var placement = CubePlacement.CreateInitial();
            int refine = SlotScale.DetailRefine;
            var surface = new DetailSurface(field, placement, new Int3(0, 1, 0), refine);
            FaceFrame frame = FaceFrame.ForNormal(new Int3(0, 1, 0), field.WorldSize);
            int checkedMouths = 0;
            foreach (Int3 entrance in field.CaveEntrances)
            {
                Int3 face = frame.ToFaceCell(SlotCellMapper.SourceCellToWorldCell(placement, entrance, field.SlotSize));
                if (face.Y < field.WorldSize - field.MaxRelief - 4)
                {
                    continue;
                }

                int u = (face.X * refine) + (refine / 2);
                int v = (face.Z * refine) + (refine / 2);
                if (surface.SunkDepthAt(u, v) < 4)
                {
                    continue;
                }

                int mouthRelief = field.ReliefAt(surface.SourceColumn(u, v));
                if (!TryFindRim(field, surface, u, v, mouthRelief, out int ru, out int rv))
                {
                    continue;
                }

                int mouthHeight = surface.HeightAt(u, v);
                int rimHeight = surface.HeightAt(ru, rv);
                int dataDrop = rimHeight - mouthHeight;
                Assert.That(dataDrop, Is.GreaterThanOrEqualTo(6), $"입구 ({u},{v}) 데이터가 파여 있어야 한다");

                float mouthY = surface.WorldPosition(u, mouthHeight, v).Y;
                float rimY = surface.WorldPosition(ru, rimHeight, rv).Y;
                float shownDrop = rimY - mouthY;
                // 지면 기준 매핑은 열의 잔높이(세밀 요철)를 평탄화하므로, 화면에 내려가야 하는 양은 "구덩이로 판 깊이"다.
                int dugDrop = surface.SunkDepthAt(u, v) * SlotScale.DetailRefine;
                Assert.That(shownDrop, Is.GreaterThanOrEqualTo(dugDrop - 3).And.LessThanOrEqualTo(dugDrop + 3),
                    $"입구 ({u},{v}): 판 깊이 {dugDrop} 가 화면 좌표에 반영되어야 하는데 표시 깊이는 {shownDrop:F1} 이다");
                Assert.That(shownDrop, Is.GreaterThanOrEqualTo(7f),
                    $"입구 ({u},{v}): 화면에서 내려간 깊이가 구덩이로 읽힐 만큼 커야 한다(표시 {shownDrop:F1})");
                checkedMouths++;
            }

            Assert.That(checkedMouths, Is.GreaterThan(0), "검사한 입구가 있어야 한다");
        }

        // 구덩이 밖이고 원래 지면 깊이가 입구와 같은 둘레 열: 같은 relief 라 좌표 변환의 지면 기준이 같다.
        private static bool TryFindRim(TerrainField field, DetailSurface surface, int u, int v, int relief, out int ru, out int rv)
        {
            int[] dirs = { 1, 0, -1, 0, 0, 1, 0, -1, 1, 1, -1, -1, 1, -1, -1, 1 };
            for (int radius = 24; radius <= 48; radius += 4)
            {
                for (int i = 0; i < dirs.Length; i += 2)
                {
                    ru = u + (dirs[i] * radius);
                    rv = v + (dirs[i + 1] * radius);
                    if ((uint)ru >= surface.Width || (uint)rv >= surface.Width)
                    {
                        continue;
                    }

                    bool undug = surface.HeightAt(ru, rv) >= ((field.WorldSize - relief) * SlotScale.DetailRefine) - 1;
                    if (surface.SunkDepthAt(ru, rv) == 0 && undug && field.ReliefAt(surface.SourceColumn(ru, rv)) == relief)
                    {
                        return true;
                    }
                }
            }

            ru = 0;
            rv = 0;
            return false;
        }
    }
}
