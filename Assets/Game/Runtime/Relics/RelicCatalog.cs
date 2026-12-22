using System.Collections.Generic;
using CUBE.Loot;

namespace CUBE.Relics
{
    /// <summary>
    /// 게임에서 작동하는 유물 목록. 기준은 docs/design/정예-유물-도감-v2.md 이고, 만든 것만 여기에 올린다.
    /// </summary>
    public static class RelicCatalog
    {
        public const string RubberHeart = "C02";
        public const string TridentTip = "C03";
        public const string HawkEye = "C04";
        public const string ReturnRing = "C05";
        public const string MeteorChart = "C06";
        public const string GiantBelt = "C09";
        public const string FallingMoon = "C12";
        public const string TwinShadow = "C15";
        public const string ThousandCuts = "C17";
        public const string HeavenWrath = "C24";
        public const string ClockworkBomber = "C25";
        public const string ShadowLegion = "C30";

        private static readonly RelicEntry[] Entries =
        {
            new(TridentTip, "삼지창 촉", ItemGrade.Epic, "칼날", "공격이 세 갈래 부채꼴로 나간다. 근접 무기는 검기 세 줄기를 날린다."),
            new(RubberHeart, "고무 심장", ItemGrade.Rare, "거신", "투사체와 검기가 벽에서 두 번 튕기고, 튕길 때마다 피해가 25% 커진다."),
            new(HawkEye, "사냥매의 눈", ItemGrade.Epic, "인형", "투사체와 검기가 가까운 적을 쫓아간다. 근접 공격은 더 멀리서 파고든다."),
            new(ReturnRing, "되돌이 고리", ItemGrade.Legendary, "칼날", "투사체와 검기가 끝점에서 손으로 되돌아오며 한 번 더 벤다."),
            new(GiantBelt, "거인의 벨트", ItemGrade.Epic, "거신", "무기, 투사체, 폭발이 2배로 커지고 적을 더 세게 밀친다."),
            new(TwinShadow, "쌍둥이 그림자", ItemGrade.Epic, "칼날·인형", "공격하면 0.2초 뒤 그림자가 같은 공격을 되풀이한다(피해 50%)."),
            new(MeteorChart, "유성우 성도", ItemGrade.Mythic, "태양", "공격이 맞을 때마다 별똥별 다섯 발이 그 자리에 쏟아진다."),
            new(FallingMoon, "떨어지는 달", ItemGrade.Mythic, "거신", "열 번 맞히거나 특수기를 쓰면 거대한 달 조각이 앞에 떨어져 폭발한다."),
            new(HeavenWrath, "천벌", ItemGrade.Mythic, "폭풍", "4초마다 젖음, 화상, 중독, 동결에 걸린 모든 적에게 황금 벼락이 떨어진다."),
            new(ThousandCuts, "천 개의 칼자국", ItemGrade.Legendary, "칼날", "맞힐 때마다 자국이 쌓이고, 열 번째에 그동안 준 피해만큼 폭발한다."),
            new(ShadowLegion, "그림자 군단", ItemGrade.Mythic, "인형", "처치한 적의 그림자가 일어나 15초 동안 함께 싸운다(최대 여섯)."),
            new(ClockworkBomber, "태엽 폭탄병", ItemGrade.Rare, "인형·탐험", "태엽 병정이 주기적으로 걸어 나가 적을 유인하고 달라붙어 자폭한다."),
        };

        /// <summary>작동하는 유물 전부(시험판 표시 순서).</summary>
        public static IReadOnlyList<RelicEntry> All => Entries;

        /// <summary>없으면 null.</summary>
        public static RelicEntry Find(string id)
        {
            foreach (RelicEntry entry in Entries)
            {
                if (entry.Id == id)
                {
                    return entry;
                }
            }

            return null;
        }
    }
}
