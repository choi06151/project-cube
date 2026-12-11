using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 탐험 뷰의 군계 전용 대형 오브젝트와 소품 4종 복셀(명세 docs/design/군계-시각정체성-명세.md).
    /// 초원 나무·풀·꽃에 색만 입혀 쓰던 방식을 폐기하고, 군계마다 자기 모양·자기 색을 쓴다.
    /// 어느 군계의 어느 구역에 무엇을 놓는지는 순수 계산(<see cref="DetailScatter"/>)이 정하고, 여기는 모양만 만든다.
    /// PROVISIONAL(확정 아님): 모든 크기·색은 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        /// <summary>군계 전용 소품·대형 오브젝트용 색(군계별로 묶음). 번호는 팔레트 순서와 같다.</summary>
        private enum PropColor
        {
            // 초원
            MeadowGrass, MeadowSeed, Daisy, Dandelion, Clover, WhiteShroom, StepStone,
            // 숲
            FernTeal, FernDark, LilyWhite, BerryRed, BracketTan, LeafBrown, LeafOrange, ConeBrown,
            // 설원
            SnowStraw, SnowdropWhite, RowanRed, GrayLichen, SnowLump, FrostStone,
            // 빙판
            FrostWhite, IceShard, IceCrack, KelpRed, IceRibA, IceRibB,
            // 화산
            FireMoss, AshLichen, Sulfur, Obsidian, Pumice, AshGray, Ember, Charred, ObsidianLight, Basalt, BasaltLight,
            // 호수
            ReedTan, Cattail, PadGreen, LilyPink, BlueShroom, Pebble, Shell, WillowLeaf, WillowDark, Driftwood,
            // 사막
            AgaveBlue, DryGrass, BarrelGreen, CactusFlower, Tumbleweed, Bone, SandChip, SaguaroGreen, SaguaroDark,
            // 수정
            Amethyst, MintCrystal, QuartzWhite, MineralLichen, MicaGravel, SpireViolet, SpireLilac, SpireMint, ShardClear,
            // 버섯 숲
            SporeMoss, LaceWhite, AmanitaRed, SporeWhite, Puffball, GlowTeal, Chanterelle, MyceliumTeal, RottenBark,
            CapRose, CapApricot, CapPlum, StemCream,
            Count,
        }

        private const int PropBase = ZoneBase + ZoneColorCount;
        private const int PropColorCount = (int)PropColor.Count;

        private static int PC(PropColor color)
        {
            return PropBase + (int)color;
        }

        private static Color PropColorValue(PropColor color)
        {
            switch (color)
            {
                case PropColor.MeadowGrass: return new Color(0.56f, 0.70f, 0.38f);
                case PropColor.MeadowSeed: return new Color(0.84f, 0.78f, 0.46f);
                case PropColor.Daisy: return new Color(0.98f, 0.98f, 0.94f);
                case PropColor.Dandelion: return new Color(0.98f, 0.84f, 0.24f);
                case PropColor.Clover: return new Color(0.92f, 0.62f, 0.74f);
                case PropColor.WhiteShroom: return new Color(0.94f, 0.92f, 0.86f);
                case PropColor.StepStone: return new Color(0.74f, 0.70f, 0.62f);

                case PropColor.FernTeal: return new Color(0.20f, 0.54f, 0.42f);
                case PropColor.FernDark: return new Color(0.13f, 0.40f, 0.32f);
                case PropColor.LilyWhite: return new Color(0.96f, 0.96f, 0.90f);
                case PropColor.BerryRed: return new Color(0.80f, 0.16f, 0.20f);
                case PropColor.BracketTan: return new Color(0.82f, 0.62f, 0.28f);
                case PropColor.LeafBrown: return new Color(0.62f, 0.36f, 0.16f);
                case PropColor.LeafOrange: return new Color(0.88f, 0.50f, 0.16f);
                case PropColor.ConeBrown: return new Color(0.46f, 0.30f, 0.20f);

                case PropColor.SnowStraw: return new Color(0.82f, 0.76f, 0.58f);
                case PropColor.SnowdropWhite: return new Color(0.99f, 1.00f, 1.00f);
                case PropColor.RowanRed: return new Color(0.84f, 0.22f, 0.22f);
                case PropColor.GrayLichen: return new Color(0.58f, 0.66f, 0.58f);
                case PropColor.SnowLump: return new Color(0.94f, 0.96f, 1.00f);
                case PropColor.FrostStone: return new Color(0.62f, 0.68f, 0.80f);

                case PropColor.FrostWhite: return new Color(0.94f, 0.98f, 1.00f);
                case PropColor.IceShard: return new Color(0.62f, 0.88f, 0.98f);
                case PropColor.IceCrack: return new Color(0.96f, 0.99f, 1.00f);
                case PropColor.KelpRed: return new Color(0.42f, 0.10f, 0.20f);
                case PropColor.IceRibA: return new Color(0.58f, 0.84f, 0.92f);
                case PropColor.IceRibB: return new Color(0.82f, 0.95f, 0.99f);

                case PropColor.FireMoss: return new Color(1.00f, 0.44f, 0.10f);
                case PropColor.AshLichen: return new Color(0.64f, 0.64f, 0.62f);
                case PropColor.Sulfur: return new Color(0.80f, 0.70f, 0.16f);
                case PropColor.Obsidian: return new Color(0.07f, 0.07f, 0.10f);
                case PropColor.Pumice: return new Color(0.44f, 0.42f, 0.42f);
                case PropColor.AshGray: return new Color(0.48f, 0.48f, 0.49f);
                case PropColor.Ember: return new Color(0.82f, 0.30f, 0.08f);
                case PropColor.Charred: return new Color(0.12f, 0.09f, 0.09f);
                case PropColor.ObsidianLight: return new Color(0.18f, 0.16f, 0.24f);
                case PropColor.Basalt: return new Color(0.17f, 0.16f, 0.17f);
                case PropColor.BasaltLight: return new Color(0.27f, 0.25f, 0.26f);

                case PropColor.ReedTan: return new Color(0.72f, 0.60f, 0.30f);
                case PropColor.Cattail: return new Color(0.44f, 0.27f, 0.16f);
                case PropColor.PadGreen: return new Color(0.30f, 0.64f, 0.36f);
                case PropColor.LilyPink: return new Color(0.98f, 0.74f, 0.84f);
                case PropColor.BlueShroom: return new Color(0.52f, 0.64f, 0.70f);
                case PropColor.Pebble: return new Color(0.68f, 0.70f, 0.70f);
                case PropColor.Shell: return new Color(0.96f, 0.90f, 0.78f);
                case PropColor.WillowLeaf: return new Color(0.64f, 0.78f, 0.42f);
                case PropColor.WillowDark: return new Color(0.46f, 0.62f, 0.34f);
                case PropColor.Driftwood: return new Color(0.56f, 0.46f, 0.36f);

                case PropColor.AgaveBlue: return new Color(0.46f, 0.64f, 0.52f);
                case PropColor.DryGrass: return new Color(0.82f, 0.72f, 0.44f);
                case PropColor.BarrelGreen: return new Color(0.42f, 0.64f, 0.40f);
                case PropColor.CactusFlower: return new Color(0.94f, 0.30f, 0.58f);
                case PropColor.Tumbleweed: return new Color(0.76f, 0.60f, 0.36f);
                case PropColor.Bone: return new Color(0.95f, 0.92f, 0.84f);
                case PropColor.SandChip: return new Color(0.84f, 0.58f, 0.40f);
                case PropColor.SaguaroGreen: return new Color(0.38f, 0.60f, 0.36f);
                case PropColor.SaguaroDark: return new Color(0.30f, 0.48f, 0.30f);

                case PropColor.Amethyst: return new Color(0.72f, 0.52f, 0.96f);
                case PropColor.MintCrystal: return new Color(0.55f, 0.92f, 0.82f);
                case PropColor.QuartzWhite: return new Color(0.90f, 0.93f, 0.99f);
                case PropColor.MineralLichen: return new Color(0.52f, 0.64f, 0.72f);
                case PropColor.MicaGravel: return new Color(0.62f, 0.60f, 0.68f);
                case PropColor.SpireViolet: return new Color(0.62f, 0.44f, 0.90f);
                case PropColor.SpireLilac: return new Color(0.80f, 0.68f, 0.96f);
                case PropColor.SpireMint: return new Color(0.52f, 0.86f, 0.76f);
                case PropColor.ShardClear: return new Color(0.88f, 0.84f, 0.98f);

                case PropColor.SporeMoss: return new Color(0.30f, 0.62f, 0.58f);
                case PropColor.LaceWhite: return new Color(0.97f, 0.93f, 0.95f);
                case PropColor.AmanitaRed: return new Color(0.88f, 0.22f, 0.24f);
                case PropColor.SporeWhite: return new Color(0.99f, 0.97f, 0.93f);
                case PropColor.Puffball: return new Color(0.94f, 0.93f, 0.90f);
                case PropColor.GlowTeal: return new Color(0.30f, 0.96f, 0.82f);
                case PropColor.Chanterelle: return new Color(0.98f, 0.72f, 0.40f);
                case PropColor.MyceliumTeal: return new Color(0.24f, 0.64f, 0.60f);
                case PropColor.RottenBark: return new Color(0.38f, 0.27f, 0.21f);
                case PropColor.CapRose: return new Color(0.90f, 0.56f, 0.64f);
                case PropColor.CapApricot: return new Color(0.84f, 0.60f, 0.42f);
                case PropColor.CapPlum: return new Color(0.60f, 0.36f, 0.52f);
                default: return new Color(0.95f, 0.91f, 0.83f); // StemCream
            }
        }

        // 스스로 빛나는 색(불꽃 이끼·불씨·발광 버섯). 재질에서 발광을 켠다.
        private static bool IsEmissiveProp(int paletteIndex)
        {
            int rel = paletteIndex - PropBase;
            return rel == (int)PropColor.FireMoss || rel == (int)PropColor.Ember || rel == (int)PropColor.GlowTeal;
        }

        // ── 소품 4종 ──

        // 소품 한 개의 모양. 위치·크기는 소품 단위(PropScale 블록), up 은 땅에서 상자 중심까지의 높이다.
        private void AddBiomeProp(MeshBuilder builder, int u, int v, int height, BiomeProp prop, int hash)
        {
            float ou = 0.25f + ((hash >> 4) % 100 * 0.005f);
            float ov = 0.25f + ((hash >> 11) % 100 * 0.005f);
            int pick = (hash >> 7) % 4;

            void B(float du, float up, float dv, float sx, float sy, float sz, PropColor color)
            {
                float cu = u + (du * PropScale);
                float cv = v + (dv * PropScale);
                builder.AddBox(ToPosition(cu, height + (up * PropScale), cv), new Vector3(sx, sy, sz) * PropScale, PC(color), BasisAt(cu, cv));
            }

            void Mushroom(float du, float dv, float scale, PropColor cap, PropColor stem, PropColor spot, bool spots)
            {
                B(du, 0.09f * scale, dv, 0.12f * scale, 0.18f * scale, 0.12f * scale, stem);
                B(du, 0.22f * scale, dv, 0.34f * scale, 0.10f * scale, 0.34f * scale, cap);
                if (spots)
                {
                    B(du - (0.06f * scale), 0.29f * scale, dv, 0.07f * scale, 0.04f * scale, 0.07f * scale, spot);
                    B(du + (0.07f * scale), 0.29f * scale, dv + (0.05f * scale), 0.06f * scale, 0.04f * scale, 0.06f * scale, spot);
                }
            }

            switch (prop)
            {
                // 초원
                case BiomeProp.MeadowTuft:
                    B(ou, 0.28f, ov, 0.10f, 0.56f, 0.10f, PropColor.MeadowGrass);
                    B(ou + 0.14f, 0.20f, ov + 0.06f, 0.09f, 0.40f, 0.09f, PropColor.MeadowGrass);
                    B(ou - 0.10f, 0.24f, ov + 0.12f, 0.09f, 0.48f, 0.09f, PropColor.MeadowGrass);
                    B(ou, 0.60f, ov, 0.14f, 0.10f, 0.14f, PropColor.MeadowSeed);
                    break;
                case BiomeProp.MeadowFlower:
                    PropColor petal = pick == 0 ? PropColor.Dandelion : pick == 1 ? PropColor.Clover : PropColor.Daisy;
                    B(ou, 0.16f, ov, 0.06f, 0.32f, 0.06f, PropColor.MeadowGrass);
                    B(ou, 0.36f, ov, 0.22f, 0.10f, 0.22f, petal);
                    B(ou, 0.43f, ov, 0.09f, 0.06f, 0.09f, PropColor.Dandelion);
                    break;
                case BiomeProp.MeadowMushroom:
                    Mushroom(ou, ov, 1f, PropColor.WhiteShroom, PropColor.StemCream, PropColor.WhiteShroom, false);
                    Mushroom(ou + 0.2f, ov + 0.1f, 0.7f, PropColor.WhiteShroom, PropColor.StemCream, PropColor.WhiteShroom, false);
                    break;
                case BiomeProp.MeadowStepStone:
                    B(0.5f, 0.04f, 0.5f, 0.56f, 0.08f, 0.44f, PropColor.StepStone);
                    break;

                // 숲
                case BiomeProp.ForestFern:
                    B(0.5f, 0.10f, 0.5f, 0.56f, 0.06f, 0.16f, PropColor.FernTeal);
                    B(0.5f, 0.15f, 0.5f, 0.16f, 0.06f, 0.56f, PropColor.FernDark);
                    B(0.5f, 0.22f, 0.5f, 0.16f, 0.14f, 0.16f, PropColor.FernTeal);
                    break;
                case BiomeProp.ForestBerry:
                    B(0.5f, 0.17f, 0.5f, 0.50f, 0.34f, 0.46f, PropColor.FernDark);
                    if (pick < 2)
                    {
                        B(0.40f, 0.36f, 0.45f, 0.09f, 0.09f, 0.09f, PropColor.BerryRed);
                        B(0.58f, 0.30f, 0.56f, 0.09f, 0.09f, 0.09f, PropColor.BerryRed);
                        B(0.52f, 0.38f, 0.38f, 0.08f, 0.08f, 0.08f, PropColor.BerryRed);
                    }
                    else
                    {
                        B(0.42f, 0.38f, 0.46f, 0.07f, 0.12f, 0.07f, PropColor.LilyWhite);
                        B(0.56f, 0.38f, 0.54f, 0.07f, 0.12f, 0.07f, PropColor.LilyWhite);
                    }

                    break;
                case BiomeProp.ForestBracket:
                    B(0.5f, 0.13f, 0.5f, 0.30f, 0.26f, 0.30f, PropColor.Cattail);
                    B(0.5f, 0.12f, 0.34f, 0.26f, 0.05f, 0.14f, PropColor.BracketTan);
                    B(0.5f, 0.20f, 0.66f, 0.22f, 0.05f, 0.14f, PropColor.BracketTan);
                    B(0.34f, 0.16f, 0.5f, 0.14f, 0.05f, 0.22f, PropColor.BracketTan);
                    break;
                case BiomeProp.ForestLeafPile:
                    B(0.5f, 0.05f, 0.5f, 0.70f, 0.10f, 0.62f, PropColor.LeafBrown);
                    B(0.46f, 0.12f, 0.52f, 0.40f, 0.07f, 0.34f, PropColor.LeafOrange);
                    B(0.70f, 0.08f, 0.30f, 0.10f, 0.10f, 0.14f, PropColor.ConeBrown);
                    break;

                // 설원
                case BiomeProp.SnowReed:
                    B(ou, 0.26f, ov, 0.06f, 0.52f, 0.06f, PropColor.SnowStraw);
                    B(ou + 0.12f, 0.20f, ov + 0.08f, 0.06f, 0.40f, 0.06f, PropColor.SnowStraw);
                    B(ou - 0.10f, 0.22f, ov + 0.12f, 0.06f, 0.44f, 0.06f, PropColor.SnowStraw);
                    break;
                case BiomeProp.SnowDrop:
                    if (pick < 2)
                    {
                        B(ou, 0.12f, ov, 0.05f, 0.24f, 0.05f, PropColor.GrayLichen);
                        B(ou, 0.27f, ov, 0.14f, 0.12f, 0.14f, PropColor.SnowdropWhite);
                    }
                    else
                    {
                        B(ou, 0.15f, ov, 0.34f, 0.30f, 0.30f, PropColor.FernDark);
                        B(ou - 0.06f, 0.34f, ov, 0.08f, 0.08f, 0.08f, PropColor.RowanRed);
                        B(ou + 0.07f, 0.32f, ov + 0.05f, 0.08f, 0.08f, 0.08f, PropColor.RowanRed);
                    }

                    break;
                case BiomeProp.SnowLichen:
                    B(0.5f, 0.11f, 0.5f, 0.34f, 0.22f, 0.30f, PropColor.FrostStone);
                    B(0.5f, 0.24f, 0.5f, 0.26f, 0.04f, 0.22f, PropColor.GrayLichen);
                    break;
                case BiomeProp.SnowBall:
                    if (pick < 2)
                    {
                        B(0.46f, 0.13f, 0.5f, 0.30f, 0.26f, 0.30f, PropColor.SnowLump);
                        B(0.62f, 0.09f, 0.42f, 0.18f, 0.18f, 0.18f, PropColor.SnowLump);
                    }
                    else
                    {
                        B(0.5f, 0.12f, 0.5f, 0.34f, 0.24f, 0.30f, PropColor.FrostStone);
                    }

                    break;

                // 빙판
                case BiomeProp.IceFrostFlower:
                    B(0.5f, 0.05f, 0.5f, 0.44f, 0.06f, 0.07f, PropColor.FrostWhite);
                    B(0.5f, 0.05f, 0.5f, 0.07f, 0.06f, 0.44f, PropColor.FrostWhite);
                    B(0.5f, 0.12f, 0.5f, 0.16f, 0.10f, 0.16f, PropColor.IceRibB);
                    break;
                case BiomeProp.IceShard:
                    B(0.5f, 0.16f, 0.5f, 0.18f, 0.32f, 0.16f, PropColor.IceShard);
                    B(0.54f, 0.38f, 0.5f, 0.10f, 0.14f, 0.09f, PropColor.IceRibB);
                    B(0.68f, 0.07f, 0.40f, 0.10f, 0.14f, 0.08f, PropColor.IceShard);
                    break;
                case BiomeProp.IceCrack:
                    B(0.5f, 0.015f, 0.5f, 0.84f, 0.03f, 0.05f, PropColor.IceCrack);
                    B(0.52f, 0.015f, 0.5f, 0.05f, 0.03f, 0.50f, PropColor.IceCrack);
                    B(0.30f, 0.02f, 0.66f, 0.08f, 0.04f, 0.08f, PropColor.IceCrack);
                    break;
                case BiomeProp.PolarKelp:
                    B(0.42f, 0.22f, 0.5f, 0.09f, 0.44f, 0.09f, PropColor.KelpRed);
                    B(0.54f, 0.16f, 0.44f, 0.09f, 0.32f, 0.09f, PropColor.KelpRed);
                    B(0.50f, 0.18f, 0.60f, 0.09f, 0.36f, 0.09f, PropColor.KelpRed);
                    break;

                // 화산
                case BiomeProp.VolcanoFireMoss:
                    B(0.5f, 0.05f, 0.5f, 0.36f, 0.10f, 0.34f, PropColor.FireMoss);
                    B(0.42f, 0.14f, 0.46f, 0.10f, 0.12f, 0.10f, PropColor.FireMoss);
                    B(0.60f, 0.12f, 0.56f, 0.09f, 0.10f, 0.09f, PropColor.AshLichen);
                    break;
                case BiomeProp.VolcanoSulfur:
                    B(0.46f, 0.09f, 0.5f, 0.18f, 0.18f, 0.18f, PropColor.Sulfur);
                    B(0.60f, 0.07f, 0.44f, 0.12f, 0.14f, 0.12f, PropColor.Sulfur);
                    B(0.50f, 0.24f, 0.52f, 0.10f, 0.12f, 0.10f, PropColor.Sulfur);
                    break;
                case BiomeProp.VolcanoObsidian:
                    B(0.46f, 0.17f, 0.5f, 0.18f, 0.34f, 0.14f, PropColor.Obsidian);
                    B(0.66f, 0.11f, 0.44f, 0.26f, 0.22f, 0.24f, PropColor.Pumice);
                    break;
                case BiomeProp.VolcanoAsh:
                    B(0.5f, 0.06f, 0.5f, 0.62f, 0.12f, 0.52f, PropColor.AshGray);
                    B(0.46f, 0.14f, 0.5f, 0.34f, 0.08f, 0.28f, PropColor.AshLichen);
                    B(0.60f, 0.40f + ((hash % 5) * 0.04f), 0.42f, 0.05f, 0.05f, 0.05f, PropColor.Ember);
                    break;

                // 호수
                case BiomeProp.LakeReed:
                    B(ou, 0.46f, ov, 0.07f, 0.92f, 0.07f, PropColor.ReedTan);
                    B(ou + 0.14f, 0.38f, ov + 0.06f, 0.07f, 0.76f, 0.07f, PropColor.ReedTan);
                    B(ou - 0.10f, 0.42f, ov + 0.12f, 0.07f, 0.84f, 0.07f, PropColor.ReedTan);
                    B(ou + 0.14f, 0.82f, ov + 0.06f, 0.11f, 0.20f, 0.11f, PropColor.Cattail);
                    break;
                case BiomeProp.LakeLily:
                    B(0.5f, 0.02f, 0.5f, 0.50f, 0.04f, 0.50f, PropColor.PadGreen);
                    B(0.5f, 0.08f, 0.5f, 0.15f, 0.10f, 0.15f, PropColor.LilyPink);
                    break;
                case BiomeProp.LakeMossShroom:
                    Mushroom(0.5f, 0.5f, 0.9f, PropColor.BlueShroom, PropColor.StemCream, PropColor.BlueShroom, false);
                    break;
                case BiomeProp.LakePebble:
                    B(0.42f, 0.10f, 0.5f, 0.22f, 0.20f, 0.20f, PropColor.Pebble);
                    B(0.62f, 0.07f, 0.42f, 0.14f, 0.14f, 0.14f, PropColor.Pebble);
                    B(0.54f, 0.04f, 0.66f, 0.12f, 0.08f, 0.10f, PropColor.Shell);
                    break;

                // 사막
                case BiomeProp.DesertAgave:
                    PropColor blade = pick < 2 ? PropColor.AgaveBlue : PropColor.DryGrass;
                    B(0.5f, 0.22f, 0.5f, 0.10f, 0.44f, 0.10f, blade);
                    B(0.38f, 0.16f, 0.5f, 0.10f, 0.32f, 0.10f, blade);
                    B(0.62f, 0.16f, 0.5f, 0.10f, 0.32f, 0.10f, blade);
                    B(0.5f, 0.16f, 0.38f, 0.10f, 0.32f, 0.10f, blade);
                    B(0.5f, 0.16f, 0.62f, 0.10f, 0.32f, 0.10f, blade);
                    break;
                case BiomeProp.DesertBarrel:
                    B(0.5f, 0.15f, 0.5f, 0.34f, 0.30f, 0.34f, PropColor.BarrelGreen);
                    B(0.5f, 0.34f, 0.5f, 0.14f, 0.08f, 0.14f, pick < 2 ? PropColor.CactusFlower : PropColor.Dandelion);
                    break;
                case BiomeProp.DesertTumbleweed:
                    B(0.5f, 0.17f, 0.5f, 0.34f, 0.30f, 0.34f, PropColor.Tumbleweed);
                    B(0.5f, 0.17f, 0.5f, 0.22f, 0.40f, 0.22f, PropColor.SandChip);
                    B(0.5f, 0.17f, 0.5f, 0.42f, 0.18f, 0.18f, PropColor.Tumbleweed);
                    break;
                case BiomeProp.DesertBone:
                    if (pick < 2)
                    {
                        B(0.5f, 0.05f, 0.5f, 0.56f, 0.08f, 0.09f, PropColor.Bone);
                        B(0.24f, 0.07f, 0.5f, 0.11f, 0.12f, 0.14f, PropColor.Bone);
                        B(0.76f, 0.07f, 0.5f, 0.11f, 0.12f, 0.14f, PropColor.Bone);
                    }
                    else
                    {
                        B(0.5f, 0.04f, 0.5f, 0.42f, 0.07f, 0.30f, PropColor.SandChip);
                        B(0.64f, 0.07f, 0.40f, 0.20f, 0.07f, 0.16f, PropColor.SandChip);
                    }

                    break;

                // 수정
                case BiomeProp.CrystalSprout:
                    PropColor tone = pick < 2 ? PropColor.Amethyst : PropColor.MintCrystal;
                    B(0.42f, 0.15f, 0.5f, 0.12f, 0.30f, 0.12f, tone);
                    B(0.56f, 0.10f, 0.44f, 0.10f, 0.20f, 0.10f, tone);
                    B(0.50f, 0.07f, 0.60f, 0.09f, 0.14f, 0.09f, PropColor.QuartzWhite);
                    break;
                case BiomeProp.CrystalBell:
                    B(0.5f, 0.15f, 0.5f, 0.05f, 0.30f, 0.05f, PropColor.MicaGravel);
                    B(0.5f, 0.34f, 0.5f, 0.20f, 0.16f, 0.20f, PropColor.QuartzWhite);
                    break;
                case BiomeProp.CrystalLichen:
                    B(0.5f, 0.03f, 0.5f, 0.42f, 0.06f, 0.40f, PropColor.MineralLichen);
                    B(0.40f, 0.08f, 0.56f, 0.12f, 0.08f, 0.12f, PropColor.MineralLichen);
                    break;
                case BiomeProp.CrystalShard:
                    B(0.5f, 0.06f, 0.5f, 0.26f, 0.12f, 0.20f, PropColor.ShardClear);
                    B(0.30f, 0.04f, 0.62f, 0.10f, 0.08f, 0.10f, PropColor.MicaGravel);
                    B(0.68f, 0.04f, 0.38f, 0.10f, 0.08f, 0.10f, PropColor.MicaGravel);
                    break;

                // 버섯 숲
                case BiomeProp.MushroomSporeMoss:
                    B(0.46f, 0.09f, 0.5f, 0.12f, 0.18f, 0.12f, PropColor.SporeMoss);
                    B(0.60f, 0.07f, 0.44f, 0.10f, 0.14f, 0.10f, PropColor.SporeMoss);
                    B(0.52f, 0.22f, 0.54f, 0.08f, 0.08f, 0.08f, PropColor.StemCream);
                    break;
                case BiomeProp.MushroomLaceFlower:
                    B(0.5f, 0.15f, 0.5f, 0.05f, 0.30f, 0.05f, PropColor.StemCream);
                    B(0.5f, 0.33f, 0.5f, 0.34f, 0.05f, 0.06f, PropColor.LaceWhite);
                    B(0.5f, 0.33f, 0.5f, 0.06f, 0.05f, 0.34f, PropColor.LaceWhite);
                    B(0.5f, 0.38f, 0.5f, 0.12f, 0.06f, 0.12f, PropColor.LaceWhite);
                    break;
                case BiomeProp.MushroomRedAmanita:
                    Mushroom(0.5f, 0.5f, 1.2f, PropColor.AmanitaRed, PropColor.StemCream, PropColor.SporeWhite, true);
                    break;
                case BiomeProp.MushroomPuffball:
                    B(0.5f, 0.13f, 0.5f, 0.30f, 0.26f, 0.30f, PropColor.Puffball);
                    B(0.5f, 0.28f, 0.5f, 0.20f, 0.10f, 0.20f, PropColor.Puffball);
                    break;
                case BiomeProp.MushroomGlow:
                    Mushroom(0.40f, 0.52f, 0.8f, PropColor.GlowTeal, PropColor.StemCream, PropColor.GlowTeal, false);
                    Mushroom(0.60f, 0.44f, 0.6f, PropColor.GlowTeal, PropColor.StemCream, PropColor.GlowTeal, false);
                    Mushroom(0.54f, 0.64f, 0.5f, PropColor.GlowTeal, PropColor.StemCream, PropColor.GlowTeal, false);
                    break;
                case BiomeProp.MushroomChanterelle:
                    B(0.5f, 0.11f, 0.5f, 0.14f, 0.22f, 0.14f, PropColor.Chanterelle);
                    B(0.5f, 0.24f, 0.5f, 0.28f, 0.07f, 0.28f, PropColor.Chanterelle);
                    B(0.5f, 0.29f, 0.5f, 0.16f, 0.05f, 0.16f, PropColor.CapApricot);
                    break;
                case BiomeProp.MushroomVein:
                    B(0.5f, 0.015f, 0.5f, 0.84f, 0.03f, 0.05f, PropColor.MyceliumTeal);
                    B(0.40f, 0.015f, 0.5f, 0.05f, 0.03f, 0.56f, PropColor.MyceliumTeal);
                    B(0.68f, 0.015f, 0.34f, 0.40f, 0.03f, 0.05f, PropColor.MyceliumTeal);
                    break;
                case BiomeProp.MushroomBark:
                    B(0.5f, 0.04f, 0.5f, 0.42f, 0.07f, 0.30f, PropColor.RottenBark);
                    B(0.66f, 0.07f, 0.38f, 0.24f, 0.06f, 0.20f, PropColor.RottenBark);
                    break;
            }
        }

        // ── 대형 오브젝트(복셀) ──

        private static void FillVoxels(Dictionary<Vector3Int, int> voxels, int x0, int x1, int y0, int y1, int z0, int z1, int color)
        {
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    for (int z = z0; z <= z1; z++)
                    {
                        voxels[new Vector3Int(x, y, z)] = color;
                    }
                }
            }
        }

        // 군계 전용 대형 오브젝트를 복셀 사전에 채운다. 줄기 발치는 2x2 복셀(충돌 4x4 블록)에 맞춘다. 복셀 하나 = TreeScale 블록.
        private void BuildBiomeLarge(Dictionary<Vector3Int, int> voxels, TreeKind kind, int hash)
        {
            switch (kind)
            {
                case TreeKind.Willow:
                {
                    int trunk = PC(PropColor.Driftwood);
                    int leaf = PC(PropColor.WillowLeaf);
                    int dark = PC(PropColor.WillowDark);
                    FillVoxels(voxels, 0, 1, 0, 4, 0, 1, trunk);
                    AddLayer(voxels, 5, 2, true, leaf);
                    AddLayer(voxels, 6, 2, true, dark);
                    AddLayer(voxels, 7, 1, false, leaf);
                    // 가지 늘어진 수양버들: 수관 가장자리에서 줄기 쪽으로 가는 가닥이 드리운다.
                    for (int i = -2; i <= 3; i++)
                    {
                        int length = 2 + ((hash >> (i + 2)) & 1) + (i % 2 == 0 ? 1 : 0);
                        for (int y = 5 - length; y < 5; y++)
                        {
                            voxels[new Vector3Int(i, y, -2)] = (y & 1) == 0 ? dark : leaf;
                            voxels[new Vector3Int(i, y, 3)] = (y & 1) == 0 ? leaf : dark;
                            voxels[new Vector3Int(-2, y, i)] = (y & 1) == 0 ? leaf : dark;
                            voxels[new Vector3Int(3, y, i)] = (y & 1) == 0 ? dark : leaf;
                        }
                    }

                    break;
                }

                case TreeKind.Saguaro:
                {
                    int body = PC(PropColor.SaguaroGreen);
                    int shade = PC(PropColor.SaguaroDark);
                    FillVoxels(voxels, 0, 1, 0, 6, 0, 1, body);
                    voxels[new Vector3Int(0, 7, 0)] = PC(PropColor.CactusFlower);
                    voxels[new Vector3Int(1, 6, 1)] = shade;
                    // 양팔: 한 팔은 낮게 뻗어 위로, 반대 팔은 더 낮게.
                    FillVoxels(voxels, -1, -1, 3, 3, 0, 0, shade);
                    FillVoxels(voxels, -1, -1, 4, 5, 0, 0, body);
                    FillVoxels(voxels, 2, 2, 2, 2, 1, 1, shade);
                    FillVoxels(voxels, 2, 2, 3, 4, 1, 1, body);
                    break;
                }

                case TreeKind.GiantMushroom:
                {
                    int cap = (hash % 3) == 0 ? PC(PropColor.CapRose) : (hash % 3) == 1 ? PC(PropColor.CapApricot) : PC(PropColor.CapPlum);
                    FillVoxels(voxels, 0, 1, 0, 3, 0, 1, PC(PropColor.StemCream));
                    AddLayer(voxels, 4, 2, true, cap);
                    AddLayer(voxels, 5, 1, false, cap);
                    AddLayer(voxels, 6, 0, false, cap);
                    // 갓의 흰 점.
                    voxels[new Vector3Int(-1, 5, 0)] = PC(PropColor.SporeWhite);
                    voxels[new Vector3Int(2, 5, 1)] = PC(PropColor.SporeWhite);
                    voxels[new Vector3Int(0, 6, 1)] = PC(PropColor.SporeWhite);
                    break;
                }

                case TreeKind.CrystalSpire:
                {
                    int violet = PC(PropColor.SpireViolet);
                    int lilac = PC(PropColor.SpireLilac);
                    int mint = PC(PropColor.SpireMint);
                    // 서로 다른 각도로 묶인 프리즘 기둥: 위로 갈수록 한 칸씩 기울어 뾰족하게 솟는다.
                    FillVoxels(voxels, 0, 0, 0, 2, 0, 0, violet);
                    FillVoxels(voxels, 1, 1, 3, 5, 0, 0, violet);
                    voxels[new Vector3Int(1, 6, 0)] = lilac;
                    FillVoxels(voxels, 1, 1, 0, 1, 1, 1, mint);
                    FillVoxels(voxels, 1, 1, 2, 3, 1, 1, mint);
                    voxels[new Vector3Int(1, 4, 1)] = lilac;
                    FillVoxels(voxels, 0, 0, 0, 1, 1, 1, lilac);
                    voxels[new Vector3Int(-1, 1, 1)] = mint;
                    voxels[new Vector3Int(-1, 0, 1)] = violet;
                    voxels[new Vector3Int(2, 0, 0)] = lilac;
                    voxels[new Vector3Int(2, 1, 0)] = mint;
                    break;
                }

                case TreeKind.IceRib:
                {
                    int a = PC(PropColor.IceRibA);
                    int b = PC(PropColor.IceRibB);
                    // 비스듬히 치켜든 유빙 갈빗대: 두 칸 폭의 판이 위로 갈수록 +x 쪽으로 기운다.
                    for (int y = 0; y <= 6; y++)
                    {
                        int x = y / 2;
                        FillVoxels(voxels, x, x, y, y, 0, 1, (y & 1) == 0 ? a : b);
                    }

                    FillVoxels(voxels, 0, 1, 0, 0, 0, 1, a);
                    voxels[new Vector3Int(3, 7, 0)] = b;
                    voxels[new Vector3Int(2, 0, -1)] = b;
                    voxels[new Vector3Int(2, 1, -1)] = a;
                    break;
                }

                case TreeKind.ObsidianPillar:
                {
                    int black = PC(PropColor.Obsidian);
                    int light = PC(PropColor.ObsidianLight);
                    FillVoxels(voxels, 0, 1, 0, 4, 0, 1, black);
                    FillVoxels(voxels, 0, 1, 5, 5, 0, 1, light);
                    voxels[new Vector3Int(0, 6, 0)] = black;
                    FillVoxels(voxels, -1, -1, 0, 2, 0, 0, black);
                    voxels[new Vector3Int(-1, 3, 0)] = light;
                    break;
                }

                case TreeKind.CharredSnag:
                {
                    int bark = PC(PropColor.Charred);
                    int ember = PC(PropColor.Ember);
                    FillVoxels(voxels, 0, 1, 0, 4, 0, 1, bark);
                    voxels[new Vector3Int(0, 5, 0)] = bark;
                    voxels[new Vector3Int(0, 6, 0)] = ember;
                    FillVoxels(voxels, -1, -1, 3, 4, 0, 0, bark);
                    voxels[new Vector3Int(-2, 4, 0)] = bark;
                    voxels[new Vector3Int(-2, 5, 0)] = ember;
                    FillVoxels(voxels, 2, 2, 2, 3, 1, 1, bark);
                    voxels[new Vector3Int(3, 3, 1)] = bark;
                    voxels[new Vector3Int(3, 4, 1)] = ember;
                    break;
                }
            }
        }

        private static bool IsBiomeLarge(TreeKind kind)
        {
            return kind >= TreeKind.Willow;
        }

        // 복셀 사전을 면으로 내보낸다. shade 가 참이면 3단 색(+0..2)으로 복셀마다 명암을 준다. 군계 전용 색은 단색이다.
        private void EmitVoxels(MeshBuilder builder, int u, int v, int ground, Dictionary<Vector3Int, int> voxels, bool shade)
        {
            foreach (KeyValuePair<Vector3Int, int> voxel in voxels)
            {
                Vector3Int cell = voxel.Key;
                var corner = new Vector3(u + cell.x, ground + cell.y, v + cell.z);
                Vector3 center = new Vector3(u, ground, v) + ((new Vector3(cell.x, cell.y, cell.z) + (Vector3.one * 0.5f)) * TreeScale);
                int color = shade ? voxel.Value + Shade((int)corner.x, (int)corner.y, (int)corner.z) : voxel.Value;
                foreach (Vector3Int direction in Directions)
                {
                    if (!voxels.ContainsKey(cell + direction))
                    {
                        builder.AddFace(ToPosition(center.x, center.y, center.z), Vector3.one * TreeScale, direction, color, BasisAt(center.x, center.z));
                    }
                }
            }
        }

        // 군계 지층(표피·중간층·심층)의 면 색. 깊이 depth(블록, 윗면 아래 0부터)와 높이 h 로 줄무늬를 정한다. 공통 흙·돌은 쓰지 않는다.
        private int StratumColor(BiomeKind biome, int depth, int h)
        {
            int surfaceDepth = Refine;
            int midDepth = surfaceDepth + (3 * Refine);
            int index;
            if (depth < surfaceDepth)
            {
                index = 0;
            }
            else if (depth < midDepth)
            {
                // 중간층 줄무늬(사암·설원·빙판의 가로 띠 등): 두 블록마다 번갈아.
                index = (((depth - surfaceDepth) / Mathf.Max(1, Refine)) & 1) == 0 ? 1 : 2;
            }
            else
            {
                // 심층, 가끔 열맥·정동·균사 띠.
                index = (((depth - midDepth) / (2 * Refine)) % 3) == 1 ? 4 : 3;
            }

            return StratumBase + ((int)biome * BiomePalette.StratumCount) + index;
        }
    }
}
