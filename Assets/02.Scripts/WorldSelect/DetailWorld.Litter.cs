using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 블록 한 칸 단위 작은 바닥 장식(<see cref="GroundLitter"/>)의 모양과 군계별 색. 충돌 메시에는 넣지 않는 그림 전용이다.
    /// PROVISIONAL(확정 아님): 모양 치수와 색 짝은 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private GroundLitter _litter;

        private void AddLitter(MeshBuilder builder, int u, int v, int height, Int3 source)
        {
            if (_collisionMode || _biomes == null || _comparisonOverride == null || !_comparisonOverride.Graytail)
            {
                return;
            }

            _litter ??= new GroundLitter(ReliefSeed() ^ 0x5F3759DF);
            BiomeKind biome = SlotBiomeAt(source);
            LitterKind kind = _litter.LitterAt(u, v, biome, _surface.ZoneAt(u, v));
            if (kind == LitterKind.None || _surface.IsWaterAt(u, v))
            {
                return;
            }

            uint hash = unchecked(((uint)u * 0x9E3779B1u) ^ ((uint)v * 0x85EBCA77u));
            hash ^= hash >> 15;
            float ou = 0.3f + ((hash & 0xFF) / 255f * 0.4f);
            float ov = 0.3f + (((hash >> 8) & 0xFF) / 255f * 0.4f);
            bool turn = ((hash >> 16) & 1) != 0;
            bool alt = ((hash >> 17) & 1) != 0;
            int color = PC(LitterColor(biome, kind, alt));

            void B(float du, float dv, float sx, float sy, float sz, int c)
            {
                float cu = u + du;
                float cv = v + dv;
                Vector3 size = turn ? new Vector3(sz, sy, sx) : new Vector3(sx, sy, sz);
                builder.AddBox(ToPosition(cu, height + (sy * 0.5f), cv), size, c, BasisAt(cu, cv));
            }

            switch (kind)
            {
                case LitterKind.Pebble:
                    B(ou, ov, 0.50f, 0.22f, 0.40f, color);
                    if (alt)
                    {
                        B(ou + 0.30f, ov - 0.22f, 0.28f, 0.14f, 0.26f, color);
                    }

                    break;
                case LitterKind.Sprig:
                    B(ou, ov, 0.09f, 0.62f, 0.09f, color);
                    B(ou + 0.16f, ov + 0.06f, 0.09f, 0.44f, 0.09f, color);
                    B(ou - 0.14f, ov + 0.12f, 0.09f, 0.50f, 0.09f, color);
                    break;
                case LitterKind.Flake:
                    B(ou, ov, 0.64f, 0.06f, 0.42f, color);
                    break;
                case LitterKind.Crack:
                    B(0.5f, 0.5f, 1.20f, 0.03f, 0.12f, color);
                    B(0.5f + 0.54f, 0.5f + 0.26f, 0.12f, 0.03f, 0.56f, color);
                    break;
                default:
                    B(ou, ov, 0.15f, 0.10f, 0.15f, color);
                    B(ou + 0.28f, ov + 0.16f, 0.13f, 0.09f, 0.13f, color);
                    B(ou - 0.12f, ov + 0.32f, 0.12f, 0.08f, 0.12f, color);
                    break;
            }
        }

        private static PropColor LitterColor(BiomeKind biome, LitterKind kind, bool alt)
        {
            switch (biome)
            {
                case BiomeKind.Forest:
                    return kind == LitterKind.Flake ? (alt ? PropColor.LeafOrange : PropColor.LeafBrown)
                        : kind == LitterKind.Sprig ? PropColor.ConeBrown : PropColor.RockMoss;
                case BiomeKind.Snow:
                    return kind == LitterKind.Pebble ? PropColor.SnowLump : kind == LitterKind.Flake ? PropColor.FrostWhite : PropColor.SnowStraw;
                case BiomeKind.Ice:
                    return kind == LitterKind.Crack ? PropColor.IceCrack : kind == LitterKind.Specks ? PropColor.IceShard : PropColor.FrostWhite;
                case BiomeKind.Volcano:
                    return kind == LitterKind.Pebble ? PropColor.Basalt : kind == LitterKind.Flake ? PropColor.AshGray
                        : kind == LitterKind.Crack ? PropColor.Charred : PropColor.Ember;
                case BiomeKind.Lake:
                    return kind == LitterKind.Pebble ? PropColor.Pebble : kind == LitterKind.Sprig ? PropColor.SedgeGreen : PropColor.Shell;
                case BiomeKind.Desert:
                    return kind == LitterKind.Pebble ? PropColor.SandstoneDark : kind == LitterKind.Crack ? PropColor.RottenBark
                        : kind == LitterKind.Sprig ? PropColor.DryGrass : PropColor.Bone;
                case BiomeKind.Crystal:
                    return kind == LitterKind.Specks ? (alt ? PropColor.Amethyst : PropColor.QuartzWhite)
                        : kind == LitterKind.Pebble ? PropColor.MicaGravel : PropColor.MintCrystal;
                case BiomeKind.Mushroom:
                    return kind == LitterKind.Specks ? (alt ? PropColor.SporeWhite : PropColor.CapPlum) : kind == LitterKind.Flake ? PropColor.SporeMoss : PropColor.MyceliumTeal;
                default:
                    return kind == LitterKind.Sprig ? PropColor.MeadowGrass : kind == LitterKind.Pebble ? PropColor.StepStone
                        : (alt ? PropColor.Daisy : PropColor.Dandelion);
            }
        }
    }
}
