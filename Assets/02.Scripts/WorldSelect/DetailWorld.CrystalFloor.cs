using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 수정 지대 바닥층(2026-12-20 수정·버섯숲 퀄리티 업): 쪼개진 정동석·잔 결정 무리·수정판·결정 문을 군집으로 놓는다.
    /// 원본 칸(2x2 블록)마다 한 번 굴리며, 굴림은 칸 좌표 해시라 결정적이다.
    /// PROVISIONAL(확정 아님): 확률(1/1000)·군집 비율·크기는 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int CrystalGeodePermille = 9;
        private const int CrystalShardFieldPermille = 16;
        private const int CrystalSlabPermille = 8;
        private const int CrystalGatePermille = 2;

        private bool UseCrystalLook(int u, int v)
        {
            return _biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Crystal;
        }

        private void AddCrystalFloorCell(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (!UseCrystalLook(u, v) || u % Refine != 0 || v % Refine != 0 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
            {
                return;
            }

            int height = _surface.HeightAt(u, v);
            if (height <= 0 || height > _surface.RockHeight || HeightShown(u, v) != height || InMeadowClear(u, v))
            {
                return;
            }

            if (UseShapedLandmarks && TrunkDistance(u + 1f, v + 1f) < RootReach + 1.5f)
            {
                return;
            }

            AddCrystalFloor(builder, u, v, height, source);
        }

        private bool AddCrystalFloor(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            if (NearCartPath(u, v) || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null)
            {
                return false;
            }

            int hash = Hash(source, 19);
            int roll = hash % 1000;
            float du = 0.4f + ((hash >> 8) % 100 * 0.012f);
            float dv = 0.4f + ((hash >> 15) % 100 * 0.012f);
            if (OnLedgeWall(u, v, du, dv) || NearCliff(u, v, height, 3))
            {
                return false;
            }

            int edge = 0;
            if (roll < (edge += CrystalGeodePermille))
            {
                AddGeode(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += CrystalShardFieldPermille))
            {
                AddShardField(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += CrystalSlabPermille))
            {
                AddQuartzSlab(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge + CrystalGatePermille))
            {
                AddCrystalGate(builder, u, v, height, hash);
                return true;
            }

            return false;
        }

        // 정동석: 쪼개진 바위 덩어리 속에 보라 결정이 가득 차 있고, 한쪽에 청록 결정이 비친다.
        private void AddGeode(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int rock = PC(PropColor.HostStone);
            int rockLight = PC(PropColor.HostStoneLight);
            int violet = PC(PropColor.Amethyst);
            int lilac = PC(PropColor.SpireLilac);
            int mint = PC(PropColor.MintCrystal);
            MeadowBox(builder, u, v, height, 1.4f, 0.45f, 1.2f, new Vector3(2.4f, 0.9f, 2.0f), rock);
            MeadowBox(builder, u, v, height, 1.4f, 0.95f, 1.2f, new Vector3(1.6f, 0.18f, 1.2f), rockLight);
            MeadowBox(builder, u, v, height, 1.4f, 1.05f, 1.2f, new Vector3(1.1f, 0.3f, 0.8f), violet);
            MeadowBox(builder, u, v, height, 1.0f, 1.3f, 1.1f, new Vector3(0.3f, 0.55f, 0.3f), lilac);
            MeadowBox(builder, u, v, height, 1.7f, 1.4f, 1.3f, new Vector3(0.28f, 0.75f, 0.28f), violet);
            MeadowBox(builder, u, v, height, 2.2f, 1.2f, 0.9f, new Vector3(0.24f, 0.4f, 0.24f), mint);
            AddContactShadow(u, v, height, 1.4f, 1.2f, 3.2f, 0.45f);
        }

        // 잔 결정 무리: 크기가 다른 가는 결정이 땅에서 부채꼴로 돋는다. 보라·연보라·청록이 섞인다.
        private void AddShardField(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int count = 5 + ((hash >> 4) % 3);
            for (int i = 0; i < count; i++)
            {
                float angle = ((i * 67f) + ((hash >> 3) % 50)) * Mathf.Deg2Rad;
                float reach = i == 0 ? 0f : 0.45f + (((hash >> (i + 5)) & 3) * 0.2f);
                float tall = 0.55f + (((hash >> (i + 8)) & 3) * 0.3f);
                int color = (i % 3) == 0 ? PC(PropColor.MintCrystal) : ((i % 3) == 1 ? PC(PropColor.Amethyst) : PC(PropColor.SpireLilac));
                float x = 1f + (Mathf.Cos(angle) * reach);
                float z = 1f + (Mathf.Sin(angle) * reach);
                MeadowBox(builder, u, v, height, x, tall * 0.5f, z, new Vector3(0.22f, tall, 0.22f), color);
                MeadowBox(builder, u, v, height, x, tall + 0.1f, z, new Vector3(0.12f, 0.2f, 0.12f), PC(PropColor.QuartzWhite));
            }

            AddContactShadow(u, v, height, 1f, 1f, 2.2f, 0.35f);
        }

        // 수정판: 땅에 붙은 연보라 판 위에 맑은 결정 줄이 갈라져 있다.
        private void AddQuartzSlab(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float w = 2.8f + ((hash >> 4) % 3 * 0.5f);
            float d = 2.2f + ((hash >> 6) % 3 * 0.5f);
            MeadowBox(builder, u, v, height, 1.4f, 0.03f, 1.2f, new Vector3(w, 0.07f, d), PC(PropColor.HostStoneLight));
            MeadowBox(builder, u, v, height, 1.4f, 0.07f, 1.2f, new Vector3(0.14f, 0.05f, d * 0.9f), PC(PropColor.Amethyst));
            MeadowBox(builder, u, v, height, 1.0f, 0.07f, 1.0f, new Vector3(w * 0.6f, 0.05f, 0.14f), PC(PropColor.MintCrystal));
        }

        // 결정 문: 키 큰 결정 기둥 둘 위에 결정 상인방이 걸린 랜드마크. 드물게 놓는다.
        private void AddCrystalGate(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int violet = PC(PropColor.SpireViolet);
            int lilac = PC(PropColor.SpireLilac);
            int mint = PC(PropColor.SpireMint);
            MeadowBox(builder, u, v, height, 0.8f, 1.5f, 1.0f, new Vector3(0.9f, 3.0f, 0.9f), violet);
            MeadowBox(builder, u, v, height, 0.8f, 3.2f, 1.0f, new Vector3(0.5f, 0.6f, 0.5f), lilac);
            MeadowBox(builder, u, v, height, 4.2f, 1.2f, 1.0f, new Vector3(0.9f, 2.4f, 0.9f), violet);
            MeadowBox(builder, u, v, height, 4.2f, 2.7f, 1.0f, new Vector3(0.5f, 0.6f, 0.5f), lilac);
            MeadowBox(builder, u, v, height, 2.5f, 3.0f, 1.0f, new Vector3(3.6f, 0.4f, 0.7f), mint);
            MeadowBox(builder, u, v, height, 2.5f, 0.05f, 1.0f, new Vector3(5.6f, 0.1f, 2.4f), PC(PropColor.HostStoneLight));
            AddContactShadow(u, v, height, 2.5f, 1.0f, 6.0f, 0.5f);
        }
    }
}
