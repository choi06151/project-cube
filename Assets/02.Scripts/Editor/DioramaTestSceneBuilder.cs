using CUBE.DioramaTest;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CUBE.EditorTools
{
    /// <summary>
    /// <c>Assets/01.Scenes/DioramaTestScene.unity</c> (아트 느낌 시험 장면)를 만든다. 열려 있는 다른 씬은 건드리지 않는다.
    /// </summary>
    public static class DioramaTestSceneBuilder
    {
        private const string ScenePath = "Assets/01.Scenes/DioramaTestScene.unity";
        private const string PipelineAssetPath = "Assets/Settings/UniversalRP.asset";
        private const string Renderer3DPath = "Assets/Settings/Renderer3D_HD2D.asset";

        [MenuItem("CUBE/Build DioramaTestScene")]
        public static void Build()
        {
            Scene previousActive = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);

            Camera camera = CreateCamera();
            Light sun = CreateLight();
            var view = new GameObject("DioramaTest").AddComponent<DioramaTestView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_camera").objectReferenceValue = camera;
            serialized.FindProperty("_sun").objectReferenceValue = sun;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);

            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            SceneManager.SetActiveScene(previousActive);
            EditorSceneManager.CloseScene(scene, true);
            Debug.Log($"[DioramaTest] 씬 저장 {(saved ? "성공" : "실패")}: {ScenePath}");
        }

        private static Camera CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 80f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.74f, 0.88f, 0.98f);
            cameraObject.transform.rotation = Quaternion.Euler(35.264f, 45f, 0f);
            camera.GetUniversalAdditionalCameraData().SetRenderer(FindRenderer3DIndex());
            return camera;
        }

        private static Light CreateLight()
        {
            var lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            return light;
        }

        // 프로젝트 기본 렌더러는 2D 라서 3D 가 안 그려진다. 이미 등록된 3D 렌더러 번호를 쓴다(설정은 수정하지 않는다).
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

            Debug.LogWarning("[DioramaTest] 3D 렌더러를 찾지 못해 기본 렌더러(0)를 쓴다. 큐브가 안 보일 수 있다.");
            return 0;
        }
    }
}
