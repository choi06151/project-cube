using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 큐브 안쪽의 지하 동굴 망. 시드로 한 번 파 두고 칸마다 열려 있는지 답한다. 세 부분으로 이루어진다.
    /// <list type="bullet">
    /// <item>개미굴: 바깥 6면마다 하나 이상. 면 위의 입구에서 지그재그 경사로(가로 2칸에 1칸)로 내려가고, 꺾이는 곳마다 평평한 통로가 갈라져
    /// 바닥이 평평한 방(식량 창고·육아방·쓰레기 방·여왕방)으로 이어진다. 그 면의 바깥쪽이 위인 중력에서 걸어 다닐 수 있다.</item>
    /// <item>던전 구역: 큐브 가운데 쪽. 방(네모난 던전 방)과 공동을 무작위 신장 트리 + 일부 고리 통로로 잇는다.
    /// 모든 개미굴의 가장 깊은 곳이 이 구역으로 이어져 전체가 하나의 망이다.</item>
    /// <item>자연 동굴: 면의 슬롯마다 하나 안팎(<c>CaveNetwork.Natural.cs</c>). 지면에서 걸어 내려가는 경사 입구 → 개미굴 첫 착지와 같은 깊이의 얕은 동굴 층
    /// (공동·굽은 평평한 통로·막다른 가지)이고, 그 층은 개미굴 입구 경사에 닿아 전체 망에 합쳐진다.</item>
    /// </list>
    /// 디깅이 없으므로 한 번 뚫린 굴은 계속 뚫려 있고 막힌 주머니가 없다. 방 종류는 <see cref="CaveRoomKind"/>·<see cref="CaveRoomSpec"/> 표로 늘린다.
    /// </summary>
    public sealed partial class CaveNetwork
    {
        // PROVISIONAL(확정 아님): 아래 수치는 모두 시험용 임시값이다.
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
        private const int DungeonRoomPercent = 30;
        private const int ExtraEdgePercent = 8;
        private const int BodyDiagonalPenalty = 300;
        private const int BendPercent = 12;

        // 던전 구역: 월드 한 변에 대한 백분율(가운데 정육면체의 한 변).
        private const int CoreWidthPercent = 35;

        // 개미굴: 통로 단면은 폭 2*HalfWidth+1, 높이 TunnelHeight 칸. 경사는 가로 2칸에 1칸(걷기 규칙의 오르막 한계 1칸보다 완만).
        private const int HalfWidth = 2;
        private const int TunnelHeight = 5;
        private const int RunPerRise = 2;
        // 벽은 큐브 칸 한 열에 한 칸씩만 떨어뜨린다(디렉터 2026-12-16 "파인 블럭이 지상 블럭보다 크다"). 두 칸씩 떨어지면 파낸 큐브 칸 그대로 보여 지상 블럭의 두 배로 보이고,
        // 한 칸씩이면 지상 비탈처럼 윗칸이 세밀 격자로 다듬어진다. 바닥 깊이(4칸)·바닥 반경 4칸(35열 이상)을 지키며 반지름을 8로 넓힌다.
        private const int MouthBowlRadius = 8;
        private const int MouthPitDepth = 4; // PROVISIONAL(확정 아님): 입구 구덩이 바닥 깊이(지면 아래 칸).
        private const int MouthCenterOffset = 2; // PROVISIONAL(확정 아님): 구덩이 중심을 입구에서 경사 방향으로 이만큼만 앞에 둔다. 7칸 앞이면 입구 표식 옆이 평지로 보인다(2026-12-15).
        private static readonly Int3[] BowlSteps = { new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1) };
        private const int MinRise = 5;
        private const int MaxLegs = 8;
        private const int LegShift = (2 * HalfWidth) + 4;
        private const int BranchMinLength = 14;
        private const int ColonyAttempts = 80;
        // PROVISIONAL(확정 아님): 면당 개미굴 2~3개(이전 1~2개). 자연 동굴은 CaveNetwork.Natural.cs 에서 슬롯마다 따로 더한다.
        private const int ColoniesPerFaceBase = 2;
        private const int ColoniesPerFaceExtra = 2;
        private const int EntranceFlatTolerance = 3;
        private const int EntranceFlatRun = 8;
        private const int LinkFreeRadius = 6;

        private const int SaltNodePosition = 101;
        private const int SaltNodeShape = 104;
        private const int SaltNodeSize = 105;
        private const int SaltEdge = 108;
        private const int SaltExtra = 109;
        private const int SaltBend = 110;
        private const int SaltTubeRadius = 114;
        private const int SaltColonyCount = 120;
        private const int SaltColonyU = 121;
        private const int SaltColonyV = 122;
        private const int SaltColonyDirection = 123;
        private const int SaltLandingSide = 124;
        private const int SaltBranchSecond = 125;
        private const int SaltBranchLength = 126;
        private const int SaltRoomSize = 127;
        private const int SaltWasteLanding = 128;
        private const int SaltRough = 130;
        // PROVISIONAL(확정 아님): 굴 벽 가장자리 칸 1000 중 이만큼이 감실·옆 공동의 중심이 된다(디렉터 2026-12-19 "완전 1자").
        private const int RoughPerMille = 28;
        private const int RoughBigPercent = 25;

        // 이웃 노드로 가는 방향(절반만: 반대 방향은 같은 선). 면 대각선 6개와 몸 대각선 4개.
        private static readonly Int3[] Offsets =
        {
            new Int3(1, 1, 0), new Int3(1, -1, 0), new Int3(1, 0, 1), new Int3(1, 0, -1), new Int3(0, 1, 1), new Int3(0, 1, -1),
            new Int3(1, 1, 1), new Int3(1, 1, -1), new Int3(1, -1, 1), new Int3(1, -1, -1),
        };

        private static readonly Int3[] NeighborSteps =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private readonly int _seed;
        private readonly int _world;
        private readonly int _slot;
        private readonly Func<Int3, int> _waterAt;
        private readonly int _spacing;
        private readonly int _featureSpacing;
        private readonly int _topDepth;
        private readonly Func<Int3, int> _reliefAt;
        private readonly Func<Int3, int> _depthOf;
        private readonly double _tubeRadius;
        private readonly SparseBitGrid _open;
        private readonly SparseBitGrid _room;
        private SparseBitGrid _protect;
        private SparseBitGrid _scratchOwn;
        private SparseBitGrid _scratchFloors;
        private readonly List<CaveRoom> _rooms = new List<CaveRoom>();
        private readonly List<Int3> _entrances = new List<Int3>();
        private readonly List<NaturalCave> _naturals = new List<NaturalCave>();
        private readonly List<Int3> _allEntrances = new List<Int3>();

        private int _nodesPerAxis;
        private Node[] _nodes = Array.Empty<Node>();

        /// <param name="seed">월드 시드.</param>
        /// <param name="worldSize">월드 한 변의 칸 수.</param>
        /// <param name="slotSize">슬롯 한 변의 칸 수(간격의 기준).</param>
        /// <param name="topDepth">굴 가운데 줄이 올라올 수 있는 가장 얕은 깊이(지면 최대 깊이 + 지붕).</param>
        /// <param name="reliefAt">칸 주변의 지면 깊이(<see cref="TerrainField.ReliefAt"/>). 입구를 놓을 자리를 고를 때 쓴다.</param>
        /// <param name="depthOf">바깥 표면까지의 깊이(<see cref="TerrainField.DepthOf"/>, 모서리는 둥글다). 굴이 다른 면 지면을 뚫지 않는지 볼 때 쓴다.</param>
        /// <param name="waterDepthAt">칸의 호수 수심(0 = 마른 땅). 입구가 호수 수면 위에 뚫리지 않게 거른다. null 이면 호수 없음.</param>
        public CaveNetwork(int seed, int worldSize, int slotSize, int topDepth, Func<Int3, int> reliefAt, Func<Int3, int> depthOf, Func<Int3, int> waterDepthAt = null)
        {
            _seed = seed;
            _world = worldSize;
            _slot = slotSize;
            _waterAt = waterDepthAt ?? (_ => 0);
            _spacing = Math.Max(MinSpacing, slotSize / SpacingDivisor);
            _featureSpacing = Math.Max(MinSpacing, Math.Min(slotSize, SlotScale.BaselineSlotCells) / SpacingDivisor);
            _topDepth = topDepth;
            _reliefAt = reliefAt ?? throw new ArgumentNullException(nameof(reliefAt));
            _depthOf = depthOf ?? throw new ArgumentNullException(nameof(depthOf));
            _tubeRadius = Math.Max(TubeMinRadius, _featureSpacing * TubeSpacingFactor);
            _open = new SparseBitGrid(worldSize);
            _room = new SparseBitGrid(worldSize);
            _protect = new SparseBitGrid(worldSize);
            Build();
            _protect = null;
        }

        /// <summary>방 목록(개미굴 방과 던전 방).</summary>
        public IReadOnlyList<CaveRoom> Rooms => _rooms;

        /// <summary>개미굴마다 하나, 겉에서 굴로 들어가는 큰 입구(하늘이 열린 쪽 끝 칸). 순서가 <see cref="CaveRoom.ColonyId"/> 와 같다. 면마다 하나 이상.</summary>
        public IReadOnlyList<Int3> ColonyEntrances => _entrances;

        /// <summary>개미굴과 별개인 자연 동굴 목록(작은 입구 + 얕은 동굴 층의 공동).</summary>
        public IReadOnlyList<NaturalCave> NaturalCaves => _naturals;

        /// <summary>모든 입구: 개미굴 입구(<see cref="ColonyEntrances"/> 순서 그대로)가 먼저, 자연 동굴 입구가 그 뒤.</summary>
        public IReadOnlyList<Int3> Entrances => _allEntrances;

        /// <summary>파인 굴 칸의 총 수(통로·공동·방).</summary>
        public long OpenCellCount => _open.Count;

        /// <summary>
        /// 열린 칸·방 칸 전체의 지문(FNV-1a 64비트). 생성 결과가 비트 단위로 같은지 고정값 테스트로 확인할 때 쓴다.
        /// 빈 페이지·빈 단어는 건너뛰므로 내부 저장 방식이 바뀌어도 같은 칸 집합이면 같은 값이다.
        /// </summary>
        public ulong Fingerprint()
        {
            ulong hash = 14695981039346656037UL;
            hash = _open.Hash(hash);
            return _room.Hash(hash);
        }

        /// <summary>
        /// 모든 입구에서 굴 칸만 따라(상하좌우앞뒤) 닿는 굴 칸의 수. <see cref="OpenCellCount"/> 와 같으면 막힌 주머니가 없다(검증용).
        /// </summary>
        public long CountCellsReachableFromEntrances()
        {
            return CountCellsReachableFrom(_allEntrances);
        }

        /// <summary>주어진 시작 칸들에서 굴 칸만 따라(상하좌우앞뒤) 닿는 굴 칸의 수(검증용).</summary>
        public long CountCellsReachableFrom(IReadOnlyList<Int3> starts)
        {
            var seen = new SparseBitGrid(_world);
            var stack = new Stack<Int3>();
            long count = 0;
            foreach (Int3 entrance in starts)
            {
                if (IsOpen(entrance) && !seen.Get(entrance.X, entrance.Y, entrance.Z))
                {
                    seen.Set(entrance.X, entrance.Y, entrance.Z);
                    stack.Push(entrance);
                }
            }

            while (stack.Count > 0)
            {
                Int3 cell = stack.Pop();
                count++;
                for (int i = 0; i < NeighborSteps.Length; i++)
                {
                    var next = new Int3(cell.X + NeighborSteps[i].X, cell.Y + NeighborSteps[i].Y, cell.Z + NeighborSteps[i].Z);
                    if (InWorld(next) && GetBit(_open, next) && !seen.Get(next.X, next.Y, next.Z))
                    {
                        seen.Set(next.X, next.Y, next.Z);
                        stack.Push(next);
                    }
                }
            }

            return count;
        }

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

        private bool InWorld(Int3 cell)
        {
            return (uint)cell.X < _world && (uint)cell.Y < _world && (uint)cell.Z < _world;
        }

        private long IndexOf(int x, int y, int z)
        {
            return x + ((long)_world * (y + ((long)_world * z)));
        }

        private bool GetBit(SparseBitGrid bits, Int3 cell)
        {
            return bits != null && bits.Get(cell.X, cell.Y, cell.Z);
        }

        private void SetBit(SparseBitGrid bits, int x, int y, int z)
        {
            if (bits == null || (uint)x >= _world || (uint)y >= _world || (uint)z >= _world)
            {
                return;
            }

            bits.Set(x, y, z);
        }

        // 16×16×16 블록 단위 희소 비트 격자: 대형 월드(1188³)에서도 파인 동굴 영역만 메모리를 할당한다.
        private sealed class SparseBitGrid
        {
            private const int Shift = 4;
            private const int Mask = (1 << Shift) - 1;
            private const int PageWords = (1 << (Shift * 3)) / 64;

            private readonly int _pagesPerAxis;
            private readonly ulong[][] _pages;
            // 만든 페이지 번호. Reset 이 전체 표 대신 이것만 지운다(생성 중 수백 번 재사용하는 임시 격자용).
            private readonly List<int> _allocated = new List<int>();

            public long Count { get; private set; }

            public SparseBitGrid(int worldSize)
            {
                _pagesPerAxis = (worldSize + Mask) >> Shift;
                _pages = new ulong[_pagesPerAxis * _pagesPerAxis * _pagesPerAxis][];
            }

            public bool Get(int x, int y, int z)
            {
                int pageIndex = (x >> Shift) + (_pagesPerAxis * ((y >> Shift) + (_pagesPerAxis * (z >> Shift))));
                ulong[] page = _pages[pageIndex];
                if (page == null)
                {
                    return false;
                }

                int local = (x & Mask) | ((y & Mask) << Shift) | ((z & Mask) << (Shift * 2));
                return (page[local >> 6] & (1UL << (local & 63))) != 0;
            }

            public void Clear(int x, int y, int z)
            {
                int pageIndex = (x >> Shift) + (_pagesPerAxis * ((y >> Shift) + (_pagesPerAxis * (z >> Shift))));
                ulong[] page = _pages[pageIndex];
                if (page == null)
                {
                    return;
                }

                int local = (x & Mask) | ((y & Mask) << Shift) | ((z & Mask) << (Shift * 2));
                ulong bit = 1UL << (local & 63);
                if ((page[local >> 6] & bit) != 0)
                {
                    page[local >> 6] &= ~bit;
                    Count--;
                }
            }

            public void Reset()
            {
                foreach (int pageIndex in _allocated)
                {
                    _pages[pageIndex] = null;
                }

                _allocated.Clear();
                Count = 0;
            }

            public ulong Hash(ulong hash)
            {
                unchecked
                {
                    for (int p = 0; p < _pages.Length; p++)
                    {
                        ulong[] page = _pages[p];
                        if (page == null)
                        {
                            continue;
                        }

                        for (int w = 0; w < page.Length; w++)
                        {
                            if (page[w] == 0)
                            {
                                continue;
                            }

                            hash = (hash ^ (ulong)((p * PageWords) + w)) * 1099511628211UL;
                            hash = (hash ^ page[w]) * 1099511628211UL;
                        }
                    }

                    return hash;
                }
            }

            public void Set(int x, int y, int z)
            {
                int pageIndex = (x >> Shift) + (_pagesPerAxis * ((y >> Shift) + (_pagesPerAxis * (z >> Shift))));
                ulong[] page = _pages[pageIndex];
                if (page == null)
                {
                    page = new ulong[PageWords];
                    _pages[pageIndex] = page;
                    _allocated.Add(pageIndex);
                }

                int local = (x & Mask) | ((y & Mask) << Shift) | ((z & Mask) << (Shift * 2));
                ulong bit = 1UL << (local & 63);
                if ((page[local >> 6] & bit) == 0)
                {
                    page[local >> 6] |= bit;
                    Count++;
                }
            }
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

        private int Rand(int salt, int a, int b, int c, int count)
        {
            return Value(salt, a, b, c) % Math.Max(1, count);
        }

        private int RandRange(int salt, int a, int b, int c, int min, int max)
        {
            return min + Rand(salt, a, b, c, max - min + 1);
        }

        private void Build()
        {
            // 던전 구역은 가운데 정육면체. 둘레 반경이 겉 기복 밑으로만 오도록 여유를 둔다.
            int reach = (int)Math.Ceiling(Math.Max(0.30 * _spacing, (_tubeRadius * 1.3) + 2.5)) + 1;
            int coreWidth = _world * CoreWidthPercent / 100;
            int margin = Math.Max((_world - coreWidth) / 2, _topDepth + reach + 1);
            int inner = _world - (2 * margin);
            _nodesPerAxis = inner / _spacing;
            if (_nodesPerAxis < 1)
            {
                return;
            }

            int start = margin + ((inner - (_nodesPerAxis * _spacing)) / 2);
            MakeNodes(start, reach);
            int centerLow = _topDepth + (int)Math.Ceiling(_tubeRadius * 1.25) + 1;
            foreach ((int A, int B) edge in ChooseEdges())
            {
                CarveTube(edge.A, edge.B, centerLow);
            }

            foreach (Node node in _nodes)
            {
                if (node.IsRoom)
                {
                    CarveDungeonRoom(node);
                }
                else
                {
                    CarveSphere(node.X, node.Y, node.Z, node.Radius);
                }
            }

            BuildColonies(margin);
            // 생성 중에만 쓰는 임시 격자는 놓아준다(격자 하나가 페이지 표만 수 MB).
            _scratchFresh = null;
            _scratchSeen = null;
            _scratchOwn = null;
            _scratchFloors = null;
            _allEntrances.AddRange(_entrances);
            foreach (NaturalCave natural in _naturals)
            {
                _allEntrances.Add(natural.Entrance);
            }
        }

        // ---------------------------------------------------------------- 던전 구역(노드 격자 + 통로)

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

                        double radius = Math.Max(_tubeRadius + ChamberOverTube, _featureSpacing * (ChamberLowPercent + (ChamberSpanPercent * Unit(SaltNodeSize, i, j, k))) / 100.0);
                        radius = Math.Min(radius, reach - 1);
                        int shape = Value(SaltNodeShape, i, j, k);
                        bool isRoom = shape * 100L < (long)DungeonRoomPercent * NoiseMax;
                        if (shape < bestRoomValue)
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

                        _nodes[index] = new Node(position[0], position[1], position[2], radius, half[0], half[1], half[2], isRoom);
                    }
                }
            }

            // 던전 구역에는 방이 적어도 하나는 있게 한다.
            if (bestRoom >= 0 && !HasRoom())
            {
                Node chosen = _nodes[bestRoom];
                _nodes[bestRoom] = new Node(chosen.X, chosen.Y, chosen.Z, chosen.Radius, chosen.HalfX, chosen.HalfY, chosen.HalfZ, true);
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
                            long weight = (Value(SaltEdge, a, o, 0) % 1000) + (o >= 6 ? BodyDiagonalPenalty : 0);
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

        // 두 점 사이를 가운데가 살짝 휘고 굵기가 변하는 통로로 판다.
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
            double px = 0.0;
            double py = 0.0;
            double pz = 0.0;
            double previousLimit = -1.0;
            for (int i = 0; i <= steps; i++)
            {
                double t = i / (double)steps;
                double cx = ax + ((bx - ax) * t);
                double cy = ay + ((by - ay) * t);
                double cz = az + ((bz - az) * t);
                double radius = radiusA + ((radiusB - radiusA) * t);
                CarveSphere(cx, cy, cz, radius, px, py, pz, previousLimit);
                px = cx;
                py = cy;
                pz = cz;
                previousLimit = radius * radius;
            }
        }

        private void CarveSphere(double cx, double cy, double cz, double radius)
        {
            CarveSphere(cx, cy, cz, radius, 0.0, 0.0, 0.0, -1.0);
        }

        // 앞 구(px, py, pz, previousLimit = 반지름²)가 이미 판 칸은 건너뛴다. 같은 식으로 판정하므로 결과는 건너뛰지 않을 때와 같다.
        // 앞 구가 없으면 previousLimit 를 음수로 준다.
        private void CarveSphere(double cx, double cy, double cz, double radius, double px, double py, double pz, double previousLimit)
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
                    if (planar > limit)
                    {
                        continue;
                    }

                    double previousPlanar = previousLimit >= 0.0 ? Square(z - pz) + Square(y - py) : 0.0;
                    for (int x = x0; x <= x1; x++)
                    {
                        if (planar + Square(x - cx) > limit)
                        {
                            continue;
                        }

                        if (previousLimit >= 0.0 && previousPlanar + Square(x - px) <= previousLimit)
                        {
                            continue;
                        }

                        SetBit(_open, x, y, z);
                    }
                }
            }
        }

        private void CarveDungeonRoom(Node node)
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

            _rooms.Add(new CaveRoom(_rooms.Count, CaveRoomKind.Dungeon, -1, min, max));
        }

        // ---------------------------------------------------------------- 개미굴

        // 면 face 에서 본 지역 좌표: u, v 는 면 위 두 축, depth 는 그 면에서 안쪽으로 잰 깊이.
        private Int3 Map(int face, int u, int v, int depth)
        {
            int axis = face / 2;
            int[] c = new int[3];
            c[axis] = face % 2 == 1 ? _world - 1 - depth : depth;
            c[(axis + 1) % 3] = u;
            c[(axis + 2) % 3] = v;
            return new Int3(c[0], c[1], c[2]);
        }

        private void BuildColonies(int coreMargin)
        {
            int latMin = _topDepth + 2;
            int deepest = coreMargin - 2;
            int firstLanding = _topDepth + CaveRoomSpec.MaxHeight + 2;
            if (deepest < firstLanding || (2 * latMin) >= _world - 1)
            {
                return;
            }

            for (int face = 0; face < 6; face++)
            {
                int count = ColoniesPerFaceBase + Rand(SaltColonyCount, face, 0, 0, ColoniesPerFaceExtra);
                for (int index = 0; index < count; index++)
                {
                    TryBuildColony(face, index, latMin, deepest, firstLanding, coreMargin);
                }
            }

            BuildNaturalCaves(latMin, firstLanding);
        }

        private void TryBuildColony(int face, int index, int latMin, int deepest, int firstLanding, int coreMargin)
        {
            int span = _world - (2 * latMin);
            for (int attempt = 0; attempt < ColonyAttempts; attempt++)
            {
                int u0 = latMin + Rand(SaltColonyU, face, index, attempt, span);
                int v0 = latMin + Rand(SaltColonyV, face, index, attempt, span);
                int surface = _reliefAt(Map(face, u0, v0, 0));
                if (surface < 2)
                {
                    continue;
                }

                int dir = Rand(SaltColonyDirection, face, index, attempt, 2) == 0 ? 1 : -1;
                int run = RunPerRise * (firstLanding - surface);
                if (!EntranceIsFlat(face, u0, v0, surface, dir, run, latMin))
                {
                    continue;
                }

                var cells = new List<Int3>();
                var drafts = new List<RoomDraft>();
                if (!Layout(face, index, attempt, u0, v0, surface, dir, run, deepest, firstLanding, latMin, cells, drafts, out Int3 anchor))
                {
                    continue;
                }

                if (!TryPlanLink(face, cells, anchor, coreMargin, out List<Int3> link))
                {
                    continue;
                }

                Commit(face, u0, v0, surface, cells, drafts, link);
                _colonyMouths.Add(new ColonyMouth(face, u0, v0, dir, run));
                return;
            }
        }

        // 입구 경사 첫머리(EntranceFlatRun 칸)의 지면이 입구 높이와 크게 다르지 않아야 지면에서 경사로 자연스럽게 걸어 들어간다.
        private bool EntranceIsFlat(int face, int u0, int v0, int surface, int dir, int run, int latMin)
        {
            for (int s = 0; s <= run; s++)
            {
                int u = u0 + (dir * s);
                if (u < latMin || u > _world - 1 - latMin)
                {
                    return false;
                }

                if (s > EntranceFlatRun)
                {
                    continue;
                }

                Int3 ground = Map(face, u, v0, 0);
                if (Math.Abs(_reliefAt(ground) - surface) > EntranceFlatTolerance || _waterAt(ground) > 0)
                {
                    return false;
                }
            }

            return true;
        }

        private bool Layout(int face, int index, int attempt, int u0, int v0, int surface, int dir0, int run0, int deepest, int firstLanding, int latMin, List<Int3> cells, List<RoomDraft> drafts, out Int3 anchor)
        {
            anchor = default;
            int rise = Math.Max(MinRise, _spacing / 2);
            AddRamp(cells, u0, v0, surface, dir0, run0);
            AddMouthBowl(cells, face, u0, v0, surface, dir0, latMin);

            // 굴의 뼈대: 지그재그로 내려가는 경사와, 꺾이는 곳(착지)의 위치.
            var landings = new List<Landing>();
            int floor = firstLanding;
            int u = u0 + (dir0 * run0);
            int v = v0;
            int dir = dir0;
            while (true)
            {
                int side = Rand(SaltLandingSide, face, index, (attempt * 16) + landings.Count, 2) == 0 ? 1 : -1;
                bool last = floor + rise > deepest || landings.Count + 1 >= MaxLegs;
                landings.Add(new Landing(u, v, floor, dir, side, last));
                if (last)
                {
                    break;
                }

                AddFlat(cells, false, u, v, v + (side * LegShift), floor, dir);
                v += side * LegShift;
                dir = -dir;
                int run = RunPerRise * rise;
                AddRamp(cells, u, v, floor, dir, run);
                u += dir * run;
                floor += rise;
            }

            // 방: 착지마다 옆으로 평평한 통로를 내고 끝에 방을 단다.
            int waste = landings.Count > 2 ? 1 + Rand(SaltWasteLanding, face, index, attempt, landings.Count - 2) : -1;
            for (int i = 0; i < landings.Count; i++)
            {
                Landing landing = landings[i];
                CaveRoomKind first = landing.Last ? CaveRoomKind.Queen : i == 0 ? CaveRoomKind.FoodStore : i == waste ? CaveRoomKind.Waste : CaveRoomKind.Nursery;
                Int3 firstAnchor = AddBranch(cells, drafts, landing, false, first, face, index, (attempt * 64) + (i * 2));
                if (first == CaveRoomKind.Queen)
                {
                    anchor = firstAnchor;
                }

                bool second = landing.Last ? landings.Count == 1 || Rand(SaltBranchSecond, face, index, (attempt * 16) + i, 2) == 0 : Rand(SaltBranchSecond, face, index, (attempt * 16) + i, 2) == 0;
                if (second)
                {
                    AddBranch(cells, drafts, landing, true, landings.Count == 1 && landing.Last ? CaveRoomKind.FoodStore : CaveRoomKind.Nursery, face, index, (attempt * 64) + (i * 2) + 1);
                }
            }

            Roughen(cells, face, index, attempt, firstLanding, deepest);

            // 한 굴이 너무 크거나 다른 면 지면에 닿으면 이 자리를 버린다.
            int limit = _world - 1 - latMin;
            foreach (Int3 cell in cells)
            {
                if (cell.X < latMin || cell.X > limit || cell.Y < latMin || cell.Y > limit || cell.Z > deepest + 1)
                {
                    return false;
                }

                if (cell.Z >= firstLanding - TunnelHeight && _depthOf(Map(face, cell.X, cell.Y, cell.Z)) < _topDepth)
                {
                    return false;
                }
            }

            return true;
        }

        // 곧은 통로·방 벽에 감실과 옆 공동을 판다. 이미 열린 칸에 붙여서만 파므로 연결과 입구는 그대로다.
        // 바닥 높이는 중심 칸 바닥에 맞추고 위로만 부풀려, 걷는 바닥은 평평하게 남고 벽과 천장만 울퉁불퉁해진다. 방 경계 상자(Commit)는 건드리지 않는다.
        private void Roughen(List<Int3> cells, int face, int index, int attempt, int firstLanding, int deepest)
        {
            var open = new HashSet<Int3>(cells);
            var original = new HashSet<Int3>(cells);
            int count = cells.Count;
            Rugged(cells, open, original, count, face, index, attempt, firstLanding, deepest);
            for (int i = 0; i < count; i++)
            {
                Int3 c = cells[i];
                if (c.Z < firstLanding)
                {
                    continue;
                }

                if (open.Contains(new Int3(c.X + 1, c.Y, c.Z)) && open.Contains(new Int3(c.X - 1, c.Y, c.Z))
                    && open.Contains(new Int3(c.X, c.Y + 1, c.Z)) && open.Contains(new Int3(c.X, c.Y - 1, c.Z)))
                {
                    continue;
                }

                int roll = Value(SaltRough, (c.X * 31) + face, (c.Y * 31) + index, (c.Z * 7) + attempt);
                if (roll % 1000 >= RoughPerMille)
                {
                    continue;
                }

                int radius = (roll / 1000) % 100 < RoughBigPercent ? 3 : 2;
                // 걷는 바닥 높이를 바꾸지 않도록: 중심은 바닥 줄이고, 반지름 안 열의 바닥이 모두 같은 높이(경사·계단 아님)일 때만 판다.
                if (original.Contains(new Int3(c.X, c.Y, c.Z + 1)) || !FlatAround(original, c, radius))
                {
                    continue;
                }

                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        for (int rise = 0; rise <= radius; rise++)
                        {
                            double reach = (((double)dx * dx) + ((double)dy * dy) + ((double)rise * rise)) / ((double)radius * radius);
                            if (reach > 1.0)
                            {
                                continue;
                            }

                            var cell = new Int3(c.X + dx, c.Y + dy, c.Z - rise);
                            if (open.Add(cell))
                            {
                                cells.Add(cell);
                            }
                        }
                    }
                }
            }
        }

        // 거친 면(디렉터 2026-12-19 "상하좌우 다 조금씩"): 벽은 바깥으로, 천장은 위로 한 칸씩 들쭉날쭉 파고, 평평한 바닥은 2×2 무더기로 한 칸 낮춘다.
        // 낮춘 곳은 이웃과 높이 차가 1칸뿐이라 걸어 다니고, 경사·계단·벽 옆(단차가 있는 자리)은 건드리지 않는다. 파기만 해서 연결은 그대로다. PROVISIONAL(확정 아님): 비율은 시험값.
        private void Rugged(List<Int3> cells, HashSet<Int3> open, HashSet<Int3> original, int count, int face, int index, int attempt, int firstLanding, int deepest)
        {
            for (int i = 0; i < count; i++)
            {
                Int3 c = cells[i];
                if (c.Z < firstLanding)
                {
                    continue;
                }

                int key = (attempt * 977) + face;
                for (int side = 0; side < 4; side++)
                {
                    var next = new Int3(c.X + RoughSides[side].X, c.Y + RoughSides[side].Y, c.Z);
                    if (!original.Contains(next) && Value(SaltRough + 1, next.X, next.Y, (next.Z * 7) + key) % 100 < 32 && open.Add(next))
                    {
                        cells.Add(next);
                    }
                }

                var above = new Int3(c.X, c.Y, c.Z - 1);
                if (!original.Contains(above))
                {
                    int roll = Value(SaltRough + 2, c.X, c.Y, (c.Z * 7) + key) % 100;
                    if (roll < 36 && open.Add(above))
                    {
                        cells.Add(above);
                        var higher = new Int3(c.X, c.Y, c.Z - 2);
                        if (roll < 10 && open.Add(higher))
                        {
                            cells.Add(higher);
                        }
                    }
                }

                var below = new Int3(c.X, c.Y, c.Z + 1);
                if (c.Z + 1 <= deepest && !original.Contains(below) && IsFlatFloor(original, c)
                    && Value(SaltRough + 3, c.X >> 1, c.Y >> 1, (c.Z * 7) + key) % 100 < 30 && open.Add(below))
                {
                    cells.Add(below);
                }
            }
        }

        private static bool FlatAround(HashSet<Int3> original, Int3 c, int radius)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (original.Contains(new Int3(c.X + dx, c.Y + dy, c.Z + 1)) || original.Contains(new Int3(c.X + dx, c.Y + dy, c.Z - 1)) && !original.Contains(new Int3(c.X + dx, c.Y + dy, c.Z)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static readonly Int3[] RoughSides = { new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0) };

        // 이 바닥 칸 둘레 네 방향이 모두 같은 높이의 바닥이거나 곧은 벽이라 한 칸 낮춰도 단차가 1칸을 넘지 않는가.
        private static bool IsFlatFloor(HashSet<Int3> original, Int3 c)
        {
            if (original.Contains(new Int3(c.X, c.Y, c.Z + 1)))
            {
                return false;
            }

            for (int side = 0; side < 4; side++)
            {
                int x = c.X + RoughSides[side].X;
                int y = c.Y + RoughSides[side].Y;
                bool sameLevel = original.Contains(new Int3(x, y, c.Z));
                if (sameLevel ? original.Contains(new Int3(x, y, c.Z + 1)) : original.Contains(new Int3(x, y, c.Z - 1)) || original.Contains(new Int3(x, y, c.Z + 1)))
                {
                    return false;
                }
            }

            return true;
        }

        // 한 착지에서 옆(또는 계속 가는 방향)으로 평평한 통로를 내고 끝에 방을 단다.
        private Int3 AddBranch(List<Int3> cells, List<RoomDraft> drafts, Landing landing, bool alongLeg, CaveRoomKind kind, int face, int index, int key)
        {
            CaveRoomSpec spec = CaveRoomSpec.For(kind);
            int length = BranchMinLength + Rand(SaltBranchLength, face, index, key, _spacing + 1);
            int longRadius = RandRange(SaltRoomSize, face, index, key, spec.LongRadiusMin, spec.LongRadiusMax);
            int shortRadius = RandRange(SaltRoomSize + 1, face, index, key, spec.ShortRadiusMin, spec.ShortRadiusMax);
            int sign = alongLeg ? landing.Dir : -landing.Side;
            if (alongLeg)
            {
                AddFlat(cells, true, landing.V, landing.U, landing.U + (sign * length), landing.Floor);
                AddRoom(cells, drafts, kind, landing.U + (sign * length), landing.V, landing.Floor, longRadius, shortRadius, spec.Height);
                return new Int3(landing.U + (sign * (length + longRadius - 1)), landing.V, landing.Floor - (TunnelHeight / 2));
            }
            else
            {
                AddFlat(cells, false, landing.U, landing.V, landing.V + (sign * length), landing.Floor, landing.Dir);
                AddRoom(cells, drafts, kind, landing.U, landing.V + (sign * length), landing.Floor, shortRadius, longRadius, spec.Height);
                return new Int3(landing.U, landing.V + (sign * (length + longRadius - 1)), landing.Floor - (TunnelHeight / 2));
            }
        }

        // 경사 통로: s 칸 가는 동안 바닥이 s/2 칸 깊어진다. 바닥 칸(가장 깊은 빈 칸)의 깊이가 floor.
        private static void AddRamp(List<Int3> cells, int uStart, int v, int floorStart, int dir, int run)
        {
            for (int s = 0; s <= run; s++)
            {
                int u = uStart + (dir * s);
                int floor = floorStart + (s / RunPerRise);
                for (int w = -HalfWidth; w <= HalfWidth; w++)
                {
                    for (int d = floor - TunnelHeight + 1; d <= floor; d++)
                    {
                        cells.Add(new Int3(u, v + w, d));
                    }
                }
            }
        }

        // 입구 구덩이(디렉터 요청 2026-12-15, 재확인 2026-12-15: 1:2 접시는 화면에서 평지로 읽혀 깊고 평평한 바닥으로 바꿈. PROVISIONAL(확정 아님) 반지름 7·깊이 4칸):
        // 입구 2칸 앞을 중심으로(입구 칸이 바닥 안에 들어와 표식 = 구덩이 한가운데), 바닥은 깊이 4칸의 평평한 원반(반지름 5칸), 둘레 2칸은 1칸에 2칸씩 떨어지는 가파른 벽으로 판다.
        // 벽은 걸어서 못 오르지만 세밀 격자에서 1m 단이 되어 점프로 나올 수 있고, 주 출입은 경사로다.
        // 비탈에서는 위쪽이 이미 하늘이라 파이지 않으므로 열마다 실제 지면 깊이에서부터 판다. 경사 칸과 이어지지 않는 조각(막힌 주머니)은 버린다.
        private void AddMouthBowl(List<Int3> cells, int face, int u0, int v0, int surface, int dir, int latMin)
        {
            int limit = _world - 1 - latMin;
            int centerU = u0 + (dir * MouthCenterOffset);
            var connected = new HashSet<Int3>(cells);
            var pending = new List<Int3>();
            var candidates = new HashSet<Int3>();
            for (int du = -MouthBowlRadius; du <= MouthBowlRadius; du++)
            {
                for (int dv = -MouthBowlRadius; dv <= MouthBowlRadius; dv++)
                {
                    int u = centerU + du;
                    int v = v0 + dv;
                    if (u < latMin || u > limit || v < latMin || v > limit)
                    {
                        continue;
                    }

                    int rise = Math.Min(MouthPitDepth, (int)(MouthBowlRadius - Math.Sqrt((du * du) + (dv * dv))));
                    // 경사로 통로 폭 안에서는 구덩이 바닥 깊이를 경사로가 그 깊이에 닿는 곳까지 이어 판다.
                    int ahead = MouthCenterOffset + (du * dir);
                    if (Math.Abs(dv) <= HalfWidth && ahead >= 0 && ahead <= RunPerRise * MouthPitDepth + 1)
                    {
                        rise = MouthPitDepth;
                    }

                    if (rise < 0)
                    {
                        continue;
                    }

                    // 바닥은 입구 높이 기준 절대 깊이로 판다. 열마다 그 자리 지면에서 rise 칸씩 파면 비탈에서 구덩이 바닥이 지면을 따라 오르내리고,
                    // 입구 기준으로 고정된 경사로와 만나는 곳에서 바닥이 한 칸 올라갔다 내려가 턱이 된다(디렉터 2026-12-16 "입구 앞에 턱").
                    int top = Math.Max(surface, _reliefAt(Map(face, u, v, 0)));
                    int bottom = surface + rise;
                    if (bottom < top - 1)
                    {
                        continue;
                    }

                    for (int d = top - 1; d <= bottom; d++)
                    {
                        candidates.Add(new Int3(u, v, d));
                    }
                }
            }

            var frontier = new Queue<Int3>(cells);
            while (frontier.Count > 0)
            {
                Int3 cell = frontier.Dequeue();
                foreach (Int3 step in BowlSteps)
                {
                    var next = new Int3(cell.X + step.X, cell.Y + step.Y, cell.Z + step.Z);
                    if (candidates.Contains(next) && connected.Add(next))
                    {
                        pending.Add(next);
                        frontier.Enqueue(next);
                    }
                }
            }

            cells.AddRange(pending);
        }

        // 평평한 통로. alongU 면 u 방향(고정 v), 아니면 v 방향(고정 u)으로 from ~ to.
        // bevelDir 이 0 이 아니면 경사로가 fixedCoord 축 bevelDir 방향으로 들어와 끝나는 착지라서,
        // 경사로 쪽 두 열(w = -bevelDir, -2·bevelDir)의 접합 구간(from 둘레 통로 폭)은 바닥 칸을 파지 않고 디딤단(바닥-1)을 남긴다.
        // 그냥 파면 경사로 마지막 디딤단이 바닥까지 깎여 2칸 낭떠러지가 되고, 걸어서 방에 못 가고 돌아오지도 못한다(2026-12-15).
        private static void AddFlat(List<Int3> cells, bool alongU, int fixedCoord, int from, int to, int floor, int bevelDir = 0)
        {
            int low = Math.Min(from, to);
            int high = Math.Max(from, to);
            // alongU 일 때 인자 순서: (fixedCoord = v, from/to = u). 아니면 (fixedCoord = u, from/to = v).
            for (int t = low; t <= high; t++)
            {
                for (int w = -HalfWidth; w <= HalfWidth; w++)
                {
                    bool tread = bevelDir != 0
                        && Math.Abs(t - from) <= HalfWidth
                        && (w == -bevelDir || w == -2 * bevelDir);
                    int bottom = tread ? floor - 1 : floor;
                    for (int d = floor - TunnelHeight + 1; d <= bottom; d++)
                    {
                        cells.Add(alongU ? new Int3(t, fixedCoord + w, d) : new Int3(fixedCoord + w, t, d));
                    }
                }
            }
        }

        private static void AddRoom(List<Int3> cells, List<RoomDraft> drafts, CaveRoomKind kind, int centerU, int centerV, int floor, int radiusU, int radiusV, int height)
        {
            int start = cells.Count;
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

            drafts.Add(new RoomDraft(kind, start, cells.Count));
        }

        private void Commit(int face, int u0, int v0, int surface, List<Int3> cells, List<RoomDraft> drafts, List<Int3> link)
        {
            int colony = _entrances.Count;
            foreach (Int3 cell in cells)
            {
                if (cell.Z >= 0)
                {
                    Int3 world = Map(face, cell.X, cell.Y, cell.Z);
                    SetBit(_open, world.X, world.Y, world.Z);
                }
            }

            foreach (RoomDraft draft in drafts)
            {
                var min = new Int3(int.MaxValue, int.MaxValue, int.MaxValue);
                var max = new Int3(int.MinValue, int.MinValue, int.MinValue);
                for (int i = draft.Start; i < draft.End; i++)
                {
                    Int3 local = cells[i];
                    Int3 world = Map(face, local.X, local.Y, local.Z);
                    SetBit(_room, world.X, world.Y, world.Z);
                    min = new Int3(Math.Min(min.X, world.X), Math.Min(min.Y, world.Y), Math.Min(min.Z, world.Z));
                    max = new Int3(Math.Max(max.X, world.X), Math.Max(max.Y, world.Y), Math.Max(max.Z, world.Z));
                }

                _rooms.Add(new CaveRoom(_rooms.Count, draft.Kind, colony, min, max));
            }

            // 입구: 입구 경사 맨 위 칸 바로 위(하늘 쪽). 지면 깊이보다 한 칸 얕다.
            _entrances.Add(Map(face, u0, v0, surface - 1));

            // 굴 바닥은 다른 굴이 파지 못하게 보호하고, 던전 구역으로 가는 통로를 낸다.
            foreach (Int3 cell in cells)
            {
                Int3 below = Map(face, cell.X, cell.Y, cell.Z + 1);
                if (cell.Z >= 0 && InWorld(below))
                {
                    SetBit(_protect, below.X, below.Y, below.Z);
                }
            }

            foreach (Int3 cell in link)
            {
                SetBit(_open, cell.X, cell.Y, cell.Z);
            }
        }

        // 여왕방 가장자리에서 던전 구역의 가장 가까운 노드까지 통로 칸을 모은다. 다른 굴과 겹치거나 이 굴의 바닥을 가르면 false.
        private bool TryPlanLink(int face, List<Int3> cells, Int3 anchor, int coreMargin, out List<Int3> link)
        {
            link = new List<Int3>();
            // 시도마다 수천 칸을 넣고 통로 칸마다 찾으므로 해시 집합 대신 재사용 비트 격자를 쓴다.
            _scratchOwn ??= new SparseBitGrid(_world);
            _scratchFloors ??= new SparseBitGrid(_world);
            SparseBitGrid own = _scratchOwn;
            SparseBitGrid floors = _scratchFloors;
            own.Reset();
            floors.Reset();
            foreach (Int3 cell in cells)
            {
                if (cell.Z < 0)
                {
                    continue;
                }

                Int3 world = Map(face, cell.X, cell.Y, cell.Z);
                if (!InWorld(world) || GetBit(_open, world) || GetBit(_protect, world))
                {
                    return false;
                }

                own.Set(world.X, world.Y, world.Z);
            }

            foreach (Int3 cell in cells)
            {
                Int3 below = Map(face, cell.X, cell.Y, cell.Z + 1);
                if (cell.Z < 0 || !InWorld(below))
                {
                    continue;
                }

                if (!own.Get(below.X, below.Y, below.Z))
                {
                    if (GetBit(_open, below))
                    {
                        return false;
                    }

                    floors.Set(below.X, below.Y, below.Z);
                }
            }

            Int3 from = Map(face, anchor.X, anchor.Y, anchor.Z);
            int best = -1;
            double bestDistance = double.MaxValue;
            for (int i = 0; i < _nodes.Length; i++)
            {
                double distance = Square(_nodes[i].X - from.X) + Square(_nodes[i].Y - from.Y) + Square(_nodes[i].Z - from.Z);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = i;
                }
            }

            if (best < 0)
            {
                return false;
            }

            Node target = _nodes[best];
            double length = Math.Sqrt(bestDistance);
            int steps = Math.Max(1, (int)Math.Ceiling(length));
            double radius = _tubeRadius;
            double limit = radius * radius;
            double pcx = 0.0;
            double pcy = 0.0;
            double pcz = 0.0;
            for (int i = 0; i <= steps; i++)
            {
                double t = i / (double)steps;
                double cx = from.X + ((target.X - from.X) * t);
                double cy = from.Y + ((target.Y - from.Y) * t);
                double cz = from.Z + ((target.Z - from.Z) * t);
                for (int z = (int)Math.Floor(cz - radius); z <= (int)Math.Ceiling(cz + radius); z++)
                {
                    for (int y = (int)Math.Floor(cy - radius); y <= (int)Math.Ceiling(cy + radius); y++)
                    {
                        for (int x = (int)Math.Floor(cx - radius); x <= (int)Math.Ceiling(cx + radius); x++)
                        {
                            if (Square(x - cx) + Square(y - cy) + Square(z - cz) > limit)
                            {
                                continue;
                            }

                            // 앞 단계 구가 이미 검사·추가한 칸이다(판정이 칸에만 달려 있어 다시 봐도 결과가 같다). 목록 중복을 막는다.
                            if (i > 0 && Square(x - pcx) + Square(y - pcy) + Square(z - pcz) <= limit)
                            {
                                continue;
                            }

                            var cell = new Int3(x, y, z);
                            if (!InWorld(cell))
                            {
                                continue;
                            }

                            bool owned = own.Get(x, y, z);
                            bool nearAnchor = Square(x - from.X) + Square(y - from.Y) + Square(z - from.Z) <= LinkFreeRadius * LinkFreeRadius;
                            if ((owned || floors.Get(x, y, z)) && !nearAnchor)
                            {
                                return false;
                            }

                            bool taken = GetBit(_open, cell) || GetBit(_protect, cell);
                            if (taken && _depthOf(cell) < coreMargin - 1 && !owned)
                            {
                                return false;
                            }

                            link.Add(cell);
                        }
                    }
                }

                pcx = cx;
                pcy = cy;
                pcz = cz;
            }

            return true;
        }

        private readonly struct Landing
        {
            public Landing(int u, int v, int floor, int dir, int side, bool last)
            {
                U = u;
                V = v;
                Floor = floor;
                Dir = dir;
                Side = side;
                Last = last;
            }

            public int U { get; }

            public int V { get; }

            public int Floor { get; }

            public int Dir { get; }

            public int Side { get; }

            public bool Last { get; }
        }

        private readonly struct RoomDraft
        {
            public RoomDraft(CaveRoomKind kind, int start, int end)
            {
                Kind = kind;
                Start = start;
                End = end;
            }

            public CaveRoomKind Kind { get; }

            public int Start { get; }

            public int End { get; }
        }

        private readonly struct Node
        {
            public Node(int x, int y, int z, double radius, int halfX, int halfY, int halfZ, bool isRoom)
            {
                X = x;
                Y = y;
                Z = z;
                Radius = radius;
                HalfX = halfX;
                HalfY = halfY;
                HalfZ = halfZ;
                IsRoom = isRoom;
            }

            public int X { get; }

            public int Y { get; }

            public int Z { get; }

            public double Radius { get; }

            public int HalfX { get; }

            public int HalfY { get; }

            public int HalfZ { get; }

            public bool IsRoom { get; }
        }
    }
}
