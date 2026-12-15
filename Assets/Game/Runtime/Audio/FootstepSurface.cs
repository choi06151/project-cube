using CUBE.World;

namespace CUBE.Audio
{
    /// <summary>
    /// 밟고 있는 지표 구역 → 발소리 재질. 이름 있는 구역은 구역이 정하고, 기본 바닥(<see cref="SurfaceZone.Plain"/>)은 군계가 정한다.
    /// PROVISIONAL(확정 아님): 대응표는 2026-12-15 시험값. 목록은 <c>production/audio-manifest.md</c>.
    /// </summary>
    public static class FootstepSurface
    {
        /// <summary><paramref name="biome"/> 군계의 <paramref name="zone"/> 구역을 밟을 때 나는 재질.</summary>
        public static FootstepMaterial Of(BiomeKind biome, SurfaceZone zone)
        {
            switch (zone)
            {
                case SurfaceZone.CartPath:
                case SurfaceZone.Shore:
                    return FootstepMaterial.Dirt;
                case SurfaceZone.Grove:
                case SurfaceZone.Clearing:
                    return FootstepMaterial.Leaves;
                case SurfaceZone.PackedSnow:
                case SurfaceZone.DeepSnow:
                case SurfaceZone.FrostRim:
                    return FootstepMaterial.Snow;
                case SurfaceZone.SmoothIce:
                    return FootstepMaterial.Ice;
                case SurfaceZone.Crevasse:
                case SurfaceZone.ShallowWater:
                case SurfaceZone.DeepWater:
                    return FootstepMaterial.Water;
                case SurfaceZone.Basalt:
                case SurfaceZone.LavaGroove:
                case SurfaceZone.Sandstone:
                case SurfaceZone.HostRock:
                    return FootstepMaterial.Stone;
                case SurfaceZone.DuneWindward:
                case SurfaceZone.DuneSlip:
                    return FootstepMaterial.Sand;
                case SurfaceZone.CrystalVein:
                    return FootstepMaterial.Crystal;
                case SurfaceZone.MyceliumFloor:
                case SurfaceZone.CapShelf:
                    return FootstepMaterial.Mycelium;
                default:
                    return OfBiome(biome);
            }
        }

        private static FootstepMaterial OfBiome(BiomeKind biome)
        {
            switch (biome)
            {
                case BiomeKind.Forest:
                    return FootstepMaterial.Leaves;
                case BiomeKind.Snow:
                    return FootstepMaterial.Snow;
                case BiomeKind.Ice:
                    return FootstepMaterial.Ice;
                case BiomeKind.Volcano:
                    return FootstepMaterial.Stone;
                case BiomeKind.Lake:
                    return FootstepMaterial.Dirt;
                case BiomeKind.Desert:
                    return FootstepMaterial.Sand;
                case BiomeKind.Crystal:
                    return FootstepMaterial.Crystal;
                case BiomeKind.Mushroom:
                    return FootstepMaterial.Mycelium;
                default:
                    return FootstepMaterial.Grass;
            }
        }
    }
}
