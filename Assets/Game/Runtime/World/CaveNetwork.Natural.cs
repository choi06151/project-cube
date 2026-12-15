using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 자연 동굴(개미굴과 별개): 면의 슬롯마다 하나 안팎. 지면에서 걸어 내려가는 경사 입구 → 개미굴 첫 착지와 같은 깊이의 얕은 동굴 층.
    /// 그 층에는 입구마다 공동(평평한 바닥의 타원 방)이 있고, 공동끼리와 개미굴 입구 경사를 굽은 평평한 통로가 잇는다.
    /// 막다른 가지(작은 공동)와 모퉁이 공동이 더해져 탐험하다 보면 굴을 자주 만난다.
    /// 연결: 입구 경사는 지면에 닿으므로 그 자체로 막힌 주머니가 아니고, 통로는 최소 신장 트리로 개미굴 입구 경사(뿌리)에 닿는 것만 판다.
    /// </summary>
    public sealed partial class CaveNetwork
    {
        // PROVISIONAL(확정 아님): 아래 수치는 모두 시험용 임시값이다.
        private const int NaturalMinCell = 60;
        private const int NaturalAttempts = 60;
        private const int NaturalSlotMargin = 4;
        private const int ChamberHeight = 7;
        private const int ChamberRadiusMin = 6;
        private const int ChamberRadiusSpan = 4;
        private const int SpurPercent = 60;
        private const int SpurMinLength = 12;
        private const int SpurLengthSpan = 24;
        private const int SpurRadius = 4;
        private const int SpurHeight = 6;
        private const int CornerChamberPercent = 60;
        private const int CornerChamberRadius = 5;
        private const int RouteVariants = 4;
        private const int MaxRampOverlapRun = 8;
        private const int SecondSpurPercent = 35;
        private const int JogMinLength = 80;
        private const int JogRunMin = 14;
        private const int JogRunSpan = 24;
        private const int JogOffsetMin = 5;
        private const int JogOffsetSpan = 9;
        private const int JogChamberPercent = 55;
        private const int LoopPercent = 30;
        private const int LoopMaxDistance = 260;

        private const int SaltNaturalU = 130;
        private const int SaltNaturalV = 131;
        private const int SaltNaturalDirection = 132;
        private const int SaltChamberU = 133;
        private const int SaltChamberV = 134;
        private const int SaltSpur = 135;
        private const int SaltSpurSide = 136;
        private const int SaltSpurLength = 137;
        private const int SaltRoute = 138;
        private const int SaltRouteSplit = 139;
        private const int SaltCorner = 140;
        private const int SaltJog = 141;
        private const int SaltLoop = 142;

        private readonly List<ColonyMouth> _colonyMouths = new List<ColonyMouth>();

        private void BuildNaturalCaves(int latMin, int firstLanding)
        {
            int center = HalfWidth + 1;
            int lo = latMin + center;
            int hi = _world - 1 - latMin - center;
            if (hi - lo + 1 < NaturalMinCell / 2)
            {
                return;
            }

            for (int face = 0; face < 6; face++)
            {
                var rampCells = new HashSet<long>();
                List<NaturalPlan> plans = PlanNaturalMouths(face, lo, hi, latMin, firstLanding, rampCells);
                ConnectAndCommit(face, plans, lo, hi, firstLanding, rampCells);
            }
        }

        // ---------------------------------------------------------------- 입구 경사 + 공동 계획

        private List<NaturalPlan> PlanNaturalMouths(int face, int lo, int hi, int latMin, int firstLanding, HashSet<long> rampCells)
        {
            var plans = new List<NaturalPlan>();
            int span = hi - lo + 1;
            int count = Math.Max(1, Math.Min(CubePlacement.AxisLength, span / NaturalMinCell));
            bool slotAligned = count == CubePlacement.AxisLength && _world == _slot * CubePlacement.AxisLength;
            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < count; j++)
                {
                    (int loU, int hiU) = CellBounds(i, count, lo, hi, slotAligned);
                    (int loV, int hiV) = CellBounds(j, count, lo, hi, slotAligned);
                    int key = (i * count) + j;
                    NaturalPlan plan = TryPlanNatural(face, key, loU, hiU, loV, hiV, slotAligned ? (loU, hiU, loV, hiV) : (lo, hi, lo, hi), latMin, firstLanding, rampCells);
                    if (plan != null)
                    {
                        plans.Add(plan);
                    }
                }
            }

            return plans;
        }

        // 격자 칸 하나의 범위. 슬롯과 같은 3×3 이면 슬롯 경계(여백 포함)와 맞춘다. 아니면 균등 분할.
        private (int Low, int High) CellBounds(int index, int count, int lo, int hi, bool slotAligned)
        {
            if (slotAligned)
            {
                return (Math.Max(lo, (index * _slot) + NaturalSlotMargin), Math.Min(hi, ((index + 1) * _slot) - 1 - NaturalSlotMargin));
            }

            int span = hi - lo + 1;
            return (lo + (span * index / count), lo + (span * (index + 1) / count) - 1);
        }

        private NaturalPlan TryPlanNatural(int face, int key, int loU, int hiU, int loV, int hiV, (int LoU, int HiU, int LoV, int HiV) room, int latMin, int firstLanding, HashSet<long> rampCells)
        {
            if (hiU < loU || hiV < loV)
            {
                return null;
            }

            for (int attempt = 0; attempt < NaturalAttempts; attempt++)
            {
                int u0 = loU + Rand(SaltNaturalU, face, key, attempt, hiU - loU + 1);
                int v0 = loV + Rand(SaltNaturalV, face, key, attempt, hiV - loV + 1);
                Int3 top = Map(face, u0, v0, 0);
                int surface = _reliefAt(top);
                if (surface < 2 || surface >= firstLanding - 4 || _waterAt(top) > 0)
                {
                    continue;
                }

                int dir = Rand(SaltNaturalDirection, face, key, attempt, 2) == 0 ? 1 : -1;
                int run = RunPerRise * (firstLanding - surface);
                int radiusU = ChamberRadiusMin + Rand(SaltChamberU, face, key, attempt, ChamberRadiusSpan);
                int radiusV = ChamberRadiusMin + Rand(SaltChamberV, face, key, attempt, ChamberRadiusSpan);
                int uEnd = u0 + (dir * run);
                int uc = uEnd + (dir * (radiusU - 1));
                int minU = Math.Min(u0, uc - radiusU);
                int maxU = Math.Max(u0, uc + radiusU);
                if (minU < room.LoU || maxU > room.HiU || v0 - radiusV < room.LoV || v0 + radiusV > room.HiV)
                {
                    continue;
                }

                if (!EntranceIsFlat(face, u0, v0, surface, dir, run, latMin)
                    || !EntranceIsFlat(face, u0, v0 - HalfWidth, surface, dir, run, latMin)
                    || !EntranceIsFlat(face, u0, v0 + HalfWidth, surface, dir, run, latMin)
                    || !RampHasGround(face, u0, v0, dir, surface, run))
                {
                    continue;
                }

                var cells = new List<Int3>();
                AddRamp(cells, u0, v0, surface, dir, run);
                AddMouthBowl(cells, face, u0, v0, surface, dir, latMin);
                if (!RampIsFree(face, cells, rampCells, firstLanding))
                {
                    continue;
                }

                var ramp = new List<Int3>(cells);

                if (!ChamberIsDeepEnough(face, uc, v0, radiusU, radiusV, ChamberHeight, firstLanding)
                    || !FloorIsSolid(face, u0, v0, dir, surface, run, uc, radiusU, radiusV, firstLanding))
                {
                    continue;
                }

                AddChamber(cells, uc, v0, firstLanding, radiusU, radiusV, ChamberHeight);
                TryAddSpur(cells, face, key, attempt, uc, v0, radiusV, room, firstLanding);
                foreach (Int3 cell in ramp)
                {
                    if (cell.Z >= 0)
                    {
                        // 경사 칸과 그 바로 아래(나중에 보호될 바닥층)를 함께 기록한다.
                        Int3 world = Map(face, cell.X, cell.Y, cell.Z);
                        rampCells.Add(IndexOf(world.X, world.Y, world.Z));
                        Int3 below = Map(face, cell.X, cell.Y, cell.Z + 1);
                        if (InWorld(below))
                        {
                            rampCells.Add(IndexOf(below.X, below.Y, below.Z));
                        }
                    }
                }

                return new NaturalPlan(face, u0, v0, uc, Map(face, u0, v0, surface - 1), Map(face, uc, v0, firstLanding - 3), cells);
            }

            return null;
        }

        // 경사 바닥 바로 아래 칸이 모두 땅이어야(공중에 뜬 경사가 아니어야) 걸어 내려갈 수 있다.
        // 칸의 지면 깊이는 큐브 중심에서 비춘 겉 점으로 읽으므로(<see cref="TerrainField.ReliefAt"/>), 겉(깊이 0) 값이 아니라 바닥 칸 자체의 값을 본다.
        private bool RampHasGround(int face, int u0, int v0, int dir, int surface, int run)
        {
            for (int s = 0; s <= run; s++)
            {
                int floor = surface + (s / RunPerRise);
                for (int side = -HalfWidth; side <= HalfWidth; side++)
                {
                    if (_reliefAt(Map(face, u0 + (dir * s), v0 + side, floor + 1)) > floor + 1)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // 경사가 다른 굴·보호된 바닥·이번 면에서 계획한 경사와 겹치지 않고, 다른 면 지각을 뚫지 않는가.
        private bool RampIsFree(int face, List<Int3> cells, HashSet<long> rampCells, int firstLanding)
        {
            foreach (Int3 cell in cells)
            {
                if (cell.Z < 0)
                {
                    continue;
                }

                Int3 world = Map(face, cell.X, cell.Y, cell.Z);
                if (GetBit(_open, world) || GetBit(_protect, world) || rampCells.Contains(IndexOf(world.X, world.Y, world.Z)))
                {
                    return false;
                }

                if (cell.Z >= firstLanding - TunnelHeight && _depthOf(world) < _topDepth)
                {
                    return false;
                }
            }

            return true;
        }

        // 경사 바닥과 공동 바닥 바로 아래 칸이 다른 굴이면 구멍이 뚫린 바닥이 된다(걸어 다닐 수 없다).
        private bool FloorIsSolid(int face, int u0, int v0, int dir, int surface, int run, int cu, int radiusU, int radiusV, int floor)
        {
            for (int s = 0; s <= run; s++)
            {
                for (int side = -HalfWidth; side <= HalfWidth; side++)
                {
                    Int3 below = Map(face, u0 + (dir * s), v0 + side, surface + (s / RunPerRise) + 1);
                    if (GetBit(_open, below))
                    {
                        return false;
                    }
                }
            }

            return ChamberFloorIsSolid(face, cu, v0, radiusU, radiusV, floor);
        }

        private bool ChamberFloorIsSolid(int face, int cu, int cv, int radiusU, int radiusV, int floor)
        {
            for (int du = -radiusU; du <= radiusU; du++)
            {
                for (int dv = -radiusV; dv <= radiusV; dv++)
                {
                    bool inside = ((double)du * du / ((double)radiusU * radiusU)) + ((double)dv * dv / ((double)radiusV * radiusV)) <= 1.0;
                    if (inside && GetBit(_open, Map(face, cu + du, cv + dv, floor + 1)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // 공동 가장자리(네 끝 + 대각)와 지붕이 다른 면 지각 안으로 들어가지 않는가.
        private bool ChamberIsDeepEnough(int face, int cu, int cv, int radiusU, int radiusV, int height, int floor)
        {
            int top = floor - height + 1;
            int[][] probes =
            {
                new[] { cu - radiusU, cv }, new[] { cu + radiusU, cv }, new[] { cu, cv - radiusV }, new[] { cu, cv + radiusV },
            };
            foreach (int[] probe in probes)
            {
                if (_depthOf(Map(face, probe[0], probe[1], top)) < _topDepth)
                {
                    return false;
                }
            }

            return true;
        }

        private static void AddChamber(List<Int3> cells, int centerU, int centerV, int floor, int radiusU, int radiusV, int height)
        {
            for (int du = -radiusU; du <= radiusU; du++)
            {
                for (int dv = -radiusV; dv <= radiusV; dv++)
                {
                    if (((double)du * du / ((double)radiusU * radiusU)) + ((double)dv * dv / ((double)radiusV * radiusV)) > 1.0)
                    {
                        continue;
                    }

                    for (int d = floor - height + 1; d <= floor; d++)
                    {
                        cells.Add(new Int3(centerU + du, centerV + dv, d));
                    }
                }
            }
        }

        // 공동 옆(v 방향 양쪽)으로 평평한 막다른 가지를 내고 끝에 작은 공동을 단다. 범위를 벗어나면 그 가지만 생략한다.
        private void TryAddSpur(List<Int3> cells, int face, int key, int attempt, int cu, int cv, int radiusV, (int LoU, int HiU, int LoV, int HiV) room, int floor)
        {
            if (Rand(SaltSpur, face, key, attempt, 100) >= SpurPercent)
            {
                return;
            }

            int side = Rand(SaltSpurSide, face, key, attempt, 2) == 0 ? 1 : -1;
            AddSpur(cells, face, key, attempt, 0, cu, cv, radiusV, side, room, floor);
            if (Rand(SaltSpur + 50, face, key, attempt, 100) < SecondSpurPercent)
            {
                AddSpur(cells, face, key, attempt, 1, cu, cv, radiusV, -side, room, floor);
            }
        }

        private void AddSpur(List<Int3> cells, int face, int key, int attempt, int index, int cu, int cv, int radiusV, int side, (int LoU, int HiU, int LoV, int HiV) room, int floor)
        {
            int length = SpurMinLength + Rand(SaltSpurLength, face, key, (attempt * 2) + index, SpurLengthSpan + 1);
            int endV = cv + (side * (radiusV + length));
            if (endV - SpurRadius < room.LoV || endV + SpurRadius > room.HiV || cu - SpurRadius < room.LoU || cu + SpurRadius > room.HiU)
            {
                return;
            }

            if (!ChamberIsDeepEnough(face, cu, endV, SpurRadius, SpurRadius, SpurHeight, floor) || !ChamberFloorIsSolid(face, cu, endV, SpurRadius, SpurRadius, floor))
            {
                return;
            }

            AddFlat(cells, false, cu, cv, endV, floor);
            AddChamber(cells, cu, endV, floor, SpurRadius, SpurRadius, SpurHeight);
        }

        // ---------------------------------------------------------------- 연결(최소 신장 트리) + 반영

        private void ConnectAndCommit(int face, List<NaturalPlan> plans, int lo, int hi, int firstLanding, HashSet<long> rampCells)
        {
            if (plans.Count == 0)
            {
                return;
            }

            // 노드: 자연 동굴 공동(0..plans-1) 뒤에 개미굴 입구 경사 끝(뿌리).
            var nodeU = new List<int>();
            var nodeV = new List<int>();
            foreach (NaturalPlan plan in plans)
            {
                nodeU.Add(plan.ChamberU);
                nodeV.Add(plan.V);
            }

            int firstRoot = nodeU.Count;
            foreach (ColonyMouth mouth in _colonyMouths)
            {
                int uEnd = mouth.U + (mouth.Dir * mouth.Run);
                if (mouth.Face == face && GetBit(_open, Map(face, uEnd, mouth.V, firstLanding - 2)))
                {
                    nodeU.Add(uEnd);
                    nodeV.Add(mouth.V);
                }
            }

            int nodeCount = nodeU.Count;
            var parent = new int[nodeCount];
            for (int i = 0; i < nodeCount; i++)
            {
                parent[i] = i;
            }

            // 개미굴 쪽 노드는 이미 하나의 망이다. 없으면 첫 자연 동굴이 뿌리다.
            int root = firstRoot < nodeCount ? firstRoot : 0;
            for (int i = firstRoot + 1; i < nodeCount; i++)
            {
                parent[Find(parent, i)] = Find(parent, firstRoot);
            }

            var candidates = new List<(int Weight, int A, int B)>();
            for (int a = 0; a < nodeCount; a++)
            {
                for (int b = a + 1; b < nodeCount; b++)
                {
                    if (a >= firstRoot && b >= firstRoot)
                    {
                        continue;
                    }

                    candidates.Add((Math.Abs(nodeU[a] - nodeU[b]) + Math.Abs(nodeV[a] - nodeV[b]), a, b));
                }
            }

            candidates.Sort((x, y) =>
            {
                int byWeight = x.Weight.CompareTo(y.Weight);
                if (byWeight != 0)
                {
                    return byWeight;
                }

                int byA = x.A.CompareTo(y.A);
                return byA != 0 ? byA : x.B.CompareTo(y.B);
            });

            var routes = new List<(int A, int B, List<Int3> Cells)>();
            foreach ((int Weight, int A, int B) edge in candidates)
            {
                int rootA = Find(parent, edge.A);
                int rootB = Find(parent, edge.B);
                if (rootA == rootB)
                {
                    continue;
                }

                List<Int3> route = PlanRoute(face, edge.A, edge.B, nodeU[edge.A], nodeV[edge.A], nodeU[edge.B], nodeV[edge.B], lo, hi, firstLanding, rampCells);
                if (route == null)
                {
                    continue;
                }

                parent[rootA] = rootB;
                routes.Add((edge.A, edge.B, route));
            }

            foreach ((int Weight, int A, int B) edge in candidates)
            {
                if (edge.Weight > LoopMaxDistance || Find(parent, edge.A) != Find(parent, edge.B) || IsRouted(routes, edge.A, edge.B))
                {
                    continue;
                }

                if (Rand(SaltLoop, face, edge.A, edge.B, 100) >= LoopPercent)
                {
                    continue;
                }

                List<Int3> loop = PlanRoute(face, edge.A, edge.B, nodeU[edge.A], nodeV[edge.A], nodeU[edge.B], nodeV[edge.B], lo, hi, firstLanding, rampCells);
                if (loop != null)
                {
                    routes.Add((edge.A, edge.B, loop));
                }
            }

            int rootSet = Find(parent, root);
            var opened = new List<Int3>();
            var entrances = new List<Int3>();
            for (int i = 0; i < plans.Count; i++)
            {
                if (Find(parent, i) != rootSet)
                {
                    continue; // 개미굴 망에 닿지 못한 자연 동굴은 만들지 않는다
                }

                CommitCells(face, plans[i].Cells, opened);
                entrances.Add(plans[i].Entrance);
                _naturals.Add(new NaturalCave(face, plans[i].Entrance, plans[i].Bottom));
            }

            foreach ((int A, int B, List<Int3> Cells) route in routes)
            {
                if (Find(parent, route.A) == rootSet)
                {
                    CommitCells(face, route.Cells, opened);
                }
            }

            FillDetachedPockets(opened, entrances);
        }

        private static bool IsRouted(List<(int A, int B, List<Int3> Cells)> routes, int a, int b)
        {
            foreach ((int A, int B, List<Int3> Cells) route in routes)
            {
                if ((route.A == a && route.B == b) || (route.A == b && route.B == a))
                {
                    return true;
                }
            }

            return false;
        }

        // 두 노드 사이의 굽은 평평한 통로(ㄱ자·Z자 네 가지 중 처음으로 범위 안에 드는 것)와 모퉁이 공동.
        private List<Int3> PlanRoute(int face, int a, int b, int ua, int va, int ub, int vb, int lo, int hi, int firstLanding, HashSet<long> rampCells)
        {
            int start = Rand(SaltRoute, face, a, b, RouteVariants);
            for (int k = 0; k < RouteVariants; k++)
            {
                int variant = (start + k) % RouteVariants;
                int splitPercent = 25 + Rand(SaltRouteSplit, face, a, b, 51);
                var cells = new List<Int3>();
                var corners = new List<(int U, int V)>();
                var points = new List<(bool AlongU, int Fixed, int From, int To)>();
                int um = ua + ((ub - ua) * splitPercent / 100);
                int vm = va + ((vb - va) * splitPercent / 100);
                switch (variant)
                {
                    case 0:
                        points.Add((true, va, ua, ub));
                        points.Add((false, ub, va, vb));
                        corners.Add((ub, va));
                        break;
                    case 1:
                        points.Add((false, ua, va, vb));
                        points.Add((true, vb, ua, ub));
                        corners.Add((ua, vb));
                        break;
                    case 2:
                        points.Add((true, va, ua, um));
                        points.Add((false, um, va, vb));
                        points.Add((true, vb, um, ub));
                        corners.Add((um, va));
                        corners.Add((um, vb));
                        break;
                    default:
                        points.Add((false, ua, va, vm));
                        points.Add((true, vm, ua, ub));
                        points.Add((false, ub, vm, vb));
                        corners.Add((ua, vm));
                        corners.Add((ub, vm));
                        break;
                }

                points = WithJogs(points, face, a, b, corners);
                if (!SegmentsAreInside(face, points, lo, hi, firstLanding, rampCells))
                {
                    continue;
                }

                foreach ((bool AlongU, int Fixed, int From, int To) segment in points)
                {
                    AddFlat(cells, segment.AlongU, segment.Fixed, segment.From, segment.To, firstLanding);
                }

                int index = 0;
                foreach ((int U, int V) corner in corners)
                {
                    int reach = CornerChamberRadius + HalfWidth;
                    bool inside = corner.U - reach >= lo && corner.U + reach <= hi && corner.V - reach >= lo && corner.V + reach <= hi;
                    if (inside
                        && Rand(SaltCorner, face, a, (b * 8) + index, 100) < CornerChamberPercent
                        && ChamberIsDeepEnough(face, corner.U, corner.V, CornerChamberRadius, CornerChamberRadius, ChamberHeight, firstLanding))
                    {
                        AddChamber(cells, corner.U, corner.V, firstLanding, CornerChamberRadius, CornerChamberRadius, ChamberHeight);
                    }

                    index++;
                }

                return cells;
            }

            return null;
        }

        // 긴 곧은 구간 가운데에 옆으로 비껴 가는 S 자 굽이를 넣고, 굽이 가운데에 공동 후보(corners)를 더한다.
        private List<(bool AlongU, int Fixed, int From, int To)> WithJogs(List<(bool AlongU, int Fixed, int From, int To)> segments, int face, int a, int b, List<(int U, int V)> corners)
        {
            var result = new List<(bool AlongU, int Fixed, int From, int To)>();
            int index = 0;
            foreach ((bool AlongU, int Fixed, int From, int To) segment in segments)
            {
                int length = Math.Abs(segment.To - segment.From);
                int sign = segment.To >= segment.From ? 1 : -1;
                int key = (a * 64) + index;
                index++;
                if (length < JogMinLength)
                {
                    result.Add(segment);
                    continue;
                }

                int before = length * (25 + Rand(SaltJog, face, key, b, 21)) / 100;
                int run = JogRunMin + Rand(SaltJog + 10, face, key, b, JogRunSpan + 1);
                run = Math.Min(run, length - before - 10);
                if (run < 8)
                {
                    result.Add(segment);
                    continue;
                }

                int offset = (Rand(SaltJog + 20, face, key, b, 2) == 0 ? 1 : -1) * (JogOffsetMin + Rand(SaltJog + 30, face, key, b, JogOffsetSpan));
                int start = segment.From + (sign * before);
                int end = start + (sign * run);
                result.Add((segment.AlongU, segment.Fixed, segment.From, start));
                result.Add((!segment.AlongU, start, segment.Fixed, segment.Fixed + offset));
                result.Add((segment.AlongU, segment.Fixed + offset, start, end));
                result.Add((!segment.AlongU, end, segment.Fixed + offset, segment.Fixed));
                result.Add((segment.AlongU, segment.Fixed, end, segment.To));
                int mid = (start + end) / 2;
                if (Rand(SaltJog + 40, face, key, b, 100) < JogChamberPercent)
                {
                    corners.Add(segment.AlongU ? (mid, segment.Fixed + offset) : (segment.Fixed + offset, mid));
                }
            }

            return result;
        }

        // 통로 중심선이 범위 안이고 양 옆 가장자리의 가장 얕은 칸이 다른 면 지각 안으로 들어가지 않는가.
        private bool SegmentsAreInside(int face, List<(bool AlongU, int Fixed, int From, int To)> segments, int lo, int hi, int floor, HashSet<long> rampCells)
        {
            int top = floor - TunnelHeight + 1;
            foreach ((bool AlongU, int Fixed, int From, int To) segment in segments)
            {
                int low = Math.Min(segment.From, segment.To);
                int high = Math.Max(segment.From, segment.To);
                if (segment.Fixed < lo || segment.Fixed > hi || low < lo || high > hi)
                {
                    return false;
                }

                int overlapRun = 0;
                for (int t = low; t <= high; t++)
                {
                    for (int side = -HalfWidth; side <= HalfWidth; side += 2 * HalfWidth)
                    {
                        Int3 world = segment.AlongU ? Map(face, t, segment.Fixed + side, top) : Map(face, segment.Fixed + side, t, top);
                        if (_depthOf(world) < _topDepth)
                        {
                            return false;
                        }
                    }

                    // 경사를 따라 나란히 겹치면 경사 바닥(얇은 보호층)이 통로 단면을 가로로 갈라 망이 끊긴다. 가로질러 지나가는 것만 허용한다.
                    overlapRun = TouchesRamp(face, segment.AlongU, segment.Fixed, t, floor, rampCells) ? overlapRun + 1 : 0;
                    if (overlapRun >= MaxRampOverlapRun)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // 통로 중심선의 한 칸(깊이 floor 까지 TunnelHeight 칸)이 개미굴 경사의 바닥층(보호만 되고 비어 있지 않은 칸)이나 이번에 계획한 자연 동굴 경사 칸에 닿는가.
        private bool TouchesRamp(int face, bool alongU, int fixedCoord, int t, int floor, HashSet<long> rampCells)
        {
            for (int d = floor - TunnelHeight + 1; d <= floor; d++)
            {
                Int3 world = alongU ? Map(face, t, fixedCoord, d) : Map(face, fixedCoord, t, d);
                if ((GetBit(_protect, world) && !GetBit(_open, world)) || rampCells.Contains(IndexOf(world.X, world.Y, world.Z)))
                {
                    return true;
                }
            }

            return false;
        }

        // 칸 목록(지역 좌표)을 굴로 판다. 개미굴 바닥(보호 칸)은 건드리지 않고, 판 칸의 바로 아래는 보호한다.
        // 새로 판 칸은 opened 에 모은다(보호 칸을 건너뛰어 생길 수 있는 떨어진 칸을 나중에 걸러낸다).
        private void CommitCells(int face, List<Int3> cells, List<Int3> opened)
        {
            // 먼저 모두 판 다음에 보호한다(같은 열의 위 칸이 아래 칸을 보호해 구멍이 나지 않게).
            foreach (Int3 cell in cells)
            {
                if (cell.Z < 0)
                {
                    continue;
                }

                Int3 world = Map(face, cell.X, cell.Y, cell.Z);
                if (!GetBit(_protect, world) && !GetBit(_open, world))
                {
                    SetBit(_open, world.X, world.Y, world.Z);
                    opened.Add(world);
                }
            }

            foreach (Int3 cell in cells)
            {
                if (cell.Z < 0)
                {
                    continue;
                }

                Int3 below = Map(face, cell.X, cell.Y, cell.Z + 1);
                if (InWorld(below))
                {
                    SetBit(_protect, below.X, below.Y, below.Z);
                }
            }
        }

        // 새로 판 칸 중, 입구(지면)에도 원래 있던 굴에도 이어지지 않는 덩어리를 도로 메운다. 막힌 주머니는 0개여야 한다.
        private SparseBitGrid _scratchFresh;
        private SparseBitGrid _scratchSeen;

        private void FillDetachedPockets(List<Int3> opened, List<Int3> entrances)
        {
            // 칸 수가 면당 수십만이라 해시 집합 대신 재사용하는 비트 격자를 쓴다.
            _scratchFresh ??= new SparseBitGrid(_world);
            _scratchSeen ??= new SparseBitGrid(_world);
            SparseBitGrid fresh = _scratchFresh;
            SparseBitGrid seen = _scratchSeen;
            fresh.Reset();
            seen.Reset();
            foreach (Int3 cell in opened)
            {
                fresh.Set(cell.X, cell.Y, cell.Z);
            }

            var mouths = new HashSet<long>();
            foreach (Int3 entrance in entrances)
            {
                mouths.Add(IndexOf(entrance.X, entrance.Y, entrance.Z));
            }

            var stack = new Stack<Int3>();
            var piece = new List<Int3>();
            foreach (Int3 start in opened)
            {
                if (seen.Get(start.X, start.Y, start.Z))
                {
                    continue;
                }

                seen.Set(start.X, start.Y, start.Z);

                piece.Clear();
                stack.Push(start);
                bool attached = false;
                while (stack.Count > 0)
                {
                    Int3 cell = stack.Pop();
                    piece.Add(cell);
                    attached |= mouths.Contains(IndexOf(cell.X, cell.Y, cell.Z));
                    for (int i = 0; i < NeighborSteps.Length; i++)
                    {
                        var next = new Int3(cell.X + NeighborSteps[i].X, cell.Y + NeighborSteps[i].Y, cell.Z + NeighborSteps[i].Z);
                        if (!InWorld(next) || !GetBit(_open, next))
                        {
                            continue;
                        }

                        if (!fresh.Get(next.X, next.Y, next.Z))
                        {
                            attached = true;
                        }
                        else if (!seen.Get(next.X, next.Y, next.Z))
                        {
                            seen.Set(next.X, next.Y, next.Z);
                            stack.Push(next);
                        }
                    }
                }

                if (!attached)
                {
                    foreach (Int3 cell in piece)
                    {
                        _open.Clear(cell.X, cell.Y, cell.Z);
                    }
                }
            }
        }

        private readonly struct ColonyMouth
        {
            public ColonyMouth(int face, int u, int v, int dir, int run)
            {
                Face = face;
                U = u;
                V = v;
                Dir = dir;
                Run = run;
            }

            public int Face { get; }

            public int U { get; }

            public int V { get; }

            public int Dir { get; }

            public int Run { get; }
        }

        private sealed class NaturalPlan
        {
            public NaturalPlan(int face, int u, int v, int chamberU, Int3 entrance, Int3 bottom, List<Int3> cells)
            {
                Face = face;
                U = u;
                V = v;
                ChamberU = chamberU;
                Entrance = entrance;
                Bottom = bottom;
                Cells = cells;
            }

            public int Face { get; }

            public int U { get; }

            public int V { get; }

            public int ChamberU { get; }

            public Int3 Entrance { get; }

            public Int3 Bottom { get; }

            public List<Int3> Cells { get; }
        }
    }
}
