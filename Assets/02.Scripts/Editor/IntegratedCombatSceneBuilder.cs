using CUBE.Integrated;
using CUBE.WorldSelect;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CUBE.EditorTools
{
    /// <summary>기존 월드 선택 화면과 통합 전투 확인 장면에 평원 전투를 연결한다.</summary>
    public static class IntegratedCombatSceneBuilder
    {
        private const string WorldSelectPath = "Assets/01.Scenes/WorldSelectScene.unity";
        private const string IntegratedScenePath = "Assets/01.Scenes/IntegratedCombatScene.unity";

        [MenuItem("CUBE/Build Integrated Combat Scenes")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            if (!Install(WorldSelectPath))
            {
                return;
            }

            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(IntegratedScenePath))
            {
                if (!AssetDatabase.CopyAsset(WorldSelectPath, IntegratedScenePath))
                {
                    Debug.LogError($"[IntegratedCombat] 씬 복사 실패: {IntegratedScenePath}");
                    return;
                }
            }

            if (!Install(IntegratedScenePath))
            {
                return;
            }

            Debug.Log($"[IntegratedCombat] 월드 선택 씬과 통합 씬 준비 완료: {IntegratedScenePath}");
        }

        private static bool Install(string scenePath)
        {
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            WorldSelectView view = Object.FindFirstObjectByType<WorldSelectView>();
            if (view == null)
            {
                Debug.LogError($"[IntegratedCombat] WorldSelectView 를 찾지 못했습니다: {scenePath}");
                return false;
            }

            IntegratedCombatController controller = view.GetComponent<IntegratedCombatController>();
            if (controller == null)
            {
                controller = Undo.AddComponent<IntegratedCombatController>(view.gameObject);
            }

            controller.ConfigureAssets(
                AssetDatabase.LoadAssetAtPath<Texture2D>(SlimeCombatSceneBuilder.SheetPath),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/slime_sheet.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/slime_sheet_flash.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Flower/flower_sheet.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Flower/flower_sheet_flash.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/slime_shadow.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/arrow_head.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Slime/arrow_shaft.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Flower/seed.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/03.Art/Weapons/weapon_branch.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Weapons/weapon_branch_swing.png"),
                SlimeCombatSceneBuilder.PixelTexture("Assets/03.Art/Weapons/swing_arc.png"));
            view.SetDetailExtension(controller);
            EditorSceneManager.MarkSceneDirty(scene);
            return EditorSceneManager.SaveScene(scene, scenePath);
        }
    }
}
