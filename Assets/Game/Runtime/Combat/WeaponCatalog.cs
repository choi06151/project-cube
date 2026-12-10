using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 전체 9군계 주무기 카탈로그(docs/design/주무기-도감.md: 공용 9 + 9군계 × 2 = 27종).
    /// 모든 수치는 PROVISIONAL(확정 아님)이다.
    /// </summary>
    public static class WeaponCatalog
    {
        private static readonly Weapon[] Weapons =
        {
            // 공용 9종 (W001~W009)
            new Weapon("W001", "Rock", "돌", "common", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.None, 8.0f, 0f, 2, 0, throwSpeed: 11f),
            Weapon.Branch, // W002 나뭇가지
            new Weapon("W003", "LongPole", "긴 장대", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.None, 2.6f, 28f, 2, 7),
            new Weapon("W004", "TinBasin", "양철 대야", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Knockback, 1.9f, 110f, 1, 6, effectStrength: 2.2f),
            new Weapon("W005", "WorkHammer", "헌 작업망치", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Stagger, 1.5f, 55f, 2, 6, effectStrength: 1.2f),
            new Weapon("W006", "WaterJar", "물 남은 단지", "common", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.WetSplash, 6.5f, 0f, 1, 0, throwSpeed: 8.5f, effectStrength: 5.0f, effectRadius: 2.2f),
            new Weapon("W007", "SlingStone", "감긴 줄돌", "common", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.None, 6.0f, 0f, 2, 0, throwSpeed: 10.0f),
            new Weapon("W008", "CrackedPlate", "깨진 접시", "common", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Ricochet, 8.5f, 0f, 2, 0, throwSpeed: 11.5f, innateBounces: 1),
            new Weapon("W009", "FoldingFan", "접이 부채", "common", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.SidePush, 1.4f, 100f, 1, 8, effectStrength: 1.8f),

            // 초원 (W010~W011)
            new Weapon("W010", "BarleyFlail", "보리 도리깨", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.DelayedOuterArc, 2.4f, 90f, 2, 7),
            new Weapon("W011", "BurrBundle", "가시풀 뭉치", "grass", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Slow, 7.0f, 0f, 1, 0, throwSpeed: 9.5f, effectStrength: 3.0f),

            // 숲 (W012~W013)
            new Weapon("W012", "HookRoot", "갈퀴 뿌리", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Pull, 2.3f, 45f, 1, 7, effectStrength: 1.8f),
            new Weapon("W013", "BouncePinecone", "튕김 솔방울", "forest", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.RicochetShards, 7.5f, 0f, 1, 0, throwSpeed: 10.0f, innateBounces: 1),

            // 설원 (W014~W015)
            new Weapon("W014", "SnowShovel", "눈다짐 삽", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Knockback, 2.0f, 75f, 2, 7, effectStrength: 2.0f),
            new Weapon("W015", "FrozenSnowball", "얼린 눈덩이", "snow", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.WetSplash, 7.5f, 0f, 2, 0, throwSpeed: 10.5f, effectStrength: 4.5f, effectRadius: 1.8f),

            // 빙판 (W016~W017)
            new Weapon("W016", "IceAwl", "유빙 송곳", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Root, 2.0f, 32f, 2, 7, effectStrength: 2.0f),
            new Weapon("W017", "SledDisc", "썰매 원반", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Pierce, 9.0f, 0f, 2, 0, throwSpeed: 12.0f),

            // 화산 (W018~W019)
            new Weapon("W018", "FoundryTongs", "주조 집게", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Root, 1.7f, 40f, 2, 6, effectStrength: 2.2f),
            new Weapon("W019", "HollowPumice", "속 빈 부석", "volcano", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Shards, 7.5f, 0f, 1, 0, throwSpeed: 9.5f),

            // 호수 (W020~W021)
            new Weapon("W020", "FerryOar", "뱃사공 노", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Knockback, 2.2f, 95f, 1, 7, effectStrength: 2.4f),
            new Weapon("W021", "NetWeights", "그물추 한 쌍", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Root, 7.0f, 0f, 1, 0, throwSpeed: 9.5f, effectStrength: 2.5f),

            // 사막 (W022~W023)
            new Weapon("W022", "SandstoneRod", "사암 숫돌봉", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.RippleSlow, 2.1f, 50f, 2, 7, effectStrength: 3.0f, effectRadius: 2.5f),
            new Weapon("W023", "ChimeBell", "울림 방울", "desert", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Decoy, 7.5f, 0f, 1, 0, throwSpeed: 9.0f, effectStrength: 3.5f),

            // 수정 지대 (W024~W025)
            new Weapon("W024", "BellTuningFork", "종지기 음차", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.RippleStagger, 1.9f, 65f, 2, 7, effectStrength: 1.2f, effectRadius: 2.4f),
            new Weapon("W025", "TriCrystalTip", "세모 수정촉", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Shards, 8.5f, 0f, 2, 0, throwSpeed: 11.5f),

            // 버섯 숲 (W026~W027)
            new Weapon("W026", "PuffDrumstick", "말불 북채", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Stealth, 1.6f, 75f, 1, 8, effectStrength: 2.5f),
            new Weapon("W027", "LanternCapSeed", "등갓 종자", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.Light, 7.5f, 0f, 1, 0, throwSpeed: 9.5f, effectStrength: 5.0f),
        };

        /// <summary>맨손을 제외한 전체 9군계 주무기 27종.</summary>
        public static IReadOnlyList<Weapon> All => Weapons;

        /// <summary>ID(W000~W027)로 무기를 찾는다.</summary>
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

        /// <summary>지정 군계에서 주울 수 있는 후보(공용 9종 + 해당 군계 2종).</summary>
        public static List<Weapon> PoolForBiome(string biomeId)
        {
            var result = new List<Weapon>(11);
            for (int i = 0; i < Weapons.Length; i++)
            {
                if (Weapons[i].BiomeId == "common" || Weapons[i].BiomeId == biomeId)
                {
                    result.Add(Weapons[i]);
                }
            }

            return result;
        }

        /// <summary>줍기 전·장착 HUD용 주무기 한 줄 설명(docs/design/주무기-도감.md).</summary>
        public static string DescriptionOf(Weapon weapon)
        {
            if (weapon == null || weapon.Id == "W000")
            {
                return "[근접] 기본 맨손 공격";
            }

            return weapon.Id switch
            {
                "W001" => "[일회 투척 · 피해 2] 멀리 있는 적을 맞추는 기본 돌",
                "W002" => "[근접 · 적중 마모] 넓은 부채꼴로 앞의 적을 함께 타격",
                "W003" => "[근접 · 적중 마모] 좁고 긴 정면 찌르기(사거리 김)",
                "W004" => "[근접 · 적중 마모] 넓게 쓸어 적을 강하게 밀쳐냄",
                "W005" => "[근접 · 적중 마모] 내리찍어 적을 비틀거리게 함",
                "W006" => "[일회 투척] 깨지며 주변 적을 젖음 상태로 만듦",
                "W007" => "[무마모 · 회수] 던졌다가 손으로 되돌아오는 줄돌",
                "W008" => "[일회 투척 · 도탄] 첫 벽에서 1회 튕겨 날아감",
                "W009" => "[근접 · 적중 마모] 가까운 적을 옆으로 밀어 길 확보",
                "W010" => "[근접 · 적중 마모] 긴 원호로 바깥 거리의 적을 타격",
                "W011" => "[일회 투척 · 둔화] 맞은 적의 이동 속도를 잠시 낮춤",
                "W012" => "[근접 · 적중 마모] 적을 내 쪽으로 끌어당김",
                "W013" => "[일회 투척 · 도탄] 튕긴 뒤 파편 3발이 흩어짐",
                "W014" => "[근접 · 적중 마모] 정면의 적 여럿을 앞으로 밀어냄",
                "W015" => "[일회 투척 · 젖음] 강한 직격 + 주변 적 젖음 부여",
                "W016" => "[근접 · 적중 마모] 좁은 찌르기로 적의 발을 고정",
                "W017" => "[일회 투척 · 관통] 지면을 낮게 미끄러져 적 관통",
                "W018" => "[근접 · 적중 마모] 정면의 적을 잠시 붙잡아 고정",
                "W019" => "[일회 투척 · 파편] 충돌 지점 주변으로 파편 3발 분출",
                "W020" => "[근접 · 적중 마모] 넓게 저어 적을 멀리 밀어냄",
                "W021" => "[일회 투척 · 고정] 맞은 적의 발을 잠시 묶음",
                "W022" => "[근접 · 적중 마모] 바닥 파문으로 적을 둔화",
                "W023" => "[일회 투척 · 미끼] 울림 소리로 주변 적 시선을 끔",
                "W024" => "[근접 · 적중 마모] 공명 파문으로 적을 비틀거리게 함",
                "W025" => "[일회 투척 · 파편] 첫 적중 뒤 수정 파편으로 갈라짐",
                "W026" => "[근접 · 적중 마모] 포자를 터뜨려 잠시 시야 은폐",
                "W027" => "[일회 투척 · 조명] 착탄 지점에 어둠을 밝히는 빛 생성",
                _ => $"[{(weapon.AttackKind == WeaponAttackKind.Throw ? "투척" : "근접")} · 피해 {weapon.Damage}] {weapon.DisplayName}",
            };
        }
    }
}
