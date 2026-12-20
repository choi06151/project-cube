using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 설원 전나무(2026-12-20 설원 퀄리티 업, <see cref="SnowLookSwitch"/>): 숲 수관처럼 납작한 복셀 원반을 층층이 쌓고,
    /// 각 층 윗면은 눈, 가장자리 가지 끝은 초록으로 남긴다. 충돌 줄기(4x4 칸)는 그대로다.
    /// PROVISIONAL(확정 아님): 층 수·반지름·눈 덮임 비율은 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private bool UseSnowLook(int u, int v)
        {
            return SnowLookSwitch.Enabled && UseVoxelCrowns && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Snow;
        }

        // 눈 덮인 층층 전나무 한 그루. builder 는 이 나무 전용 메시다.
        private void AddSnowFir(MeshBuilder builder, int u, int v, int ground, int hash)
        {
            const float C = TrunkCenter;
            float spread = 0.9f + ((hash % 3) * 0.1f);
            float mirror = ((hash >> 9) & 1) == 0 ? 1f : -1f;
            int tiers = 4 + ((hash >> 4) % 3);

            // 줄기: 눈에 묻힌 밑동 십자 + 곧은 줄기. 가장 위 층 아래까지 이어진다.
            float firstTier = 4.0f;
            float step = 2.4f;
            float top = firstTier + (step * (tiers - 1));
            MeadowBox(builder, u, v, ground, C, 0.6f, C, new Vector3(3.6f, 1.2f, 2.6f), Wood + 1);
            MeadowBox(builder, u, v, ground, C, 0.6f, C, new Vector3(2.6f, 1.2f, 3.6f), Wood + 1);
            MeadowBox(builder, u, v, ground, C, (top * 0.5f) - 0.5f, C, new Vector3(2.4f, top - 1.0f, 2.4f), Wood); // 꼭대기 층 안에서 끝나 줄기 끝이 삐져나오지 않는다

            for (int i = 0; i < tiers; i++)
            {
                float t = i / (float)(tiers - 1);
                float radius = Mathf.Lerp(6.2f, 1.8f, t) * spread;
                float shift = ((((hash >> (i * 3)) & 3) - 1.5f) * 0.35f) * mirror;
                AddCrownDisc(u, v, ground, new Vector3(C + shift, firstTier + (i * step), C - (shift * 0.6f)), radius, 1.0f, hash + i, null);
            }

            AddCrownDisc(u, v, ground, new Vector3(C, top + 2.0f, C), 0.9f, 1.1f, hash + 9, null);
            EmitSnowCrownVoxels(builder, u, v, ground, hash);
        }

        // 모은 칸의 드러난 면만 그린다. 윗면은 눈(가장자리 칸은 일부 초록), 옆·아랫면은 초록의 밝은·중간·어두운 단.
        private void EmitSnowCrownVoxels(MeshBuilder builder, int u, int v, int ground, int hash)
        {
            int leafMid = LeafPine;
            int leafLight = LeafPine + 1;
            int leafDark = LeafPine + 2;
            foreach (Vector3Int cell in _crownVoxels)
            {
                int roll = CrownHash(cell.x, cell.y, cell.z, hash + 31) % 100;
                bool open = !_crownVoxels.Contains(cell + Vector3Int.up);
                bool rim = !_crownVoxels.Contains(cell + Vector3Int.right) || !_crownVoxels.Contains(cell + Vector3Int.left)
                    || !_crownVoxels.Contains(cell + new Vector3Int(0, 0, 1)) || !_crownVoxels.Contains(cell + new Vector3Int(0, 0, -1));
                foreach (Vector3Int direction in CrownDirections)
                {
                    if (_crownVoxels.Contains(cell + direction))
                    {
                        continue;
                    }

                    int color;
                    if (direction == Vector3Int.up)
                    {
                        // 가장자리 칸은 가지 끝이 드러나게 절반쯤 초록으로 남긴다. 눈 칸은 잎 위에 얹힌 얇은 눈판으로 따로 올린다(깊이감).
                        if (!(rim && roll < 30) && roll < 95)
                        {
                            float thick = rim ? 0.5f : 0.9f;
                            float slabU = u + cell.x + 0.5f;
                            float slabV = v + cell.z + 0.5f;
                            builder.AddBox(ToPosition(slabU, ground + cell.y + 0.5f + (thick * 0.5f), slabV), new Vector3(1.1f, thick, 1.1f), roll < 60 ? SnowCoverColor : SnowCoverColor - 2, BasisAt(slabU, slabV));
                            continue;
                        }

                        color = leafLight;
                    }
                    else if (direction == Vector3Int.down)
                    {
                        color = leafDark;
                    }
                    else
                    {
                        color = open ? (roll < 55 ? leafMid : leafLight) : (roll < 55 ? leafDark : leafMid);
                    }

                    float cu = cell.x + 0.5f;
                    float cv = cell.z + 0.5f;
                    builder.AddFace(ToPosition(u + cu, ground + cell.y + 0.5f, v + cv), Vector3.one, direction, color, BasisAt(u + cu, v + cv));
                }
            }

            _crownVoxels.Clear();
        }
    }
}
