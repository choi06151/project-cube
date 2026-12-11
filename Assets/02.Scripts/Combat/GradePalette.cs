using CUBE.Loot;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 등급선 색을 정하는 한 곳(docs/design/아이템-등장-등급-외곽선.md). 바닥 무기·상자 보상·작업장 목록이 모두 여기를 읽는다.
    /// </summary>
    public static class GradePalette
    {
        // PROVISIONAL(확정 아님): 디렉터 지정 색(회백·파랑·보라·빨강·노랑)의 화면 비교용 sRGB 후보. 실제 배율 캡처를 보고 조정한다.
        private static readonly Color32 CommonColor = new(0xD9, 0xDA, 0xDB, 0xFF);
        private static readonly Color32 RareColor = new(0x53, 0x99, 0xFF, 0xFF);
        private static readonly Color32 EpicColor = new(0xB5, 0x7A, 0xFF, 0xFF);
        private static readonly Color32 LegendaryColor = new(0xFF, 0x57, 0x57, 0xFF);
        private static readonly Color32 MythicColor = new(0xFF, 0xD8, 0x4A, 0xFF);

        /// <summary>등급선 sRGB 색.</summary>
        public static Color32 ColorOf(ItemGrade grade)
        {
            return grade switch
            {
                ItemGrade.Rare => RareColor,
                ItemGrade.Epic => EpicColor,
                ItemGrade.Legendary => LegendaryColor,
                ItemGrade.Mythic => MythicColor,
                _ => CommonColor,
            };
        }

        /// <summary>IMGUI 서식 글자(&lt;color&gt;)용 16진 색.</summary>
        public static string HexOf(ItemGrade grade)
        {
            Color32 color = ColorOf(grade);
            return $"#{color.r:X2}{color.g:X2}{color.b:X2}";
        }

        /// <summary>작업장 목록에 붙이는 색 입힌 등급 이름.</summary>
        public static string RichName(ItemGrade grade)
        {
            return $"<color={HexOf(grade)}>{ItemGradeCatalog.DisplayName(grade)}</color>";
        }
    }
}
