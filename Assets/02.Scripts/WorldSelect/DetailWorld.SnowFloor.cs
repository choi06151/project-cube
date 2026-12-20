using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 설원 바닥층(2026-12-20 설원 퀄리티 업, <see cref="SnowLookSwitch"/>): 눈더미·눈 덮인 바위·앙상한 덤불·얼음 웅덩이·눈 쌓인 통나무와 그루터기를
    /// 군집으로 놓는다. 원본 칸(2x2 블록)마다 한 번 굴리며, 굴림은 칸 좌표 해시라 결정적이다. 빌보드 풀은 쓰지 않는다(숲에서 배경과 안 어울렸다).
    /// PROVISIONAL(확정 아님): 확률(1/1000)·군집 비율·크기는 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int SnowDriftNormal = 24;
        private const int SnowDriftPatch = 110;
        private const int SnowRockPermille = 14;
        private const int SnowShrubPermille = 14;
        private const int SnowIcePermille = 10;
        private const int SnowLogPermille = 4;
        private const int SnowStumpPermille = 4;

        // 눈 덮개는 눈 지면 재질(밝은 단)을 써서 바닥 색 지대와 같은 푸른 기를 받는다. 얼음 웅덩이는 빙원 지면의 밝은 단.
        private static readonly int SnowCoverColor = BiomeSurfaceBase + ((int)BiomeKind.Ice * 3) + 2;
        private static readonly int SnowIceColor = BiomeSurfaceBase + ((int)BiomeKind.Ice * 3) + 1;

        private void AddSnowFloorCell(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (!UseSnowLook(u, v) || u % Refine != 0 || v % Refine != 0 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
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

            AddSnowFloor(builder, u, v, height, source);
        }

        private bool AddSnowFloor(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            if (NearCartPath(u, v) || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null)
            {
                return false;
            }

            int hash = Hash(source, 14);
            int roll = hash % 1000;
            int patch = Hash(new Int3(source.X / 6, source.Y, source.Z / 6), 15) % 100;
            bool driftPatch = patch < 22;
            float du = 0.4f + ((hash >> 8) % 100 * 0.012f);
            float dv = 0.4f + ((hash >> 15) % 100 * 0.012f);
            if (OnLedgeWall(u, v, du, dv) || NearCliff(u, v, height, 3))
            {
                return false;
            }

            int edge = 0;
            if (roll < (edge += driftPatch ? SnowDriftPatch : SnowDriftNormal))
            {
                AddSnowDrift(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += SnowRockPermille))
            {
                AddSnowyRock(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += SnowShrubPermille))
            {
                AddBareShrub(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += SnowIcePermille))
            {
                AddIcePuddle(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge += SnowLogPermille))
            {
                AddSnowyLog(builder, u, v, height, hash);
                return true;
            }

            if (roll < (edge + SnowStumpPermille))
            {
                AddSnowyStump(builder, u, v, height, hash);
                return true;
            }

            return false;
        }

        // 눈더미: 납작한 상자 셋을 쌓아 낮은 봉우리로 만든다.
        private void AddSnowDrift(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float w = 3.2f + ((hash >> 4) % 3 * 0.5f);
            float d = 2.4f + ((hash >> 6) % 3 * 0.4f);
            MeadowBox(builder, u, v, height, 1.6f, 0.25f, 1.4f, new Vector3(w, 0.5f, d), SnowCoverColor);
            MeadowBox(builder, u, v, height, 1.7f, 0.65f, 1.4f, new Vector3(w * 0.62f, 0.4f, d * 0.6f), SnowCoverColor);
            MeadowBox(builder, u, v, height, 1.7f, 0.95f, 1.4f, new Vector3(w * 0.3f, 0.3f, d * 0.3f), SnowCoverColor);
            AddContactShadow(u, v, height, 1.6f, 1.4f, w + 0.8f, 0.28f);
        }

        // 눈 덮인 바위: 바위 위에 눈 덮개를 얹는다.
        private void AddSnowyRock(MeshBuilder builder, int u, int v, int height, int hash)
        {
            if ((hash >> 4) % 3 == 0)
            {
                AddMeadowRockFlat(builder, u, v, height, hash);
                MeadowBox(builder, u, v, height, 2f, 1.05f, 1.4f, new Vector3(4.0f, 0.22f, 2.4f), SnowCoverColor);
                AddContactShadow(u, v, height, 2f, 1.4f, 4.6f, 0.5f);
            }
            else
            {
                AddMeadowRockSmall(builder, u, v, height, hash);
                MeadowBox(builder, u, v, height, 1f, 1.05f, 1f, new Vector3(1.5f, 0.2f, 1.3f), SnowCoverColor);
                AddContactShadow(u, v, height, 1f, 1f, 2.4f, 0.45f);
            }
        }

        // 앙상한 덤불: 잎 없는 가는 가지 다섯과 꼭대기에 쌓인 눈.
        private void AddBareShrub(MeshBuilder builder, int u, int v, int height, int hash)
        {
            for (int i = 0; i < 5; i++)
            {
                float angle = ((i * 72f) + ((hash >> 3) % 40)) * Mathf.Deg2Rad;
                float reach = i == 0 ? 0f : 0.55f;
                float tall = 0.9f + (((hash >> (i + 5)) & 3) * 0.3f);
                MeadowBox(builder, u, v, height, 1f + (Mathf.Cos(angle) * reach), tall * 0.5f, 1f + (Mathf.Sin(angle) * reach), new Vector3(0.16f, tall, 0.16f), CompBark + 2);
            }

            MeadowBox(builder, u, v, height, 1f, 1.5f, 1f, new Vector3(0.9f, 0.16f, 0.9f), SnowCoverColor);
            AddContactShadow(u, v, height, 1f, 1f, 2.0f, 0.4f);
        }

        // 얼음 웅덩이: 땅에 붙은 얇은 옅은 푸른 판.
        private void AddIcePuddle(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float w = 2.6f + ((hash >> 4) % 3 * 0.6f);
            float d = 1.8f + ((hash >> 6) % 3 * 0.5f);
            MeadowBox(builder, u, v, height, 1.4f, 0.04f, 1.2f, new Vector3(w, 0.1f, d), SnowIceColor);
            MeadowBox(builder, u, v, height, 1.4f, 0.04f, 1.2f, new Vector3(w * 0.55f, 0.13f, d * 0.55f), SnowIceColor - 1);
        }

        // 눈 쌓인 통나무: 굵은 몸통 위에 눈 띠.
        private void AddSnowyLog(MeshBuilder builder, int u, int v, int height, int hash)
        {
            bool alongU = (hash & 1) == 0;
            Vector3 body = alongU ? new Vector3(3.6f, 1.0f, 1.1f) : new Vector3(1.1f, 1.0f, 3.6f);
            Vector3 cap = alongU ? new Vector3(3.3f, 0.2f, 0.8f) : new Vector3(0.8f, 0.2f, 3.3f);
            MeadowBox(builder, u, v, height, 1f, 0.5f, 1f, body, CompBark);
            MeadowBox(builder, u, v, height, 1f, 1.08f, 1f, cap, SnowCoverColor);
            AddContactShadow(u, v, height, 1f, 1f, 3.4f, 0.5f);
        }

        // 눈 쓴 그루터기: 굵은 밑동과 눈 덮개.
        private void AddSnowyStump(MeshBuilder builder, int u, int v, int height, int hash)
        {
            MeadowBox(builder, u, v, height, 1f, 0.6f, 1f, new Vector3(1.7f, 1.2f, 1.7f), CompBark);
            MeadowBox(builder, u, v, height, 1f, 1.28f, 1f, new Vector3(1.8f, 0.2f, 1.8f), SnowCoverColor);
            AddContactShadow(u, v, height, 1f, 1f, 2.8f, 0.45f);
        }

        // 설원의 큰 바위·작은 돌 윗면에 눈이 소복이 쌓인 덮개를 얹는다. kind: 0 키 큰 바위, 1 납작 바위, 2 작은 돌(AddMeadowRock* 와 같은 좌표).
        private void AddSnowRockCap(MeshBuilder builder, int u, int v, int height, int hash, int kind)
        {
            if (!SnowLookSwitch.Enabled || SlotBiomeAt(_surface.SourceColumn(u, v)) != BiomeKind.Snow)
            {
                return;
            }

            float m;
            switch (kind)
            {
                case 0:
                    m = ((hash >> 5) & 1) == 0 ? 1f : -1f;
                    MeadowBox(builder, u, v, height, 1.5f, 1.9f, 1.5f, new Vector3(3.6f, 0.4f, 3.2f), SnowCoverColor);
                    MeadowBox(builder, u, v, height, 1.5f + (0.3f * m), 3.2f, 1.4f, new Vector3(2.6f, 0.35f, 2.2f), SnowCoverColor);
                    MeadowBox(builder, u, v, height, 1.5f - (0.2f * m), 4.0f, 1.5f, new Vector3(1.3f, 0.3f, 1.3f), SnowCoverColor);
                    break;
                case 1:
                    m = ((hash >> 6) & 1) == 0 ? 1f : -1f;
                    MeadowBox(builder, u, v, height, 2f, 1.1f, 1.4f, new Vector3(4.4f, 0.4f, 2.8f), SnowCoverColor);
                    MeadowBox(builder, u, v, height, 2f - (0.9f * m), 1.95f, 1.1f, new Vector3(2.4f, 0.3f, 2.0f), SnowCoverColor);
                    break;
                default:
                    m = ((hash >> 4) & 1) == 0 ? 1f : -1f;
                    MeadowBox(builder, u, v, height, 1f, 1.1f, 1f, new Vector3(1.8f, 0.3f, 1.6f), SnowCoverColor);
                    MeadowBox(builder, u, v, height, 1f + (0.7f * m), 0.7f, 1.4f, new Vector3(1.0f, 0.25f, 1.0f), SnowCoverColor);
                    break;
            }
        }
    }
}
