using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 숲 나무의 수형(2026-12-20 숲 퀄리티 업, <see cref="ForestLookSwitch"/>): 층층 침엽수·넓은 층층 활엽수·키 큰 가는 나무·드물게 큰 고목.
    /// 충돌 줄기(4x4 칸)는 그대로이고 그 위의 줄기 높이·수관만 달라진다. 수관은 납작한 복셀 원반을 층으로 쌓아 윤곽을 만든다.
    /// PROVISIONAL(확정 아님): 층 수·반지름·높이는 모두 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private enum ForestShape
        {
            Spruce,
            Oak,
            Slender,
            Elder,
        }

        private bool UseForestLook(int u, int v)
        {
            return ForestLookSwitch.Enabled && UseVoxelCrowns && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Forest;
        }

        // 줄기 발치 둘레(뿌리가 닿는 6x6 칸)에 줄기 칸보다 낮은 땅이 있으면 그 깊이까지 줄기를 내려 뻗는다. 비탈에서 줄기 밑이 허공에 뜨는 것을 막는다(디렉터 2026-12-20).
        private void AddTrunkFoot(MeshBuilder builder, int u, int v, int ground)
        {
            int lowest = ground;
            for (int du = -1; du <= PropScale; du++)
            {
                for (int dv = -1; dv <= PropScale; dv++)
                {
                    int uu = u + du;
                    int vv = v + dv;
                    if (uu >= 0 && vv >= 0 && uu < _surface.Width && vv < _surface.Width)
                    {
                        lowest = Mathf.Min(lowest, _surface.HeightAt(uu, vv));
                    }
                }
            }

            float depth = ground - lowest;
            if (depth > 0.5f)
            {
                const float C = TrunkCenter;
                MeadowBox(builder, u, v, ground, C, -depth * 0.5f, C, new Vector3(3.6f, depth, 2.6f), CompBark);
                MeadowBox(builder, u, v, ground, C, -depth * 0.5f, C, new Vector3(2.6f, depth, 3.6f), CompBark + 1);
            }
        }

        private static ForestShape ForestShapeOf(TreeKind kind, int hash)
        {
            int roll = (hash >> 11) & 0x7fff;
            roll %= 10;
            if (kind == TreeKind.Tall)
            {
                return roll < 6 ? ForestShape.Spruce : ForestShape.Slender;
            }

            return roll == 0 ? ForestShape.Elder : roll < 5 ? ForestShape.Oak : ForestShape.Spruce;
        }

        // 수형마다 충돌 줄기 위로 이어지는 줄기 끝 높이(블록). 수관 밑은 이보다 3칸 위다(기존 규칙).
        private static float ForestTrunkTop(ForestShape shape, int extra)
        {
            switch (shape)
            {
                case ForestShape.Slender: return 10f + extra;
                case ForestShape.Elder: return 8f + extra;
                case ForestShape.Oak: return 7f + extra;
                default: return 6f + extra;
            }
        }

        // 수형 하나의 수관을 복셀 집합에 모아 그린다. crownBase 는 수관 밑 높이(블록), mirror 는 좌우 반전.
        private void AddForestCrown(MeshBuilder builder, int u, int v, int ground, ForestShape shape, float crownBase, float spread, float mirror, int dark, int hash, TreeFadeGroup fade)
        {
            const float C = TrunkCenter;
            switch (shape)
            {
                case ForestShape.Spruce:
                {
                    // 아래가 넓고 위로 좁아지는 층층 원반. 층마다 살짝 어긋나 윤곽이 들쭉날쭉하다.
                    float[] radius = { 5.6f, 4.7f, 3.8f, 2.8f, 1.8f };
                    for (int i = 0; i < radius.Length; i++)
                    {
                        float shift = ((((hash >> (i * 3)) & 3) - 1.5f) * 0.4f) * mirror;
                        AddCrownDisc(u, v, ground, new Vector3(C + shift, crownBase - 1.6f + (i * 2.2f), C - (shift * 0.6f)), radius[i] * spread, 1.05f, hash + i, fade);
                    }

                    AddCrownDisc(u, v, ground, new Vector3(C, crownBase + 9.6f, C), 0.9f, 1.2f, hash + 9, fade);
                    break;
                }

                case ForestShape.Slender:
                {
                    // 높은 줄기 끝의 작은 수관 셋.
                    AddCrownDisc(u, v, ground, new Vector3(C, crownBase, C), 3.4f * spread, 1.3f, hash + 1, fade);
                    AddCrownDisc(u, v, ground, new Vector3(C + (0.5f * mirror), crownBase + 2.2f, C), 2.7f * spread, 1.2f, hash + 2, fade);
                    AddCrownDisc(u, v, ground, new Vector3(C, crownBase + 4.2f, C + 0.4f), 1.7f * spread, 1.2f, hash + 3, fade);
                    break;
                }

                default:
                {
                    // 넓은 층층 활엽수: 큰 아래 원반, 옆으로 튀어나온 원반 둘, 윗원반, 꼭대기 덩이.
                    float s = shape == ForestShape.Elder ? 1.3f : 1f;
                    AddCrownDisc(u, v, ground, new Vector3(C, crownBase + 0.4f, C), 6.2f * spread * s, 1.5f, hash + 1, fade);
                    AddCrownDisc(u, v, ground, new Vector3(C - (4.2f * mirror * spread * s), crownBase + 2.0f, C + 1.2f), 3.9f * spread * s, 1.4f, hash + 2, fade);
                    AddCrownDisc(u, v, ground, new Vector3(C + (4.6f * mirror * spread * s), crownBase + 1.6f, C - 0.8f), 3.5f * spread * s, 1.3f, hash + 3, fade);
                    AddCrownDisc(u, v, ground, new Vector3(C + (0.4f * mirror), crownBase + 2.6f * s, C), 4.4f * spread * s, 1.4f, hash + 4, fade);
                    AddCrownDisc(u, v, ground, new Vector3(C - (0.6f * mirror), crownBase + 4.6f * s, C + 0.3f), 2.5f * spread * s, 1.3f, hash + 5, fade);
                    break;
                }
            }

            EmitCrownVoxels(builder, u, v, ground, dark, hash);

            // 활엽수는 줄기에서 수관으로 뻗는 굵은 가지를 보인다.
            if (shape == ForestShape.Oak || shape == ForestShape.Elder)
            {
                MeadowBox(builder, u, v, ground, C - (1.5f * mirror), crownBase - 0.5f, C + 0.5f, new Vector3(2.6f, 1.0f, 1.1f), CompBark + 1);
                MeadowBox(builder, u, v, ground, C + (1.6f * mirror), crownBase - 0.2f, C + 0.2f, new Vector3(2.4f, 0.9f, 1.0f), CompBark);
            }
        }

        // 납작한 복셀 원반 하나를 칸 집합에 더하고 주인공 가림 판정 구를 단다. 반지름·반높이는 블록 단위.
        private void AddCrownDisc(int u, int v, int ground, Vector3 at, float radius, float halfHeight, int hash, TreeFadeGroup fade)
        {
            int x0 = Mathf.FloorToInt(at.x - radius - 1f);
            int x1 = Mathf.CeilToInt(at.x + radius + 1f);
            int y0 = Mathf.FloorToInt(at.y - halfHeight - 1f);
            int y1 = Mathf.CeilToInt(at.y + halfHeight + 1f);
            int z0 = Mathf.FloorToInt(at.z - radius - 1f);
            int z1 = Mathf.CeilToInt(at.z + radius + 1f);
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    for (int z = z0; z <= z1; z++)
                    {
                        float dx = (x + 0.5f - at.x) / radius;
                        float dy = (y + 0.5f - at.y) / halfHeight;
                        float dz = (z + 0.5f - at.z) / radius;
                        float jitter = (CrownHash(x, y, z, hash) % 100) * 0.004f - 0.2f;
                        if ((dx * dx) + (dy * dy) + (dz * dz) < 1f + jitter)
                        {
                            _crownVoxels.Add(new Vector3Int(x, y, z));
                        }
                    }
                }
            }

            fade?.AddSphere(ToPosition(u + at.x, ground + at.y, v + at.z), Mathf.Max(radius, halfHeight * 2f) * BlockSize * 1.05f);
        }
    }
}
