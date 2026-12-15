using System;

namespace CUBE.World
{
    /// <summary>
    /// 지형 자리(<see cref="CoverPlace"/>)를 읽는 식생 배치(호수·빙판·설원·사막·화산·수정·초원·숲·버섯). 한 자리 안에서도 부드러운 노이즈로 무리와 빈틈을 나눠
    /// 물가·턱을 따라 빽빽한 구간과 드나드는 구간이 번갈아 나온다. PROVISIONAL(확정 아님): 모든 확률·주기는 시험값이다.
    /// </summary>
    public sealed partial class DetailScatter
    {
        private const int SaltCoverPatch = 121;
        private const int SaltCoverSpot = 122;
        private const int SaltCoverPick = 123;
        private const int SaltCoverGrove = 124;
        private const int SaltIceRidge = 125;
        private const int SaltTone = 126;
        private const int SaltToneEdge = 127;
        private const int SaltToneLine = 128;
        private const int SaltToneBreak = 129;
        private const int SaltWind = 130;
        private const int SaltPickDrift = 126;
        private const int PickDriftPeriod = 8;

        // 초원 나무 무리: 무리 안은 촘촘히, 밖은 아주 드문 외딴 나무만(1/1000).
        private const int GrassGrovePermille = 150;
        private const int GrassLoneTreePermille = 3;

        // 무리 노이즈의 주기(칸)와 문턱(0..999). 값이 문턱을 넘는 곳만 무리다.
        private const int EdgePatchPeriod = 15;
        private const int EdgePatchThreshold = 490;
        private const int OpenPatchPeriod = 22;
        private const int OpenPatchThreshold = 690;
        private const int GrovePeriod = 26;
        private const int GroveThreshold = 540;

        // 설원 숲은 더 크게 뭉치고 그만큼 넓은 빈 눈밭을 남긴다.
        private const int SnowForestPeriod = 38;
        private const int SnowForestThreshold = 590;

        // 얼음 능선: 큰 노이즈의 가운데 값이 지나는 구불구불한 선. 판끼리 밀려 솟은 얼음이 너른 얼음판을 가로지르고, 무리 노이즈가 끊어 길을 낸다.
        private const int IceRidgePeriod = 44;
        private const int IceRidgeHalfWidth = 18;
        private const int IceRidgeGapPermille = 150;

        // 바닥 무늬: 얼룩·이음 금·물결의 주기(칸)와 폭(노이즈 값). 물 깊이는 수심 × 100 이다.
        private const int TonePeriod = 20;
        private const int ToneEdgePeriod = 5;
        private const int SeamPeriod = 34;
        private const int SeamHalfWidth = 9;
        private const int RipplePeriod = 13;
        private const int RippleHalfWidth = 20;
        private const int RippleBreakPeriod = 7;
        private const int RippleBreakThreshold = 560;
        private const int WaterShelfDepth = 440;
        private const int WaterAbyssDepth = 700;

        // 바람 결: 큰 노이즈에서 결을 뽑는 간격과 폭(노이즈 값). 값이 클수록 드물고 굵다.
        private const int WindPeriod = 40;
        private const int WindHalfWidth = 15;
        private const int WindBreakPeriod = 17;
        private const int SnowWindSpacing = 120;
        private const int SnowWindBreak = 520;
        private const int SandWindSpacing = 76;
        private const int SandWindBreak = 470;

