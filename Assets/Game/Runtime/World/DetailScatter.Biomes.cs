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
        private const int SaltLargeGrove = 113;

        // PROVISIONAL(확정 아님): 큰 오브젝트 군락의 크기(칸)·문턱(1/1000)·안쪽 배율·바깥 나눗수.
        private const int LargeGrovePeriod = 14;
        private const int LargeGroveThreshold = 600;
        private const int LargeGroveBoost = 4;
        private const int LargeGroveThin = 3;

        // 군계 × 계열(Grass, Flower, Fungus, Ground)의 한 열 확률(1/1000). 장식 무리 패치 안에서는 3.3배, 밖에서는 0.3배로 몰린다.
        private static readonly int[][] PropPermille =
        {
            new[] { 80, 50, 6, 10 },   // 초원
            new[] { 50, 20, 25, 30 },  // 숲
            new[] { 68, 24, 20, 56 },  // 설원 (군계 밀도 2026-12-14 2차: 숲에 가깝게)
            new[] { 56, 56, 36, 26 },  // 빙판
            new[] { 62, 26, 50, 62 },  // 화산
            new[] { 108, 72, 24, 54 },  // 호수
            new[] { 58, 30, 22, 58 },  // 사막
            new[] { 62, 28, 26, 62 },  // 수정
            new[] { 42, 28, 90, 54 },  // 버섯 숲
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

            // 굴림(0..999)에 100 을 곱해 계열별 군집 밀도(%)와 같은 단위로 비교한다. 계열마다 군집이 따로 있어 같은 자리에 몰리지 않는다.
            int roll = (Hash(source.X, source.Y, source.Z, SaltProp) % 1000) * 100;
            int[] table = PropPermille[(int)biome];
            int accumulated = 0;
            for (int series = 0; series < table.Length; series++)
            {
                accumulated += table[series] * SeriesDensityPercent(source, (PropSeries)(series + 1));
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
                    chance = inGrove ? 84 : 62; // PROVISIONAL(확정 아님): 군락 밖 36 -> 62 (숲 퀄리티 업 2026-12-20, 군락 밖이 휑하다는 평가)
                    break;
                case BiomeKind.Grass:
                    chance = zone == SurfaceZone.Plain ? 5 : 0;
                    break;
                case BiomeKind.Lake:
                    chance = zone == SurfaceZone.Shore ? 12 : 0;
                    break;
                case BiomeKind.Snow:
                    chance = zone == SurfaceZone.PackedSnow || zone == SurfaceZone.DeepSnow ? 16 : 0;
                    break;
                case BiomeKind.Ice:
                    chance = zone == SurfaceZone.SmoothIce ? 7 : 0;
                    break;
                case BiomeKind.Volcano:
                    chance = zone == SurfaceZone.Basalt ? 11 : 0;
                    break;
                case BiomeKind.Desert:
                    chance = zone == SurfaceZone.DuneWindward || zone == SurfaceZone.DuneSlip ? 4 : 0;
                    break;
                case BiomeKind.Crystal:
                    chance = zone == SurfaceZone.HostRock || zone == SurfaceZone.CrystalVein ? 12 : 0;
                    break;
                case BiomeKind.Mushroom:
                    chance = zone == SurfaceZone.MyceliumFloor ? 18 : 0;
                    break;
                default:
                    return TreeKind.None;
            }

            // 숲이 아닌 군계도 큰 오브젝트가 군락으로 몰려 선다(배경 품질 2026-12-14): 군락 안은 4배, 밖은 1/3.
            // 면 전체에 고르게 흩어지면 빈 공터처럼 보인다(디렉터 평가 2026-12-11).
            if (biome != BiomeKind.Forest && chance > 0)
            {
                bool inGrove = SmoothNoise1000(source, LargeGrovePeriod, SaltLargeGrove) >= LargeGroveThreshold;
                chance = inGrove ? chance * LargeGroveBoost : chance / LargeGroveThin;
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
