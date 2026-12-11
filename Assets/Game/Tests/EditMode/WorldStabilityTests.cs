using System.Collections.Generic;
using System.Linq;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// PRD "월드 안정도 시스템"(2026-12-11 확정): 완전 / 안정 / 부분 안정 / 불안정 판정.
    /// 판정은 현재 배치의 슬롯(노출 면 54개) 단위이며 회전 횟수가 아니라 최종 배치만 본다.
    /// </summary>
    public sealed class WorldStabilityTests
    {
        private const int Seed = 4242;

        // 독립 기준: 현재 큰 면의 9칸 군계 배열(3×3, 행 우선)만으로 계산한다. 판정 코드의 슬롯 조회 경로를 쓰지 않는다.
        private static WorldStability Oracle(BiomeMap biomes, CubePlacement placement, int faceSlotId)
        {
            bool allComplete = true;
            for (int face = 0; face < FaceSlots.FaceCount; face++)
            {
                allComplete &= biomes.BiomesOnWorldFace(placement, face).Distinct().Count() == 1;
            }

            if (allComplete)
            {
                return WorldStability.Perfect;
            }

            FaceSlotPose pose = placement.GetFaceSlotPose(faceSlotId);
            BiomeKind[] grid = biomes.BiomesOnWorldFace(placement, pose.Face);
            if (grid.Distinct().Count() == 1)
            {
                return WorldStability.Stable;
            }

            int index = IndexOnFace(pose);
            int row = index / 3;
            int col = index % 3;
            bool rowSame = grid[row * 3] == grid[(row * 3) + 1] && grid[row * 3] == grid[(row * 3) + 2];
            bool colSame = grid[col] == grid[col + 3] && grid[col] == grid[col + 6];
            return rowSame || colSame ? WorldStability.PartiallyStable : WorldStability.Unstable;
        }

        // BiomesOnWorldFace 의 칸 순서와 같은 규칙으로 면 안 위치(0~8)를 계산한다.
        private static int IndexOnFace(FaceSlotPose pose)
        {
            Int3 p = pose.Position;
            switch (pose.Face / 2)
            {
                case 0:
                    return (p.Y * 3) + p.Z;
                case 1:
                    return (p.X * 3) + p.Z;
                default:
                    return (p.X * 3) + p.Y;
            }
        }

        [Test]
        public void CompletedLayout_EverySlot_IsPerfect()
        {
            RunLayout run = RunLayout.CompletedForSeed(Seed);
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                Assert.AreEqual(WorldStability.Perfect, StabilityJudge.Judge(run.Biomes, run.Start, id), $"slot {id}");
            }

            Assert.IsTrue(StabilityJudge.IsPerfect(run.Biomes, run.Start));
        }

        [Test]
        public void FourQuarterTurns_ReturnToPerfect_RegardlessOfTurnCount()
        {
            RunLayout run = RunLayout.CompletedForSeed(Seed);
            CubePlacement placement = run.Start;
            for (int i = 0; i < 4; i++)
            {
                placement = placement.RotateLayer(Axis.X, 2, 1);
            }

            Assert.IsTrue(StabilityJudge.IsPerfect(run.Biomes, placement));
        }

        [Test]
        public void OneTopLayerQuarterTurn_TopAndBottomAreStable_SidesArePartiallyStable()
        {
            RunLayout run = RunLayout.CompletedForSeed(Seed);
            CubePlacement placement = run.Start.RotateLayer(Axis.Y, 2, 1);
            Assert.IsFalse(StabilityJudge.IsPerfect(run.Biomes, placement));

            const int posY = 3;
            const int negY = 2;
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                FaceSlotPose pose = placement.GetFaceSlotPose(id);
                WorldStability expected = pose.Face == posY || pose.Face == negY ? WorldStability.Stable : WorldStability.PartiallyStable;
                Assert.AreEqual(expected, StabilityJudge.Judge(run.Biomes, placement, id), $"slot {id} face {pose.Face}");
            }
        }

        [Test]
        public void Judge_MatchesIndependentOracle_ForManyRandomPlacements()
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                RunLayout run = RunLayout.ForSeed(seed);
                CubePlacement placement = run.Start;
                for (int step = 0; step < 6; step++)
                {
                    for (int id = 0; id < FaceSlots.Count; id++)
                    {
                        Assert.AreEqual(Oracle(run.Biomes, placement, id), StabilityJudge.Judge(run.Biomes, placement, id), $"seed {seed} step {step} slot {id}");
                    }

                    placement = placement.Apply(run.ScrambleMoves[step % run.ScrambleMoves.Count]);
                }
            }
        }

        [Test]
        public void ScrambledStart_ReachesPartialAndUnstable_AndNeverPerfect()
        {
            var seen = new HashSet<WorldStability>();
            for (int seed = 1; seed <= 40; seed++)
            {
                RunLayout run = RunLayout.ForSeed(seed);
                Assert.IsFalse(StabilityJudge.IsPerfect(run.Biomes, run.Start), $"seed {seed}: 섞인 시작은 완전이 아니다");
                foreach (WorldStability s in StabilityJudge.JudgeAll(run.Biomes, run.Start))
                {
                    seen.Add(s);
                }
            }

            CollectionAssert.IsSubsetOf(new[] { WorldStability.Unstable, WorldStability.PartiallyStable }, seen);
        }

        [Test]
        public void JudgeAll_HasOneEntryPerSlot_InSlotIdOrder()
        {
            RunLayout run = RunLayout.ForSeed(Seed);
            WorldStability[] all = StabilityJudge.JudgeAll(run.Biomes, run.Start);
            Assert.AreEqual(FaceSlots.Count, all.Length);
            for (int id = 0; id < all.Length; id++)
            {
                Assert.AreEqual(StabilityJudge.Judge(run.Biomes, run.Start, id), all[id]);
            }
        }

        [Test]
        public void Judge_RejectsOutOfRangeSlot()
        {
            RunLayout run = RunLayout.CompletedForSeed(Seed);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => StabilityJudge.Judge(run.Biomes, run.Start, FaceSlots.Count));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => StabilityJudge.Judge(run.Biomes, run.Start, -1));
        }
    }
}
