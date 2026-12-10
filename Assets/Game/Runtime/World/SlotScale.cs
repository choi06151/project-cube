using System;

namespace CUBE.World
{
    /// <summary>
    /// 슬롯 탐험 거리·블록 크기·기준 보행 속도의 단일 기준 정의.
    /// 디렉터 확정(2026-12-10): 모든 슬롯의 가로·세로 탐험 거리를 기준선(132)의 3배(396, 표면적 9배)로 넓히되,
    /// 캐릭터 크기·이동 속도·블록 한 변의 체감 크기는 유지한다.
    /// </summary>
    public static class SlotScale
    {
        /// <summary>확장 전 기준 슬롯 한 변의 원본 칸 수(= 평탄 기준 132 월드 단위).</summary>
        public const int BaselineSlotCells = 132;

        /// <summary>디렉터 확정 선형 확장 배율(가로·세로 각 3배 → 표면적 9배).</summary>
        public const int ExpansionFactor = 3;

        /// <summary>확장 후 기본 슬롯 한 변의 원본 칸 수(396, 월드 전체 1188).</summary>
        public const int DefaultSlotCells = BaselineSlotCells * ExpansionFactor;

        /// <summary>상세 지면 해상도 배율(원본 1칸 = 상세 블록 2×2).</summary>
        public const int DetailRefine = 2;

        /// <summary>상세 지면 블록 한 변의 월드 길이(0.5 월드 단위). 확장 전후 동일.</summary>
        public const float BlockSize = 1f / DetailRefine;

        // PROVISIONAL(확정 아님): 확장 전 SlotExplorer 단독 횡단 기준 시간(초).
        /// <summary>확장 전 기준선 슬롯을 SlotExplorer 단독 속도로 횡단하던 시간(초).</summary>
        public const float BaselineExplorerCrossSeconds = 15f;

        /// <summary>
        /// SlotExplorer 단독 보행 속도(상세 블록/초). 슬롯이 넓어져도 속도는 유지한다(264 / 15 = 17.6 블록/초 = 8.8 월드 단위/초).
        /// </summary>
        public const float ExplorerWalkBlocksPerSecond = (BaselineSlotCells * DetailRefine) / BaselineExplorerCrossSeconds;

        // PROVISIONAL(확정 아님): 큐브 전체 뷰(1×1×1 슬롯) 메시 생성 시 슬롯당 목표 표본 해상도.
        /// <summary>큐브 전체 뷰에서 슬롯 한 변을 샘플링할 목표 칸 수.</summary>
        public const int TargetOverviewCellsPerSlot = 66;

        /// <summary>슬롯 한 변의 상세 블록 수.</summary>
        public static int FineSlotWidth(int slotCells, int refine = DetailRefine)
        {
            if (slotCells < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotCells));
            }

            if (refine < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(refine));
            }

            return slotCells * refine;
        }

        /// <summary>평탄한 지형에서 슬롯 한쪽 경계부터 반대쪽 경계까지의 실제 탐험 거리(월드 단위).</summary>
        public static float SlotWorldLength(int slotCells, int refine = DetailRefine)
        {
            return FineSlotWidth(slotCells, refine) * (1f / refine);
        }

        /// <summary>평탄한 지형에서 슬롯 하나의 표면적(월드 단위²).</summary>
        public static float SlotWorldArea(int slotCells)
        {
            float side = SlotWorldLength(slotCells);
            return side * side;
        }

        /// <summary>평탄한 기준 경로에서 슬롯 한 변을 일정 속도로 횡단하는 데 걸리는 시간(초).</summary>
        public static float FlatTraversalSeconds(int slotCells, float speedBlocksPerSecond, int refine = DetailRefine)
        {
            if (speedBlocksPerSecond <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(speedBlocksPerSecond));
            }

            return FineSlotWidth(slotCells, refine) / speedBlocksPerSecond;
        }

        /// <summary>
        /// 큐브 전체 뷰(슬롯 한 변 = 1 월드 단위)에서 <paramref name="slotCells"/>를 깔끔하게 나누는 표본 간격을 구한다.
        /// 작은 슬롯은 1을, 396칸 슬롯은 6(슬롯당 66표본)을 돌려준다.
        /// </summary>
        public static int OverviewSampleStride(int slotCells, int targetOverviewCells = TargetOverviewCellsPerSlot)
        {
            if (slotCells < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(slotCells));
            }

            if (targetOverviewCells < 1 || slotCells <= targetOverviewCells)
            {
                return 1;
            }

            int ideal = Math.Max(1, slotCells / targetOverviewCells);
            for (int stride = ideal; stride >= 1; stride--)
            {
                if (slotCells % stride == 0)
                {
                    return stride;
                }
            }

            return 1;
        }
    }
}
