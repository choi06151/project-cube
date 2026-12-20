using System;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 전체 9군계(초원·숲·설원·빙판·화산·호수·사막·수정 지대·버섯 숲) 공용 큐브 색 팔레트.
    /// 큐브 전체 뷰, 확대 뷰, 미니맵, 시그니처 건물, 보스 6면 껍질이 같은 색 기준을 공유한다.
    /// </summary>
    public static class BiomePalette
    {
        // PROVISIONAL(확정 아님): 파스텔 복셀 9군계 대표 색.
        public static Color AccentOf(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => new Color(0.24f, 0.50f, 0.32f, 1f),
                BiomeKind.Snow => new Color(0.86f, 0.91f, 0.98f, 1f),
                BiomeKind.Ice => new Color(0.62f, 0.80f, 0.96f, 1f),
                BiomeKind.Volcano => new Color(0.36f, 0.24f, 0.24f, 1f),
                BiomeKind.Lake => new Color(0.30f, 0.68f, 0.78f, 1f),
                BiomeKind.Desert => new Color(0.90f, 0.74f, 0.50f, 1f),
                BiomeKind.Crystal => new Color(0.68f, 0.54f, 0.92f, 1f),
                BiomeKind.Mushroom => new Color(0.64f, 0.44f, 0.66f, 1f),
                _ => new Color(0.54f, 0.78f, 0.44f, 1f),
            };
        }

        /// <summary>미니맵 슬롯 칸의 군계 색(약간 변화를 줘 이웃 슬롯과 구분한다).</summary>
        public static Color MinimapColor(BiomeKind biome, int slotId)
        {
            float t = (slotId * 37 % 100) / 100f;
            Color baseCol = AccentOf(biome);
            return Color.Lerp(Color.Lerp(baseCol, Color.black, 0.14f), Color.Lerp(baseCol, Color.white, 0.14f), t);
        }

        /// <summary>큐브 전체 뷰 4단 높이 색(0=골짜기 .. 3=능선). 호수 마른 기슭은 물가 풀색으로 구분한다.</summary>
        public static Color OverviewTier(BiomeKind biome, int tier)
        {
            Color baseCol = SurfaceBase(biome);
            return tier switch
            {
                0 => Color.Lerp(baseCol, Color.black, 0.26f),
                1 => baseCol,
                2 => Color.Lerp(baseCol, Color.white, 0.14f),
                _ => Color.Lerp(baseCol, Color.white, 0.28f),
            };
        }

        /// <summary>확대 뷰 지면 3단 색. 호수 마른 기슭은 수면(청록·남청)과 구분되는 물가 풀색을 쓴다.</summary>
        public static Color DetailTier(BiomeKind biome, int shade)
        {
            Color baseCol = SurfaceBase(biome);
            return shade switch
            {
                1 => Color.Lerp(baseCol, Color.black, 0.08f),
                2 => Color.Lerp(baseCol, Color.white, 0.08f),
                _ => baseCol,
            };
        }

        /// <summary>
        /// 지면 윗면 기본색. 대표색(<see cref="AccentOf"/>, UI·미니맵용)과 달리 실제 땅 색이다.
        /// 화산은 무광 숯검정, 수정 지대는 무광 회갈색 모암(보라는 광맥·결정에만), 호수는 물가 풀색.
        /// </summary>
        public static Color SurfaceBase(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => new Color(0.31f, 0.38f, 0.20f, 1f),
                BiomeKind.Snow => new Color(0.95f, 0.93f, 0.87f, 1f),
                BiomeKind.Ice => new Color(0.70f, 0.84f, 0.96f, 1f),
                BiomeKind.Volcano => new Color(0.17f, 0.16f, 0.17f, 1f),
                BiomeKind.Lake => new Color(0.44f, 0.70f, 0.52f, 1f),
                BiomeKind.Desert => new Color(0.93f, 0.75f, 0.54f, 1f),
                BiomeKind.Crystal => new Color(0.42f, 0.41f, 0.43f, 1f),
                BiomeKind.Mushroom => new Color(0.30f, 0.21f, 0.26f, 1f),
                _ => new Color(0.52f, 0.66f, 0.42f, 1f),
            };
        }

        /// <summary>절삭면 지층 색 수. 표피·중간층(+줄무늬 대체색)·심층(+발광/광맥 대체색).</summary>
        public const int StratumCount = 5;

        /// <summary>
        /// 군계별 3단 절삭면 색. 번호: 0 표피, 1 중간층, 2 중간층 줄무늬/섬유, 3 심층, 4 심층 열맥/정동.
        /// 모든 군계가 같은 갈색 흙·회색 돌을 쓰지 않는다. PROVISIONAL(확정 아님).
        /// </summary>
        public static Color Stratum(BiomeKind biome, int index)
        {
            Color[] set = biome switch
            {
                BiomeKind.Forest => new[] { C(0.22f, 0.27f, 0.15f), C(0.40f, 0.26f, 0.17f), C(0.55f, 0.38f, 0.22f), C(0.34f, 0.37f, 0.39f), C(0.27f, 0.33f, 0.28f) },
                BiomeKind.Snow => new[] { C(0.96f, 0.94f, 0.89f), C(0.60f, 0.69f, 0.78f), C(0.76f, 0.82f, 0.88f), C(0.28f, 0.28f, 0.30f), C(0.40f, 0.40f, 0.42f) },
                BiomeKind.Ice => new[] { C(0.88f, 0.94f, 0.99f), C(0.52f, 0.72f, 0.92f), C(0.95f, 0.98f, 1.00f), C(0.26f, 0.40f, 0.60f), C(0.82f, 0.93f, 1.00f) },
                BiomeKind.Volcano => new[] { C(0.18f, 0.17f, 0.18f), C(0.12f, 0.10f, 0.12f), C(0.26f, 0.24f, 0.25f), C(0.06f, 0.05f, 0.06f), C(0.96f, 0.34f, 0.05f) },
                BiomeKind.Lake => new[] { C(0.82f, 0.76f, 0.60f), C(0.74f, 0.74f, 0.69f), C(0.33f, 0.40f, 0.40f), C(0.42f, 0.50f, 0.58f), C(0.35f, 0.43f, 0.52f) },
                BiomeKind.Desert => new[] { C(0.96f, 0.77f, 0.57f), C(0.86f, 0.62f, 0.34f), C(0.74f, 0.47f, 0.27f), C(0.62f, 0.30f, 0.22f), C(0.70f, 0.38f, 0.26f) },
                BiomeKind.Crystal => new[] { C(0.43f, 0.42f, 0.44f), C(0.50f, 0.49f, 0.53f), C(0.66f, 0.55f, 0.90f), C(0.27f, 0.30f, 0.38f), C(0.55f, 0.88f, 0.80f) },
                BiomeKind.Mushroom => new[] { C(0.28f, 0.21f, 0.22f), C(0.46f, 0.24f, 0.20f), C(0.93f, 0.90f, 0.84f), C(0.42f, 0.44f, 0.46f), C(0.78f, 0.50f, 0.52f) },
                _ => new[] { C(0.48f, 0.62f, 0.38f), C(0.85f, 0.60f, 0.42f), C(0.62f, 0.58f, 0.54f), C(0.58f, 0.56f, 0.52f), C(0.66f, 0.64f, 0.60f) },
            };
            return set[Math.Max(0, Math.Min(StratumCount - 1, index))];
        }

        /// <summary>
        /// 지표 구역 윗면 색. 군계 기본 바닥(<see cref="SurfaceZone.Plain"/> 등)이나 호수 수면처럼 따로 처리하는 구역이면 false.
        /// </summary>
        public static bool TryZoneColor(SurfaceZone zone, out Color color, out bool emissive)
        {
            emissive = false;
            switch (zone)
            {
                case SurfaceZone.CartPath: color = C(0.84f, 0.68f, 0.42f); return true;
                case SurfaceZone.Grove: color = C(0.22f, 0.33f, 0.17f); return true;
                case SurfaceZone.Clearing: color = C(0.55f, 0.42f, 0.25f); return true;
                case SurfaceZone.PackedSnow: color = C(0.78f, 0.83f, 0.92f); return true;
                case SurfaceZone.DeepSnow: color = C(0.98f, 0.96f, 0.91f); return true;
                // 2026-12-20 디렉터: 얼음판은 옅은 푸른 얼음, 물틈은 검정이 아니라 물로 읽히는 맑은 푸른색(큐브 외관 방향과 맞춤). PROVISIONAL(확정 아님).
                case SurfaceZone.SmoothIce: color = C(0.66f, 0.82f, 0.95f); return true;
                case SurfaceZone.Crevasse: color = C(0.22f, 0.46f, 0.70f); return true;
                case SurfaceZone.FrostRim: color = C(0.96f, 0.99f, 1.00f); return true;
                case SurfaceZone.Basalt: color = C(0.15f, 0.14f, 0.15f); return true;
                case SurfaceZone.LavaGroove: color = C(0.96f, 0.36f, 0.05f); emissive = true; return true;
                case SurfaceZone.DuneWindward: color = C(0.96f, 0.77f, 0.57f); return true;
                case SurfaceZone.DuneSlip: color = C(0.91f, 0.72f, 0.52f); return true;
                case SurfaceZone.Sandstone: color = C(0.89f, 0.62f, 0.42f); return true;
                case SurfaceZone.HostRock: color = C(0.42f, 0.41f, 0.43f); return true;
                case SurfaceZone.CrystalVein: color = C(0.66f, 0.55f, 0.90f); return true;
                case SurfaceZone.MyceliumFloor: color = C(0.27f, 0.20f, 0.25f); return true;
                case SurfaceZone.CapShelf: color = C(0.80f, 0.50f, 0.52f); return true;
                default: color = default; return false;
            }
        }

        private static Color C(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }
    }
}
