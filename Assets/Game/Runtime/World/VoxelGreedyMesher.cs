using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 복셀 노출면의 그리디 병합(순수 계산). 같은 방향이고 키가 같은 인접 노출면을 직사각형으로 합쳐 정점·삼각형 수를 줄인다.
    /// 노출 판정은 구획 밖도 같은 함수로 읽으므로 구획을 나눠 호출해도 덮는 면 집합은 통째로 호출한 것과 같다.
    /// </summary>
    public static class VoxelGreedyMesher
    {
        // 호출마다 배열을 새로 만들지 않는다(메인 스레드 전용 재사용 버퍼). 병합 결과를 읽는 동안에만 쓴다.
        [ThreadStatic]
        private static int[] _mask;

        /// <summary>사각형 안 (i, j) 번째 칸.</summary>
        public static Int3 CellAt(VoxelQuad quad, int i, int j)
        {
            Int3 c = quad.Cell;
            switch (quad.Direction)
            {
                case VoxelFaceDirection.PosX:
                case VoxelFaceDirection.NegX:
                    return new Int3(c.X, c.Y + i, c.Z + j);
                case VoxelFaceDirection.PosY:
                case VoxelFaceDirection.NegY:
                    return new Int3(c.X + i, c.Y, c.Z + j);
                default:
                    return new Int3(c.X + i, c.Y + j, c.Z);
            }
        }

        /// <summary>
        /// [min, min+size) 칸의 노출면을 병합해 <paramref name="output"/> 에 더한다.
        /// </summary>
        /// <param name="isSolid">칸이 고체인가(구획 밖 이웃도 읽는다).</param>
        /// <param name="faceKey">노출면의 병합 키. 음수면 그 면은 만들지 않는다(담당이 아닌 면 등).</param>
        /// <param name="exclude">이 칸이 닿은 면은 이 호출이 만들지 않는다(표면 세분화 칸: 하위칸 패스가 맡는다). null 이면 없음.</param>
        /// <returns>더한 사각형 수.</returns>
        public static int Mesh(
            Func<int, int, int, bool> isSolid,
            Func<int, int, int, VoxelFaceDirection, int> faceKey,
            Int3 min,
            Int3 size,
            List<VoxelQuad> output,
            Func<int, int, int, bool> exclude = null)
        {
            if (isSolid == null)
            {
                throw new ArgumentNullException(nameof(isSolid));
            }

            if (faceKey == null)
            {
                throw new ArgumentNullException(nameof(faceKey));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            int before = output.Count;
            int[] lo = { min.X, min.Y, min.Z };
            int[] len = { size.X, size.Y, size.Z };
            int needed = Math.Max(size.X * size.Y, Math.Max(size.X * size.Z, size.Y * size.Z));
            int[] mask = _mask;
            if (mask == null || mask.Length < needed)
            {
                mask = _mask = new int[needed];
            }

            for (int d = 0; d < 6; d++)
            {
                var direction = (VoxelFaceDirection)d;
                int normalAxis = d / 2;
                int sign = (d % 2 == 0) ? 1 : -1;
                int axisA = normalAxis == 0 ? 1 : 0;
                int axisB = normalAxis == 2 ? 1 : 2;
                int na = len[axisA];
                int nb = len[axisB];
                for (int slice = 0; slice < len[normalAxis]; slice++)
                {
                    int level = lo[normalAxis] + slice;
                    for (int j = 0; j < nb; j++)
                    {
                        for (int i = 0; i < na; i++)
                        {
                            Int3 cell = Compose(normalAxis, axisA, axisB, level, lo[axisA] + i, lo[axisB] + j);
                            int key = -1;
                            if (isSolid(cell.X, cell.Y, cell.Z))
                            {
                                Int3 next = Compose(normalAxis, axisA, axisB, level + sign, lo[axisA] + i, lo[axisB] + j);
                                if (!isSolid(next.X, next.Y, next.Z)
                                    && (exclude == null || (!exclude(cell.X, cell.Y, cell.Z) && !exclude(next.X, next.Y, next.Z))))
                                {
                                    key = faceKey(cell.X, cell.Y, cell.Z, direction);
                                }
                            }

                            mask[i + (j * na)] = key;
                        }
                    }

                    for (int j = 0; j < nb; j++)
                    {
                        for (int i = 0; i < na;)
                        {
                            int key = mask[i + (j * na)];
                            if (key < 0)
                            {
                                i++;
                                continue;
                            }

                            int w = 1;
                            while (i + w < na && mask[i + w + (j * na)] == key)
                            {
                                w++;
                            }

                            int h = 1;
                            bool grow = true;
                            while (j + h < nb && grow)
                            {
                                for (int k = 0; k < w; k++)
                                {
                                    if (mask[i + k + ((j + h) * na)] != key)
                                    {
                                        grow = false;
                                        break;
                                    }
                                }

                                if (grow)
                                {
                                    h++;
                                }
                            }

                            for (int jj = 0; jj < h; jj++)
                            {
                                for (int ii = 0; ii < w; ii++)
                                {
                                    mask[i + ii + ((j + jj) * na)] = -1;
                                }
                            }

                            output.Add(new VoxelQuad(Compose(normalAxis, axisA, axisB, level, lo[axisA] + i, lo[axisB] + j), direction, w, h, key));
                            i += w;
                        }
                    }
                }
            }

            return output.Count - before;
        }

        private static Int3 Compose(int normalAxis, int axisA, int axisB, int n, int a, int b)
        {
            int x = 0;
            int y = 0;
            int z = 0;
            Set(normalAxis, n, ref x, ref y, ref z);
            Set(axisA, a, ref x, ref y, ref z);
            Set(axisB, b, ref x, ref y, ref z);
            return new Int3(x, y, z);
        }

        private static void Set(int axis, int value, ref int x, ref int y, ref int z)
        {
            if (axis == 0)
            {
                x = value;
            }
            else if (axis == 1)
            {
                y = value;
            }
            else
            {
                z = value;
            }
        }
    }
}
