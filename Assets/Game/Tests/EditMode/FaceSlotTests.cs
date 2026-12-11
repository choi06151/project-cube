using System.Collections.Generic;
using System.Linq;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>확정 기획: 슬롯 = 작은 큐브의 노출 면(54개). 군계 6종 × 9슬롯, 섞인 시작 배치, 회전·복원.</summary>
    public sealed class FaceSlotTests
    {
        private const int NegX = 0;
        private const int PosX = 1;
        private const int NegY = 2;
        private const int PosY = 3;
        private const int NegZ = 4;
        private const int PosZ = 5;

        private static IEnumerable<Int3> AllCells()
        {
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                yield return CubePlacement.OriginalPositionOf(id);
            }
        }

        [Test]
        public void FaceSlots_Are54_Unique_AndRoundTrip()
        {
            Assert.AreEqual(54, FaceSlots.Count);
            var seen = new HashSet<(Int3, int)>();
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                Int3 cell = FaceSlots.CellOf(id);
                int face = FaceSlots.FaceOf(id);
                Assert.IsTrue(FaceSlots.IsExposed(cell, face), $"slot {id}");
                Assert.AreEqual(id, FaceSlots.IdOf(cell, face));
                Assert.IsTrue(seen.Add((cell, face)), $"slot {id} 중복");
            }

            int exposedPairs = 0;
            foreach (Int3 cell in AllCells())
            {
                for (int face = 0; face < FaceSlots.FaceCount; face++)
                {
                    exposedPairs += FaceSlots.IsExposed(cell, face) ? 1 : 0;
                }
            }

            Assert.AreEqual(54, exposedPairs);
        }

        [Test]
        public void ExposedCount_Is3ForCorners_2ForEdges_1ForFaceCenters_0ForCore()
        {
            var histogram = new int[4];
            foreach (Int3 cell in AllCells())
            {
                int count = FaceSlots.ExposedCount(cell);
                histogram[count]++;
                int outerAxes = (cell.X != 1 ? 1 : 0) + (cell.Y != 1 ? 1 : 0) + (cell.Z != 1 ? 1 : 0);
                Assert.AreEqual(outerAxes, count, $"{cell}");
            }

            Assert.AreEqual(1, histogram[0], "내부 중심");
            Assert.AreEqual(6, histogram[1], "큰 면 가운데");
            Assert.AreEqual(12, histogram[2], "모서리 가운데");
            Assert.AreEqual(8, histogram[3], "꼭짓점");
        }

        [Test]
        public void EachBigFace_HasNineSlots()
        {
            var perFace = new int[6];
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                perFace[FaceSlots.FaceOf(id)]++;
            }

            CollectionAssert.AreEqual(new[] { 9, 9, 9, 9, 9, 9 }, perFace);
        }

        [Test]
        public void Normal_AndFaceOfNormal_AreInverse()
        {
            for (int face = 0; face < 6; face++)
            {
                Assert.AreEqual(face, FaceSlots.FaceOfNormal(FaceSlots.Normal(face)));
            }

            Assert.AreEqual(new Int3(1, 0, 0), FaceSlots.Normal(PosX));
            Assert.AreEqual(new Int3(0, -1, 0), FaceSlots.Normal(NegY));
            Assert.AreEqual(new Int3(0, 0, 1), FaceSlots.Normal(PosZ));
        }

        [Test]
        public void BiomeMap_PicksSixDistinctBiomes_NineSlotsEach_ForManySeeds()
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                BiomeMap map = BiomeMap.ForSeed(seed);
                var counts = new Dictionary<BiomeKind, int>();
                for (int id = 0; id < FaceSlots.Count; id++)
                {
                    BiomeKind b = map.OfFaceSlot(id);
                    counts[b] = counts.TryGetValue(b, out int c) ? c + 1 : 1;
                }

                Assert.AreEqual(6, counts.Count, $"seed {seed}");
                Assert.IsTrue(counts.Values.All(v => v == 9), $"seed {seed}: {string.Join(",", counts.Select(p => p.Key + "=" + p.Value))}");
                Assert.AreEqual(6, map.FaceBiomes.Distinct().Count());
            }
        }

        [Test]
        public void BiomeMap_CompletedState_EveryFaceIsOneBiome()
        {
            BiomeMap map = BiomeMap.ForSeed(2026);
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                Assert.AreEqual(map.FaceBiomes[FaceSlots.FaceOf(id)], map.OfFaceSlot(id));
            }

            CubePlacement initial = CubePlacement.CreateInitial();
            for (int face = 0; face < 6; face++)
            {
                BiomeKind[] onFace = map.BiomesOnWorldFace(initial, face);
                Assert.AreEqual(9, onFace.Length);
                Assert.IsTrue(onFace.All(b => b == map.FaceBiomes[face]));
            }
        }

        [Test]
        public void BiomeMap_SameSeedSameResult_DifferentSeedsDiffer()
        {
            BiomeMap a = BiomeMap.ForSeed(9001);
            BiomeMap b = BiomeMap.ForSeed(9001);
            for (int id = 0; id < FaceSlots.Count; id++)
            {
                Assert.AreEqual(a.OfFaceSlot(id), b.OfFaceSlot(id));
            }

            var distinctLayouts = new HashSet<string>();
            for (int seed = 1; seed <= 60; seed++)
            {
                distinctLayouts.Add(string.Join(",", BiomeMap.ForSeed(seed).FaceBiomes));
            }

            Assert.Greater(distinctLayouts.Count, 20);
        }

        [Test]
        public void BiomeMap_CanUseEveryCandidate_AcrossSeeds()
        {
            var used = new HashSet<BiomeKind>();
            for (int seed = 1; seed <= 200; seed++)
            {
                foreach (BiomeKind b in BiomeMap.ForSeed(seed).FaceBiomes)
                {
                    used.Add(b);
                }
            }

            Assert.AreEqual(BiomeMap.BiomeCount, used.Count);
        }

        [Test]
        public void BiomeMap_FewerThanSixCandidates_ReportsShortage_InsteadOfFillingWithDuplicates()
        {
            var five = new List<BiomeKind> { BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Lake, BiomeKind.Desert };
            var ex = Assert.Throws<InsufficientBiomeCandidatesException>(() => BiomeMap.ForSeed(1, five));
            Assert.AreEqual(5, ex.Available);
            Assert.AreEqual(6, ex.Required);
            Assert.AreEqual(1, ex.Missing);

            // 같은 군계를 여러 번 적어도 서로 다른 종류만 센다.
            var duplicated = new List<BiomeKind> { BiomeKind.Grass, BiomeKind.Grass, BiomeKind.Forest, BiomeKind.Forest, BiomeKind.Snow, BiomeKind.Snow, BiomeKind.Lake, BiomeKind.Lake };
            var ex2 = Assert.Throws<InsufficientBiomeCandidatesException>(() => BiomeMap.ForSeed(1, duplicated));
            Assert.AreEqual(4, ex2.Available);
            Assert.AreEqual(2, ex2.Missing);

            Assert.Throws<InsufficientBiomeCandidatesException>(() => BiomeMap.ForSeed(1, new List<BiomeKind>()));
        }

        [Test]
        public void BiomeMap_ExactlySixCandidates_UsesAllSix()
        {
            var six = new List<BiomeKind> { BiomeKind.Ice, BiomeKind.Volcano, BiomeKind.Crystal, BiomeKind.Mushroom, BiomeKind.Lake, BiomeKind.Desert };
            BiomeMap map = BiomeMap.ForSeed(5, six);
            CollectionAssert.AreEquivalent(six, map.FaceBiomes);
        }

        [Test]
        public void StartLayout_IsDeterministic_Scrambled_AndHasAMixedFace()
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                RunLayout layout = RunLayout.ForSeed(seed);
                RunLayout again = RunLayout.ForSeed(seed);
                Assert.IsTrue(layout.Start.IsSameAs(again.Start), $"seed {seed} 결정성");
                CollectionAssert.AreEqual(layout.ScrambleMoves.Select(m => m.ToString()), again.ScrambleMoves.Select(m => m.ToString()));
                Assert.Greater(layout.ScrambleMoves.Count, 0);
                Assert.IsFalse(layout.Start.IsSameAs(CubePlacement.CreateInitial()), $"seed {seed}: 섞이지 않음");

                bool anyMixed = false;
                for (int face = 0; face < 6; face++)
                {
                    anyMixed |= layout.Biomes.BiomesOnWorldFace(layout.Start, face).Distinct().Count() > 1;
                }

                Assert.IsTrue(anyMixed, $"seed {seed}: 여러 군계가 섞인 면이 없다");
            }
        }

        [Test]
        public void CompletedLayout_StartsSolved_WithSixUniformFaces_AndSameBiomesAsScrambled()
        {
            RunLayout done = RunLayout.CompletedForSeed(77);
            Assert.IsTrue(done.Start.IsSameAs(CubePlacement.CreateInitial()));
            Assert.AreEqual(0, done.ScrambleMoves.Count);
            for (int face = 0; face < 6; face++)
            {
                Assert.IsTrue(done.Biomes.BiomesOnWorldFace(done.Start, face).All(b => b == done.Biomes.FaceBiomes[face]));
            }

            CollectionAssert.AreEqual(RunLayout.ForSeed(77).Biomes.FaceBiomes, done.Biomes.FaceBiomes);
        }

        [Test]
        public void StartLayout_MovesAreRealPlayerMoves_AndReplayGivesTheSameStart()
        {
            RunLayout layout = RunLayout.ForSeed(77);
            CubePlacement replay = CubePlacement.CreateInitial();
            foreach (LayerMove move in layout.ScrambleMoves)
            {
                Assert.IsTrue(move.Layer >= 0 && move.Layer < 3);
                Assert.IsTrue(move.QuarterTurns != 0 && move.QuarterTurns >= -2 && move.QuarterTurns <= 2);
                replay = replay.RotateLayer(move.Axis, move.Layer, move.QuarterTurns);
            }

            Assert.IsTrue(replay.IsSameAs(layout.Start));
        }

        [Test]
        public void StartLayout_StillHasSixBiomesTimesNineSlotsOnTheSurface()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                RunLayout layout = RunLayout.ForSeed(seed);
                var counts = new Dictionary<BiomeKind, int>();
                var seenSlots = new HashSet<int>();
                for (int face = 0; face < 6; face++)
                {
                    BiomeKind[] onFace = layout.Biomes.BiomesOnWorldFace(layout.Start, face);
                    Assert.AreEqual(9, onFace.Length);
                    foreach (BiomeKind b in onFace)
                    {
                        counts[b] = counts.TryGetValue(b, out int c) ? c + 1 : 1;
                    }
                }

                for (int id = 0; id < FaceSlots.Count; id++)
                {
                    FaceSlotPose pose = layout.Start.GetFaceSlotPose(id);
                    Assert.IsTrue(FaceSlots.IsExposed(pose.Position, pose.Face), $"seed {seed} slot {id}: 회전 뒤 바깥에 노출되지 않음");
                    Assert.IsTrue(seenSlots.Add(layout.Start.FaceSlotIdAt(pose.Position, pose.Face)));
                }

                Assert.AreEqual(54, seenSlots.Count);
                Assert.AreEqual(6, counts.Count, $"seed {seed}");
                Assert.IsTrue(counts.Values.All(v => v == 9), $"seed {seed}");
            }
        }

        [Test]
        public void ReplayingSolveMoves_RestoresAllSixFaces()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                RunLayout layout = RunLayout.ForSeed(seed);
                CubePlacement placement = layout.Start;
                foreach (LayerMove move in layout.SolveMoves())
                {
                    placement = placement.Apply(move);
                }

                Assert.IsTrue(placement.IsSameAs(CubePlacement.CreateInitial()), $"seed {seed}");
                for (int face = 0; face < 6; face++)
                {
                    BiomeKind[] onFace = layout.Biomes.BiomesOnWorldFace(placement, face);
                    Assert.IsTrue(onFace.All(b => b == layout.Biomes.FaceBiomes[face]), $"seed {seed} face {face}");
                }
            }
        }

        [Test]
        public void PlayerRotationsThenReverse_RestoreEveryFaceSlotPose()
        {
            RunLayout layout = RunLayout.ForSeed(31);
            var moves = new[]
            {
                new LayerMove(Axis.X, 1, 1), new LayerMove(Axis.Z, 2, -1), new LayerMove(Axis.Y, 0, 2), new LayerMove(Axis.X, 2, 1), new LayerMove(Axis.Y, 1, -1),
            };

            CubePlacement placement = layout.Start;
            foreach (LayerMove m in moves)
            {
                placement = placement.Apply(m);
            }

            for (int id = 0; id < FaceSlots.Count; id++)
            {
                FaceSlotPose pose = placement.GetFaceSlotPose(id);
                Assert.IsTrue(FaceSlots.IsExposed(pose.Position, pose.Face));
            }

            for (int i = moves.Length - 1; i >= 0; i--)
            {
                placement = placement.Apply(moves[i].Inverse());
            }

            Assert.IsTrue(placement.IsSameAs(layout.Start));
        }

        [Test]
        public void CornerCube_ThreeSlotsKeepTheirOwnBiomes_AndMoveToTheRightPlaceAndFacing()
        {
            // 완성 상태의 꼭짓점 작은 큐브 (2,2,2): +X, +Y, +Z 면이 각각 서로 다른 군계의 슬롯이다.
            BiomeMap biomes = BiomeMap.ForSeed(4242);
            var corner = new Int3(2, 2, 2);
            int slotX = FaceSlots.IdOf(corner, PosX);
            int slotY = FaceSlots.IdOf(corner, PosY);
            int slotZ = FaceSlots.IdOf(corner, PosZ);
            BiomeKind biomeX = biomes.FaceBiomes[PosX];
            BiomeKind biomeY = biomes.FaceBiomes[PosY];
            BiomeKind biomeZ = biomes.FaceBiomes[PosZ];
            Assert.AreEqual(3, new[] { biomeX, biomeY, biomeZ }.Distinct().Count());

            CubePlacement placement = CubePlacement.CreateInitial();
            AssertPose(placement, slotX, new Int3(2, 2, 2), PosX);
            AssertPose(placement, slotY, new Int3(2, 2, 2), PosY);
            AssertPose(placement, slotZ, new Int3(2, 2, 2), PosZ);

            // Y축 맨 위 층을 +90°: (x,y,z)→(z,y,-x). 꼭짓점은 (2,2,0) 으로, +X→-Z, +Y→+Y, +Z→+X.
            placement = placement.RotateLayer(Axis.Y, 2, 1);
            AssertPose(placement, slotX, new Int3(2, 2, 0), NegZ);
            AssertPose(placement, slotY, new Int3(2, 2, 0), PosY);
            AssertPose(placement, slotZ, new Int3(2, 2, 0), PosX);
            Assert.AreEqual(biomeX, biomes.AtWorldFace(placement, new Int3(2, 2, 0), NegZ));
            Assert.AreEqual(biomeY, biomes.AtWorldFace(placement, new Int3(2, 2, 0), PosY));
            Assert.AreEqual(biomeZ, biomes.AtWorldFace(placement, new Int3(2, 2, 0), PosX));
            Assert.AreEqual(biomeX, biomes.OfFaceSlot(slotX));
            Assert.AreEqual(biomeY, biomes.OfFaceSlot(slotY));
            Assert.AreEqual(biomeZ, biomes.OfFaceSlot(slotZ));

            // X축 x=2 층을 +90°: (x,y,z)→(x,-z,y). (2,2,0)→(2,2,2), -Z→+Y, +Y→+Z, +X→+X.
            placement = placement.RotateLayer(Axis.X, 2, 1);
            AssertPose(placement, slotX, new Int3(2, 2, 2), PosY);
            AssertPose(placement, slotY, new Int3(2, 2, 2), PosZ);
            AssertPose(placement, slotZ, new Int3(2, 2, 2), PosX);
            Assert.AreEqual(biomeX, biomes.AtWorldFace(placement, new Int3(2, 2, 2), PosY));
            Assert.AreEqual(biomeY, biomes.AtWorldFace(placement, new Int3(2, 2, 2), PosZ));
            Assert.AreEqual(biomeZ, biomes.AtWorldFace(placement, new Int3(2, 2, 2), PosX));

            // 이 꼭짓점이 없는 층(Z 맨 아래, z=0)을 돌려도 세 슬롯은 그대로다.
            CubePlacement other = placement.RotateLayer(Axis.Z, 0, 1);
            AssertPose(other, slotX, new Int3(2, 2, 2), PosY);

            // 되돌리면 처음 자세.
            placement = placement.RotateLayer(Axis.X, 2, -1).RotateLayer(Axis.Y, 2, -1);
            AssertPose(placement, slotX, new Int3(2, 2, 2), PosX);
            AssertPose(placement, slotY, new Int3(2, 2, 2), PosY);
            AssertPose(placement, slotZ, new Int3(2, 2, 2), PosZ);
        }

        [Test]
        public void FaceCenterCube_HasOneSlot_AndStaysOnItsFaceWhenSpunInPlace()
        {
            BiomeMap biomes = BiomeMap.ForSeed(8);
            var center = new Int3(1, 2, 1);
            int slot = FaceSlots.IdOf(center, PosY);
            CubePlacement placement = CubePlacement.CreateInitial().RotateLayer(Axis.Y, 2, 1);
            AssertPose(placement, slot, center, PosY);
            Assert.AreEqual(biomes.FaceBiomes[PosY], biomes.AtWorldFace(placement, center, PosY));
        }

        [Test]
        public void CoreAdjacentBiomes_AreTheSixFaceCenterSlots()
        {
            RunLayout layout = RunLayout.ForSeed(123);
            BiomeKind[] adjacent = layout.Biomes.CoreAdjacentBiomes(layout.Start);
            Assert.AreEqual(6, adjacent.Length);
            var expected = new[]
            {
                layout.Biomes.AtWorldFace(layout.Start, new Int3(2, 1, 1), PosX),
                layout.Biomes.AtWorldFace(layout.Start, new Int3(0, 1, 1), NegX),
                layout.Biomes.AtWorldFace(layout.Start, new Int3(1, 1, 2), PosZ),
                layout.Biomes.AtWorldFace(layout.Start, new Int3(1, 1, 0), NegZ),
                layout.Biomes.AtWorldFace(layout.Start, new Int3(1, 2, 1), PosY),
                layout.Biomes.AtWorldFace(layout.Start, new Int3(1, 0, 1), NegY),
            };
            CollectionAssert.AreEqual(expected, adjacent);
        }

        [Test]
        public void OfCellFace_InteriorFace_ReadsTheOuterSlotOnTheSameSide()
        {
            BiomeMap biomes = BiomeMap.ForSeed(55);
            // (1,2,1) 큐브의 +X 면은 안쪽이다 → 같은 +X 쪽 가장 바깥 칸(2,2,1)의 +X 슬롯을 읽는다.
            int cellId = CubePlacement.IdOf(new Int3(1, 2, 1));
            Assert.AreEqual(biomes.OfFaceSlot(FaceSlots.IdOf(new Int3(2, 2, 1), PosX)), biomes.OfCellFace(cellId, PosX));
            Assert.AreEqual(biomes.FaceBiomes[PosX], biomes.OfCellFace(cellId, PosX));
        }

        private static void AssertPose(CubePlacement placement, int slotId, Int3 position, int face)
        {
            FaceSlotPose pose = placement.GetFaceSlotPose(slotId);
            Assert.AreEqual(position, pose.Position, $"slot {slotId} 위치");
            Assert.AreEqual(face, pose.Face, $"slot {slotId} 방향");
            Assert.AreEqual(slotId, placement.FaceSlotIdAt(position, face), $"slot {slotId} 역조회");
        }
    }
}
