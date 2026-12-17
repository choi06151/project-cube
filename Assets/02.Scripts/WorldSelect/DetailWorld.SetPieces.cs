using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 군계 전용 중간 크기 구조물(눈높이 장소 표시)의 복셀 모양과 배치. 어느 자리에 무엇이 서는지는
    /// <see cref="DetailScatter.SetPieceAt"/> 가 정하고, 여기는 평평한 자리를 고르고 박스를 쌓는다.
    /// 막히는 구조물은 충돌 구획에도 상자 하나를 둔다. PROVISIONAL(확정 아님): 모든 크기·색 배정은 시안이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 구조물 자리 격자(열). 격자 칸마다 자리 하나를 해시로 흔들어 정한다.
        private const int SetPieceSpacing = 9 * PropScale;
        private const int SetPieceJitter = 4 * PropScale;
        private const int SetPieceReach = 3 * PropScale;

        // 모든 구조물 치수에 곱한다. 캐릭터 옆에서 장소 표시로 읽히도록 소품보다 훨씬 크게 둔다. PROVISIONAL(확정 아님).
        private const float SetPieceScale = 1.6f;

        // PROVISIONAL(확정 아님): 충돌에 넣는 세트피스 상자의 최소 높이·폭(소품 단위). 이보다 작은 장식은 통과한다.
        // 통나무집 잔해·말뚝처럼 낮고 가는 부품으로 이뤄진 구조물도 막혀야 해서 작게 잡는다(0.3/0.25 는 이 셋을 통째로 비웠다).
        private const float CollisionMinHeight = 0.1f;
        private const float CollisionMinWidth = 0.1f;

        // (u, v) 가 이 구조물 자리라면 종류와 바닥 높이를 돌려준다. 보이는 구획과 충돌 구획이 같은 규칙을 쓴다.
        private bool TryPlanSetPiece(int u, int v, out BiomeSetPiece piece, out int ground)
        {
            piece = BiomeSetPiece.None;
            ground = 0;
            if (_biomes == null || _lookProfile == null || !_lookProfile.Graytail)
            {
                return false;
            }

            int cellU = u / SetPieceSpacing;
            int cellV = v / SetPieceSpacing;
            int seat = Hash(new Int3(cellU, cellV, 71), 73);
            if (u != (cellU * SetPieceSpacing) + (seat % SetPieceJitter) || v != (cellV * SetPieceSpacing) + ((seat >> 8) % SetPieceJitter))
            {
                return false;
            }

            Int3 source = _surface.SourceColumn(u, v);
            BiomeKind slot = SlotBiomeAt(source);
            if (slot == BiomeKind.Grass || slot == BiomeKind.Forest
                || !_lookProfile.ContainsOnFace(_surface.FaceNormal, u, v) || BlendedBiomeAt(u, v) != slot)
            {
                return false;
            }

            BiomeSetPiece planned = _scatter.SetPieceAt(source, slot, _surface.ZoneAt(u, v));
            if (planned == BiomeSetPiece.None || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v) || MouthColorAt(u, v) != null)
            {
                return false;
            }

            // 구조물은 넓다. 둘레 지면이 거의 평평하고 물과 갓 가장자리가 없는 곳에만 놓고, 약간 기운 곳은 낮은 쪽에 묻는다.
            int height = _surface.HeightAt(u, v);
            if (height <= 0 || height > _surface.RockHeight || _surface.IsWaterAt(u, v))
            {
                return false;
            }

            int lowest = height;
            int highest = height;
            for (int corner = 0; corner < 4; corner++)
            {
                int cu = u + ((corner & 1) == 0 ? -SetPieceReach : SetPieceReach);
                int cv = v + ((corner & 2) == 0 ? -SetPieceReach : SetPieceReach);
                if (_surface.IsWaterAt(cu, cv) || _surface.IsInEdgeBand(cu + 0.5f, cv + 0.5f))
                {
                    return false;
                }

                int near = _surface.HeightAt(cu, cv);
                lowest = Mathf.Min(lowest, near);
                highest = Mathf.Max(highest, near);
            }

            if (highest - lowest > Refine)
            {
                return false;
            }

            piece = planned;
            ground = lowest;
            return true;
        }

        private void AddBiomeSetPieces(MeshBuilder builder, int u, int v)
        {
            if (!TryPlanSetPiece(u, v, out BiomeSetPiece piece, out int ground))
            {
                return;
            }

            BuildSetPiece(builder, u, v, ground, piece, BuildPurpose.Screen);

            // 밑동 접촉 그림자. PROVISIONAL(확정 아님): 몸통 폭의 1.25배·진하기 0.55.
            float half = Mathf.Max(BiomeSetPieces.SolidHalfExtent(piece), 0.7f);
            AddContactShadow(u, v, ground, 0f, 0f, half * 2f * 1.25f * PropScale * SetPieceScale, 0.55f);
        }

        // 막히는 구조물 하나를 충돌 상자로 넣는다. 눈에 보이는 몸통과 같은 자리·같은 회전이다.
        private void AddSetPieceCollision(MeshBuilder builder, int u, int v)
        {
            if (!TryPlanSetPiece(u, v, out BiomeSetPiece piece, out int ground) || !BiomeSetPieces.IsSolid(piece))
            {
                return;
            }

            // 눈에 보이는 구조물과 같은 상자들을 그대로 충돌로 쓴다(디렉터 요청 2026-12-15: 큰데도 통과되는 구조물). 예전에는 한가운데 상자 하나였다.
            BuildSetPiece(builder, u, v, ground, piece, BuildPurpose.Collision);
        }

        private void BuildSetPiece(MeshBuilder builder, int u, int v, int ground, BiomeSetPiece piece, BuildPurpose purpose)
        {
            int seed = Hash(new Int3(u, v, 81), 83);
            int turn = seed & 3;

            // du·dv 는 자리에서의 거리(소품 단위), up 은 땅에서 상자 중심까지의 높이. 네 방향 중 하나로 돌려 같은 구조물도 다르게 보이게 한다.
            void B(float du, float up, float dv, float sx, float sy, float sz, PropColor color)
            {
                // 충돌 모드에서는 지나가다 걸리는 작은 장식(불씨·끈·얇은 판)은 뺀다. 단위는 소품 단위.
                if (purpose == BuildPurpose.Collision && (sy < CollisionMinHeight || Mathf.Max(sx, sz) < CollisionMinWidth))
                {
                    return;
                }

                float ru = turn == 0 ? du : turn == 1 ? -dv : turn == 2 ? -du : dv;
                float rv = turn == 0 ? dv : turn == 1 ? du : turn == 2 ? -dv : -du;
                bool swap = (turn & 1) != 0;
                float cu = u + (ru * PropScale * SetPieceScale);
                float cv = v + (rv * PropScale * SetPieceScale);
                builder.AddBox(
                    PositionFor(purpose, cu, ground + (up * PropScale * SetPieceScale), cv),
                    new Vector3(swap ? sz : sx, sy, swap ? sx : sz) * (PropScale * SetPieceScale),
                    PC(color),
                    BasisAt(cu, cv));
            }

            // 0~1 의 결정적인 수.
            float R(int k) => (Hash(new Int3(u, v, 91 + k), 97) & 0xFFFF) / 65535f;

            switch (piece)
            {
                // ───────── 설원 ─────────
                case BiomeSetPiece.SnowCabinRuin:
                    B(0f, 0.03f, 0f, 2.0f, 0.06f, 1.6f, PropColor.SnowStone);
                    for (int layer = 0; layer < 4; layer++)
                    {
                        float y = 0.11f + (layer * 0.22f);
                        PropColor log = (layer & 1) == 0 ? PropColor.ConeBrown : PropColor.LeafBrown;
                        B(0f, y, 0.78f, 2.0f - (layer * 0.18f), 0.2f, 0.16f, log);
                        if (layer < 3)
                        {
                            B(-0.98f, y, 0f, 0.16f, 0.2f, 1.5f - (layer * 0.3f), log);
                        }

                        if (layer < 2)
                        {
                            B(0.98f, y, 0.25f, 0.16f, 0.2f, 0.9f, log);
                            B(-0.5f, y, -0.78f, 0.7f, 0.2f, 0.16f, log);
                            B(0.55f, y, -0.78f, 0.5f, 0.2f, 0.16f, log);
                        }
                    }

                    B(-0.98f, 0.6f, 0.78f, 0.18f, 1.2f, 0.18f, PropColor.ConeBrown);
                    B(0.98f, 0.5f, 0.78f, 0.18f, 1.0f, 0.18f, PropColor.ConeBrown);
                    B(-0.98f, 0.45f, -0.78f, 0.18f, 0.9f, 0.18f, PropColor.ConeBrown);
                    B(-0.55f, 1.12f, 0.15f, 0.16f, 0.12f, 1.3f, PropColor.LeafBrown);
                    B(-0.2f, 1.0f, 0.15f, 0.16f, 0.12f, 1.0f, PropColor.LeafBrown);
                    B(0f, 0.92f, 0.78f, 1.5f, 0.1f, 0.2f, PropColor.SnowLump);
                    B(-0.55f, 1.2f, 0.15f, 0.2f, 0.08f, 1.0f, PropColor.SnowLump);
                    B(0.3f, 0.1f, -0.1f, 0.9f, 0.18f, 0.7f, PropColor.SnowdropWhite);
                    break;
                case BiomeSetPiece.SnowFrozenCamp:
                    for (int k = 0; k < 8; k++)
                    {
                        float angle = k * Mathf.PI / 4f;
                        float s = 0.22f + (R(k) * 0.12f);
                        B(Mathf.Cos(angle) * 0.7f, s * 0.5f, Mathf.Sin(angle) * 0.7f, s * 1.2f, s, s, (k & 1) == 0 ? PropColor.SnowStone : PropColor.FrostStone);
                    }

                    B(0f, 0.05f, 0f, 0.9f, 0.1f, 0.9f, PropColor.AshGray);
                    B(0f, 0.12f, 0f, 0.5f, 0.1f, 0.12f, PropColor.Charred);
                    B(0f, 0.12f, 0f, 0.12f, 0.1f, 0.5f, PropColor.Charred);
                    B(0.05f, 0.2f, 0f, 0.3f, 0.06f, 0.3f, PropColor.SnowLump);
                    B(1.25f, 0.14f, 0.3f, 0.9f, 0.26f, 0.3f, PropColor.ConeBrown);
                    B(1.25f, 0.3f, 0.3f, 0.8f, 0.07f, 0.26f, PropColor.SnowLump);
                    B(-1.2f, 0.14f, -0.3f, 0.3f, 0.26f, 0.9f, PropColor.LeafBrown);
                    B(-1.2f, 0.3f, -0.3f, 0.26f, 0.07f, 0.8f, PropColor.SnowLump);
                    B(0.2f, 0.3f, -1.1f, 0.05f, 0.7f, 0.05f, PropColor.ConeBrown);
                    B(0.5f, 0.3f, -1.1f, 0.05f, 0.7f, 0.05f, PropColor.ConeBrown);
                    B(0.35f, 0.62f, -1.1f, 0.4f, 0.05f, 0.05f, PropColor.ConeBrown);
                    break;
                case BiomeSetPiece.SnowSnowmen:
                    for (int k = 0; k < 2; k++)
                    {
                        float x = k == 0 ? -0.4f : 0.55f;
                        float z = k == 0 ? 0f : 0.3f;
                        float s = k == 0 ? 1f : 0.7f;
                        B(x, 0.22f * s, z, 0.72f * s, 0.44f * s, 0.62f * s, PropColor.SnowLump);
                        B(x, 0.62f * s, z, 0.52f * s, 0.38f * s, 0.46f * s, PropColor.SnowdropWhite);
                        B(x, 0.95f * s, z, 0.38f * s, 0.3f * s, 0.34f * s, PropColor.SnowLump);
                        B(x - (0.2f * s), 0.98f * s, z + (0.04f * s), 0.12f * s, 0.07f * s, 0.07f * s, PropColor.Dandelion);
                        B(x - (0.1f * s), 1.03f * s, z - (0.06f * s), 0.06f, 0.06f, 0.06f, PropColor.Obsidian);
                        B(x - (0.1f * s), 1.03f * s, z + (0.1f * s), 0.06f, 0.06f, 0.06f, PropColor.Obsidian);
                        B(x, 0.8f * s, z, 0.54f * s, 0.07f * s, 0.5f * s, PropColor.RowanRed);
                        B(x, 0.64f * s, z + (0.34f * s), 0.05f, 0.05f, 0.5f * s, PropColor.ConeBrown);
                        B(x, 0.62f * s, z - (0.34f * s), 0.05f, 0.05f, 0.5f * s, PropColor.ConeBrown);
                    }

                    B(0f, 0.04f, 0.1f, 1.8f, 0.08f, 1.2f, PropColor.SnowLump);
                    break;

                // ───────── 빙판 ─────────
                case BiomeSetPiece.IceArch:
                    B(0f, 0.04f, 0f, 2.4f, 0.08f, 1.2f, PropColor.IcePale);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = side * 0.9f;
                        B(x, 0.35f, 0f, 0.5f, 0.7f, 0.5f, PropColor.IceRibA);
                        B(x, 0.95f, 0f, 0.42f, 0.5f, 0.42f, PropColor.IceRibB);
                        B(x * 0.82f, 1.4f, 0f, 0.4f, 0.4f, 0.4f, PropColor.IceShard);
                    }

                    B(-0.45f, 1.7f, 0f, 0.5f, 0.3f, 0.4f, PropColor.IceRibB);
                    B(0.45f, 1.7f, 0f, 0.5f, 0.3f, 0.4f, PropColor.IceRibA);
                    B(0f, 1.9f, 0f, 0.5f, 0.2f, 0.34f, PropColor.FrostWhite);
                    B(-0.5f, 1.4f, 0f, 0.07f, 0.4f, 0.07f, PropColor.IceCrack);
                    B(0.2f, 1.45f, 0f, 0.07f, 0.3f, 0.07f, PropColor.IceCrack);
                    B(-0.9f, 0.06f, 0.55f, 0.4f, 0.12f, 0.3f, PropColor.FrostWhite);
                    break;
                case BiomeSetPiece.IceTrappedTree:
                    B(0f, 0.04f, 0f, 1.8f, 0.08f, 1.8f, PropColor.IceDeep);
                    B(0f, 0.55f, 0f, 0.3f, 1.1f, 0.3f, PropColor.ConeBrown);
                    B(0.3f, 1.05f, 0f, 0.5f, 0.1f, 0.12f, PropColor.ConeBrown);
                    B(-0.3f, 1.25f, 0.05f, 0.5f, 0.1f, 0.12f, PropColor.ConeBrown);
                    B(0.5f, 1.2f, 0f, 0.1f, 0.3f, 0.1f, PropColor.ConeBrown);
                    B(0f, 0.3f, 0.32f, 0.7f, 0.6f, 0.34f, PropColor.IceShard);
                    B(0f, 0.3f, -0.32f, 0.7f, 0.5f, 0.34f, PropColor.IceRibB);
                    B(0.32f, 0.3f, 0f, 0.3f, 0.55f, 0.6f, PropColor.IceRibA);
                    B(-0.32f, 0.3f, 0f, 0.3f, 0.45f, 0.6f, PropColor.IceShard);
                    B(0f, 0.66f, 0.3f, 0.5f, 0.2f, 0.3f, PropColor.FrostWhite);
                    for (int k = 0; k < 5; k++)
                    {
                        float len = 0.2f + (R(k) * 0.3f);
                        B(-0.4f + (k * 0.22f), 1.2f - (len * 0.5f), 0.04f, 0.05f, len, 0.05f, PropColor.IceCrack);
                    }

                    break;
                case BiomeSetPiece.IceGlowFissure:
                    for (int k = 0; k < 9; k++)
                    {
                        float x = -1.2f + (k * 0.3f);
                        float z = Mathf.Sin(k * 0.9f) * 0.25f;
                        B(x, 0.015f, z, 0.34f, 0.03f, 0.14f, PropColor.IceSeam);
                        B(x, 0.03f, z, 0.26f, 0.02f, 0.06f, (k & 1) == 0 ? PropColor.IceCrack : PropColor.FrostWhite);
                        if ((k % 3) == 1)
                        {
                            B(x, 0.1f, z + 0.18f, 0.1f, 0.2f, 0.1f, PropColor.IceShard);
                            B(x + 0.1f, 0.07f, z - 0.2f, 0.08f, 0.14f, 0.08f, PropColor.IceRibB);
                        }
                    }

                    break;

                // ───────── 화산 ─────────
                case BiomeSetPiece.VolcanoColdFlow:
                    for (int k = 0; k < 7; k++)
                    {
                        float x = -1.2f + (k * 0.4f);
                        float z = Mathf.Sin(k * 0.8f) * 0.35f;
                        B(x, 0.05f, z, 0.5f, 0.1f, 0.9f - (k * 0.04f), (k & 1) == 0 ? PropColor.Basalt : PropColor.BasaltLight);
                        B(x + 0.05f, 0.11f, z, 0.34f, 0.04f, 0.5f, PropColor.Obsidian);
                        if ((k % 2) == 0)
                        {
                            B(x, 0.14f, z + 0.1f, 0.14f, 0.03f, 0.08f, PropColor.Ember);
                        }

                        if ((k % 3) == 1)
                        {
                            B(x - 0.1f, 0.13f, z - 0.2f, 0.1f, 0.03f, 0.1f, PropColor.FireMoss);
                        }
                    }

                    break;
                case BiomeSetPiece.VolcanoSmokeSpire:
                    B(0f, 0.06f, 0f, 1.6f, 0.12f, 1.4f, PropColor.AshGray);
                    B(0f, 0.3f, 0f, 1.0f, 0.36f, 0.9f, PropColor.Basalt);
                    B(0f, 0.65f, 0f, 0.74f, 0.36f, 0.66f, PropColor.BasaltLight);
                    B(0f, 1.0f, 0f, 0.52f, 0.36f, 0.46f, PropColor.Basalt);
                    B(0f, 1.34f, 0f, 0.34f, 0.34f, 0.3f, PropColor.ObsidianLight);
                    B(0f, 1.56f, 0f, 0.4f, 0.08f, 0.36f, PropColor.Ember);
                    B(0.18f, 0.8f, 0.32f, 0.12f, 0.5f, 0.06f, PropColor.Sulfur);
                    B(0.5f, 0.12f, -0.3f, 0.4f, 0.24f, 0.36f, PropColor.Pumice);
                    B(-0.55f, 0.1f, 0.35f, 0.34f, 0.2f, 0.3f, PropColor.Obsidian);
                    B(0.05f, 1.85f, 0.04f, 0.2f, 0.2f, 0.2f, PropColor.AshGray);
                    B(-0.08f, 2.15f, -0.03f, 0.26f, 0.22f, 0.24f, PropColor.AshLichen);
                    B(0.06f, 2.5f, 0.02f, 0.3f, 0.26f, 0.28f, PropColor.AshGray);
                    break;
                case BiomeSetPiece.VolcanoBurntRuin:
                    B(0f, 0.04f, 0f, 2.0f, 0.08f, 1.6f, PropColor.Charred);
                    for (int layer = 0; layer < 3; layer++)
                    {
                        float y = 0.16f + (layer * 0.3f);
                        PropColor stone = (layer & 1) == 0 ? PropColor.Basalt : PropColor.BasaltLight;
                        B(0f, y, 0.75f, 2.0f - (layer * 0.5f), 0.28f, 0.22f, stone);
                        if (layer < 2)
                        {
                            B(-0.9f, y, 0f, 0.22f, 0.28f, 1.5f - (layer * 0.5f), stone);
                        }
                    }

                    B(0.9f, 0.55f, -0.7f, 0.3f, 1.1f, 0.3f, PropColor.Basalt);
                    B(0.9f, 1.2f, -0.7f, 0.34f, 0.1f, 0.34f, PropColor.Obsidian);
                    B(0.3f, 0.3f, -0.7f, 0.3f, 0.6f, 0.3f, PropColor.Charred);
                    B(-0.4f, 0.12f, -0.3f, 0.5f, 0.1f, 0.4f, PropColor.Ember);
                    B(0.1f, 0.12f, 0.2f, 0.3f, 0.08f, 0.3f, PropColor.FireMoss);
                    B(-0.2f, 0.06f, -0.5f, 0.3f, 0.12f, 0.24f, PropColor.Obsidian);
                    break;

                // ───────── 호수 ─────────
                case BiomeSetPiece.LakeBrokenPier:
                    for (int k = 0; k < 7; k++)
                    {
                        float x = -1.0f + (k * 0.34f);
                        float lift = k > 4 ? (k - 4) * 0.05f : 0f;
                        B(x, 0.5f + lift, 0f, 0.3f, 0.05f, 0.85f, (k & 1) == 0 ? PropColor.Driftwood : PropColor.Cattail);
                    }

                    for (int k = 0; k < 4; k++)
                    {
                        float x = -0.95f + (k * 0.62f);
                        float tall = (k == 3 ? 0.55f : 0.8f) + (R(k) * 0.1f);
                        B(x, tall * 0.5f, 0.45f, 0.12f, tall, 0.12f, PropColor.Cattail);
                        B(x, tall * 0.5f, -0.45f, 0.12f, tall, 0.12f, PropColor.Cattail);
                    }

                    B(1.3f, 0.35f, 0.5f, 0.1f, 0.7f, 0.1f, PropColor.Driftwood);
                    B(1.05f, 0.22f, 0.15f, 0.6f, 0.06f, 0.2f, PropColor.Driftwood);
                    B(-0.3f, 0.7f, 0.45f, 0.5f, 0.06f, 0.06f, PropColor.ReedTan);
                    B(0.6f, 0.62f, -0.1f, 0.3f, 0.2f, 0.26f, PropColor.Driftwood);
                    break;
                case BiomeSetPiece.LakeOverturnedBoat:
                    B(0f, 0.2f, 0f, 1.8f, 0.4f, 0.8f, PropColor.Driftwood);
                    B(0f, 0.45f, 0f, 1.5f, 0.12f, 0.6f, PropColor.Cattail);
                    B(0f, 0.57f, 0f, 1.2f, 0.1f, 0.3f, PropColor.Driftwood);
                    B(-1.0f, 0.18f, 0f, 0.3f, 0.3f, 0.5f, PropColor.Driftwood);
                    B(1.0f, 0.22f, 0f, 0.3f, 0.36f, 0.5f, PropColor.Driftwood);
                    for (int k = 0; k < 5; k++)
                    {
                        B(-0.7f + (k * 0.35f), 0.2f, 0.42f, 0.06f, 0.38f, 0.06f, PropColor.Cattail);
                    }

                    B(0.3f, 0.05f, 0.8f, 1.1f, 0.06f, 0.06f, PropColor.ReedTan);
                    B(0.55f, 0.05f, 0.95f, 0.9f, 0.06f, 0.06f, PropColor.ReedTan);
                    B(-0.8f, 0.12f, -0.6f, 0.3f, 0.2f, 0.26f, PropColor.Pebble);
                    break;
                case BiomeSetPiece.LakeNetPosts:
                    for (int k = 0; k < 4; k++)
                    {
                        float x = -1.2f + (k * 0.8f);
                        float tall = 0.9f + ((k & 1) * 0.15f);
                        B(x, tall * 0.5f, 0f, 0.1f, tall, 0.1f, PropColor.Cattail);
                    }

                    for (int row = 0; row < 4; row++)
                    {
                        float y = 0.3f + (row * 0.2f);
                        for (int seg = 0; seg < 3; seg++)
                        {
                            if (row == 3 && seg == 1)
                            {
                                continue;
                            }

                            B(-0.8f + (seg * 0.8f), y, 0f, 0.8f, 0.04f, 0.03f, PropColor.SedgeGreen);
                        }
                    }

                    for (int col = 0; col < 7; col++)
                    {
                        B(-1.0f + (col * 0.33f), 0.5f, 0f, 0.03f, 0.55f, 0.03f, PropColor.SedgeGreen);
                    }

                    B(-0.4f, 0.55f, 0.06f, 0.1f, 0.1f, 0.1f, PropColor.IrisYellow);
                    B(0.5f, 0.55f, 0.06f, 0.1f, 0.1f, 0.1f, PropColor.Shell);
                    B(1.0f, 0.12f, 0.5f, 0.4f, 0.24f, 0.34f, PropColor.ReedTan);
                    break;

                // ───────── 사막 ─────────
                case BiomeSetPiece.DesertBrokenColumns:
                    B(0f, 0.05f, 0f, 2.2f, 0.1f, 1.4f, PropColor.SandstoneDark);
                    for (int k = 0; k < 3; k++)
                    {
                        float x = -0.8f + (k * 0.8f);
                        float tall = k == 1 ? 0.9f : k == 0 ? 1.5f : 0.6f;
                        B(x, 0.15f, 0f, 0.55f, 0.1f, 0.55f, PropColor.SandstoneDark);
                        int drums = Mathf.RoundToInt(tall / 0.3f);
                        for (int d = 0; d < drums; d++)
                        {
                            B(x, 0.3f + (d * 0.3f), 0f, 0.42f, 0.28f, 0.42f, (d & 1) == 0 ? PropColor.SandstoneBand : PropColor.SandstoneDark);
                        }

                        if (k == 0)
                        {
                            B(x, 0.3f + (drums * 0.3f), 0f, 0.62f, 0.12f, 0.62f, PropColor.SandstoneBand);
                        }
                    }

                    B(0.3f, 0.2f, 0.65f, 1.1f, 0.3f, 0.34f, PropColor.SandstoneBand);
                    B(0.3f, 0.2f, 0.65f, 0.08f, 0.32f, 0.36f, PropColor.SandstoneDark);
                    B(0.6f, 0.2f, 0.65f, 0.08f, 0.32f, 0.36f, PropColor.SandstoneDark);
                    B(-0.3f, 0.06f, -0.55f, 0.4f, 0.12f, 0.3f, PropColor.SandChip);
                    B(1.0f, 0.05f, -0.4f, 0.3f, 0.1f, 0.24f, PropColor.SandChip);
                    break;
                case BiomeSetPiece.DesertBuriedJars:
                    B(0f, 0.05f, 0f, 1.9f, 0.1f, 1.3f, PropColor.SandChip);
                    for (int k = 0; k < 3; k++)
                    {
                        float x = -0.6f + (k * 0.6f);
                        float z = (k & 1) == 0 ? 0.1f : -0.2f;
                        float s = 0.8f + (R(k) * 0.4f);
                        PropColor clay = k == 1 ? PropColor.SandstoneBand : PropColor.SandstoneDark;
                        B(x, 0.28f * s, z, 0.5f * s, 0.42f * s, 0.5f * s, clay);
                        B(x, 0.56f * s, z, 0.3f * s, 0.16f * s, 0.3f * s, clay);
                        B(x, 0.7f * s, z, 0.38f * s, 0.07f * s, 0.38f * s, PropColor.SandstoneBand);
                        B(x, 0.38f * s, z, 0.52f * s, 0.05f, 0.52f * s, PropColor.Tumbleweed);
                    }

                    B(0.9f, 0.1f, 0.4f, 0.4f, 0.2f, 0.3f, PropColor.SandstoneDark);
                    B(1.05f, 0.18f, 0.45f, 0.18f, 0.1f, 0.2f, PropColor.SandstoneBand);
                    B(-0.9f, 0.1f, -0.4f, 0.3f, 0.18f, 0.3f, PropColor.Bone);
                    break;
                case BiomeSetPiece.DesertDryWell:
                    for (int k = 0; k < 8; k++)
                    {
                        float angle = k * Mathf.PI / 4f;
                        PropColor stone = (k & 1) == 0 ? PropColor.SandstoneBand : PropColor.SandstoneDark;
                        B(Mathf.Cos(angle) * 0.62f, 0.25f, Mathf.Sin(angle) * 0.62f, 0.44f, 0.5f, 0.44f, stone);
                    }

                    B(0f, 0.12f, 0f, 0.7f, 0.06f, 0.7f, PropColor.Charred);
                    B(-0.62f, 0.8f, 0f, 0.1f, 1.1f, 0.1f, PropColor.ConeBrown);
                    B(0.62f, 0.8f, 0f, 0.1f, 1.1f, 0.1f, PropColor.ConeBrown);
                    B(0f, 1.38f, 0f, 1.4f, 0.1f, 0.12f, PropColor.ConeBrown);
                    B(0f, 1.05f, 0f, 0.04f, 0.6f, 0.04f, PropColor.DryGrass);
                    B(0f, 0.7f, 0f, 0.22f, 0.2f, 0.22f, PropColor.Cattail);
                    B(0.95f, 0.08f, 0.5f, 0.36f, 0.16f, 0.3f, PropColor.SandChip);
                    B(-0.9f, 0.1f, -0.5f, 0.3f, 0.2f, 0.26f, PropColor.Bone);
                    break;

                // ───────── 수정 ─────────
                case BiomeSetPiece.CrystalOutcrop:
                    B(0f, 0.15f, 0f, 1.8f, 0.3f, 1.4f, PropColor.HostStone);
                    B(0.1f, 0.35f, 0.05f, 1.2f, 0.2f, 0.9f, PropColor.HostStoneLight);
                    B(0f, 0.9f, 0f, 0.5f, 0.9f, 0.44f, PropColor.SpireViolet);
                    B(0f, 1.6f, 0f, 0.34f, 0.5f, 0.3f, PropColor.SpireLilac);
                    B(0f, 2.0f, 0f, 0.18f, 0.34f, 0.16f, PropColor.QuartzWhite);
                    B(-0.6f, 0.7f, 0.2f, 0.34f, 0.7f, 0.3f, PropColor.SpireMint);
                    B(-0.6f, 1.2f, 0.2f, 0.2f, 0.34f, 0.18f, PropColor.QuartzWhite);
                    B(0.6f, 0.6f, -0.1f, 0.3f, 0.6f, 0.28f, PropColor.SpireLilac);
                    B(0.6f, 1.0f, -0.1f, 0.16f, 0.3f, 0.14f, PropColor.QuartzWhite);
                    B(0.3f, 0.5f, 0.5f, 0.2f, 0.4f, 0.18f, PropColor.Amethyst);
                    B(-0.3f, 0.4f, -0.5f, 0.2f, 0.3f, 0.18f, PropColor.MintCrystal);
                    B(0.9f, 0.08f, 0.4f, 0.2f, 0.14f, 0.18f, PropColor.ShardClear);
                    break;
                case BiomeSetPiece.CrystalMineCart:
                    for (int k = 0; k < 4; k++)
                    {
                        B(-1.0f + (k * 0.66f), 0.04f, 0f, 0.1f, 0.06f, 0.9f, PropColor.RottenBark);
                    }

                    B(0f, 0.09f, 0.3f, 2.2f, 0.06f, 0.08f, PropColor.HostStoneLight);
                    B(0f, 0.09f, -0.3f, 2.2f, 0.06f, 0.08f, PropColor.HostStoneLight);
                    B(0f, 0.45f, 0f, 0.9f, 0.4f, 0.64f, PropColor.ConeBrown);
                    B(0f, 0.68f, 0f, 1.0f, 0.06f, 0.74f, PropColor.HostStone);
                    B(-0.3f, 0.2f, 0.34f, 0.2f, 0.2f, 0.08f, PropColor.Basalt);
                    B(0.3f, 0.2f, 0.34f, 0.2f, 0.2f, 0.08f, PropColor.Basalt);
                    B(-0.3f, 0.2f, -0.34f, 0.2f, 0.2f, 0.08f, PropColor.Basalt);
                    B(0.3f, 0.2f, -0.34f, 0.2f, 0.2f, 0.08f, PropColor.Basalt);
                    B(-0.15f, 0.82f, 0.05f, 0.3f, 0.24f, 0.3f, PropColor.SpireViolet);
                    B(0.2f, 0.8f, -0.1f, 0.26f, 0.2f, 0.26f, PropColor.MintCrystal);
                    B(0.05f, 0.95f, 0f, 0.14f, 0.12f, 0.14f, PropColor.QuartzWhite);
                    B(1.0f, 0.06f, 0.5f, 0.3f, 0.12f, 0.24f, PropColor.ShardClear);
                    break;
                case BiomeSetPiece.CrystalOreWall:
                    B(0f, 0.3f, 0f, 2.0f, 0.6f, 0.5f, PropColor.HostStone);
                    B(-0.3f, 0.8f, 0f, 1.4f, 0.4f, 0.46f, PropColor.HostStoneLight);
                    B(0.5f, 1.05f, 0f, 0.8f, 0.5f, 0.42f, PropColor.HostStone);
                    B(-0.7f, 1.1f, 0f, 0.5f, 0.3f, 0.4f, PropColor.HostStone);
                    B(0.2f, 0.4f, 0.27f, 0.5f, 0.4f, 0.08f, PropColor.Amethyst);
                    B(-0.6f, 0.6f, 0.27f, 0.3f, 0.5f, 0.08f, PropColor.MintCrystal);
                    B(0.8f, 0.7f, 0.27f, 0.3f, 0.3f, 0.08f, PropColor.SpireLilac);
                    B(0.2f, 0.95f, 0.3f, 0.14f, 0.3f, 0.12f, PropColor.QuartzWhite);
                    B(-0.2f, 0.3f, 0.6f, 0.05f, 0.9f, 0.05f, PropColor.ConeBrown);
                    B(-0.2f, 0.72f, 0.6f, 0.3f, 0.07f, 0.07f, PropColor.Pebble);
                    B(0.7f, 0.08f, 0.5f, 0.4f, 0.16f, 0.3f, PropColor.MicaGravel);
                    B(-1.0f, 0.08f, 0.4f, 0.3f, 0.16f, 0.26f, PropColor.ShardClear);
                    break;

                // ───────── 버섯 숲 ─────────
                case BiomeSetPiece.MushroomHollowStump:
                    B(0f, 0.04f, 0f, 1.9f, 0.08f, 1.9f, PropColor.MyceliumTeal);
                    for (int side = 0; side < 4; side++)
                    {
                        float tall = 0.7f + (R(side) * 0.5f);
                        float x = side == 0 ? 0.55f : side == 1 ? -0.55f : 0f;
                        float z = side == 2 ? 0.55f : side == 3 ? -0.55f : 0f;
                        bool alongX = side >= 2;
                        B(x, tall * 0.5f, z, alongX ? 1.5f : 0.4f, tall, alongX ? 0.4f : 1.5f, PropColor.RottenBark);
                    }

                    B(0f, 0.1f, 0f, 0.7f, 0.08f, 0.7f, PropColor.SporeMoss);
                    B(0.1f, 0.28f, 0f, 0.14f, 0.24f, 0.14f, PropColor.LaceWhite);
                    B(0.1f, 0.44f, 0f, 0.34f, 0.1f, 0.34f, PropColor.GlowTeal);
                    B(-0.15f, 0.2f, 0.12f, 0.1f, 0.14f, 0.1f, PropColor.LaceWhite);
                    B(-0.15f, 0.3f, 0.12f, 0.24f, 0.08f, 0.24f, PropColor.GlowTeal);
                    B(0.85f, 0.45f, 0.4f, 0.5f, 0.1f, 0.4f, PropColor.CapApricot);
                    B(0.85f, 0.65f, 0.4f, 0.4f, 0.08f, 0.34f, PropColor.CapApricot);
                    B(-0.8f, 0.9f, -0.5f, 0.1f, 0.14f, 0.5f, PropColor.CapRose);
                    break;
                case BiomeSetPiece.MushroomMyceliumPillars:
                    B(0f, 0.04f, 0f, 2.2f, 0.08f, 1.6f, PropColor.MyceliumTeal);
                    for (int k = 0; k < 4; k++)
                    {
                        float x = -0.8f + (k * 0.55f);
                        float z = ((k & 1) == 0 ? 0.25f : -0.25f);
                        float tall = 0.6f + (R(k) * 0.8f);
                        B(x, tall * 0.5f, z, 0.3f, tall, 0.28f, PropColor.StemCream);
                        B(x, tall * 0.35f, z, 0.32f, 0.07f, 0.3f, PropColor.MyceliumTeal);
                        B(x, tall * 0.7f, z, 0.32f, 0.07f, 0.3f, PropColor.MyceliumTeal);
                        if (k == 1 || k == 3)
                        {
                            B(x, tall + 0.08f, z, 0.62f, 0.14f, 0.58f, k == 1 ? PropColor.CapPlum : PropColor.CapRose);
                        }
                        else
                        {
                            B(x, tall + 0.05f, z, 0.2f, 0.1f, 0.2f, PropColor.LaceWhite);
                        }
                    }

                    B(0f, 0.1f, 0.7f, 1.8f, 0.06f, 0.1f, PropColor.MyceliumTeal);
                    B(0.3f, 0.1f, -0.7f, 1.2f, 0.06f, 0.1f, PropColor.MyceliumTeal);
                    B(0.9f, 0.5f, 0.55f, 0.06f, 0.06f, 0.06f, PropColor.SporeWhite);
                    B(-0.6f, 0.9f, -0.5f, 0.06f, 0.06f, 0.06f, PropColor.SporeWhite);
                    break;
                case BiomeSetPiece.MushroomSporePool:
                    B(0f, 0.015f, 0f, 1.7f, 0.03f, 1.3f, PropColor.MyceliumTeal);
                    B(0f, 0.04f, 0f, 1.3f, 0.03f, 0.9f, PropColor.SporeMoss);
                    for (int k = 0; k < 10; k++)
                    {
                        float angle = k * Mathf.PI / 5f;
                        B(Mathf.Cos(angle) * 0.85f, 0.07f, Mathf.Sin(angle) * 0.65f, 0.24f, 0.12f, 0.2f, (k & 1) == 0 ? PropColor.SporeMoss : PropColor.LaceWhite);
                    }

                    for (int k = 0; k < 6; k++)
                    {
                        B(-0.5f + (R(k) * 1.0f), 0.08f + (R(k + 10) * 0.2f), -0.35f + (R(k + 20) * 0.7f), 0.1f, 0.1f, 0.1f, (k & 1) == 0 ? PropColor.GlowTeal : PropColor.SporeWhite);
                    }

                    break;
            }
        }
    }
}
