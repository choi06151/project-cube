using System;
using System.Collections.Generic;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// T1-a·T1-c: <see cref="DetailSurface.GridPosition"/> 은 이전 <c>DetailWorld.ToPosition</c> 화면 분기의 산식을 그대로 옮긴 것이다.
    /// 기대값은 새 API 가 아니라 이전 산식 사본(<see cref="Baseline"/>: <c>h += (H - R)</c> 후 <c>WorldPosition</c>)에서 구한다.
    /// 허용 오차 0(비트 동일). 연산 순서가 바뀐 구현(<see cref="WrongOrder"/>)은 반례 입력에서 반드시 값이 달라야 한다.
    /// </summary>
    public class DetailSurfaceGridPositionTests
    {
        private static readonly Int3[] Faces =
        {
            new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(1, 0, 0),
            new Int3(-1, 0, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        // 정수 높이, 소수 높이(_shownFeet 류), 소품 h+0.7f, 음수 오프셋, 큰 값(반례 영역).
        private static readonly float[] Heights =
        {
            0f, 1f, 5f, 17f, 33f, 12.35f, 24.5f, 3f + 0.7f, 17f + 0.7f, -0.5f, -1.5f, -12.25f, 2326.3f, 4000.3f, 4090.3f,
        };

        /// <summary>이전 <c>ToPosition</c> 화면 분기의 독립 사본. 새 API 를 쓰지 않는다.</summary>
        private static SurfaceVector3 Baseline(DetailSurface surface, float u, float h, float v, int reference)
        {
            h += surface.HeightAt((int)Math.Floor(u), (int)Math.Floor(v)) - reference;
            return surface.WorldPosition(u, h, v);
        }

        /// <summary>연산 순서만 바꾼 오구현 <c>(h + H) - R</c>. 이 테스트가 이를 잡아내는지 보이는 데만 쓴다.</summary>
        private static SurfaceVector3 WrongOrder(DetailSurface surface, float u, float h, float v, int reference)
        {
            // 명시 캐스트로 중간 합을 float32 로 반올림한다. 캐스트가 없으면 런타임(Unity Mono)이 중간값을 더 넓은 정밀도로
            // 계산해 두 순서가 구분되지 않는 경우가 있다(2026-12-17 Unity -Batch 에서 관찰).
            float sum = (float)(h + surface.HeightAt((int)Math.Floor(u), (int)Math.Floor(v)));
            h = sum - reference;
            return surface.WorldPosition(u, h, v);
        }

        private static bool SameBits(SurfaceVector3 a, SurfaceVector3 b)
        {
            return BitConverter.SingleToInt32Bits(a.X) == BitConverter.SingleToInt32Bits(b.X)
                && BitConverter.SingleToInt32Bits(a.Y) == BitConverter.SingleToInt32Bits(b.Y)
                && BitConverter.SingleToInt32Bits(a.Z) == BitConverter.SingleToInt32Bits(b.Z);
        }

        private static string Show(SurfaceVector3 p)
        {
            return $"({p.X:R},{p.Y:R},{p.Z:R})";
        }

        private static DetailSurface Create(int seed, Int3 normal, int refine)
        {
            return new DetailSurface(new TerrainField(seed, SlotScale.DefaultSlotCells), CubePlacement.CreateInitial(), normal, refine);
        }

        private static int[] References(DetailSurface surface)
        {
            // 게임은 면 너비를 쓴다(_gridReference = surface.Width). 다른 값도 같은 산식이어야 한다.
            return new[] { surface.Width, 0, surface.Width / 2, surface.Width + 38, 4150 };
        }

        private static IEnumerable<(string Name, float U, float V)> Points(DetailSurface surface)
        {
            float w = surface.Width;
            // 6면 중앙
            yield return ("center", w / 2f, w / 2f);
            yield return ("centerCell", (float)Math.Floor(w / 2f) + 0.5f, (float)Math.Floor(w / 2f) + 0.5f);
            // 12모서리: 면의 네 변을 따라(각 큐브 모서리는 두 면이 공유) 변 위 여러 점
            float[] along = { 0f, 0.5f, 1f, 7.25f, w / 2f, w - 7.25f, w - 1f, w - 0.5f, w };
            foreach (float a in along)
            {
                yield return ("edgeU0", 0f, a);
                yield return ("edgeUW", w, a);
                yield return ("edgeV0", a, 0f);
                yield return ("edgeVW", a, w);
            }

            // 8꼭짓점(면마다 4개, 큐브 꼭짓점은 세 면이 공유)
            yield return ("corner00", 0f, 0f);
            yield return ("corner0W", 0f, w);
            yield return ("cornerW0", w, 0f);
            yield return ("cornerWW", w, w);
            // 면 밖
            yield return ("outside-", -0.5f, -3f);
            yield return ("outside+", w + 0.5f, w + 3f);
            yield return ("outsideU", -2.25f, w / 3f);
            yield return ("outsideV", w / 3f, w + 2.25f);
            // 일반 내부(정수·소수)
            for (int i = 0; i < 9; i++)
            {
                yield return ($"inner{i}", 3.3f + (i * w / 9.7f), 1.7f + (i * w / 11.3f));
                yield return ($"innerInt{i}", (int)(i * w / 9f), (int)(w - 1 - (i * w / 10f)));
            }
        }

        [TestCase(12345, 1)]
        [TestCase(12345, SlotScale.DetailRefine)]
        [TestCase(777, SlotScale.DetailRefine)]
        public void GridPosition_AllFacesAndPoints_AreBitIdenticalToTheOldDisplayFormula(int seed, int refine)
        {
            int compared = 0;
            foreach (Int3 normal in Faces)
            {
                DetailSurface surface = Create(seed, normal, refine);
                foreach (int reference in References(surface))
                {
                    foreach ((string name, float u, float v) in Points(surface))
                    {
                        foreach (float h in Heights)
                        {
                            SurfaceVector3 expected = Baseline(surface, u, h, v, reference);
                            SurfaceVector3 actual = surface.GridPosition(u, h, v, reference);
                            Assert.That(SameBits(expected, actual), Is.True,
                                $"face={normal.X},{normal.Y},{normal.Z} refine={refine} ref={reference} {name} u={u:R} v={v:R} h={h:R}: 기대 {Show(expected)} 실제 {Show(actual)}");
                            compared++;
                        }
                    }
                }
            }

            Assert.That(compared, Is.GreaterThan(10000), "충분한 표본을 비교해야 한다");
        }

        [Test]
        public void GridPosition_FloatOrderCounterexample_MatchesOldOrder_AndTheWrongOrderWouldDiffer()
        {
            // A1 r2 §1.2: h=2326.3f, H=2338, R=2376 → 이전 순서 2288.300048828125, 바뀐 순서 2288.2998046875.
            float oldOrder = 2326.3f + (2338 - 2376);
            float wrongOrder = (2326.3f + 2338) - 2376;
            Assert.That(oldOrder, Is.EqualTo(2288.300048828125f));
            Assert.That(wrongOrder, Is.EqualTo(2288.2998046875f));
            Assert.That(BitConverter.SingleToInt32Bits(oldOrder), Is.Not.EqualTo(BitConverter.SingleToInt32Bits(wrongOrder)));

            // 같은 성질을 실제 지면 열에서: h < 4096 <= h + H 이면 (h+H) 에서 한 비트가 사라진다.
            int differing = 0;
            int compared = 0;
            foreach (Int3 normal in Faces)
            {
                DetailSurface surface = Create(12345, normal, SlotScale.DetailRefine);
                foreach (int reference in References(surface))
                {
                    foreach ((string name, float u, float v) in Points(surface))
                    {
                        foreach (float h in new[] { 4000.3f, 4090.3f, 2326.3f })
                        {
                            SurfaceVector3 expected = Baseline(surface, u, h, v, reference);
                            SurfaceVector3 wrong = WrongOrder(surface, u, h, v, reference);
                            if (!SameBits(expected, wrong))
                            {
                                differing++;
                            }

                            SurfaceVector3 actual = surface.GridPosition(u, h, v, reference);
                            Assert.That(SameBits(expected, actual), Is.True,
                                $"순서 반례 {name} u={u:R} v={v:R} h={h:R} ref={reference}: 기대 {Show(expected)} 실제 {Show(actual)}");
                            compared++;
                        }
                    }
                }
            }

            // 입력이 반례로서 의미가 있어야 한다: 연산 순서가 틀린 구현은 이 입력들에서 실제로 값이 달라진다.
            Assert.That(differing, Is.GreaterThan(0), "바뀐 연산 순서가 구분되는 입력이 하나도 없다(반례가 무효)");
            Assert.That(compared, Is.GreaterThan(1000));
        }

        [Test]
        public void GridPosition_ReferenceEqualToColumnHeight_EqualsPhysicalPosition()
        {
            // H == R 이면 보정이 0 이라 화면 좌표와 정규(물리) 좌표가 같아야 한다(보정은 정수 0 을 더할 뿐).
            DetailSurface surface = Create(12345, new Int3(0, 1, 0), SlotScale.DetailRefine);
            for (int u = 0; u < surface.Width; u += 37)
            {
                int v = (u * 13) % surface.Width;
                int h = surface.HeightAt(u, v);
                SurfaceVector3 grid = surface.GridPosition(u + 0.5f, 7.25f, v + 0.5f, h);
                SurfaceVector3 canonical = surface.WorldPosition(u + 0.5f, 7.25f, v + 0.5f);
                Assert.That(SameBits(grid, canonical), Is.True, $"u={u} v={v}");
            }
        }

        [Test]
        public void GridPosition_SunkEntranceColumns_StayDifferentFromCanonicalPosition()
        {
            // T1-c: 침하 열에서 화면 좌표(display)와 물리 좌표(canonical)는 지금도 다르고, T1 뒤에도 달라야 한다(의도된 차이).
            int checkedColumns = 0;
            foreach (int seed in new[] { 12345, 777, 2024 })
            {
                var field = new TerrainField(seed, SlotScale.DefaultSlotCells);
                var placement = CubePlacement.CreateInitial();
                foreach (Int3 normal in Faces)
                {
                    var surface = new DetailSurface(field, placement, normal, SlotScale.DetailRefine);
                    FaceFrame frame = FaceFrame.ForNormal(normal, field.WorldSize);
                    foreach (Int3 entrance in field.CaveEntrances)
                    {
                        Int3 face = frame.ToFaceCell(SlotCellMapper.SourceCellToWorldCell(placement, entrance, field.SlotSize));
                        int u = (face.X * SlotScale.DetailRefine) + (SlotScale.DetailRefine / 2);
                        int v = (face.Z * SlotScale.DetailRefine) + (SlotScale.DetailRefine / 2);
                        if (u < 0 || v < 0 || u >= surface.Width || v >= surface.Width || surface.SunkDepthAt(u, v) < 2)
                        {
                            continue;
                        }

                        float h = surface.HeightAt(u, v);
                        SurfaceVector3 expected = Baseline(surface, u + 0.5f, h, v + 0.5f, surface.Width);
                        SurfaceVector3 display = surface.GridPosition(u + 0.5f, h, v + 0.5f, surface.Width);
                        SurfaceVector3 canonical = surface.WorldPosition(u + 0.5f, h, v + 0.5f);
                        Assert.That(SameBits(display, expected), Is.True, $"seed={seed} ({u},{v}) display");
                        Assert.That(SameBits(display, canonical), Is.False,
                            $"seed={seed} ({u},{v}) sunk={surface.SunkDepthAt(u, v)}: 화면과 물리 좌표는 달라야 한다");
                        checkedColumns++;
                    }
                }
            }

            Assert.That(checkedColumns, Is.GreaterThan(0), "침하 열이 하나도 없으면 T1-c 를 검사한 것이 아니다");
        }
    }
}
