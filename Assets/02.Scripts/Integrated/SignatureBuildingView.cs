using System.Collections.Generic;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 9군계 시그니처 건물(풍차 마을, 수관 다리집, 이글루 숙영지, 유빙 나루, 현무암 제련소, 말뚝 어촌, 대상 우물역, 공명 종탑, 포자 건조장)의
    /// 탐험 뷰 복셀 구조물(모형은 <c>SignatureBuildingView.Models.cs</c>). 가까이 가면 건물 이름을 알린다.
    /// </summary>
    internal sealed partial class SignatureBuildingView
    {
        private const float DiscoverRadius = 8.5f;

        private readonly List<BuildingNode> _nodes = new();
        private Transform _parent;

        public sealed class BuildingNode
        {
            public SignatureBuildingSpot Spot;
            public Vector3 Ground;
            public GameObject Root;
        }

        public string NearbyBuildingName { get; private set; } = string.Empty;

        private int _enterCursor;

        public void EnterFace(SlotExplorer explorer, Transform parent, SignatureBuildingPlan plan)
        {
            BeginEnter(parent);
            StepEnter(explorer, plan, 0f);
        }

        /// <summary>면 진입 첫 단계. 건물은 <see cref="StepEnter"/> 가 시간 한도 안에서 하나씩 세운다.</summary>
        public void BeginEnter(Transform parent)
        {
            ClearFace();
            _parent = parent;
            _enterCursor = 0;
        }

        /// <summary>건물을 시간 한도(ms) 안에서 이어 세운다. 한도가 0 이하면 끝까지 한다.</summary>
        /// <returns>모두 끝났으면 true.</returns>
        public bool StepEnter(SlotExplorer explorer, SignatureBuildingPlan plan, float maxMilliseconds)
        {
            if (explorer == null || plan == null)
            {
                return true;
            }

            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            long limit = (long)(maxMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            while (_enterCursor < plan.Buildings.Count)
            {
                SignatureBuildingSpot spot = plan.Buildings[_enterCursor];
                _enterCursor++;
                if (explorer.TryLocate(spot.SourceCell, out int u, out int feet, out int v, out bool onTop) && onTop)
                {
                    Vector3 ground = explorer.GroundPoint(u, feet, v);
                    GameObject root = BuildStructure(spot, ground, explorer.ViewRotation);
                    _nodes.Add(new BuildingNode { Spot = spot, Ground = ground, Root = root });
                }

                if (limit > 0 && System.Diagnostics.Stopwatch.GetTimestamp() - start >= limit)
                {
                    break;
                }
            }

            return _enterCursor >= plan.Buildings.Count;
        }

        public void Tick(Vector3 playerPos, float deltaTime)
        {
            NearbyBuildingName = string.Empty;
            float nearest = float.MaxValue;
            for (int i = 0; i < _nodes.Count; i++)
            {
                BuildingNode node = _nodes[i];
                if (node.Spot.Biome == BiomeKind.Grass && node.Root != null)
                {
                    Transform blades = node.Root.transform.Find("WindmillBlades");
                    if (blades != null)
                    {
                        blades.Rotate(0f, 0f, 45f * deltaTime, Space.Self);
                    }
                }

                Vector3 flat = node.Ground - playerPos;
                flat.y = 0f;
                float dist = flat.magnitude;
                if (dist <= DiscoverRadius && dist < nearest)
                {
                    nearest = dist;
                    NearbyBuildingName = SignatureBuildingPlan.DisplayName(node.Spot.Biome);
                }
            }
        }

        /// <summary>이 면의 시그니처 건물을 표시 목록에 넣는다.</summary>
        public void CollectMarkers(MapMarkerBoard board)
        {
            foreach (BuildingNode node in _nodes)
            {
                board.Add(node.Ground, MapMarkerKind.Signature, SignatureBuildingPlan.DisplayName(node.Spot.Biome));
            }
        }

        public void ClearFace()
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                if (_nodes[i].Root != null)
                {
                    Object.Destroy(_nodes[i].Root);
                }
            }

            _nodes.Clear();
            NearbyBuildingName = string.Empty;
        }
    }
}
