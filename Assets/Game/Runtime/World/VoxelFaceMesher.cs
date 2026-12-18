using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>복셀 면의 방향(축 6방향).</summary>
    public enum VoxelFaceDirection : byte
    {
        PosX,
        NegX,
        PosY,
        NegY,
        PosZ,
        NegZ,
    }

    /// <summary>고체 칸 하나의 노출된 면 하나.</summary>
    public readonly struct VoxelFace
    {
        public VoxelFace(Int3 cell, VoxelFaceDirection direction)
        {
            Cell = cell;
            Direction = direction;
        }

        /// <summary>면이 속한 고체 칸.</summary>
        public Int3 Cell { get; }

        /// <summary>면이 바라보는 방향(그쪽 이웃은 공기).</summary>
        public VoxelFaceDirection Direction { get; }
    }

    /// <summary>
    /// 3차원 복셀 PoC 용 노출면 추출(순수 계산). 고체와 공기가 맞닿는 면만 만든다.
    /// 이웃 판정은 구획 밖도 같은 함수로 읽으므로 구획을 나눠 뽑아도 면 집합이 통째로 뽑은 것과 같다(경계 중복·누락 없음).
    /// </summary>
    public static class VoxelFaceMesher
    {
        /// <summary>방향의 단위 법선.</summary>
        public static Int3 Normal(VoxelFaceDirection direction)
        {
            switch (direction)
            {
                case VoxelFaceDirection.PosX: return new Int3(1, 0, 0);
                case VoxelFaceDirection.NegX: return new Int3(-1, 0, 0);
                case VoxelFaceDirection.PosY: return new Int3(0, 1, 0);
                case VoxelFaceDirection.NegY: return new Int3(0, -1, 0);
                case VoxelFaceDirection.PosZ: return new Int3(0, 0, 1);
                default: return new Int3(0, 0, -1);
            }
        }

        /// <summary>[min, min+size) 칸 중 고체의 노출면을 <paramref name="output"/> 에 더하고 개수를 돌려준다.</summary>
        public static int Mesh(Func<int, int, int, bool> isSolid, Int3 min, Int3 size, List<VoxelFace> output)
        {
            if (isSolid == null)
            {
                throw new ArgumentNullException(nameof(isSolid));
            }

            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            int before = output.Count;
            for (int x = min.X; x < min.X + size.X; x++)
            {
                for (int y = min.Y; y < min.Y + size.Y; y++)
                {
                    for (int z = min.Z; z < min.Z + size.Z; z++)
                    {
                        if (!isSolid(x, y, z))
                        {
                            continue;
                        }

                        var cell = new Int3(x, y, z);
                        if (!isSolid(x + 1, y, z)) { output.Add(new VoxelFace(cell, VoxelFaceDirection.PosX)); }
                        if (!isSolid(x - 1, y, z)) { output.Add(new VoxelFace(cell, VoxelFaceDirection.NegX)); }
                        if (!isSolid(x, y + 1, z)) { output.Add(new VoxelFace(cell, VoxelFaceDirection.PosY)); }
                        if (!isSolid(x, y - 1, z)) { output.Add(new VoxelFace(cell, VoxelFaceDirection.NegY)); }
                        if (!isSolid(x, y, z + 1)) { output.Add(new VoxelFace(cell, VoxelFaceDirection.PosZ)); }
                        if (!isSolid(x, y, z - 1)) { output.Add(new VoxelFace(cell, VoxelFaceDirection.NegZ)); }
                    }
                }
            }

            return output.Count - before;
        }
    }
}
