using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 전체 9군계 주무기 카탈로그(docs/design/주무기-도감-개편.md: 공용 9 + 9군계 × 5 = 54종).
    /// 모든 수치는 PROVISIONAL(확정 아님)이다.
    /// </summary>
    public static class WeaponCatalog
    {
        // 개편 도감 54종(docs/design/주무기-도감-개편.md). 효과 칸(WeaponEffectKind)은 기존 고유 공격 중 도감 문장과 가까운 것을 다시 썼고,
        // None 인 무기는 기본 휘두르기·던지기만 한다(고유 공격은 군계별로 이어서 구현). 수치는 모두 PROVISIONAL(확정 아님).
        private static readonly Weapon[] Weapons =
        {
            // 공용 9종 (W001~W009, 전부 일반)
            new Weapon("W001", "Rock", "돌", "common", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.None, 8.0f, 0f, 2, 0, throwSpeed: 11f),
            Weapon.Branch, // W002 나뭇가지
            new Weapon("W003", "RustySpear", "녹슨 창", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.6f, 28f, 2, 7),
            new Weapon("W004", "PotLid", "냄비 뚜껑", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Knockback, 1.9f, 110f, 1, 6, effectStrength: 2.2f),
            new Weapon("W005", "OldHammer", "헌 망치", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Stagger, 1.5f, 55f, 2, 6, effectStrength: 1.2f),
            new Weapon("W006", "WaterJar", "물 단지", "common", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.WetSplash, 6.5f, 0f, 1, 0, throwSpeed: 8.5f, effectStrength: 5.0f, effectRadius: 2.2f),
            new Weapon("W007", "RopeWeight", "줄 달린 추", "common", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.None, 6.0f, 0f, 2, 0, throwSpeed: 10.0f),
            new Weapon("W008", "TinDisc", "양철 원반", "common", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Ricochet, 8.5f, 0f, 2, 0, throwSpeed: 11.5f, innateBounces: 1),
            new Weapon("W009", "FoldingFan", "접이 부채", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.SidePush, 1.4f, 100f, 1, 8, effectStrength: 1.8f),

            // 초원 (W010~W014, 일반 → 신화)
            new Weapon("W010", "ShepherdCrook", "양치기 지팡이", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.FarHook, 2.8f, 40f, 2, 7),
            new Weapon("W011", "WindBoomerang", "바람 부메랑", "grass", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.HoverReturn, 7.0f, 0f, 2, 0, throwSpeed: 12f, effectStrength: 0.3f),
            new Weapon("W012", "HarvestTwinSickles", "수확의 쌍낫", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 1.8f, 70f, 2, 9),
            new Weapon("W013", "StormSpear", "폭풍의 창", "grass", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.None, 9.0f, 0f, 3, 0, throwSpeed: 14f),
            new Weapon("W014", "SunGreatsword", "태양의 대검", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.6f, 100f, 3, 9),

            // 숲 (W015~W019, 일반 → 신화)
            new Weapon("W015", "HunterHatchet", "사냥꾼 손도끼", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 1.8f, 45f, 2, 8),
            new Weapon("W016", "ThornWhip", "가시 채찍", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 3.0f, 60f, 2, 8),
            new Weapon("W017", "HunterLongbow", "사냥꾼의 장궁", "forest", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 9.5f, 0f, 2, 8, throwSpeed: 15f),
            new Weapon("W018", "BearKingGauntlets", "곰왕의 건틀릿", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 1.5f, 60f, 3, 8),
            new Weapon("W019", "WorldTreeStaff", "세계수의 지팡이", "forest", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 8.0f, 0f, 3, 10, throwSpeed: 11f),

            // 설원 (W020~W024, 일반 → 신화)
            new Weapon("W020", "IcePick", "얼음 곡괭이", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 1.7f, 45f, 2, 8),
            new Weapon("W021", "SnowballSling", "눈덩이 투석구", "snow", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 8.0f, 0f, 2, 8, throwSpeed: 11f),
            new Weapon("W022", "FrostTwinBlades", "서리 쌍검", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 1.5f, 70f, 2, 9),
            new Weapon("W023", "YetiMaul", "설인의 대망치", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.DelayedCone, 1.7f, 50f, 3, 8, effectStrength: 2.5f, effectRadius: 4.0f),
            new Weapon("W024", "WinterKingBanner", "겨울왕의 깃발창", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.BlizzardBanner, 3.2f, 55f, 3, 7, effectStrength: 2.5f, effectRadius: 3.2f),

            // 빙판 (W025~W029, 일반 → 신화)
            new Weapon("W025", "FishingHarpoon", "낚시 작살", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.NetReturn, 7.5f, 0f, 2, 0, throwSpeed: 11f, effectRadius: 1.2f),
            new Weapon("W026", "IceRing", "얼음 고리", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.None, 7.0f, 0f, 2, 0, throwSpeed: 11f),
            new Weapon("W027", "SkateBlade", "빙상검", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.2f, 40f, 2, 9),
            new Weapon("W028", "MirrorShield", "거울 방패", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.MirrorReflect, 1.5f, 85f, 2, 12),
            new Weapon("W029", "IceDragonSpear", "빙룡창", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.LowGlide, 9.0f, 0f, 3, 10, throwSpeed: 12f),

            // 화산 (W030~W034, 일반 → 신화)
            new Weapon("W030", "HotPoker", "달군 부지깽이", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.0f, 30f, 2, 8),
            new Weapon("W031", "PowderJar", "화약 단지", "volcano", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 7.5f, 0f, 2, 8, throwSpeed: 9.5f),
            new Weapon("W032", "SmithGreatHammer", "대장장이 큰망치", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Knockback, 1.6f, 60f, 2, 8, effectStrength: 2.2f),
            new Weapon("W033", "FireDragonCannon", "화룡포", "volcano", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 9.0f, 0f, 3, 8, throwSpeed: 12f),
            new Weapon("W034", "LavaGreatsword", "용암 대검", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.GroundWave, 2.3f, 80f, 3, 9, effectRadius: 3.2f),

            // 호수 (W035~W039, 일반 → 신화)
            new Weapon("W035", "BoatmanOar", "뱃사공의 노", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WetSidePush, 2.2f, 70f, 2, 8, effectStrength: 1.5f),
            new Weapon("W036", "CastNet", "투망", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.OpeningNet, 7.5f, 0f, 1, 0, throwSpeed: 9.5f, effectStrength: 2.8f),
            new Weapon("W037", "CoralTrident", "산호 삼지창", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WetJet, 2.2f, 22f, 2, 9, effectStrength: 4.0f, effectRadius: 3.0f),
            new Weapon("W038", "WaterWhipSword", "물줄기 검", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.TipSnatch, 3.0f, 60f, 3, 8, effectStrength: 2.0f),
            new Weapon("W039", "SeaAnchor", "바다를 부르는 닻", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.None, 7.0f, 0f, 3, 0, throwSpeed: 9f),

            // 사막 (W040~W044, 일반 → 신화)
            new Weapon("W040", "CrescentBlade", "초승달 칼", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 1.8f, 60f, 2, 8),
            new Weapon("W041", "ScorpionWhip", "전갈 채찍", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 3.0f, 60f, 2, 8),
            new Weapon("W042", "SunDisc", "태양 원반", "desert", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.HoverReturn, 6.5f, 0f, 2, 0, throwSpeed: 11f, effectStrength: 1.0f),
            new Weapon("W043", "SandLordScepter", "모래 군주의 홀", "desert", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 8.0f, 0f, 3, 8, throwSpeed: 9f),
            new Weapon("W044", "TimeGlaive", "시간을 베는 언월도", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.EchoSlash, 2.3f, 80f, 3, 9, effectStrength: 1.2f),

            // 수정 지대 (W045~W049, 일반 → 신화)
            new Weapon("W045", "CrystalDaggers", "수정 단검", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.SideSplit, 8.5f, 0f, 2, 10, throwSpeed: 11.5f, effectRadius: 3.0f),
            new Weapon("W046", "ThunderFork", "번개 음차", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 1.9f, 65f, 2, 8),
            new Weapon("W047", "PrismBow", "프리즘 활", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.Ricochet, 10.0f, 0f, 2, 10, throwSpeed: 14f, innateBounces: 3),
            new Weapon("W048", "ResonanceGreatsword", "공명 대검", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.4f, 90f, 3, 9),
            new Weapon("W049", "ConstellationStaff", "성좌의 지팡이", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.Ricochet, 10.0f, 0f, 3, 12, throwSpeed: 16f, innateBounces: 2),

            // 버섯 숲 (W050~W054, 일반 → 신화)
            new Weapon("W050", "MushroomClub", "버섯 곤봉", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.SporeSlow, 1.7f, 60f, 2, 8, effectStrength: 2.5f, effectRadius: 1.6f),
            new Weapon("W051", "PoisonBlowgun", "독침 바람총", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 9.0f, 0f, 1, 12, throwSpeed: 15f),
            new Weapon("W052", "UmbrellaSpear", "우산버섯 창", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.4f, 25f, 2, 9),
            new Weapon("W053", "HallucinationFlute", "환각 피리", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.None, 7.0f, 0f, 2, 10, throwSpeed: 9f),
            new Weapon("W054", "FungalScythe", "대균류의 낫", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.6f, 100f, 3, 9),
        };

        /// <summary>맨손을 제외한 주무기 54종.</summary>
        public static IReadOnlyList<Weapon> All => Weapons;

        /// <summary>ID(W000~W054)로 무기를 찾는다.</summary>
        public static Weapon ById(string id)
        {
            if (string.IsNullOrEmpty(id) || id == Weapon.BareHands.Id)
            {
                return Weapon.BareHands;
            }

            for (int i = 0; i < Weapons.Length; i++)
            {
                if (string.Equals(Weapons[i].Id, id, StringComparison.Ordinal))
                {
                    return Weapons[i];
                }
            }

            return null;
        }

        /// <summary>지정 군계에서 주울 수 있는 후보(공용 9종 + 해당 군계 5종).</summary>
        public static List<Weapon> PoolForBiome(string biomeId)
        {
            var result = new List<Weapon>(14);
            for (int i = 0; i < Weapons.Length; i++)
            {
                if (Weapons[i].BiomeId == "common" || Weapons[i].BiomeId == biomeId)
                {
                    result.Add(Weapons[i]);
                }
            }

            return result;
        }

        /// <summary>줍기 전·장착 HUD용 주무기 한 줄 설명: [유형] + 도감 공격 문장.</summary>
        public static string DescriptionOf(Weapon weapon)
        {
            if (weapon == null || weapon.Id == Weapon.BareHands.Id)
            {
                return "[근접] 기본 맨손 공격";
            }

            string tag = weapon.ConsumeKind switch
            {
                WeaponConsumeKind.SingleThrow => "일회 투척",
                WeaponConsumeKind.Returnable => "회수 투척",
                WeaponConsumeKind.ShotWear => "발사 · 발사 마모",
                _ => "근접 · 적중 마모",
            };
            string text = WeaponEvolution.TextAt(weapon.Id, WeaponStage.Base);
            return string.IsNullOrEmpty(text) ? $"[{tag}] {weapon.DisplayName}" : $"[{tag}] {text}";
        }
    }
}
