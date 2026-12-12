using System;

namespace CUBE.World
{
    /// <summary>
    /// 확대 화면의 군계 전용 대형 오브젝트·소품 배치(순수 계산). 초원 나무·풀·꽃을 색만 바꿔 쓰지 않고,
    /// 군계(<see cref="BiomeKind"/>)와 지표 구역(<see cref="SurfaceZone"/>)을 읽어 그 군계 전용 종류만 놓는다.
    /// 금지: 설원·화산·수정·사막 버섯 없음 / 화산·수정 일반 풀·꽃 없음 / 수정·빙판 수목 없음 /
    /// 수레길·깊은 물·물틈·용암 홈 위에는 육상 식생 없음. PROVISIONAL(확정 아님): 모든 확률은 시험값이다.
    /// </summary>
    public sealed partial class DetailScatter
    {
        private const int SaltProp = 111;
        private const int SaltPropPick = 112;

        // 군계 × 계열(Grass, Flower, Fungus, Ground)의 한 열 확률(1/1000). 장식 무리 패치 안에서는 3.3배, 밖에서는 0.3배로 몰린다.
        private static readonly int[][] PropPermille =
        {
            new[] { 80, 50, 6, 10 },   // 초원
            new[] { 50, 20, 25, 30 },  // 숲
            new[] { 30, 10, 8, 25 },   // 설원
            new[] { 25, 25, 15, 10 },  // 빙판
            new[] { 30, 12, 25, 30 },  // 화산
            new[] { 60, 40, 12, 30 },  // 호수
            new[] { 25, 14, 10, 25 },  // 사막
            new[] { 30, 14, 12, 30 },  // 수정
            new[] { 30, 20, 70, 40 },  // 버섯 숲
        };

        private static readonly BiomeProp[][][] PropVariants =
        {
            new[] { new[] { BiomeProp.MeadowTuft }, new[] { BiomeProp.MeadowFlower }, new[] { BiomeProp.MeadowMushroom }, new[] { BiomeProp.MeadowStepStone } },
            new[] { new[] { BiomeProp.ForestFern }, new[] { BiomeProp.ForestBerry }, new[] { BiomeProp.ForestBracket }, new[] { BiomeProp.ForestLeafPile } },
            new[] { new[] { BiomeProp.SnowReed }, new[] { BiomeProp.SnowDrop }, new[] { BiomeProp.SnowLichen }, new[] { BiomeProp.SnowBall } },
            new[] { new[] { BiomeProp.IceFrostFlower }, new[] { BiomeProp.IceShard }, new[] { BiomeProp.IceCrack }, new[] { BiomeProp.PolarKelp } },
            new[] { new[] { BiomeProp.VolcanoFireMoss }, new[] { BiomeProp.VolcanoSulfur }, new[] { BiomeProp.VolcanoObsidian }, new[] { BiomeProp.VolcanoAsh } },
            new[] { new[] { BiomeProp.LakeReed }, new[] { BiomeProp.LakeLily }, new[] { BiomeProp.LakeMossShroom }, new[] { BiomeProp.LakePebble } },
            new[] { new[] { BiomeProp.DesertAgave }, new[] { BiomeProp.DesertBarrel }, new[] { BiomeProp.DesertTumbleweed }, new[] { BiomeProp.DesertBone } },
            new[] { new[] { BiomeProp.CrystalSprout }, new[] { BiomeProp.CrystalBell }, new[] { BiomeProp.CrystalLichen }, new[] { BiomeProp.CrystalShard } },
            new[]
            {
                new[] { BiomeProp.MushroomSporeMoss },
                new[] { BiomeProp.MushroomLaceFlower },
                new[] { BiomeProp.MushroomRedAmanita, BiomeProp.MushroomPuffball, BiomeProp.MushroomGlow, BiomeProp.MushroomChanterelle },
                new[] { BiomeProp.MushroomVein, BiomeProp.MushroomBark },
            },
        };

        /// <summary>
        /// 한 열 바닥의 군계 전용 소품. 그 군계 전용 소품만 반환하고, 수레길·깊은 물·물틈·용암 홈 등에는 놓지 않는다.
        /// </summary>
        public BiomeProp PropAt(Int3 source, BiomeKind biome, SurfaceZone zone)
        {
            if (!PropZoneOpen(biome, zone))
            {
                return BiomeProp.None;
            }

            int roll = Hash(source.X, source.Y, source.Z, SaltProp) % 1000;
            roll = InCluster(source) ? roll * 10 / 33 : roll * 10 / 3;
            int[] table = PropPermille[(int)biome];
            int accumulated = 0;
            for (int series = 0; series < table.Length; series++)
            {
                accumulated += table[series];
                if (roll >= accumulated)
                {
                    continue;
                }

                BiomeProp[] variants = PropVariants[(int)biome][series];
                BiomeProp prop = variants[Hash(source.X, source.Y, source.Z, SaltPropPick) % variants.Length];
                return PropAllowedOn(prop, biome, zone) ? prop : BiomeProp.None;
            }

            return BiomeProp.None;
        }

