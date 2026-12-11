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
            workshop.Configure(floor, start, drop, spawns, new List<WorkshopEnemyGroup> { new("bison", 1, 0) });

            // 통합 전투 장면과 같은 그림(IntegratedCombatSceneBuilder 와 같은 경로).
            workshop.ConfigureArt(
                AssetDatabase.LoadAssetAtPath<Texture2D>(SlimeCombatSceneBuilder.SheetPath),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/slime_shadow.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/arrow_head.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/arrow_shaft.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Flower/seed.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/03.Art/Weapons/weapon_branch.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Weapons/weapon_branch_swing.png"),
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