        /// <summary>
        /// 지형 자리까지 읽는 소품 배치. 호수·빙판·설원·사막·화산·수정은 자리마다 다른 종류를 무리 지어 놓고, 나머지 군계는 자리를 읽지 않는
        /// <see cref="PropAt(Int3, BiomeKind, SurfaceZone)"/> 와 같다.
        /// </summary>
        public BiomeProp PropAt(Int3 source, BiomeKind biome, SurfaceZone zone, CoverPlace place)
        {
            if (!ReadsCover(biome))
            {
                return PropAt(source, biome, zone);
            }

            if (biome == BiomeKind.Grass || biome == BiomeKind.Forest)
            {
                return PondSideCoverAt(source, biome, zone, place);
            }

            if (biome == BiomeKind.Mushroom && zone == SurfaceZone.CapShelf)
            {
                return CapShelfCoverAt(source);
            }

            bool deep = place == CoverPlace.DeepEdge || place == CoverPlace.OpenWater;
            if (place == CoverPlace.None || (!deep && !PropZoneOpen(biome, zone)))
            {
                return BiomeProp.None;
            }

            bool ridge = biome == BiomeKind.Ice && place == CoverPlace.Open && IsIceRidge(source);
            if (ridge)
            {
                place = CoverPlace.LedgeFoot;
            }

            bool open = place == CoverPlace.Open || place == CoverPlace.OpenWater;
            bool patch = SmoothNoise1000(source, open ? OpenPatchPeriod : EdgePatchPeriod, SaltCoverPatch) >= (open ? OpenPatchThreshold : EdgePatchThreshold);
            int spot = Hash(source.X, source.Y, source.Z, SaltCoverSpot) % 1000;
            if (spot >= (ridge && !patch ? IceRidgeGapPermille : CoverPermille(biome, place, patch)))
            {
                return BiomeProp.None;
            }

            int pick = Hash(source.X, source.Y, source.Z, SaltCoverPick) % 100;
            if (deep)
            {
                return pick < (place == CoverPlace.DeepEdge ? 88 : 62) ? BiomeProp.LakeLily : BiomeProp.LakeRock;
            }

            BiomeProp prop = biome switch
            {
                BiomeKind.Lake => LakeCover(place, pick),
                BiomeKind.Ice => IceCover(place, pick),
                BiomeKind.Snow => SnowCover(place, pick),
                BiomeKind.Volcano => VolcanoCover(place, pick),
                BiomeKind.Crystal => CrystalCover(place, pick),
                BiomeKind.Mushroom => MushroomCover(place, pick),
                _ => zone == SurfaceZone.Sandstone ? (pick < 62 ? BiomeProp.DesertRock : BiomeProp.DesertBone) : DesertCover(place, pick),
            };
            return PropAllowedOn(prop, biome, zone) ? prop : BiomeProp.None;
        }

        /// <summary>지형 자리까지 읽는 대형 오브젝트 배치. 수양버들은 둑에, 유빙 갈빗대는 턱 위·발치에, 침엽수·선인장은 무리 지어, 사암 기둥은 벽 곁에,
        /// 흑요석 기둥은 용암 곁·턱에, 고사목은 불탄 숲 자리에, 수정 스파이어는 광맥에 선다.</summary>
        public TreeKind TreeAt(Int3 source, BiomeKind biome, SurfaceZone zone, CoverPlace place)
        {
            if (!ReadsCover(biome))
            {
                return TreeAt(source, biome, zone);
            }

            bool grove = SmoothNoise1000(source, GrovePeriod, SaltCoverGrove) >= GroveThreshold;
            if (biome == BiomeKind.Snow || biome == BiomeKind.Desert)
            {
                return DryLandTreeAt(source, biome, zone, place, grove);
            }

            if (biome == BiomeKind.Volcano || biome == BiomeKind.Crystal)
            {
                return MineralTreeAt(source, biome, zone, place, grove);
            }

            if (biome == BiomeKind.Grass || biome == BiomeKind.Forest || biome == BiomeKind.Mushroom)
            {
                return GreenTreeAt(source, biome, zone, place, grove);
            }

            int chance;
            switch (place)
            {
                case CoverPlace.Bank: chance = grove ? 18 : 3; break;
                case CoverPlace.LedgeTop: chance = grove ? 30 : 2; break;
                case CoverPlace.LedgeFoot: chance = grove ? 14 : 1; break;
                case CoverPlace.Open: chance = biome == BiomeKind.Lake ? (grove ? 4 : 1) : IsIceRidge(source) ? (grove ? 30 : 12) : 0; break;
                default: return TreeKind.None;
            }

            if (Hash(source.X, source.Y, source.Z, SaltTree) % 100 >= chance)
            {
                return TreeKind.None;
            }

            return biome == BiomeKind.Lake ? TreeKind.Willow : TreeKind.IceRib;
        }

        // 자리를 읽는 군계인가. 나머지는 구역만 읽는 예전 배치를 쓴다.
        private static bool ReadsCover(BiomeKind biome)
        {
            return biome >= BiomeKind.Grass && biome <= BiomeKind.Mushroom;
        }

