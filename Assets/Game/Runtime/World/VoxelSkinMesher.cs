using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 표면 세분화 메싱(순수 계산). 굵은 칸 고체 + 일부 칸(스킨)만 2x2x2 하위칸으로 쪼개 읽는다.
    /// 두 패스가 합쳐 하위칸 해상도의 경계면(고체↔공기)을 빠짐없이, 겹침 없이 한 번씩 덮는다:
    /// ① 굵은 패스는 스킨 칸이 닿지 않은 면만(<see cref="VoxelGreedyMesher"/>), ② 하위칸 패스는 스킨 칸이 닿은 면만 만든다.
    /// 면 판정은 구획 밖도 같은 함수로 읽으므로 구획을 나눠 불러도 합집합이 같다.
    /// </summary>
    public static class VoxelSkinMesher
    {
        /// <summary>
        /// [min, min+size) 굵은 칸의 노출면을 만든다.
        /// </summary>
        /// <param name="isSolid">스킨이 아닌 칸의 굵은 고체 판정(구획 밖 이웃도 읽는다).</param>
        /// <param name="skinMask">스킨 칸이면 하위칸 고체 비트(비트 = x + 2y + 4z, 월드 축), 아니면 음수.</param>
        /// <param name="coarseKey">굵은 면 병합 키(음수면 만들지 않음). 칸 좌표.</param>
        /// <param name="fineKey">하위칸 면 병합 키(음수면 만들지 않음). 하위칸 좌표(칸 좌표 x 2 + 하위 번호).</param>
        /// <param name="coarseOutput">굵은 사각형(칸 단위).</param>
        /// <param name="fineOutput">하위칸 사각형(하위칸 단위, 칸의 절반 크기).</param>
        public static void Mesh(
            Func<int, int, int, bool> isSolid,
            Func<int, int, int, int> skinMask,
            Func<int, int, int, VoxelFaceDirection, int> coarseKey,
            Func<int, int, int, VoxelFaceDirection, int> fineKey,
            Int3 min,
            Int3 size,
            List<VoxelQuad> coarseOutput,
            List<VoxelQuad> fineOutput)
        {
            if (isSolid == null)
            {
                throw new ArgumentNullException(nameof(isSolid));
            }

            if (skinMask == null)
            {
                throw new ArgumentNullException(nameof(skinMask));
            }

            VoxelGreedyMesher.Mesh(isSolid, coarseKey, min, size, coarseOutput, (x, y, z) => skinMask(x, y, z) >= 0);

            // 스킨 칸(구획 + 둘레 1칸)이 있는 범위만 하위칸으로 훑는다. 스킨 칸에 닿은 면은 구획 안의 고체 하위칸이 가진 면뿐이다.
            int sx0 = int.MaxValue;
            int sy0 = int.MaxValue;
            int sz0 = int.MaxValue;
            int sx1 = int.MinValue;
            int sy1 = int.MinValue;
            int sz1 = int.MinValue;
            for (int x = min.X - 1; x <= min.X + size.X; x++)
            {
                for (int y = min.Y - 1; y <= min.Y + size.Y; y++)
                {
                    for (int z = min.Z - 1; z <= min.Z + size.Z; z++)
                    {
                        if (skinMask(x, y, z) < 0)
                        {
                            continue;
                        }

                        sx0 = Math.Min(sx0, x);
                        sy0 = Math.Min(sy0, y);
                        sz0 = Math.Min(sz0, z);
                        sx1 = Math.Max(sx1, x);
                        sy1 = Math.Max(sy1, y);
                        sz1 = Math.Max(sz1, z);
                    }
                }
            }

            if (sx1 < sx0)
            {
                return;
            }

            // 스킨 칸 상자 + 1칸, 구획 안으로 자른다(면은 구획 안의 고체 칸이 가진다).
            int x0 = Math.Max(sx0 - 1, min.X);
            int y0 = Math.Max(sy0 - 1, min.Y);
            int z0 = Math.Max(sz0 - 1, min.Z);
            int x1 = Math.Min(sx1 + 1, min.X + size.X - 1);
            int y1 = Math.Min(sy1 + 1, min.Y + size.Y - 1);
            int z1 = Math.Min(sz1 + 1, min.Z + size.Z - 1);
            if (x1 < x0 || y1 < y0 || z1 < z0)
            {
                return;
            }

            bool FineSolid(int fx, int fy, int fz)
            {
                int cx = fx >> 1;
                int cy = fy >> 1;
                int cz = fz >> 1;
                int mask = skinMask(cx, cy, cz);
                if (mask >= 0)
                {
                    return ((mask >> ((fx & 1) | ((fy & 1) << 1) | ((fz & 1) << 2))) & 1) != 0;
                }

                return isSolid(cx, cy, cz);
            }

            int FineKey(int fx, int fy, int fz, VoxelFaceDirection direction)
            {
                Int3 n = VoxelFaceMesher.Normal(direction);
                // 두 쪽 모두 스킨이 아니면 굵은 패스가 이미 만들었다.
                if (skinMask(fx >> 1, fy >> 1, fz >> 1) < 0 && skinMask((fx + n.X) >> 1, (fy + n.Y) >> 1, (fz + n.Z) >> 1) < 0)
                {
                    return -1;
                }

                return fineKey(fx, fy, fz, direction);
            }

            VoxelGreedyMesher.Mesh(
                FineSolid,
                FineKey,
                new Int3(x0 * 2, y0 * 2, z0 * 2),
                new Int3(((x1 - x0) + 1) * 2, ((y1 - y0) + 1) * 2, ((z1 - z0) + 1) * 2),
                fineOutput);
        }
    }
}
