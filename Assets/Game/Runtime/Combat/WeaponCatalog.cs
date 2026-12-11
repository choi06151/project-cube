using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 전체 9군계 주무기 카탈로그(docs/design/주무기-도감.md: 공용 9 + 9군계 × 5 = 54종, docs/design/군계별-주무기-개편안.md).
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

            // 초원 (W010~W014, 일반 → 신화)
            new Weapon("W010", "BarleyFlail", "보리 도리깨", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.LateOuterArc, 2.4f, 90f, 2, 7),
            new Weapon("W011", "SwallowJavelin", "제비꼬리 투창", "grass", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.ImpaleToWall, 8.5f, 0f, 2, 0, throwSpeed: 13f, effectStrength: 2.6f),
            new Weapon("W012", "WindmillWheel", "풍차 수레날", "grass", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.DownhillRoll, 7.0f, 0f, 2, 0, throwSpeed: 6.5f, effectStrength: 1.5f),
            new Weapon("W013", "SunsetScythe", "저녁놀 큰낫", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.OuterThenInner, 2.6f, 100f, 3, 8),
            new Weapon("W014", "FieldFoldingShears", "들판을 접는 가위", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.FurrowFold, 2.4f, 55f, 3, 9, effectRadius: 3.0f),

            // 숲 (W015~W019, 일반 → 신화)
            new Weapon("W015", "KnotHatchet", "옹이 손도끼", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.TipStagger, 1.8f, 45f, 2, 8, effectStrength: 1.2f),
            new Weapon("W016", "PineconeMaul", "솔방울 철퇴", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.ScaleShards, 1.6f, 45f, 2, 7, effectRadius: 3.2f),
            new Weapon("W017", "WoodpeckerCrossbow", "딱따구리 쇠뇌", "forest", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.PeckingBolt, 9.0f, 0f, 2, 8, throwSpeed: 14f, effectStrength: 3.5f, effectRadius: 5.0f),
            new Weapon("W018", "StagKingHook", "사슴왕의 갈고리", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.FarHook, 2.8f, 40f, 3, 8),
            new Weapon("W019", "GrowthRingBow", "나이테 문장궁", "forest", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.GrowthRing, 9.0f, 0f, 2, 10, throwSpeed: 13f, effectStrength: 5.0f, effectRadius: 1.5f),

            // 설원 (W020~W024, 일반 → 신화)
            new Weapon("W020", "SnowShovelShield", "눈삽 방패", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Knockback, 1.6f, 80f, 1, 10, effectStrength: 2.2f),
            new Weapon("W021", "HareRake", "설토끼 갈퀴", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.DoubleRake, 1.6f, 50f, 1, 9, effectStrength: 2.5f),
            new Weapon("W022", "KnotSnowSling", "매듭눈 투석구", "snow", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.SnowCore, 8.0f, 0f, 2, 8, throwSpeed: 12f, effectStrength: 4.5f, effectRadius: 1.8f),
            new Weapon("W023", "AvalancheBell", "눈사태의 관종", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.DelayedCone, 1.7f, 50f, 2, 8, effectStrength: 2.5f, effectRadius: 4.0f),
            new Weapon("W024", "WhiteNightBanner", "백야의 장송기", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.BlizzardBanner, 3.2f, 55f, 3, 7, effectStrength: 2.5f, effectRadius: 3.2f),

            // 빙판 (W025~W029, 일반 → 신화)
            new Weapon("W025", "DriftIceAwl", "유빙 송곳", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WallPin, 2.0f, 32f, 2, 8, effectStrength: 2.2f),
            new Weapon("W026", "TwinBladeSled", "쌍날 썰매", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.LowGlide, 9.0f, 0f, 2, 0, throwSpeed: 12f),
            new Weapon("W027", "IceCueBall", "빙벽 당구추", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.WallBurst, 10.0f, 0f, 2, 0, throwSpeed: 12f, innateBounces: 1),
            new Weapon("W028", "MirrorFinSword", "거울지느러미 검", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.FinSweepThrust, 1.9f, 100f, 3, 9),
            new Weapon("W029", "IceBreakerWire", "해빙선", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.AnchorWire, 1.6f, 40f, 3, 8),

            // 화산 (W030~W034, 일반 → 신화)
            new Weapon("W030", "CinderfangHatchet", "잿니 손도끼", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.TipPull, 2.0f, 45f, 2, 8, effectStrength: 1.0f),
            new Weapon("W031", "EruptionFist", "분화 주먹포", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.BackBlast, 1.4f, 40f, 2, 7, effectRadius: 3.2f),
            new Weapon("W032", "ObsidianFanSword", "흑요석 부채검", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.ThrustThenFan, 2.3f, 18f, 2, 9),
            new Weapon("W033", "MoltenJaw", "용광악", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.JawHold, 1.8f, 40f, 3, 8, effectStrength: 2.0f, effectRadius: 3.5f),
            new Weapon("W034", "CalderaHeartweight", "칼데라의 심장추", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.EmberShock, 2.2f, 40f, 3, 7, effectRadius: 2.9f),

            // 호수 (W035~W039, 일반 → 신화)
            new Weapon("W035", "WebfootPaddle", "물갈퀴 노창", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WetSidePush, 2.2f, 70f, 2, 8, effectStrength: 1.5f),
            new Weapon("W036", "TwinWeightNet", "쌍추 그물", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.OpeningNet, 7.5f, 0f, 1, 0, throwSpeed: 9.5f, effectStrength: 2.8f),
            new Weapon("W037", "KingfisherSpear", "물총새 부리창", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WetJet, 2.2f, 22f, 2, 9, effectStrength: 4.0f, effectRadius: 3.0f),
            new Weapon("W038", "MoonNetHarpoon", "달그물 작살", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.NetReturn, 7.5f, 0f, 2, 0, throwSpeed: 11f, effectRadius: 1.2f),
            new Weapon("W039", "UpsideDownLighthouse", "거꾸로 뜨는 등대", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.HitWear, WeaponEffectKind.LanternLure, 6.0f, 0f, 3, 8, throwSpeed: 10f, effectStrength: 4.0f, effectRadius: 2.4f),

            // 사막 (W040~W044, 일반 → 신화)
            new Weapon("W040", "StrataCleaver", "사암 절단도", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.GroundWave, 1.9f, 50f, 2, 8, effectRadius: 3.2f),
            new Weapon("W041", "ScorpionTailWhip", "전갈꼬리 채찍", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.TipSnatch, 3.0f, 60f, 2, 8, effectStrength: 2.0f),
            new Weapon("W042", "SingingSandBells", "노래모래 방울", "desert", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.RollingBells, 8.0f, 0f, 1, 0, throwSpeed: 5f, effectStrength: 3.0f, effectRadius: 5.0f),
            new Weapon("W043", "EclipseRing", "일식환", "desert", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.HoverReturn, 5.5f, 0f, 2, 0, throwSpeed: 11f, effectStrength: 1.0f),
            new Weapon("W044", "HourglassGlaive", "모래시계 언월도", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.EchoSlash, 2.3f, 80f, 3, 9, effectStrength: 1.2f),

            // 수정 지대 (W045~W049, 일반 → 신화)
            new Weapon("W045", "CrystalWedge", "수정 쐐기", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.SideSplit, 8.5f, 0f, 2, 0, throwSpeed: 11.5f, effectRadius: 3.0f),
            new Weapon("W046", "BellTuningFork", "종지기 음차", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.GroundRipple, 1.9f, 65f, 2, 8, effectStrength: 1.0f, effectRadius: 2.6f),
            new Weapon("W047", "RefractingShield", "굴절경 방패", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.MirrorReflect, 1.5f, 85f, 1, 12),
            new Weapon("W048", "ResonanceCrown", "공명왕관", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.SideResonance, 2.3f, 20f, 3, 8, effectRadius: 2.8f),
            new Weapon("W049", "EmptyStarTriangle", "빈별의 삼각금", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.TriangleChord, 8.0f, 0f, 2, 10, throwSpeed: 11f, effectStrength: 1.2f),

            // 버섯 숲 (W050~W054, 일반 → 신화)
            new Weapon("W050", "GillCapClub", "주름갓 곤봉", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.SporeSlow, 1.7f, 60f, 2, 8, effectStrength: 2.5f, effectRadius: 1.6f),
            new Weapon("W051", "LanternCapMarble", "등갓 투구슬", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.LanternSeed, 8.0f, 0f, 2, 0, throwSpeed: 10f, effectStrength: 12f, effectRadius: 3.0f),
            new Weapon("W052", "PuffballGun", "말불 주머니총", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.PuffballMine, 7.0f, 0f, 1, 8, throwSpeed: 10f, effectStrength: 2.5f, effectRadius: 2.0f),
            new Weapon("W053", "GhostLampUmbrella", "유령등 우산", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.MarkBurst, 1.9f, 25f, 2, 9, effectStrength: 2.5f, effectRadius: 2.2f),
            new Weapon("W054", "MyceliumLoom", "균사 직조틀", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.Thread, 9.0f, 0f, 2, 10, throwSpeed: 13f, effectStrength: 2.6f),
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
                "W010" => "[근접 · 적중 마모] 안쪽은 자루가 먼저, 바깥은 타격목이 한 박자 늦게 때림",
                "W011" => "[일회 투척] 첫 적을 꿰어 뒤로 밀고, 벽이 있으면 박아 고정",
                "W012" => "[일회 투척] 굴러가며 적을 민다. 내리막은 멀리, 오르막은 짧게",
                "W013" => "[근접 · 적중 마모] 바깥 날로 앞줄을 벤 뒤 안쪽 날로 품의 적을 벰",
                "W014" => "[근접 · 적중 마모] 옆으로 옮겨 두 번째 고랑을 그으면 사이의 적이 가운데로 끌림",
                "W015" => "[근접 · 적중 마모] 끝 거리로 맞히면 옹이가 턱을 쳐 비틀거리게 함",
                "W016" => "[근접 · 적중 마모] 맞은 적 너머로 비늘 파편 3발이 튐",
                "W017" => "[발사 · 발사 마모] 벽·바닥에 박힌 촉이 잠시 두드려 적을 부름",
                "W018" => "[근접 · 적중 마모] 가장 먼 적 하나만 앞으로 당김. 바짝 붙은 적은 빠짐",
                "W019" => "[발사 · 발사 마모] 적 발밑에 고리를 새김. 고리를 벗어난 그 적을 다시 맞히면 끌려 돌아옴",
                "W020" => "[근접 · 적중 마모] 몸 앞에 세워 적을 밀어냄",
                "W021" => "[근접 · 적중 마모] 짧게 두 번 긁음. 두 번 다 맞으면 둔화",
                "W022" => "[발사 · 발사 마모] 첫 적 둘레를 적시고 속심은 뒤의 적까지 날아감",
                "W023" => "[근접 · 적중 마모] 찍고 한 박자 뒤 앞쪽 부채꼴로 눈을 뿜어 밀어냄",
                "W024" => "[근접 · 적중 마모] 꽂으면 둘레 둔화. 다시 공격하면 뽑히며 눈이 앞으로 무너짐",
                "W025" => "[근접 · 적중 마모] 벽을 등진 적을 찌르면 발이 묶임",
                "W026" => "[일회 투척] 같은 높이의 적을 모두 관통. 턱이나 틈 앞에서 멈춤",
                "W027" => "[일회 투척] 첫 벽에서 튕기며 얼음 파편 3발로 깨짐",
                "W028" => "[근접 · 적중 마모] 넓게 휘둘러 적 탄을 되돌리고, 이어서 정면을 찌름",
                "W029" => "[근접 · 적중 마모] 끝을 박고 움직인 뒤 다시 공격하면 줄에 걸린 적을 모두 벰",
                "W030" => "[근접 · 적중 마모] 끝 거리로 걸면 송곳니가 적을 한 걸음 당김",
                "W031" => "[근접 · 적중 마모] 주먹이 닿으면 적 뒤쪽으로 부석 파편 3발",
                "W032" => "[근접 · 적중 마모] 좁게 찌른 뒤 날을 펼쳐 옆을 벰",
                "W033" => "[근접 · 적중 마모] 가까운 적을 물어 고정하고 뒤의 적에게 용쇠를 튀김",
                "W034" => "[근접 · 적중 마모] 추가 떨어진 곳에 불빛. 다시 공격하면 꺼지며 둘레에 충격",
                "W035" => "[근접 · 적중 마모] 적을 옆으로 밂. 젖은 적은 두 배로 밀림",
                "W036" => "[일회 투척] 날아갈수록 넓어져 처음 걸린 적의 발을 묶음",
                "W037" => "[근접 · 적중 마모] 찔러 적심. 젖은 적을 찌르면 뒤까지 물줄기가 뻗음",
                "W038" => "[무마모 · 회수] 돌아올 때 그물이 펴져 길목의 적을 끌고 옴",
                "W039" => "[투척 · 회수 때 마모] 등롱이 떠올라 적을 부름. 다시 공격하면 물기둥이 떨어짐",
                "W040" => "[근접 · 적중 마모] 내려베며 칼끝 앞으로 짧은 지면 충격을 보냄",
                "W041" => "[근접 · 적중 마모] 넓게 때리고 끝에 걸린 적 하나만 옆으로 잡아챔",
                "W042" => "[일회 투척] 굴러가며 울려 적의 시선을 끌고 감",
                "W043" => "[무마모 · 회수] 끝에서 잠시 머문 뒤 돌아오며 길목의 적을 다시 벰",
                "W044" => "[근접 · 적중 마모] 벤 자리에 모래가 남아 잠시 뒤 같은 자리를 한 번 더 벰",
                "W045" => "[일회 투척] 첫 적에 맞으면 양옆으로 갈라져 날아감",
                "W046" => "[근접 · 적중 마모] 맞은 적 발밑에서 같은 높이 땅으로 파문이 퍼짐",
                "W047" => "[근접 · 적중 마모] 휘두르는 순간 적 탄을 조준한 쪽으로 되돌림",
                "W048" => "[근접 · 적중 마모] 찌른 적의 좌우로 진동이 번짐",
                "W049" => "[발사 · 발사 마모] 결정 세 개를 박으면 삼각형의 세 변이 차례로 울림",
                "W050" => "[근접 · 적중 마모] 맞은 적과 바로 옆의 적까지 둔화",
                "W051" => "[일회 투척] 떨어진 자리를 한동안 밝힘",
                "W052" => "[발사 · 발사 마모] 땅에 쏘면 미끼로 부풀고 적이 건드리면 터져 둔화",
                "W053" => "[근접 · 적중 마모] 찔러 표식을 남기고, 다음 공격에 터뜨려 둘레까지 둔화",
                "W054" => "[발사 · 발사 마모] 적 둘을 차례로 꿰면 실이 이어지고, 팽팽해지면 서로 끌려감",
                _ => $"[{(weapon.AttackKind == WeaponAttackKind.Throw ? "투척" : "근접")} · 피해 {weapon.Damage}] {weapon.DisplayName}",
            };
        }
    }
}
