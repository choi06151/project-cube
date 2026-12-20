using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 사막 바닥층(2026-12-20 사막 퀄리티 업): 모래 둔덕·마른 덤불·뼈 무더기·바위 무리·굴러다니는 풀뭉치·갈라진 점토판을 군집으로 놓는다.
    /// 원본 칸(2x2 블록)마다 한 번 굴리며, 굴림은 칸 좌표 해시라 결정적이다.
    /// PROVISIONAL(확정 아님): 확률(1/1000)·군집 비율·크기는 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int DesertDuneNormal = 14;
        private const int DesertDunePatch = 60;
        private const int DesertScrubPermille = 14;
        private const int DesertBonePermille = 3;
        private const int DesertRockPermille = 10;
        private const int DesertTumblePermille = 5;
        private const int DesertClayPermille = 12;
        private const int DesertRuinPermille = 2;
        private const int DesertOasisPermille = 2;

        private static readonly int DesertSandLight = BiomeSurfaceBase + ((int)BiomeKind.Desert * 3) + 2;
        private static readonly int DesertSandDark = BiomeSurfaceBase + ((int)BiomeKind.Desert * 3) + 1;

        private bool UseDesertLook(int u, int v)
        {
            return _biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Desert;
        }

        private void AddDesertFloorCell(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (!UseDesertLook(u, v) || u % Refine != 0 || v % Refine != 0 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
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

            AddDesertFloor(builder, u, v, height, source);
        }

        private bool AddDesertFloor(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            if (NearCartPath(u, v) || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null)
            {
                return false;
            }

            int hash = Hash(source, 16);
            int roll = hash % 1000;
            int patch = Hash(new Int3(source.X / 6, source.Y, source.Z / 6), 17) % 100;
            bool dunePatch = patch < 22;
            float du = 0.4f + ((hash >> 8) % 100 * 0.012f);
            float dv = 0.4f + ((hash >> 15) % 100 * 0.012f);
            if (OnLedgeWall(u, v, du, dv) || NearCliff(u, v, height, 3))
            {
                return false;
            }

            int edge = 0;
            if (roll < (edge += dunePatch ? DesertDunePatch : DesertDuneNormal))
            {
                AddSandMound(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += DesertScrubPermille))
            {
                AddDryScrub(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += DesertBonePermille))
            {
                AddBonePile(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += DesertRockPermille))
            {
                AddDesertRockGroup(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += DesertTumblePermille))
            {
                AddTumbleweed(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += DesertClayPermille))
            {
                AddClayPlate(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += DesertRuinPermille))
            {
                AddSandstoneRuin(builder, u, v, height, hash);
                return true;
            }

            // 오아시스는 랜드마크라 더 드물게: 해당 굴림 중에서도 여덟에 하나만 놓는다(디렉터 2026-12-20 "너무 많다"). PROVISIONAL(확정 아님).
            if (roll < (edge + DesertOasisPermille) && ((hash >> 12) & 7) == 0)
            {
                AddOasis(builder, u, v, height, hash);
                return true;
            }

            return false;
        }

        // 모래 둔덕: 납작한 상자 셋을 쌓아 바람에 쓸린 낮은 언덕으로 만든다. 한쪽으로 쏠려 바람 방향이 보인다.
        private void AddSandMound(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float w = 3.6f + ((hash >> 4) % 3 * 0.6f);
            float d = 2.4f + ((hash >> 6) % 3 * 0.4f);
            float lean = ((hash >> 9) & 1) == 0 ? 0.3f : -0.3f;
            MeadowBox(builder, u, v, height, 1.6f, 0.2f, 1.4f, new Vector3(w, 0.4f, d), DesertSandLight);
            MeadowBox(builder, u, v, height, 1.6f + lean, 0.52f, 1.4f, new Vector3(w * 0.62f, 0.3f, d * 0.6f), DesertSandLight);
            MeadowBox(builder, u, v, height, 1.6f + (lean * 1.6f), 0.76f, 1.4f, new Vector3(w * 0.3f, 0.22f, d * 0.3f), DesertSandLight);
            AddContactShadow(u, v, height, 1.6f, 1.4f, w + 0.8f, 0.3f);
        }

        // 마른 덤불: 꺾인 가는 가지 여럿이 부채꼴로 뻗은 갈색 덤불.
        private void AddDryScrub(MeshBuilder builder, int u, int v, int height, int hash)
        {
            for (int i = 0; i < 7; i++)
            {
                float angle = ((i * 51f) + ((hash >> 3) % 40)) * Mathf.Deg2Rad;
                float reach = i == 0 ? 0f : 0.5f + (((hash >> (i + 4)) & 1) * 0.25f);
                float tall = 0.6f + (((hash >> (i + 7)) & 3) * 0.22f);
                MeadowBox(builder, u, v, height, 1f + (Mathf.Cos(angle) * reach), tall * 0.5f, 1f + (Mathf.Sin(angle) * reach), new Vector3(0.14f, tall, 0.14f), (i & 1) == 0 ? CompBark + 1 : Wood + 1);
            }

            AddContactShadow(u, v, height, 1f, 1f, 2.0f, 0.35f);
        }

        // 뼈 무더기: 갈비뼈 몇 개와 두개골 덩어리(크림색).
        private void AddBonePile(MeshBuilder builder, int u, int v, int height, int hash)
        {
            bool alongU = (hash & 1) == 0;
            for (int i = 0; i < 4; i++)
            {
                float offset = 0.35f * i;
                Vector3 rib = alongU ? new Vector3(0.16f, 0.5f, 1.3f) : new Vector3(1.3f, 0.5f, 0.16f);
                MeadowBox(builder, u, v, height, alongU ? 0.7f + offset : 1.1f, 0.3f, alongU ? 1.1f : 0.7f + offset, rib, Snow);
            }

            MeadowBox(builder, u, v, height, 2.0f, 0.3f, 1.3f, new Vector3(0.7f, 0.6f, 0.6f), Snow + 1);
            MeadowBox(builder, u, v, height, 1.5f, 0.1f, 1.1f, new Vector3(2.2f, 0.18f, 1.8f), DesertSandDark);
            AddContactShadow(u, v, height, 1.3f, 1.1f, 2.6f, 0.35f);
        }

        // 바위 무리: 큰 바위 하나와 곁돌 둘.
        private void AddDesertRockGroup(MeshBuilder builder, int u, int v, int height, int hash)
        {
            AddMeadowRockTall(builder, u, v, height, hash);
            MeadowBox(builder, u, v, height, 3.4f, 0.3f, 0.6f, new Vector3(1.2f, 0.6f, 1.0f), CompRock);
            MeadowBox(builder, u, v, height, -0.4f, 0.25f, 2.4f, new Vector3(0.9f, 0.5f, 0.8f), CompRock + 2);
            AddContactShadow(u, v, height, 1.5f, 1.5f, 4.6f, 0.55f);
        }

        // 굴러다니는 풀뭉치: 가지를 어긋나게 얽은 공.
        private void AddTumbleweed(MeshBuilder builder, int u, int v, int height, int hash)
        {
            MeadowBox(builder, u, v, height, 1f, 0.55f, 1f, new Vector3(1.0f, 0.2f, 1.0f), Wood + 1);
            MeadowBox(builder, u, v, height, 1f, 0.55f, 1f, new Vector3(0.2f, 1.0f, 1.0f), CompBark + 1);
            MeadowBox(builder, u, v, height, 1f, 0.55f, 1f, new Vector3(1.0f, 1.0f, 0.2f), Wood + 1);
            MeadowBox(builder, u, v, height, 1f, 0.55f, 1f, new Vector3(0.7f, 0.7f, 0.7f), CompBark + 2);
            AddContactShadow(u, v, height, 1f, 1f, 1.8f, 0.4f);
        }

        // 갈라진 점토판: 땅에 붙은 어두운 판과 갈라진 틈 줄.
        private void AddClayPlate(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float w = 2.8f + ((hash >> 4) % 3 * 0.6f);
            float d = 2.2f + ((hash >> 6) % 3 * 0.5f);
            MeadowBox(builder, u, v, height, 1.4f, 0.03f, 1.2f, new Vector3(w, 0.07f, d), DesertSandDark);
            MeadowBox(builder, u, v, height, 1.4f, 0.06f, 1.2f, new Vector3(0.12f, 0.06f, d * 0.9f), CompBark + 2);
            MeadowBox(builder, u, v, height, 1.0f, 0.06f, 1.2f, new Vector3(w * 0.6f, 0.06f, 0.12f), CompBark + 2);
        }

        // 사암 폐허: 부러진 기둥 둘과 걸쳐진 상인방, 흩어진 잔해. 랜드마크라 드물게 놓는다.
        private void AddSandstoneRuin(MeshBuilder builder, int u, int v, int height, int hash)
        {
            bool tall = ((hash >> 5) & 1) == 0;
            MeadowBox(builder, u, v, height, 0.8f, 1.6f, 1.0f, new Vector3(1.2f, 3.2f, 1.2f), CompRock + 2);
            MeadowBox(builder, u, v, height, 0.8f, 3.3f, 1.0f, new Vector3(1.4f, 0.25f, 1.4f), DesertSandLight);
            MeadowBox(builder, u, v, height, 4.0f, tall ? 1.2f : 0.8f, 1.0f, new Vector3(1.2f, tall ? 2.4f : 1.6f, 1.2f), CompRock + 2);
            MeadowBox(builder, u, v, height, 2.4f, 3.45f, 1.0f, new Vector3(3.8f, 0.5f, 1.1f), CompRock + 1);
            MeadowBox(builder, u, v, height, 2.4f, 0.15f, 2.4f, new Vector3(0.9f, 0.3f, 0.8f), CompRock);
            MeadowBox(builder, u, v, height, 3.0f, 0.2f, -0.4f, new Vector3(0.7f, 0.4f, 0.7f), CompRock + 2);
            MeadowBox(builder, u, v, height, 1.5f, 0.05f, 1.0f, new Vector3(5.6f, 0.1f, 2.6f), DesertSandDark);
            AddContactShadow(u, v, height, 2.4f, 1.0f, 6.0f, 0.5f);
        }

        // 오아시스: 푸른 물웅덩이, 야자수 한두 그루, 가장자리 풀. 물은 호수 수면 재질(푸른 물).
        private void AddOasis(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int water = WaterShallow;
            MeadowBox(builder, u, v, height, 2.0f, 0.02f, 2.0f, new Vector3(6.0f, 0.12f, 4.6f), DesertSandDark);
            MeadowBox(builder, u, v, height, 2.0f, 0.04f, 2.0f, new Vector3(5.0f, 0.12f, 3.6f), water);
            MeadowBox(builder, u, v, height, 2.0f, 0.06f, 2.0f, new Vector3(3.0f, 0.12f, 2.0f), WaterDeep);
            AddPalm(builder, u, v, height, -0.6f, 0.2f, 3.6f + ((hash >> 4) % 3 * 0.5f), hash);
            if (((hash >> 8) & 1) == 0)
            {
                AddPalm(builder, u, v, height, 4.6f, 3.6f, 3.0f + ((hash >> 10) % 3 * 0.5f), hash >> 3);
            }

            MeadowBox(builder, u, v, height, 0.2f, 0.3f, 3.8f, new Vector3(0.4f, 0.6f, 0.4f), CompLeaf);
            MeadowBox(builder, u, v, height, 3.8f, 0.25f, -0.2f, new Vector3(0.4f, 0.5f, 0.4f), CompLeaf + 1);
            AddContactShadow(u, v, height, 2.0f, 2.0f, 6.0f, 0.3f);
        }

        // 야자수: 기운 줄기 세 마디와 부챗살 잎 여섯 장.
        private void AddPalm(MeshBuilder builder, int u, int v, int height, float du, float dv, float tall, int hash)
        {
            float lean = ((hash >> 2) & 1) == 0 ? 0.25f : -0.25f;
            for (int i = 0; i < 3; i++)
            {
                float y = (tall / 3f) * (i + 0.5f);
                MeadowBox(builder, u, v, height, du + (lean * i * 0.5f), y, dv, new Vector3(0.5f, tall / 3f, 0.5f), i == 1 ? Wood + 1 : Wood);
            }

            float topX = du + (lean * 1.5f);
            for (int k = 0; k < 6; k++)
            {
                float angle = (k * 60f) * Mathf.Deg2Rad;
                MeadowBox(builder, u, v, height, topX + (Mathf.Cos(angle) * 0.9f), tall + (k % 2 == 0 ? 0.1f : -0.05f), dv + (Mathf.Sin(angle) * 0.9f), new Vector3(1.6f, 0.18f, 0.45f), k % 2 == 0 ? CompLeaf : CompLeaf + 1);
            }

            MeadowBox(builder, u, v, height, topX, tall + 0.15f, dv, new Vector3(0.7f, 0.3f, 0.7f), CompLeaf + 2);
        }
    }
}
