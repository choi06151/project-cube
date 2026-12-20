using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 버섯숲 바닥층(2026-12-20 수정·버섯숲 퀄리티 업): 버섯 무리·요정 고리·빛나는 버섯 밭·뽀얀 먼지버섯·균사판·거대 버섯을 군집으로 놓는다.
    /// 원본 칸(2x2 블록)마다 한 번 굴리며, 굴림은 칸 좌표 해시라 결정적이다.
    /// PROVISIONAL(확정 아님): 확률(1/1000)·군집 비율·크기는 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int MushroomClusterPermille = 28;
        private const int MushroomRingPermille = 6;
        private const int MushroomGlowPermille = 12;
        private const int MushroomPuffPermille = 9;
        private const int MushroomThreadPermille = 8;
        private const int MushroomGiantPermille = 4;

        private bool UseMushroomLook(int u, int v)
        {
            return _biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Mushroom;
        }

        private void AddMushroomFloorCell(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (!UseMushroomLook(u, v) || u % Refine != 0 || v % Refine != 0 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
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

            AddMushroomFloor(builder, u, v, height, source);
        }

        private bool AddMushroomFloor(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            if (NearCartPath(u, v) || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null)
            {
                return false;
            }

            int hash = Hash(source, 20);
            int roll = hash % 1000;
            float du = 0.4f + ((hash >> 8) % 100 * 0.012f);
            float dv = 0.4f + ((hash >> 15) % 100 * 0.012f);
            if (OnLedgeWall(u, v, du, dv) || NearCliff(u, v, height, 3))
            {
                return false;
            }

            int edge = 0;
            if (roll < (edge += MushroomClusterPermille))
            {
                AddMushroomCluster(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += MushroomRingPermille))
            {
                AddFairyRing(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += MushroomGlowPermille))
            {
                AddGlowPatch(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += MushroomPuffPermille))
            {
                AddPuffballs(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += MushroomThreadPermille))
            {
                AddMyceliumPlate(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge + MushroomGiantPermille))
            {
                AddGiantMushroom(builder, u, v, height, hash);
                return true;
            }

            return false;
        }

        // 버섯 하나: 크림색 줄기에 2단 갓. 갓 윗단 한가운데에 얼룩 한 점을 얹는다.
        private void AddMiniMushroom(MeshBuilder builder, int u, int v, int height, float x, float z, float scale, int cap, int spot)
        {
            float stem = 0.5f * scale;
            MeadowBox(builder, u, v, height, x, stem * 0.5f, z, new Vector3(0.22f * scale, stem, 0.22f * scale), PC(PropColor.StemCream));
            MeadowBox(builder, u, v, height, x, stem + (0.08f * scale), z, new Vector3(0.78f * scale, 0.16f * scale, 0.78f * scale), cap);
            MeadowBox(builder, u, v, height, x, stem + (0.24f * scale), z, new Vector3(0.5f * scale, 0.16f * scale, 0.5f * scale), cap);
            MeadowBox(builder, u, v, height, x, stem + (0.34f * scale), z, new Vector3(0.14f * scale, 0.06f * scale, 0.14f * scale), spot);
        }

        private int FloorMushroomCap(int hash, int index)
        {
            switch ((hash >> (index + 3)) % 4)
            {
                case 0: return PC(PropColor.CapRose);
                case 1: return PC(PropColor.CapPlum);
                case 2: return PC(PropColor.CapApricot);
                default: return PC(PropColor.AmanitaRed);
            }
        }

        // 버섯 무리: 크기가 다른 버섯 서넛이 옹기종기 모인다.
        private void AddMushroomCluster(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int count = 3 + ((hash >> 4) & 1);
            for (int i = 0; i < count; i++)
            {
                float angle = ((i * 103f) + ((hash >> 3) % 60)) * Mathf.Deg2Rad;
                float reach = i == 0 ? 0f : 0.75f;
                float scale = 1.6f - (i * 0.3f) + (((hash >> (i + 6)) & 3) * 0.12f);
                AddMiniMushroom(builder, u, v, height, 1f + (Mathf.Cos(angle) * reach), 1f + (Mathf.Sin(angle) * reach), scale, FloorMushroomCap(hash, i), PC(PropColor.SporeWhite));
            }

            AddContactShadow(u, v, height, 1f, 1f, 2.4f, 0.35f);
        }

        // 요정 고리: 작은 버섯 일곱 개가 둥글게 둘러선다. 가운데는 비어 있다.
        private void AddFairyRing(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int cap = (hash & 1) == 0 ? PC(PropColor.CapRose) : PC(PropColor.CapApricot);
            for (int i = 0; i < 7; i++)
            {
                float angle = i * (360f / 7f) * Mathf.Deg2Rad;
                AddMiniMushroom(builder, u, v, height, 1.8f + (Mathf.Cos(angle) * 1.5f), 1.8f + (Mathf.Sin(angle) * 1.5f), 0.9f, cap, PC(PropColor.SporeWhite));
            }

            MeadowBox(builder, u, v, height, 1.8f, 0.03f, 1.8f, new Vector3(2.0f, 0.06f, 2.0f), PC(PropColor.SporeMoss));
        }

        // 빛나는 버섯 밭: 청록 버섯이 균사 위에 자란다.
        private void AddGlowPatch(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int glow = PC(PropColor.GlowTeal);
            MeadowBox(builder, u, v, height, 1.4f, 0.03f, 1.2f, new Vector3(2.8f, 0.06f, 2.2f), PC(PropColor.MyceliumTeal));
            AddMiniMushroom(builder, u, v, height, 0.7f, 0.8f, 1.2f, glow, glow);
            AddMiniMushroom(builder, u, v, height, 1.9f, 1.0f, 0.9f, glow, glow);
            AddMiniMushroom(builder, u, v, height, 1.3f, 1.8f, 0.7f, glow, glow);
            AddContactShadow(u, v, height, 1.4f, 1.2f, 2.6f, 0.3f);
        }

        // 먼지버섯: 뽀얀 공 서넛(밟으면 포자를 뿜을 것 같은 모양).
        private void AddPuffballs(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int puff = PC(PropColor.Puffball);
            MeadowBox(builder, u, v, height, 1.0f, 0.3f, 1.0f, new Vector3(0.8f, 0.6f, 0.8f), puff);
            MeadowBox(builder, u, v, height, 1.0f, 0.64f, 1.0f, new Vector3(0.5f, 0.12f, 0.5f), puff);
            MeadowBox(builder, u, v, height, 2.0f, 0.2f, 1.5f, new Vector3(0.55f, 0.4f, 0.55f), puff);
            MeadowBox(builder, u, v, height, 0.6f, 0.15f, 2.1f, new Vector3(0.4f, 0.3f, 0.4f), puff);
            AddContactShadow(u, v, height, 1.2f, 1.3f, 2.8f, 0.35f);
        }

        // 균사판: 땅에 붙은 판 위로 청록 균사 줄이 갈라져 퍼진다.
        private void AddMyceliumPlate(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int teal = PC(PropColor.MyceliumTeal);
            float w = 2.8f + ((hash >> 4) % 3 * 0.5f);
            float d = 2.2f + ((hash >> 6) % 3 * 0.5f);
            MeadowBox(builder, u, v, height, 1.4f, 0.03f, 1.2f, new Vector3(w, 0.07f, d), PC(PropColor.SporeMoss));
            MeadowBox(builder, u, v, height, 1.4f, 0.07f, 1.2f, new Vector3(0.14f, 0.05f, d * 0.9f), teal);
            MeadowBox(builder, u, v, height, 1.0f, 0.07f, 1.0f, new Vector3(w * 0.6f, 0.05f, 0.14f), PC(PropColor.GlowTeal));
        }

        // 거대 버섯: 굵은 줄기에 넓은 3단 갓과 흰 얼룩, 갓 밑 가장자리에 작은 청록 불빛. 랜드마크라 드물게 놓는다.
        private void AddGiantMushroom(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int cap = FloorMushroomCap(hash, 0);
            MeadowBox(builder, u, v, height, 2.0f, 1.8f, 2.0f, new Vector3(1.2f, 3.6f, 1.2f), PC(PropColor.StemCream));
            MeadowBox(builder, u, v, height, 2.0f, 3.7f, 2.0f, new Vector3(4.8f, 0.4f, 4.8f), cap);
            MeadowBox(builder, u, v, height, 2.0f, 4.1f, 2.0f, new Vector3(3.6f, 0.4f, 3.6f), cap);
            MeadowBox(builder, u, v, height, 2.0f, 4.5f, 2.0f, new Vector3(2.2f, 0.4f, 2.2f), cap);
            MeadowBox(builder, u, v, height, 0.9f, 4.72f, 1.4f, new Vector3(0.6f, 0.08f, 0.6f), PC(PropColor.SporeWhite));
            MeadowBox(builder, u, v, height, 2.9f, 4.32f, 2.8f, new Vector3(0.7f, 0.08f, 0.7f), PC(PropColor.SporeWhite));
            MeadowBox(builder, u, v, height, 1.6f, 4.3f, 3.5f, new Vector3(0.5f, 0.08f, 0.5f), PC(PropColor.SporeWhite));
            MeadowBox(builder, u, v, height, 0.1f, 3.4f, 2.0f, new Vector3(0.16f, 0.16f, 0.16f), PC(PropColor.GlowTeal));
            MeadowBox(builder, u, v, height, 3.9f, 3.4f, 2.0f, new Vector3(0.16f, 0.16f, 0.16f), PC(PropColor.GlowTeal));
            AddContactShadow(u, v, height, 2.0f, 2.0f, 5.4f, 0.5f);
        }
    }
}
