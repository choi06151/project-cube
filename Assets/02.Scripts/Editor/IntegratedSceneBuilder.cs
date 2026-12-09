using CUBE.CombatView;
using CUBE.Integrated;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CUBE.EditorTools
{
    /// <summary>
    /// <c>Assets/01.Scenes/IntegratedScene.unity</c> (월드 선택 흐름 + 전투 통합 확인 장면)을 만든다.
    /// 다른 씬·빌드 설정·기존 에셋은 수정하지 않는다. 적·무기 외형은 <see cref="SlimeCombatSceneBuilder"/> 의 도우미를 그대로 쓴다.
    /// </summary>
    public static class IntegratedSceneBuilder
    {
        private const string ScenePath = "Assets/01.Scenes/IntegratedScene.unity";

        [MenuItem("CUBE/Build IntegratedScene")]
        public static void Build()
        {
            const string Slime = SlimeCombatSceneBuilder.MaterialFolder;
            Material body = SlimeCombatSceneBuilder.SlimeMaterial("slime_body", new Color(0.62f, 0.9f, 0.36f));
            Material grass = SlimeCombatSceneBuilder.SlimeMaterial("slime_grass", new Color(0.3f, 0.66f, 0.24f));
            Material grassDark = SlimeCombatSceneBuilder.SlimeMaterial("slime_grass_dark", new Color(0.19f, 0.5f, 0.2f));
            Material eye = SlimeCombatSceneBuilder.SlimeMaterial("slime_eye", new Color(0.09f, 0.1f, 0.14f));
            Material glint = SlimeCombatSceneBuilder.SlimeMaterial("slime_glint", Color.white);

            Scene previousActive = SceneManager.GetActiveScene();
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

            CreateCamera();
            CreateLight();

            var root = new GameObject("CombatRoot");

            var slimeObject = new GameObject("PlainsSlime");
            slimeObject.transform.SetParent(root.transform, false);
            SpriteSheetAppearance sprite = SlimeCombatSceneBuilder.SpriteLook(slimeObject, Slime, "slime");
            var appearance = SlimeCombatSceneBuilder.Look<SlimeAppearance>(slimeObject, "Look3D");
            SlimeCombatSceneBuilder.Assign(appearance, "_bodyMaterial", body);
            SlimeCombatSceneBuilder.Assign(appearance, "_grassMaterial", grass);
            SlimeCombatSceneBuilder.Assign(appearance, "_grassDarkMaterial", grassDark);
            SlimeCombatSceneBuilder.Assign(appearance, "_eyeMaterial", eye);
            SlimeCombatSceneBuilder.Assign(appearance, "_glintMaterial", glint);
            var switcher = slimeObject.AddComponent<SwitchableAppearance>();
            SlimeCombatSceneBuilder.AssignArray(switcher, "_looks", sprite, appearance);
            var slime = slimeObject.AddComponent<SlimeActor>();
            SlimeCombatSceneBuilder.Assign(slime, "_appearance", switcher);

            var flowerObject = new GameObject("PlainsSeedFlower");
            flowerObject.transform.SetParent(root.transform, false);
            SpriteSheetAppearance flowerLook =
                SlimeCombatSceneBuilder.SpriteLook(flowerObject, SlimeCombatSceneBuilder.FlowerFolder, "flower");
            SlimeCombatSceneBuilder.AssignBool(flowerLook, "_walks", true);
            var flower = flowerObject.AddComponent<FlowerActor>();
            SlimeCombatSceneBuilder.Assign(flower, "_appearance", flowerLook);
            SlimeCombatSceneBuilder.Assign(flower, "_shotTexture",
                SlimeCombatSceneBuilder.PixelTexture($"{SlimeCombatSceneBuilder.FlowerFolder}/seed.png"));
            SlimeCombatSceneBuilder.Assign(flower, "_shotShadowTexture",
                SlimeCombatSceneBuilder.PixelTexture($"{Slime}/slime_shadow.png"));

            const string Weapons = SlimeCombatSceneBuilder.WeaponFolder;
            var branch = new GameObject("BranchPickup").AddComponent<WeaponPickup>();
            branch.transform.SetParent(root.transform, false);
            SlimeCombatSceneBuilder.Assign(branch, "_sprite", AssetDatabase.LoadAssetAtPath<Sprite>($"{Weapons}/weapon_branch.png"));
            var weaponView = new GameObject("PlayerWeapon").AddComponent<CUBE.CombatView.PlayerWeaponView>();
            weaponView.transform.SetParent(root.transform, false);
            SlimeCombatSceneBuilder.Assign(weaponView, "_swingSheet", SlimeCombatSceneBuilder.PixelTexture($"{Weapons}/weapon_branch_swing.png"));
            SlimeCombatSceneBuilder.Assign(weaponView, "_arcTexture", SlimeCombatSceneBuilder.PixelTexture($"{Weapons}/swing_arc.png"));
            var sheet = AssetDatabase.LoadAssetAtPath<Texture2D>(SlimeCombatSceneBuilder.SheetPath);
            SlimeCombatSceneBuilder.Assign(weaponView, "_playerSheet", sheet);

            var view = new GameObject("Integrated").AddComponent<IntegratedWorldView>();
            SlimeCombatSceneBuilder.Assign(view, "_playerSheet", sheet);
            SlimeCombatSceneBuilder.Assign(view, "_combatRoot", root);
            SlimeCombatSceneBuilder.AssignArray(view, "_enemies", slime, flower);
            SlimeCombatSceneBuilder.Assign(view, "_branch", branch);
            SlimeCombatSceneBuilder.Assign(view, "_weaponView", weaponView);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);

            bool saved = EditorSceneManager.SaveScene(scene, ScenePath);
            if (!replaceUntitled)
            {
                SceneManager.SetActiveScene(previousActive);
                EditorSceneManager.CloseScene(scene, true);
            }

            Debug.Log($"[Integrated] 씬 저장 {(saved ? "성공" : "실패")}: {ScenePath}");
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
            cameraObject.transform.rotation = Quaternion.Euler(35.264f, 45f, 0f);
            cameraObject.transform.position = cameraObject.transform.rotation * (Vector3.back * 30f);
            cameraObject.AddComponent<AudioListener>();
            camera.GetUniversalAdditionalCameraData().SetRenderer(SlimeCombatSceneBuilder.FindRenderer3DIndex());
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
    }
}
