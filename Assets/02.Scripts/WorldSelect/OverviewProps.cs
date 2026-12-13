using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>큐브 전체 뷰 상징물 복셀 색 번호. <see cref="OverviewProps.ColorOf"/> 로 실제 색을 얻는다.</summary>
    public enum PropColor : byte
    {
        Trunk, ForestDark, ForestMid, ForestLight,
        CrystalViolet, CrystalMint, CrystalPale, CrystalStone,
        CapRed, CapRim, CapSpot, StemCream,
        PineGreen, SnowWhite, SnowShade,
        IceWhite, IceCyan, IceDeep,
        Basalt, BasaltLight, Lava, Iron,
        Cactus, SandRed, SandOrange, SandCream, SandTop,
        Wood, WoodLight, RoofRed, Stone, StoneLight, Water,
        BrickDark, FishSilver, FlagRed,
    }

    /// <summary>
    /// 큐브 전체 뷰의 군계별 대형 상징물과 시그니처 건물을 복셀 도형으로 만든다(2026-12-11 명세).
    /// 도형은 (u, v, h) 정수 복셀 좌표로 정의한다: h 는 큐브 바깥 방향, u·v 는 지면 접선, 원점은 앵커 지점의 지면.
    /// 게임 규칙과 무관한 순수 외관이다. PROVISIONAL(확정 아님): 모든 크기·색.
    /// </summary>
    public static class OverviewProps
    {
        /// <summary>일반 상징물 복셀 한 변의 격자 칸 수.</summary>
        // 2026-12-13 큐브 전체 화면 3차: 지형 블록(슬롯당 33 칸)과 같은 크기의 복셀. 월드 크기는 예전(66 칸 격자의 2칸)과 같다.
        public const int PropCells = 1;

        /// <summary>시그니처 건물 복셀 한 변의 격자 칸 수.</summary>
        // 2026-12-13 큐브 전체 화면 3차: 지형 블록과 같은 크기로 통일(예전보다 2/3 크기). PROVISIONAL(확정 아님).
        public const int BuildingCells = 1;

        // Enum.GetValues 는 부를 때마다 배열을 새로 만든다. 한 번만 센다.
        public static int Count { get; } = Enum.GetValues(typeof(PropColor)).Length;

        public static bool IsEmissive(PropColor color)
        {
            return color == PropColor.Lava;
        }

        public static Color ColorOf(PropColor color)
        {
            return color switch
            {
                PropColor.Trunk => C(0.33f, 0.22f, 0.14f),
                PropColor.ForestDark => C(0.12f, 0.28f, 0.14f),
                PropColor.ForestMid => C(0.20f, 0.42f, 0.17f),
                PropColor.ForestLight => C(0.38f, 0.58f, 0.24f),
                PropColor.CrystalViolet => C(0.64f, 0.42f, 0.95f),
                PropColor.CrystalMint => C(0.42f, 0.95f, 0.80f),
                PropColor.CrystalPale => C(0.86f, 0.78f, 1.00f),
                PropColor.CrystalStone => C(0.36f, 0.35f, 0.40f),
                PropColor.CapRed => C(0.82f, 0.28f, 0.36f),
                PropColor.CapRim => C(0.92f, 0.55f, 0.58f),
                PropColor.CapSpot => C(0.98f, 0.94f, 0.86f),
                PropColor.StemCream => C(0.90f, 0.84f, 0.72f),
                PropColor.PineGreen => C(0.10f, 0.34f, 0.26f),
                PropColor.SnowWhite => C(0.98f, 0.99f, 1.00f),
                PropColor.SnowShade => C(0.80f, 0.87f, 0.95f),
                PropColor.IceWhite => C(0.95f, 0.99f, 1.00f),
                PropColor.IceCyan => C(0.50f, 0.86f, 0.94f),
                PropColor.IceDeep => C(0.16f, 0.42f, 0.70f),
                PropColor.Basalt => C(0.13f, 0.12f, 0.14f),
                PropColor.BasaltLight => C(0.28f, 0.26f, 0.28f),
                PropColor.Lava => C(1.00f, 0.46f, 0.06f),
                PropColor.Iron => C(0.22f, 0.21f, 0.24f),
                PropColor.Cactus => C(0.28f, 0.58f, 0.28f),
                PropColor.SandRed => C(0.74f, 0.36f, 0.22f),
                PropColor.SandOrange => C(0.88f, 0.55f, 0.30f),
                PropColor.SandCream => C(0.94f, 0.80f, 0.58f),
                PropColor.SandTop => C(0.96f, 0.70f, 0.48f),
                PropColor.Wood => C(0.50f, 0.34f, 0.20f),
                PropColor.WoodLight => C(0.74f, 0.56f, 0.34f),
                PropColor.RoofRed => C(0.76f, 0.26f, 0.22f),
                PropColor.Stone => C(0.50f, 0.50f, 0.54f),
                PropColor.StoneLight => C(0.74f, 0.74f, 0.78f),
                PropColor.Water => C(0.16f, 0.46f, 0.70f),
                PropColor.BrickDark => C(0.40f, 0.28f, 0.26f),
                PropColor.FishSilver => C(0.80f, 0.88f, 0.92f),
                PropColor.FlagRed => C(0.90f, 0.20f, 0.20f),
                _ => Color.magenta,
            };
        }

        /// <summary>한 상징물의 복셀 묶음. 좌표는 (u, v, h) 정수이고 h 는 바깥(위)이다.</summary>
        public sealed class Shape
        {
            private readonly Dictionary<int, PropColor> _voxels = new();

            public Shape(int cellsPerVoxel)
            {
                CellsPerVoxel = cellsPerVoxel;
            }

            public int CellsPerVoxel { get; }

            public IEnumerable<KeyValuePair<int, PropColor>> Voxels => _voxels;

            public int Count => _voxels.Count;

            public static void Unpack(int key, out int u, out int v, out int h)
            {
                u = (key & 127) - 64;
                v = ((key >> 7) & 127) - 64;
                h = ((key >> 14) & 127) - 64;
            }

            public bool Has(int u, int v, int h)
            {
                return _voxels.ContainsKey(Pack(u, v, h));
            }

            public void Set(int u, int v, int h, PropColor color)
            {
                _voxels[Pack(u, v, h)] = color;
            }

            public void Box(int u0, int u1, int v0, int v1, int h0, int h1, PropColor color)
            {
                for (int h = h0; h <= h1; h++)
                {
                    for (int v = v0; v <= v1; v++)
                    {
                        for (int u = u0; u <= u1; u++)
                        {
                            Set(u, v, h, color);
                        }
                    }
                }
            }

            /// <summary>원반(반지름 r, 가운데 cu·cv). hole 이 0 보다 크면 그 반지름 안쪽은 비운다.</summary>
            public void Disc(int h, float r, PropColor color, int cu = 0, int cv = 0, float hole = 0f)
            {
                int ri = (int)Math.Ceiling(r);
                for (int v = -ri; v <= ri; v++)
                {
                    for (int u = -ri; u <= ri; u++)
                    {
                        float d2 = (u * u) + (v * v);
                        if (d2 <= (r * r) + 0.4f && d2 >= hole * hole)
                        {
                            Set(cu + u, cv + v, h, color);
                        }
                    }
                }
            }

            private static int Pack(int u, int v, int h)
            {
                return ((u + 64) & 127) | (((v + 64) & 127) << 7) | (((h + 64) & 127) << 14);
            }
        }

        // ---------------------------------------------------------------------------------
        // 군계별 대형 상징물(지면 위 군락 요소). variant 는 0 ~ 1 의 결정적 난수.
        // ---------------------------------------------------------------------------------

        /// <summary>숲: 지면을 덮는 볼록한 다층 수관 덩어리.</summary>
        public static Shape ForestCanopy(float variant)
        {
            var s = new Shape(PropCells);
            int big = variant > 0.55f ? 1 : 0;
            s.Box(0, 0, 0, 0, 0, 1 + big, PropColor.Trunk);
            s.Disc(2 + big, 2.2f + big, PropColor.ForestDark);
            s.Disc(3 + big, 3.1f + big, PropColor.ForestMid);
            s.Disc(4 + big, 3.1f + big, PropColor.ForestMid);
            s.Disc(5 + big, 2.2f + big, PropColor.ForestLight);
            s.Disc(6 + big, 1.2f + (big * 0.5f), PropColor.ForestLight);
            // 잎 덩어리 요철(수관이 매끈한 원반으로 보이지 않게).
            int bump = (int)(variant * 7919f) % 4;
            s.Set(3 + big, 2 + bump - 2, 7 + big, PropColor.ForestLight);
            s.Set(-3 - big, bump - 1, 4 + big, PropColor.ForestDark);
            return s;
        }

        /// <summary>수정 지대: 회색 모암 위로 비스듬히 솟은 보라·민트 수정뿔 다발.</summary>
        public static Shape CrystalCluster(float variant)
        {
            var s = new Shape(PropCells);
            s.Box(-1, 1, -1, 1, 0, 0, PropColor.CrystalStone);
            int horns = 4 + ((int)(variant * 97f) % 2);
            for (int i = 0; i < horns; i++)
            {
                int tu = i switch { 0 => 1, 1 => -1, 2 => 0, 3 => 0, _ => 1 };
                int tv = i switch { 0 => 0, 1 => 0, 2 => 1, 3 => -1, _ => 1 };
                int bu = i switch { 0 => -1, 1 => 1, 2 => 0, 3 => 1, _ => -1 };
                int bv = i switch { 0 => 0, 1 => 1, 2 => -1, 3 => -1, _ => 1 };
                int length = 5 + ((i * 3 + (int)(variant * 31f)) % 5);
                PropColor body = (i % 2) == 0 ? PropColor.CrystalViolet : PropColor.CrystalMint;
                for (int k = 0; k <= length; k++)
                {
                    int du = (tu * k) / 2;
                    int dv = (tv * k) / 2;
                    int h = k + 1;
                    PropColor c = k >= length - 1 ? PropColor.CrystalPale : body;
                    if (k < (length * 2 / 3))
                    {
                        s.Box(bu + du, bu + du + 1, bv + dv, bv + dv + 1, h, h, c);
                    }
                    else
                    {
                        s.Set(bu + du, bv + dv, h, c);
                    }
                }
            }

            return s;
        }

        /// <summary>버섯 숲: 수평으로 층층이 떠 있는 원반형 버섯 갓 선반.</summary>
        public static Shape MushroomShelves(float variant)
        {
            var s = new Shape(PropCells);
            int top = 6 + ((int)(variant * 53f) % 3);
            s.Box(0, 0, 0, 0, 0, top, PropColor.StemCream);
            s.Box(1, 1, 0, 0, 0, 2, PropColor.StemCream);
            // 아래 선반(작은 갓)과 위 선반(큰 갓): 서로 높이·반지름이 다른 원반이 둥둥 떠 있다.
            int low = 3;
            s.Disc(low, 3.2f, PropColor.CapRim, 0, 0, 0f);
            s.Disc(low + 1, 3.2f, PropColor.CapRed);
            s.Disc(top, 2.6f, PropColor.CapRim);
            s.Disc(top + 1, 4.4f, PropColor.CapRed);
            s.Disc(top + 2, 3.2f, PropColor.CapRed);
            s.Disc(top + 3, 1.4f, PropColor.CapRed);
            s.Set(2, 1, top + 3, PropColor.CapSpot);
            s.Set(-2, -2, top + 3, PropColor.CapSpot);
            s.Set(-1, 2, top + 3, PropColor.CapSpot);
            s.Set(2, -1, low + 2, PropColor.CapSpot);
            s.Set(-2, 1, low + 2, PropColor.CapSpot);
            return s;
        }

        /// <summary>초원: 홀로 선 작고 둥근 활엽수.</summary>
        public static Shape MeadowTree(float variant)
        {
            var s = new Shape(PropCells);
            int tall = variant > 0.5f ? 1 : 0;
            s.Box(0, 0, 0, 0, 0, 1 + tall, PropColor.Trunk);
            s.Disc(2 + tall, 1.5f, PropColor.ForestMid);
            s.Disc(3 + tall, 1.5f, PropColor.ForestLight);
            s.Disc(4 + tall, 0.8f, PropColor.ForestLight);
            return s;
        }

        /// <summary>설원: 층층이 가늘어지는 초록 원뿔 침엽수. 눈은 위가 트인 칸(가지 윗면)에만 얹힌다.</summary>
        public static Shape SnowPine(float variant)
        {
            // 2026-12-13 큐브 전체 화면 2차: 초록·흰 원반을 번갈아 쌓던 줄무늬를, 초록 덩어리 + 윗면 눈으로 바꿨다. PROVISIONAL(확정 아님).
            var s = new Shape(PropCells);
            s.Box(0, 0, 0, 0, 0, 1, PropColor.Trunk);
            int tiers = 3 + ((int)(variant * 17f) % 2);
            int h = 2;
            for (int i = 0; i < tiers; i++)
            {
                float r = tiers - i + 0.8f;
                s.Disc(h, r, PropColor.PineGreen);
                s.Disc(h + 1, r - 0.9f, PropColor.PineGreen);
                s.Disc(h + 2, r - 1.8f, PropColor.PineGreen);
                h += 2;
            }

            s.Set(0, 0, h + 1, PropColor.PineGreen);
            s.Set(0, 0, h + 2, PropColor.SnowWhite);

            var tops = new List<int>();
            foreach (KeyValuePair<int, PropColor> voxel in s.Voxels)
            {
                Shape.Unpack(voxel.Key, out int u, out int v, out int k);
                if (voxel.Value == PropColor.PineGreen && !s.Has(u, v, k + 1))
                {
                    // 결정적 얼룩: 윗면 칸의 약 3/4 만 눈을 얹어 초록이 조금 비친다.
                    int hash = ((u * 92821) ^ (v * 68917) ^ (k * 31337) ^ (int)(variant * 1000f)) & 15;
                    if (hash < 12)
                    {
                        tops.Add(voxel.Key);
                    }
                }
            }

            foreach (int key in tops)
            {
                Shape.Unpack(key, out int u, out int v, out int k);
                s.Set(u, v, k, PropColor.SnowWhite);
            }

            return s;
        }

        /// <summary>빙판: 한쪽으로 비스듬히 치켜들린 유빙 갈빗대(휘어 오른 얼음판 여러 장).</summary>
        public static Shape IceRibs(float variant)
        {
            var s = new Shape(PropCells);
            s.Box(-4, 4, -1, 3, 0, 0, PropColor.IceCyan);
            int[] heights = { 5, 8, 9, 8, 5 };
            for (int i = 0; i < heights.Length; i++)
            {
                int u = -4 + (i * 2);
                int len = heights[i] + (int)(variant * 3f);
                for (int k = 1; k <= len; k++)
                {
                    int v = (k * k) / 9;
                    PropColor c = k > len - 2 ? PropColor.IceWhite : (k % 3 == 0 ? PropColor.IceDeep : PropColor.IceCyan);
                    s.Set(u, v, k, c);
                    if (k < len - 1)
                    {
                        s.Set(u, v + 1, k, PropColor.IceWhite);
                    }
                }
            }

            return s;
        }

        /// <summary>화산: 용암이 고인 소형 분화구 콘.</summary>
        public static Shape CraterCone(float variant)
        {
            var s = new Shape(PropCells);
            s.Disc(0, 6.2f, PropColor.BasaltLight);
            s.Disc(1, 5.2f, PropColor.BasaltLight);
            s.Disc(2, 4.2f, PropColor.Basalt, 0, 0, 2.3f);
            s.Disc(3, 3.2f, PropColor.BasaltLight, 0, 0, 2.3f);
            // 분화구 가운데는 한 칸 낮은 용암 웅덩이.
            s.Disc(1, 2.4f, PropColor.Lava);
            // 사면으로 흘러내린 용암 혀.
            int dir = (int)(variant * 4f) % 4;
            int du = dir == 0 ? 1 : dir == 1 ? -1 : 0;
            int dv = dir == 2 ? 1 : dir == 3 ? -1 : 0;
            for (int k = 3; k <= 6; k++)
            {
                s.Set(du * k, dv * k, k <= 3 ? 3 : k <= 4 ? 2 : 1, PropColor.Lava);
                s.Set((du * k) + dv, (dv * k) + du, k <= 3 ? 3 : k <= 4 ? 2 : 1, PropColor.Lava);
            }

            return s;
        }

        /// <summary>사막: 기둥선인장.</summary>
        public static Shape Cactus(float variant)
        {
            var s = new Shape(PropCells);
            int top = 6 + ((int)(variant * 13f) % 3);
            s.Box(0, 0, 0, 0, 0, top, PropColor.Cactus);
            s.Box(1, 2, 0, 0, 3, 3, PropColor.Cactus);
            s.Box(2, 2, 0, 0, 3, top - 1, PropColor.Cactus);
            s.Box(-2, -1, 0, 0, 2, 2, PropColor.Cactus);
            s.Box(-2, -2, 0, 0, 2, top - 2, PropColor.Cactus);
            return s;
        }

        /// <summary>사막: 가파른 줄무늬 옆면과 평평한 윗면을 가진 각진 사암 메사 기둥.</summary>
        public static Shape MesaPillar(float variant)
        {
            var s = new Shape(PropCells);
            int height = 6 + ((int)(variant * 29f) % 4);
            int half = 3 + ((int)(variant * 7f) % 2);
            PropColor[] bands = { PropColor.SandRed, PropColor.SandOrange, PropColor.SandCream, PropColor.SandOrange };
            for (int h = 0; h < height; h++)
            {
                int inset = h >= height - 2 ? 1 : 0;
                int r = half - inset;
                PropColor band = bands[(h + (inset * 2)) % bands.Length];
                s.Box(-r, r, -r, r, h, h, band);
                if (inset == 0)
                {
                    // 각진 느낌: 네 모서리를 한 칸 깎는다.
                    s.Set(-r, -r, h, band);
                }
            }

            s.Box(-(half - 1), half - 1, -(half - 1), half - 1, height, height, PropColor.SandTop);
            return s;
        }

        // ---------------------------------------------------------------------------------
        // 시그니처 건물 9종(복합 복셀 실루엣, 복셀 한 변 = BuildingCells 칸).
        // ---------------------------------------------------------------------------------

        public static Shape Signature(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => TreetopBridgeHouse(),
                BiomeKind.Snow => IglooCamp(),
                BiomeKind.Ice => FloeFerry(),
                BiomeKind.Volcano => Smelter(),
                BiomeKind.Lake => StiltFishery(),
                BiomeKind.Desert => WellStation(),
                BiomeKind.Crystal => ResonantBellTower(),
                BiomeKind.Mushroom => SporeDryingYard(),
                _ => Windmill(),
            };
        }

        /// <summary>풍차: 둥근 탑 + 붉은 지붕 + 십자 날개와 곡식창고.</summary>
        private static Shape Windmill()
        {
            var s = new Shape(BuildingCells);
            s.Box(-3, 3, -3, 3, -2, -1, PropColor.StoneLight);
            s.Box(-1, 1, -1, 1, 0, 2, PropColor.SandCream);
            s.Box(-1, 1, -1, 1, 3, 5, PropColor.WoodLight);
            s.Box(-1, 1, -1, 1, 6, 6, PropColor.RoofRed);
            s.Set(0, 0, 7, PropColor.RoofRed);
            // 날개(앞면 v = -2): 가로·세로 나무 살대 + 흰 돛천.
            s.Set(0, -2, 5, PropColor.Wood);
            for (int k = 1; k <= 4; k++)
            {
                s.Set(k, -2, 5, PropColor.Wood);
                s.Set(-k, -2, 5, PropColor.Wood);
                s.Set(0, -2, 5 + k, PropColor.Wood);
                if (5 - k >= 0)
                {
                    s.Set(0, -2, 5 - k, PropColor.Wood);
                }

                if (k >= 2)
                {
                    s.Set(k, -2, 6, PropColor.SnowWhite);
                    s.Set(-k, -2, 4, PropColor.SnowWhite);
                    s.Set(1, -2, 5 + k, PropColor.SnowWhite);
                    if (5 - k >= 0)
                    {
                        s.Set(-1, -2, 5 - k, PropColor.SnowWhite);
                    }
                }
            }

            // 곡식창고.
            s.Box(3, 5, 0, 1, 0, 1, PropColor.RoofRed);
            s.Box(3, 5, 0, 1, 2, 2, PropColor.WoodLight);
            return s;
        }

        /// <summary>수관 다리집: 두 그루 큰 줄기 위 높이 얹힌 나무집과 줄다리, 둥근 수관.</summary>
        private static Shape TreetopBridgeHouse()
        {
            var s = new Shape(BuildingCells);
            s.Box(-4, 4, -3, 3, -2, -1, PropColor.Trunk);
            s.Box(-3, -3, -1, 0, 0, 6, PropColor.Trunk);
            s.Box(3, 3, -1, 0, 0, 6, PropColor.Trunk);
            s.Box(-4, 4, -2, 2, 7, 7, PropColor.Wood);
            s.Box(-2, 2, -1, 1, 8, 9, PropColor.WoodLight);
            s.Box(-3, 3, -2, 2, 10, 10, PropColor.RoofRed);
            s.Box(-1, 1, -1, 1, 11, 11, PropColor.RoofRed);
            // 수관과 줄다리.
            s.Disc(7, 3.2f, PropColor.ForestMid, -5, 0);
            s.Disc(8, 2.4f, PropColor.ForestLight, -5, 0);
            s.Disc(7, 3.2f, PropColor.ForestMid, 5, 0);
            s.Disc(8, 2.4f, PropColor.ForestLight, 5, 0);
            s.Box(7, 10, 0, 0, 6, 6, PropColor.WoodLight);
            return s;
        }

        /// <summary>이글루 숙영지: 얼음 벽돌 돔 + 출입 터널 + 깃발 장대.</summary>
        private static Shape IglooCamp()
        {
            var s = new Shape(BuildingCells);
            for (int h = 0; h <= 4; h++)
            {
                for (int v = -4; v <= 4; v++)
                {
                    for (int u = -4; u <= 4; u++)
                    {
                        if ((u * u) + (v * v) + (h * h) <= 17)
                        {
                            s.Set(u, v, h, (h % 2) == 0 ? PropColor.SnowWhite : PropColor.SnowShade);
                        }
                    }
                }
            }

            s.Box(-1, 1, -6, -4, 0, 1, PropColor.SnowWhite);
            s.Box(0, 0, -6, -6, 0, 0, PropColor.Basalt);
            s.Box(6, 6, 0, 0, 0, 7, PropColor.Wood);
            s.Box(7, 8, 0, 0, 6, 7, PropColor.FlagRed);
            return s;
        }

        /// <summary>유빙 나루 대합실: 떠 있는 얼음판 위 푸른 지붕 대합실과 부두.</summary>
        private static Shape FloeFerry()
        {
            var s = new Shape(BuildingCells);
            s.Box(-5, 5, -4, 4, -2, -1, PropColor.IceCyan);
            s.Box(-4, 4, -3, 3, 0, 0, PropColor.IceWhite);
            s.Box(-3, 3, -2, 2, 1, 3, PropColor.IceCyan);
            s.Box(-1, 1, -2, -2, 1, 2, PropColor.IceDeep);
            s.Box(-4, 4, -3, 3, 4, 4, PropColor.IceDeep);
            s.Box(-3, 3, -2, 2, 5, 5, PropColor.IceDeep);
            s.Box(-1, 1, -1, 1, 6, 6, PropColor.IceWhite);
            s.Box(-1, 1, -8, -4, 0, 0, PropColor.WoodLight);
            s.Box(-1, -1, -8, -8, 1, 3, PropColor.Wood);
            s.Box(1, 1, -8, -8, 1, 3, PropColor.Wood);
            return s;
        }

        /// <summary>현무암 제련소: 쌍굴뚝, 붉게 달궈진 굴뚝 주둥이, 앞으로 흐르는 쇳물 홈.</summary>
        private static Shape Smelter()
        {
            var s = new Shape(BuildingCells);
            s.Box(-4, 4, -3, 3, -2, 2, PropColor.Basalt);
            s.Box(-4, 4, -3, 3, 3, 3, PropColor.BasaltLight);
            s.Box(-3, -2, -1, 0, 4, 10, PropColor.Iron);
            s.Box(2, 3, -1, 0, 4, 10, PropColor.Iron);
            s.Box(-3, -2, -1, 0, 11, 11, PropColor.Lava);
            s.Box(2, 3, -1, 0, 11, 11, PropColor.Lava);
            s.Box(-1, 1, -3, -3, 0, 1, PropColor.Lava);
            s.Box(0, 0, -9, -4, 0, 0, PropColor.Lava);
            s.Box(-1, 1, -11, -9, 0, 0, PropColor.Lava);
            s.Box(-1, -1, -9, -4, 0, 0, PropColor.Basalt);
            s.Box(1, 1, -9, -4, 0, 0, PropColor.Basalt);
            return s;
        }

        /// <summary>말뚝 어촌: 물 위로 뻗은 잔교, 오두막, 생선 건조틀.</summary>
        private static Shape StiltFishery()
        {
            var s = new Shape(BuildingCells);
            s.Box(-1, 1, -9, 3, 0, 0, PropColor.WoodLight);
            for (int v = -8; v <= 2; v += 2)
            {
                s.Box(-2, -2, v, v, -2, 0, PropColor.Wood);
                s.Box(2, 2, v, v, -2, 0, PropColor.Wood);
            }

            s.Box(-5, -2, 1, 4, 0, 0, PropColor.WoodLight);
            s.Box(-5, -2, 1, 4, 1, 2, PropColor.Wood);
            s.Box(-5, -2, 1, 4, 3, 3, PropColor.RoofRed);
            s.Box(-4, -3, 2, 3, 4, 4, PropColor.RoofRed);
            // 건조틀: 두 기둥과 가로대, 걸린 생선.
            s.Box(3, 3, -4, -4, 1, 6, PropColor.Wood);
            s.Box(8, 8, -4, -4, 1, 6, PropColor.Wood);
            s.Box(3, 8, -4, -4, 6, 6, PropColor.Wood);
            for (int u = 4; u <= 7; u++)
            {
                s.Set(u, -4, 5, PropColor.FishSilver);
                s.Set(u, -4, 4, (u % 2) == 0 ? PropColor.FishSilver : PropColor.IceCyan);
            }

            s.Box(3, 8, -4, -4, 0, 0, PropColor.WoodLight);
            return s;
        }

        /// <summary>대상 우물역: 담장 두른 안뜰, 우물, 줄무늬 차양.</summary>
        private static Shape WellStation()
        {
            var s = new Shape(BuildingCells);
            s.Box(-5, 5, -4, 4, -1, -1, PropColor.SandCream);
            for (int u = -5; u <= 5; u++)
            {
                s.Box(u, u, -4, -4, 0, 1, Math.Abs(u) <= 1 ? PropColor.SandCream : PropColor.SandOrange);
                s.Box(u, u, 4, 4, 0, 2, PropColor.SandOrange);
            }

            for (int v = -3; v <= 3; v++)
            {
                s.Box(-5, -5, v, v, 0, 2, PropColor.SandOrange);
                s.Box(5, 5, v, v, 0, 2, PropColor.SandOrange);
            }

            s.Box(-1, 1, -1, 1, 0, 1, PropColor.Stone);
            s.Set(0, 0, 1, PropColor.Water);
            s.Box(-4, -4, 1, 1, 0, 4, PropColor.Wood);
            s.Box(-1, -1, 1, 1, 0, 4, PropColor.Wood);
            s.Box(-1, -1, 3, 3, 0, 4, PropColor.Wood);
            s.Box(-4, -4, 3, 3, 0, 4, PropColor.Wood);
            for (int u = -5; u <= 0; u++)
            {
                s.Box(u, u, 0, 4, 5, 5, (u % 2) == 0 ? PropColor.RoofRed : PropColor.SnowWhite);
            }

            return s;
        }

        /// <summary>공명 종탑: 돌 틀과 피라미드 지붕, 가운데 매달린 수정 종.</summary>
        private static Shape ResonantBellTower()
        {
            var s = new Shape(BuildingCells);
            s.Box(-3, 3, -3, 3, -1, 0, PropColor.CrystalStone);
            foreach (int pu in new[] { -2, 2 })
            {
                foreach (int pv in new[] { -2, 2 })
                {
                    s.Box(pu, pu, pv, pv, 1, 9, PropColor.Stone);
                }
            }

            s.Box(-2, 2, -2, 2, 10, 10, PropColor.StoneLight);
            s.Box(-1, 1, -1, 1, 11, 11, PropColor.CrystalViolet);
            s.Set(0, 0, 12, PropColor.CrystalPale);
            s.Box(-2, 2, 0, 0, 9, 9, PropColor.Stone);
            // 수정 종.
            s.Set(0, 0, 8, PropColor.CrystalPale);
            s.Box(-1, 1, -1, 1, 6, 7, PropColor.CrystalViolet);
            s.Box(-1, 1, 0, 0, 5, 5, PropColor.CrystalMint);
            s.Box(0, 0, -1, 1, 5, 5, PropColor.CrystalMint);
            s.Set(0, 0, 4, PropColor.CrystalPale);
            return s;
        }

        /// <summary>포자 건조장: 대왕 버섯갓 아래 선반 건조대.</summary>
        private static Shape SporeDryingYard()
        {
            var s = new Shape(BuildingCells);
            s.Box(-1, 0, -1, 0, 0, 6, PropColor.StemCream);
            s.Disc(7, 5.2f, PropColor.CapRim);
            s.Disc(8, 5.2f, PropColor.CapRed);
            s.Disc(9, 3.6f, PropColor.CapRed);
            s.Disc(10, 1.6f, PropColor.CapRed);
            s.Set(3, 1, 9, PropColor.CapSpot);
            s.Set(-3, -2, 9, PropColor.CapSpot);
            s.Set(1, -3, 9, PropColor.CapSpot);
            s.Set(-2, 3, 8, PropColor.CapSpot);
            s.Set(4, -2, 8, PropColor.CapSpot);
            // 선반 건조대.
            s.Box(6, 6, -1, 1, 0, 5, PropColor.Wood);
            s.Box(9, 9, -1, 1, 0, 5, PropColor.Wood);
            for (int h = 1; h <= 5; h += 2)
            {
                s.Box(6, 9, -1, 1, h, h, PropColor.WoodLight);
                s.Set(7, 0, h + 1, PropColor.CapRim);
                s.Set(8, 0, h + 1, PropColor.CapSpot);
            }

            return s;
        }

        private static Color C(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }
    }
}
