using System;

namespace CUBE.World
{
    /// <summary>
    /// 연속된 원본 지형을 슬롯으로 나누고 다시 배치하는 순수 연산.
    /// </summary>
    public static class SlotLayout
    {
        /// <summary>한 축당 슬롯 수. PRD 확정: 3×3×3.</summary>
        public const int SlotsPerAxis = 3;

        /// <summary>
        /// 원본에서 (slotX, slotZ) 슬롯 영역을 복사한다.
        /// </summary>
        public static HeightField ExtractSlot(HeightField source, int slotX, int slotZ, int slotSize)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (slotSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotSize));
            }

            if ((uint)slotX >= SlotsPerAxis)
            {
                throw new ArgumentOutOfRangeException(nameof(slotX));
            }

            if ((uint)slotZ >= SlotsPerAxis)
            {
                throw new ArgumentOutOfRangeException(nameof(slotZ));
            }

            var slot = new HeightField(slotSize, slotSize);
            int originX = slotX * slotSize;
            int originZ = slotZ * slotSize;
            for (int z = 0; z < slotSize; z++)
            {
                for (int x = 0; x < slotSize; x++)
                {
                    slot[x, z] = source[originX + x, originZ + z];
                }
            }

            return slot;
        }

        /// <summary>
        /// 슬롯 배열(slots[x, z])을 하나의 높이장으로 이어 붙인다. 최초 배치는 원본 순서 그대로다.
        /// </summary>
        public static HeightField Compose(HeightField[,] slots)
        {
            if (slots == null)
            {
                throw new ArgumentNullException(nameof(slots));
            }

            if (slots.GetLength(0) != SlotsPerAxis || slots.GetLength(1) != SlotsPerAxis)
            {
                throw new ArgumentException("슬롯 배열은 3×3 이어야 한다.", nameof(slots));
            }

            int slotSize = slots[0, 0].Width;
            int total = slotSize * SlotsPerAxis;
            var composed = new HeightField(total, total);
            for (int slotZ = 0; slotZ < SlotsPerAxis; slotZ++)
            {
                for (int slotX = 0; slotX < SlotsPerAxis; slotX++)
                {
                    HeightField slot = slots[slotX, slotZ];
                    if (slot.Width != slotSize || slot.Depth != slotSize)
                    {
                        throw new ArgumentException("모든 슬롯의 크기가 같아야 한다.", nameof(slots));
                    }

                    for (int z = 0; z < slotSize; z++)
                    {
                        for (int x = 0; x < slotSize; x++)
                        {
                            composed[(slotX * slotSize) + x, (slotZ * slotSize) + z] = slot[x, z];
                        }
                    }
                }
            }

            return composed;
        }
    }
}
