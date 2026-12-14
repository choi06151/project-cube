using System.Collections.Generic;
using CUBE.Shared;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 시그니처 건물 9종의 복셀 모형(2026-12-14 배경 품질). 단색 상자 두세 개 대신 기초·벽·기둥·맞배지붕·창·문·굴뚝과
    /// 둘레 소품(울타리·통·짐·장작 등)을 지형 소품과 같은 시안 재질로 짓는다. 판정·배치 규칙은 바뀌지 않는다.
    /// PROVISIONAL(확정 아님): 모양과 색은 시안이며 대표 팔레트가 정해지면 맞춘다.
    /// </summary>
    internal sealed partial class SignatureBuildingView
    {
        // 색·광택마다 재질 하나. 면을 다시 들어와도 새로 만들지 않는다(예전에는 부품마다 새 재질이 쌓였다).
        private static readonly Dictionary<(Color, float), Material> Materials = new();
        private static readonly Dictionary<Color, Material> GlowMaterials = new();

        private static readonly Color Wood = new(0.55f, 0.39f, 0.25f);
        private static readonly Color WoodDark = new(0.38f, 0.25f, 0.16f);
        private static readonly Color WoodLight = new(0.72f, 0.56f, 0.38f);
        private static readonly Color Stone = new(0.60f, 0.60f, 0.63f);
        private static readonly Color StoneDark = new(0.42f, 0.42f, 0.46f);
        private static readonly Color Plaster = new(0.90f, 0.85f, 0.72f);
        private static readonly Color RoofRed = new(0.66f, 0.30f, 0.22f);
        private static readonly Color RoofRedDark = new(0.46f, 0.20f, 0.16f);
        private static readonly Color WindowGlow = new(1.0f, 0.84f, 0.50f);
        private static readonly Color Hay = new(0.88f, 0.76f, 0.38f);

        private GameObject BuildStructure(SignatureBuildingSpot spot, Vector3 ground)
        {
            var root = new GameObject($"Signature_{spot.Biome}");
            root.transform.SetParent(_parent, false);
            root.transform.position = ground;
            Transform t = root.transform;
            switch (spot.Biome)
            {
                case BiomeKind.Grass: BuildWindmillVillage(t); break;
                case BiomeKind.Forest: BuildCanopyBridge(t, BiomePalette.AccentOf(spot.Biome)); break;
                case BiomeKind.Snow: BuildIglooCamp(t); break;
                case BiomeKind.Ice: BuildFloeFerry(t); break;
                case BiomeKind.Volcano: BuildSmelter(t); break;
                case BiomeKind.Lake: BuildStiltVillage(t); break;
                case BiomeKind.Desert: BuildCaravanWell(t); break;
                case BiomeKind.Crystal: BuildBellTower(t); break;
                case BiomeKind.Mushroom: BuildSporeDryer(t); break;
            }

            return root;
        }

        // 초원: 풍차 마을. 가늘어지는 탑, 계단식 지붕, 살대 있는 날개 넷, 맞배지붕 오두막 둘, 울타리와 건초.
        private void BuildWindmillVillage(Transform t)
        {
            Box(t, new Vector3(0f, 0.25f, 0f), new Vector3(2.4f, 0.5f, 2.4f), StoneDark, ground: true);
            Box(t, new Vector3(0f, 1.6f, 0f), new Vector3(2.1f, 2.2f, 2.1f), Plaster);
            Box(t, new Vector3(0f, 3.4f, 0f), new Vector3(1.8f, 1.4f, 1.8f), Plaster);
            Box(t, new Vector3(0f, 4.3f, 0f), new Vector3(1.55f, 0.4f, 1.55f), WoodDark);
            Box(t, new Vector3(0f, 4.7f, 0f), new Vector3(1.4f, 0.4f, 1.4f), RoofRed);
            Box(t, new Vector3(0f, 5.05f, 0f), new Vector3(0.9f, 0.3f, 0.9f), RoofRed);
            Box(t, new Vector3(0f, 5.3f, 0f), new Vector3(0.4f, 0.2f, 0.4f), RoofRedDark);
            Box(t, new Vector3(0f, 1.0f, -1.06f), new Vector3(0.7f, 1.2f, 0.06f), WoodDark);
            Glow(t, new Vector3(0.55f, 2.2f, -1.06f), new Vector3(0.35f, 0.35f, 0.05f), WindowGlow);
            Glow(t, new Vector3(0f, 3.5f, -0.91f), new Vector3(0.35f, 0.35f, 0.05f), WindowGlow);

            var blades = new GameObject("WindmillBlades").transform;
            blades.SetParent(t, false);
            blades.localPosition = new Vector3(0f, 3.8f, -1.05f);
            Box(blades, Vector3.zero, new Vector3(0.35f, 0.35f, 0.3f), WoodDark);
            for (int i = 0; i < 4; i++)
            {
                var arm = new GameObject($"Arm{i}").transform;
                arm.SetParent(blades, false);
                arm.localRotation = Quaternion.Euler(0f, 0f, i * 90f);
                Box(arm, new Vector3(0f, 1.3f, -0.05f), new Vector3(0.12f, 2.4f, 0.1f), WoodDark);
                Box(arm, new Vector3(0.28f, 1.5f, -0.04f), new Vector3(0.42f, 1.8f, 0.04f), WoodLight);
                Box(arm, new Vector3(0.28f, 1.5f, -0.08f), new Vector3(0.04f, 1.8f, 0.04f), WoodDark);
            }

            Cottage(t, new Vector3(-3.6f, 0f, 1.4f), 2.0f, 1.6f, 1.8f, Plaster, RoofRed, true);
            Cottage(t, new Vector3(3.6f, 0f, 1.2f), 1.8f, 1.5f, 1.6f, Plaster, new Color(0.46f, 0.52f, 0.36f), false);
            Fence(t, new Vector3(-2.2f, 0f, -2.4f), 6, Wood);
            Box(t, new Vector3(2.2f, 0.3f, -1.9f), new Vector3(0.7f, 0.6f, 0.6f), Hay, ground: true);
            Box(t, new Vector3(2.75f, 0.25f, -2.35f), new Vector3(0.6f, 0.5f, 0.5f), Hay, ground: true);
        }

        // 숲: 수관 다리집. 뿌리 퍼진 줄기 둘 위 오두막 둘, 난간 있는 출렁다리, 사다리.
        private void BuildCanopyBridge(Transform t, Color accent)
        {
            foreach (float x in new[] { -2.6f, 2.6f })
            {
                Box(t, new Vector3(x, 0.3f, 0f), new Vector3(1.6f, 0.6f, 1.6f), WoodDark, ground: true);
                Box(t, new Vector3(x, 2.0f, 0f), new Vector3(1.0f, 3.6f, 1.0f), Wood);
                Box(t, new Vector3(x, 3.85f, 0f), new Vector3(2.8f, 0.2f, 2.8f), WoodLight);
                Cottage(t, new Vector3(x, 3.95f, 0f), 2.0f, 1.3f, 1.8f, accent, new Color(0.30f, 0.46f, 0.26f), x < 0f);
            }

            for (int i = 0; i < 9; i++)
            {
                float x = -1.6f + (i * 0.4f);
                float sag = 0.25f * Mathf.Sin(Mathf.PI * i / 8f);
                Box(t, new Vector3(x, 3.75f - sag, 0f), new Vector3(0.32f, 0.08f, 1.0f), WoodLight);
            }

            Box(t, new Vector3(0f, 4.2f, -0.5f), new Vector3(3.3f, 0.05f, 0.05f), WoodDark);
            Box(t, new Vector3(0f, 4.2f, 0.5f), new Vector3(3.3f, 0.05f, 0.05f), WoodDark);
            for (int i = 0; i < 7; i++)
            {
                Box(t, new Vector3(-2.15f, 0.3f + (i * 0.5f), -0.62f), new Vector3(0.5f, 0.06f, 0.08f), WoodLight);
            }

            Box(t, new Vector3(-2.35f, 1.9f, -0.62f), new Vector3(0.06f, 3.6f, 0.06f), WoodDark);
            Box(t, new Vector3(-1.95f, 1.9f, -0.62f), new Vector3(0.06f, 3.6f, 0.06f), WoodDark);
        }

        // 설원: 이글루 숙영지. 층층이 좁아지는 돔(눈 벽돌 줄), 굴 입구, 깃발 장대, 썰매와 장작.
        private void BuildIglooCamp(Transform t)
        {
            Color snow = new(0.93f, 0.96f, 1.0f);
            Color snowShade = new(0.80f, 0.86f, 0.96f);
            Igloo(t, Vector3.zero, 3.4f, snow, snowShade);
            Igloo(t, new Vector3(-3.2f, 0f, 1.6f), 2.2f, snow, snowShade);
            Box(t, new Vector3(2.4f, 1.8f, -1.6f), new Vector3(0.14f, 3.6f, 0.14f), Wood);
            Box(t, new Vector3(2.85f, 3.3f, -1.6f), new Vector3(0.8f, 0.5f, 0.04f), new Color(0.80f, 0.28f, 0.24f));
            Box(t, new Vector3(1.6f, 0.18f, -2.4f), new Vector3(1.4f, 0.12f, 0.6f), WoodLight, ground: true);
            Box(t, new Vector3(2.35f, 0.32f, -2.4f), new Vector3(0.12f, 0.3f, 0.6f), WoodLight);
            Box(t, new Vector3(-1.4f, 0.18f, -2.2f), new Vector3(0.9f, 0.18f, 0.5f), WoodDark, ground: true);
            Box(t, new Vector3(-1.4f, 0.4f, -2.2f), new Vector3(0.7f, 0.18f, 0.4f), Wood);
        }

        // 빙판: 유빙 나루. 얼음 벽돌 창고 둘, 말뚝 위 잔교, 돛 단 나룻배, 고리 기둥.
        private void BuildFloeFerry(Transform t)
        {
            Color ice = new(0.74f, 0.88f, 0.98f);
            Color iceDark = new(0.56f, 0.72f, 0.88f);
            foreach (float x in new[] { -2.9f, 2.9f })
            {
                Box(t, new Vector3(x, 0.2f, 0.4f), new Vector3(2.6f, 0.4f, 2.6f), iceDark, ground: true);
                Box(t, new Vector3(x, 1.2f, 0.4f), new Vector3(2.2f, 1.6f, 2.2f), ice, 0.4f);
                Box(t, new Vector3(x, 2.15f, 0.4f), new Vector3(2.5f, 0.3f, 2.5f), iceDark, 0.4f);
                Box(t, new Vector3(x, 2.45f, 0.4f), new Vector3(1.6f, 0.3f, 1.6f), ice, 0.4f);
                Box(t, new Vector3(x, 0.85f, -0.72f), new Vector3(0.6f, 0.9f, 0.06f), WoodDark);
            }

            for (int i = 0; i < 6; i++)
            {
                Box(t, new Vector3(-1.1f + (i * 0.45f), 0.32f, -1.6f), new Vector3(0.4f, 0.08f, 1.6f), WoodLight);
            }

            foreach (float x in new[] { -1.2f, 1.2f })
            {
                Box(t, new Vector3(x, 0.25f, -2.4f), new Vector3(0.16f, 0.7f, 0.16f), WoodDark, ground: true);
            }

            Box(t, new Vector3(0f, 0.3f, -3.4f), new Vector3(2.4f, 0.35f, 1.0f), Wood);
            Box(t, new Vector3(0f, 0.5f, -3.4f), new Vector3(2.0f, 0.1f, 0.8f), WoodDark);
            Box(t, new Vector3(0f, 1.6f, -3.4f), new Vector3(0.1f, 2.2f, 0.1f), WoodDark);
            Box(t, new Vector3(0.45f, 1.8f, -3.4f), new Vector3(0.8f, 1.3f, 0.04f), new Color(0.94f, 0.92f, 0.86f));
        }

        // 화산: 현무암 제련소. 계단식 본채, 띠 두른 굴뚝 둘(꼭대기 불빛), 용암 홈과 도가니, 광석 더미.
        private void BuildSmelter(Transform t)
        {
            Color basalt = new(0.24f, 0.22f, 0.26f);
            Color basaltLight = new(0.34f, 0.31f, 0.35f);
            Color lava = new(1.0f, 0.48f, 0.14f);
            Box(t, new Vector3(0f, 0.3f, 0f), new Vector3(4.8f, 0.6f, 3.6f), basaltLight, ground: true);
            Box(t, new Vector3(0f, 1.4f, 0.2f), new Vector3(4.2f, 1.6f, 3.0f), basalt);
            Box(t, new Vector3(0f, 2.35f, 0.4f), new Vector3(3.4f, 0.3f, 2.4f), basaltLight);
            Glow(t, new Vector3(-1.0f, 1.3f, -1.32f), new Vector3(0.9f, 0.6f, 0.06f), lava);
            Glow(t, new Vector3(1.0f, 1.3f, -1.32f), new Vector3(0.9f, 0.6f, 0.06f), lava);
            foreach (float x in new[] { -1.2f, 1.2f })
            {
                Box(t, new Vector3(x, 3.6f, 0.4f), new Vector3(0.9f, 2.4f, 0.9f), basalt);
                Box(t, new Vector3(x, 3.2f, 0.4f), new Vector3(1.0f, 0.18f, 1.0f), basaltLight);
                Box(t, new Vector3(x, 4.3f, 0.4f), new Vector3(1.0f, 0.18f, 1.0f), basaltLight);
                Glow(t, new Vector3(x, 4.85f, 0.4f), new Vector3(0.6f, 0.08f, 0.6f), lava);
            }

            Box(t, new Vector3(0f, 0.15f, -2.4f), new Vector3(1.4f, 0.3f, 2.4f), basaltLight, ground: true);
            Glow(t, new Vector3(0f, 0.32f, -2.4f), new Vector3(1.0f, 0.06f, 2.2f), lava);
            Box(t, new Vector3(1.6f, 0.45f, -2.6f), new Vector3(0.8f, 0.9f, 0.8f), StoneDark, ground: true);
            Glow(t, new Vector3(1.6f, 0.92f, -2.6f), new Vector3(0.5f, 0.05f, 0.5f), lava);
            Box(t, new Vector3(-1.9f, 0.25f, -2.3f), new Vector3(0.9f, 0.5f, 0.7f), new Color(0.48f, 0.36f, 0.30f), ground: true);
            Box(t, new Vector3(-1.75f, 0.6f, -2.3f), new Vector3(0.5f, 0.3f, 0.4f), new Color(0.56f, 0.44f, 0.36f));
        }

        // 호수: 말뚝 어촌. 말뚝 넷 위 데크와 맞배지붕 오두막, 그물 걸이, 통, 작은 배.
        private void BuildStiltVillage(Transform t)
        {
            foreach (Vector2 p in new[] { new Vector2(-1.8f, -1.2f), new Vector2(1.8f, -1.2f), new Vector2(-1.8f, 1.2f), new Vector2(1.8f, 1.2f) })
            {
                Box(t, new Vector3(p.x, 0.9f, p.y), new Vector3(0.3f, 1.8f, 0.3f), WoodDark, ground: true);
            }

            Box(t, new Vector3(0f, 1.85f, -0.3f), new Vector3(4.4f, 0.16f, 3.6f), WoodLight);
            Cottage(t, new Vector3(0f, 1.93f, 0.3f), 3.0f, 1.5f, 2.2f, new Color(0.64f, 0.50f, 0.36f), new Color(0.34f, 0.46f, 0.50f), true);
            Box(t, new Vector3(-2.1f, 2.3f, -1.9f), new Vector3(0.08f, 0.8f, 0.08f), WoodDark);
            Box(t, new Vector3(2.1f, 2.3f, -1.9f), new Vector3(0.08f, 0.8f, 0.08f), WoodDark);
            Box(t, new Vector3(0f, 2.65f, -1.9f), new Vector3(4.2f, 0.06f, 0.06f), WoodDark);

            Box(t, new Vector3(3.3f, 1.6f, -0.6f), new Vector3(0.12f, 3.2f, 0.12f), WoodDark, ground: true);
            Box(t, new Vector3(3.3f, 1.6f, 1.2f), new Vector3(0.12f, 3.2f, 0.12f), WoodDark, ground: true);
            Box(t, new Vector3(3.3f, 3.1f, 0.3f), new Vector3(0.12f, 0.12f, 1.9f), WoodDark);
            Color net = new(0.40f, 0.66f, 0.74f);
            for (int i = 0; i < 5; i++)
            {
                Box(t, new Vector3(3.3f, 2.9f - (i * 0.45f), 0.3f), new Vector3(0.04f, 0.04f, 1.7f), net);
                Box(t, new Vector3(3.3f, 2.0f, -0.45f + (i * 0.38f)), new Vector3(0.04f, 1.9f, 0.04f), net);
            }

            Box(t, new Vector3(-1.2f, 2.25f, -1.4f), new Vector3(0.5f, 0.6f, 0.5f), Wood);
            Box(t, new Vector3(-1.2f, 2.25f, -1.4f), new Vector3(0.54f, 0.08f, 0.54f), WoodDark);
            Box(t, new Vector3(-2.6f, 0.2f, -2.6f), new Vector3(1.8f, 0.3f, 0.7f), Wood, ground: true);
            Box(t, new Vector3(-2.6f, 0.36f, -2.6f), new Vector3(1.5f, 0.06f, 0.5f), WoodDark);
        }

        // 사막: 대상 우물역. 성가퀴 얹은 흙벽, 지붕 덮은 우물과 두레박, 줄무늬 차양, 상자·항아리.
        private void BuildCaravanWell(Transform t)
        {
            Color adobe = new(0.84f, 0.66f, 0.44f);
            Color adobeDark = new(0.70f, 0.52f, 0.34f);
            Box(t, new Vector3(0f, 1.2f, 2.0f), new Vector3(5.0f, 2.4f, 0.6f), adobe, ground: true);
            for (int i = 0; i < 6; i++)
            {
                Box(t, new Vector3(-2.2f + (i * 0.88f), 2.55f, 2.0f), new Vector3(0.45f, 0.3f, 0.62f), adobeDark);
            }

            Box(t, new Vector3(-2.3f, 0.9f, 0.8f), new Vector3(0.6f, 1.8f, 2.0f), adobe, ground: true);
            Box(t, new Vector3(0f, 0.35f, 0f), new Vector3(1.7f, 0.7f, 1.7f), Stone, ground: true);
            Box(t, new Vector3(0f, 0.72f, 0f), new Vector3(1.8f, 0.08f, 1.8f), StoneDark);
            Box(t, new Vector3(0f, 0.6f, 0f), new Vector3(1.1f, 0.05f, 1.1f), new Color(0.18f, 0.32f, 0.44f));
            Box(t, new Vector3(-0.7f, 1.3f, 0f), new Vector3(0.12f, 1.3f, 0.12f), WoodDark);
            Box(t, new Vector3(0.7f, 1.3f, 0f), new Vector3(0.12f, 1.3f, 0.12f), WoodDark);
            Box(t, new Vector3(0f, 1.95f, 0f), new Vector3(1.8f, 0.12f, 0.12f), WoodDark);
            Box(t, new Vector3(0f, 2.15f, 0f), new Vector3(1.9f, 0.2f, 1.3f), WoodLight);
            Box(t, new Vector3(0f, 1.3f, 0f), new Vector3(0.25f, 0.3f, 0.25f), Wood);

            Color stripeA = new(0.94f, 0.84f, 0.58f);
            Color stripeB = new(0.80f, 0.34f, 0.26f);
            for (int i = 0; i < 6; i++)
            {
                Box(t, new Vector3(-1.75f + (i * 0.7f), 2.45f, -1.3f), new Vector3(0.7f, 0.12f, 2.6f), (i % 2) == 0 ? stripeA : stripeB);
            }

            Box(t, new Vector3(-2.0f, 1.2f, -2.5f), new Vector3(0.12f, 2.4f, 0.12f), WoodDark, ground: true);
            Box(t, new Vector3(2.0f, 1.2f, -2.5f), new Vector3(0.12f, 2.4f, 0.12f), WoodDark, ground: true);
            Box(t, new Vector3(1.5f, 0.3f, -1.0f), new Vector3(0.6f, 0.6f, 0.6f), Wood, ground: true);
            Box(t, new Vector3(1.9f, 0.25f, -1.6f), new Vector3(0.5f, 0.5f, 0.5f), WoodLight, ground: true);
            Box(t, new Vector3(-1.4f, 0.3f, -1.2f), new Vector3(0.4f, 0.6f, 0.4f), new Color(0.70f, 0.42f, 0.28f), ground: true);
            Box(t, new Vector3(-1.4f, 0.66f, -1.2f), new Vector3(0.24f, 0.14f, 0.24f), new Color(0.62f, 0.36f, 0.24f));
        }

        // 수정 지대: 공명 종탑. 층마다 좁아지는 탑, 아치 틀에 매단 수정 종 셋, 둘레 수정 무리와 돌계단.
        private void BuildBellTower(Transform t)
        {
            Color towerStone = new(0.76f, 0.74f, 0.84f);
            Color towerDark = new(0.56f, 0.54f, 0.66f);
            Color crystal = new(0.74f, 0.52f, 0.98f);
            Color crystalLight = new(0.86f, 0.72f, 1.0f);
            Box(t, new Vector3(0f, 0.3f, 0f), new Vector3(3.0f, 0.6f, 3.0f), towerDark, ground: true);
            Box(t, new Vector3(0f, 1.6f, 0f), new Vector3(2.3f, 2.0f, 2.3f), towerStone);
            Box(t, new Vector3(0f, 2.7f, 0f), new Vector3(2.5f, 0.2f, 2.5f), towerDark);
            Box(t, new Vector3(0f, 3.8f, 0f), new Vector3(1.9f, 2.0f, 1.9f), towerStone);
            Box(t, new Vector3(0f, 3.6f, -0.96f), new Vector3(1.1f, 1.4f, 0.06f), towerDark);
            Box(t, new Vector3(0f, 4.9f, 0f), new Vector3(2.1f, 0.2f, 2.1f), towerDark);
            Box(t, new Vector3(0f, 5.3f, 0f), new Vector3(1.2f, 0.6f, 1.2f), towerStone);
            Box(t, new Vector3(0f, 5.9f, 0f), new Vector3(0.5f, 0.8f, 0.5f), crystal, PropSurfaceMaterial.CrystalGloss);
            Box(t, new Vector3(0f, 4.2f, -1.0f), new Vector3(0.7f, 0.9f, 0.7f), crystal, PropSurfaceMaterial.CrystalGloss);
            Box(t, new Vector3(0f, 3.7f, -1.0f), new Vector3(0.85f, 0.12f, 0.85f), crystalLight, PropSurfaceMaterial.CrystalGloss);
            Box(t, new Vector3(1.25f, 2.4f, -0.6f), new Vector3(0.45f, 0.6f, 0.45f), crystalLight, PropSurfaceMaterial.CrystalGloss);
            Box(t, new Vector3(-1.25f, 2.4f, -0.6f), new Vector3(0.45f, 0.6f, 0.45f), crystalLight, PropSurfaceMaterial.CrystalGloss);
            for (int i = 0; i < 3; i++)
            {
                Box(t, new Vector3(0f, 0.1f + (i * 0.2f), -1.9f + (i * 0.3f)), new Vector3(1.4f, 0.2f, 0.4f), towerDark, ground: i == 0);
            }

            Shard(t, new Vector3(-2.2f, 0f, -1.4f), 1.2f, crystal);
            Shard(t, new Vector3(-2.6f, 0f, -0.9f), 0.8f, crystalLight);
            Shard(t, new Vector3(2.3f, 0f, 1.6f), 1.4f, crystal);
            Shard(t, new Vector3(2.7f, 0f, 1.0f), 0.7f, crystalLight);
        }

        // 버섯 숲: 포자 건조장. 문·창 달린 굵은 대, 두 겹 갓과 흰 점, 포자 다발 걸린 건조대, 작은 버섯.
        private void BuildSporeDryer(Transform t)
        {
            Color stem = new(0.90f, 0.86f, 0.78f);
            Color cap = new(0.68f, 0.36f, 0.70f);
            Color capDark = new(0.52f, 0.26f, 0.56f);
            Color spot = new(0.96f, 0.92f, 0.96f);
            Box(t, new Vector3(0f, 0.3f, 0f), new Vector3(2.2f, 0.6f, 2.2f), stem, ground: true);
            Box(t, new Vector3(0f, 1.8f, 0f), new Vector3(1.6f, 2.8f, 1.6f), stem);
            Box(t, new Vector3(0f, 0.9f, -0.82f), new Vector3(0.6f, 1.1f, 0.05f), WoodDark);
            Glow(t, new Vector3(0.45f, 2.1f, -0.82f), new Vector3(0.3f, 0.3f, 0.05f), new Color(0.70f, 1.0f, 0.86f));
            Box(t, new Vector3(0f, 3.4f, 0f), new Vector3(4.6f, 0.5f, 4.6f), capDark);
            Box(t, new Vector3(0f, 3.85f, 0f), new Vector3(3.8f, 0.5f, 3.8f), cap);
            Box(t, new Vector3(0f, 4.25f, 0f), new Vector3(2.4f, 0.35f, 2.4f), cap);
            foreach (Vector3 p in new[] { new Vector3(-1.2f, 4.12f, -0.6f), new Vector3(0.9f, 4.12f, 1.0f), new Vector3(1.3f, 4.12f, -1.2f), new Vector3(-0.4f, 4.45f, 0.4f), new Vector3(-1.5f, 4.12f, 1.2f) })
            {
                Box(t, p, new Vector3(0.4f, 0.08f, 0.4f), spot);
            }

            Box(t, new Vector3(-2.6f, 1.0f, -1.8f), new Vector3(0.1f, 2.0f, 0.1f), WoodDark, ground: true);
            Box(t, new Vector3(-0.8f, 1.0f, -1.8f), new Vector3(0.1f, 2.0f, 0.1f), WoodDark, ground: true);
            Box(t, new Vector3(-1.7f, 1.95f, -1.8f), new Vector3(2.0f, 0.08f, 0.08f), WoodDark);
            Color bundle = new(0.84f, 0.66f, 0.40f);
            for (int i = 0; i < 4; i++)
            {
                Box(t, new Vector3(-2.3f + (i * 0.45f), 1.6f, -1.8f), new Vector3(0.2f, 0.6f, 0.2f), (i % 2) == 0 ? bundle : new Color(0.62f, 0.78f, 0.52f));
            }

            Shroom(t, new Vector3(2.2f, 0f, -1.6f), 0.6f, new Color(0.90f, 0.36f, 0.30f));
            Shroom(t, new Vector3(2.7f, 0f, -1.0f), 0.4f, new Color(0.98f, 0.82f, 0.46f));
            Shroom(t, new Vector3(-2.8f, 0f, 1.4f), 0.5f, cap);
        }

        // 작은 집 한 채: 벽·모서리 기둥·맞배지붕·용마루·문·창(불빛), 원하면 굴뚝.
        private void Cottage(Transform t, Vector3 at, float width, float height, float depth, Color wall, Color roof, bool chimney)
        {
            Box(t, at + new Vector3(0f, height * 0.5f, 0f), new Vector3(width, height, depth), wall, ground: at.y < 0.1f);
            foreach (Vector2 c in new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f) })
            {
                Box(t, at + new Vector3(c.x * width, height * 0.5f, c.y * depth), new Vector3(0.14f, height, 0.14f), WoodDark);
            }

            float half = (width * 0.5f) + 0.2f;
            float rise = width * 0.32f;
            Color roofDark = roof * 0.72f;
            roofDark.a = 1f;
            var left = Box(t, at + new Vector3(-half * 0.5f, height + (rise * 0.5f), 0f), new Vector3(half * 1.16f, 0.16f, depth + 0.4f), roof);
            left.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(rise, half) * Mathf.Rad2Deg);
            var right = Box(t, at + new Vector3(half * 0.5f, height + (rise * 0.5f), 0f), new Vector3(half * 1.16f, 0.16f, depth + 0.4f), roof);
            right.transform.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(rise, half) * Mathf.Rad2Deg);
            Box(t, at + new Vector3(0f, height + rise + 0.02f, 0f), new Vector3(0.2f, 0.14f, depth + 0.44f), roofDark);
            Box(t, at + new Vector3(-width * 0.18f, height * 0.36f, -depth * 0.5f - 0.02f), new Vector3(width * 0.24f, height * 0.7f, 0.05f), WoodDark);
            Glow(t, at + new Vector3(width * 0.22f, height * 0.6f, -depth * 0.5f - 0.02f), new Vector3(width * 0.18f, height * 0.22f, 0.04f), WindowGlow);
            if (chimney)
            {
                Box(t, at + new Vector3(width * 0.28f, height + (rise * 0.75f), depth * 0.2f), new Vector3(0.3f, rise + 0.4f, 0.3f), StoneDark);
            }
        }

        // 층층이 좁아지는 눈 돔과 굴 입구.
        private void Igloo(Transform t, Vector3 at, float size, Color snow, Color shade)
        {
            float h = size * 0.22f;
            Box(t, at + new Vector3(0f, h * 0.5f, 0f), new Vector3(size, h, size), shade, ground: true);
            Box(t, at + new Vector3(0f, h * 1.5f, 0f), new Vector3(size * 0.88f, h, size * 0.88f), snow);
            Box(t, at + new Vector3(0f, h * 2.5f, 0f), new Vector3(size * 0.68f, h, size * 0.68f), shade);
            Box(t, at + new Vector3(0f, h * 3.4f, 0f), new Vector3(size * 0.42f, h * 0.8f, size * 0.42f), snow);
            Box(t, at + new Vector3(0f, h * 0.8f, -size * 0.55f), new Vector3(size * 0.34f, h * 1.6f, size * 0.3f), snow);
            Box(t, at + new Vector3(0f, h * 0.7f, -size * 0.71f), new Vector3(size * 0.2f, h * 1.2f, 0.04f), new Color(0.24f, 0.30f, 0.42f));
        }

        private void Fence(Transform t, Vector3 at, int posts, Color color)
        {
            for (int i = 0; i < posts; i++)
            {
                Box(t, at + new Vector3(i * 0.6f, 0.35f, 0f), new Vector3(0.1f, 0.7f, 0.1f), color, ground: true);
            }

            Box(t, at + new Vector3((posts - 1) * 0.3f, 0.5f, 0f), new Vector3((posts - 1) * 0.6f, 0.07f, 0.05f), color);
            Box(t, at + new Vector3((posts - 1) * 0.3f, 0.25f, 0f), new Vector3((posts - 1) * 0.6f, 0.07f, 0.05f), color);
        }

        private void Shard(Transform t, Vector3 at, float height, Color color)
        {
            Box(t, at + new Vector3(0f, height * 0.5f, 0f), new Vector3(height * 0.3f, height, height * 0.3f), color, PropSurfaceMaterial.CrystalGloss, ground: true)
                .transform.localRotation = Quaternion.Euler(8f, at.x * 40f, -6f);
        }

        private void Shroom(Transform t, Vector3 at, float size, Color cap)
        {
            Box(t, at + new Vector3(0f, size * 0.4f, 0f), new Vector3(size * 0.3f, size * 0.8f, size * 0.3f), new Color(0.92f, 0.88f, 0.80f), ground: true);
            Box(t, at + new Vector3(0f, size * 0.85f, 0f), new Vector3(size, size * 0.3f, size), cap);
        }

        private GameObject Box(Transform parent, Vector3 localPos, Vector3 scale, Color color, float gloss = 0f, bool ground = false)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = localPos;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = MaterialFor(color, gloss);
            if (ground)
            {
                // 땅에 닿는 부품만 접지 그림자를 단다(공중 부품까지 달면 그림자가 겹쳐 지저분하다).
                ContactShadow.AttachUnder(parent, localPos, scale);
            }

            return cube;
        }

        private GameObject Box(Transform parent, Vector3 localPos, Vector3 scale, Color color, bool ground)
        {
            return Box(parent, localPos, scale, color, 0f, ground);
        }

        // 창·용암처럼 스스로 빛나는 부품(조명·그늘과 무관하게 밝다).
        private static void Glow(Transform parent, Vector3 localPos, Vector3 scale, Color color)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.Destroy(cube.GetComponent<Collider>());
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = localPos;
            cube.transform.localScale = scale;
            if (!GlowMaterials.TryGetValue(color, out Material material) || material == null)
            {
                material = new Material(PipelineShaders.Unlit);
                material.SetColor(ShaderIds.BaseColor, color);
                GlowMaterials[color] = material;
            }

            cube.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static Material MaterialFor(Color color, float gloss)
        {
            if (!Materials.TryGetValue((color, gloss), out Material material) || material == null)
            {
                material = PropSurfaceMaterial.Create(color, PropSurfaceMaterial.PrimitiveEdgeLine, gloss);
                Materials[(color, gloss)] = material;
            }

            return material;
        }
    }
}
