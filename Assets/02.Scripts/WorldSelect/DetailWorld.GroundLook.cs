using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 탐험 화면 바닥의 큰 색 얼룩(셰이더 <c>_Macro*</c>). 넓은 단색 바닥을 군계마다 주색·밝은 무늬·짙은 무늬 세 톤으로 나눈다.
    /// PROVISIONAL(확정 아님): 군계별 색과 세기는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const float MacroStrength = 1f;

        private static readonly int MacroStrengthId = Shader.PropertyToID("_MacroStrength");
        private static readonly int MacroLightId = Shader.PropertyToID("_MacroLight");
        private static readonly int MacroDarkId = Shader.PropertyToID("_MacroDark");

        // 군계별 (밝은 무늬, 짙은 무늬) 곱 색.
        private static (Color Light, Color Dark) MacroTints(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Grass: return (new Color(1.12f, 1.08f, 0.84f), new Color(0.80f, 0.90f, 0.78f));   // 마른 풀 / 짙은 풀
                case BiomeKind.Forest: return (new Color(1.08f, 1.02f, 0.84f), new Color(0.78f, 0.84f, 0.76f));  // 햇빛 낙엽 / 이끼
                case BiomeKind.Snow: return (new Color(1.04f, 1.04f, 1.04f), new Color(0.86f, 0.91f, 1.03f));    // 새 눈 / 푸른 눈 골
                case BiomeKind.Ice: return (new Color(1.07f, 1.07f, 1.05f), new Color(0.82f, 0.90f, 1.03f));     // 서리 / 짙은 얼음
                case BiomeKind.Volcano: return (new Color(1.14f, 0.96f, 0.86f), new Color(0.74f, 0.72f, 0.76f)); // 녹슨 흙 / 재
                case BiomeKind.Lake: return (new Color(1.10f, 1.07f, 0.88f), new Color(0.80f, 0.90f, 0.82f));
                case BiomeKind.Desert: return (new Color(1.09f, 1.05f, 0.90f), new Color(0.91f, 0.76f, 0.66f)); // 밝은 모래 / 붉은 모래
                case BiomeKind.Crystal: return (new Color(1.05f, 1.00f, 1.12f), new Color(0.80f, 0.86f, 0.96f)); // 연보라 / 푸른 회색
                case BiomeKind.Mushroom: return (new Color(1.08f, 0.98f, 1.06f), new Color(0.80f, 0.68f, 0.86f)); // 밝은 균사 / 보라 이끼
                default: return (Color.white, Color.white);
            }
        }

        // 바닥 윗면을 그리는 군계 재질(풀·그늘·밝은 바닥 각 3단)에 얼룩을 켠다.
        private static void ApplyMacroPatches(Material[] set, BiomeKind biome)
        {
            (Color light, Color dark) = MacroTints(biome);
            for (int i = 0; i < 3; i++)
            {
                foreach (int index in new[] { CompGrass + i, CompTreeShadow + i, CompPale + i })
                {
                    SetMacro(set[index], light, dark);
                }
            }
        }

        // 구역 바닥(버섯 갓·모래 미끄럼면·깊은 눈 등)은 소품 모드 재질이라 따로 켠다. 물·물틈·용암·발광은 그대로 둔다.
        private void ApplyZoneMacroPatches()
        {
            for (int z = 0; z < ZoneColorCount; z++)
            {
                BiomeKind? biome = ZoneMacroBiome(z);
                int index = ZoneBase + z;
                if (biome == null || _grainLow == null || index >= _grainLow.Length || _grainLow[index] == null)
                {
                    continue;
                }

                (Color light, Color dark) = MacroTints(biome.Value);
                SetMacro(_grainLow[index], light, dark);
            }
        }

        // ZoneTopColor 의 구역 색 번호(ZoneBase + z) → 얼룩 색을 가져올 군계. null 이면 얼룩 없음.
        private static BiomeKind? ZoneMacroBiome(int z)
        {
            switch (z)
            {
                case 0: return BiomeKind.Grass;     // 수레길
                case 1: return BiomeKind.Snow;      // 깊은 눈
                case 2: return BiomeKind.Ice;       // 매끈한 얼음
                case 4: return BiomeKind.Ice;       // 서리 테
                case 7: return BiomeKind.Desert;    // 모래 미끄럼면
                case 8: return BiomeKind.Crystal;   // 광맥
                case 9: return BiomeKind.Mushroom;  // 버섯 갓 윗면
                default: return null;
            }
        }

        private static void SetMacro(Material material, Color light, Color dark)
        {
            if (material == null || !material.HasProperty(MacroStrengthId))
            {
                return;
            }

            material.SetFloat(MacroStrengthId, MacroStrength);
            material.SetColor(MacroLightId, light);
            material.SetColor(MacroDarkId, dark);
        }
    }
}
