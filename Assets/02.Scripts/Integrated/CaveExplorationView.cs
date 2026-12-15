using System.Collections.Generic;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 지하 동굴·던전 탐험 구조(docs/design/던전-종류와-구성.md).
    /// 개미굴 4방(식량 창고·육아방·쓰레기 방·여왕방)과 지하 던전 6종(뿌리 동굴·폐광·기록의 유적·지하 공동묘지·코어 전실)을
    /// 이어진 지하 방 바닥에만 큐브 단서 프롭으로 배치하고, 방 진입 시 공간 이름을 표시한다.
    /// </summary>
    internal sealed class CaveExplorationView
    {
        private const float SpawnRadius = 26f;
        private const float DespawnRadius = 36f;
        private const float RoomEnterRadius = 5.5f;

        // 디렉터 요청 2026-12-15: 동굴 입구를 미니맵·화면 가장자리에 표시한다. PROVISIONAL(확정 아님): 가까운 3곳만.
        private const int MarkedMouthCount = 3;

        private readonly List<RoomNode> _nodes = new();
        private readonly List<MouthNode> _mouths = new();
        private Transform _parent;
        private SlotExplorer _explorer;

        private sealed class RoomNode
        {
            public CaveRoomThemeInfo Info;
            public int U;
            public int V;
            public int Feet;
            public Vector3 Ground;
            public GameObject PropRoot;

            /// <summary>지면 높이로 "맨 위 지면이 아님"을 확인했는가. 확인 전에는 열만 안다.</summary>
            public bool Resolved;
            public bool Dead;
        }

        private readonly struct MouthNode
        {
            public MouthNode(Vector3 ground, string label)
            {
                Ground = ground;
                Label = label;
            }

            public Vector3 Ground { get; }

            public string Label { get; }
        }

        public string CurrentRoomLabel { get; private set; } = string.Empty;

        /// <summary>이 면 위의 동굴 입구 중 플레이어에게 가까운 몇 곳을 표시 목록에 넣는다.</summary>
        public void CollectMarkers(MapMarkerBoard board, Vector3 playerPos)
        {
            if (_mouths.Count == 0)
            {
                return;
            }

            var picked = new bool[_mouths.Count];
            for (int n = 0; n < MarkedMouthCount && n < _mouths.Count; n++)
            {
                int best = -1;
                float bestDistance = float.MaxValue;
                for (int i = 0; i < _mouths.Count; i++)
                {
                    if (picked[i])
                    {
                        continue;
                    }

                    Vector3 away = _mouths[i].Ground - playerPos;
                    away.y = 0f;
                    if (away.sqrMagnitude < bestDistance)
                    {
                        bestDistance = away.sqrMagnitude;
                        best = i;
                    }
                }

                if (best < 0)
                {
                    break;
                }

                picked[best] = true;
                board.Add(_mouths[best].Ground, MapMarkerKind.Cave, _mouths[best].Label);
            }
        }

        // 이 면 바깥(지표) 근처에 입구가 있는 것만 모은다. 입구는 큐브 전체에 약 70곳이라 면마다 걸러야 한다.
        private void FindMouths(SlotExplorer explorer)
        {
            TerrainField terrain = explorer.Terrain;
            if (terrain == null)
            {
                return;
            }

            int colony = terrain.Caves.ColonyEntrances.Count;
            IReadOnlyList<Int3> entrances = terrain.CaveEntrances;
            int surfaceFloor = terrain.WorldSize - terrain.MaxRelief - 4;
            for (int i = 0; i < entrances.Count; i++)
            {
                if (explorer.TryLocateColumn(entrances[i], out int u, out int v, out int feet)
                    && (feet / DetailWorld.Refine) >= surfaceFloor)
                {
                    _mouths.Add(new MouthNode(explorer.ColumnPoint(u, v), i < colony ? "개미굴 입구" : "동굴 입구"));
                }
            }
        }

        public void EnterFace(SlotExplorer explorer, Transform parent, CaveRoomThemePlan plan)
        {
            ClearFace();
            _explorer = explorer;
            _parent = parent;
            if (explorer == null || plan == null)
            {
                return;
            }

            FindMouths(explorer);
            for (int i = 0; i < plan.RoomInfos.Count; i++)
            {
                CaveRoomThemeInfo info = plan.RoomInfos[i];
                Int3 floorCell = new(info.Room.Center.X, Mathf.Max(1, info.Room.Min.Y), info.Room.Center.Z);
                // 지면 높이를 읽으면 둘레 타일을 통째로 계산해 면 전체의 방을 한꺼번에 하면 20초 가까이 멈춘다. 열만 구해 두고 가까워지면 확인한다.
                if (explorer.TryLocateColumn(floorCell, out int u, out int v, out int feet))
                {
                    _nodes.Add(new RoomNode
                    {
                        Info = info,
                        U = u,
                        V = v,
                        Feet = feet,
                        Ground = explorer.ColumnPoint(u, v),
                    });
                }
            }
        }

        // 가까워진 방 하나가 맨 위 지면에 놓인 것이면(굴이 아님) 버린다. 프레임당 하나만 확인한다.
        private bool ResolveNode(RoomNode node)
        {
            if (node.Resolved)
            {
                return !node.Dead;
            }

            node.Resolved = true;
            Int3 floorCell = new(node.Info.Room.Center.X, Mathf.Max(1, node.Info.Room.Min.Y), node.Info.Room.Center.Z);
            if (!_explorer.TryLocate(floorCell, out int u, out int feet, out int v, out bool onTop) || onTop)
            {
                node.Dead = true;
                return false;
            }

            node.U = u;
            node.V = v;
            node.Feet = feet;
            node.Ground = _explorer.GroundPoint(u, feet, v);
            return true;
        }

        public void Tick(Vector3 playerPos)
        {
            CurrentRoomLabel = string.Empty;
            if (_explorer == null)
            {
                return;
            }

            float nearest = float.MaxValue;
            bool resolvedThisTick = false;
            for (int i = 0; i < _nodes.Count; i++)
            {
                RoomNode node = _nodes[i];
                if (node.Dead)
                {
                    continue;
                }

                if (!node.Resolved)
                {
                    Vector3 away = node.Ground - playerPos;
                    away.y = 0f;
                    if (away.magnitude > SpawnRadius || resolvedThisTick || !ResolveNode(node))
                    {
                        continue;
                    }

                    resolvedThisTick = true;
                }

                int? floor = _explorer.CaveFloorAt(node.U, node.V);
                bool visible = floor.HasValue && Mathf.Abs(floor.Value - node.Feet) <= 3;

                Vector3 flat = node.Ground - playerPos;
                flat.y = 0f;
                float dist = flat.magnitude;

                if (node.PropRoot == null)
                {
                    if (visible && dist <= SpawnRadius)
                    {
                        node.PropRoot = BuildRoomProps(node.Info, node.Ground);
                    }
                }
                else if (!visible || dist > DespawnRadius)
                {
                    Object.Destroy(node.PropRoot);
                    node.PropRoot = null;
                }

                if (visible && dist <= RoomEnterRadius && dist < nearest)
                {
                    nearest = dist;
                    CurrentRoomLabel = node.Info.Label;
                }
            }
        }

        public void ClearFace()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                if (_nodes[i].PropRoot != null)
                {
                    Object.Destroy(_nodes[i].PropRoot);
                }
            }

            _nodes.Clear();
            _mouths.Clear();
            _explorer = null;
            CurrentRoomLabel = string.Empty;
        }

        private GameObject BuildRoomProps(CaveRoomThemeInfo info, Vector3 ground)
        {
            var root = new GameObject($"CaveRoom_{info.Theme}_{info.RoomIndex}");
            root.transform.SetParent(_parent, false);
            root.transform.position = ground;

            switch (info.Theme)
            {
                case DungeonTheme.AntColony:
                    BuildAntColonyProps(root.transform, info.Room.Kind);
                    break;

                case DungeonTheme.AbandonedMine:
                    // 폐광: 각재 지지목 + 끊긴 광차 레일
                    AddCube(root.transform, new Vector3(-1.4f, 1.2f, 0f), new Vector3(0.35f, 2.4f, 0.35f), new Color(0.52f, 0.36f, 0.22f));
                    AddCube(root.transform, new Vector3(1.4f, 1.2f, 0f), new Vector3(0.35f, 2.4f, 0.35f), new Color(0.52f, 0.36f, 0.22f));
                    AddCube(root.transform, new Vector3(0f, 2.3f, 0f), new Vector3(3.2f, 0.3f, 0.35f), new Color(0.52f, 0.36f, 0.22f));
                    AddCube(root.transform, new Vector3(-0.5f, 0.08f, 0f), new Vector3(0.14f, 0.12f, 3.6f), new Color(0.52f, 0.56f, 0.62f));
                    AddCube(root.transform, new Vector3(0.5f, 0.08f, 0f), new Vector3(0.14f, 0.12f, 3.6f), new Color(0.52f, 0.56f, 0.62f));
                    break;

                case DungeonTheme.ArchiveRuins:
                    // 기록의 유적: 일정 간격 석판 + 조각상
                    AddCube(root.transform, new Vector3(0f, 0.06f, -1.2f), new Vector3(2.4f, 0.12f, 1.0f), new Color(0.76f, 0.74f, 0.70f));
                    AddCube(root.transform, new Vector3(0f, 0.06f, 1.2f), new Vector3(2.4f, 0.12f, 1.0f), new Color(0.76f, 0.74f, 0.70f));
                    AddCube(root.transform, new Vector3(0f, 1.1f, 0f), new Vector3(0.9f, 2.2f, 0.9f), new Color(0.84f, 0.82f, 0.78f));
                    break;

                case DungeonTheme.UndergroundCemetery:
                    // 지하 공동묘지: 같은 방향을 향한 낮은 묘비 줄
                    for (int k = -1; k <= 1; k++)
                    {
                        AddCube(root.transform, new Vector3(k * 1.4f, 0.55f, 0.8f), new Vector3(0.55f, 1.1f, 0.25f), new Color(0.62f, 0.64f, 0.68f));
                    }

                    break;

                case DungeonTheme.CoreAntechamber:
                    // 코어 전실: 6색 석주
                    for (int k = 0; k < 4; k++)
                    {
                        float ang = k * (Mathf.PI * 0.5f);
                        AddCube(root.transform, new Vector3(Mathf.Cos(ang) * 2.2f, 1.2f, Mathf.Sin(ang) * 2.2f), new Vector3(0.45f, 2.4f, 0.45f), new Color(0.96f, 0.82f, 0.34f));
                    }

                    break;

                default: // RootCave: 풀뿌리 기둥
                    AddCube(root.transform, new Vector3(-1.2f, 1.4f, -0.6f), new Vector3(0.3f, 2.8f, 0.3f), new Color(0.46f, 0.36f, 0.24f));
                    AddCube(root.transform, new Vector3(1.1f, 1.3f, 0.9f), new Vector3(0.3f, 2.6f, 0.3f), new Color(0.46f, 0.36f, 0.24f));
                    break;
            }

            return root;
        }

        private void BuildAntColonyProps(Transform parent, CaveRoomKind kind)
        {
            switch (kind)
            {
                case CaveRoomKind.FoodStore:
                    // 식량 창고: 노란 곡물 낟알 더미
                    AddCube(parent, new Vector3(-0.7f, 0.35f, 0f), new Vector3(1.1f, 0.7f, 1.1f), new Color(0.92f, 0.78f, 0.30f));
                    AddCube(parent, new Vector3(0.6f, 0.25f, 0.4f), new Vector3(0.8f, 0.5f, 0.8f), new Color(0.88f, 0.72f, 0.26f));
                    break;

                case CaveRoomKind.Nursery:
                    // 육아방: 하얀 둥근 벽감/알 뭉치
                    AddCube(parent, new Vector3(-0.5f, 0.28f, -0.3f), new Vector3(0.55f, 0.55f, 0.55f), new Color(0.96f, 0.94f, 0.88f));
                    AddCube(parent, new Vector3(0.5f, 0.28f, 0.3f), new Vector3(0.55f, 0.55f, 0.55f), new Color(0.96f, 0.94f, 0.88f));
                    break;

                case CaveRoomKind.Waste:
                    // 쓰레기 방: 어두운 껍질 무더기
                    AddCube(parent, new Vector3(0f, 0.3f, 0f), new Vector3(1.5f, 0.6f, 1.2f), new Color(0.36f, 0.28f, 0.22f));
                    break;

                case CaveRoomKind.Queen:
                    // 여왕방: 높은 중앙 보좌
                    AddCube(parent, new Vector3(0f, 0.65f, 0f), new Vector3(2.2f, 1.3f, 2.2f), new Color(0.64f, 0.42f, 0.56f));
                    break;
            }
        }

        private void AddCube(Transform parent, Vector3 localPos, Vector3 scale, Color color)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = localPos;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = PropSurfaceMaterial.Create(color, PropSurfaceMaterial.PrimitiveEdgeLine);
        }
    }
}
