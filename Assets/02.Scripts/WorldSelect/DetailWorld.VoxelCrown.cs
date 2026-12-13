using System.Collections.Generic;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 3D 수관(F4, Graytail 비교 시안): 잎 빌보드 대신 블록 격자에 맞춘 복셀 잎 덩어리. 덩어리 여럿을 한 칸 집합으로 모은 뒤
    /// 드러난 면만 그려 겹친 덩어리 사이에 같은 면이 두 번 그려지지 않게 한다. 윗면은 밝은 잎, 옆면은 중간·어두운 잎이 섞이고,
    /// 아랫면은 어둡다. 메시라 그림자 맵과 광원 그림자에 잎이 드리운다. PROVISIONAL(확정 아님): 모양·색 비율은 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private static readonly Vector3Int[] CrownDirections =
        {
            Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right, new(0, 0, 1), new(0, 0, -1),
        };

        private readonly HashSet<Vector3Int> _crownVoxels = new();

        private bool UseVoxelCrowns => _comparisonOverride != null && _comparisonOverride.VoxelCrowns;

        // AddMeadowCrown 과 같은 덩어리 넷(중심·크기)을 복셀로 채운다. 굵은 가지 둘은 그대로 둔다.
        private void AddVoxelMeadowCrown(MeshBuilder builder, int u, int v, int ground, float crownBase, float spread, float mirror, int dark, int hash, TreeFadeGroup fade)
        {
            const float C = TrunkCenter;
            Vector3[] centers =
            {
                new(C + (0.6f * mirror), crownBase + 4.2f, C - 0.4f),
                new(C - (3.6f * mirror * spread), crownBase + 0.2f, C + 1.4f),
                new(C + (4.0f * mirror * spread), crownBase + 2.6f, C + 0.8f),
                new(C + (0.8f * mirror), crownBase + 1.4f, C + (3.4f * spread)),
            };
            float[] sizes = { 4.3f * spread, 3.6f * spread, 2.5f * spread, 3.0f * spread };
            for (int i = 0; i < centers.Length; i++)
            {
                AddCrownVoxels(centers[i], sizes[i], hash + (i * 2) + 1);
                fade.AddSphere(ToPosition(u + centers[i].x, ground + centers[i].y, v + centers[i].z), sizes[i] * BlockSize * 1.1f);
            }

            EmitCrownVoxels(builder, u, v, ground, dark, hash);
            MeadowBox(builder, u, v, ground, C - (1.4f * mirror), crownBase - 0.6f, C + 0.6f, new Vector3(2.4f, 1.0f, 1.1f), CompBark + 1);
            MeadowBox(builder, u, v, ground, C + (1.5f * mirror), crownBase, C + 0.2f, new Vector3(2.2f, 0.9f, 1.0f), CompBark);
        }

        // 덩어리 하나를 칸 집합에 더한다. at 은 나무 기준 블록 좌표, size 는 반지름(블록). 가장자리는 칸마다 해시로 들쭉날쭉하다.
        private void AddCrownVoxels(Vector3 at, float size, int hash)
        {
            float rx = size * 0.9f;
            float ry = size * 0.68f;
            float rz = size * 0.9f;
            int x0 = Mathf.FloorToInt(at.x - rx - 1f);
            int x1 = Mathf.CeilToInt(at.x + rx + 1f);
            int y0 = Mathf.FloorToInt(at.y - ry - 1f);
            int y1 = Mathf.CeilToInt(at.y + ry + 1f);
            int z0 = Mathf.FloorToInt(at.z - rz - 1f);
            int z1 = Mathf.CeilToInt(at.z + rz + 1f);
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    for (int z = z0; z <= z1; z++)
                    {
                        float dx = (x + 0.5f - at.x) / rx;
                        float dy = (y + 0.5f - at.y) / ry;
                        float dz = (z + 0.5f - at.z) / rz;
                        float jitter = (CrownHash(x, y, z, hash) % 100) * 0.0036f - 0.18f;
                        if ((dx * dx) + (dy * dy) + (dz * dz) < 1f + jitter)
                        {
                            _crownVoxels.Add(new Vector3Int(x, y, z));
                        }
                    }
                }
            }
        }

        // 모은 칸의 드러난 면만 그린다. dark = 짙은 잎 색 번호(중간 = dark - 2, 밝은 = dark - 1).
        private void EmitCrownVoxels(MeshBuilder builder, int u, int v, int ground, int dark, int hash)
        {
            int mid = dark - 2;
            int light = dark - 1;
            foreach (Vector3Int cell in _crownVoxels)
            {
                int roll = CrownHash(cell.x, cell.y, cell.z, hash + 17) % 100;
                bool open = !_crownVoxels.Contains(cell + Vector3Int.up);
                foreach (Vector3Int direction in CrownDirections)
                {
                    if (_crownVoxels.Contains(cell + direction))
                    {
                        continue;
                    }

                    int color;
                    if (direction == Vector3Int.up)
                    {
                        // 햇빛 받는 윗면: 대개 밝은 잎, 군데군데 중간 잎(잎결).
                        color = roll < 72 ? light : mid;
                    }
                    else if (direction == Vector3Int.down)
                    {
                        color = dark;
                    }
                    else
                    {
                        // 옆면: 위쪽 가장자리 칸은 중간, 그 아래는 어둡게 섞는다.
                        color = open ? (roll < 60 ? mid : light) : (roll < 55 ? dark : mid);
                    }

                    float cu = cell.x + 0.5f;
                    float cv = cell.z + 0.5f;
                    builder.AddFace(ToPosition(u + cu, ground + cell.y + 0.5f, v + cv), Vector3.one, direction, color, BasisAt(u + cu, v + cv));
                }
            }

            _crownVoxels.Clear();
        }

        private static int CrownHash(int x, int y, int z, int salt)
        {
            unchecked
            {
                int h = (x * 73856093) ^ (y * 19349663) ^ (z * 83492791) ^ (salt * 2654435);
                h ^= h >> 13;
                h *= 1274126177;
                h ^= h >> 16;
                return h & 0x7fffffff;
            }
        }
    }
}
