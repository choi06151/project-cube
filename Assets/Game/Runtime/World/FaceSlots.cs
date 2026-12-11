using System;

namespace CUBE.World
{
    /// <summary>
    /// 확정 기획의 "슬롯": 작은 큐브(셀)에서 바깥으로 노출된 면 하나. 큰 면마다 9개, 전체 54개다.
    /// 기존 코드의 "슬롯 번호"(<see cref="CubePlacement"/> 의 0~26)는 작은 큐브 번호이므로 이 타입의 번호와 다르다.
    /// 면 번호는 축*2 + (0 = 음의 방향, 1 = 양의 방향): 0 -X, 1 +X, 2 -Y, 3 +Y, 4 -Z, 5 +Z.
    /// 번호와 위치는 최초(완성) 배치 기준이며, 회전한 뒤의 위치·방향은 <see cref="CubePlacement.GetFaceSlotPose"/> 로 묻는다.
    /// </summary>
    public static class FaceSlots
    {
        // 슬롯 번호: 작은 큐브 번호 순서, 그 안에서 면 번호 순서로 노출된 면에만 차례로 매긴다.
        private static readonly int[] SlotIds;
        private static readonly Int3[] SlotCells;
        private static readonly int[] SlotFaces;

        static FaceSlots()
        {
            SlotIds = BuildSlotIds(out SlotCells, out SlotFaces);
        }

        /// <summary>전체 슬롯 수: 큰 면 6개 × 9.</summary>
        public const int Count = 54;

        /// <summary>면 수.</summary>
        public const int FaceCount = 6;

        /// <summary>큰 면 하나의 슬롯 수.</summary>
        public const int PerFace = CubePlacement.AxisLength * CubePlacement.AxisLength;

        /// <summary>면 번호의 바깥 법선.</summary>
        public static Int3 Normal(int face)
        {
            EnsureFace(face);
            int sign = (face % 2) == 1 ? 1 : -1;
            switch (face / 2)
            {
                case 0:
                    return new Int3(sign, 0, 0);
                case 1:
                    return new Int3(0, sign, 0);
                default:
                    return new Int3(0, 0, sign);
            }
        }

        /// <summary>축 단위 법선의 면 번호.</summary>
        public static int FaceOfNormal(Int3 normal)
        {
            for (int face = 0; face < FaceCount; face++)
            {
                if (Normal(face) == normal)
                {
                    return face;
                }
            }

            throw new ArgumentException($"{normal} 은 축 단위 법선이 아니다.", nameof(normal));
        }

        /// <summary>작은 큐브(최초 칸)가 그 면을 바깥으로 노출하는가.</summary>
        public static bool IsExposed(Int3 cell, int face)
        {
            EnsureFace(face);
            int edge = (face % 2) == 1 ? CubePlacement.AxisLength - 1 : 0;
            return cell.Get((Axis)(face / 2)) == edge;
        }

        /// <summary>작은 큐브가 노출하는 면의 수(꼭짓점 3, 모서리 2, 큰 면 가운데 1, 내부 0).</summary>
        public static int ExposedCount(Int3 cell)
        {
            int count = 0;
            for (int face = 0; face < FaceCount; face++)
            {
                count += IsExposed(cell, face) ? 1 : 0;
            }

            return count;
        }

        /// <summary>슬롯 번호(0~53).</summary>
        public static int IdOf(Int3 cell, int face)
        {
            EnsureFace(face);
            int cellId = CubePlacement.IdOf(cell);
            if (!IsExposed(cell, face))
            {
                throw new ArgumentException($"{cell} 의 {face} 면은 안쪽이라 슬롯이 아니다.", nameof(face));
            }

            return SlotIds[(cellId * FaceCount) + face];
        }

        /// <summary>슬롯이 속한 작은 큐브의 최초 칸.</summary>
        public static Int3 CellOf(int faceSlotId)
        {
            EnsureSlot(faceSlotId);
            return SlotCells[faceSlotId];
        }

        /// <summary>슬롯의 최초(완성 상태) 바깥 면.</summary>
        public static int FaceOf(int faceSlotId)
        {
            EnsureSlot(faceSlotId);
            return SlotFaces[faceSlotId];
        }

        private static int[] BuildSlotIds(out Int3[] cells, out int[] faces)
        {
            var ids = new int[CubePlacement.SlotCount * FaceCount];
            cells = new Int3[Count];
            faces = new int[Count];
            int next = 0;
            for (int cellId = 0; cellId < CubePlacement.SlotCount; cellId++)
            {
                Int3 cell = CubePlacement.OriginalPositionOf(cellId);
                for (int face = 0; face < FaceCount; face++)
                {
                    ids[(cellId * FaceCount) + face] = -1;
                    if (IsExposed(cell, face))
                    {
                        ids[(cellId * FaceCount) + face] = next;
                        cells[next] = cell;
                        faces[next] = face;
                        next++;
                    }
                }
            }

            return ids;
        }

        private static void EnsureFace(int face)
        {
            if ((uint)face >= FaceCount)
            {
                throw new ArgumentOutOfRangeException(nameof(face));
            }
        }

        private static void EnsureSlot(int faceSlotId)
        {
            if ((uint)faceSlotId >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(faceSlotId));
            }
        }
    }
}
