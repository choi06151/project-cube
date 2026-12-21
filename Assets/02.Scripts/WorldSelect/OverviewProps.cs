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
        WoodsShadow, WoodsDark, WoodsMid, WoodsLight, WoodsSun, WoodsBark,
        CapRose, CapPlum, CapApricot, AmanitaRed, SporeWhite, GlowTeal, MyceliumTeal, SporeMoss, Puffball,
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
            return color == PropColor.Lava || color == PropColor.GlowTeal;
        }

        private static GraytailBiomeLook Forest => GraytailBiomeLook.For(BiomeKind.Forest);

        public static Color ColorOf(PropColor color)
        {
            return color switch
            {
                PropColor.Trunk => C(0.33f, 0.22f, 0.14f),
                PropColor.ForestDark => C(0.12f, 0.28f, 0.14f),
                PropColor.ForestMid => C(0.20f, 0.42f, 0.17f),
                PropColor.ForestLight => C(0.38f, 0.58f, 0.24f),
                // 숲 색은 확대 화면이 쓰는 색 묶음(GraytailBiomeLook)을 그대로 읽는다. 밝은 면·그늘 면 배율도 확대 화면의 잎 재질과 같다.
                PropColor.WoodsShadow => Forest.Leaf[2] * new Color(0.80f, 0.86f, 0.92f, 1f),
                PropColor.WoodsDark => Forest.Leaf[2],
                PropColor.WoodsMid => Forest.Leaf[0],
                PropColor.WoodsLight => Forest.Leaf[1],
                PropColor.WoodsSun => Forest.Leaf[1] * new Color(1.10f, 1.08f, 1.00f, 1f),
                PropColor.WoodsBark => Forest.Bark[0],
                PropColor.CrystalViolet => C(0.64f, 0.42f, 0.95f),
                PropColor.CrystalMint => C(0.42f, 0.95f, 0.80f),
                PropColor.CrystalPale => C(0.86f, 0.78f, 1.00f),
                PropColor.CrystalStone => C(0.36f, 0.35f, 0.40f),
                PropColor.CapRed => C(0.82f, 0.28f, 0.36f),
                PropColor.CapRim => C(0.92f, 0.55f, 0.58f),
                // 버섯 숲 색은 확대 화면(DetailWorld.BiomeProps)의 값과 같게 둔다.
                PropColor.CapRose => C(0.90f, 0.56f, 0.64f),
                PropColor.CapPlum => C(0.60f, 0.36f, 0.52f),
                PropColor.CapApricot => C(0.84f, 0.60f, 0.42f),
                PropColor.AmanitaRed => C(0.88f, 0.22f, 0.24f),
                PropColor.SporeWhite => C(0.99f, 0.97f, 0.93f),
                PropColor.GlowTeal => C(0.30f, 0.96f, 0.82f),
                PropColor.MyceliumTeal => C(0.24f, 0.64f, 0.60f),
                PropColor.SporeMoss => C(0.30f, 0.62f, 0.58f),
                PropColor.Puffball => C(0.94f, 0.93f, 0.90f),
                PropColor.CapSpot => C(0.98f, 0.94f, 0.86f),
                PropColor.StemCream => C(0.95f, 0.91f, 0.83f),
                PropColor.PineGreen => C(0.10f, 0.34f, 0.26f),
                PropColor.SnowWhite => C(0.98f, 0.99f, 1.00f),
                PropColor.SnowShade => C(0.80f, 0.87f, 0.95f),
                PropColor.IceWhite => C(0.95f, 0.99f, 1.00f),
                PropColor.IceCyan => C(0.62f, 0.82f, 0.95f),
                PropColor.IceDeep => C(0.38f, 0.58f, 0.82f),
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

        /// <summary>
        /// 숲 나무. <paramref name="variant"/> 로 모양 4종(덤불·활엽수·원뿔 나무·쌍둥이 수관), <paramref name="tone"/>(0~2)으로 잎 색 무리를 고른다.
        /// 0.3 미만의 variant 는 낮은 덤불이라 숲 가장자리와 빈터에 쓴다.
        /// </summary>
        public static Shape ForestCanopy(float variant, int tone)
        {
            var s = new Shape(PropCells);
            PropColor low = tone == 2 ? PropColor.WoodsShadow : tone == 1 ? PropColor.WoodsMid : PropColor.WoodsDark;
            PropColor mid = tone == 2 ? PropColor.WoodsDark : tone == 1 ? PropColor.WoodsLight : PropColor.WoodsMid;
            PropColor top = tone == 2 ? PropColor.WoodsMid : tone == 1 ? PropColor.WoodsSun : PropColor.WoodsLight;
            int bump = (int)(variant * 7919f) % 4;
            if (variant < 0.3f)
            {
                s.Disc(0, 1.5f, low);
                s.Disc(1, 1.5f, mid);
                s.Disc(2, 0.8f, top);
                s.Set(2 - bump, 1, 1, top);
            }
            else if (variant < 0.58f)
            {
                s.Box(0, 0, 0, 0, 0, 2, PropColor.WoodsBark);
                s.Disc(3, 2.2f, low);
                s.Disc(4, 3.1f, mid);
                s.Disc(5, 2.6f, mid);
                s.Disc(6, 1.6f, top);
                s.Set(3, bump - 1, 5, top);
                s.Set(-3, 1 - bump, 4, low);
            }
            else if (variant < 0.8f)
            {
                // 키 큰 원뿔: 층마다 넓어졌다 좁아져 톱니 실루엣이 난다.
                s.Box(0, 0, 0, 0, 0, 1, PropColor.WoodsBark);
                s.Disc(2, 2.4f, low);
                s.Disc(3, 1.5f, low);
                s.Disc(4, 2.2f, mid);
                s.Disc(5, 1.2f, mid);
                s.Disc(6, 1.5f, mid);
                s.Disc(7, 0.8f, top);
                s.Set(0, 0, 8, top);
            }
            else
            {
                s.Box(0, 0, 0, 0, 0, 2, PropColor.WoodsBark);
                s.Disc(3, 2.2f, low, -1, 0);
                s.Disc(4, 2.2f, mid, -1, 0);
                s.Disc(5, 1.3f, top, -1, 0);
                s.Disc(4, 1.6f, low, 2, 1);
                s.Disc(5, 2.2f, mid, 2, 1);
                s.Disc(6, 2.2f, mid, 2, 1);
                s.Disc(7, 1.3f, top, 2, 1);
            }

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

        /// <summary>
        /// 버섯 숲. 확대 화면의 바닥층(<c>DetailWorld.MushroomFloor</c>)과 거대 버섯에 실제로 있는 구성·색을 줄여 옮긴다(디렉터 요청 2026-12-21):
        /// 먼지버섯, 청록 발광 버섯 밭, 버섯 무리, 요정 고리, 거대 버섯. 0.3 미만의 variant 는 낮은 것들이라 가장자리와 빈터에 쓴다.
        /// 높이는 9칸 이하(구름 껍질 위로 삐져나오지 않게).
        /// </summary>
        public static Shape MushroomShelves(float variant)
        {
            var s = new Shape(PropCells);
            int pick = (int)(variant * 7919f);
            int turn = pick % 2 == 0 ? 1 : -1;
            if (variant < 0.09f)
            {
                s.Box(-1, 0, -1, 0, 0, 1, PropColor.Puffball);
                s.Box(2 * turn, 2 * turn, 1, 1, 0, 0, PropColor.Puffball);
                s.Set(-2 * turn, 2, 0, PropColor.Puffball);
            }
            else if (variant < 0.18f)
            {
                s.Disc(0, 2.8f, PropColor.MyceliumTeal);
                SmallCap(s, -1, -1, 2, PropColor.GlowTeal, PropColor.GlowTeal);
                SmallCap(s, 2 * turn, 0, 1, PropColor.GlowTeal, PropColor.GlowTeal);
                SmallCap(s, 0, 2, 0, PropColor.GlowTeal, PropColor.GlowTeal);
            }
            else if (variant >= 0.3f && variant < 0.38f)
            {
                PropColor ring = pick % 3 == 0 ? PropColor.CapApricot : PropColor.CapRose;
                s.Disc(0, 2.0f, PropColor.SporeMoss);
                for (int i = 0; i < 7; i++)
                {
                    double angle = i * Math.PI * 2.0 / 7.0;
                    int u = (int)Math.Round(Math.Cos(angle) * 3.4);
                    int v = (int)Math.Round(Math.Sin(angle) * 3.4);
                    s.Set(u, v, 0, PropColor.StemCream);
                    s.Disc(1, 1f, ring, u, v);
                }
            }
            else if (variant < 0.55f)
            {
                SmallCap(s, 0, 0, 2, FloorCap(pick), PropColor.SporeWhite);
                SmallCap(s, 3 * turn, 2, 1, FloorCap(pick >> 2), PropColor.SporeWhite);
                SmallCap(s, -2 * turn, 3, 0, FloorCap(pick >> 4), PropColor.SporeWhite);
            }
            else
            {
                PropColor cap = FloorCap(pick);
                s.Box(0, 1, 0, 1, 0, 4, PropColor.StemCream);
                s.Disc(5, 3.8f, cap);
                s.Disc(6, 2.9f, cap);
                s.Disc(7, 1.7f, cap);
                s.Set(-2, turn, 7, PropColor.SporeWhite);
                s.Set(2 * turn, -1, 7, PropColor.SporeWhite);
                s.Set(0, 1, 8, PropColor.SporeWhite);
                s.Set(3, 0, 4, PropColor.GlowTeal);
                s.Set(-3, 0, 4, PropColor.GlowTeal);
            }

            return s;
        }

        private static PropColor FloorCap(int pick)
        {
            return (pick % 4) switch
            {
                0 => PropColor.CapRose,
                1 => PropColor.CapPlum,
                2 => PropColor.CapApricot,
                _ => PropColor.AmanitaRed,
            };
        }

        // 작은 버섯 하나: 줄기 위 2단 갓, 윗단 가운데 얼룩 한 점(확대 화면의 AddMiniMushroom 과 같은 구성).
        private static void SmallCap(Shape s, int u, int v, int stem, PropColor cap, PropColor spot)
        {
            s.Box(u, u, v, v, 0, stem, PropColor.StemCream);
            s.Disc(stem + 1, 1.5f, cap, u, v);
            s.Disc(stem + 2, 1f, cap, u, v);
            s.Set(u, v, stem + 2, spot);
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

        /// <summary>
        /// 빙판: 뾰족한 빙산(2026-12-20 콘셉트 시트). 아래는 짙은 코발트, 위로 갈수록 밝아져 꼭대기는 눈처럼 흰색이다.
        /// 멀리서도 읽히는 큰 실루엣이 목적이라 예전 유빙 갈빗대보다 크게 세운다. PROVISIONAL(확정 아님).
        /// </summary>
        public static Shape IceBergs(float variant)
        {
            var s = new Shape(PropCells);
            int height = 12 + (int)(variant * 8f);
            for (int k = 0; k <= height; k++)
            {
                float t = (float)k / height;
                float radius = 4.6f * Mathf.Pow(1f - t, 0.85f);
                PropColor c = t > 0.72f ? PropColor.IceWhite : t > 0.38f ? PropColor.IceCyan : PropColor.IceDeep;
                // 꼭대기가 살짝 기울어 같은 모양이 반복돼 보이지 않게 한다.
                s.Disc(k, radius, c, k / 7, 0);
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