        // 초원·숲: 연못 둘레는 갈대·수련, 그 밖은 군계 고유 배치. 초원 풀밭은 장소 규칙(§59)이 이미 나눴으므로 그대로 두고,
        // 숲 바닥은 무리 노이즈로 묶어 고사리·열매 덤불 무리와 빈 바닥이 번갈아 나오게 한다.
        private BiomeProp PondSideCoverAt(Int3 source, BiomeKind biome, SurfaceZone zone, CoverPlace place)
        {
            bool pondSide = place == CoverPlace.Waterline || place == CoverPlace.Shallows || place == CoverPlace.Beach || place == CoverPlace.Bank;
            if (!pondSide)
            {
                if (biome == BiomeKind.Grass || !PropZoneOpen(biome, zone))
                {
                    return PropAt(source, biome, zone);
                }

                bool clump = SmoothNoise1000(source, OpenPatchPeriod, SaltCoverPatch) >= OpenPatchThreshold;
                int roll = Hash(source.X, source.Y, source.Z, SaltCoverSpot) % 1000;
                if (roll >= (clump ? 560 : 22))
                {
                    return BiomeProp.None;
                }

                int forestPick = DriftedPick(source, Hash(source.X, source.Y, source.Z, SaltCoverPick) % 100);
                return forestPick < 46 ? BiomeProp.ForestFern : forestPick < 66 ? BiomeProp.ForestBerry : forestPick < 84 ? BiomeProp.ForestLeafPile : BiomeProp.ForestBracket;
            }

            bool water = place == CoverPlace.Waterline || place == CoverPlace.Shallows;
            if (!water && !PropZoneOpen(biome, zone))
            {
                return BiomeProp.None;
            }

            bool patch = SmoothNoise1000(source, EdgePatchPeriod, SaltCoverPatch) >= EdgePatchThreshold;
            int chance = place switch
            {
                CoverPlace.Waterline => patch ? 900 : 420,
                CoverPlace.Shallows => patch ? 300 : 60,
                CoverPlace.Beach => patch ? 420 : 80,
                _ => patch ? 380 : 60,
            };
            if (Hash(source.X, source.Y, source.Z, SaltCoverSpot) % 1000 >= chance)
            {
                return BiomeProp.None;
            }

            int pick = Hash(source.X, source.Y, source.Z, SaltCoverPick) % 100;
            if (place != CoverPlace.Waterline && place != CoverPlace.Shallows)
            {
                pick = DriftedPick(source, pick);
            }

            bool grass = biome == BiomeKind.Grass;
            switch (place)
            {
                case CoverPlace.Waterline: return pick < 80 ? BiomeProp.PondReed : BiomeProp.PondLily;
                case CoverPlace.Shallows: return pick < 85 ? BiomeProp.PondLily : BiomeProp.PondReed;
                case CoverPlace.Beach:
                    return pick < 45 ? BiomeProp.PondReed : grass ? (pick < 80 ? BiomeProp.MeadowTuft : BiomeProp.MeadowFlower) : (pick < 80 ? BiomeProp.ForestFern : BiomeProp.ForestBerry);
                default:
                    return grass ? (pick < 50 ? BiomeProp.MeadowTuft : pick < 85 ? BiomeProp.MeadowFlower : BiomeProp.PondReed)
                        : (pick < 50 ? BiomeProp.ForestFern : pick < 80 ? BiomeProp.ForestBerry : BiomeProp.ForestBracket);
            }
        }

        // 종류 고르기(0~99)를 큰 덩어리마다 밀어 한 덩어리 안에서는 같은 종류가 우세하게 한다(고사리밭·열매 덤불밭 등). 전체 비율은 그대로다.
        // PROVISIONAL(확정 아님): 덩어리 크기는 시험값이다.
        private int DriftedPick(Int3 source, int pick)
        {
            int shift = SmoothNoise1000(source, PickDriftPeriod, SaltPickDrift) / 10;
            return (pick + shift) % 100;
        }

        // 버섯 갓 선반은 오르는 발판이라 분홍 갓 색은 그대로 두고, 갓에 붙은 흰 혹과 드문 빛버섯만 무리 지어 얹는다.
        private BiomeProp CapShelfCoverAt(Int3 source)
        {
            bool patch = SmoothNoise1000(source, EdgePatchPeriod, SaltCoverPatch) >= EdgePatchThreshold;
            if (Hash(source.X, source.Y, source.Z, SaltCoverSpot) % 1000 >= (patch ? 150 : 20))
            {
                return BiomeProp.None;
            }

            int pick = Hash(source.X, source.Y, source.Z, SaltCoverPick) % 100;
            return pick < 78 ? BiomeProp.MushroomCapWart : pick < 90 ? BiomeProp.MushroomGlow : BiomeProp.MushroomPuffball;
        }

