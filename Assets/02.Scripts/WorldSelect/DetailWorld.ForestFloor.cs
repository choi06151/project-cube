using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 숲 바닥층(2026-12-20 숲 퀄리티 업, <see cref="ForestLookSwitch"/>): 고사리 덤불·방울꽃 밭을 군집으로 몰고,
    /// 이끼 낀 바위·그루터기·쓰러진 가지를 드문드문 놓는다. 원본 칸(2x2 블록)마다 한 번 굴리며, 굴림은 칸 좌표 해시라 결정적이다.
    /// PROVISIONAL(확정 아님): 확률(1/1000)·군집 비율·크기는 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 군집 굴림(0..99): 0~ThicketEnd 는 고사리 덤불, ThicketEnd~BellEnd 는 방울꽃 밭, 나머지는 보통 바닥.
        private const int ForestThicketEnd = 28;
        private const int ForestBellEnd = 40;

        // 한 원본 칸의 확률(1/1000). 군집 안은 군집 값을 쓴다.
        private const int ForestFernNormal = 70; // 숲 바닥 풀(짧은 잔디) 확률(천분율). PROVISIONAL(확정 아님): 고사리를 뺀 대신 풀을 채움(2026-12-20)
        private const int ForestFernThicket = 280;
        private const int ForestBellNormal = 8;
        private const int ForestBellPatch = 190;
        private const int ForestRockPermille = 11;
        private const int ForestStumpPermille = 5;
        private const int ForestBranchPermille = 12;

        // 원본 칸마다 한 번: 서 있을 수 있는 열(가장자리·줄기·뿌리·물가 제외)에만 숲 바닥층을 놓는다.
        private void AddForestFloorCell(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (!UseForestLook(u, v) || u % Refine != 0 || v % Refine != 0 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
            {
                return;
            }

            int height = _surface.HeightAt(u, v);
            if (height <= 0 || height > _surface.RockHeight || HeightShown(u, v) != height || InMeadowClear(u, v))
            {
                return;
            }

            // 뿌리 위에 소품을 세우면 뿌리가 묻힌다.
            if (UseShapedLandmarks && TrunkDistance(u + 1f, v + 1f) < RootReach + 1.5f)
            {
                return;
            }

            AddForestFloor(builder, u, v, height, source);
        }

        // 바닥 소품 하나를 세웠으면 true(그 칸의 일반 풀·꽃은 건너뛴다).
        private bool AddForestFloor(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            if (!UseForestLook(u, v) || NearCartPath(u, v) || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null)
            {
                return false;
            }

            int hash = Hash(source, 12);
            int roll = hash % 1000;
            int patch = Hash(new Int3(source.X / 5, source.Y, source.Z / 5), 13) % 100;
            bool thicket = patch < ForestThicketEnd;
            bool bellPatch = !thicket && patch < ForestBellEnd;

            int fern = thicket ? ForestFernThicket : ForestFernNormal;
            int bell = bellPatch ? ForestBellPatch : ForestBellNormal;
            float du = 0.4f + ((hash >> 8) % 100 * 0.012f);
            float dv = 0.4f + ((hash >> 15) % 100 * 0.012f);
            if (OnLedgeWall(u, v, du, dv))
            {
                return false;
            }

            int edge = 0;
            if (roll < (edge += fern))
            {
                AddForestFern(u, v, height, du, dv, hash, thicket);
                return true;
            }

            if (roll < (edge += bell))
            {
                AddContactShadow(u, v, height, du, dv, 1.0f, 0.3f);
                AddBillboard(Pick(MeadowBillboardSprites.Bells, hash), u, v, height, du, 0f, dv, 0.9f + ((hash >> 21) % 3 * 0.06f));
                return true;
            }

            bool cliff = NearCliff(u, v, height, 3);
            if (roll < (edge += ForestRockPermille))
            {
                if (!cliff)
                {
                    AddMossyRock(builder, u, v, height, hash);
                    return true;
                }

                return false;
            }

            if (roll < (edge += ForestStumpPermille))
            {
                if (!cliff)
                {
                    AddStump(builder, u, v, height, hash);
                    return true;
                }

                return false;
            }

            if (roll < (edge + ForestBranchPermille) && !cliff)
            {
                AddFallenBranch(builder, u, v, height, hash);
                return true;
            }

            return false;
        }

        // 고사리 한 포기(덤불 안이면 곁에 한 포기 더).
        private void AddForestFern(int u, int v, int height, float du, float dv, int hash, bool thicket)
        {
            Sprite[] ferns = MeadowBillboardSprites.ShortTufts; // 고사리가 배경과 안 어울려 바닥색에 가까운 짧은 잔디로 대신한다
            AddContactShadow(u, v, height, du, dv, 1.5f, 0.32f);
            AddBillboard(Pick(ferns, hash), u, v, height, du, 0f, dv, 1.15f + ((hash >> 21) % 4 * 0.08f));
            if (thicket)
            {
                float pairU = 2f - du;
                float pairV = 2f - dv + 0.4f;
                if (!OnLedgeWall(u, v, pairU, pairV))
                {
                    AddBillboard(Pick(ferns, hash >> 5), u, v, height, pairU, 0f, pairV, 1.0f);
                }
            }
        }

        // 이끼 낀 바위: 작은 돌 또는 낮고 넓은 바위 위에 이끼(잎 색) 덮개를 얹는다.
        private void AddMossyRock(MeshBuilder builder, int u, int v, int height, int hash)
        {
            bool wide = (hash >> 4) % 3 == 0;
            if (wide)
            {
                AddMeadowRockFlat(builder, u, v, height, hash);
                MeadowBox(builder, u, v, height, 2f, 1.05f, 1.4f, new Vector3(4.0f, 0.2f, 2.4f), CompLeaf + 1);
                AddContactShadow(u, v, height, 2f, 1.4f, 4.6f, 0.6f);
            }
            else
            {
                AddMeadowRockSmall(builder, u, v, height, hash);
                MeadowBox(builder, u, v, height, 1f, 1.05f, 1f, new Vector3(1.4f, 0.18f, 1.2f), CompLeaf + 1);
                MeadowBox(builder, u, v, height, 1f, 0.35f, 0.32f, new Vector3(1.1f, 0.7f, 0.14f), CompLeaf + 2);
                AddContactShadow(u, v, height, 1f, 1f, 2.4f, 0.5f);
            }
        }

        // 그루터기: 굵은 밑동, 밝은 나이테 윗면, 땅으로 퍼지는 뿌리 둘.
        private void AddStump(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float m = ((hash >> 6) & 1) == 0 ? 1f : -1f;
            MeadowBox(builder, u, v, height, 1f, 0.7f, 1f, new Vector3(1.8f, 1.4f, 1.8f), CompBark);
            MeadowBox(builder, u, v, height, 1f, 1.43f, 1f, new Vector3(1.5f, 0.12f, 1.5f), CompBark + 1);
            MeadowBox(builder, u, v, height, 1f + (1.0f * m), 0.2f, 1.1f, new Vector3(0.9f, 0.4f, 0.5f), CompBark + 2);
            MeadowBox(builder, u, v, height, 0.9f, 0.2f, 1f - (1.0f * m), new Vector3(0.5f, 0.4f, 0.9f), CompBark + 2);
            AddContactShadow(u, v, height, 1f, 1f, 3.0f, 0.5f);
        }

        // 쓰러진 가지: 길고 가는 몸통 하나와 곁가지 하나.
        private void AddFallenBranch(MeshBuilder builder, int u, int v, int height, int hash)
        {
            bool alongU = (hash & 1) == 0;
            Vector3 trunk = alongU ? new Vector3(3.4f, 0.45f, 0.6f) : new Vector3(0.6f, 0.45f, 3.4f);
            Vector3 twig = alongU ? new Vector3(0.45f, 0.3f, 1.1f) : new Vector3(1.1f, 0.3f, 0.45f);
            MeadowBox(builder, u, v, height, 1f, 0.23f, 1f, trunk, CompBark + 1);
            MeadowBox(builder, u, v, height, alongU ? 1.5f : 1.3f, 0.18f, alongU ? 1.5f : 1.5f, twig, CompBark);
            AddContactShadow(u, v, height, 1f, 1f, 3.0f, 0.4f);
        }
    }
}
