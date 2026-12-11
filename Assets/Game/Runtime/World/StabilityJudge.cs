using System;

namespace CUBE.World
{
    /// <summary>
    /// 현재 배치에서 슬롯의 안정도를 판정한다. 최종 배치만 보며 회전 횟수는 기준이 아니다.
    /// 우선순위: 완전(전체) &gt; 안정(완성된 면) &gt; 부분 안정(직선) &gt; 불안정.
    /// </summary>
    public static class StabilityJudge
    {
        private const int Side = CubePlacement.AxisLength;

        /// <summary>UI 에 쓰는 한글 이름.</summary>
        public static string DisplayName(WorldStability stability)
        {
            switch (stability)
            {
                case WorldStability.Perfect:
                    return "완전";
                case WorldStability.Stable:
                    return "안정";
                case WorldStability.PartiallyStable:
                    return "부분 안정";
                default:
                    return "불안정";
            }
        }

        /// <summary>슬롯 번호(0~53)의 안정도.</summary>
        public static WorldStability Judge(BiomeMap biomes, CubePlacement placement, int faceSlotId)
        {
            Validate(biomes, placement);
            if ((uint)faceSlotId >= FaceSlots.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(faceSlotId));
            }

            if (IsPerfect(biomes, placement))
            {
                return WorldStability.Perfect;
            }

            return JudgeOnFace(biomes, placement, faceSlotId);
        }

        /// <summary>슬롯 번호 순서(0~53)로 전부 판정한다.</summary>
        public static WorldStability[] JudgeAll(BiomeMap biomes, CubePlacement placement)
        {
            Validate(biomes, placement);
            var result = new WorldStability[FaceSlots.Count];
            bool perfect = IsPerfect(biomes, placement);
            for (int id = 0; id < result.Length; id++)
            {
                result[id] = perfect ? WorldStability.Perfect : JudgeOnFace(biomes, placement, id);
            }

            return result;
        }

        /// <summary>여섯 면이 모두 완성되어 있는가(완전).</summary>
        public static bool IsPerfect(BiomeMap biomes, CubePlacement placement)
        {
            Validate(biomes, placement);
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                if (!IsFaceComplete(biomes.BiomesOnWorldFace(placement, face)))
                {
                    return false;
                }
            }

            return true;
        }

        // 완전이 아닐 때의 판정: 완성된 면이면 안정, 같은 면 안의 가로·세로 줄이 한 군계면 부분 안정.
        // PROVISIONAL(확정 아님): "직선"을 큰 면 안의 가로·세로 줄로만 본다. 대각선과 면 모서리를 건너는 줄은 포함하지 않는다.
        private static WorldStability JudgeOnFace(BiomeMap biomes, CubePlacement placement, int faceSlotId)
        {
            FaceSlotPose pose = placement.GetFaceSlotPose(faceSlotId);
            BiomeKind[] grid = biomes.BiomesOnWorldFace(placement, pose.Face);
            if (IsFaceComplete(grid))
            {
                return WorldStability.Stable;
            }

            int index = IndexOnFace(pose);
            int row = index / Side;
            int col = index % Side;
            return IsLineSame(grid, row * Side, 1) || IsLineSame(grid, col, Side)
                ? WorldStability.PartiallyStable
                : WorldStability.Unstable;
        }

        private static bool IsFaceComplete(BiomeKind[] grid)
        {
            for (int i = 1; i < grid.Length; i++)
            {
                if (grid[i] != grid[0])
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsLineSame(BiomeKind[] grid, int start, int step)
        {
            return grid[start] == grid[start + step] && grid[start] == grid[start + (2 * step)];
        }

        // BiomeMap.BiomesOnWorldFace 가 면 안 칸을 늘어놓는 순서(행 우선)와 같은 규칙이다.
        private static int IndexOnFace(FaceSlotPose pose)
        {
            Int3 p = pose.Position;
            switch (pose.Face / 2)
            {
                case 0:
                    return (p.Y * Side) + p.Z;
                case 1:
                    return (p.X * Side) + p.Z;
                default:
                    return (p.X * Side) + p.Y;
            }
        }

        private static void Validate(BiomeMap biomes, CubePlacement placement)
        {
            if (biomes == null)
            {
                throw new ArgumentNullException(nameof(biomes));
            }

            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }
        }
    }
}