        // 초원: 나무 무리와 트인 풀밭. 숲: 예전 숲 밀도 그대로. 버섯 숲: 거대 우산버섯이 턱 발치에 몰린다. 셋 다 물·물가·갓 위에는 세우지 않는다.
        private TreeKind GreenTreeAt(Int3 source, BiomeKind biome, SurfaceZone zone, CoverPlace place, bool grove)
        {
            if (place == CoverPlace.None || place == CoverPlace.Waterline || place == CoverPlace.Shallows || place == CoverPlace.Beach)
            {
                return TreeKind.None;
            }

            if (biome == BiomeKind.Forest)
            {
                return TreeAt(source, biome, zone);
            }

            if (biome == BiomeKind.Grass)
            {
                // 설원 숲과 같은 큰 무리 노이즈라 나무 무리 사이로 넓은 풀밭이 남는다.
                bool stand = SmoothNoise1000(source, SnowForestPeriod, SaltCoverGrove) >= SnowForestThreshold;
                int roll = Hash(source.X, source.Y, source.Z, SaltTree) % 1000;
                return zone == SurfaceZone.Plain && roll < (stand ? GrassGrovePermille : GrassLoneTreePermille) ? TreeKind.Round : TreeKind.None;
            }

            if (zone != SurfaceZone.MyceliumFloor)
            {
                return TreeKind.None;
            }

            int chance = place switch
            {
                CoverPlace.LedgeFoot => grove ? 85 : 50,
                CoverPlace.LedgeTop => grove ? 20 : 6,
                _ => grove ? 30 : 8,
            };
            return Hash(source.X, source.Y, source.Z, SaltTree) % 100 < chance ? TreeKind.GiantMushroom : TreeKind.None;
        }

        // 설원 침엽수는 숲과 빈 눈밭으로 갈리고, 사막은 모래 위 선인장 무리와 벽 곁 사암 기둥으로 갈린다.
        private TreeKind DryLandTreeAt(Int3 source, BiomeKind biome, SurfaceZone zone, CoverPlace place, bool grove)
        {
            int roll = Hash(source.X, source.Y, source.Z, SaltTree) % 100;
            if (biome == BiomeKind.Snow)
            {
                bool forest = SmoothNoise1000(source, SnowForestPeriod, SaltCoverGrove) >= SnowForestThreshold;
                return roll < (forest ? 27 : 1) ? TreeKind.Pine : TreeKind.None;
            }

            if (place == CoverPlace.LedgeFoot || place == CoverPlace.LedgeTop)
            {
                return roll < (grove ? 20 : 5) ? TreeKind.SandstonePillar : TreeKind.None;
            }

            return zone != SurfaceZone.Sandstone && roll < (grove ? 9 : 1) ? TreeKind.Saguaro : TreeKind.None;
        }

        // 화산: 용암 곁과 턱의 흑요석 기둥, 너른 바닥의 불탄 숲. 수정: 광맥 위·발치의 스파이어 무리.
        private TreeKind MineralTreeAt(Int3 source, BiomeKind biome, SurfaceZone zone, CoverPlace place, bool grove)
        {
            if (place == CoverPlace.None || !PropZoneOpen(biome, zone))
            {
                return TreeKind.None;
            }

            int roll = Hash(source.X, source.Y, source.Z, SaltTree) % 100;
            if (biome == BiomeKind.Volcano)
            {
                if (place == CoverPlace.Open)
                {
                    return roll < (grove ? 9 : 1) ? TreeKind.CharredSnag : TreeKind.None;
                }

                return roll < (place == CoverPlace.LavaRim ? (grove ? 28 : 7) : grove ? 16 : 3) ? TreeKind.ObsidianPillar : TreeKind.None;
            }

            int chance = place switch
            {
                CoverPlace.VeinTop => grove ? 26 : 5,
                CoverPlace.VeinRim => grove ? 22 : 4,
                CoverPlace.Open => grove ? 5 : 1,
                _ => grove ? 10 : 1,
            };
            return roll < chance ? TreeKind.CrystalSpire : TreeKind.None;
        }

