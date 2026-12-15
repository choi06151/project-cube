using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 동굴 입구 구덩이(디렉터 요청 2026-12-15: 입구가 평지로 보여 마인크래프트처럼 파인 구덩이로).
    /// 하늘에서 보이는 구덩이 = 그 열의 첫 땅 칸(지면 깊이)이 비어 있는 열. 경사진 땅에서도 입구 둘레가 넓게 파여야 한다.
    /// </summary>
    public class CaveMouthBowlTests
    {
        private const int Window = 14;
        private const int MinBowlWidth = 6; // PROVISIONAL(확정 아님): 경사 폭(5)보다 넓게 파여야 구덩이로 보인다.
        private const int MinVisiblePitColumns = 40; // PROVISIONAL(확정 아님): 가파른 벽 구덩이는 접시(반지름 9)보다 발자국이 좁다(반지름 7). 깊이는 아래 바닥 테스트가 지킨다.
        private static readonly int[] SampleSeeds = { 12345, 777 };

        [Test]
        public void EveryEntrance_HasAWideVisiblePit_EvenOnSlopedGround()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
                int last = field.WorldSize - 1;
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    int face = CaveNetworkTests.NearestFace(field, entrance);
                    int axis = face / 2;
                    bool far = face % 2 == 1;
                    int[] c = { entrance.X, entrance.Y, entrance.Z };
                    int u0 = c[(axis + 1) % 3];
                    int v0 = c[(axis + 2) % 3];

                    Int3 CellAt(int u, int v, int depth)
                    {
                        int[] w = new int[3];
                        w[axis] = far ? last - depth : depth;
                        w[(axis + 1) % 3] = u;
                        w[(axis + 2) % 3] = v;
                        return new Int3(w[0], w[1], w[2]);
                    }

                    int count = 0;
                    int minU = int.MaxValue;
                    int maxU = int.MinValue;
                    int minV = int.MaxValue;
                    int maxV = int.MinValue;
                    for (int du = -Window; du <= Window; du++)
                    {
                        for (int dv = -Window; dv <= Window; dv++)
                        {
                            int depth = field.ReliefAt(CellAt(u0 + du, v0 + dv, 0));
                            if (depth < 0)
                            {
                                continue;
                            }

                            Int3 top = CellAt(u0 + du, v0 + dv, depth);
                            if (!field.Contains(top) || field.IsSolid(top))
                            {
                                continue;
                            }

                            count++;
                            minU = System.Math.Min(minU, du);
                            maxU = System.Math.Max(maxU, du);
                            minV = System.Math.Min(minV, dv);
                            maxV = System.Math.Max(maxV, dv);
                        }
                    }

                    int width = count == 0 ? 0 : System.Math.Min(maxU - minU + 1, maxV - minV + 1);
                    Assert.That(width, Is.GreaterThanOrEqualTo(MinBowlWidth), $"시드 {seed}: 입구 {entrance} 둘레에 보이는 구덩이가 좁다(폭 {width})");
                    Assert.That(count, Is.GreaterThanOrEqualTo(MinVisiblePitColumns), $"시드 {seed}: 입구 {entrance} 보이는 구덩이 열 {count}개");
                }
            }
        }
        // 구덩이가 "파인 곳"으로 읽히려면 접시가 아니라 깊고 평평한 바닥 + 가파른 벽이어야 한다(디렉터 2026-12-15 재확인: 화면에서 평지로 보임).
        private const int MinFloorDepth = 4; // PROVISIONAL(확정 아님): 입구 지면 기준 바닥 깊이(굵은 칸).
        private const int MinFloorColumns = 35; // PROVISIONAL(확정 아님): 바닥 깊이까지 파인 열 수(평평한 바닥 원반).

        /// <summary>
        /// 입구 표식(입구 칸)은 구덩이 안에 있어야 한다. 구덩이가 입구에서 7칸 앞에 파여 있으면
        /// 표식 옆에 서도 구덩이가 화면(카메라 아래쪽) 밖이라 평지로 보인다(디렉터 2026-12-15 "그대론데" — 실측: 입구는 화면 안, 바닥은 화면 밖 투영).
        /// </summary>
        [Test]
        public void EveryEntrance_MouthItselfIsDugToTheFloor_NotLeftAtThePitEdge()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
                int last = field.WorldSize - 1;
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    int face = CaveNetworkTests.NearestFace(field, entrance);
                    int axis = face / 2;
                    bool far = face % 2 == 1;
                    int[] c = { entrance.X, entrance.Y, entrance.Z };
                    int u0 = c[(axis + 1) % 3];
                    int v0 = c[(axis + 2) % 3];

                    Int3 CellAt(int depth)
                    {
                        int[] w = new int[3];
                        w[axis] = far ? last - depth : depth;
                        w[(axis + 1) % 3] = u0;
                        w[(axis + 2) % 3] = v0;
                        return new Int3(w[0], w[1], w[2]);
                    }

                    int mouthGround = field.ReliefAt(CellAt(0));
                    Int3 floorCell = CellAt(mouthGround + MinFloorDepth - 1);
                    bool dug = field.Contains(floorCell) && !field.IsSolid(floorCell);
                    Assert.That(dug, Is.True, $"시드 {seed}: 입구 {entrance} 칸이 바닥 깊이까지 파이지 않았다(구덩이가 입구를 비껴갔다)");
                }
            }
        }

        [Test]
        public void EveryEntrance_PitHasADeepFlatFloor_NotAShallowDish()
        {
            foreach (int seed in SampleSeeds)
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
                int last = field.WorldSize - 1;
                foreach (Int3 entrance in field.CaveEntrances)
                {
                    int face = CaveNetworkTests.NearestFace(field, entrance);
                    int axis = face / 2;
                    bool far = face % 2 == 1;
                    int[] c = { entrance.X, entrance.Y, entrance.Z };
                    int u0 = c[(axis + 1) % 3];
                    int v0 = c[(axis + 2) % 3];

                    Int3 CellAt(int u, int v, int depth)
                    {
                        int[] w = new int[3];
                        w[axis] = far ? last - depth : depth;
                        w[(axis + 1) % 3] = u;
                        w[(axis + 2) % 3] = v;
                        return new Int3(w[0], w[1], w[2]);
                    }

                    bool Open(int u, int v, int depth)
                    {
                        Int3 cell = CellAt(u, v, depth);
                        return field.Contains(cell) && !field.IsSolid(cell);
                    }

                    int mouthGround = field.ReliefAt(CellAt(u0, v0, 0));
                    bool deep = false;
                    int floorColumns = 0;
                    for (int du = -(Window - 2); du <= Window - 2; du++)
                    {
                        for (int dv = -(Window - 2); dv <= Window - 2; dv++)
                        {
                            if (Open(u0 + du, v0 + dv, mouthGround + MinFloorDepth - 1) && Open(u0 + du, v0 + dv, mouthGround + MinFloorDepth))
                            {
                                floorColumns++;
                                deep = true;
                            }
                        }
                    }

                    Assert.That(deep, Is.True, $"시드 {seed}: 입구 {entrance} 가 지면 {MinFloorDepth}칸 깊이까지 파이지 않았다");
                    Assert.That(floorColumns, Is.GreaterThanOrEqualTo(MinFloorColumns), $"시드 {seed}: 입구 {entrance} 바닥 깊이 열 {floorColumns}개(평평한 바닥이 아니다)");
                }
            }
        }

        [Test]
        public void IsSunkAt_MarksThePitColumnsNearTopFaceEntrances_AndNothingFarAway()
        {
            var field = new TerrainField(12345, SlotScale.DefaultSlotCells);
            var placement = CubePlacement.CreateInitial();
            var surface = new DetailSurface(field, placement, new Int3(0, 1, 0), SlotScale.DetailRefine);
            FaceFrame frame = FaceFrame.ForNormal(new Int3(0, 1, 0), field.WorldSize);
            int refine = SlotScale.DetailRefine;
            int near = 0;
            int checkedEntrances = 0;
            foreach (Int3 entrance in field.CaveEntrances)
            {
                Int3 face = frame.ToFaceCell(SlotCellMapper.SourceCellToWorldCell(placement, entrance, field.SlotSize));
                if (face.Y < field.WorldSize - field.MaxRelief - 4)
                {
                    continue;
                }

                checkedEntrances++;
                int u0 = (face.X * refine) + (refine / 2);
                int v0 = (face.Z * refine) + (refine / 2);
                for (int du = -(Window * refine); du <= Window * refine; du++)
                {
                    for (int dv = -(Window * refine); dv <= Window * refine; dv++)
                    {
                        int u = u0 + du;
                        int v = v0 + dv;
                        if ((uint)u < surface.Width && (uint)v < surface.Width && surface.IsSunkAt(u, v))
                        {
                            near++;
                        }
                    }
                }
            }

            Assert.That(checkedEntrances, Is.GreaterThan(0));
            Assert.That(near, Is.GreaterThanOrEqualTo(checkedEntrances * 60), "입구마다 파인 열이 충분히 있어야 한다");

            int sunk = 0;
            int total = 0;
            for (int u = 0; u < surface.Width; u += 5)
            {
                for (int v = 0; v < surface.Width; v += 5)
                {
                    total++;
                    sunk += surface.IsSunkAt(u, v) ? 1 : 0;
                }
            }

            Assert.That(sunk, Is.LessThan(total / 10), "면 대부분은 파이지 않은 땅이다(비탈·골짜기를 구덩이로 오인하지 않는다)");
        }
    }
}
