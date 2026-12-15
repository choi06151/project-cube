using CUBE.World;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 군계별 소품(<see cref="BiomeProp"/>) 밑동의 접촉 그림자. 초원 시안 구역은 <c>DetailWorld.Graytail.cs</c> 가 따로 붙이고,
    /// 여기는 그 밖의 소품(풀·버섯·바위·선인장·수정 등)에 같은 부드러운 그림자 덩이를 깐다. 그림 전용이라 충돌 메시에는 넣지 않는다.
    /// PROVISIONAL(확정 아님): 크기 비율과 진하기는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 소품 밑동에 접촉 그림자를 깐다. 소품 칸(PropScale)의 가운데에 놓고, 지면에 닿지 않는 납작한 것은 건너뛴다.
        private void AddPropShadow(int u, int v, int ground, BiomeProp prop)
        {
            if (_collisionMode || _lookProfile == null || !_lookProfile.Graytail || _lookProfile.ShadowDecalMaterial == null)
            {
                return;
            }

            if (!PropShadowSpec(prop, out float size, out float alpha))
            {
                return;
            }

            float center = 0.5f * PropScale;
            AddContactShadow(u, v, ground, center, center, size * PropScale, alpha);
        }

        // size: 소품 칸 대비 지름 비율, alpha: 진하기. false 면 그림자가 필요 없는 납작한 소품이다.
        private static bool PropShadowSpec(BiomeProp prop, out float size, out float alpha)
        {
            switch (prop)
            {
                case BiomeProp.MeadowStepStone:
                case BiomeProp.ForestLeafPile:
                case BiomeProp.IceCrack:
                case BiomeProp.PolarKelp:
                case BiomeProp.LakeReed:
                case BiomeProp.PondReed:
                case BiomeProp.LakeLily:
                case BiomeProp.PondLily:
                case BiomeProp.LakePebble:
                case BiomeProp.SnowLichen:
                case BiomeProp.CrystalLichen:
                case BiomeProp.VolcanoAsh:
                case BiomeProp.DesertBone:
                case BiomeProp.MushroomVein:
                case BiomeProp.MushroomBark:
                    size = 0f;
                    alpha = 0f;
                    return false;

                // 덩치 있는 것: 바위·관목·유목·수정 무리
                case BiomeProp.SnowRock:
                case BiomeProp.SnowBush:
                case BiomeProp.DesertRock:
                case BiomeProp.VolcanoRock:
                case BiomeProp.LakeRock:
                case BiomeProp.LakeBush:
                case BiomeProp.LakeDriftwood:
                case BiomeProp.CrystalRock:
                case BiomeProp.CrystalCluster:
                    size = 0.95f;
                    alpha = 0.6f;
                    return true;

                // 중간: 선인장·용설란·버섯·열매 덤불·눈뭉치
                case BiomeProp.DesertAgave:
                case BiomeProp.DesertBarrel:
                case BiomeProp.DesertPear:
                case BiomeProp.DesertTumbleweed:
                case BiomeProp.ForestBerry:
                case BiomeProp.SnowBall:
                case BiomeProp.IceRubble:
                case BiomeProp.VolcanoObsidian:
                case BiomeProp.LakeMossShroom:
                case BiomeProp.MushroomCapWart:
                case BiomeProp.MushroomRedAmanita:
                case BiomeProp.MushroomPuffball:
                    size = 0.6f;
                    alpha = 0.5f;
                    return true;

                // 작은 풀·꽃·파편
                default:
                    size = 0.4f;
                    alpha = 0.38f;
                    return true;
            }
        }
    }
}