        /// <summary>넓은 한 색 바닥의 무늬. 매끈한 얼음·깊은 물·깊은 눈·사구 미끄럼면·현무암·모암·초원 풀밭·숲 바닥·균사 바닥만 나누고
        /// 다른 구역은 항상 <see cref="GroundTone.Base"/> 다.</summary>
        public GroundTone GroundToneAt(Int3 source, SurfaceZone zone, int waterDepth)
        {
            if (zone == SurfaceZone.Plain || zone == SurfaceZone.Grove || zone == SurfaceZone.MyceliumFloor)
            {
                int green = PatchToneAt(source);
                return zone switch
                {
                    SurfaceZone.Plain => green >= 570 ? GroundTone.GrassLush : green <= 430 ? GroundTone.GrassDry : GroundTone.Base,
                    SurfaceZone.Grove => green >= 570 ? GroundTone.ForestMoss : green <= 430 ? GroundTone.ForestLitter : GroundTone.Base,
                    _ => green >= 570 ? GroundTone.MyceliumPale : green <= 430 ? GroundTone.MyceliumDark : GroundTone.Base,
                };
            }

            if (zone == SurfaceZone.DeepSnow || zone == SurfaceZone.DuneSlip)
            {
                return WindToneAt(source, zone == SurfaceZone.DeepSnow);
            }

            if (zone == SurfaceZone.Basalt || zone == SurfaceZone.HostRock)
            {
                bool basalt = zone == SurfaceZone.Basalt;
                int patch = PatchToneAt(source);
                return patch >= 570 ? (basalt ? GroundTone.BasaltAsh : GroundTone.HostGravel)
                    : patch <= 430 ? (basalt ? GroundTone.BasaltScorch : GroundTone.HostDark)
                    : GroundTone.Base;
            }

            bool ice = zone == SurfaceZone.SmoothIce;
            if (!ice && zone != SurfaceZone.DeepWater)
            {
                return GroundTone.Base;
            }

            int tone = PatchToneAt(source);
            int line = Math.Abs(SmoothNoise1000(source, ice ? SeamPeriod : RipplePeriod, SaltToneLine) - 500);
            if (ice)
            {
                return line < SeamHalfWidth ? GroundTone.IceSeam
                    : tone >= 560 ? GroundTone.IcePale
                    : tone <= 420 ? GroundTone.IceDeep
                    : GroundTone.Base;
            }

            // 물결은 이어진 등고선으로 보이지 않게 잔 노이즈로 짧게 끊는다.
            if (line < RippleHalfWidth && SmoothNoise1000(source, RippleBreakPeriod, SaltToneBreak) >= RippleBreakThreshold)
            {
                return GroundTone.WaterRipple;
            }

            // 깊이 경계를 얼룩만큼 밀어 물가와 나란한 띠로 굳지 않게 한다.
            int shifted = (waterDepth * 100) + ((tone - 500) * 3 / 4);
            return shifted < WaterShelfDepth ? GroundTone.WaterShelf
                : shifted >= WaterAbyssDepth ? GroundTone.WaterAbyss
                : GroundTone.Base;
        }

        // 큰 얼룩에 잔 노이즈를 더해 경계를 블록 단위로 들쭉날쭉하게 한다.
        private int PatchToneAt(Int3 source)
        {
            return SmoothNoise1000(source, TonePeriod, SaltTone) + ((SmoothNoise1000(source, ToneEdgePeriod, SaltToneEdge) - 500) / 3);
        }

        // 바람이 만든 바닥: 나란한 결과 큰 얼룩.
        private GroundTone WindToneAt(Int3 source, bool snow)
        {
            // 큰 노이즈의 등고선을 일정 간격으로 뽑으면 서로 나란히 휘는 결이 된다.
            int contour = SmoothNoise1000(source, WindPeriod, SaltWind) % (snow ? SnowWindSpacing : SandWindSpacing);
            if (contour < WindHalfWidth && SmoothNoise1000(source, WindBreakPeriod, SaltToneBreak) >= (snow ? SnowWindBreak : SandWindBreak))
            {
                return snow ? GroundTone.SnowRipple : GroundTone.SandRipple;
            }

            int tone = PatchToneAt(source);
            if (snow)
            {
                return tone <= 450 ? GroundTone.SnowHollow : GroundTone.Base;
            }

            return tone >= 560 ? GroundTone.SandPale : tone <= 430 ? GroundTone.SandCoarse : GroundTone.Base;
        }

