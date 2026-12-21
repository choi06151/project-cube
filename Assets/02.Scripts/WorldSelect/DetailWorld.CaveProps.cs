using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 복셀 월드의 굴 소품(디렉터 요청 2026-12-19): 굴 바닥 면에는 군계·던전 테마별 소품을, 천장 면에는 석순·뿌리를 매단다.
    /// 소품은 화면 전용 메시로만 더하고 충돌에는 넣지 않는다. PROVISIONAL(확정 아님): 확률·크기는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 굴 바닥 칸(굵은 칸 1개 = Refine 블록 너비) 하나가 1000 중 이 값 미만이면 해당 종류가 선다(누적).
        private const int CaveFloorSmall = 70;
        private const int CaveFloorSpire = 95;
        private const int CaveFloorLandmark = 104;
        private const int CaveCeilingHang = 90;

        private void AddVoxelCaveProps(MeshBuilder builder, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward)
        {
            var basis = new MeshBasis(frameRight, frameUp, frameForward);
            int tintFirst = PC(PropColor.CaveTint);
            for (int q = 0; q < _voxelQuads.Count; q++)
            {
                VoxelQuad quad = _voxelQuads[q];
                int rel = (quad.Key & VoxelKeyColorMask) - tintFirst;
                if (rel < 0 || rel >= CaveTintColorCount)
                {
                    continue;
                }

                Int3 n = VoxelFaceMesher.Normal(quad.Direction);
                // 바닥/천장 면만: 면 법선이 이 면의 위쪽 축과 같은(바닥) 또는 반대(천장) 방향이어야 한다.
                float up = Vector3.Dot(new Vector3(n.X, n.Y, n.Z), frameUp);
                if (Mathf.Abs(up) < 0.9f)
                {
                    continue;
                }

                // 병합 면의 두 축은 AddVoxelRect 와 같다: 법선이 X 면 (Y, Z), Z 면 (X, Y), 그 밖엔 (X, Z).
                Int3 axisA = n.X != 0 ? new Int3(0, 1, 0) : new Int3(1, 0, 0);
                Int3 axisB = n.Z != 0 ? new Int3(0, 1, 0) : new Int3(0, 0, 1);
                if (n.Y != 0)
                {
                    axisA = new Int3(1, 0, 0);
                    axisB = new Int3(0, 0, 1);
                }

                bool floorColor = rel % 6 < 3;
                int set = rel / 6;
                if ((up > 0f) != floorColor)
                {
                    continue; // 바닥 색은 위쪽 면에, 벽 색은 천장(아래쪽 면)에만 소품이 선다.
                }

                for (int i = 0; i < quad.Width; i++)
                {
                    for (int j = 0; j < quad.Height; j++)
                    {
                        var cell = new Int3(
                            quad.Cell.X + (axisA.X * i) + (axisB.X * j),
                            quad.Cell.Y + (axisA.Y * i) + (axisB.Y * j),
                            quad.Cell.Z + (axisA.Z * i) + (axisB.Z * j));
                        int roll = Hash(cell, 71) % 1000;
                        if (roll >= (up > 0f ? CaveFloorLandmark : CaveCeilingHang))
                        {
                            continue;
                        }

                        var normal = new Vector3(n.X, n.Y, n.Z);
                        Vector3 point = new Vector3(cell.X - offset, cell.Y - offset, cell.Z - offset) + (normal * 0.5f);
                        var spot = new DecorSpot(builder, point, basis);
                        int variant = Hash(cell, 73);
                        if (up > 0f)
                        {
                            BuildCaveFloorProp(spot, set, roll, variant, HasVoxelHeadroom(cell, n, roll < CaveFloorSmall ? 2 : 4));
                        }
                        else
                        {
                            BuildCaveCeilingProp(spot, set, variant);
                        }
                    }
                }
            }
        }

        // 바닥 면 위로 need 칸이 비었는가(고체면 소품이 벽에 박힌다).
        private bool HasVoxelHeadroom(Int3 solid, Int3 n, int need)
        {
            for (int k = 1; k <= need; k++)
            {
                var cell = new Int3(solid.X + (n.X * k), solid.Y + (n.Y * k), solid.Z + (n.Z * k));
                if (_surface.IsSolidWorldCell(cell))
                {
                    return false;
                }
            }

            return true;
        }

        private static void BuildCaveFloorProp(DecorSpot s, int set, int roll, int variant, bool roomAbove)
        {
            if (!roomAbove)
            {
                return;
            }

            float jx = Jitter(variant, 3);
            float jz = Jitter(variant, 6);
            if (set < BiomeMap.BiomeCount)
            {
                var biome = (BiomeKind)set;
                if (roll < CaveFloorSmall)
                {
                    if ((variant & 1) == 0)
                    {
                        BuildSmallA(s, biome, variant);
                    }
                    else
                    {
                        BuildSmallB(s, biome, variant);
                    }
                }
                else if (roll < CaveFloorSpire)
                {
                    BuildSpire(s, biome, variant);
                }
                else
                {
                    BuildLandmark(s, biome, variant);
                }

                return;
            }

            // 던전 방: 테마마다 바닥 소품이 다르다.
            switch ((DungeonTheme)(set - BiomeMap.BiomeCount))
            {
                case DungeonTheme.AntColony:
                    s.Box(jx, 0f, jz, 0.7f, 0.3f, 0.6f, PropColor.SandChip);
                    s.Box(jx + 0.2f, 0.3f, jz, 0.25f, 0.18f, 0.25f, PropColor.MeadowSeed);
                    break;

                case DungeonTheme.AbandonedMine:
                    if (roll >= CaveFloorSpire)
                    {
                        s.Box(-0.9f, 0f, 0f, 0.3f, 2.6f, 0.3f, PropColor.Driftwood);
                        s.Box(0.9f, 0f, 0f, 0.3f, 2.6f, 0.3f, PropColor.Driftwood);
                        s.Box(0f, 2.6f, 0f, 2.3f, 0.3f, 0.34f, PropColor.ConeBrown);
                        s.Box(0f, 0f, 0.7f, 1.6f, 0.08f, 0.14f, PropColor.AshLichen);
                    }
                    else
                    {
                        s.Box(jx, 0f, jz, 0.8f, 0.35f, 0.6f, PropColor.Pumice);
                        s.Box(jx + 0.3f, 0.35f, jz, 0.3f, 0.2f, 0.3f, PropColor.AshGray);
                    }

                    break;

                case DungeonTheme.ArchiveRuins:
                    if (roll >= CaveFloorSpire)
                    {
                        s.Box(0f, 0f, 0f, 0.9f, 2.0f, 0.9f, PropColor.HostStoneLight);
                        s.Box(0f, 2.0f, 0f, 1.1f, 0.25f, 1.1f, PropColor.StepStone);
                    }
                    else
                    {
                        s.Box(jx, 0f, jz, 1.3f, 0.18f, 0.9f, PropColor.HostStoneLight);
                        s.Box(jx + 0.3f, 0.18f, jz, 0.4f, 0.3f, 0.4f, PropColor.HostStone);
                    }

                    break;

                case DungeonTheme.UndergroundCemetery:
                    s.Box(jx, 0f, jz, 0.55f, 1.0f, 0.2f, PropColor.FrostStone);
                    s.Box(jx, 1.0f, jz, 0.38f, 0.2f, 0.2f, PropColor.SnowStone);
                    if (roll < CaveFloorSmall)
                    {
                        s.Box(jx + 0.6f, 0f, jz + 0.3f, 0.12f, 0.3f, 0.12f, PropColor.BlueShroom);
                    }

                    break;

                case DungeonTheme.CoreAntechamber:
                    s.Box(0f, 0f, 0f, 0.7f, 2.4f, 0.7f, PropColor.SpireViolet);
                    s.Box(0f, 2.4f, 0f, 0.5f, 0.4f, 0.5f, PropColor.SpireLilac);
                    break;

                default: // 뿌리 동굴
                    s.Box(jx, 0f, jz, 0.4f, 1.6f, 0.4f, PropColor.Driftwood);
                    s.Box(jx + 0.4f, 0f, jz, 0.7f, 0.3f, 0.5f, PropColor.ConeBrown);
                    s.Box(jx - 0.3f, 0f, jz + 0.3f, 0.12f, 0.3f, 0.12f, PropColor.WhiteShroom);
                    break;
            }
        }

        // 천장 면에서 아래로 매달린 것: 석순(고드름)·뿌리·낡은 들보 끝. y 가 음수라 천장 면에서 아래로 자란다.
        private static void BuildCaveCeilingProp(DecorSpot s, int set, int variant)
        {
            float jx = Jitter(variant, 9);
            float jz = Jitter(variant, 12);
            float length = 0.9f + ((variant & 3) * 0.45f);
            PropColor top;
            PropColor tip;
            if (set < BiomeMap.BiomeCount)
            {
                switch ((BiomeKind)set)
                {
                    case BiomeKind.Snow:
                        top = PropColor.IceRibA;
                        tip = PropColor.IceRibB;
                        break;
                    case BiomeKind.Ice:
                        top = PropColor.CobaltIce;
                        tip = PropColor.FrostGlow;
                        break;
                    case BiomeKind.Volcano:
                        top = PropColor.Basalt;
                        tip = PropColor.Ember;
                        break;
                    case BiomeKind.Desert:
                        top = PropColor.SandstoneDark;
                        tip = PropColor.SandstoneBand;
                        break;
                    case BiomeKind.Crystal:
                        top = PropColor.SpireViolet;
                        tip = PropColor.Amethyst;
                        break;
                    case BiomeKind.Mushroom:
                        top = PropColor.MyceliumTeal;
                        tip = PropColor.GlowTeal;
                        break;
                    case BiomeKind.Forest:
                        top = PropColor.Driftwood;
                        tip = PropColor.ConeBrown;
                        break;
                    default:
                        top = PropColor.HostStone;
                        tip = PropColor.HostStoneLight;
                        break;
                }
            }
            else
            {
                switch ((DungeonTheme)(set - BiomeMap.BiomeCount))
                {
                    case DungeonTheme.AbandonedMine:
                        top = PropColor.Driftwood;
                        tip = PropColor.AshLichen;
                        length *= 0.6f;
                        break;
                    case DungeonTheme.ArchiveRuins:
                        top = PropColor.StepStone;
                        tip = PropColor.HostStoneLight;
                        break;
                    case DungeonTheme.UndergroundCemetery:
                        top = PropColor.FrostStone;
                        tip = PropColor.BlueShroom;
                        break;
                    case DungeonTheme.CoreAntechamber:
                        top = PropColor.SpireViolet;
                        tip = PropColor.SpireLilac;
                        break;
                    default: // 개미굴·뿌리 동굴: 늘어진 뿌리
                        top = PropColor.ConeBrown;
                        tip = PropColor.Driftwood;
                        break;
                }
            }

            s.Box(jx, -length * 0.55f, jz, 0.55f, length * 0.55f, 0.55f, top);
            s.Box(jx, -length, jz, 0.3f, length * 0.45f, 0.3f, tip);
        }
    }
}
