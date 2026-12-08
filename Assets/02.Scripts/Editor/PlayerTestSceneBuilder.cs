using CUBE.PlayerView;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CUBE.EditorTools
{
    /// <summary>
    /// <c>Assets/01.Scenes/PlayerTestScene.unity</c> (플레이어 조작 확인 장면)를 만든다. 열려 있는 다른 씬은 건드리지 않는다.
    /// </summary>
    public static class PlayerTestSceneBuilder
    {
        private const string ScenePath = "Assets/01.Scenes/PlayerTestScene.unity";
        private const string SheetPath = "Assets/03.Art/Player/player_sheet_chickxel.png";
        private const string MaterialFolder = "Assets/03.Art/Player";
        private const string PipelineAssetPath = "Assets/Settings/UniversalRP.asset";
        private const string Renderer3DPath = "Assets/Settings/Renderer3D_HD2D.asset";

        [MenuItem("CUBE/Build PlayerTestScene")]
        public static void Build()
        {
            ConfigureSheet();
            Material light = GroundMaterial("ground_light", new Color(0.66f, 0.84f, 0.52f));
            Material dark = GroundMaterial("ground_dark", new Color(0.58f, 0.77f, 0.48f));

            Scene previousActive = SceneManager.GetActiveScene();
            bool replaceUntitled = Application.isBatchMode;
            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                replaceUntitled ? NewSceneMode.Single : NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);

            Camera camera = CreateCamera();
            CreateLight();
            CreateGround(light, dark);

            var player = new GameObject("Player").AddComponent<PlayerController>();
            var serialized = new SerializedObject(player);
            serialized.FindProperty("_sheet").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath);
            serialized.FindProperty("_camera").objectReferenceValue = camera;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);

            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            if (!replaceUntitled)
            {
                SceneManager.SetActiveScene(previousActive);
                EditorSceneManager.CloseScene(scene, true);
            }

            Debug.Log($"[PlayerTest] 씬 저장 {(saved ? "성공" : "실패")}: {ScenePath}");
        }

        // 도트가 뭉개지지 않게: 점 필터, 무압축, 밉맵 없음, 2의 거듭제곱으로 늘리지 않음.
        private static void ConfigureSheet()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(SheetPath);
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        private static Material GroundMaterial(string name, Color color)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void CreateGround(Material light, Material dark)
        {
            var root = new GameObject("Ground").transform;
            for (int x = -14; x < 14; x++)
            {
                for (int z = -14; z < 14; z++)
                {
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Object.DestroyImmediate(cube.GetComponent<Collider>());
                    cube.transform.SetParent(root, false);
                    cube.transform.position = new Vector3(x + 0.5f, -0.5f, z + 0.5f);
                    cube.GetComponent<Renderer>().sharedMaterial = ((x + z) & 1) == 0 ? light : dark;
                }
            }
        }

        private static Camera CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.5f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 80f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.27f, 0.29f, 0.39f);
            Quaternion rotation = Quaternion.Euler(35.264f, 45f, 0f);
            cameraObject.transform.SetPositionAndRotation(rotation * (Vector3.back * 30f), rotation);
            cameraObject.AddComponent<AudioListener>();
            camera.GetUniversalAdditionalCameraData().SetRenderer(FindRenderer3DIndex());
            return camera;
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

            Debug.LogWarning("[PlayerTest] 3D 렌더러를 찾지 못해 기본 렌더러(0)를 쓴다.");
            return 0;
        }
    }
}