        // 너른 얼음판을 가로지르는 얼음 능선 위인가.
        private bool IsIceRidge(Int3 source)
        {
            int value = SmoothNoise1000(source, IceRidgePeriod, SaltIceRidge) - 500;
            return value > -IceRidgeHalfWidth && value < IceRidgeHalfWidth;
        }

        // 자리별 한 열 확률(1/1000). patch 는 무리 안인가.
        private static int CoverPermille(BiomeKind biome, CoverPlace place, bool patch)
        {
            switch (place)
            {
                case CoverPlace.Waterline: return patch ? 780 : 30;
                case CoverPlace.Shallows: return patch ? 460 : 12;
                case CoverPlace.Beach: return patch ? 260 : 25;
                case CoverPlace.Bank: return patch ? 520 : 40;
                case CoverPlace.CrackRim: return patch ? 460 : 30;
                case CoverPlace.LedgeFoot: return biome == BiomeKind.Mushroom ? (patch ? 720 : 80) : patch ? 620 : 45;
                case CoverPlace.LedgeTop: return patch ? 220 : 20;
                case CoverPlace.LavaRim: return patch ? 480 : 40;
                case CoverPlace.VeinRim: return patch ? 560 : 45;
                case CoverPlace.VeinTop: return patch ? 420 : 60;
                case CoverPlace.DeepEdge: return patch ? 260 : 12;
                case CoverPlace.OpenWater: return patch ? 150 : 4;
                default:
                    switch (biome)
                    {
                        case BiomeKind.Lake: return patch ? 230 : 45;
                        case BiomeKind.Ice: return patch ? 210 : 38;
                        case BiomeKind.Snow: return patch ? 230 : 40;
                        case BiomeKind.Mushroom: return patch ? 160 : 18;
                        default: return patch ? 240 : 34;
                    }

            }
        }

        private static BiomeProp LakeCover(CoverPlace place, int pick)
        {
            switch (place)
            {
                case CoverPlace.Waterline: return pick < 88 ? BiomeProp.LakeReed : BiomeProp.LakeLily;
                case CoverPlace.Shallows: return pick < 85 ? BiomeProp.LakeLily : BiomeProp.LakeReed;
                case CoverPlace.Beach: return pick < 72 ? BiomeProp.LakePebble : pick < 88 ? BiomeProp.LakeDriftwood : BiomeProp.LakeReed;
                case CoverPlace.Bank:
                    return pick < 38 ? BiomeProp.LakeBush : pick < 72 ? BiomeProp.LakeReed : pick < 88 ? BiomeProp.LakeLily : BiomeProp.LakeMossShroom;
                case CoverPlace.LedgeFoot:
                case CoverPlace.LedgeTop:
                    return pick < 45 ? BiomeProp.LakeBush : pick < 70 ? BiomeProp.LakeMossShroom : BiomeProp.LakePebble;
                default:
                    return pick < 55 ? BiomeProp.LakeReed : pick < 80 ? BiomeProp.LakeLily : pick < 90 ? BiomeProp.LakeMossShroom : BiomeProp.LakePebble;
            }
        }

        private static BiomeProp SnowCover(CoverPlace place, int pick)
        {
            switch (place)
            {
                case CoverPlace.LedgeFoot:
                    return pick < 36 ? BiomeProp.SnowRock : pick < 66 ? BiomeProp.SnowBush : pick < 82 ? BiomeProp.SnowBall : pick < 92 ? BiomeProp.SnowLichen : BiomeProp.SnowReed;
                case CoverPlace.LedgeTop:
                    return pick < 35 ? BiomeProp.SnowRock : pick < 75 ? BiomeProp.SnowReed : BiomeProp.SnowLichen;
                default:
                    return pick < 44 ? BiomeProp.SnowReed : pick < 64 ? BiomeProp.SnowDrop : pick < 80 ? BiomeProp.SnowBush : pick < 92 ? BiomeProp.SnowBall : BiomeProp.SnowLichen;
            }
        }

        private static BiomeProp DesertCover(CoverPlace place, int pick)
        {
            switch (place)
            {
                case CoverPlace.LedgeFoot:
                case CoverPlace.LedgeTop:
                    return pick < 48 ? BiomeProp.DesertRock : pick < 66 ? BiomeProp.DesertAgave : pick < 82 ? BiomeProp.DesertPear : pick < 92 ? BiomeProp.DesertBone : BiomeProp.DesertTumbleweed;
                default:
                    return pick < 44 ? BiomeProp.DesertAgave : pick < 62 ? BiomeProp.DesertPear : pick < 76 ? BiomeProp.DesertBarrel : pick < 88 ? BiomeProp.DesertTumbleweed : BiomeProp.DesertBone;
            }
        }

