using CUBE.World;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 군계 바닥 소품의 공통 뼈대: 원본 칸(2x2 블록)마다 한 번, 놓을 수 있는 자리인지 검사하고 군계의 확률표를 굴린다.
    /// 군계 파일(<c>DetailWorld.*Floor.cs</c>)은 확률표와 소품 모양만 가진다. 숲은 확률 규칙이 달라 자체 굴림을 쓴다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 무리 지대 판정: 원본 6칸 격자 중 이 백분율은 첫 소품의 확률을 무리 값으로 바꾼다. PROVISIONAL(확정 아님).
        private const int FloorPatchCell = 6;
        private const int FloorPatchPercent = 22;

        private delegate void FloorPropBuilder(DetailWorld world, MeshBuilder builder, int u, int v, int height, int hash);

        // 확률표 한 줄. Permille 은 천분율이고 PatchPermille 은 무리 지대 안에서의 값이다.
        private readonly struct FloorProp
        {
            public FloorProp(int permille, FloorPropBuilder build)
                : this(permille, permille, build)
            {
            }

            public FloorProp(int permille, int patchPermille, FloorPropBuilder build)
            {
                Permille = permille;
                PatchPermille = patchPermille;
                Build = build;
            }

            public int Permille { get; }

            public int PatchPermille { get; }

            public FloorPropBuilder Build { get; }
        }

        private sealed class FloorLayer
        {
            /// <summary>칸 굴림 해시의 구분값(군계마다 다르다).</summary>
            public int Salt { get; set; }

            /// <summary>무리 지대 해시의 구분값. 0 이면 무리 지대가 없다.</summary>
            public int PatchSalt { get; set; }

            /// <summary>이 지표 구역에는 놓지 않는다.</summary>
            public SurfaceZone? ExcludedZone { get; set; }

            public FloorProp[] Props { get; set; }
        }

        private void AddBiomeFloorCell(MeshBuilder builder, int u, int v, Int3 source)
        {
            if (u % Refine != 0 || v % Refine != 0)
            {
                return;
            }

            switch (SlotBiomeAt(source))
            {
                case BiomeKind.Forest:
                    if (UseForestLook(u, v) && TryFloorSpot(u, v, out int forestHeight))
                    {
                        AddForestFloor(u, v, forestHeight, source, builder);
                    }

                    break;
                case BiomeKind.Snow:
                    if (UseSnowLook(u, v))
                    {
                        AddFloorLayer(SnowFloorLayer, builder, u, v, source);
                    }

                    break;
                case BiomeKind.Desert:
                    AddFloorLayer(DesertFloorLayer, builder, u, v, source);
                    break;
                case BiomeKind.Volcano:
                    AddFloorLayer(VolcanoFloorLayer, builder, u, v, source);
                    break;
                case BiomeKind.Crystal:
                    AddFloorLayer(CrystalFloorLayer, builder, u, v, source);
                    break;
                case BiomeKind.Mushroom:
                    AddFloorLayer(MushroomFloorLayer, builder, u, v, source);
                    break;
            }
        }

        // 서 있을 수 있는 열(가장자리·줄기·뿌리·길·물·굴 입구 제외)인지 본다.
        private bool TryFloorSpot(int u, int v, out int height)
        {
            height = 0;
            if (_surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v))
            {
                return false;
            }

            height = _surface.HeightAt(u, v);
            if (height <= 0 || height > _surface.RockHeight || HeightShown(u, v) != height || InMeadowClear(u, v))
            {
                return false;
            }

            // 뿌리 위에 소품을 세우면 뿌리가 묻힌다.
            if (UseShapedLandmarks && TrunkDistance(u + 1f, v + 1f) < RootReach + 1.5f)
            {
                return false;
            }

            return !NearCartPath(u, v) && !_surface.IsWaterAt(u, v) && MouthColorAt(u, v) == null;
        }

        // 칸 안 소품 자리(0.4~1.6 블록). 턱 벽에 걸치는지 검사할 때 쓴다.
        private static (float Du, float Dv) FloorOffset(int hash)
        {
            return (0.4f + ((hash >> 8) % 100 * 0.012f), 0.4f + ((hash >> 15) % 100 * 0.012f));
        }

        private void AddFloorLayer(FloorLayer layer, MeshBuilder builder, int u, int v, Int3 source)
        {
            if (!TryFloorSpot(u, v, out int height) || (layer.ExcludedZone != null && _surface.ZoneAt(u, v) == layer.ExcludedZone))
            {
                return;
            }

            int hash = Hash(source, layer.Salt);
            (float du, float dv) = FloorOffset(hash);
            if (OnLedgeWall(u, v, du, dv) || NearCliff(u, v, height, 3))
            {
                return;
            }

            bool patch = layer.PatchSalt != 0
                && Hash(new Int3(source.X / FloorPatchCell, source.Y, source.Z / FloorPatchCell), layer.PatchSalt) % 100 < FloorPatchPercent;
            int roll = hash % 1000;
            int edge = 0;
            foreach (FloorProp prop in layer.Props)
            {
                edge += patch ? prop.PatchPermille : prop.Permille;
                if (roll < edge)
                {
                    prop.Build(this, builder, u, v, height, hash);
                    return;
                }
            }
        }
    }
}
