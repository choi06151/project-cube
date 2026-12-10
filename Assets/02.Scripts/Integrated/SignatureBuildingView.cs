using System.Collections.Generic;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 9군계 시그니처 건물(풍차 마을, 수관 다리집, 이글루 숙영지, 유빙 나루, 현무암 제련소, 말뚝 어촌, 대상 우물역, 공명 종탑, 포자 건조장)의
    /// 탐험 뷰 큐브 조합 구조물. 가까이 가면 건물 이름을 알린다.
    /// </summary>
    internal sealed class SignatureBuildingView
    {
        private const float DiscoverRadius = 8.5f;

        private readonly List<BuildingNode> _nodes = new();
        private Transform _parent;
        private Shader _litShader;

        public sealed class BuildingNode
        {
            public SignatureBuildingSpot Spot;
            public Vector3 Ground;
            public GameObject Root;
        }

        public string NearbyBuildingName { get; private set; } = string.Empty;

        public void EnterFace(SlotExplorer explorer, Transform parent, SignatureBuildingPlan plan)
        {
            ClearFace();
            _parent = parent;
            _litShader ??= Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (explorer == null || plan == null)
            {
                return;
            }

            for (int i = 0; i < plan.Buildings.Count; i++)
            {
                SignatureBuildingSpot spot = plan.Buildings[i];
                if (explorer.TryLocate(spot.SourceCell, out int u, out int feet, out int v, out bool onTop) && onTop)
                {
                    Vector3 ground = explorer.GroundPoint(u, feet, v);
                    GameObject root = BuildStructure(spot, ground);
                    _nodes.Add(new BuildingNode { Spot = spot, Ground = ground, Root = root });
                }
            }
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

        private GameObject BuildStructure(SignatureBuildingSpot spot, Vector3 ground)
        {
            var root = new GameObject($"Signature_{spot.Biome}");
            root.transform.SetParent(_parent, false);
            root.transform.position = ground;
            Color accent = BiomePalette.AccentOf(spot.Biome);
            Color wood = new(0.55f, 0.39f, 0.25f);
            Color stone = new(0.58f, 0.58f, 0.62f);

            switch (spot.Biome)
            {
                case BiomeKind.Grass: // 풍차 마을
                    AddPart(root.transform, "Tower", new Vector3(0f, 2.2f, 0f), new Vector3(1.8f, 4.4f, 1.8f), new Color(0.86f, 0.80f, 0.66f));
                    AddPart(root.transform, "Roof", new Vector3(0f, 4.7f, 0f), new Vector3(2.2f, 0.8f, 2.2f), new Color(0.76f, 0.56f, 0.32f));
                    var blades = new GameObject("WindmillBlades").transform;
                    blades.SetParent(root.transform, false);
                    blades.localPosition = new Vector3(0f, 3.6f, -1.0f);
                    AddPart(blades, "BladeH", Vector3.zero, new Vector3(4.2f, 0.35f, 0.15f), wood);
                    AddPart(blades, "BladeV", Vector3.zero, new Vector3(0.35f, 4.2f, 0.15f), wood);
                    AddPart(root.transform, "CottageA", new Vector3(-3.2f, 0.9f, 1.4f), new Vector3(1.8f, 1.8f, 1.8f), new Color(0.88f, 0.82f, 0.68f));
                    AddPart(root.transform, "CottageB", new Vector3(3.2f, 0.9f, 1.2f), new Vector3(1.6f, 1.6f, 1.6f), new Color(0.88f, 0.82f, 0.68f));
                    break;

                case BiomeKind.Forest: // 수관 다리집
                    AddPart(root.transform, "TrunkA", new Vector3(-2.6f, 2.5f, 0f), new Vector3(1.1f, 5.0f, 1.1f), wood);
                    AddPart(root.transform, "TrunkB", new Vector3(2.6f, 2.5f, 0f), new Vector3(1.1f, 5.0f, 1.1f), wood);
                    AddPart(root.transform, "HouseA", new Vector3(-2.6f, 4.2f, 0f), new Vector3(2.4f, 1.8f, 2.4f), accent);
                    AddPart(root.transform, "HouseB", new Vector3(2.6f, 4.2f, 0f), new Vector3(2.4f, 1.8f, 2.4f), accent);
                    AddPart(root.transform, "Bridge", new Vector3(0f, 3.6f, 0f), new Vector3(4.4f, 0.25f, 1.1f), new Color(0.68f, 0.52f, 0.34f));
                    break;

                case BiomeKind.Snow: // 이글루 숙영지
                    AddPart(root.transform, "BigDome", new Vector3(0f, 1.2f, 0f), new Vector3(3.4f, 2.2f, 3.4f), new Color(0.92f, 0.95f, 1.0f));
                    AddPart(root.transform, "SmallDome", new Vector3(-3.0f, 0.8f, 1.5f), new Vector3(2.0f, 1.5f, 2.0f), new Color(0.90f, 0.94f, 0.99f));
                    AddPart(root.transform, "Pole", new Vector3(2.4f, 1.8f, -1.6f), new Vector3(0.2f, 3.6f, 0.2f), wood);
                    break;

                case BiomeKind.Ice: // 유빙 나루
                    AddPart(root.transform, "HallA", new Vector3(-2.8f, 1.1f, 0f), new Vector3(2.2f, 2.2f, 2.2f), new Color(0.72f, 0.88f, 0.98f));
                    AddPart(root.transform, "HallB", new Vector3(2.8f, 1.1f, 0f), new Vector3(2.2f, 2.2f, 2.2f), new Color(0.72f, 0.88f, 0.98f));
                    AddPart(root.transform, "Ferry", new Vector3(0f, 0.35f, -1.8f), new Vector3(2.6f, 0.5f, 1.4f), wood);
                    break;

                case BiomeKind.Volcano: // 현무암 제련소
                    AddPart(root.transform, "Base", new Vector3(0f, 1.0f, 0f), new Vector3(4.2f, 2.0f, 3.2f), new Color(0.22f, 0.20f, 0.24f));
                    AddPart(root.transform, "ChimneyL", new Vector3(-1.2f, 3.2f, 0f), new Vector3(0.9f, 3.4f, 0.9f), new Color(0.18f, 0.16f, 0.20f));
                    AddPart(root.transform, "ChimneyR", new Vector3(1.2f, 3.2f, 0f), new Vector3(0.9f, 3.4f, 0.9f), new Color(0.18f, 0.16f, 0.20f));
                    AddPart(root.transform, "LavaTrough", new Vector3(0f, 0.25f, -2.2f), new Vector3(1.2f, 0.2f, 2.6f), new Color(1.0f, 0.45f, 0.12f));
                    break;

                case BiomeKind.Lake: // 말뚝 어촌
                    AddPart(root.transform, "StiltA", new Vector3(-1.8f, 1.0f, 0f), new Vector3(0.35f, 2.0f, 0.35f), wood);
                    AddPart(root.transform, "StiltB", new Vector3(1.8f, 1.0f, 0f), new Vector3(0.35f, 2.0f, 0.35f), wood);
                    AddPart(root.transform, "Shack", new Vector3(0f, 2.6f, 0f), new Vector3(3.4f, 1.8f, 2.4f), new Color(0.64f, 0.50f, 0.36f));
                    AddPart(root.transform, "NetRack", new Vector3(3.0f, 1.8f, -1.0f), new Vector3(0.3f, 3.6f, 2.4f), new Color(0.42f, 0.72f, 0.80f));
                    break;

                case BiomeKind.Desert: // 대상 우물역
                    AddPart(root.transform, "WallBack", new Vector3(0f, 1.2f, 2.0f), new Vector3(4.6f, 2.4f, 0.6f), new Color(0.84f, 0.66f, 0.44f));
                    AddPart(root.transform, "Well", new Vector3(0f, 0.6f, 0f), new Vector3(1.6f, 1.2f, 1.6f), stone);
                    AddPart(root.transform, "Awning", new Vector3(0f, 2.6f, -1.2f), new Vector3(4.2f, 0.2f, 2.8f), new Color(0.94f, 0.82f, 0.56f));
                    break;

                case BiomeKind.Crystal: // 공명 종탑
                    AddPart(root.transform, "TowerBase", new Vector3(0f, 2.6f, 0f), new Vector3(2.2f, 5.2f, 2.2f), new Color(0.76f, 0.74f, 0.84f));
                    AddPart(root.transform, "BellLarge", new Vector3(0f, 3.8f, -1.2f), new Vector3(0.8f, 1.2f, 0.8f), new Color(0.74f, 0.52f, 0.98f));
                    AddPart(root.transform, "BellSmall", new Vector3(1.1f, 2.6f, -1.0f), new Vector3(0.5f, 0.8f, 0.5f), new Color(0.84f, 0.68f, 1.0f));
                    break;

                case BiomeKind.Mushroom: // 포자 건조장
                    AddPart(root.transform, "Stem", new Vector3(0f, 1.6f, 0f), new Vector3(1.4f, 3.2f, 1.4f), new Color(0.90f, 0.86f, 0.78f));
                    AddPart(root.transform, "BigCap", new Vector3(0f, 3.6f, 0f), new Vector3(4.8f, 1.2f, 4.8f), new Color(0.68f, 0.36f, 0.70f));
                    AddPart(root.transform, "Rack", new Vector3(-2.4f, 0.9f, -1.6f), new Vector3(1.8f, 1.8f, 0.6f), wood);
                    break;
            }

            return root;
        }

        private void AddPart(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = localPos;
            cube.transform.localScale = scale;
            var mat = new Material(_litShader);
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            cube.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }
}
