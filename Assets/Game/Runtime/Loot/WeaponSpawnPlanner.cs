using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.World;

namespace CUBE.Loot
{
    /// <summary>월드 바닥에 놓일 주무기 1개 배치 정보.</summary>
    public readonly struct WeaponSpawnSpot
    {
        public WeaponSpawnSpot(string id, Int3 sourceCell, string weaponId, int slotId)
        {
            Id = id;
            SourceCell = sourceCell;
            WeaponId = weaponId;
            SlotId = slotId;
        }

        public string Id { get; }

        public Int3 SourceCell { get; }

        public string WeaponId { get; }

        public int SlotId { get; }
    }

    /// <summary>
    /// 시드 기반으로 26개 바깥 슬롯 지상에 주무기(공용 9종 + 해당 슬롯 군계 5종, 등급이 높을수록 드물게)를 결정 배치한다.
    /// </summary>
    public static class WeaponSpawnPlanner
    {
        // PROVISIONAL(확정 아님): 슬롯당 무기 배치 개수(2개)와 후보 탐색 시도 횟수.
        private const int WeaponsPerSlot = 2;
        private const int SurfaceAttempts = 50;
        private const int EdgeMargin = 4;

        public static IReadOnlyList<WeaponSpawnSpot> Plan(TerrainField terrain, BiomeMap biomes)
        {
            if (terrain == null)
            {
                throw new ArgumentNullException(nameof(terrain));
            }

            var spots = new List<WeaponSpawnSpot>();
            int size = terrain.SlotSize;
            for (int id = 0; id < CubePlacement.SlotCount; id++)
            {
                if (id == CubePlacement.CoreSlotId)
                {
                    continue;
                }

                Int3 origin = CubePlacement.OriginalPositionOf(id);
                var random = new LootRandom(terrain.Seed, $"weapon-slot-{id}", 7);

                for (int k = 0; k < WeaponsPerSlot; k++)
                {
                    if (TryFindSurface(terrain, origin, size, ref random, out Int3 cell))
                    {
                        // 무기 풀은 놓인 칸이 속한 슬롯(노출 면)의 군계를 따른다.
                        string biomeId = biomes != null ? BiomeMap.IdOf(terrain.BiomeAt(cell, biomes)) : "grass";
                        List<Weapon> pool = WeaponCatalog.PoolForBiome(biomeId);
                        Weapon chosen = WeaponSpawnWeights.Pick(pool, random.Next(WeaponSpawnWeights.Total(pool)));
                        spots.Add(new WeaponSpawnSpot($"wpn-{id}-{k}", cell, chosen.Id, id));
                    }
                }
            }

            return spots;
        }

        private static bool TryFindSurface(TerrainField terrain, Int3 origin, int size, ref LootRandom random, out Int3 stand)
        {
            stand = default;
            int min = Math.Min(EdgeMargin, size / 4);
            int span = Math.Max(1, size - (min * 2));
            for (int attempt = 0; attempt < SurfaceAttempts; attempt++)
            {
                int lx = min + random.Next(span);
                int lz = min + random.Next(span);
                int wx = (origin.X * size) + lx;
                int wz = (origin.Z * size) + lz;
                int yStart = Math.Min(terrain.WorldSize - 1, ((origin.Y + 1) * size) - 1);
                int yEnd = origin.Y * size;
                for (int wy = yStart; wy > yEnd; wy--)
                {
                    var cell = new Int3(wx, wy, wz);
                    var below = new Int3(wx, wy - 1, wz);
                    if (!terrain.IsSolid(cell) && terrain.IsSolid(below))
                    {
                        stand = cell;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
