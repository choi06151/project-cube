using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 군계 전용 풀·소품 무리의 복셀 모양(초원·숲 제외). 어느 자리에 어떤 무리가 서는지는 <see cref="DetailScatter.ClumpAt"/> 가 정하고,
    /// 여기는 한 자리에 같은 계열 소품 여러 개를 크기·높이·방향을 달리해 박스로 쌓는다. 충돌은 없다.
    /// PROVISIONAL(확정 아님): 모든 크기·개수·색 배정은 시안이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 무리 자리 격자(열). 격자 칸마다 자리 하나를 해시로 흔들어 정한다.
        private const int ClumpSpacing = 3 * PropScale;
        private const int ClumpJitter = 2 * PropScale;

        // 무리 한 곳을 만든다. 칸 하나에 한 번만 불리도록 격자 자리 열에서만 일한다.
        private void AddBiomeClumps(MeshBuilder builder, int u, int v)
        {
            if (_collisionMode || _biomes == null || _lookProfile == null || !_lookProfile.Graytail)
            {
                return;
            }

            int cellU = u / ClumpSpacing;
            int cellV = v / ClumpSpacing;
            int seat = Hash(new Int3(cellU, cellV, 41), 43);
            if (u != (cellU * ClumpSpacing) + (seat % ClumpJitter) || v != (cellV * ClumpSpacing) + ((seat >> 8) % ClumpJitter))
            {
                return;
            }

            Int3 source = _surface.SourceColumn(u, v);
            BiomeKind slot = SlotBiomeAt(source);
            if (slot == BiomeKind.Grass || slot == BiomeKind.Forest
                || !_lookProfile.ContainsOnFace(_surface.FaceNormal, u, v) || BlendedBiomeAt(u, v) != slot)
            {
                return;
            }

            BiomeClump clump = _scatter.ClumpAt(source, slot, _surface.ZoneAt(u, v));
            if (clump == BiomeClump.None || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v) || MouthColorAt(u, v) != null)
            {
                return;
            }

            // 무리는 칸보다 훨씬 넓다. 주변 지면이 거의 평평하고 물이 없는 곳에만 놓고, 약간 기운 곳은 낮은 쪽에 묻는다.
            int height = _surface.HeightAt(u, v);
            if (height <= 0 || height > _surface.RockHeight)
            {
                return;
            }

            int lowest = height;
            int highest = height;
            int reach = PropScale;
            for (int corner = 0; corner < 4; corner++)
            {
                int cu = u + ((corner & 1) == 0 ? -reach : reach);
                int cv = v + ((corner & 2) == 0 ? -reach : reach);
                if (_surface.IsWaterAt(cu, cv))
                {
                    return;
                }

                int near = _surface.HeightAt(cu, cv);
                lowest = Mathf.Min(lowest, near);
                highest = Mathf.Max(highest, near);
            }

            if (_surface.IsWaterAt(u, v) || highest - lowest > Refine)
            {
                return;
            }

            BuildClump(builder, u, v, lowest, clump);

            // 무리 한가운데 옅은 접촉 그림자. PROVISIONAL(확정 아님): 지름 1.6 소품 칸·진하기 0.32.
            AddContactShadow(u, v, lowest, 0f, 0f, 1.6f * PropScale, 0.32f);
        }

        private void BuildClump(MeshBuilder builder, int u, int v, int ground, BiomeClump clump)
        {
            int seed = Hash(new Int3(u, v, 51), 53);

            // 0~1 의 결정적인 수. 같은 자리·같은 번호는 늘 같은 값이다.
            float R(int k) => (Hash(new Int3(u, v, 61 + k), 67) & 0xFFFF) / 65535f;

            // du·dv 는 자리에서의 거리(소품 단위), up 은 땅에서 상자 중심까지의 높이.
            void B(float du, float up, float dv, float sx, float sy, float sz, PropColor color)
            {
                float cu = u + (du * PropScale);
                float cv = v + (dv * PropScale);
                builder.AddBox(ToPosition(cu, ground + (up * PropScale), cv), new Vector3(sx, sy, sz) * PropScale, PC(color), BasisAt(cu, cv));
            }

            // 자리 둘레 반지름 안의 k 번째 점. 안쪽일수록 촘촘하다.
            Vector2 At(int k, float radius)
            {
                float angle = R(k * 3) * Mathf.PI * 2f;
                float dist = Mathf.Sqrt(R((k * 3) + 1)) * radius;
                return new Vector2(Mathf.Cos(angle) * dist, Mathf.Sin(angle) * dist);
            }

            int count = 5 + (seed % 4);
            switch (clump)
            {
                // ───────── 설원 ─────────
                case BiomeClump.SnowReedBed:
                    B(0f, 0.04f, 0f, 1.5f, 0.08f, 1.3f, PropColor.SnowLump);
                    for (int k = 0; k < count + 3; k++)
                    {
                        Vector2 p = At(k, 0.8f);
                        float tall = 0.45f + (R((k * 3) + 2) * 0.55f);
                        PropColor straw = (k % 3) == 0 ? PropColor.ReedTan : PropColor.SnowStraw;
                        B(p.x, tall * 0.5f, p.y, 0.07f, tall, 0.07f, straw);
                        B(p.x + 0.05f, tall + 0.04f, p.y, 0.09f, 0.10f, 0.07f, straw);
                    }

                    break;
                case BiomeClump.SnowDriftMounds:
                    for (int k = 0; k < 3; k++)
                    {
                        Vector2 p = At(k, 0.7f);
                        float w = 0.55f + (R((k * 3) + 2) * 0.5f);
                        B(p.x, 0.07f, p.y, w, 0.14f, w * 0.7f, PropColor.SnowLump);
                        B(p.x - 0.05f, 0.18f, p.y, w * 0.6f, 0.10f, w * 0.45f, PropColor.SnowdropWhite);
                    }

                    B(0.15f, 0.12f, -0.1f, 0.30f, 0.24f, 0.26f, PropColor.SnowStone);
                    B(0.15f, 0.26f, -0.1f, 0.24f, 0.06f, 0.2f, PropColor.SnowLump);
                    B(-0.55f, 0.08f, 0.5f, 0.2f, 0.16f, 0.18f, PropColor.FrostStone);
                    break;
                case BiomeClump.SnowBerryThicket:
                    for (int k = 0; k < 3 + (seed % 2); k++)
                    {
                        Vector2 p = At(k, 0.65f);
                        float s = 0.8f + (R((k * 3) + 2) * 0.5f);
                        B(p.x, 0.2f * s, p.y, 0.46f * s, 0.4f * s, 0.42f * s, PropColor.FernDark);
                        B(p.x, 0.44f * s, p.y, 0.40f * s, 0.10f, 0.36f * s, PropColor.SnowLump);
                        B(p.x + (0.14f * s), 0.34f * s, p.y + 0.1f, 0.08f, 0.08f, 0.08f, PropColor.RowanRed);
                        B(p.x - (0.12f * s), 0.28f * s, p.y - 0.1f, 0.08f, 0.08f, 0.08f, PropColor.RowanRed);
                    }

                    break;

                // ───────── 빙판 ─────────
                case BiomeClump.IceFrostBloom:
                    for (int k = 0; k < count + 2; k++)
                    {
                        Vector2 p = At(k, 0.75f);
                        float stem = 0.16f + (R((k * 3) + 2) * 0.16f);
                        B(p.x, stem * 0.5f, p.y, 0.05f, stem, 0.05f, PropColor.IceShard);
                        B(p.x, stem + 0.05f, p.y, 0.16f, 0.07f, 0.16f, PropColor.FrostWhite);
                        B(p.x, stem + 0.10f, p.y, 0.07f, 0.05f, 0.07f, PropColor.IceCrack);
                    }

                    break;
                case BiomeClump.IceShardCluster:
                    for (int k = 0; k < count; k++)
                    {
                        Vector2 p = At(k, 0.6f);
                        float tall = (k == 0 ? 0.85f : 0.3f) + (R((k * 3) + 2) * 0.35f);
                        PropColor color = (k & 1) == 0 ? PropColor.IceShard : PropColor.IceRibB;
                        B(p.x, tall * 0.5f, p.y, 0.16f, tall, 0.14f, color);
                        B(p.x + 0.02f, tall + 0.08f, p.y, 0.09f, 0.16f, 0.08f, PropColor.IceRibA);
                    }

                    B(0f, 0.04f, 0f, 1.0f, 0.08f, 0.8f, PropColor.FrostWhite);
                    break;
                case BiomeClump.IceSlabs:
                    for (int k = 0; k < 3; k++)
                    {
                        Vector2 p = At(k, 0.55f);
                        float w = 0.55f + (R((k * 3) + 2) * 0.35f);
                        B(p.x, 0.05f + (k * 0.04f), p.y, w, 0.10f, w * 0.78f, k == 1 ? PropColor.IcePale : PropColor.IceDeep);
                        B(p.x, 0.11f + (k * 0.04f), p.y, w * 0.8f, 0.03f, w * 0.12f, PropColor.IceCrack);
                    }

                    B(0.5f, 0.09f, 0.4f, 0.18f, 0.18f, 0.16f, PropColor.IceShard);
                    break;

                // ───────── 화산 ─────────
                case BiomeClump.VolcanoEmberMoss:
                    for (int k = 0; k < count; k++)
                    {
                        Vector2 p = At(k, 0.8f);
                        float w = 0.4f + (R((k * 3) + 2) * 0.3f);
                        B(p.x, 0.03f, p.y, w, 0.06f, w * 0.8f, PropColor.Charred);
                        B(p.x, 0.09f, p.y, w * 0.55f, 0.07f, w * 0.45f, (k % 3) == 0 ? PropColor.FireMoss : PropColor.Ember);
                        B(p.x + 0.04f, 0.15f, p.y, 0.09f, 0.07f, 0.09f, PropColor.FireMoss);
                    }

                    break;
                case BiomeClump.VolcanoObsidianScatter:
                    for (int k = 0; k < count + 1; k++)
                    {
                        Vector2 p = At(k, 0.75f);
                        float tall = 0.16f + (R((k * 3) + 2) * 0.46f);
                        B(p.x, tall * 0.5f, p.y, 0.14f + (R(k + 20) * 0.1f), tall, 0.14f, (k & 1) == 0 ? PropColor.Obsidian : PropColor.ObsidianLight);
                    }

                    B(0.3f, 0.05f, 0.4f, 0.34f, 0.10f, 0.28f, PropColor.Basalt);
                    B(-0.4f, 0.04f, -0.35f, 0.26f, 0.08f, 0.2f, PropColor.AshGray);
                    B(-0.15f, 0.04f, 0.5f, 0.22f, 0.08f, 0.2f, PropColor.Pumice);
                    break;
                case BiomeClump.VolcanoSulfurVent:
                    B(0f, 0.06f, 0f, 1.1f, 0.12f, 0.95f, PropColor.AshGray);
                    B(0f, 0.20f, 0f, 0.62f, 0.16f, 0.54f, PropColor.Basalt);
                    B(0f, 0.34f, 0f, 0.36f, 0.14f, 0.32f, PropColor.Sulfur);
                    B(0f, 0.46f, 0f, 0.18f, 0.10f, 0.16f, PropColor.Ember);
                    B(0.42f, 0.10f, 0.12f, 0.22f, 0.20f, 0.2f, PropColor.Sulfur);
                    B(-0.36f, 0.09f, -0.2f, 0.18f, 0.18f, 0.16f, PropColor.Sulfur);
                    B(0.1f, 0.06f, -0.46f, 0.26f, 0.12f, 0.2f, PropColor.Pumice);
                    break;

                // ───────── 호수 ─────────
                case BiomeClump.LakeReedBed:
                    for (int k = 0; k < count + 5; k++)
                    {
                        Vector2 p = At(k, 0.85f);
                        float tall = 0.5f + (R((k * 3) + 2) * 0.55f);
                        bool sedge = (k % 4) == 3;
                        B(p.x, tall * 0.5f, p.y, 0.07f, tall, 0.07f, sedge ? PropColor.SedgeGreen : PropColor.ReedTan);
                        if ((k % 3) == 0)
                        {
                            B(p.x, tall + 0.07f, p.y, 0.10f, 0.18f, 0.10f, PropColor.Cattail);
                        }
                    }

                    B(0.3f, 0.07f, 0.35f, 0.12f, 0.14f, 0.12f, PropColor.IrisYellow);
                    break;
                case BiomeClump.LakePebbleBank:
                    B(0f, 0.04f, 0f, 1.3f, 0.08f, 1.0f, PropColor.Pebble);
                    for (int k = 0; k < count + 2; k++)
                    {
                        Vector2 p = At(k, 0.7f);
                        float s = 0.12f + (R((k * 3) + 2) * 0.16f);
                        PropColor color = (k % 4) == 0 ? PropColor.Shell : (k % 4) == 1 ? PropColor.RockMoss : PropColor.Pebble;
                        B(p.x, 0.08f + (s * 0.5f), p.y, s * 1.3f, s, s, color);
                    }

                    break;
                case BiomeClump.LakeMossShrooms:
                    B(0f, 0.05f, 0f, 1.0f, 0.10f, 0.9f, PropColor.RockMoss);
                    for (int k = 0; k < 4 + (seed % 3); k++)
                    {
                        Vector2 p = At(k, 0.55f);
                        float s = 0.8f + (R((k * 3) + 2) * 0.6f);
                        B(p.x, 0.10f + (0.07f * s), p.y, 0.10f * s, 0.14f * s, 0.10f * s, PropColor.Shell);
                        B(p.x, 0.22f + (0.07f * s), p.y, 0.30f * s, 0.09f * s, 0.30f * s, PropColor.BlueShroom);
                    }

                    break;

                // ───────── 사막 ─────────
                case BiomeClump.DesertDryGrass:
                    for (int k = 0; k < 3 + (seed % 3); k++)
                    {
                        Vector2 p = At(k, 0.7f);
                        float tall = 0.34f + (R((k * 3) + 2) * 0.3f);
                        B(p.x, tall * 0.5f, p.y, 0.07f, tall, 0.07f, PropColor.DryGrass);
                        B(p.x + 0.12f, tall * 0.38f, p.y + 0.04f, 0.07f, tall * 0.76f, 0.07f, PropColor.DryGrass);
                        B(p.x - 0.1f, tall * 0.34f, p.y - 0.08f, 0.07f, tall * 0.68f, 0.07f, PropColor.SnowStraw);
                        B(p.x + 0.02f, tall * 0.3f, p.y - 0.13f, 0.07f, tall * 0.6f, 0.07f, PropColor.DryGrass);
                    }

                    B(0.4f, 0.03f, -0.3f, 0.2f, 0.06f, 0.16f, PropColor.SandChip);
                    break;
                case BiomeClump.DesertAgaveGrove:
                    for (int k = 0; k < 2 + (seed % 2); k++)
                    {
                        Vector2 p = At(k, 0.55f);
                        float s = 0.9f + (R((k * 3) + 2) * 0.5f);
                        PropColor blade = (k & 1) == 0 ? PropColor.AgaveBlue : PropColor.BarrelGreen;
                        B(p.x, 0.25f * s, p.y, 0.10f, 0.5f * s, 0.10f, blade);
                        B(p.x - (0.15f * s), 0.16f * s, p.y, 0.10f, 0.32f * s, 0.10f, blade);
                        B(p.x + (0.15f * s), 0.18f * s, p.y, 0.10f, 0.36f * s, 0.10f, blade);
                        B(p.x, 0.15f * s, p.y - (0.15f * s), 0.10f, 0.30f * s, 0.10f, blade);
                        B(p.x, 0.17f * s, p.y + (0.15f * s), 0.10f, 0.34f * s, 0.10f, blade);
                    }

                    // 용설란 꽃대: 가운데에서 길게 올라와 끝에 꽃이 핀다.
                    B(0.05f, 0.5f, 0.05f, 0.06f, 1.0f, 0.06f, PropColor.DryGrass);
                    B(0.05f, 1.04f, 0.05f, 0.16f, 0.12f, 0.16f, PropColor.CactusFlower);
                    B(0.6f, 0.1f, -0.45f, 0.22f, 0.2f, 0.22f, PropColor.BarrelGreen);
                    break;
                case BiomeClump.DesertBonePile:
                    B(0f, 0.04f, 0f, 1.0f, 0.08f, 0.8f, PropColor.SandstoneBand);
                    for (int rib = 0; rib < 4; rib++)
                    {
                        float along = -0.4f + (rib * 0.26f);
                        float tall = 0.34f - (Mathf.Abs(rib - 1.5f) * 0.06f);
                        B(along, tall * 0.5f, -0.18f, 0.08f, tall, 0.08f, PropColor.Bone);
                        B(along, tall, 0f, 0.08f, 0.08f, 0.30f, PropColor.Bone);
                    }

                    B(0.5f, 0.1f, 0.3f, 0.3f, 0.2f, 0.26f, PropColor.Bone);
                    B(0.58f, 0.12f, 0.3f, 0.08f, 0.1f, 0.18f, PropColor.SandstoneDark);
                    B(-0.5f, 0.1f, 0.4f, 0.34f, 0.2f, 0.28f, PropColor.SandstoneDark);
                    B(-0.5f, 0.23f, 0.4f, 0.26f, 0.08f, 0.2f, PropColor.SandstoneBand);
                    B(0.1f, 0.04f, 0.5f, 0.22f, 0.08f, 0.18f, PropColor.SandChip);
                    break;

                // ───────── 수정 ─────────
                case BiomeClump.CrystalSproutCluster:
                    for (int k = 0; k < count; k++)
                    {
                        Vector2 p = At(k, 0.55f);
                        float tall = (k == 0 ? 0.6f : 0.24f) + (R((k * 3) + 2) * 0.3f);
                        PropColor color = k % 3 == 0 ? PropColor.SpireViolet : k % 3 == 1 ? PropColor.SpireLilac : PropColor.SpireMint;
                        B(p.x, tall * 0.5f, p.y, 0.18f, tall, 0.16f, color);
                        B(p.x, tall + 0.06f, p.y, 0.10f, 0.14f, 0.09f, PropColor.QuartzWhite);
                    }

                    B(0f, 0.03f, 0f, 0.9f, 0.06f, 0.75f, PropColor.HostStone);
                    break;
                case BiomeClump.CrystalBellPatch:
                    for (int k = 0; k < count + 1; k++)
                    {
                        Vector2 p = At(k, 0.75f);
                        float stem = 0.14f + (R((k * 3) + 2) * 0.16f);
                        B(p.x, stem * 0.5f, p.y, 0.05f, stem, 0.05f, PropColor.MineralLichen);
                        B(p.x, stem + 0.05f, p.y, 0.18f, 0.11f, 0.18f, (k & 1) == 0 ? PropColor.MintCrystal : PropColor.Amethyst);
                        B(p.x, stem + 0.13f, p.y, 0.08f, 0.06f, 0.08f, PropColor.QuartzWhite);
                    }

                    break;
                case BiomeClump.CrystalShardScatter:
                    for (int k = 0; k < count + 3; k++)
                    {
                        Vector2 p = At(k, 0.85f);
                        float s = 0.08f + (R((k * 3) + 2) * 0.16f);
                        PropColor color = (k % 3) == 0 ? PropColor.ShardClear : (k % 3) == 1 ? PropColor.MicaGravel : PropColor.QuartzWhite;
                        B(p.x, s * 0.6f, p.y, s * 1.2f, s * 1.2f, s, color);
                    }

                    B(0.1f, 0.12f, 0.1f, 0.34f, 0.24f, 0.28f, PropColor.HostStoneLight);
                    break;

                // ───────── 버섯 숲 ─────────
                case BiomeClump.MushroomRing:
                    B(0f, 0.03f, 0f, 0.7f, 0.06f, 0.6f, PropColor.SporeMoss);
                    int ring = 6 + (seed % 2);
                    for (int k = 0; k < ring; k++)
                    {
                        float angle = (k / (float)ring) * Mathf.PI * 2f;
                        float dx = Mathf.Cos(angle) * 0.85f;
                        float dz = Mathf.Sin(angle) * 0.85f;
                        float s = 0.8f + (R(k + 30) * 0.5f);
                        PropColor cap = k % 4 == 0 ? PropColor.AmanitaRed : k % 4 == 1 ? PropColor.CapRose : k % 4 == 2 ? PropColor.CapApricot : PropColor.CapPlum;
                        B(dx, 0.09f * s, dz, 0.12f * s, 0.18f * s, 0.12f * s, PropColor.StemCream);
                        B(dx, 0.22f * s, dz, 0.34f * s, 0.10f * s, 0.34f * s, cap);
                        if (cap == PropColor.AmanitaRed)
                        {
                            B(dx - 0.05f, 0.29f * s, dz, 0.07f, 0.04f, 0.07f, PropColor.SporeWhite);
                        }
                    }

                    break;
                case BiomeClump.MushroomGlowCluster:
                    for (int k = 0; k < count; k++)
                    {
                        Vector2 p = At(k, 0.5f);
                        float s = 0.6f + (R((k * 3) + 2) * 0.9f);
                        B(p.x, 0.10f * s, p.y, 0.10f * s, 0.20f * s, 0.10f * s, PropColor.LaceWhite);
                        B(p.x, 0.24f * s, p.y, 0.30f * s, 0.12f * s, 0.30f * s, PropColor.GlowTeal);
                        B(p.x, 0.32f * s, p.y, 0.14f * s, 0.05f * s, 0.14f * s, PropColor.SporeWhite);
                    }

                    B(0f, 0.03f, 0f, 0.9f, 0.06f, 0.8f, PropColor.MyceliumTeal);
                    break;
                case BiomeClump.MushroomMossPatch:
                    for (int k = 0; k < count; k++)
                    {
                        Vector2 p = At(k, 0.8f);
                        float w = 0.35f + (R((k * 3) + 2) * 0.3f);
                        B(p.x, 0.05f, p.y, w, 0.10f, w * 0.85f, PropColor.SporeMoss);
                        if ((k & 1) == 0)
                        {
                            B(p.x, 0.14f, p.y, 0.10f, 0.12f, 0.10f, PropColor.LaceWhite);
                        }
                    }

                    B(0.2f, 0.02f, 0.1f, 1.1f, 0.04f, 0.1f, PropColor.MyceliumTeal);
                    B(-0.1f, 0.02f, -0.2f, 0.1f, 0.04f, 0.9f, PropColor.MyceliumTeal);
                    break;
            }
        }
    }
}
