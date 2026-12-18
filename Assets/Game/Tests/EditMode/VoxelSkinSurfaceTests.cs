using System;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 표면 세분화(스킨): 큰 칸 하나를 2x2x2 하위칸으로 쪼개 읽은 고체 판정이 옛 세밀 지면(<see cref="DetailSurface.IsSolid"/>, 해상도 2)과
    /// 6개 면 모두에서 정확히 같아야 렌더·충돌·소품 높이가 어긋나지 않는다.
    /// </summary>
    public class VoxelSkinSurfaceTests
    {
        private const int Seed = 12345;
        private const int SlotCells = 132;

        private static readonly Int3[] Normals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private static DetailSurface Create(Int3 normal, Func<int, int, int, int> filter)
        {
            BiomeMap map = BiomeMap.ForSeed(Seed, (BiomeKind[])Enum.GetValues(typeof(BiomeKind)));
            var terrain = new TerrainField(Seed, SlotCells, map);
            var surface = new DetailSurface(terrain, CubePlacement.CreateInitial(), normal, 2) { LinearChart = true };
            surface.HeightFilter = filter;
            return surface;
        }

        // 세밀 면 칸 하위칸 s(0..7: x + 2y + 4z, 월드 축) 의 옛 판정.
        private static bool OldFine(DetailSurface surface, FaceFrame fineFrame, Int3 worldCell, int s)
        {
            var fine = new Int3((2 * worldCell.X) + (s & 1), (2 * worldCell.Y) + ((s >> 1) & 1), (2 * worldCell.Z) + ((s >> 2) & 1));
            return surface.IsSolid(fineFrame.ToFaceCell(fine));
        }

        private static (int Cells, int SkinCells, int Mismatch) Compare(DetailSurface surface, Int3 normal)
        {
            FaceFrame fineFrame = FaceFrame.ForNormal(normal, surface.Width);
            int top = surface.CoarseWidthInCells;
            int cells = 0;
            int skin = 0;
            int mismatch = 0;
            for (int u = 150; u < 190; u++)
            {
                for (int v = 150; v < 190; v++)
                {
                    for (int h = top - 40; h < top + 6; h++)
                    {
                        Int3 world = surface.FaceCellToWorldCell(new Int3(u, h, v));
                        bool isSkin = surface.TrySkin(world, out int mask);
                        bool coarse = surface.IsSolidWorldCellRaw(world);
                        cells++;
                        skin += isSkin ? 1 : 0;
                        for (int s = 0; s < 8; s++)
                        {
                            bool actual = isSkin ? ((mask >> s) & 1) != 0 : coarse;
                            if (actual != OldFine(surface, fineFrame, world, s))
                            {
                                mismatch++;
                            }
                        }
                    }
                }
            }

            return (cells, skin, mismatch);
        }

        [Test]
        public void SkinSubCells_MatchOldFineSurface_OnAllSixFaces()
        {
            int totalSkin = 0;
            foreach (Int3 normal in Normals)
            {
                DetailSurface surface = Create(normal, null);
                (int cells, int skin, int mismatch) = Compare(surface, normal);
                Assert.AreEqual(0, mismatch, $"{normal}: 하위칸 판정이 옛 세밀 지면과 달라선 안 된다 (cells={cells}, skin={skin})");
                totalSkin += skin;
            }

            // 평지에는 세분화 칸이 없을 수 있어 면마다가 아니라 여섯 면 합계로 본다.
            Assert.Greater(totalSkin, 50, "지표 근처에 세분화 칸이 있어야 한다");
        }

        [Test]
        public void SkinSubCells_MatchOldFineSurface_WithHeightFilter()
        {
            // 열마다 다른 높낮이(두툼한 단·둔덕 비슷): 큰 칸 경계를 가로지르는 필터에서도 같아야 한다.
            int Filter(int u, int v, int raw) => raw <= 0 ? raw : raw + ((((u / 5) + (v / 7)) % 3) == 0 ? 3 : (((u + v) % 11) == 0 ? -2 : 0));
            foreach (Int3 normal in new[] { new Int3(0, 1, 0), new Int3(-1, 0, 0), new Int3(0, 0, -1) })
            {
                DetailSurface surface = Create(normal, Filter);
                (_, int skin, int mismatch) = Compare(surface, normal);
                Assert.AreEqual(0, mismatch, $"{normal}: 필터가 있어도 같아야 한다");
                Assert.Greater(skin, 100, $"{normal}: 필터가 만든 단차가 세분화 칸으로 잡혀야 한다");
            }
        }

        [Test]
        public void Skin_IsReported_InTheEdgeBand_ForOwnedCells_ButNeverForNonOwnedCells()
        {
            DetailSurface surface = Create(new Int3(0, 1, 0), null);
            int top = surface.CoarseWidthInCells;
            int band = surface.Terrain.EdgeRadius;

            // 모서리 둥근 띠 안에서도 이 면이 담당하는 칸은 평지와 같은 하위칸 크기로 세분화된다(디렉터 2026-12-18: 모서리 블록이 평지보다 크다).
            int skinInBand = 0;
            for (int u = 0; u < band; u++)
            {
                for (int h = top - 70; h < top + 6; h++)
                {
                    for (int v = 150; v < 230; v++)
                    {
                        Int3 world = surface.FaceCellToWorldCell(new Int3(u, h, v));
                        if (surface.TrySkin(world, out _))
                        {
                            skinInBand++;
                        }
                    }
                }
            }

            Assert.Greater(skinInBand, 50, "면 가장자리 띠 안에서도 세분화 칸이 있어야 한다");

            // 면 밖(음수 열)과 다른 면이 담당하는 칸(여기서는 윗면 월드가 보는 -X 면 쪽 깊은 칸)은 세분화하지 않는다.
            Assert.IsFalse(surface.TrySkin(surface.FaceCellToWorldCell(new Int3(-1, top - 5, 190)), out _));
            Assert.IsFalse(surface.TrySkin(new Int3(3, top / 2, top / 2), out _));
        }
    }
}
