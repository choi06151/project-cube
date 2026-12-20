using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>굴 바닥 꾸미기: 군계마다 다른 작은 소품, 석순류, 드물게 큰 조형물(디렉터 요청 2026-12-16).</summary>
    public sealed partial class DetailWorld
    {
        // PROVISIONAL(확정 아님): 열 하나가 1000 중 이 값 미만이면 해당 종류가 선다(소품 A·B, 석순, 조형물 순으로 누적).
        private const int CaveDecorSmallA = 60;
        private const int CaveDecorSmallB = 110;
        private const int CaveDecorSpire = 140;
        private const int CaveDecorLandmark = 146;

        // 굴 바닥 칸 (u, h, v) 위에 군계별 장식을 올린다. 해시와 복셀 모양만 보므로 지붕을 걷어내도 같은 자리다. 충돌 메시에는 넣지 않는다.
        private void TryAddCaveDecor(MeshBuilder builder, ChunkVoxels voxels, int u, int h, int v, BiomeKind biome, MeshBasis basis)
        {
            int roll = Hash(new Int3(u, h, v), 53) % 1000;
            if (roll >= CaveDecorLandmark)
            {
                return;
            }

            int variant = Hash(new Int3(u, h, v), 59);
            var spot = new DecorSpot(this, builder, u, h, v, basis);
            if (roll < CaveDecorSmallA)
            {
                if (HasHeadroom(voxels, u, h, v, 2))
                {
                    BuildSmallA(spot, biome, variant);
                }
            }
            else if (roll < CaveDecorSmallB)
            {
                if (HasHeadroom(voxels, u, h, v, 2))
                {
                    BuildSmallB(spot, biome, variant);
                }
            }
            else if (roll < CaveDecorSpire)
            {
                if (HasHeadroom(voxels, u, h, v, 3))
                {
                    BuildSpire(spot, biome, variant);
                }
            }
            else if (HasHeadroom(voxels, u, h, v, 4))
            {
                BuildLandmark(spot, biome, variant);
            }
        }

        // 바닥 위 need 칸이 실제로 비었는가(걷어낸 지붕 칸은 고체로 센다).
        private static bool HasHeadroom(ChunkVoxels voxels, int u, int h, int v, int need)
        {
            for (int k = 1; k <= need; k++)
            {
                if (voxels.IsSolid(u, h + k, v) || voxels.IsCut(u, h + k, v))
                {
                    return false;
                }
            }

            return true;
        }

        // 바닥 한 칸에 상자를 쌓는 도우미. 좌표는 칸 중심 기준 블록 단위, y 는 바닥면 위로 상자 밑면까지.
        private readonly struct DecorSpot
        {
            private readonly DetailWorld _world;
            private readonly MeshBuilder _builder;
            private readonly int _u;
            private readonly int _h;
            private readonly int _v;
            private readonly MeshBasis _basis;
            private readonly Vector3 _origin;
            private readonly bool _free;

            /// <summary>복셀 월드용: 열 좌표 대신 면 위의 한 점(월드 단위)에 소품을 놓는다.</summary>
            public DecorSpot(MeshBuilder builder, Vector3 origin, MeshBasis basis)
            {
                _world = null;
                _builder = builder;
                _u = 0;
                _h = 0;
                _v = 0;
                _basis = basis;
                _origin = origin;
                _free = true;
            }

            public DecorSpot(DetailWorld world, MeshBuilder builder, int u, int h, int v, MeshBasis basis)
            {
                _origin = default;
                _free = false;
                _world = world;
                _builder = builder;
                _u = u;
                _h = h;
                _v = v;
                _basis = basis;
            }

            public void Box(float x, float y, float z, float sx, float sy, float sz, PropColor color)
            {
                Box(x, y, z, sx, sy, sz, PC(color));
            }

            public void Box(float x, float y, float z, float sx, float sy, float sz, int paletteColor)
            {
                Vector3 center = _free
                    ? _origin + (_basis.Transform(new Vector3(x, y + (sy * 0.5f), z)) * BlockSize)
                    : _world.ToPosition(_u + 0.5f + x, _h + 1f + y + (sy * 0.5f), _v + 0.5f + z);
                _builder.AddBox(center, new Vector3(sx, sy, sz), paletteColor, _basis);
            }
        }

        private static float Jitter(int variant, int shift)
        {
            return (((variant >> shift) & 7) - 3.5f) * 0.09f;
        }

        // 작은 소품 A: 군계의 대표 바닥 소품.
        private static void BuildSmallA(DecorSpot s, BiomeKind biome, int variant)
        {
            float jx = Jitter(variant, 3);
            float jz = Jitter(variant, 6);
            switch (biome)
            {
                case BiomeKind.Forest:
                    s.Box(jx, 0f, jz, 1.3f, 0.22f, 0.24f, PropColor.ConeBrown);
                    s.Box(jx + 0.3f, 0.22f, jz, 0.5f, 0.12f, 0.3f, PropColor.BracketTan);
                    break;
                case BiomeKind.Snow:
                    s.Box(jx, 0f, jz, 0.8f, 0.3f, 0.7f, PropColor.SnowLump);
                    s.Box(jx, 0.3f, jz, 0.45f, 0.18f, 0.4f, PropColor.SnowdropWhite);
                    break;
                case BiomeKind.Ice:
                    s.Box(jx, 0f, jz, 0.3f, 0.7f, 0.3f, PropColor.CobaltIce);
                    s.Box(jx + 0.3f, 0f, jz + 0.1f, 0.22f, 0.45f, 0.22f, PropColor.CobaltIceLight);
                    s.Box(jx - 0.25f, 0f, jz - 0.1f, 0.2f, 0.35f, 0.2f, PropColor.IceShard);
                    s.Box(jx, 0.7f, jz, 0.1f, 0.12f, 0.1f, PropColor.FrostGlow);
                    break;
                case BiomeKind.Volcano:
                    s.Box(jx, 0f, jz, 0.7f, 0.05f, 0.22f, PropColor.FireMoss);
                    s.Box(jx + 0.1f, 0f, jz + 0.3f, 0.3f, 0.5f, 0.3f, PropColor.Obsidian);
                    break;
                case BiomeKind.Lake:
                    s.Box(jx, 0f, jz, 1.1f, 0.05f, 0.8f, PropColor.WaterShelf);
                    s.Box(jx + 0.45f, 0f, jz + 0.3f, 0.25f, 0.2f, 0.22f, PropColor.Pebble);
                    break;
                case BiomeKind.Desert:
                    s.Box(jx, 0f, jz, 0.8f, 0.1f, 0.14f, PropColor.Bone);
                    s.Box(jx, 0.1f, jz, 0.14f, 0.1f, 0.5f, PropColor.Bone);
                    s.Box(jx + 0.45f, 0f, jz, 0.3f, 0.22f, 0.3f, PropColor.Bone);
                    break;
                case BiomeKind.Crystal:
                    s.Box(jx, 0f, jz, 0.25f, 0.9f, 0.25f, PropColor.Amethyst);
                    s.Box(jx + 0.25f, 0f, jz + 0.1f, 0.2f, 0.55f, 0.2f, PropColor.MintCrystal);
                    break;
                case BiomeKind.Mushroom:
                    s.Box(jx, 0f, jz, 0.16f, 0.5f, 0.16f, PropColor.StemCream);
                    s.Box(jx, 0.5f, jz, 0.62f, 0.2f, 0.62f, PropColor.GlowTeal);
                    break;
                default:
                    s.Box(jx, 0f, jz, 0.7f, 0.34f, 0.55f, PropColor.RockMoss);
                    s.Box(jx + 0.4f, 0f, jz + 0.2f, 0.3f, 0.2f, 0.3f, PropColor.StepStone);
                    break;
            }
        }

        // 작은 소품 B: 잔돌·풀 같은 가벼운 것.
        private static void BuildSmallB(DecorSpot s, BiomeKind biome, int variant)
        {
            float jx = Jitter(variant, 9);
            float jz = Jitter(variant, 12);
            switch (biome)
            {
                case BiomeKind.Forest:
                    s.Box(jx, 0f, jz, 0.08f, 0.55f, 0.3f, PropColor.FernTeal);
                    s.Box(jx, 0f, jz, 0.3f, 0.45f, 0.08f, PropColor.FernDark);
                    break;
                case BiomeKind.Snow:
                    s.Box(jx, 0f, jz, 0.5f, 0.28f, 0.45f, PropColor.FrostStone);
                    s.Box(jx, 0.28f, jz, 0.5f, 0.08f, 0.45f, PropColor.SnowLump);
                    break;
                case BiomeKind.Ice:
                    s.Box(jx, 0f, jz, 0.9f, 0.04f, 0.9f, PropColor.IceCrack);
                    s.Box(jx, 0.04f, jz, 0.6f, 0.03f, 0.06f, PropColor.FrostGlow);
                    break;
                case BiomeKind.Volcano:
                    s.Box(jx, 0f, jz, 0.5f, 0.24f, 0.4f, PropColor.Basalt);
                    s.Box(jx + 0.3f, 0f, jz, 0.2f, 0.14f, 0.2f, PropColor.Sulfur);
                    break;
                case BiomeKind.Lake:
                    s.Box(jx, 0f, jz, 0.1f, 0.9f, 0.1f, PropColor.ReedTan);
                    s.Box(jx + 0.2f, 0f, jz, 0.1f, 0.7f, 0.1f, PropColor.SedgeGreen);
                    s.Box(jx, 0.9f, jz, 0.14f, 0.2f, 0.14f, PropColor.Cattail);
                    break;
                case BiomeKind.Desert:
                    s.Box(jx, 0f, jz, 0.5f, 0.26f, 0.4f, PropColor.SandChip);
                    s.Box(jx + 0.2f, 0f, jz + 0.25f, 0.3f, 0.16f, 0.3f, PropColor.SandstoneBand);
                    break;
                case BiomeKind.Crystal:
                    s.Box(jx, 0f, jz, 0.4f, 0.2f, 0.4f, PropColor.MicaGravel);
                    s.Box(jx, 0.2f, jz, 0.16f, 0.35f, 0.16f, PropColor.QuartzWhite);
                    break;
                case BiomeKind.Mushroom:
                    s.Box(jx, 0f, jz, 0.12f, 0.28f, 0.12f, PropColor.StemCream);
                    s.Box(jx, 0.28f, jz, 0.4f, 0.14f, 0.4f, PropColor.CapRose);
                    break;
                default:
                    s.Box(jx, 0f, jz, 0.07f, 0.3f, 0.07f, PropColor.WhiteShroom);
                    s.Box(jx, 0.3f, jz, 0.3f, 0.1f, 0.3f, PropColor.WhiteShroom);
                    break;
            }
        }

        // 석순류: 바닥에서 솟은 큰 기둥(군계별 재질).
        private static void BuildSpire(DecorSpot s, BiomeKind biome, int variant)
        {
            float jx = Jitter(variant, 15);
            float jz = Jitter(variant, 18);
            PropColor low = PropColor.HostStone;
            PropColor high = PropColor.HostStoneLight;
            switch (biome)
            {
                case BiomeKind.Snow:
                    low = PropColor.FrostStone;
                    high = PropColor.SnowLump;
                    break;
                case BiomeKind.Ice:
                    low = PropColor.CobaltIce;
                    high = PropColor.CobaltIceLight;
                    break;
                case BiomeKind.Volcano:
                    low = PropColor.Basalt;
                    high = PropColor.ObsidianLight;
                    break;
                case BiomeKind.Desert:
                    low = PropColor.SandstoneDark;
                    high = PropColor.SandstoneBand;
                    break;
                case BiomeKind.Crystal:
                    low = PropColor.SpireViolet;
                    high = PropColor.SpireLilac;
                    break;
                case BiomeKind.Mushroom:
                    s.Box(jx, 0f, jz, 0.3f, 1.4f, 0.3f, PropColor.StemCream);
                    s.Box(jx, 1.4f, jz, 1.3f, 0.3f, 1.3f, PropColor.CapPlum);
                    s.Box(jx, 1.7f, jz, 0.8f, 0.18f, 0.8f, PropColor.CapApricot);
                    return;
                case BiomeKind.Lake:
                    low = PropColor.RockMoss;
                    high = PropColor.Pebble;
                    break;
            }

            s.Box(jx, 0f, jz, 0.95f, 0.5f, 0.95f, low);
            s.Box(jx, 0.5f, jz, 0.65f, 0.7f, 0.65f, high);
            s.Box(jx, 1.2f, jz, 0.34f, 0.8f, 0.34f, high);
        }

        // 드문 조형물: 군계마다 하나씩 굴의 볼거리를 만든다.
        private static void BuildLandmark(DecorSpot s, BiomeKind biome, int variant)
        {
            switch (biome)
            {
                case BiomeKind.Forest:
                    // 낡은 갱도 버팀목.
                    s.Box(-0.9f, 0f, 0f, 0.3f, 2.5f, 0.3f, PropColor.Driftwood);
                    s.Box(0.9f, 0f, 0f, 0.3f, 2.5f, 0.3f, PropColor.Driftwood);
                    s.Box(0f, 2.5f, 0f, 2.3f, 0.3f, 0.32f, PropColor.ConeBrown);
                    break;
                case BiomeKind.Snow:
                    // 눈 덮인 돌무더기(케른).
                    s.Box(0f, 0f, 0f, 1.3f, 0.45f, 1.1f, PropColor.FrostStone);
                    s.Box(0.05f, 0.45f, 0f, 0.9f, 0.4f, 0.8f, PropColor.SnowStone);
                    s.Box(0f, 0.85f, 0.05f, 0.5f, 0.35f, 0.5f, PropColor.FrostStone);
                    s.Box(0f, 1.2f, 0f, 0.55f, 0.2f, 0.55f, PropColor.SnowLump);
                    break;
                case BiomeKind.Ice:
                    // 얼어붙은 큰 얼음 기둥.
                    s.Box(0f, 0f, 0f, 1.2f, 0.6f, 1.2f, PropColor.CobaltIce);
                    s.Box(0f, 0.6f, 0f, 0.9f, 1.4f, 0.9f, PropColor.CobaltIceLight);
                    s.Box(0.1f, 2f, 0f, 0.5f, 1.2f, 0.5f, PropColor.IceShard);
                    s.Box(0f, 0.9f, -0.46f, 0.1f, 1.5f, 0.05f, PropColor.FrostGlow);
                    break;
                case BiomeKind.Volcano:
                    // 현무암 제단: 윗면에 잉걸불이 비친다.
                    s.Box(0f, 0f, 0f, 1.8f, 0.5f, 1.2f, PropColor.Basalt);
                    s.Box(0f, 0.5f, 0f, 1.4f, 0.08f, 0.8f, PropColor.Ember);
                    s.Box(-0.85f, 0f, 0.7f, 0.3f, 1.8f, 0.3f, PropColor.Obsidian);
                    s.Box(0.85f, 0f, 0.7f, 0.3f, 1.8f, 0.3f, PropColor.Obsidian);
                    break;
                case BiomeKind.Desert:
                    // 무너진 사암 기둥과 뼈 더미.
                    s.Box(0f, 0f, 0f, 0.8f, 1.4f, 0.8f, PropColor.SandstoneDark);
                    s.Box(0f, 1.4f, 0f, 0.65f, 0.5f, 0.65f, PropColor.SandstoneBand);
                    s.Box(0.9f, 0f, 0.3f, 0.6f, 0.25f, 0.5f, PropColor.SandChip);
                    s.Box(0.9f, 0.25f, 0.3f, 0.4f, 0.18f, 0.18f, PropColor.Bone);
                    s.Box(-0.8f, 0f, 0.5f, 0.35f, 0.25f, 0.35f, PropColor.Bone);
                    break;
                case BiomeKind.Crystal:
                    // 큰 수정 군락.
                    s.Box(0f, 0f, 0f, 1.1f, 0.4f, 1.1f, PropColor.MicaGravel);
                    s.Box(0f, 0.4f, 0f, 0.55f, 2.1f, 0.55f, PropColor.Amethyst);
                    s.Box(0.55f, 0.4f, 0.1f, 0.38f, 1.3f, 0.38f, PropColor.MintCrystal);
                    s.Box(-0.5f, 0.4f, -0.15f, 0.34f, 1.0f, 0.34f, PropColor.QuartzWhite);
                    break;
                case BiomeKind.Mushroom:
                    // 빛나는 큰 버섯.
                    s.Box(0f, 0f, 0f, 0.45f, 2.0f, 0.45f, PropColor.StemCream);
                    s.Box(0f, 2.0f, 0f, 2.3f, 0.4f, 2.3f, PropColor.CapRose);
                    s.Box(0f, 2.4f, 0f, 1.5f, 0.22f, 1.5f, PropColor.GlowTeal);
                    break;
                case BiomeKind.Lake:
                    // 이끼 낀 옛 돌문.
                    s.Box(-0.9f, 0f, 0f, 0.5f, 2.4f, 0.5f, PropColor.RockMoss);
                    s.Box(0.9f, 0f, 0f, 0.5f, 2.4f, 0.5f, PropColor.HostStone);
                    s.Box(0f, 2.4f, 0f, 2.3f, 0.4f, 0.55f, PropColor.HostStoneLight);
                    break;
                default:
                    // 초원: 옛 돌 제단과 흰 버섯.
                    s.Box(0f, 0f, 0f, 1.4f, 0.4f, 1.0f, PropColor.HostStone);
                    s.Box(0f, 0.4f, 0f, 1.0f, 0.2f, 0.7f, PropColor.HostStoneLight);
                    s.Box(0.75f, 0f, 0.55f, 0.2f, 0.4f, 0.2f, PropColor.WhiteShroom);
                    break;
            }
        }
    }
}
