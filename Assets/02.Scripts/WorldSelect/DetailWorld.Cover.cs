using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 지형 자리를 읽는 군계(호수·빙판·설원·사막·화산·수정) 식생의 모양. 같은 모델을 크기·방향·색만 달리해 무리가 복사해 붙인 것처럼 보이지 않게 한다.
    /// 어디에 무엇이 서는지는 <see cref="DetailScatter"/> 가 지형 자리로 정한다. PROVISIONAL(확정 아님): 모든 크기는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 소품 한 개. 위치·크기는 소품 단위(PropScale 블록)이고 칸 가운데를 중심으로 네 방향 중 하나로 돌린다.
        private void AddCoverProp(MeshBuilder builder, int u, int v, int height, BiomeProp prop, int hash)
        {
            // 소품은 칸보다 넓다. 벽 끝에서는 반쯤 허공에 뜨므로 놓지 않고, 한 단 차이면 낮은 쪽에 묻는다.
            int lowest = height;
            int highest = height;
            for (int corner = 1; corner < 4; corner++)
            {
                int near = _surface.HeightAt(u + ((corner & 1) * (PropScale - 1)), v + ((corner >> 1) * (PropScale - 1)));
                lowest = Mathf.Min(lowest, near);
                highest = Mathf.Max(highest, near);
            }

            // 바위·덤불은 덩치가 있어 두 단까지 파묻혀도 자연스럽다(산비탈 발치).
            bool bulky = prop == BiomeProp.SnowRock || prop == BiomeProp.SnowBush || prop == BiomeProp.DesertRock
                || prop == BiomeProp.VolcanoRock || prop == BiomeProp.CrystalCluster || prop == BiomeProp.CrystalRock;
            if (highest - lowest > (bulky ? 2 * Refine : Refine))
            {
                return;
            }

            height = lowest;
            float size = 1f;
            int turn = (hash >> 3) & 3;
            int pick = (hash >> 7) % 4;
            float shiftU = ((hash >> 9) % 100 * 0.004f) - 0.2f;
            float shiftV = ((hash >> 16) % 100 * 0.004f) - 0.2f;
            float roll = (hash >> 5) % 100 * 0.01f;

            // du·dv 는 칸 가운데에서의 거리, up 은 땅에서 상자 중심까지의 높이.
            void B(float du, float up, float dv, float sx, float sy, float sz, PropColor color)
            {
                float ru = turn == 0 ? du : turn == 1 ? -dv : turn == 2 ? -du : dv;
                float rv = turn == 0 ? dv : turn == 1 ? du : turn == 2 ? -dv : -du;
                bool swap = (turn & 1) != 0;
                float cu = u + ((0.5f + shiftU + (ru * size)) * PropScale);
                float cv = v + ((0.5f + shiftV + (rv * size)) * PropScale);
                Vector3 box = new Vector3(swap ? sz : sx, sy, swap ? sx : sz) * (PropScale * size);
                builder.AddBox(ToPosition(cu, height + (up * PropScale * size), cv), box, PC(color), BasisAt(cu, cv));
            }

            switch (prop)
            {
                case BiomeProp.LakeReed:
                case BiomeProp.PondReed:
                    if (_surface.IsWaterAt(u, v) || _surface.IsShoreAt(u, v))
                    {
                        // 물가 갈대: 키가 들쭉날쭉하고 부들 이삭은 일부만 단다.
                        size = 0.85f + (roll * 0.75f);
                        B(0f, 0.46f, 0f, 0.08f, 0.92f, 0.08f, PropColor.ReedTan);
                        B(0.16f, 0.36f, 0.07f, 0.08f, 0.72f, 0.08f, PropColor.SedgeGreen);
                        B(-0.13f, 0.41f, 0.14f, 0.08f, 0.82f, 0.08f, PropColor.ReedTan);
                        B(-0.08f, 0.30f, -0.17f, 0.08f, 0.60f, 0.08f, PropColor.SedgeGreen);
                        if (pick < 2)
                        {
                            B(0f, 0.95f, 0f, 0.13f, 0.22f, 0.13f, PropColor.Cattail);
                        }
                    }
                    else
                    {
                        // 뭍의 사초: 낮은 풀 포기.
                        size = 0.7f + (roll * 0.5f);
                        B(0f, 0.22f, 0f, 0.10f, 0.44f, 0.10f, PropColor.SedgeGreen);
                        B(0.15f, 0.15f, 0.08f, 0.09f, 0.30f, 0.09f, PropColor.WillowLeaf);
                        B(-0.13f, 0.18f, 0.11f, 0.09f, 0.36f, 0.09f, PropColor.SedgeGreen);
                    }

                    break;
                case BiomeProp.LakeLily:
                case BiomeProp.PondLily:
                    if (_surface.IsWaterAt(u, v))
                    {
                        size = 0.8f + (roll * 0.7f);
                        B(0f, 0.02f, 0f, 0.50f, 0.04f, 0.50f, PropColor.PadGreen);
                        B(0.42f, 0.02f, 0.16f, 0.28f, 0.04f, 0.30f, PropColor.BushLight);
                        if (pick == 0)
                        {
                            B(0f, 0.09f, 0f, 0.18f, 0.11f, 0.18f, PropColor.LilyPink);
                        }
                    }
                    else
                    {
                        // 둑에서는 노란 창포(명세 "수련꽃·노란 창포꽃").
                        size = 0.8f + (roll * 0.4f);
                        B(0f, 0.26f, 0f, 0.08f, 0.52f, 0.08f, PropColor.SedgeGreen);
                        B(0.13f, 0.18f, 0.06f, 0.08f, 0.36f, 0.08f, PropColor.SedgeGreen);
                        B(0f, 0.57f, 0f, 0.20f, 0.13f, 0.20f, PropColor.IrisYellow);
                    }

                    break;
                case BiomeProp.MushroomCapWart:
                    // 갓에 붙은 흰 혹: 납작한 점 두세 개. 분홍 갓 색(오를 수 있는 발판 표시)은 가리지 않을 만큼 작다.
                    size = 0.7f + (roll * 0.6f);
                    B(0f, 0.02f, 0f, 0.20f, 0.04f, 0.20f, PropColor.SporeWhite);
                    B(0.28f, 0.02f, 0.18f, 0.13f, 0.04f, 0.13f, PropColor.SporeWhite);
                    if (pick < 2)
                    {
                        B(-0.24f, 0.02f, 0.22f, 0.11f, 0.04f, 0.11f, PropColor.SporeWhite);
                    }

                    break;
                case BiomeProp.LakeMossShroom:
                    size = 0.8f + (roll * 0.5f);
                    B(0f, 0.09f, 0f, 0.12f, 0.18f, 0.12f, PropColor.StemCream);
                    B(0f, 0.22f, 0f, 0.34f, 0.10f, 0.34f, PropColor.BlueShroom);
                    B(0.24f, 0.06f, 0.16f, 0.09f, 0.12f, 0.09f, PropColor.StemCream);
                    B(0.24f, 0.15f, 0.16f, 0.22f, 0.08f, 0.22f, PropColor.BlueShroom);
                    break;
                case BiomeProp.LakePebble:
                    size = 0.8f + (roll * roll * 1.4f);
                    B(-0.08f, 0.10f, 0f, 0.26f, 0.20f, 0.24f, PropColor.Pebble);
                    B(0.14f, 0.07f, -0.10f, 0.16f, 0.14f, 0.18f, PropColor.StepStone);
                    if (pick == 0)
                    {
                        B(0.05f, 0.04f, 0.20f, 0.12f, 0.08f, 0.10f, PropColor.Shell);
                    }

                    break;
                case BiomeProp.LakeBush:
                    size = 0.75f + (roll * 0.6f);
                    B(0f, 0.28f, 0f, 0.74f, 0.50f, 0.66f, PropColor.BushGreen);
                    B(0.06f, 0.58f, -0.04f, 0.46f, 0.22f, 0.42f, PropColor.BushLight);
                    B(0.38f, 0.17f, 0.20f, 0.34f, 0.32f, 0.36f, PropColor.BushLight);
                    break;
                case BiomeProp.LakeRock:
                    // 물 위로 솟은 이끼 바위. 대부분 낮고 드물게 크다.
                    size = 0.7f + (roll * roll * 2f);
                    if (pick == 0)
                    {
                        // 물에 잠긴 너럭바위.
                        B(0f, 0.06f, 0f, 1.10f, 0.12f, 0.70f, PropColor.Pebble);
                        B(0.30f, 0.15f, 0.10f, 0.44f, 0.08f, 0.40f, PropColor.StepStone);
                        B(-0.62f, 0.04f, 0.36f, 0.34f, 0.08f, 0.30f, PropColor.Pebble);
                    }
                    else if (pick == 1)
                    {
                        // 뾰족한 돌곶.
                        B(0f, 0.22f, 0f, 0.56f, 0.44f, 0.50f, PropColor.Pebble);
                        B(-0.06f, 0.60f, 0.04f, 0.34f, 0.34f, 0.30f, PropColor.StepStone);
                        B(0.36f, 0.14f, -0.18f, 0.34f, 0.28f, 0.32f, PropColor.RockMoss);
                    }
                    else
                    {
                        B(0f, 0.18f, 0f, 0.80f, 0.36f, 0.66f, PropColor.Pebble);
                        B(0.12f, 0.39f, -0.08f, 0.50f, 0.08f, 0.44f, PropColor.RockMoss);
                        B(-0.30f, 0.24f, 0.30f, 0.30f, 0.12f, 0.22f, PropColor.RockMoss);
                        B(0.48f, 0.09f, 0.24f, 0.36f, 0.18f, 0.34f, PropColor.StepStone);
                    }

                    break;
                case BiomeProp.LakeDriftwood:
                    size = 0.8f + (roll * 0.5f);
                    B(0f, 0.11f, 0f, 1.30f, 0.20f, 0.20f, PropColor.Driftwood);
                    B(0.34f, 0.24f, 0.14f, 0.14f, 0.16f, 0.34f, PropColor.Driftwood);
                    break;

                case BiomeProp.IceFrostFlower:
                    size = 0.7f + (roll * 0.8f);
                    B(0f, 0.04f, 0f, 0.46f, 0.07f, 0.10f, PropColor.FrostWhite);
                    B(0f, 0.04f, 0f, 0.10f, 0.07f, 0.46f, PropColor.FrostWhite);
                    B(0f, 0.12f, 0f, 0.18f, 0.12f, 0.18f, PropColor.IceRibB);
                    break;
                case BiomeProp.IceShard:
                    // 대부분 낮고, 드물게 무릎 위로 솟는 순이 섞인다.
                    size = 0.8f + (roll * roll * 1.5f);
                    B(0f, 0.22f, 0f, 0.20f, 0.44f, 0.18f, PropColor.IceShard);
                    B(0.04f, 0.52f, 0f, 0.11f, 0.18f, 0.10f, PropColor.IceRibB);
                    B(0.20f, 0.12f, -0.10f, 0.14f, 0.24f, 0.12f, PropColor.IceRibA);
                    B(-0.16f, 0.09f, 0.12f, 0.12f, 0.18f, 0.12f, PropColor.IceRibB);
                    break;
                case BiomeProp.IceCrack:
                    // 꺾인 실금. 십자로 겹치면 표식처럼 보이므로 마디를 어긋나게 잇는다.
                    size = 1f + (roll * 0.8f);
                    B(-0.30f, 0.015f, 0f, 0.60f, 0.03f, 0.05f, PropColor.IceCrack);
                    B(0f, 0.015f, 0.16f, 0.05f, 0.03f, 0.36f, PropColor.IceCrack);
                    B(0.24f, 0.015f, 0.32f, 0.48f, 0.03f, 0.05f, PropColor.IceCrack);
                    break;
                case BiomeProp.PolarKelp:
                    size = 0.8f + (roll * 0.8f);
                    B(-0.10f, 0.18f, 0f, 0.07f, 0.36f, 0.07f, PropColor.KelpRed);
                    B(-0.06f, 0.40f, 0.02f, 0.07f, 0.12f, 0.07f, PropColor.KelpTip);
                    B(0.08f, 0.13f, -0.10f, 0.07f, 0.26f, 0.07f, PropColor.KelpRed);
                    B(0.04f, 0.16f, 0.14f, 0.07f, 0.32f, 0.07f, PropColor.KelpTip);
                    B(0.20f, 0.03f, 0.04f, 0.34f, 0.05f, 0.08f, PropColor.KelpRed);
                    break;
                case BiomeProp.IceRubble:
                    size = 0.7f + (roll * 0.8f);
                    B(0f, 0.20f, 0f, 0.56f, 0.40f, 0.48f, PropColor.IceRibA);
                    B(0.06f, 0.47f, 0.04f, 0.32f, 0.18f, 0.30f, PropColor.FrostWhite);
                    B(0.42f, 0.12f, 0.16f, 0.30f, 0.24f, 0.28f, PropColor.IceShard);
                    B(-0.22f, 0.09f, 0.38f, 0.22f, 0.18f, 0.24f, PropColor.IceRibB);
                    break;

                case BiomeProp.SnowReed:
                    size = 0.8f + (roll * 0.7f);
                    B(0f, 0.28f, 0f, 0.07f, 0.56f, 0.07f, PropColor.SnowStraw);
                    B(0.13f, 0.21f, 0.08f, 0.07f, 0.42f, 0.07f, PropColor.SnowStraw);
                    B(-0.12f, 0.24f, 0.12f, 0.07f, 0.48f, 0.07f, PropColor.ReedTan);
                    B(-0.04f, 0.17f, -0.14f, 0.07f, 0.34f, 0.07f, PropColor.SnowStraw);
                    break;
                case BiomeProp.SnowDrop:
                    size = 0.9f + (roll * 0.5f);
                    if (pick < 2)
                    {
                        B(0f, 0.12f, 0f, 0.06f, 0.24f, 0.06f, PropColor.FernTeal);
                        B(0f, 0.28f, 0f, 0.16f, 0.13f, 0.16f, PropColor.SnowdropWhite);
                        B(0.20f, 0.09f, 0.12f, 0.06f, 0.18f, 0.06f, PropColor.FernTeal);
                        B(0.20f, 0.21f, 0.12f, 0.13f, 0.11f, 0.13f, PropColor.SnowdropWhite);
                    }
                    else
                    {
                        B(0f, 0.17f, 0f, 0.38f, 0.34f, 0.34f, PropColor.FernDark);
                        B(-0.08f, 0.38f, 0.02f, 0.10f, 0.10f, 0.10f, PropColor.RowanRed);
                        B(0.10f, 0.36f, 0.08f, 0.10f, 0.10f, 0.10f, PropColor.RowanRed);
                        B(0.02f, 0.36f, -0.12f, 0.20f, 0.06f, 0.14f, PropColor.SnowLump);
                    }

                    break;
                case BiomeProp.SnowLichen:
                    size = 0.8f + (roll * 0.6f);
                    B(0f, 0.11f, 0f, 0.36f, 0.22f, 0.32f, PropColor.SnowStone);
                    B(0f, 0.24f, 0f, 0.26f, 0.05f, 0.22f, PropColor.GrayLichen);
                    break;
                case BiomeProp.SnowBall:
                    // 바람에 쌓인 눈 둔덕.
                    size = 0.8f + (roll * 0.9f);
                    B(0f, 0.08f, 0f, 0.90f, 0.16f, 0.62f, PropColor.SnowLump);
                    B(-0.08f, 0.21f, 0f, 0.52f, 0.12f, 0.38f, PropColor.SnowdropWhite);
                    break;
                case BiomeProp.SnowBush:
                    size = 0.75f + (roll * 0.6f);
                    B(0f, 0.24f, 0f, 0.70f, 0.44f, 0.62f, PropColor.FernDark);
                    B(0.02f, 0.52f, -0.02f, 0.60f, 0.14f, 0.52f, PropColor.SnowLump);
                    B(0.38f, 0.15f, 0.22f, 0.32f, 0.30f, 0.32f, PropColor.FernTeal);
                    B(0.38f, 0.33f, 0.22f, 0.26f, 0.08f, 0.26f, PropColor.SnowdropWhite);
                    break;
                case BiomeProp.SnowRock:
                    size = 0.7f + (roll * roll * 1.6f);
                    B(0f, 0.22f, 0f, 0.80f, 0.44f, 0.64f, PropColor.SnowStone);
                    B(0.03f, 0.49f, -0.02f, 0.68f, 0.14f, 0.54f, PropColor.SnowLump);
                    B(0.50f, 0.12f, 0.20f, 0.36f, 0.24f, 0.34f, PropColor.FrostStone);
                    if (pick < 2)
                    {
                        B(-0.12f, 0.68f, 0.04f, 0.34f, 0.26f, 0.30f, PropColor.SnowStone);
                        B(-0.12f, 0.85f, 0.04f, 0.28f, 0.08f, 0.24f, PropColor.SnowdropWhite);
                    }

                    break;

                case BiomeProp.DesertAgave:
                    size = 0.8f + (roll * 0.7f);
                    PropColor blade = pick < 2 ? PropColor.AgaveBlue : PropColor.DryGrass;
                    B(0f, 0.25f, 0f, 0.10f, 0.50f, 0.10f, blade);
                    B(-0.15f, 0.16f, 0f, 0.10f, 0.32f, 0.10f, blade);
                    B(0.15f, 0.18f, 0f, 0.10f, 0.36f, 0.10f, blade);
                    B(0f, 0.15f, -0.15f, 0.10f, 0.30f, 0.10f, blade);
                    B(0f, 0.17f, 0.15f, 0.10f, 0.34f, 0.10f, blade);
                    break;
                case BiomeProp.DesertBarrel:
                    size = 0.8f + (roll * 0.7f);
                    B(0f, 0.17f, 0f, 0.38f, 0.34f, 0.38f, PropColor.BarrelGreen);
                    B(0f, 0.38f, 0f, 0.16f, 0.09f, 0.16f, (pick & 1) == 0 ? PropColor.CactusFlower : PropColor.Dandelion);
                    if (pick < 2)
                    {
                        B(0.32f, 0.10f, 0.16f, 0.24f, 0.20f, 0.24f, PropColor.SaguaroGreen);
                    }

                    break;
                case BiomeProp.DesertTumbleweed:
                    size = 0.8f + (roll * 0.7f);
                    B(0f, 0.19f, 0f, 0.36f, 0.34f, 0.36f, PropColor.Tumbleweed);
                    B(0f, 0.19f, 0f, 0.22f, 0.44f, 0.22f, PropColor.DryGrass);
                    B(0f, 0.19f, 0f, 0.46f, 0.20f, 0.20f, PropColor.Tumbleweed);
                    break;
                case BiomeProp.DesertBone:
                    size = 0.8f + (roll * 0.6f);
                    if (pick == 0)
                    {
                        // 모래에 반쯤 묻힌 갈비뼈.
                        for (int rib = 0; rib < 4; rib++)
                        {
                            float along = -0.36f + (rib * 0.24f);
                            float tall = 0.34f - (Mathf.Abs(rib - 1.5f) * 0.06f);
                            B(along, tall * 0.5f, -0.16f, 0.08f, tall, 0.08f, PropColor.Bone);
                            B(along, tall, 0f, 0.08f, 0.08f, 0.30f, PropColor.Bone);
                        }
                    }
                    else if (pick == 1)
                    {
                        B(0f, 0.05f, 0f, 0.56f, 0.09f, 0.10f, PropColor.Bone);
                        B(-0.28f, 0.07f, 0f, 0.12f, 0.13f, 0.18f, PropColor.Bone);
                        B(0.28f, 0.07f, 0f, 0.12f, 0.13f, 0.18f, PropColor.Bone);
                    }
                    else
                    {
                        B(0f, 0.05f, 0f, 0.50f, 0.10f, 0.36f, PropColor.SandstoneBand);
                        B(0.20f, 0.11f, -0.12f, 0.24f, 0.10f, 0.20f, PropColor.SandChip);
                    }

                    break;
                case BiomeProp.DesertPear:
                    // 부채선인장: 납작한 마디가 어긋나게 얹힌다.
                    size = 0.8f + (roll * 0.7f);
                    B(0f, 0.20f, 0f, 0.40f, 0.40f, 0.14f, PropColor.PearGreen);
                    B(0.20f, 0.50f, 0.02f, 0.30f, 0.32f, 0.13f, PropColor.BarrelGreen);
                    B(-0.20f, 0.46f, -0.02f, 0.26f, 0.28f, 0.13f, PropColor.PearGreen);
                    B(0.24f, 0.70f, 0.02f, 0.10f, 0.09f, 0.10f, PropColor.CactusFlower);
                    if (pick < 2)
                    {
                        B(-0.22f, 0.64f, -0.02f, 0.10f, 0.09f, 0.10f, PropColor.CactusFlower);
                    }

                    break;
                case BiomeProp.DesertRock:
                    size = 0.7f + (roll * roll * 1.6f);
                    B(0f, 0.12f, 0f, 0.90f, 0.24f, 0.70f, PropColor.SandstoneDark);
                    B(0.04f, 0.32f, -0.02f, 0.74f, 0.16f, 0.58f, PropColor.SandstoneBand);
                    if (pick < 3)
                    {
                        B(-0.04f, 0.47f, 0.03f, 0.52f, 0.14f, 0.42f, PropColor.SandChip);
                    }

                    B(0.56f, 0.09f, 0.24f, 0.32f, 0.18f, 0.30f, PropColor.SandstoneBand);
                    break;

                case BiomeProp.VolcanoFireMoss:
                    // 빛나는 면은 끝에만 조금 둔다. 넓게 빛나면 용암·불씨 구멍과 헷갈린다.
                    size = 0.75f + (roll * 0.75f);
                    B(0f, 0.05f, 0f, 0.56f, 0.10f, 0.48f, PropColor.MossRust);
                    B(0.26f, 0.07f, 0.22f, 0.30f, 0.14f, 0.28f, PropColor.BasaltLight);
                    B(-0.16f, 0.15f, -0.06f, 0.16f, 0.16f, 0.16f, PropColor.MossRust);
                    if (pick < 3)
                    {
                        B(-0.16f, 0.26f, -0.06f, 0.10f, 0.07f, 0.10f, PropColor.FireMoss);
                    }

                    break;
                case BiomeProp.VolcanoSulfur:
                    // 유황 굴뚝: 누런 껍질이 층층이 굳은 낮은 원뿔.
                    size = 0.75f + (roll * roll * 1.2f);
                    B(0f, 0.07f, 0f, 0.62f, 0.14f, 0.54f, PropColor.Sulfur);
                    B(0.04f, 0.23f, 0f, 0.36f, 0.20f, 0.32f, PropColor.Sulfur);
                    B(0.06f, 0.38f, 0.02f, 0.18f, 0.14f, 0.18f, PropColor.Pumice);
                    B(-0.40f, 0.05f, 0.24f, 0.24f, 0.10f, 0.22f, pick < 2 ? PropColor.Sulfur : PropColor.BasaltLight);
                    break;
                case BiomeProp.VolcanoObsidian:
                    // 깨진 흑요석 칼날.
                    size = 0.75f + (roll * roll * 1.4f);
                    B(0f, 0.28f, 0f, 0.20f, 0.56f, 0.16f, PropColor.Obsidian);
                    B(0.04f, 0.62f, 0f, 0.10f, 0.16f, 0.10f, PropColor.ObsidianLight);
                    B(0.22f, 0.16f, -0.10f, 0.16f, 0.32f, 0.14f, PropColor.ObsidianLight);
                    B(-0.20f, 0.11f, 0.12f, 0.18f, 0.22f, 0.16f, PropColor.Obsidian);
                    break;
                case BiomeProp.VolcanoAsh:
                    // 바람에 쌓인 재 더미.
                    size = 0.8f + (roll * 0.9f);
                    B(0f, 0.07f, 0f, 0.86f, 0.14f, 0.60f, PropColor.AshCapDark);
                    B(-0.06f, 0.18f, 0.02f, 0.50f, 0.10f, 0.36f, PropColor.AshCapLight);
                    if (pick == 0)
                    {
                        B(0.22f, 0.17f, -0.10f, 0.14f, 0.10f, 0.12f, PropColor.Charred);
                    }

                    break;
                case BiomeProp.VolcanoRock:
                    size = 0.7f + (roll * roll * 1.7f);
                    B(0f, 0.20f, 0f, 0.82f, 0.40f, 0.66f, PropColor.Basalt);
                    B(0.50f, 0.12f, 0.22f, 0.36f, 0.24f, 0.34f, PropColor.BasaltLight);
                    if (pick == 0)
                    {
                        // 속이 아직 뜨거운 바위: 갈라진 틈만 붉다.
                        B(-0.16f, 0.50f, 0f, 0.42f, 0.22f, 0.50f, PropColor.BasaltLight);
                        B(0.12f, 0.43f, 0f, 0.09f, 0.08f, 0.52f, PropColor.Ember);
                    }
                    else
                    {
                        B(0.04f, 0.46f, -0.04f, 0.54f, 0.14f, 0.44f, pick == 1 ? PropColor.AshGray : PropColor.BasaltLight);
                    }

                    break;

                case BiomeProp.CrystalSprout:
                    size = 0.8f + (roll * 0.8f);
                    PropColor sprout = pick < 2 ? PropColor.Amethyst : pick == 2 ? PropColor.MintCrystal : PropColor.SpireLilac;
                    B(0f, 0.20f, 0f, 0.14f, 0.40f, 0.14f, sprout);
                    B(0.16f, 0.13f, -0.08f, 0.12f, 0.26f, 0.12f, sprout);
                    B(-0.10f, 0.09f, 0.14f, 0.11f, 0.18f, 0.11f, PropColor.QuartzWhite);
                    break;
                case BiomeProp.CrystalBell:
                    // 종 모양 수정꽃: 키가 다른 두세 송이.
                    size = 0.8f + (roll * 0.6f);
                    B(0f, 0.19f, 0f, 0.05f, 0.38f, 0.05f, PropColor.MineralLichen);
                    B(0f, 0.42f, 0f, 0.20f, 0.16f, 0.20f, pick < 2 ? PropColor.QuartzWhite : PropColor.SpireLilac);
                    B(0.20f, 0.12f, 0.12f, 0.05f, 0.24f, 0.05f, PropColor.MineralLichen);
                    B(0.20f, 0.28f, 0.12f, 0.15f, 0.12f, 0.15f, PropColor.QuartzWhite);
                    break;
                case BiomeProp.CrystalLichen:
                    size = 0.8f + (roll * 0.8f);
                    B(0f, 0.04f, 0f, 0.56f, 0.08f, 0.46f, PropColor.MineralLichen);
                    B(0.28f, 0.05f, 0.20f, 0.28f, 0.10f, 0.26f, PropColor.HostStoneLight);
                    B(-0.12f, 0.11f, -0.04f, 0.16f, 0.12f, 0.16f, PropColor.MineralLichen);
                    break;
                case BiomeProp.CrystalShard:
                    // 부서져 흩어진 조각과 자갈.
                    size = 0.8f + (roll * 0.8f);
                    B(0f, 0.08f, 0f, 0.30f, 0.16f, 0.20f, pick == 0 ? PropColor.Amethyst : PropColor.ShardClear);
                    B(-0.26f, 0.06f, 0.16f, 0.18f, 0.12f, 0.16f, PropColor.MicaGravel);
                    B(0.24f, 0.05f, -0.16f, 0.14f, 0.10f, 0.14f, PropColor.HostStoneLight);
                    break;
                case BiomeProp.CrystalCluster:
                    // 여러 각기둥이 한 뿌리에서 솟은 다발. 색은 한 다발에 한 계열이다.
                    size = 0.75f + (roll * roll * 1.3f);
                    PropColor prism = pick < 2 ? PropColor.SpireViolet : pick == 2 ? PropColor.SpireMint : PropColor.Amethyst;
                    PropColor tip = pick == 2 ? PropColor.MintCrystal : PropColor.SpireLilac;
                    B(0f, 0.08f, 0f, 0.74f, 0.16f, 0.62f, PropColor.HostStone);
                    B(0f, 0.46f, 0f, 0.22f, 0.76f, 0.22f, prism);
                    B(0f, 0.90f, 0f, 0.13f, 0.14f, 0.13f, tip);
                    B(0.24f, 0.32f, 0.08f, 0.18f, 0.48f, 0.18f, prism);
                    B(0.26f, 0.61f, 0.08f, 0.11f, 0.10f, 0.11f, tip);
                    B(-0.22f, 0.27f, -0.10f, 0.17f, 0.38f, 0.17f, tip);
                    B(-0.06f, 0.21f, 0.26f, 0.14f, 0.28f, 0.14f, prism);
                    break;
                case BiomeProp.CrystalRock:
                    size = 0.7f + (roll * roll * 1.6f);
                    B(0f, 0.20f, 0f, 0.82f, 0.40f, 0.66f, PropColor.HostStone);
                    B(0.02f, 0.45f, -0.04f, 0.56f, 0.12f, 0.44f, PropColor.HostStoneLight);
                    B(0.50f, 0.11f, 0.22f, 0.34f, 0.22f, 0.32f, PropColor.HostStoneLight);
                    if (pick < 3)
                    {
                        PropColor vein = pick == 0 ? PropColor.MintCrystal : PropColor.Amethyst;
                        B(-0.14f, 0.62f, 0.02f, 0.13f, 0.26f, 0.13f, vein);
                        B(0.06f, 0.57f, 0.08f, 0.11f, 0.16f, 0.11f, vein);
                    }

                    break;
            }
        }

        // 넓은 바닥의 무늬 색. 무늬가 없으면 구역의 원래 색이다.
        private int ToneColor(int u, int v, SurfaceZone zone, int waterDepth, int fallback)
        {
            switch (_scatter.GroundToneAt(_surface.SourceColumn(u, v), zone, waterDepth))
            {
                case GroundTone.IcePale: return PC(PropColor.IcePale);
                case GroundTone.IceDeep: return PC(PropColor.IceDeep);
                case GroundTone.IceSeam: return PC(PropColor.IceSeam);
                case GroundTone.WaterShelf: return PC(PropColor.WaterShelf);
                case GroundTone.WaterAbyss: return PC(PropColor.WaterAbyss);
                case GroundTone.WaterRipple: return PC(PropColor.WaterRipple);
                case GroundTone.SnowHollow: return PC(PropColor.SnowHollow);
                case GroundTone.SnowRipple: return PC(PropColor.SnowRipple);
                case GroundTone.SandPale: return PC(PropColor.SandPale);
                case GroundTone.SandCoarse: return PC(PropColor.SandCoarse);
                case GroundTone.SandRipple: return PC(PropColor.SandRipple);
                default: return fallback;
            }
        }

        // 텍스처가 깔린 바닥의 무늬. 구름 그늘을 받지 않는 단색을 섞으면 그늘 속에서 혼자 빛나므로 같은 군계의 텍스처 색만 쓴다.
        private int TexturedToneColor(int u, int v, SurfaceZone zone, bool ashCap, int fallback)
        {
            GroundTone tone = _scatter.GroundToneAt(_surface.SourceColumn(u, v), zone, 0);
            if (ashCap)
            {
                return tone == GroundTone.BasaltScorch ? fallback : CompPale;
            }

            switch (tone)
            {
                case GroundTone.BasaltScorch:
                case GroundTone.HostDark:
                case GroundTone.GrassLush:
                case GroundTone.ForestMoss:
                case GroundTone.MyceliumDark: return CompTreeShadow;
                case GroundTone.BasaltAsh:
                case GroundTone.HostGravel:
                case GroundTone.GrassDry:
                case GroundTone.ForestLitter:
                case GroundTone.MyceliumPale: return CompPale;
                default: return fallback;
            }
        }

        // 수정 스파이어: 굵은 기둥 하나와 곁 기둥 둘셋. 키(4~9칸)와 기우는 쪽, 색 계열이 다르다. 발치는 2x2 칸(충돌과 같다).
        private static void BuildCrystalSpire(Dictionary<Vector3Int, int> voxels, int hash)
        {
            bool mintKind = (hash >> 2) % 4 == 0;
            int body = PC(mintKind ? PropColor.SpireMint : PropColor.SpireViolet);
            int side = PC(mintKind ? PropColor.SpireViolet : PropColor.SpireMint);
            int tip = PC(PropColor.SpireLilac);
            int top = 3 + ((hash >> 4) % 6);
            int turn = (hash >> 8) & 3;

            void Put(int along, int y, int across, int color)
            {
                int x = turn < 2 ? along : across;
                int z = turn < 2 ? across : along;
                voxels[new Vector3Int((turn & 1) == 0 ? x : 1 - x, y, (turn & 1) == 0 ? z : 1 - z)] = color;
            }

            // 키 큰 주 기둥은 중간에서 한 칸 기울고 밑동은 두 칸 굵기다.
            int bend = top > 4 ? top / 2 : top + 1;
            for (int y = 0; y <= top; y++)
            {
                Put(y < bend ? 0 : 1, y, 0, body);
                if (y <= top / 2)
                {
                    Put(1, y, 0, body);
                }
            }

            Put(top + 1 < bend ? 0 : 1, top + 1, 0, tip);
            int second = 1 + (top / 3) + ((hash >> 10) & 1);
            for (int y = 0; y <= second; y++)
            {
                Put(1, y, 1, side);
            }

            Put(1, second + 1, 1, tip);
            int third = (hash >> 11) % 3;
            for (int y = 0; y <= third; y++)
            {
                Put(0, y, 1, tip);
            }

            Put(-1, 0, (hash >> 13) & 1, side);
            if (((hash >> 14) & 1) == 0)
            {
                Put(-1, 1, (hash >> 13) & 1, tip);
                Put(2, 0, 0, body);
            }
            else
            {
                Put((hash >> 15) & 1, 0, 2, body);
            }
        }

        // 탄화 고사목: 키와 가지 수·방향이 다른 검은 줄기. 불씨는 일부 가지 끝에만 남는다.
        private static void BuildCharredSnag(Dictionary<Vector3Int, int> voxels, int hash)
        {
            int bark = PC(PropColor.Charred);
            int ash = PC(PropColor.AshGray);
            int ember = PC(PropColor.Ember);
            int top = 3 + ((hash >> 2) % 5);
            FillVoxels(voxels, 0, 1, 0, 1, 0, 1, bark);
            FillVoxels(voxels, (hash >> 5) & 1, (hash >> 5) & 1, 2, top, 0, 1, bark);
            voxels[new Vector3Int((hash >> 5) & 1, top + 1, (hash >> 6) & 1)] = (hash >> 7) % 3 == 0 ? ember : bark;
            int branches = top < 4 ? 1 : 2 + ((hash >> 9) & 1);
            for (int i = 0; i < branches; i++)
            {
                int low = Mathf.Min(top, 2 + i);
                bool left = ((hash >> (10 + i)) & 1) == 0;
                int depth = (hash >> (13 + i)) & 1;
                bool alongZ = i == 2;
                int near = left ? -1 : 2;
                int far = left ? -2 : 3;
                voxels[alongZ ? new Vector3Int(depth, low, near) : new Vector3Int(near, low, depth)] = bark;
                voxels[alongZ ? new Vector3Int(depth, low, near == -1 ? 0 : 1) : new Vector3Int(near == -1 ? 0 : 1, low, depth)] = bark;
                voxels[alongZ ? new Vector3Int(depth, low + 1, far) : new Vector3Int(far, low + 1, depth)] = bark;
                voxels[alongZ ? new Vector3Int(depth, low, far) : new Vector3Int(far, low, depth)] = bark;
                if ((hash >> (16 + i)) % 3 == 0)
                {
                    voxels[alongZ ? new Vector3Int(depth, low + 2, far) : new Vector3Int(far, low + 2, depth)] = ember;
                }
            }

            // 밑동에 쌓인 재.
            voxels[new Vector3Int(-1, 0, (hash >> 19) & 1)] = ash;
            voxels[new Vector3Int((hash >> 20) & 1, 0, 2)] = ash;
        }

        // 설원 침엽수: 눈과 침엽이 번갈아 쌓이는 층. 키 세 가지가 섞여 숲의 윤곽이 들쭉날쭉하다. 색은 3단 명암의 첫 번호다.
        private static void BuildSnowPine(Dictionary<Vector3Int, int> voxels, int hash)
        {
            int tiers = 2 + ((hash >> 4) % 3);
            FillVoxels(voxels, 0, 1, 0, 1, 0, 1, Wood);
            int y = 2;
            for (int tier = 0; tier < tiers; tier++)
            {
                int reach = tier == tiers - 1 ? 1 : 2;
                AddLayer(voxels, y, reach, true, LeafPine);
                AddLayer(voxels, y + 1, reach - 1, reach > 1, (hash >> (7 + tier)) % 3 == 0 ? LeafPine : Snow);
                y += 2;
            }

            voxels[new Vector3Int((hash >> 2) & 1, y, (hash >> 3) & 1)] = Snow;

            // 맨 아래 가지 끝에 얹힌 눈.
            for (int i = -1; i <= 2; i++)
            {
                if (((hash >> (i + 10)) & 1) == 0)
                {
                    voxels[new Vector3Int(i, 3, tiers > 1 ? -2 : -1)] = Snow;
                    voxels[new Vector3Int(tiers > 1 ? 3 : 2, 3, i)] = Snow;
                }
            }
        }

        // 기둥선인장(2026-12-20 사막 퀄리티 업): 키 5~10칸의 능선 몸통 위에 둥근 머리, 높이를 엇갈린 L자 팔 1~3개, 꽃 색 변주(분홍·노랑·주황).
        // 네 번에 한 번은 낮고 둥근 통선인장이다. 발치는 언제나 2x2 칸(충돌과 같다). PROVISIONAL(확정 아님).
        private static void BuildSaguaro(Dictionary<Vector3Int, int> voxels, int hash)
        {
            // 몸 색 변주: 진한 초록 / 청록 / 연두. 가시 점은 모래빛 한 칸씩.
            int tone = (hash >> 26) % 3;
            int body = PC(tone == 1 ? PropColor.AgaveBlue : PropColor.SaguaroGreen);
            int shade = PC(PropColor.SaguaroDark);
            int light = PC(tone == 2 ? PropColor.BarrelGreen : PropColor.PearGreen);
            int spine = PC(PropColor.DryGrass);
            int flowerRoll = (hash >> 20) % 4;
            int flower = PC(flowerRoll < 2 ? PropColor.CactusFlower : flowerRoll == 2 ? PropColor.Dandelion : PropColor.CapApricot);

            if (((hash >> 3) & 3) == 0)
            {
                // 통선인장: 가운데가 불룩한 짧은 몸통, 꼭대기에 꽃 고리.
                int height = 2 + ((hash >> 6) & 1);
                FillVoxels(voxels, 0, 1, 0, height, 0, 1, body);
                voxels[new Vector3Int(1, height, 1)] = shade;
                for (int y = 1; y < height; y++)
                {
                    voxels[new Vector3Int(-1, y, 0)] = light;
                    voxels[new Vector3Int(-1, y, 1)] = body;
                    voxels[new Vector3Int(2, y, 0)] = body;
                    voxels[new Vector3Int(2, y, 1)] = shade;
                    voxels[new Vector3Int(0, y, -1)] = light;
                    voxels[new Vector3Int(1, y, -1)] = body;
                    voxels[new Vector3Int(0, y, 2)] = body;
                    voxels[new Vector3Int(1, y, 2)] = shade;
                }

                voxels[new Vector3Int(0, height + 1, 0)] = flower;
                voxels[new Vector3Int(1, height + 1, 1)] = flower;
                if (((hash >> 8) & 1) == 0)
                {
                    voxels[new Vector3Int(1, height + 1, 0)] = flower;
                }

                return;
            }

            int top = 5 + ((hash >> 2) % 6);
            for (int y = 0; y <= top; y++)
            {
                voxels[new Vector3Int(0, y, 0)] = light;
                voxels[new Vector3Int(1, y, 0)] = (y & 1) == 0 ? body : light;
                voxels[new Vector3Int(0, y, 1)] = (y & 1) == 0 ? light : body;
                voxels[new Vector3Int(1, y, 1)] = shade;
                if (y % 3 == 1 && y > 1)
                {
                    voxels[new Vector3Int(0, y, 0)] = spine;
                }
            }

            // 둥근 머리: 꼭대기 한 칸 위는 앞쪽 두 칸만 남겨 뭉툭하게 마감한다.
            voxels[new Vector3Int(0, top + 1, 0)] = body;
            voxels[new Vector3Int(1, top + 1, 0)] = body;
            voxels[new Vector3Int(0, top + 1, 1)] = shade;
            if ((hash >> 5) % 4 != 0)
            {
                voxels[new Vector3Int((hash >> 6) & 1, top + 2, (hash >> 7) & 1)] = flower;
            }

            int arms = (hash >> 8) % 9 == 0 ? 0 : 1 + ((hash >> 12) % 3);
            for (int arm = 0; arm < arms; arm++)
            {
                // 팔 0: -x쪽, 1: +x쪽, 2: -z쪽. 높이를 엇갈려 서로 겹치지 않게 한다.
                int low = Mathf.Clamp(2 + (arm * 2) + ((hash >> (14 + arm)) & 1), 2, Mathf.Max(2, top - 3));
                int rise = 2 + ((hash >> (17 + arm)) % 3);
                int high = Mathf.Min(top, low + rise);
                int depth = (hash >> (22 + arm)) & 1;
                for (int reach = 1; reach <= 2; reach++)
                {
                    Vector3Int stub = arm == 0 ? new Vector3Int(-reach, low, depth)
                        : arm == 1 ? new Vector3Int(1 + reach, low, depth)
                        : new Vector3Int(depth, low, -reach);
                    voxels[stub] = reach == 1 ? shade : body;
                }

                for (int y = low; y <= high; y++)
                {
                    Vector3Int stem = arm == 0 ? new Vector3Int(-2, y, depth)
                        : arm == 1 ? new Vector3Int(3, y, depth)
                        : new Vector3Int(depth, y, -2);
                    voxels[stem] = (y & 1) == 0 ? body : light;
                }

                Vector3Int bud = arm == 0 ? new Vector3Int(-2, high + 1, depth)
                    : arm == 1 ? new Vector3Int(3, high + 1, depth)
                    : new Vector3Int(depth, high + 1, -2);
                voxels[bud] = (hash >> (25 + arm)) % 3 == 0 ? flower : body;
            }
        }

        // 줄무늬 사암 기둥: 메사에서 떨어져 나온 바위 탑. 위쪽 갓이 한 칸 넓어 바람에 깎인 모양이다. 발치는 2x2 칸(충돌과 같다).
        private static void BuildSandstonePillar(Dictionary<Vector3Int, int> voxels, int hash)
        {
            int dark = PC(PropColor.SandstoneDark);
            int band = PC(PropColor.SandstoneBand);
            int pale = PC(PropColor.SandChip);
            int top = 3 + ((hash >> 2) % 4);
            for (int y = 0; y <= top; y++)
            {
                FillVoxels(voxels, 0, 1, y, y, 0, 1, (y + (hash >> 6)) % 3 == 0 ? dark : (y + (hash >> 6)) % 3 == 1 ? band : pale);
            }

            AddLayer(voxels, top, 1, true, band);
            FillVoxels(voxels, 0, 1, top + 1, top + 1, 0, 1, pale);
            if (((hash >> 9) & 1) == 0)
            {
                voxels[new Vector3Int(0, top + 1, 0)] = dark;
                voxels[new Vector3Int(0, top + 2, 0)] = pale;
            }

            voxels[new Vector3Int(-1, 0, (hash >> 10) & 1)] = dark;
            voxels[new Vector3Int((hash >> 11) & 1, 0, 2)] = band;
        }

        // 비스듬히 치켜든 유빙 갈빗대. 높이(4~9칸)와 기우는 쪽이 달라 한 무리가 부챗살처럼 보인다. 발치는 항상 2x2 칸(충돌과 같다).
        private static void BuildIceRib(Dictionary<Vector3Int, int> voxels, int hash)
        {
            int a = PC(PropColor.IceRibA);
            int b = PC(PropColor.IceRibB);
            if ((hash >> 11) % 3 == 0)
            {
                // 얼음 봉우리: 갈빗대 사이에 섞여 무리의 윤곽을 낮고 굵게 바꾼다.
                int peak = 2 + ((hash >> 2) % 3);
                FillVoxels(voxels, 0, 1, 0, peak, 0, 1, a);
                FillVoxels(voxels, 0, 1, peak, peak, 0, 1, b);
                voxels[new Vector3Int((hash >> 5) & 1, peak + 1, (hash >> 6) & 1)] = b;
                FillVoxels(voxels, -1, -1, 0, peak / 2, 0, 1, b);
                voxels[new Vector3Int(2, 0, (hash >> 7) & 1)] = a;
                voxels[new Vector3Int((hash >> 8) & 1, 0, 2)] = b;
                return;
            }

            int top = 3 + ((hash >> 2) % 6);
            int turn = (hash >> 6) & 3;

            void Put(int along, int y, int across, int color)
            {
                int x = turn < 2 ? along : across;
                int z = turn < 2 ? across : along;
                voxels[new Vector3Int((turn & 1) == 0 ? x : 1 - x, y, (turn & 1) == 0 ? z : 1 - z)] = color;
            }

            for (int y = 0; y <= top; y++)
            {
                int color = (y & 1) == 0 ? a : b;
                Put(y / 2, y, 0, color);
                Put(y / 2, y, 1, color);
            }

            for (int across = 0; across <= 1; across++)
            {
                Put(0, 0, across, a);
                Put(1, 0, across, a);
            }

            Put((top + 1) / 2, top + 1, (hash >> 8) & 1, b);
            Put(2, 0, -1, b);
            if (top > 5)
            {
                Put(2, 1, -1, a);
                Put(-1, 0, 1, b);
            }
        }
    }
}
