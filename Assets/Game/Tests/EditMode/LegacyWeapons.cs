using System;
using CUBE.Combat;

namespace CUBE.Tests
{
    /// <summary>
    /// 개편 전 군계 주무기 45종(W010~W054)의 수치. 개편판 카탈로그로 교체한 뒤에도 기존 고유 공격 코드(<see cref="WeaponArts"/>)가
    /// 남아 있는 동안 그 동작을 같은 조건으로 검사하려고 테스트에만 둔다. 고유 공격을 개편판으로 바꾸면 해당 줄과 테스트를 함께 정리한다.
    /// </summary>
    internal static class LegacyWeapons
    {
        private static readonly Weapon[] Weapons =
        {
            new Weapon("W010", "BarleyFlail", "보리 도리깨", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.LateOuterArc, 2.4f, 90f, 2, 7),
            new Weapon("W011", "SwallowJavelin", "제비꼬리 투창", "grass", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.ImpaleToWall, 8.5f, 0f, 2, 0, throwSpeed: 13f, effectStrength: 2.6f),
            new Weapon("W012", "WindmillWheel", "풍차 수레날", "grass", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.DownhillRoll, 7.0f, 0f, 2, 0, throwSpeed: 6.5f, effectStrength: 1.5f),
            new Weapon("W013", "SunsetScythe", "저녁놀 큰낫", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.OuterThenInner, 2.6f, 100f, 3, 8),
            new Weapon("W014", "FieldFoldingShears", "들판을 접는 가위", "grass", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.FurrowFold, 2.4f, 55f, 3, 9, effectRadius: 3.0f),
            new Weapon("W015", "KnotHatchet", "옹이 손도끼", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.TipStagger, 1.8f, 45f, 2, 8, effectStrength: 1.2f),
            new Weapon("W016", "PineconeMaul", "솔방울 철퇴", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.ScaleShards, 1.6f, 45f, 2, 7, effectRadius: 3.2f),
            new Weapon("W017", "WoodpeckerCrossbow", "딱따구리 쇠뇌", "forest", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.PeckingBolt, 9.0f, 0f, 2, 8, throwSpeed: 14f, effectStrength: 3.5f, effectRadius: 5.0f),
            new Weapon("W018", "StagKingHook", "사슴왕의 갈고리", "forest", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.FarHook, 2.8f, 40f, 3, 8),
            new Weapon("W019", "GrowthRingBow", "나이테 문장궁", "forest", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.GrowthRing, 9.0f, 0f, 2, 10, throwSpeed: 13f, effectStrength: 5.0f, effectRadius: 1.5f),
            new Weapon("W020", "SnowShovelShield", "눈삽 방패", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.Knockback, 1.6f, 80f, 1, 10, effectStrength: 2.2f),
            new Weapon("W021", "HareRake", "설토끼 갈퀴", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.DoubleRake, 1.6f, 50f, 1, 9, effectStrength: 2.5f),
            new Weapon("W022", "KnotSnowSling", "매듭눈 투석구", "snow", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.SnowCore, 8.0f, 0f, 2, 8, throwSpeed: 12f, effectStrength: 4.5f, effectRadius: 1.8f),
            new Weapon("W023", "AvalancheBell", "눈사태의 관종", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.DelayedCone, 1.7f, 50f, 2, 8, effectStrength: 2.5f, effectRadius: 4.0f),
            new Weapon("W024", "WhiteNightBanner", "백야의 장송기", "snow", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.BlizzardBanner, 3.2f, 55f, 3, 7, effectStrength: 2.5f, effectRadius: 3.2f),
            new Weapon("W025", "DriftIceAwl", "유빙 송곳", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WallPin, 2.0f, 32f, 2, 8, effectStrength: 2.2f),
            new Weapon("W026", "TwinBladeSled", "쌍날 썰매", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.LowGlide, 9.0f, 0f, 2, 0, throwSpeed: 12f),
            new Weapon("W027", "IceCueBall", "빙벽 당구추", "ice", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.WallBurst, 10.0f, 0f, 2, 0, throwSpeed: 12f, innateBounces: 1),
            new Weapon("W028", "MirrorFinSword", "거울지느러미 검", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.FinSweepThrust, 1.9f, 100f, 3, 9),
            new Weapon("W029", "IceBreakerWire", "해빙선", "ice", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.AnchorWire, 1.6f, 40f, 3, 8),
            new Weapon("W030", "CinderfangHatchet", "잿니 손도끼", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.TipPull, 2.0f, 45f, 2, 8, effectStrength: 1.0f),
            new Weapon("W031", "EruptionFist", "분화 주먹포", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.BackBlast, 1.4f, 40f, 2, 7, effectRadius: 3.2f),
            new Weapon("W032", "ObsidianFanSword", "흑요석 부채검", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.ThrustThenFan, 2.3f, 18f, 2, 9),
            new Weapon("W033", "MoltenJaw", "용광악", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.JawHold, 1.8f, 40f, 3, 8, effectStrength: 2.0f, effectRadius: 3.5f),
            new Weapon("W034", "CalderaHeartweight", "칼데라의 심장추", "volcano", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.EmberShock, 2.2f, 40f, 3, 7, effectRadius: 2.9f),
            new Weapon("W035", "WebfootPaddle", "물갈퀴 노창", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WetSidePush, 2.2f, 70f, 2, 8, effectStrength: 1.5f),
            new Weapon("W036", "TwinWeightNet", "쌍추 그물", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.OpeningNet, 7.5f, 0f, 1, 0, throwSpeed: 9.5f, effectStrength: 2.8f),
            new Weapon("W037", "KingfisherSpear", "물총새 부리창", "lake", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.WetJet, 2.2f, 22f, 2, 9, effectStrength: 4.0f, effectRadius: 3.0f),
            new Weapon("W038", "MoonNetHarpoon", "달그물 작살", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.NetReturn, 7.5f, 0f, 2, 0, throwSpeed: 11f, effectRadius: 1.2f),
            new Weapon("W039", "UpsideDownLighthouse", "거꾸로 뜨는 등대", "lake", WeaponAttackKind.Throw, WeaponConsumeKind.HitWear, WeaponEffectKind.LanternLure, 6.0f, 0f, 3, 8, throwSpeed: 10f, effectStrength: 4.0f, effectRadius: 2.4f),
            new Weapon("W040", "StrataCleaver", "사암 절단도", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.GroundWave, 1.9f, 50f, 2, 8, effectRadius: 3.2f),
            new Weapon("W041", "ScorpionTailWhip", "전갈꼬리 채찍", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.TipSnatch, 3.0f, 60f, 2, 8, effectStrength: 2.0f),
            new Weapon("W042", "SingingSandBells", "노래모래 방울", "desert", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.RollingBells, 8.0f, 0f, 1, 0, throwSpeed: 5f, effectStrength: 3.0f, effectRadius: 5.0f),
            new Weapon("W043", "EclipseRing", "일식환", "desert", WeaponAttackKind.Throw, WeaponConsumeKind.Returnable, WeaponEffectKind.HoverReturn, 5.5f, 0f, 2, 0, throwSpeed: 11f, effectStrength: 1.0f),
            new Weapon("W044", "HourglassGlaive", "모래시계 언월도", "desert", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.EchoSlash, 2.3f, 80f, 3, 9, effectStrength: 1.2f),
            new Weapon("W045", "CrystalWedge", "수정 쐐기", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.SideSplit, 8.5f, 0f, 2, 0, throwSpeed: 11.5f, effectRadius: 3.0f),
            new Weapon("W046", "BellTuningFork", "종지기 음차", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.GroundRipple, 1.9f, 65f, 2, 8, effectStrength: 1.0f, effectRadius: 2.6f),
            new Weapon("W047", "RefractingShield", "굴절경 방패", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.MirrorReflect, 1.5f, 85f, 1, 12),
            new Weapon("W048", "ResonanceCrown", "공명왕관", "crystal", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.SideResonance, 2.3f, 20f, 3, 8, effectRadius: 2.8f),
            new Weapon("W049", "EmptyStarTriangle", "빈별의 삼각금", "crystal", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.TriangleChord, 8.0f, 0f, 2, 10, throwSpeed: 11f, effectStrength: 1.2f),
            new Weapon("W050", "GillCapClub", "주름갓 곤봉", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.SporeSlow, 1.7f, 60f, 2, 8, effectStrength: 2.5f, effectRadius: 1.6f),
            new Weapon("W051", "LanternCapMarble", "등갓 투구슬", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.SingleThrow, WeaponEffectKind.LanternSeed, 8.0f, 0f, 2, 0, throwSpeed: 10f, effectStrength: 12f, effectRadius: 3.0f),
            new Weapon("W052", "PuffballGun", "말불 주머니총", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.PuffballMine, 7.0f, 0f, 1, 8, throwSpeed: 10f, effectStrength: 2.5f, effectRadius: 2.0f),
            new Weapon("W053", "GhostLampUmbrella", "유령등 우산", "mushroom", WeaponAttackKind.Melee, WeaponConsumeKind.HitWear, WeaponEffectKind.MarkBurst, 1.9f, 25f, 2, 9, effectStrength: 2.5f, effectRadius: 2.2f),
            new Weapon("W054", "MyceliumLoom", "균사 직조틀", "mushroom", WeaponAttackKind.Throw, WeaponConsumeKind.ShotWear, WeaponEffectKind.Thread, 9.0f, 0f, 2, 10, throwSpeed: 13f, effectStrength: 2.6f),
        };

        /// <summary>개편 전 ID로 찾는다. 공용(W001~W009)은 개편판과 동작이 같아 카탈로그에서 찾는다.</summary>
        public static Weapon ById(string id)
        {
            foreach (Weapon weapon in Weapons)
            {
                if (string.Equals(weapon.Id, id, StringComparison.Ordinal))
                {
                    return weapon;
                }
            }

            return WeaponCatalog.ById(id);
        }
    }
}
