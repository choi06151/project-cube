using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 중간 스케일 지면 오르내림(<see cref="GroundSwell"/>)을 면에 얹는 연결부. 계산은 순수 클래스가 하고, 여기서는
    /// 높이 필터가 쓸 "열마다 더할 블록 수"를 구획(타일) 단위로 만들어 둔다.
    /// 멈춤 칸(원래 지형의 단차·물·굴 입구·모서리 띠·매끈해야 하는 바닥)과의 거리는 타일 둘레의 여유 열까지 보고 구한다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int SwellTile = 32;

        /// <summary>
        /// 열 (u, v) 에 더할 높이(블록)를 돌려주는 함수를 만든다. <paramref name="baseAt"/> 은 오르내림을 더하기 전 높이다.
        /// 결과는 타일 단위로 한 번만 계산해 둔다(높이는 한 프레임에도 수만 번 읽힌다).
        /// </summary>
        private Func<int, int, int> BuildSwellOffsets(Func<int, int, int> baseAt)
        {
            var swell = new GroundSwell(unchecked(ReliefSeed() ^ 0x51ED270B));
            float[] slotScales = BuildSlotSwellScales();
            var tiles = new Dictionary<long, int[]>();
            int margin = GroundSwell.Ramp + 1;
            int side = SwellTile + (2 * margin);

            float ScaleAt(int u, int v)
            {
                float slotWidth = _surface.SlotWidth;
                float fu = Mathf.Clamp((u / slotWidth) - 0.5f, 0f, 2f);
                float fv = Mathf.Clamp((v / slotWidth) - 0.5f, 0f, 2f);
                int iu = Mathf.Min(Mathf.FloorToInt(fu), 1);
                int iv = Mathf.Min(Mathf.FloorToInt(fv), 1);
                float tu = fu - iu;
                float tv = fv - iv;
                float near = Mathf.Lerp(slotScales[(iu * 3) + iv], slotScales[((iu + 1) * 3) + iv], tu);
                float far = Mathf.Lerp(slotScales[(iu * 3) + iv + 1], slotScales[((iu + 1) * 3) + iv + 1], tu);
                return Mathf.Lerp(near, far, tv);
            }

            int[] BuildTile(int tileU, int tileV)
            {
                int originU = (tileU * SwellTile) - margin;
                int originV = (tileV * SwellTile) - margin;
                int grid = side + 2;
                var heights = new int[grid * grid];
                for (int i = 0; i < grid; i++)
                {
                    for (int j = 0; j < grid; j++)
                    {
                        int u = originU - 1 + i;
                        int v = originV - 1 + j;
                        heights[(i * grid) + j] = u < 0 || v < 0 || u >= _surface.Width || v >= _surface.Width ? -1 : baseAt(u, v);
                    }
                }

                var stop = new bool[side * side];
                for (int i = 0; i < side; i++)
                {
                    for (int j = 0; j < side; j++)
                    {
                        int u = originU + i;
                        int v = originV + j;
                        int here = heights[((i + 1) * grid) + j + 1];
                        stop[(i * side) + j] = here <= 0 || IsSwellExcluded(u, v)
                            || heights[(i * grid) + j + 1] != here || heights[((i + 2) * grid) + j + 1] != here
                            || heights[((i + 1) * grid) + j] != here || heights[((i + 1) * grid) + j + 2] != here;
                    }
                }

                int[] distances = GroundSwell.StopDistances(stop, side, side, GroundSwell.Ramp + 2);
                var offsets = new int[SwellTile * SwellTile];
                for (int i = 0; i < SwellTile; i++)
                {
                    for (int j = 0; j < SwellTile; j++)
                    {
                        int u = (tileU * SwellTile) + i;
                        int v = (tileV * SwellTile) + j;
                        if (u >= _surface.Width || v >= _surface.Width)
                        {
                            continue;
                        }

                        int here = heights[((i + margin + 1) * grid) + j + margin + 1];
                        int offset = swell.OffsetAt(u, v, distances[((i + margin) * side) + j + margin], ScaleAt(u, v));
                        // 읽을 수 있는 가장 높은 층 아래, 바닥 위에 머문다.
                        offsets[(i * SwellTile) + j] = Mathf.Clamp(offset, 2 - here, _surface.MaxHeight - 3 - here);
                    }
                }

                return offsets;
            }

            int[] TileAt(int tileU, int tileV)
            {
                long key = ((long)tileU << 32) | (uint)tileV;
                if (!tiles.TryGetValue(key, out int[] offsets))
                {
                    offsets = BuildTile(tileU, tileV);
                    tiles[key] = offsets;
                }

                return offsets;
            }

            return (u, v) =>
            {
                if (u < 0 || v < 0 || u >= _surface.Width || v >= _surface.Width)
                {
                    return 0;
                }

                int tileU = u / SwellTile;
                int tileV = v / SwellTile;
                int[] offsets = TileAt(tileU, tileV);
                return offsets[((u - (tileU * SwellTile)) * SwellTile) + (v - (tileV * SwellTile))];
            };
        }

        // 면을 3×3 슬롯으로 보고, 슬롯 가운데 군계의 배율을 구한다. 열마다는 이 값들을 부드럽게 섞어 군계 경계에서 높낮이가 튀지 않게 한다.
        private float[] BuildSlotSwellScales()
        {
            var scales = new float[9];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int u = Mathf.Clamp(Mathf.RoundToInt((i + 0.5f) * _surface.SlotWidth), 0, _surface.Width - 1);
                    int v = Mathf.Clamp(Mathf.RoundToInt((j + 0.5f) * _surface.SlotWidth), 0, _surface.Width - 1);
                    scales[(i * 3) + j] = SwellScaleOf(_biomes != null ? SlotBiomeAt(_surface.SourceColumn(u, v)) : BiomeKind.Grass);
                }
            }

            return scales;
        }

        // 군계 성격에 맞춘 높낮이 배율. PROVISIONAL(확정 아님): 시안 값이다. 숲은 나무가 높이를 가리므로 낮게, 사막·화산은 크게.
        private static float SwellScaleOf(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Desert: return 1.0f;
                case BiomeKind.Volcano: return 1.0f;
                case BiomeKind.Snow: return 0.9f;
                case BiomeKind.Crystal: return 0.9f;
                case BiomeKind.Mushroom: return 0.8f;
                case BiomeKind.Grass: return 0.7f;
                case BiomeKind.Lake: return 0.7f;
                case BiomeKind.Forest: return 0.5f;
                case BiomeKind.Ice: return 0.5f;
                default: return 0.7f;
            }
        }

        // 오르내림을 넣지 않는 열: 높낮이 필터(IsReliefExcluded)와 같되, 매끈한 얼음 바닥은 완만한 오르내림을 받는다.
        private bool IsSwellExcluded(int u, int v)
        {
            if (u < 1 || v < 1 || u >= _surface.Width - 1 || v >= _surface.Width - 1 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
            {
                return true;
            }

            if (_surface.IsWaterAt(u, v) || _surface.IsShoreAt(u, v) || _surface.MouthDistanceSquared(u, v) <= TerraceMouthKeepOutSquared)
            {
                return true;
            }

            switch (_surface.ZoneAt(u, v))
            {
                case SurfaceZone.Crevasse:
                case SurfaceZone.LavaGroove:
                case SurfaceZone.Shore:
                case SurfaceZone.ShallowWater:
                case SurfaceZone.DeepWater:
                case SurfaceZone.CartPath:
                case SurfaceZone.CapShelf:
                    return true;
                default:
                    return false;
            }
        }
    }
}
