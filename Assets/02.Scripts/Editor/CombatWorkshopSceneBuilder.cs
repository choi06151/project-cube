using System.Collections.Generic;
using CUBE.Workshop;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CUBE.EditorTools
{
    /// <summary>
    /// <c>Assets/01.Scenes/CombatWorkshop.unity</c>(전투 작업장)을 처음 한 번 만든다.
    /// 이미 있으면 디렉터가 옮긴 지점과 시작 조건을 지우지 않도록 열기만 한다.
    /// </summary>
    public static class CombatWorkshopSceneBuilder
    {
        private const string ScenePath = "Assets/01.Scenes/CombatWorkshop.unity";
        private const string FloorMaterialPath = "Assets/01.Scenes/CombatWorkshopFloor.mat";
        private const string BlockMaterialPath = "Assets/01.Scenes/CombatWorkshopBlocks.mat";

        // PROVISIONAL(확정 아님): 전투 공간 한 변(월드 단위). 적이 움직이는 범위(반경 9)와 대시 거리(7)를 담는다.
        private const float ArenaSize = 40f;

        [MenuItem("CUBE/Open Combat Workshop")]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            else
            {
                Build();
            }

            FramePoints();
        }

        /// <summary>작업장 씬에 벽·기둥·턱 기본 배치를 더한다. 이미 있으면 디렉터가 고친 배치를 지우지 않도록 선택만 한다.</summary>
        [MenuItem("CUBE/Add Workshop Walls")]
        public static void AddBlocks()
        {
            CombatWorkshop workshop = Object.FindFirstObjectByType<CombatWorkshop>();
            if (workshop == null)
            {
                Debug.LogWarning("[CombatWorkshop] 먼저 CUBE/Open Combat Workshop 으로 작업장 씬을 연다.");
                return;
            }

            if (workshop.HasBlockRoot)
            {
                Debug.Log("[CombatWorkshop] 벽·기둥·턱이 이미 있다.");
                return;
            }

            CreateBlocks(workshop);
            EditorUtility.SetDirty(workshop);
            EditorSceneManager.MarkSceneDirty(workshop.gameObject.scene);
        }

        // 2D 모드의 Scene 뷰에서는 지점이 한 줄로 겹쳐 보이므로 비스듬히 내려다보게 맞춘다.
        private static void FramePoints()
        {
            SceneView view = SceneView.lastActiveSceneView;
            CombatWorkshop workshop = Object.FindFirstObjectByType<CombatWorkshop>();
            if (view == null || workshop == null)
            {
                return;
            }

            view.in2DMode = false;
            view.LookAt(new Vector3(2f, 0f, 2f), Quaternion.Euler(50f, 45f, 0f), 12f, false, true);
            Selection.activeGameObject = workshop.gameObject;
        }

        private static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            CreateLight();

            var root = new GameObject("CombatWorkshop");
            CombatWorkshop workshop = root.AddComponent<CombatWorkshop>();
            Renderer floor = CreateFloor(root.transform);

            var points = new GameObject("Points (Scene 뷰에서 옮기기)").transform;
            points.SetParent(root.transform, false);
            Transform start = Marker(points, "PlayerStart", WorkshopMarkerKind.PlayerStart, Vector3.zero);
            Transform drop = Marker(points, "ItemDrop", WorkshopMarkerKind.ItemDrop, new Vector3(-2f, 0f, -1.2f));
            var spawns = new List<Transform>
            {
                Marker(points, "EnemySpawn_A", WorkshopMarkerKind.EnemySpawn, new Vector3(4.5f, 0f, 4.5f)),
                Marker(points, "EnemySpawn_B", WorkshopMarkerKind.EnemySpawn, new Vector3(7f, 0f, -3f)),
                Marker(points, "EnemySpawn_C", WorkshopMarkerKind.EnemySpawn, new Vector3(-3f, 0f, 7f)),
            };
            CreateBlocks(workshop);
            workshop.Configure(floor, start, drop, spawns, new List<WorkshopEnemyGroup> { new("field_mouse", 6, 0) });

            // 통합 전투 장면과 같은 그림(IntegratedCombatSceneBuilder 와 같은 경로).
            workshop.ConfigureArt(
                AssetDatabase.LoadAssetAtPath<Texture2D>(SlimeCombatSceneBuilder.SheetPath),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/slime_shadow.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/arrow_head.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/arrow_shaft.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Flower/seed.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/03.Art/Weapons/weapon_branch.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Weapons/swing_arc.png"));

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);
            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[CombatWorkshop] 씬 저장 {(saved ? "성공" : "실패")}: {ScenePath}");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 200f;
            camera.fieldOfView = 30f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.55f, 0.63f, 0.67f);
            cameraObject.transform.rotation = Quaternion.Euler(30f, 45f, 0f);
            cameraObject.transform.position = cameraObject.transform.rotation * (Vector3.back * 24f);
            cameraObject.AddComponent<AudioListener>();
            camera.GetUniversalAdditionalCameraData().SetRenderer(SlimeCombatSceneBuilder.FindRenderer3DIndex());
        }

        private static void CreateLight()
        {
            Light light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static Renderer CreateFloor(Transform parent)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "ArenaFloor (크기 = 전투 공간)";
            Object.DestroyImmediate(floor.GetComponent<Collider>());
            floor.transform.SetParent(parent, false);
            floor.transform.localScale = new Vector3(ArenaSize, 1f, ArenaSize);
            floor.transform.localPosition = new Vector3(0f, -0.5f, 0f);

            // 편집 중에만 보이는 바닥색. Play 하면 탐험 초원 재질로 바뀐다.
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.42f, 0.5f, 0.3f) };
            AssetDatabase.CreateAsset(material, FloorMaterialPath);
            Renderer renderer = floor.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }

        // PROVISIONAL(확정 아님): 시작점·스폰 지점을 비운 시험 배치. 높이가 다른 상자를 겹쳐 반듯한 도형으로 보이지 않게 한다.
        private static void CreateBlocks(CombatWorkshop workshop)
        {
            var root = new GameObject("Blocks (벽·기둥·턱, Scene 뷰에서 옮기기)").transform;
            root.SetParent(workshop.transform, false);
            var material = AssetDatabase.LoadAssetAtPath<Material>(BlockMaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.5f, 0.42f, 0.32f) };
                AssetDatabase.CreateAsset(material, BlockMaterialPath);
            }

            // ㄱ자 벽: 적을 몰아넣고 구석에서 튕긴다.
            Box(root, material, "CornerWall", 2f, 10f, 8.5f, 9.5f, 2f);
            Box(root, material, "CornerWall", 9f, 10f, 1.5f, 9.5f, 2f);
            Box(root, material, "CornerWall", 7.5f, 10f, 8f, 10.5f, 2.5f);
            Box(root, material, "CornerWall", 3f, 5f, 9f, 10f, 2.5f);
            Box(root, material, "CornerWall", 9.5f, 10.5f, 3f, 5f, 2.5f);
            Box(root, material, "CornerWall", 1.5f, 2.5f, 8.5f, 9.5f, 1f);
            Box(root, material, "CornerWall", 8.5f, 9.5f, 1f, 2f, 1f);

            // 기둥: 엄폐와 도탄.
            Box(root, material, "Pillar_A", -4.5f, -3f, 2.5f, 4f, 2f);
            Box(root, material, "Pillar_A", -5f, -4f, 3f, 3.5f, 1f);
            Box(root, material, "Pillar_B", 3.5f, 4.5f, -2.5f, -1f, 2f);
            Box(root, material, "Pillar_B", 4f, 5f, -2f, -1.5f, 1.5f);
            Box(root, material, "Pillar_C", -8.5f, -7f, 6f, 7f, 2.5f);

            // 계단 턱: 0.5 씩은 걸어 오르고 1 은 뛰어오른다.
            Box(root, material, "Ledge", -10f, -5f, -8.5f, -3f, 0.5f);
            Box(root, material, "Ledge", -9f, -5f, -7f, -3f, 1f);
            Box(root, material, "Ledge", -8f, -5f, -6f, -3f, 1.5f);
            Box(root, material, "Ledge", -7f, -5.5f, -3f, -2.5f, 1f);
            Box(root, material, "Ledge", -10.5f, -10f, -7f, -5f, 0.5f);

            // 걸어서는 못 오르는 높은 단.
            Box(root, material, "HighLedge", 1f, 4.5f, -10f, -7f, 1f);
            Box(root, material, "HighLedge", 1.5f, 4f, -10.5f, -8f, 1.5f);
            Box(root, material, "HighLedge", 4f, 5f, -9.5f, -8f, 0.5f);
            workshop.ConfigureBlocks(root);
        }

        private static void Box(Transform parent, Material material, string name, float minX, float maxX, float minZ, float maxZ, float top)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            Object.DestroyImmediate(box.GetComponent<Collider>());
            box.transform.SetParent(parent, false);
            box.transform.localScale = new Vector3(maxX - minX, top, maxZ - minZ);
            box.transform.localPosition = new Vector3((minX + maxX) / 2f, top / 2f, (minZ + maxZ) / 2f);
            box.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Transform Marker(Transform parent, string name, WorkshopMarkerKind kind, Vector3 position)
        {
            WorkshopMarker marker = new GameObject(name).AddComponent<WorkshopMarker>();
            marker.Kind = kind;
            marker.transform.SetParent(parent, false);
            marker.transform.localPosition = position;
            return marker.transform;
        }
    }
}
