using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 큐브 안쪽의 지하 동굴 망. 시드로 만든 "방(공동)과 통로의 그래프"를 한 번 파 두고, 칸마다 열려 있는지 답한다.
    /// 통로는 항상 하나로 이어진다(무작위 신장 트리 + 일부 고리). 디깅이 없으므로 한 번 뚫린 굴은 계속 뚫려 있고 막힌 주머니가 없다.
    /// 겉에서는 완만한 경사 입구로 들어가며, 깊은 곳 몇 군데는 던전으로 쓸 네모난 방이다.
    /// 어느 면에서 내려가도 오르내릴 수 있게 통로는 "한 축으로만 가파른 선"을 쓰지 않고 칸 대각선 방향으로 잇는다.
    /// </summary>
    public sealed class CaveNetwork
    {
        // PROVISIONAL(확정 아님): 아래 수치는 모두 시험용 임시값이다(노드 간격은 슬롯 변의 1/4, 나머지는 노드 간격 S 의 백분율).
        private const int NoiseMax = 65535;
        private const int MinSpacing = 6;
        private const int SpacingDivisor = 4;
        private const int JitterLowPercent = 35;
        private const int JitterSpanPercent = 30;
        private const double TubeMinRadius = 2.4;
        private const double TubeSpacingFactor = 0.11;
        private const double ChamberLowPercent = 14;
        private const double ChamberSpanPercent = 12;
        private const double ChamberOverTube = 1.2;
        private const int RoomHalfLowPercent = 18;
        private const int RoomHalfSpanPercent = 10;
        private const int RoomMinHalf = 3;
        private const int RoomPercent = 5;
        private const int ExtraEdgePercent = 8;
        private const int EntrancePercent = 4;
        private const int BodyDiagonalPenalty = 300;
        private const int BendPercent = 12;

        // 입구 경사: 가로 2칸마다 1칸 오른다(걷기 규칙의 오르막 한계 1칸보다 훨씬 완만하다).
        private const int RampRunPerRise = 2;

        private const int SaltNodePosition = 101;
        private const int SaltNodeShape = 104;
        private const int SaltNodeSize = 105;
        private const int SaltEdge = 108;
        private const int SaltExtra = 109;
        private const int SaltBend = 110;
        private const int SaltTubeRadius = 114;
        private const int SaltEntrance = 117;
        private const int SaltRampDirection = 118;
        private const int SaltFaceTie = 119;

        // 이웃 노드로 가는 방향(절반만: 반대 방향은 같은 선). 면 대각선 6개와 몸 대각선 4개.
        private static readonly Int3[] Offsets =
        {
            new Int3(1, 1, 0), new Int3(1, -1, 0), new Int3(1, 0, 1), new Int3(1, 0, -1), new Int3(0, 1, 1), new Int3(0, 1, -1),
            new Int3(1, 1, 1), new Int3(1, 1, -1), new Int3(1, -1, 1), new Int3(1, -1, -1),
        };

        private readonly int _seed;
        private readonly int _world;
        private readonly int _spacing;
        private readonly int _topDepth;
        private readonly Func<Int3, int> _reliefAt;
        private readonly Func<Int3, int> _depthOf;
        private readonly double _tubeRadius;
        private readonly ulong[] _open;
        private readonly ulong[] _room;
        private readonly List<CaveRoom> _rooms = new List<CaveRoom>();
        private readonly List<Int3> _entrances = new List<Int3>();

        private int _nodesPerAxis;
        private Node[] _nodes = Array.Empty<Node>();

        /// <param name="seed">월드 시드.</param>
        /// <param name="worldSize">월드 한 변의 칸 수.</param>
        /// <param name="slotSize">슬롯 한 변의 칸 수(노드 간격의 기준).</param>
        /// <param name="topDepth">굴 가운데 줄이 올라올 수 있는 가장 얕은 깊이(지면 최대 깊이 + 지붕).</param>
        /// <param name="reliefAt">칸 주변의 지면 깊이(<see cref="TerrainField.ReliefAt"/>). 입구가 지면을 뚫는지 볼 때 쓴다.</param>
        /// <param name="depthOf">바깥 표면까지의 깊이(<see cref="TerrainField.DepthOf"/>, 모서리는 둥글다). 노드는 안쪽 상자에만 두므로 모서리 둥글기에 걸리지 않는다.</param>
        public CaveNetwork(int seed, int worldSize, int slotSize, int topDepth, Func<Int3, int> reliefAt, Func<Int3, int> depthOf)
        {
            _seed = seed;
            _world = worldSize;
            _spacing = Math.Max(MinSpacing, slotSize / SpacingDivisor);
            _topDepth = topDepth;
            _reliefAt = reliefAt ?? throw new ArgumentNullException(nameof(reliefAt));
            _depthOf = depthOf ?? throw new ArgumentNullException(nameof(depthOf));
            _tubeRadius = Math.Max(TubeMinRadius, _spacing * TubeSpacingFactor);
            long cells = (long)worldSize * worldSize * worldSize;
            _open = new ulong[(cells + 63) / 64];
            _room = new ulong[(cells + 63) / 64];
            Build();
        }

        /// <summary>던전으로 쓸 방 목록.</summary>
        public IReadOnlyList<CaveRoom> Rooms => _rooms;

        /// <summary>겉에서 굴로 들어가는 입구의 끝 칸(하늘이 열린 쪽 끝). 면마다 하나 이상 있다.</summary>
        public IReadOnlyList<Int3> Entrances => _entrances;

        /// <summary>그 칸이 굴(통로·공동·방)로 파여 있는가.</summary>
        public bool IsOpen(Int3 cell)
        {
            return InWorld(cell) && GetBit(_open, cell);
        }

        /// <summary>그 칸의 굴 종류.</summary>
        public CaveKind KindAt(Int3 cell)
        {
            if (!InWorld(cell) || !GetBit(_open, cell))
            {
                return CaveKind.None;
            }

            return GetBit(_room, cell) ? CaveKind.Room : CaveKind.Passage;
        }

        private bool InWorld(Int3 cell)
        {
            return (uint)cell.X < _world && (uint)cell.Y < _world && (uint)cell.Z < _world;
        }

        private long IndexOf(int x, int y, int z)
        {
            return x + ((long)_world * (y + ((long)_world * z)));
        }

        private bool GetBit(ulong[] bits, Int3 cell)
        {
            long index = IndexOf(cell.X, cell.Y, cell.Z);
            return (bits[index >> 6] & (1UL << (int)(index & 63))) != 0;
        }

        private void SetBit(ulong[] bits, int x, int y, int z)
        {
            long index = IndexOf(x, y, z);
            bits[index >> 6] |= 1UL << (int)(index & 63);
        }

        // 0 ~ NoiseMax. 시드·소금·좌표만 입력이라 결정적이다.
        private int Value(int salt, int a, int b, int c)
        {
            unchecked
            {
                uint hash = (uint)_seed ^ ((uint)salt * 0x27D4EB2Fu);
                hash ^= (uint)a * 0x9E3779B1u;
                hash = ((hash << 13) | (hash >> 19)) * 0x85EBCA6Bu;
                hash ^= (uint)b * 0xC2B2AE35u;
                hash = ((hash << 15) | (hash >> 17)) * 0x165667B1u;
                hash ^= (uint)c * 0xD3A2646Cu;
                hash ^= hash >> 16;
                hash *= 0x85EBCA6Bu;
                hash ^= hash >> 13;
                return (int)(hash & NoiseMax);
            }
        }

        private double Unit(int salt, int a, int b, int c)
        {
            return Value(salt, a, b, c) / (double)NoiseMax;
        }

        private void Build()
        {
            // 노드가 들어갈 안쪽 상자: 둘레 반경이 겉 기복 밑으로만 오도록 여유를 둔다.
            int reach = (int)Math.Ceiling(Math.Max(0.30 * _spacing, (_tubeRadius * 1.3) + 2.5)) + 1;
            int margin = _topDepth + reach + 1;
            int inner = _world - (2 * margin);
            _nodesPerAxis = inner / _spacing;
            if (_nodesPerAxis < 1)
            {
                return;
            }

            int start = margin + ((inner - (_nodesPerAxis * _spacing)) / 2);
            MakeNodes(start, reach);
            List<(int A, int B)> edges = ChooseEdges();
            int centerLow = _topDepth + (int)Math.Ceiling(_tubeRadius * 1.25) + 1;
            foreach ((int A, int B) edge in edges)
            {
                CarveTube(edge.A, edge.B, centerLow);
            }

            foreach (Node node in _nodes)
            {
                if (node.IsRoom)
                {
                    CarveRoom(node);
                }
                else
                {
                    CarveSphere(node.X, node.Y, node.Z, node.Radius, false);
                }
            }

            MakeEntrances();
        }

        private void MakeNodes(int start, int reach)
        {
            int n = _nodesPerAxis;
            _nodes = new Node[n * n * n];
            int bestRoom = -1;
            int bestRoomValue = int.MaxValue;
            for (int k = 0; k < n; k++)
            {
                for (int j = 0; j < n; j++)
                {
                    for (int i = 0; i < n; i++)
                    {
                        int index = i + (n * (j + (n * k)));
                        int[] cell = { i, j, k };
                        int[] position = new int[3];
                        for (int axis = 0; axis < 3; axis++)
                        {
                            double jitter = (JitterLowPercent + (JitterSpanPercent * Unit(SaltNodePosition + axis, i, j, k))) / 100.0;
                            position[axis] = start + (cell[axis] * _spacing) + (int)(_spacing * jitter);
                        }

                        double radius = Math.Max(_tubeRadius + ChamberOverTube, _spacing * (ChamberLowPercent + (ChamberSpanPercent * Unit(SaltNodeSize, i, j, k))) / 100.0);
                        radius = Math.Min(radius, reach - 1);
                        bool outer = i == 0 || j == 0 || k == 0 || i == n - 1 || j == n - 1 || k == n - 1;
                        int shape = Value(SaltNodeShape, i, j, k);
                        bool isRoom = !outer && shape * 100L < (long)RoomPercent * NoiseMax;
                        if (!outer && shape < bestRoomValue)
                        {
                            bestRoomValue = shape;
                            bestRoom = index;
                        }

                        var half = new int[3];
                        for (int axis = 0; axis < 3; axis++)
                        {
                            double size = (RoomHalfLowPercent + (RoomHalfSpanPercent * Unit(SaltNodeSize + 10 + axis, i, j, k))) / 100.0;
                            half[axis] = Math.Min(reach - 1, Math.Max(RoomMinHalf, (int)(_spacing * size)));
                        }

                        _nodes[index] = new Node(position[0], position[1], position[2], radius, half[0], half[1], half[2], isRoom, i, j, k);
                    }
                }
            }

            // 깊은 곳에는 방이 적어도 하나는 있게 한다.
            if (bestRoom >= 0 && !HasRoom())
            {
                Node chosen = _nodes[bestRoom];
                _nodes[bestRoom] = new Node(chosen.X, chosen.Y, chosen.Z, chosen.Radius, chosen.HalfX, chosen.HalfY, chosen.HalfZ, true, chosen.I, chosen.J, chosen.K);
            }
        }

        private bool HasRoom()
        {
            foreach (Node node in _nodes)
            {
                if (node.IsRoom)
                {
                    return true;
                }
            }

            return false;
        }

        // 무작위 신장 트리(모든 노드가 이어진다) + 일부 추가 통로(고리).
        private List<(int A, int B)> ChooseEdges()
        {
            int n = _nodesPerAxis;
            var candidates = new List<(long Weight, int A, int B)>();
            for (int k = 0; k < n; k++)
            {
                for (int j = 0; j < n; j++)
                {
                    for (int i = 0; i < n; i++)
                    {
                        int a = i + (n * (j + (n * k)));
                        for (int o = 0; o < Offsets.Length; o++)
                        {
                            int bi = i + Offsets[o].X;
                            int bj = j + Offsets[o].Y;
                            int bk = k + Offsets[o].Z;
                            if ((uint)bi >= n || (uint)bj >= n || (uint)bk >= n)
                            {
                                continue;
                            }

                            int b = bi + (n * (bj + (n * bk)));
                            long weight = Value(SaltEdge, a, o, 0) % 1000 + (o >= 6 ? BodyDiagonalPenalty : 0);
                            candidates.Add((weight, a, b));
                        }
                    }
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

            var parent = new int[_nodes.Length];
            for (int i = 0; i < parent.Length; i++)
            {
                parent[i] = i;
            }

            var chosen = new List<(int A, int B)>();
            var skipped = new List<(int A, int B)>();
            foreach ((long Weight, int A, int B) candidate in candidates)
            {
                int rootA = Find(parent, candidate.A);
                int rootB = Find(parent, candidate.B);
                if (rootA != rootB)
                {
                    parent[rootA] = rootB;
                    chosen.Add((candidate.A, candidate.B));
                }
                else
                {
                    skipped.Add((candidate.A, candidate.B));
                }
            }

            foreach ((int A, int B) edge in skipped)
            {
                if (Value(SaltExtra, edge.A, edge.B, 0) * 100L < (long)ExtraEdgePercent * NoiseMax)
                {
                    chosen.Add(edge);
                }
            }

            return chosen;
        }

        private static int Find(int[] parent, int index)
        {
            while (parent[index] != index)
            {
                parent[index] = parent[parent[index]];
                index = parent[index];
            }

            return index;
        }

        // 두 노드 사이를 가운데가 살짝 휘고 굵기가 변하는 통로로 판다.
        private void CarveTube(int indexA, int indexB, int centerLow)
        {
            Node a = _nodes[indexA];
            Node b = _nodes[indexB];
            double length = Math.Sqrt(Square(a.X - b.X) + Square(a.Y - b.Y) + Square(a.Z - b.Z));
            double high = _world - 1 - centerLow;
            double midX = Clamp(((a.X + b.X) / 2.0) + (Bend(indexA, indexB, 0) * length), centerLow, high);
            double midY = Clamp(((a.Y + b.Y) / 2.0) + (Bend(indexA, indexB, 1) * length), centerLow, high);
            double midZ = Clamp(((a.Z + b.Z) / 2.0) + (Bend(indexA, indexB, 2) * length), centerLow, high);
            double radiusA = TubeRadiusAt(indexA, indexB, 0);
            double radiusMid = TubeRadiusAt(indexA, indexB, 1);
            double radiusB = TubeRadiusAt(indexA, indexB, 2);
            CarveSegment(a.X, a.Y, a.Z, midX, midY, midZ, radiusA, radiusMid);
            CarveSegment(midX, midY, midZ, b.X, b.Y, b.Z, radiusMid, radiusB);
        }

        private double Bend(int a, int b, int axis)
        {
            return ((Unit(SaltBend + axis, a, b, 0) * 2.0) - 1.0) * BendPercent / 100.0;
        }

        private double TubeRadiusAt(int a, int b, int part)
        {
            return _tubeRadius * (0.85 + (0.35 * Unit(SaltTubeRadius + part, a, b, 0)));
        }

        private static double Square(double value)
        {
            return value * value;
        }

        private static double Clamp(double value, double low, double high)
        {
            return Math.Max(low, Math.Min(high, value));
        }

        private void CarveSegment(double ax, double ay, double az, double bx, double by, double bz, double radiusA, double radiusB)
        {
            double length = Math.Sqrt(Square(bx - ax) + Square(by - ay) + Square(bz - az));
            int steps = Math.Max(1, (int)Math.Ceiling(length));
            for (int i = 0; i <= steps; i++)
            {
                double t = i / (double)steps;
                CarveSphere(ax + ((bx - ax) * t), ay + ((by - ay) * t), az + ((bz - az) * t), radiusA + ((radiusB - radiusA) * t), false);
            }
        }

        private void CarveSphere(double cx, double cy, double cz, double radius, bool room)
        {
            int x0 = Math.Max(0, (int)Math.Floor(cx - radius));
            int x1 = Math.Min(_world - 1, (int)Math.Ceiling(cx + radius));
            int y0 = Math.Max(0, (int)Math.Floor(cy - radius));
            int y1 = Math.Min(_world - 1, (int)Math.Ceiling(cy + radius));
            int z0 = Math.Max(0, (int)Math.Floor(cz - radius));
            int z1 = Math.Min(_world - 1, (int)Math.Ceiling(cz + radius));
            double limit = radius * radius;
            for (int z = z0; z <= z1; z++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    double planar = Square(z - cz) + Square(y - cy);
                    for (int x = x0; x <= x1; x++)
                    {
                        if (planar + Square(x - cx) <= limit)
                        {
                            SetBit(_open, x, y, z);
                        }
                    }
                }
            }
        }

        private void CarveRoom(Node node)
        {
            var min = new Int3(node.X - node.HalfX, node.Y - node.HalfY, node.Z - node.HalfZ);
            var max = new Int3(node.X + node.HalfX, node.Y + node.HalfY, node.Z + node.HalfZ);
            for (int z = min.Z; z <= max.Z; z++)
            {
                for (int y = min.Y; y <= max.Y; y++)
                {
                    for (int x = min.X; x <= max.X; x++)
                    {
                        SetBit(_open, x, y, z);
                        SetBit(_room, x, y, z);
                    }
                }
            }

            _rooms.Add(new CaveRoom(_rooms.Count, min, max));
        }

        // 가장 바깥층 노드에서 겉까지 완만한 경사 통로를 낸다. 면마다 하나는 반드시(되는 노드를 찾을 때까지) 만든다.
        private void MakeEntrances()
        {
            int n = _nodesPerAxis;
            for (int face = 0; face < 6; face++)
            {
                var candidates = new List<(double Distance, int Tie, int Index)>();
                int axis = face / 2;
                int layer = face % 2 == 0 ? 0 : n - 1;
                foreach (Node node in _nodes)
                {
                    if (node.Layer(axis) != layer)
                    {
                        continue;
                    }

                    double distance = 0;
                    for (int other = 0; other < 3; other++)
                    {
                        distance += other == axis ? 0 : Math.Abs(node.Layer(other) - ((n - 1) / 2.0));
                    }

                    candidates.Add((distance, Value(SaltFaceTie, node.I, node.J, node.K), node.I + (n * (node.J + (n * node.K)))));
                }

                candidates.Sort((x, y) =>
                {
                    int byDistance = x.Distance.CompareTo(y.Distance);
                    return byDistance != 0 ? byDistance : x.Tie.CompareTo(y.Tie);
                });

                foreach ((double Distance, int Tie, int Index) candidate in candidates)
                {
                    if (TryRamp(_nodes[candidate.Index], face, true))
                    {
                        break;
                    }
                }
            }

            foreach (Node node in _nodes)
            {
                bool outer = node.I == 0 || node.J == 0 || node.K == 0 || node.I == n - 1 || node.J == n - 1 || node.K == n - 1;
                if (outer && Value(SaltEntrance, node.I, node.J, node.K) * 100L < (long)EntrancePercent * NoiseMax)
                {
                    TryRamp(node, NearestFace(new Int3(node.X, node.Y, node.Z)), false);
                }
            }
        }

        /// <summary>가장 가까운 바깥면 번호(축 × 2 + (큰 쪽이면 1)). 같으면 작은 축이 먼저다.</summary>
        public int NearestFace(Int3 cell)
        {
            int last = _world - 1;
            int[] coords = { cell.X, cell.Y, cell.Z };
            int best = int.MaxValue;
            int face = 0;
            for (int axis = 0; axis < 3; axis++)
            {
                if (coords[axis] < best)
                {
                    best = coords[axis];
                    face = axis * 2;
                }

                if (last - coords[axis] < best)
                {
                    best = last - coords[axis];
                    face = (axis * 2) + 1;
                }
            }

            return face;
        }

        // 노드에서 face 방향으로, 옆으로 2칸 갈 때마다 1칸 오르는 직선 경사를 따라 지면에 닿을 때까지 판다.
        private bool TryRamp(Node node, int face, bool requireFace)
        {
            int axis = face / 2;
            int outward = face % 2 == 0 ? -1 : 1;
            int first = Value(SaltRampDirection, node.I, node.J, node.K) % 4;
            for (int attempt = 0; attempt < 4; attempt++)
            {
                int choice = (first + attempt) % 4;
                int sideAxis = (axis + 1 + (choice / 2)) % 3;
                int sideSign = choice % 2 == 0 ? 1 : -1;
                var path = new List<Int3>();
                if (!TryTracePath(node, axis, outward, sideAxis, sideSign, path))
                {
                    continue;
                }

                Int3 exit = path[path.Count - 1];
                if (requireFace && NearestFace(exit) != face)
                {
                    continue;
                }

                double radius = _tubeRadius * 1.1;
                foreach (Int3 point in path)
                {
                    CarveSphere(point.X, point.Y, point.Z, radius, false);
                }

                _entrances.Add(exit);
                return true;
            }

            return false;
        }

        private bool TryTracePath(Node node, int axis, int outward, int sideAxis, int sideSign, List<Int3> path)
        {
            int limit = _world * RampRunPerRise;
            for (int step = 0; step <= limit; step++)
            {
                int[] coords = { node.X, node.Y, node.Z };
                coords[sideAxis] += sideSign * step;
                coords[axis] += outward * (step / RampRunPerRise);
                var point = new Int3(coords[0], coords[1], coords[2]);
                if (!InWorld(point))
                {
                    return false;
                }

                int depth = _depthOf(point);
                int relief = _reliefAt(point);
                if (relief < 0 && depth < TerrainField.CaveRoofCells)
                {
                    return false;
                }

                path.Add(point);
                if (depth < relief)
                {
                    return true;
                }
            }

            return false;
        }

        private readonly struct Node
        {
            public Node(int x, int y, int z, double radius, int halfX, int halfY, int halfZ, bool isRoom, int i, int j, int k)
            {
                X = x;
                Y = y;
                Z = z;
                Radius = radius;
                HalfX = halfX;
                HalfY = halfY;
                HalfZ = halfZ;
                IsRoom = isRoom;
                I = i;
                J = j;
                K = k;
            }

            public int X { get; }

            public int Y { get; }

            public int Z { get; }

            public double Radius { get; }

            public int HalfX { get; }

            public int HalfY { get; }

            public int HalfZ { get; }

            public bool IsRoom { get; }

            public int I { get; }

            public int J { get; }

            public int K { get; }

            public int Layer(int axis)
            {
                return axis == 0 ? I : axis == 1 ? J : K;
            }
        }
    }
}