        // 용암 곁은 유황·불탄 바위, 벽 발치는 낙석, 너른 바닥은 이끼와 재 더미.
        private static BiomeProp VolcanoCover(CoverPlace place, int pick)
        {
            switch (place)
            {
                case CoverPlace.LavaRim:
                    return pick < 34 ? BiomeProp.VolcanoSulfur : pick < 68 ? BiomeProp.VolcanoRock : pick < 90 ? BiomeProp.VolcanoObsidian : BiomeProp.VolcanoAsh;
                case CoverPlace.LedgeFoot:
                case CoverPlace.LedgeTop:
                    return pick < 48 ? BiomeProp.VolcanoRock : pick < 70 ? BiomeProp.VolcanoFireMoss : pick < 86 ? BiomeProp.VolcanoObsidian : BiomeProp.VolcanoAsh;
                default:
                    return pick < 50 ? BiomeProp.VolcanoFireMoss : pick < 80 ? BiomeProp.VolcanoAsh : pick < 93 ? BiomeProp.VolcanoRock : BiomeProp.VolcanoObsidian;
            }
        }

        // 광맥에 가까울수록 결정이 크고 많고, 멀어질수록 이끼와 자갈만 남는다.
        private static BiomeProp CrystalCover(CoverPlace place, int pick)
        {
            switch (place)
            {
                case CoverPlace.VeinTop:
                    return pick < 50 ? BiomeProp.CrystalCluster : pick < 82 ? BiomeProp.CrystalSprout : BiomeProp.CrystalBell;
                case CoverPlace.VeinRim:
                    return pick < 36 ? BiomeProp.CrystalCluster : pick < 62 ? BiomeProp.CrystalRock : pick < 84 ? BiomeProp.CrystalSprout : BiomeProp.CrystalShard;
                case CoverPlace.LedgeFoot:
                case CoverPlace.LedgeTop:
                    return pick < 50 ? BiomeProp.CrystalRock : pick < 72 ? BiomeProp.CrystalLichen : pick < 88 ? BiomeProp.CrystalShard : BiomeProp.CrystalBell;
                default:
                    return pick < 38 ? BiomeProp.CrystalLichen : pick < 68 ? BiomeProp.CrystalBell : pick < 88 ? BiomeProp.CrystalShard : BiomeProp.CrystalSprout;
            }
        }

        // 버섯 숲: 턱 발치에 버섯 무리, 너른 바닥엔 포자 이끼·레이스꽃·균사 줄기.
        private static BiomeProp MushroomCover(CoverPlace place, int pick)
        {
            switch (place)
            {
                case CoverPlace.LedgeFoot:
                case CoverPlace.LedgeTop:
                    return pick < 30 ? BiomeProp.MushroomRedAmanita : pick < 50 ? BiomeProp.MushroomChanterelle : pick < 66 ? BiomeProp.MushroomPuffball
                        : pick < 80 ? BiomeProp.MushroomGlow : pick < 92 ? BiomeProp.MushroomBark : BiomeProp.MushroomSporeMoss;
                default:
                    return pick < 26 ? BiomeProp.MushroomSporeMoss : pick < 42 ? BiomeProp.MushroomLaceFlower : pick < 56 ? BiomeProp.MushroomRedAmanita
                        : pick < 66 ? BiomeProp.MushroomChanterelle : pick < 80 ? BiomeProp.MushroomGlow : pick < 90 ? BiomeProp.MushroomVein : BiomeProp.MushroomPuffball;
            }
        }

        private static BiomeProp IceCover(CoverPlace place, int pick)
        {
            switch (place)
            {
                case CoverPlace.CrackRim: return BiomeProp.PolarKelp;
                case CoverPlace.LedgeFoot: return pick < 46 ? BiomeProp.IceRubble : pick < 92 ? BiomeProp.IceShard : BiomeProp.IceFrostFlower;
                case CoverPlace.LedgeTop: return pick < 55 ? BiomeProp.IceShard : BiomeProp.IceFrostFlower;
                default: return pick < 68 ? BiomeProp.IceFrostFlower : pick < 92 ? BiomeProp.IceCrack : BiomeProp.IceShard;
            }
        }
    }
}
