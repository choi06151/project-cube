using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 같은 큐브 면 안에서 슬롯(군계) 경계를 자연스럽게 섞는다. 경계선을 노이즈로 구불거리게 하고, 경계 둘레 열마다
    /// 이웃 군계 재질을 확률로 골라 일직선 경계가 점점이 번지게 한다. 면 가장자리(큐브 모서리)는 넘지 않는다.
    /// PROVISIONAL(확정 아님): 폭과 노이즈 크기는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 슬롯 폭 대비 섞이는 띠의 반폭(비율)과 구불거림 크기.
        private const float BlendHalfWidthRatio = 0.09f;
        private const float BlendWarpRatio = 0.06f;
        private const float BlendNoiseCellRatio = 0.07f;
        // 모서리 띠 가장자리에서 이웃 면 군계로 칠해지는 열의 비율(0.5 = 반반). PROVISIONAL(확정 아님).
        private const float BandMixMaxChance = 0.5f;
        // 섞기 구간 폭(둥근 띠 폭의 배수). 띠 시작선 바깥 평지까지 이어진다.
        private const float BandMixZoneBands = 3.5f;

        /// <summary>
        /// 열 (u, v) 의 색·재질을 정할 때 읽을 열 좌표. 슬롯 경계 가까이에서는 노이즈로 옮긴 이웃 열을 돌려주고, 먼 열은 자기 자신이다.
        /// 높이·충돌은 원래 열을 쓰므로 모양은 그대로이고 색만 섞인다. 물 경계는 섞지 않는다(수면 높이가 어긋난다).
        /// </summary>
        private void BlendCoords(int u, int v, out int bu, out int bv)
        {
            bu = u;
            bv = v;
            int slot = _surface.SlotWidth;
            float reach = slot * (BlendHalfWidthRatio + BlendWarpRatio);
            if (_biomes == null || slot <= 0 || (!NearSlotLine(u, slot, reach) && !NearSlotLine(v, slot, reach)))
            {
                return;
            }

            float cell = Mathf.Max(1f, slot * BlendNoiseCellRatio);
            float warp = slot * BlendWarpRatio;
            float half = slot * BlendHalfWidthRatio;
            float wu = (SmoothNoise(u / cell, v / cell, 11) - 0.5f) * 2f * warp;
            float wv = (SmoothNoise(u / cell, v / cell, 23) - 0.5f) * 2f * warp;
            float ju = (HashUnit(u, v, 31) - 0.5f) * 2f * half;
            float jv = (HashUnit(u, v, 47) - 0.5f) * 2f * half;
            int last = _surface.Width - 1;
            int su = Mathf.Clamp(Mathf.RoundToInt(u + wu + ju), 0, last);
            int sv = Mathf.Clamp(Mathf.RoundToInt(v + wv + jv), 0, last);
            if (_surface.WaterDepthAt(su, sv) != _surface.WaterDepthAt(u, v))
            {
                return;
            }

            bu = su;
            bv = sv;
        }

        /// <summary>
        /// 모서리 둥근 띠의 열이 모서리 너머 이웃 면 군계로 칠해지는가. 띠 시작에서 0, 가장자리에서 절반까지 늘어나는 확률로
        /// 작은 덩어리(노이즈)와 열별 무작위로 뒤섞는다. 물가·물 위 열은 수면이 어긋나므로 섞지 않는다.
        /// </summary>
        private bool TryBandMix(int u, int v, out BiomeKind neighbor)
        {
            neighbor = BiomeKind.Grass;
            if (_biomes == null)
            {
                return false;
            }

            // 큐브가 그쪽 면을 내놓지 않는 칸(면 가운데 등)은 이웃이 없다. 그런 열은 모서리와 멀어 섞을 일도 없다.
            if (!_surface.TryEdgeNeighbor(u, v, out int slotId, out int distance))
            {
                return false;
            }
            // 둥근 띠(EdgeBand)보다 안쪽 평지에서부터 서서히 섞기 시작해, 띠 시작선과 모서리가 둘 다 눈에 띄지 않게 한다.
            float zone = _surface.EdgeBand * BandMixZoneBands;
            if (distance >= zone)
            {
                return false;
            }

            neighbor = _biomes.OfFaceSlot(slotId);
            BiomeKind own = SlotBiomeAt(_surface.SourceColumn(u, v));
            if (neighbor == own || _surface.WaterDepthAt(u, v) > 0 || _surface.IsShoreAt(u, v))
            {
                return false;
            }

            float depth = 1f - (distance / zone);
            float chance = BandMixMaxChance * Mathf.SmoothStep(0f, 1f, depth);
            // 큰 덩어리·중간 덩어리·열별 무작위를 겹쳐 얼룩이 불규칙하게 뒤섞이게 한다.
            // 무늬는 열 번호가 아니라 둥근 표면의 3차원 점으로 뽑는다: 모서리 양쪽 면이 같은 무늬를 읽어 면을 넘어도 끊기지 않는다.
            SurfaceVector3 p = _surface.SurfacePointAt(u + 0.5f, v + 0.5f);
            float big = SmoothNoise3(p.X / (7f * Refine), p.Y / (7f * Refine), p.Z / (7f * Refine), 61);
            float mid = SmoothNoise3(p.X / (2.5f * Refine), p.Y / (2.5f * Refine), p.Z / (2.5f * Refine), 63);
            float fine = HashUnit3(Mathf.FloorToInt(p.X), Mathf.FloorToInt(p.Y), Mathf.FloorToInt(p.Z), 67);
            float roll = (0.40f * big) + (0.30f * mid) + (0.30f * fine);
            // 양쪽 면이 서로 반대로 읽어야 모서리에서 같은 색이 이어진다(한쪽이 이웃 색이면 다른 쪽은 자기 색). 군계 번호가 작은 쪽을 기준으로 한다.
            if ((int)own > (int)neighbor)
            {
                roll = 1f - roll;
            }

            return roll < chance;
        }

        private BiomeKind BlendedBiomeAt(int u, int v)
        {
            if (TryBandMix(u, v, out BiomeKind mixed))
            {
                return mixed;
            }

            BlendCoords(u, v, out int bu, out int bv);
            return SlotBiomeAt(_surface.SourceColumn(bu, bv));
        }

        private static float HashUnit3(int a, int b, int c, int salt)
        {
            return (Hash(new Int3(a, b, c), salt) & 0xffff) / 65535f;
        }

        // 3차원 값 노이즈(0~1).
        private static float SmoothNoise3(float x, float y, float z, int salt)
        {
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            int z0 = Mathf.FloorToInt(z);
            float fx = x - x0;
            float fy = y - y0;
            float fz = z - z0;
            fx = fx * fx * (3f - (2f * fx));
            fy = fy * fy * (3f - (2f * fy));
            fz = fz * fz * (3f - (2f * fz));
            float c00 = Mathf.Lerp(HashUnit3(x0, y0, z0, salt), HashUnit3(x0 + 1, y0, z0, salt), fx);
            float c10 = Mathf.Lerp(HashUnit3(x0, y0 + 1, z0, salt), HashUnit3(x0 + 1, y0 + 1, z0, salt), fx);
            float c01 = Mathf.Lerp(HashUnit3(x0, y0, z0 + 1, salt), HashUnit3(x0 + 1, y0, z0 + 1, salt), fx);
            float c11 = Mathf.Lerp(HashUnit3(x0, y0 + 1, z0 + 1, salt), HashUnit3(x0 + 1, y0 + 1, z0 + 1, salt), fx);
            return Mathf.Lerp(Mathf.Lerp(c00, c10, fy), Mathf.Lerp(c01, c11, fy), fz);
        }

        private static bool NearSlotLine(int coordinate, int slot, float reach)
        {
            int rest = coordinate % slot;
            return rest < reach || slot - rest < reach;
        }

        private static float HashUnit(int a, int b, int salt)
        {
            return (Hash(new Int3(a, 0, b), salt) & 0xffff) / 65535f;
        }

        // 격자 모서리 값을 부드럽게 이은 값 노이즈(0~1).
        private static float SmoothNoise(float x, float y, int salt)
        {
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            float fx = x - x0;
            float fy = y - y0;
            fx = fx * fx * (3f - (2f * fx));
            fy = fy * fy * (3f - (2f * fy));
            float a = Mathf.Lerp(HashUnit(x0, y0, salt), HashUnit(x0 + 1, y0, salt), fx);
            float b = Mathf.Lerp(HashUnit(x0, y0 + 1, salt), HashUnit(x0 + 1, y0 + 1, salt), fx);
            return Mathf.Lerp(a, b, fy);
        }
    }
}
