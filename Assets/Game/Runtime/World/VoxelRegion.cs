using System;

namespace CUBE.World
{
    /// <summary>
    /// 복셀 PoC 가 새 방식으로 그리는 큐브 칸 직육면체와 그 칸 구획의 "담당 면"(순수 계산).
    /// 담당 면 = 큐브 중심에서 가장 먼 축의 바깥 방향. 면마다 하나의 월드가 있으므로, 같은 구획을 두 월드가 그리지 않게 가른다.
    /// </summary>
    public readonly struct VoxelRegion
    {
        public VoxelRegion(Int3 min, Int3 max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>포함하는 가장 작은 칸.</summary>
        public Int3 Min { get; }

        /// <summary>포함하는 가장 큰 칸(이 칸까지 포함).</summary>
        public Int3 Max { get; }

        /// <summary>칸이 직육면체 안인가.</summary>
        public bool Contains(Int3 cell)
        {
            return cell.X >= Min.X && cell.X <= Max.X && cell.Y >= Min.Y && cell.Y <= Max.Y && cell.Z >= Min.Z && cell.Z <= Max.Z;
        }

        /// <summary>두 직육면체가 겹치는가.</summary>
        public bool Intersects(Int3 otherMin, Int3 otherMax)
        {
            return otherMin.X <= Max.X && otherMax.X >= Min.X
                && otherMin.Y <= Max.Y && otherMax.Y >= Min.Y
                && otherMin.Z <= Max.Z && otherMax.Z >= Min.Z;
        }

        /// <summary>칸을 담당하는 큐브 면의 바깥 법선(축 단위 벡터). 큐브 중심에서 가장 먼 축을 고른다(동률이면 x, y, z 순).</summary>
        public static Int3 OwnerNormal(Int3 cell, int worldSize)
        {
            int mid2 = worldSize - 1; // 중심의 2배 정수(소수 .5 를 피한다)
            int dx = (2 * cell.X) - mid2;
            int dy = (2 * cell.Y) - mid2;
            int dz = (2 * cell.Z) - mid2;
            int ax = Math.Abs(dx);
            int ay = Math.Abs(dy);
            int az = Math.Abs(dz);
            if (ax >= ay && ax >= az)
            {
                return new Int3(dx >= 0 ? 1 : -1, 0, 0);
            }

            return ay >= az ? new Int3(0, dy >= 0 ? 1 : -1, 0) : new Int3(0, 0, dz >= 0 ? 1 : -1);
        }
    }
}
