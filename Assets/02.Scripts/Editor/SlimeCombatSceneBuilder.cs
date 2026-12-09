using CUBE.CombatView;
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
    /// <c>Assets/01.Scenes/SlimeCombatTestScene.unity</c> (평원 일반 적 전투 확인 장면: 슬라임, 씨앗꽃)를 만든다.
    /// 열려 있는 다른 씬·빌드 설정·기존 에셋은 수정하지 않는다(바닥 재질과 플레이어 시트는 읽기만 한다).
    /// </summary>
    public static class SlimeCombatSceneBuilder
    {
        private const string ScenePath = "Assets/01.Scenes/SlimeCombatTestScene.unity";
        internal const string SheetPath = "Assets/03.Art/Player/player_sheet_chickxel.png";
        internal const string GroundFolder = "Assets/03.Art/Player";
        internal const string MaterialFolder = "Assets/03.Art/Slime";
        internal const string FlowerFolder = "Assets/03.Art/Flower";
        internal const string WeaponFolder = "Assets/03.Art/Weapons";
        private const string PipelineAssetPath = "Assets/Settings/UniversalRP.asset";
        private const string Renderer3DPath = "Assets/Settings/Renderer3D_HD2D.asset";

        // 화면 오른쪽, 감지 거리 밖에서 시작해 플레이어가 다가가 유인한다.
        private static readonly Vector3 SlimeStart = new Vector3(1f, 0f, -1f).normalized * 5.3f;

        // 화면 왼쪽. 슬라임과 반대편이라 한 마리씩 유인할 수 있다.
        private static readonly Vector3 FlowerStart = new Vector3(-1f, 0f, 1f).normalized * 7.2f;

        // 시작 위치의 화면 아래쪽. 걸어가서 E 로 줍는다.
        private static readonly Vector3 BranchStart = new Vector3(-1f, 0f, -1f).normalized * 2f;

        [MenuItem("CUBE/Build SlimeCombatTestScene")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolder))
            {
                AssetDatabase.CreateFolder("Assets/03.Art", "Slime");
            }

            Material body = SlimeMaterial("slime_body", new Color(0.62f, 0.9f, 0.36f));
            Material grass = SlimeMaterial("slime_grass", new Color(0.3f, 0.66f, 0.24f));
            Material grassDark = SlimeMaterial("slime_grass_dark", new Color(0.19f, 0.5f, 0.2f));
            Material eye = SlimeMaterial("slime_eye", new Color(0.09f, 0.1f, 0.14f));
            Material glint = SlimeMaterial("slime_glint", Color.white);

            Scene previousActive = SceneManager.GetActiveScene();
            // 시험 장면이 이미 열려 있으면 같은 경로에 겹쳐 저장할 수 없어 새 장면으로 바꿔 연다.
            bool rebuildingOpenScene = SceneManager.GetSceneByPath(ScenePath).isLoaded;
            if (rebuildingOpenScene && !Application.isBatchMode
                && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            bool replaceUntitled = Application.isBatchMode || rebuildingOpenScene;
            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                replaceUntitled ? NewSceneMode.Single : NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);

            Camera camera = CreateCamera();
            CreateLight();
            CreateGround(
                AssetDatabase.LoadAssetAtPath<Material>($"{GroundFolder}/ground_light.mat"),
                AssetDatabase.LoadAssetAtPath<Material>($"{GroundFolder}/ground_dark.mat"));

            var player = new GameObject("Player").AddComponent<PlayerController>();
            Assign(player, "_sheet", AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath));
            Assign(player, "_camera", camera);

            var slimeObject = new GameObject("PlainsSlime");
            slimeObject.transform.position = SlimeStart;

            // 외형 후보 두 개를 따로 자식에 둔다. 첫 번째(2D)가 시작 외형이다.
            SpriteSheetAppearance sprite = SpriteLook(slimeObject, MaterialFolder, "slime");

            var appearance = Look<SlimeAppearance>(slimeObject, "Look3D");
            Assign(appearance, "_bodyMaterial", body);
            Assign(appearance, "_grassMaterial", grass);
            Assign(appearance, "_grassDarkMaterial", grassDark);
            Assign(appearance, "_eyeMaterial", eye);
            Assign(appearance, "_glintMaterial", glint);
            var switcher = slimeObject.AddComponent<SwitchableAppearance>();
            AssignArray(switcher, "_looks", sprite, appearance);
            var slime = slimeObject.AddComponent<SlimeActor>();
            Assign(slime, "_appearance", switcher);

            var flowerObject = new GameObject("PlainsSeedFlower");
            flowerObject.transform.position = FlowerStart;
            SpriteSheetAppearance flowerLook = SpriteLook(flowerObject, FlowerFolder, "flower");
            AssignBool(flowerLook, "_walks", true);
            var flower = flowerObject.AddComponent<FlowerActor>();
            Assign(flower, "_appearance", flowerLook);
            Assign(flower, "_shotTexture", PixelTexture($"{FlowerFolder}/seed.png"));
            Assign(flower, "_shotShadowTexture", PixelTexture($"{MaterialFolder}/slime_shadow.png"));

            var branch = new GameObject("BranchPickup").AddComponent<WeaponPickup>();
            branch.transform.position = BranchStart;
            Assign(branch, "_sprite", AssetDatabase.LoadAssetAtPath<Sprite>($"{WeaponFolder}/weapon_branch.png"));
            var weaponView = new GameObject("PlayerWeapon").AddComponent<PlayerWeaponView>();
            Assign(weaponView, "_swingSheet", PixelTexture($"{WeaponFolder}/weapon_branch_swing.png"));
            Assign(weaponView, "_arcTexture", PixelTexture($"{WeaponFolder}/swing_arc.png"));
            Assign(weaponView, "_playerSheet", AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath));

            var arena = new GameObject("CombatArena").AddComponent<CombatArena>();
            Assign(arena, "_player", player);
            Assign(arena, "_camera", camera);
            AssignArray(arena, "_enemies", slime, flower);
            Assign(arena, "_branch", branch);
            Assign(arena, "_weaponView", weaponView);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);

            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            if (!replaceUntitled)
            {
                SceneManager.SetActiveScene(previousActive);
                EditorSceneManager.CloseScene(scene, true);
            }

            Debug.Log($"[SlimeCombat] 씬 저장 {(saved ? "성공" : "실패")}: {ScenePath}");
        }

        internal static void Assign(Object target, string property, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(property).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void AssignBool(Object target, string property, bool value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(property).boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // 2D 도트 외형. 그림자와 바닥 화살표는 적들이 같이 쓴다.
        internal static SpriteSheetAppearance SpriteLook(GameObject parent, string folder, string name)
        {
            var look = Look<SpriteSheetAppearance>(parent, "Look2D");
            Assign(look, "_sheet", PixelTexture($"{folder}/{name}_sheet.png"));
            Assign(look, "_flashSheet", PixelTexture($"{folder}/{name}_sheet_flash.png"));
            Assign(look, "_shadowTexture", PixelTexture($"{MaterialFolder}/slime_shadow.png"));
            Assign(look, "_arrowHeadTexture", PixelTexture($"{MaterialFolder}/arrow_head.png"));
            Assign(look, "_arrowShaftTexture", PixelTexture($"{MaterialFolder}/arrow_shaft.png"));
            return look;
        }

        internal static void AssignArray(Object target, string property, params Object[] values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(property);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static T Look<T>(GameObject parent, string name)
            where T : EnemyAppearance
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent.transform, false);
            return child.AddComponent<T>();
        }

        // 도트가 뭉개지지 않게: 점 필터, 무압축, 밉맵 없음, 2의 거듭제곱으로 늘리지 않음.
        internal static Texture2D PixelTexture(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        internal static Material SlimeMaterial(string name, Color color)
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
        internal static int FindRenderer3DIndex()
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

            Debug.LogWarning("[SlimeCombat] 3D 렌더러를 찾지 못해 기본 렌더러(0)를 쓴다.");
            return 0;
        }
    }
}
