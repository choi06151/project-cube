using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 화산 바닥층(2026-12-20 화산 퀄리티 업): 흑요석 조각·불씨 품은 용암 바위·화산재 더미·그을린 그루터기·식어 가는 불씨판·현무암 기둥 무리를 군집으로 놓는다.
    /// 원본 칸(2x2 블록)마다 한 번 굴리며, 굴림은 칸 좌표 해시라 결정적이다.
    /// PROVISIONAL(확정 아님): 확률(1/1000)·군집 비율·크기는 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int VolcanoObsidianPermille = 12;
        private const int VolcanoLavaRockPermille = 9;
        private const int VolcanoAshPermille = 16;
        private const int VolcanoStumpPermille = 5;
        private const int VolcanoEmberPlatePermille = 8;
        private const int VolcanoColumnPermille = 3;

        private static readonly int VolcanoAshLight = BiomeSurfaceBase + ((int)BiomeKind.Volcano * 3) + 2;
        private static readonly int VolcanoAshDark = BiomeSurfaceBase + ((int)BiomeKind.Volcano * 3) + 1;

        private bool UseVolcanoLook(int u, int v)
        {
            return _biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Volcano;
        }

        private void AddVolcanoFloorCell(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (!UseVolcanoLook(u, v) || u % Refine != 0 || v % Refine != 0 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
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

            AddVolcanoFloor(builder, u, v, height, source);
        }

        private bool AddVolcanoFloor(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            if (NearCartPath(u, v) || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null || _surface.ZoneAt(u, v) == SurfaceZone.LavaGroove)
            {
                return false;
            }

            int hash = Hash(source, 18);
            int roll = hash % 1000;
            float du = 0.4f + ((hash >> 8) % 100 * 0.012f);
            float dv = 0.4f + ((hash >> 15) % 100 * 0.012f);
            if (OnLedgeWall(u, v, du, dv) || NearCliff(u, v, height, 3))
            {
                return false;
            }

            int edge = 0;
            if (roll < (edge += VolcanoObsidianPermille))
            {
                AddObsidianShards(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += VolcanoLavaRockPermille))
            {
                AddLavaRock(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += VolcanoAshPermille))
            {
                AddAshMound(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += VolcanoStumpPermille))
            {
                AddCharredStump(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += VolcanoEmberPlatePermille))
            {
                AddEmberPlate(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge + VolcanoColumnPermille))
            {
                AddBasaltColumns(builder, u, v, height, hash);
                return true;
            }

            return false;
        }

        // 흑요석 조각: 검고 윤나는 뾰족한 결정 서넛이 기울어 모여 있고 끝마디는 밝다.
        private void AddObsidianShards(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int dark = PC(PropColor.Obsidian);
            int light = PC(PropColor.ObsidianLight);
            int count = 3 + ((hash >> 4) & 1);
            for (int i = 0; i < count; i++)
            {
                float angle = ((i * 97f) + ((hash >> 3) % 60)) * Mathf.Deg2Rad;
                float reach = i == 0 ? 0f : 0.7f + (((hash >> (i + 5)) & 1) * 0.3f);
                float tall = 1.1f + (((hash >> (i + 8)) & 3) * 0.45f) - (i * 0.15f);
                float x = 1f + (Mathf.Cos(angle) * reach);
                float z = 1f + (Mathf.Sin(angle) * reach);
                MeadowBox(builder, u, v, height, x, tall * 0.5f, z, new Vector3(0.42f, tall, 0.42f), dark);
                MeadowBox(builder, u, v, height, x, tall + 0.12f, z, new Vector3(0.26f, 0.3f, 0.26f), light);
            }

            AddContactShadow(u, v, height, 1f, 1f, 2.4f, 0.45f);
        }

        // 용암 바위: 검은 바위 덩어리가 갈라져 속에서 불씨가 비친다.
        private void AddLavaRock(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int ember = PC(PropColor.Ember);
            MeadowBox(builder, u, v, height, 1.4f, 0.55f, 1.2f, new Vector3(2.2f, 1.1f, 1.8f), CompRock);
            MeadowBox(builder, u, v, height, 1.0f, 1.2f, 1.0f, new Vector3(1.2f, 0.5f, 1.1f), CompRock + 2);
            MeadowBox(builder, u, v, height, 1.4f, 0.55f, 2.14f, new Vector3(0.9f, 0.14f, 0.1f), ember);
            MeadowBox(builder, u, v, height, 2.52f, 0.4f, 1.2f, new Vector3(0.1f, 0.14f, 0.8f), ember);
            MeadowBox(builder, u, v, height, 1.1f, 1.46f, 1.0f, new Vector3(0.5f, 0.08f, 0.1f), ember);
            if (((hash >> 6) & 1) == 0)
            {
                MeadowBox(builder, u, v, height, 3.0f, 0.25f, 0.4f, new Vector3(0.8f, 0.5f, 0.7f), CompRock + 1);
            }

            AddContactShadow(u, v, height, 1.4f, 1.2f, 3.2f, 0.5f);
        }

        // 화산재 더미: 납작한 잿빛 상자 셋을 쌓은 낮은 더미. 바람 쪽으로 기운다.
        private void AddAshMound(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float w = 3.2f + ((hash >> 4) % 3 * 0.6f);
            float d = 2.2f + ((hash >> 6) % 3 * 0.4f);
            float lean = ((hash >> 9) & 1) == 0 ? 0.3f : -0.3f;
            MeadowBox(builder, u, v, height, 1.6f, 0.18f, 1.4f, new Vector3(w, 0.36f, d), VolcanoAshLight);
            MeadowBox(builder, u, v, height, 1.6f + lean, 0.46f, 1.4f, new Vector3(w * 0.6f, 0.26f, d * 0.6f), VolcanoAshLight);
            MeadowBox(builder, u, v, height, 1.6f + (lean * 1.5f), 0.66f, 1.4f, new Vector3(w * 0.3f, 0.2f, d * 0.3f), VolcanoAshLight);
            AddContactShadow(u, v, height, 1.6f, 1.4f, w + 0.6f, 0.3f);
        }

        // 그을린 그루터기: 검게 탄 줄기 토막, 윗면 가장자리에 불씨가 남아 있다.
        private void AddCharredStump(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int ember = PC(PropColor.Ember);
            float tall = 1.3f + (((hash >> 4) & 3) * 0.4f);
            MeadowBox(builder, u, v, height, 1f, tall * 0.5f, 1f, new Vector3(0.9f, tall, 0.9f), CompBark + 2);
            MeadowBox(builder, u, v, height, 1f, tall + 0.03f, 1f, new Vector3(0.5f, 0.08f, 0.5f), ember);
            MeadowBox(builder, u, v, height, 1.7f, 0.18f, 1.2f, new Vector3(0.9f, 0.3f, 0.3f), CompBark + 2);
            AddContactShadow(u, v, height, 1f, 1f, 1.8f, 0.45f);
        }

        // 불씨판: 땅에 붙은 검은 판 위로 식어 가는 불씨 줄이 갈라져 있다.
        private void AddEmberPlate(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int ember = PC(PropColor.Ember);
            float w = 2.8f + ((hash >> 4) % 3 * 0.5f);
            float d = 2.2f + ((hash >> 6) % 3 * 0.5f);
            MeadowBox(builder, u, v, height, 1.4f, 0.03f, 1.2f, new Vector3(w, 0.07f, d), VolcanoAshDark);
            MeadowBox(builder, u, v, height, 1.4f, 0.07f, 1.2f, new Vector3(0.14f, 0.05f, d * 0.9f), ember);
            MeadowBox(builder, u, v, height, 1.0f, 0.07f, 1.0f, new Vector3(w * 0.6f, 0.05f, 0.14f), ember);
        }

        // 현무암 기둥 무리: 키가 다른 검은 기둥이 빽빽이 모인 랜드마크. 드물게 놓는다.
        private void AddBasaltColumns(MeshBuilder builder, int u, int v, int height, int hash)
        {
            int dark = PC(PropColor.Obsidian);
            for (int i = 0; i < 5; i++)
            {
                float x = 0.6f + ((i % 3) * 1.1f);
                float z = 0.6f + ((i / 3) * 1.2f) + ((i & 1) * 0.3f);
                float tall = 1.6f + (((hash >> (i + 3)) & 3) * 0.9f);
                MeadowBox(builder, u, v, height, x, tall * 0.5f, z, new Vector3(1.0f, tall, 1.0f), (i & 1) == 0 ? CompRock : dark);
            }

            AddContactShadow(u, v, height, 1.7f, 1.2f, 4.6f, 0.55f);
        }
    }
}