        // 구역 자체가 육상 식생을 받는가. 수레길·깊은 물·물틈·용암 홈·갓 선반은 받지 않는다.
        private static bool PropZoneOpen(BiomeKind biome, SurfaceZone zone)
        {
            switch (biome)
            {
                case BiomeKind.Grass: return zone == SurfaceZone.Plain;
                case BiomeKind.Forest: return zone == SurfaceZone.Grove || zone == SurfaceZone.Clearing;
                case BiomeKind.Snow: return zone == SurfaceZone.PackedSnow || zone == SurfaceZone.DeepSnow;
                case BiomeKind.Ice: return zone == SurfaceZone.SmoothIce || zone == SurfaceZone.FrostRim;
                case BiomeKind.Volcano: return zone == SurfaceZone.Basalt;
                case BiomeKind.Lake: return zone == SurfaceZone.Shore || zone == SurfaceZone.ShallowWater;
                case BiomeKind.Desert: return zone == SurfaceZone.DuneWindward || zone == SurfaceZone.DuneSlip || zone == SurfaceZone.Sandstone;
                case BiomeKind.Crystal: return zone == SurfaceZone.HostRock || zone == SurfaceZone.CrystalVein;
                case BiomeKind.Mushroom: return zone == SurfaceZone.MyceliumFloor;
                default: return false;
            }
        }

        // 구역이 열려 있어도 소품마다 설 수 있는 곳이 따로 있다(해초는 물틈 가장자리, 얕은 여울엔 갈대·수련만, 사암 위엔 뼈·조각만).
        private static bool PropAllowedOn(BiomeProp prop, BiomeKind biome, SurfaceZone zone)
        {
            switch (biome)
            {
                case BiomeKind.Ice:
                    return zone == SurfaceZone.FrostRim ? prop == BiomeProp.PolarKelp : prop != BiomeProp.PolarKelp;
                case BiomeKind.Lake:
                    return zone != SurfaceZone.ShallowWater || prop == BiomeProp.LakeReed || prop == BiomeProp.LakeLily;
                case BiomeKind.Desert:
                    return zone != SurfaceZone.Sandstone || prop == BiomeProp.DesertBone || prop == BiomeProp.DesertRock;
                default:
                    return true;
            }
        }

        /// <summary>
        /// 나무 자리 후보 열에 서는 군계 전용 대형 오브젝트. 숲·초원은 수관 나무, 설원은 눈 모자 침엽수, 호수는 수양버들,
        /// 사막은 기둥선인장, 화산은 흑요석 기둥·탄화 고사목, 수정은 수정 스파이어, 빙판은 유빙 갈빗대, 버섯 숲은 거대 우산버섯이다.
        /// </summary>
        public TreeKind TreeAt(Int3 source, BiomeKind biome, SurfaceZone zone)
        {
            int chance;
            switch (biome)
            {
                case BiomeKind.Forest:
                    if (zone == SurfaceZone.Clearing || IsForestClearing(source))
                    {
                        return TreeKind.None;
                    }

                    bool inGrove = SmoothNoise1000(source, ForestGrovePeriod, SaltForestGrove) >= ForestGroveThreshold;
                    chance = inGrove ? 84 : 36;
                    break;
                case BiomeKind.Grass:
                    chance = zone == SurfaceZone.Plain ? 5 : 0;
                    break;
                case BiomeKind.Lake:
                    chance = zone == SurfaceZone.Shore ? 7 : 0;
                    break;
                case BiomeKind.Snow:
                    chance = zone == SurfaceZone.PackedSnow || zone == SurfaceZone.DeepSnow ? 9 : 0;
                    break;
                case BiomeKind.Ice:
                    chance = zone == SurfaceZone.SmoothIce ? 3 : 0;
                    break;
                case BiomeKind.Volcano:
                    chance = zone == SurfaceZone.Basalt ? 5 : 0;
                    break;
                case BiomeKind.Desert:
                    chance = zone == SurfaceZone.DuneWindward || zone == SurfaceZone.DuneSlip ? 3 : 0;
                    break;
                case BiomeKind.Crystal:
                    chance = zone == SurfaceZone.HostRock || zone == SurfaceZone.CrystalVein ? 6 : 0;
                    break;
                case BiomeKind.Mushroom:
                    chance = zone == SurfaceZone.MyceliumFloor ? 18 : 0;
                    break;
                default:
                    return TreeKind.None;
            }

            if (chance == 0 || Hash(source.X, source.Y, source.Z, SaltTree) % 100 >= chance)
            {
                return TreeKind.None;
            }

            int roll = Hash(source.X, source.Y, source.Z, SaltTreeKind) % 100;
            switch (biome)
            {
                case BiomeKind.Forest: return roll < 55 ? TreeKind.Round : TreeKind.Tall;
                case BiomeKind.Snow: return TreeKind.Pine;
                case BiomeKind.Ice: return TreeKind.IceRib;
                case BiomeKind.Volcano: return roll < 50 ? TreeKind.ObsidianPillar : TreeKind.CharredSnag;
                case BiomeKind.Lake: return TreeKind.Willow;
                case BiomeKind.Desert: return TreeKind.Saguaro;
                case BiomeKind.Crystal: return TreeKind.CrystalSpire;
                case BiomeKind.Mushroom: return TreeKind.GiantMushroom;
                default: return TreeKind.Round;
            }
        }
    }
}
