using System.Collections.Generic;
using CUBE.CombatView;
using CUBE.Loot;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 지금 보는 면에 놓인 상자들. <see cref="ChestPlanner"/> 가 정한 원본 칸을 현재 배치·면 기준 좌표로 옮겨 두고,
    /// 플레이어 가까이에 있는 것만 <see cref="ChestActor"/> 로 만든다. 지상 상자는 늘 보이고, 던전 상자는 그 방 바닥까지 이어진 굴 안에 있을 때만 보인다
    /// (스프라이트는 지형 깊이를 무시하고 그려져 땅속 상자가 비쳐 보이는 것을 막는다).
    /// </summary>
    internal sealed class ChestField
    {
        // PROVISIONAL(확정 아님): 상자를 실제로 만드는 거리·지우는 거리(블록), 열 수 있는 거리와 높이 차.
        private const float SpawnDistance = 36f;
        private const float DespawnDistance = 48f;
        private const float Reach = 1.4f;
        private const float ReachHeight = 1.5f;
        private const int FloorTolerance = 1;

        private readonly List<Entry> _entries = new();
        private Transform _parent;
        private Texture2D _sheet;
        private ChestOpener _opener;
        private SlotExplorer _explorer;
        private bool _active;
        private IReadOnlyList<ChestSpot> _enterPlan;
        private int _enterIndex;

        // 높이를 아직 읽지 않은 상자(열만 안다). 플레이어 가까이 올 때 높이를 읽어 Entry 로 바꾼다.
        // 지면 높이 필터가 타일(32x32 열 + 둘레)마다 50~250ms 걸려, 면 전체의 상자 195개를 진입 때 다 읽으면 몇 초 멈춘다.
        // PROVISIONAL(확정 아님): 높이를 읽는 거리(열), 프레임당 시간 한도(ms).
        private const float LocateDistance = 80f;
        private const float LocateMilliseconds = 3f;
        private readonly List<PendingSpot> _pending = new();

        private struct PendingSpot
        {
            public ChestSpot Spot;
            public int U;
            public int V;
        }

        /// <summary>한 상자: 원본 자리, 현재 면 위 세밀한 열·발 높이, 화면 개체.</summary>
        public sealed class Entry
        {
            public ChestSpot Spot;
            public int U;
            public int V;
            public int Feet;
            public bool OnTop;
            public ChestActor Actor;
            public Vector3 Ground;

            /// <summary>이 상자만의 추첨. null 이면 면 전체가 같이 쓰는 추첨이다.</summary>
            public ChestOpener Opener;
        }

        /// <summary>손이 닿는 가장 가까운 닫힌 상자(없으면 null).</summary>
        public Entry Reachable { get; private set; }

        /// <summary>면에 들어설 때 한 번: 계획을 현재 면 좌표로 옮긴다.</summary>
        public void Enter(SlotExplorer explorer, Transform parent, Texture2D sheet, IReadOnlyList<ChestSpot> plan, ChestOpener opener)
        {
            BeginEnter(explorer, parent, sheet, plan, opener);
            StepEnter(0f);
        }

        /// <summary>
        /// <see cref="Enter"/> 를 여러 프레임에 나누는 시작. 계획을 면 좌표로 옮기는 일은 지형을 처음 읽어 상자가 많으면 약 100ms 걸린다.
        /// <see cref="StepEnter"/> 가 true 를 돌려줄 때까지 불러야 하며, 그때까지 이 필드는 움직이지 않는다.
        /// </summary>
        public void BeginEnter(SlotExplorer explorer, Transform parent, Texture2D sheet, IReadOnlyList<ChestSpot> plan, ChestOpener opener)
        {
            Clear();
            _explorer = explorer;
            _parent = parent;
            _sheet = sheet;
            _opener = opener;
            _enterPlan = plan;
            _enterIndex = 0;
        }

        /// <summary>시작한 <see cref="BeginEnter"/> 를 시간 한도 안에서 이어 한다. 끝나면 true.</summary>
        /// <param name="maxMilliseconds">이번 호출의 한도(ms). 0 이하면 끝까지 한다.</param>
        public bool StepEnter(float maxMilliseconds)
        {
            if (_enterPlan == null)
            {
                return true;
            }

            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            long limit = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            while (_enterIndex < _enterPlan.Count)
            {
                ChestSpot spot = _enterPlan[_enterIndex++];
                if (_explorer.TryLocateColumn(spot.SourceCell, out int u, out int v))
                {
                    _pending.Add(new PendingSpot { Spot = spot, U = u, V = v });
                }

                if (limit > 0 && System.Diagnostics.Stopwatch.GetTimestamp() - start >= limit)
                {
                    break;
                }
            }

            if (_enterIndex < _enterPlan.Count)
            {
                return false;
            }

            _enterPlan = null;
            _active = _explorer != null;
            return true;
        }

        /// <summary>지형 없는 평지에서 쓴다. 상자는 <see cref="AddAt"/> 으로 직접 놓는다.</summary>
        public void EnterFlatArena(Transform parent, Texture2D sheet)
        {
            Clear();
            _parent = parent;
            _sheet = sheet;
            _active = true;
        }

        /// <summary>정한 자리에 상자 하나를 놓는다. 열기·연출은 탐험의 상자와 같다.</summary>
        public void AddAt(ChestSpot spot, Vector3 ground, ChestOpener opener)
        {
            _entries.Add(new Entry { Spot = spot, Ground = ground, OnTop = true, Opener = opener });
        }

        /// <summary>이 상자를 열 때 쓰는 추첨.</summary>
        public ChestOpener OpenerOf(Entry entry) => entry.Opener ?? _opener;

        public void Clear()
        {
            foreach (Entry entry in _entries)
            {
                Despawn(entry);
            }

            _entries.Clear();
            _pending.Clear();
            Reachable = null;
            _explorer = null;
            _active = false;
            _enterPlan = null;
        }

        /// <summary>한 프레임: 가까운 상자를 만들고 먼 것은 지운다. <paramref name="playerGround"/> 는 플레이어 발 위치.</summary>
        public void Tick(float deltaTime, Camera camera, Vector3 playerGround, bool playerDead)
        {
            Reachable = null;
            if (!_active)
            {
                return;
            }

            // 서 있는 면의 위쪽 축 기준으로 잰다. 윗면이 아닌 면에서는 월드 y 가 높이가 아니라 면 위의 좌표라서, y 를 지우면 거리·높이 차가 틀린다.
            LocateNearby();
            Vector3 up = _explorer != null ? _explorer.SurfaceNormal : Vector3.up;
            up = up.sqrMagnitude > 0.001f ? up.normalized : Vector3.up;
            float nearest = float.MaxValue;
            foreach (Entry entry in _entries)
            {
                if (_explorer != null && entry.Ground == Vector3.zero)
                {
                    entry.Ground = _explorer.GroundPoint(entry.U, entry.Feet, entry.V);
                }

                Vector3 offset = entry.Ground - playerGround;
                float distance = Vector3.ProjectOnPlane(offset, up).magnitude;
                float heightDiff = Mathf.Abs(Vector3.Dot(offset, up));
                bool visible = IsVisible(entry);
                if (entry.Actor == null)
                {
                    if (visible && distance <= SpawnDistance)
                    {
                        Spawn(entry);
                    }
                }
                else if (!visible || distance > DespawnDistance)
                {
                    Despawn(entry);
                }

                if (entry.Actor == null)
                {
                    continue;
                }

                entry.Actor.Render(deltaTime, camera);
                if (!playerDead && !entry.Actor.IsOpen && distance <= Reach
                    && heightDiff <= ReachHeight && distance < nearest)
                {
                    nearest = distance;
                    Reachable = entry;
                }
            }
        }

        // 플레이어 가까이 온 대기 상자의 높이를 읽어 Entry 로 만든다. 가까운 곳은 충돌·지면 때문에 이미 타일이 계산돼 있어 싸다.
        private void LocateNearby()
        {
            if (_explorer == null || _pending.Count == 0)
            {
                return;
            }

            Vector2 player = _explorer.PlayerColumn;
            float limitSquared = LocateDistance * LocateDistance;
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            long limit = (long)(LocateMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                PendingSpot pending = _pending[i];
                float du = pending.U - player.x;
                float dv = pending.V - player.y;
                if ((du * du) + (dv * dv) > limitSquared)
                {
                    continue;
                }

                _pending.RemoveAt(i);
                if (_explorer.TryLocate(pending.Spot.SourceCell, out int u, out int feet, out int v, out bool onTop))
                {
                    _entries.Add(new Entry { Spot = pending.Spot, U = u, V = v, Feet = feet, OnTop = onTop });
                }

                if (System.Diagnostics.Stopwatch.GetTimestamp() - start >= limit)
                {
                    break;
                }
            }
        }

        private bool IsVisible(Entry entry)
        {
            if (_explorer == null || (entry.Spot.Place == ChestPlace.Surface && entry.OnTop))
            {
                return true;
            }

            int? floor = _explorer.CaveFloorAt(entry.U, entry.V);
            return floor.HasValue && Mathf.Abs(floor.Value - entry.Feet) <= FloorTolerance;
        }

        private void Spawn(Entry entry)
        {
            var actor = new GameObject($"Chest {entry.Spot.Id}").AddComponent<ChestActor>();
            actor.transform.SetParent(_parent, false);
            Texture2D biomeSheet = Resources.Load<Texture2D>($"Chest/chest_{entry.Spot.BiomeId}");
            actor.Configure(biomeSheet != null ? biomeSheet : _sheet);
            actor.Place(entry.Ground, OpenerOf(entry).IsOpened(entry.Spot.Id));
            entry.Actor = actor;
        }

        private static void Despawn(Entry entry)
        {
            if (entry.Actor != null)
            {
                Object.Destroy(entry.Actor.gameObject);
                entry.Actor = null;
            }
        }
    }
}
