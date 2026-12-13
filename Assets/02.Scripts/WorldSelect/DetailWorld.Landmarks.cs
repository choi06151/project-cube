using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 플레이어 가까이 크게 보이는 대표 환경 모델 두 가지: 초원 나무(퍼지는 밑동·뿌리 + 크기·높이가 다른 수관 덩어리)와
    /// 화산 현무암 기둥(높이가 다른 기둥 묶음 + 깨진 윗단 + 기슭 파편, 갈라진 틈의 발광). 충돌은 기존 줄기 상자(4x4 블록) 그대로다.
    /// 크기는 블록 단위(1 블록 = 0.5 월드, 주인공 키 약 3.6 블록). PROVISIONAL(확정 아님): 모든 크기·색은 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const float TrunkCenter = 2f;

        // 나무 밑 풀·작은 식생이 뿌리를 덮지 않게, 뿌리가 닿는 반경(블록, 줄기 중심 기준).
        private const float RootReach = 7f;

        private bool UseShapedLandmarks => _comparisonOverride != null && _comparisonOverride.ShapedLandmarks;

        // ── 초원 나무 ──

        // 밑동: 위로 갈수록 가늘어지는 판 + 땅을 따라 퍼지다 끝이 낮아져 묻히는 뿌리. 줄기 메시(나무 전용)에 함께 담아 통째 반투명을 따른다.
        private void AddMeadowTreeBase(MeshBuilder builder, int u, int v, int ground, int hash, float mirror)
        {
            const float C = TrunkCenter;
            MeadowBox(builder, u, v, ground, C, 0.35f, C, new Vector3(5.4f, 0.7f, 3.0f), CompBark + 2);
            MeadowBox(builder, u, v, ground, C, 0.35f, C, new Vector3(3.0f, 0.7f, 5.4f), CompBark + 2);
            MeadowBox(builder, u, v, ground, C, 1.0f, C, new Vector3(4.4f, 0.8f, 2.9f), CompBark + 1);
            MeadowBox(builder, u, v, ground, C, 1.0f, C, new Vector3(2.9f, 0.8f, 4.4f), CompBark);

            // 뿌리 다섯: 방향마다 길이가 다르고 끝으로 갈수록 가늘고 낮다. 상자는 축 정렬이라 마디 셋으로 비스듬한 방향을 낸다.
            for (int i = 0; i < 5; i++)
            {
                float angle = (i * 72f) + ((hash >> 3) % 40) - 20f;
                float length = 3.4f + (((hash >> (i * 3)) % 4) * 0.6f);
                var dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad) * mirror);
                for (int s = 0; s < 3; s++)
                {
                    float t = (s + 0.5f) / 3f;
                    float reach = 1.8f + (length * t);
                    float thick = Mathf.Lerp(1.35f, 0.6f, t);
                    float tall = Mathf.Lerp(0.85f, 0.25f, t);
                    MeadowBox(builder, u, v, ground, C + (dir.x * reach), tall * 0.5f, C + (dir.y * reach), new Vector3(thick, tall, thick), s == 0 ? CompBark : CompBark + 1);
                }
            }
        }

        // 크기·높이가 다른 수관 덩어리 넷: 높은 주 덩어리, 한쪽으로 처진 큰 덩어리, 반대쪽 작은 덩어리, 뒤쪽 중간 덩어리.
        private void AddMeadowCrown(MeshBuilder builder, int u, int v, int ground, float crownBase, float spread, float mirror, int dark, int hash, TreeFadeGroup fade)
        {
            const float C = TrunkCenter;
            if (UseVoxelCrowns)
            {
                AddVoxelMeadowCrown(builder, u, v, ground, crownBase, spread, mirror, dark, hash, fade);
                return;
            }

            Sprite[] leaves = MeadowBillboardSprites.LeafClusters;
            AddCrownMass(builder, u, v, ground, new Vector3(C + (0.6f * mirror), crownBase + 4.2f, C - 0.4f), 4.3f * spread, dark, leaves, hash, fade);
            AddCrownMass(builder, u, v, ground, new Vector3(C - (3.6f * mirror * spread), crownBase + 0.2f, C + 1.4f), 3.6f * spread, dark, leaves, hash + 3, fade);
            AddCrownMass(builder, u, v, ground, new Vector3(C + (4.0f * mirror * spread), crownBase + 2.6f, C + 0.8f), 2.5f * spread, dark, leaves, hash + 5, fade);
            AddCrownMass(builder, u, v, ground, new Vector3(C + (0.8f * mirror), crownBase + 1.4f, C + (3.4f * spread)), 3.0f * spread, dark, leaves, hash + 7, fade);

            // 수관과 줄기를 잇는 굵은 가지 둘.
            MeadowBox(builder, u, v, ground, C - (1.4f * mirror), crownBase - 0.6f, C + 0.6f, new Vector3(2.4f, 1.0f, 1.1f), CompBark + 1);
            MeadowBox(builder, u, v, ground, C + (1.5f * mirror), crownBase, C + 0.2f, new Vector3(2.2f, 0.9f, 1.0f), CompBark);
        }

        // 수관 덩어리 하나: 어두운 심(3D) + 둘레 잎 빌보드 + 위쪽 밝은 잎. size 는 덩어리 반지름(블록).
        private void AddCrownMass(MeshBuilder builder, int u, int v, int ground, Vector3 at, float size, int dark, Sprite[] leaves, int hash, TreeFadeGroup fade)
        {
            MeadowBox(builder, u, v, ground, at.x, at.y, at.z, new Vector3(size * 0.95f, size * 0.55f, size * 0.95f), dark);
            // 잎이 많이 겹치면 통째 반투명(알파 0.3)이 겹쳐 쌓여 뒤의 주인공이 안 보인다. 기존 나무(잎 11장)와 비슷하게 덩어리당 3~4장만 둔다.
            int ring = Mathf.Clamp(Mathf.RoundToInt(size), 3, 4);
            for (int i = 0; i < ring; i++)
            {
                float angle = (i / (float)ring * Mathf.PI * 2f) + (hash % 7 * 0.3f);
                float radius = size * 0.95f;
                float shade = 0.80f + ((i % 3) * 0.06f);
                AddBillboard(leaves[(hash + i) % leaves.Length], u, v, ground, at.x + (Mathf.Cos(angle) * radius), at.y - (size * 0.15f) + ((i % 2) * size * 0.2f), at.z + (Mathf.Sin(angle) * radius), size / 3.5f, false, shade, fade);
            }

            if (size >= 4f)
            {
                AddBillboard(leaves[hash % leaves.Length], u, v, ground, at.x, at.y + (size * 0.55f), at.z, size / 4.2f, false, 1.04f, fade);
            }
        }

        // ── 화산 현무암 기둥 ──

        // 높이가 다른 다각 기둥 묶음 + 비스듬히 깨진 윗단 + 기슭 파편. 발광은 기둥 사이 틈과 깨진 단면에만 둔다.
        private void AddBasaltPillar(MeshBuilder builder, int u, int v, int ground, int hash)
        {
            const float C = TrunkCenter;
            float m = ((hash >> 2) & 1) == 0 ? 1f : -1f;
            int dark = PC(PropColor.Basalt);
            int mid = PC(PropColor.BasaltLight);
            int cap = PC(PropColor.AshGray);
            int ember = PC(PropColor.Ember);
            float tall = 7f + ((hash >> 5) % 8);
            bool fine = UseVoxelCrowns;
            if (fine)
            {
                BeginBoxCapture(ember);
            }

            // 주 기둥(충돌 줄기 자리): 깨진 윗단 = 한 단 높은 반쪽 + 낮은 반쪽, 그 단면에 붉은 틈.
            Column(builder, u, v, ground, C, C, 3.2f, tall - 2.2f, dark, mid);
            MeadowBox(builder, u, v, ground, C - (0.7f * m), tall - 1.1f, C, new Vector3(1.8f, 2.2f, 3.0f), dark);
            MeadowBox(builder, u, v, ground, C - (0.7f * m), tall + 0.05f, C, new Vector3(1.8f, 0.1f, 3.0f), cap);
            MeadowBox(builder, u, v, ground, C + (0.85f * m), tall - 2.15f, C + 0.2f, new Vector3(1.3f, 0.1f, 2.4f), cap);
            // 깨진 단면: 높은 반쪽이 낮은 반쪽을 보는 면 전체가 갈라진 붉은 속살이고, 낮은 단 위로 틈이 이어진다.
            MeadowBox(builder, u, v, ground, C + (0.2f * m), tall - 1.1f, C, new Vector3(0.14f, 1.9f, 2.2f), ember);
            MeadowBox(builder, u, v, ground, C + (0.55f * m), tall - 2.1f, C - 0.3f, new Vector3(0.6f, 0.14f, 1.6f), ember);

            // 카메라 쪽(-v) 앞면을 타고 내려오는 세로 균열 하나.
            MeadowBox(builder, u, v, ground, C + (0.35f * m), (tall * 0.5f) - 1.4f, C - 1.62f, new Vector3(0.32f, tall * 0.42f, 0.1f), ember);

            // 옆 기둥 셋: 높이를 서로 다르게.
            Column(builder, u, v, ground, C - (2.6f * m), C + 0.9f, 2.4f, tall * 0.62f, dark, mid);
            Column(builder, u, v, ground, C + (2.3f * m), C - 1.4f, 2.0f, tall * 0.40f, mid, cap);
            Column(builder, u, v, ground, C - (0.6f * m), C + 2.7f, 1.7f, 2.4f, dark, cap);

            // 주 기둥과 큰 옆 기둥 사이 갈라진 세로 틈: 위로 갈수록 가늘다.
            MeadowBox(builder, u, v, ground, C - (1.55f * m), 2.4f, C + 0.5f, new Vector3(0.22f, 3.2f, 0.22f), ember);
            if (tall > 9f)
            {
                MeadowBox(builder, u, v, ground, C - (1.55f * m), 4.6f, C + 0.5f, new Vector3(0.14f, 1.4f, 0.14f), ember);
            }

            // 기슭 파편: 굴러 떨어진 덩어리. 하나만 깨진 면에 불씨가 남는다.
            for (int i = 0; i < 6; i++)
            {
                float angle = (i * 60f) + ((hash >> 7) % 50);
                float reach = 3.4f + (((hash >> (i * 2)) % 4) * 0.5f);
                float size = 0.55f + (((hash >> (i + 9)) % 4) * 0.18f);
                float du = C + (Mathf.Cos(angle * Mathf.Deg2Rad) * reach);
                float dv = C + (Mathf.Sin(angle * Mathf.Deg2Rad) * reach * m);
                MeadowBox(builder, u, v, ground, du, size * 0.4f, dv, new Vector3(size * 1.2f, size * 0.8f, size), i % 2 == 0 ? dark : mid);
                if (i == 1)
                {
                    MeadowBox(builder, u, v, ground, du, size * 0.82f, dv, new Vector3(size * 0.5f, 0.06f, size * 0.4f), ember);
                }
            }

            if (fine)
            {
                EndBoxCapture(builder, u, v, ground);
            }
        }

        // 다각 기둥 하나: 엇갈린 두 상자로 모서리를 깎고, 윗면은 한 톤 밝은 판, 높은 기둥은 가로 마디 한 줄.
        private void Column(MeshBuilder builder, int u, int v, int ground, float cu, float cv, float width, float height, int body, int top)
        {
            float narrow = width * 0.68f;
            MeadowBox(builder, u, v, ground, cu, height * 0.5f, cv, new Vector3(width, height, narrow), body);
            MeadowBox(builder, u, v, ground, cu, height * 0.5f, cv, new Vector3(narrow, height, width), body);
            MeadowBox(builder, u, v, ground, cu, height + 0.05f, cv, new Vector3(narrow, 0.1f, narrow), top);
            if (height > 4f)
            {
                MeadowBox(builder, u, v, ground, cu, height * 0.55f, cv, new Vector3(width + 0.08f, 0.14f, narrow + 0.08f), top);
            }
        }
    }
}
