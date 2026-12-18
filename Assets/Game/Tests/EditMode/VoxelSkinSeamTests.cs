using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 실제 지형에서 굵은 칸과 하위칸이 만나는 곳, 그리고 둥근 모서리에서 두 면의 소유 경계(양쪽 다 세분화)에서
    /// 메시가 경계면을 빠짐없이 한 번씩만 덮는지 확인한다(틈·겹침 없음).
    /// 예전의 SkinMargin(둥근 띠 바깥) 경계는 세분화를 면 가장자리부터 하도록 바꾸면서(2026-12-18) 없어졌다.
    /// </summary>
    public class VoxelSkinSeamTests
    {
        private const int Seed = 12345;
        private const int SlotCells = 132;

        private static DetailSurface Create(Int3 normal)
        {
            BiomeMap map = BiomeMap.ForSeed(Seed, (BiomeKind[])Enum.GetValues(typeof(BiomeKind)));
            var terrain = new TerrainField(Seed, SlotCells, map);
            return new DetailSurface(terrain, CubePlacement.CreateInitial(), normal, 2) { LinearChart = true };
        }

        private static (HashSet<(int, int, int, int)> Got, int Duplicates, HashSet<(int, int, int, int)> Want) Cover(DetailSurface surface, Int3 normal, int uFrom, int uTo, int vFrom, int vTo, int hFrom, int hTo)
        {
            int world = surface.CoarseWidthInCells;
            Int3 min = new Int3(int.MaxValue, int.MaxValue, int.MaxValue);
            Int3 max = new Int3(int.MinValue, int.MinValue, int.MinValue);
            foreach (int u in new[] { uFrom, uTo - 1 })
            {
                foreach (int v in new[] { vFrom, vTo - 1 })
                {
                    foreach (int h in new[] { hFrom, hTo - 1 })
                    {
                        Int3 c = surface.FaceCellToWorldCell(new Int3(u, h, v));
                        min = new Int3(Math.Min(min.X, c.X), Math.Min(min.Y, c.Y), Math.Min(min.Z, c.Z));
                        max = new Int3(Math.Max(max.X, c.X), Math.Max(max.Y, c.Y), Math.Max(max.Z, c.Z));
                    }
                }
            }

            Int3 size = new Int3(max.X - min.X + 1, max.Y - min.Y + 1, max.Z - min.Z + 1);
            bool Coarse(int x, int y, int z) => surface.IsSolidWorldCell(new Int3(x, y, z));
            int Mask(int x, int y, int z) => surface.TrySkin(new Int3(x, y, z), out int m) ? m : -1;
            bool Mine(Int3 cell) => VoxelRegion.OwnerNormal(cell, world).Equals(normal);

            bool Fine(int fx, int fy, int fz)
            {
                int cx = fx >> 1;
                int cy = fy >> 1;
                int cz = fz >> 1;
                int m = Mask(cx, cy, cz);
                if (m >= 0)
                {
                    return ((m >> ((fx & 1) | ((fy & 1) << 1) | ((fz & 1) << 2))) & 1) != 0;
                }

                return Coarse(cx, cy, cz);
            }

            var coarse = new List<VoxelQuad>();
            var fine = new List<VoxelQuad>();
            VoxelSkinMesher.Mesh(
                Coarse,
                Mask,
                (x, y, z, d) => Mine(new Int3(x, y, z)) ? 0 : -1,
                (fx, fy, fz, d) => Mine(new Int3(fx >> 1, fy >> 1, fz >> 1)) ? 0 : -1,
                min,
                size,
                coarse,
                fine);

            var got = new HashSet<(int, int, int, int)>();
            int duplicates = 0;
            foreach (VoxelQuad q in coarse)
            {
                for (int j = 0; j < q.Height; j++)
                {
                    for (int i = 0; i < q.Width; i++)
                    {
                        Int3 c = VoxelGreedyMesher.CellAt(q, i, j);
                        int axis = (int)q.Direction / 2;
                        int positive = (int)q.Direction % 2 == 0 ? 1 : 0;
                        for (int a = 0; a < 2; a++)
                        {
                            for (int b = 0; b < 2; b++)
                            {
                                int x = c.X * 2;
                                int y = c.Y * 2;
                                int z = c.Z * 2;
                                Int3 f = axis == 0 ? new Int3(x + positive, y + a, z + b) : axis == 1 ? new Int3(x + a, y + positive, z + b) : new Int3(x + a, y + b, z + positive);
                                duplicates += got.Add((f.X, f.Y, f.Z, (int)q.Direction)) ? 0 : 1;
                            }
                        }
                    }
                }
            }

            foreach (VoxelQuad q in fine)
            {
                for (int j = 0; j < q.Height; j++)
                {
                    for (int i = 0; i < q.Width; i++)
                    {
                        Int3 f = VoxelGreedyMesher.CellAt(q, i, j);
                        duplicates += got.Add((f.X, f.Y, f.Z, (int)q.Direction)) ? 0 : 1;
                    }
                }
            }

            var want = new HashSet<(int, int, int, int)>();
            for (int fx = min.X * 2; fx < (min.X + size.X) * 2; fx++)
            {
                for (int fy = min.Y * 2; fy < (min.Y + size.Y) * 2; fy++)
                {
                    for (int fz = min.Z * 2; fz < (min.Z + size.Z) * 2; fz++)
                    {
                        if (!Fine(fx, fy, fz) || !Mine(new Int3(fx >> 1, fy >> 1, fz >> 1)))
                        {
                            continue;
                        }

                        for (int d = 0; d < 6; d++)
                        {
                            Int3 n = VoxelFaceMesher.Normal((VoxelFaceDirection)d);
                            if (!Fine(fx + n.X, fy + n.Y, fz + n.Z))
                            {
                                want.Add((fx, fy, fz, d));
                            }
                        }
                    }
                }
            }

            return (got, duplicates, want);
        }

        // 한 면 월드가 담당 칸으로 만드는 메시(굵은 칸 + 하위칸)가 덮는 면을 모은다. 다른 면 담당 칸은 굵은 칸으로 읽는다(게임의 구획 캐시와 같다).
        private static (HashSet<(int, int, int, int)> Got, int Duplicates) MeshOwned(DetailSurface surface, Int3 normal, Int3 min, Int3 size)
        {
            int world = surface.CoarseWidthInCells;
            bool Coarse(int x, int y, int z) => surface.IsSolidWorldCell(new Int3(x, y, z));
            int Mask(int x, int y, int z) => surface.TrySkin(new Int3(x, y, z), out int m) ? m : -1;
            bool Mine(Int3 cell) => VoxelRegion.OwnerNormal(cell, world).Equals(normal);
            var coarse = new List<VoxelQuad>();
            var fine = new List<VoxelQuad>();
            VoxelSkinMesher.Mesh(
                Coarse,
                Mask,
                (x, y, z, d) => Mine(new Int3(x, y, z)) ? 0 : -1,
                (fx, fy, fz, d) => Mine(new Int3(fx >> 1, fy >> 1, fz >> 1)) ? 0 : -1,
                min,
                size,
                coarse,
                fine);

            var got = new HashSet<(int, int, int, int)>();
            int duplicates = 0;
            foreach (VoxelQuad q in coarse)
            {
                for (int j = 0; j < q.Height; j++)
                {
                    for (int i = 0; i < q.Width; i++)
                    {
                        Int3 c = VoxelGreedyMesher.CellAt(q, i, j);
                        int axis = (int)q.Direction / 2;
                        int positive = (int)q.Direction % 2 == 0 ? 1 : 0;
                        for (int a = 0; a < 2; a++)
                        {
                            for (int b = 0; b < 2; b++)
                            {
                                int x = c.X * 2;
                                int y = c.Y * 2;
                                int z = c.Z * 2;
                                Int3 f = axis == 0 ? new Int3(x + positive, y + a, z + b) : axis == 1 ? new Int3(x + a, y + positive, z + b) : new Int3(x + a, y + b, z + positive);
                                duplicates += got.Add((f.X, f.Y, f.Z, (int)q.Direction)) ? 0 : 1;
                            }
                        }
                    }
                }
            }

            foreach (VoxelQuad q in fine)
            {
                for (int j = 0; j < q.Height; j++)
                {
                    for (int i = 0; i < q.Width; i++)
                    {
                        Int3 f = VoxelGreedyMesher.CellAt(q, i, j);
                        duplicates += got.Add((f.X, f.Y, f.Z, (int)q.Direction)) ? 0 : 1;
                    }
                }
            }

            return (got, duplicates);
        }

        [Test]
        public void OwnerBoundary_BothFacesSkinnedInEdgeBand_CoverBoundaryFacesExactlyOnce()
        {
            // 윗면(+Y)과 옆면(+X)이 만나는 둥근 모서리의 45도 소유 경계. 두 면 다 모서리 띠 안에서 세분화되어도
            // 두 월드의 메시를 합치면 경계면을 빠짐없이 한 번씩만 덮어야 한다(틈·겹침 없음).
            var up = new Int3(0, 1, 0);
            var side = new Int3(1, 0, 0);
            DetailSurface a = Create(up);
            DetailSurface b = Create(side);
            int world = a.CoarseWidthInCells;
            int radius = a.Terrain.EdgeRadius;
            int center = world - 1 - radius;
            int lo = center + (int)(0.7071 * Math.Max(0, radius - a.Terrain.MaxRelief - 2));
            int hi = center + (int)(0.7071 * (radius + 2)) + 1;
            var min = new Int3(lo, lo, (world / 2) - 8);
            var size = new Int3(hi - lo, hi - lo, 17);

            (HashSet<(int, int, int, int)> gotA, int dupA) = MeshOwned(a, up, min, size);
            (HashSet<(int, int, int, int)> gotB, int dupB) = MeshOwned(b, side, min, size);
            var got = new HashSet<(int, int, int, int)>(gotA);
            int crossDuplicates = 0;
            foreach ((int, int, int, int) face in gotB)
            {
                crossDuplicates += got.Add(face) ? 0 : 1;
            }

            // 기준: 담당 면이 세분화 마스크를, 그 밖은 굵은 칸 판정을 쓰는 합쳐진 하위칸 지형.
            bool Fine(int fx, int fy, int fz)
            {
                var cell = new Int3(fx >> 1, fy >> 1, fz >> 1);
                Int3 owner = VoxelRegion.OwnerNormal(cell, world);
                DetailSurface surface = owner.Equals(up) ? a : owner.Equals(side) ? b : null;
                if (surface != null && surface.TrySkin(cell, out int mask))
                {
                    return ((mask >> ((fx & 1) | ((fy & 1) << 1) | ((fz & 1) << 2))) & 1) != 0;
                }

                return a.IsSolidWorldCell(cell);
            }

            var want = new HashSet<(int, int, int, int)>();
            for (int fx = min.X * 2; fx < (min.X + size.X) * 2; fx++)
            {
                for (int fy = min.Y * 2; fy < (min.Y + size.Y) * 2; fy++)
                {
                    for (int fz = min.Z * 2; fz < (min.Z + size.Z) * 2; fz++)
                    {
                        Int3 owner = VoxelRegion.OwnerNormal(new Int3(fx >> 1, fy >> 1, fz >> 1), world);
                        if (!(owner.Equals(up) || owner.Equals(side)) || !Fine(fx, fy, fz))
                        {
                            continue;
                        }

                        for (int d = 0; d < 6; d++)
                        {
                            Int3 n = VoxelFaceMesher.Normal((VoxelFaceDirection)d);
                            if (!Fine(fx + n.X, fy + n.Y, fz + n.Z))
                            {
                                want.Add((fx, fy, fz, d));
                            }
                        }
                    }
                }
            }

            Assert.Greater(want.Count, 300, "모서리 경계를 가로지르는 표본에 경계면이 있어야 한다");
            Assert.AreEqual(0, dupA + dupB + crossDuplicates, "같은 면을 두 번 덮으면 안 된다");
            var missing = new HashSet<(int, int, int, int)>(want);
            missing.ExceptWith(got);
            var extra = new HashSet<(int, int, int, int)>(got);
            extra.ExceptWith(want);
            Assert.AreEqual(0, missing.Count, $"빠진 면 {missing.Count} / 기준 {want.Count}");

            // 한 면은 상대 면 담당 칸을 굵은 칸으로 읽으므로, 합쳐진 지형에서 이미 고체인 하위칸 사이의 안쪽 면을 더 그릴 수 있다.
            // 안쪽 면은 밖에서 보이지 않는다. 그 밖의 남는 면(바깥 공기에 닿은 면)은 허용하지 않는다.
            int visibleExtra = 0;
            foreach ((int fx, int fy, int fz, int d) in extra)
            {
                Int3 n = VoxelFaceMesher.Normal((VoxelFaceDirection)d);
                if (!(Fine(fx, fy, fz) && Fine(fx + n.X, fy + n.Y, fz + n.Z)))
                {
                    visibleExtra++;
                }
            }

            Assert.AreEqual(0, visibleExtra, $"바깥 공기에 닿은 남는 면 {visibleExtra} (안쪽 면 {extra.Count - visibleExtra})");
        }

        [Test]
        public void InnerRegion_OnRealTerrain_CoversBoundaryFacesExactlyOnce()
        {
            var normal = new Int3(0, 1, 0);
            DetailSurface surface = Create(normal);
            int h0 = surface.HeightAt(190 * 2, 190 * 2) / 2;
            (HashSet<(int, int, int, int)> got, int duplicates, HashSet<(int, int, int, int)> want) = Cover(surface, normal, 180, 196, 180, 196, h0 - 10, h0 + 10);
            Assert.Greater(want.Count, 300);
            Assert.AreEqual(0, duplicates);
            Assert.IsTrue(got.SetEquals(want), $"덮은 면 {got.Count} / 경계면 {want.Count}");
        }
    }
}
