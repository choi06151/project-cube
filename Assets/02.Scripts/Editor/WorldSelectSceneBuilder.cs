using CUBE.WorldSelect;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CUBE.EditorTools
{
    /// <summary>
    /// <c>Assets/01.Scenes/WorldSelectScene.unity</c> 를 만든다. 열려 있는 다른 씬은 건드리지 않는다(추가 모드로 만들고 저장 후 닫는다).
    /// </summary>
    public static class WorldSelectSceneBuilder
    {
        private const string ScenePath = "Assets/01.Scenes/WorldSelectScene.unity";
        private const string PipelineAssetPath = "Assets/Settings/UniversalRP.asset";
        private const string Renderer3DPath = "Assets/Settings/Renderer3D_HD2D.asset";

        [MenuItem("CUBE/Build WorldSelectScene")]
        public static void Build()
        {
            Scene previousActive = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);

            CreateCamera();
            CreateLight();
            var view = new GameObject("WorldSelect").AddComponent<WorldSelectView>();
            var viewObject = new SerializedObject(view);
            viewObject.FindProperty("_playerSheet").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/03.Art/Player/player_sheet_chickxel.png");
            viewObject.ApplyModifiedPropertiesWithoutUndo();

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);

            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            SceneManager.SetActiveScene(previousActive);
            EditorSceneManager.CloseScene(scene, true);
            Debug.Log($"[WorldSelect] 씬 저장 {(saved ? "성공" : "실패")}: {ScenePath}");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 3.3f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.74f, 0.88f, 0.98f);

            // 아이소메트릭 쿼터뷰(PRD 아트 방향).
            cameraObject.transform.rotation = Quaternion.Euler(35.264f, 45f, 0f);
            cameraObject.transform.position = cameraObject.transform.rotation * (Vector3.back * 30f);

            camera.GetUniversalAdditionalCameraData().SetRenderer(FindRenderer3DIndex());
        }

        private static void CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        // 프로젝트 기본 렌더러는 2D 라서 3D 큐브가 그려지지 않는다. 이미 등록된 3D 렌더러의 번호를 찾아 쓴다(설정은 수정하지 않는다).
        private static int FindRenderer3DIndex()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
            var renderer3D = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Renderer3DPath);
            if (pipeline != null && renderer3D != null)
            {
                SerializedProperty list = new SerializedObject(pipeline).FindProperty("m_RendererDataList");
                for (int i = 0; i < list.arraySize; i++)
                {
                    if (list.GetArrayElementAtIndex(i).objectReferenceValue == renderer3D)
                    {
                        return i;
                    }
                }
            }

            Debug.LogWarning("[WorldSelect] 3D 렌더러를 찾지 못해 기본 렌더러(0)를 쓴다. 큐브가 안 보일 수 있다.");
            return 0;
        }
    }
}
