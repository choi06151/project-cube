using System.Collections.Generic;
using CUBE.Loot;

namespace CUBE.CombatView
{
    /// <summary>
    /// 시험용 아이템 목록: 초원 전용 20종(도감 001~108 중 초원 절)뿐이다. 공용 100종은 목록이 아직 없어 비어 있다.
    /// PROVISIONAL(확정 아님): 도감 전체를 읽는 카탈로그 데이터 파일이 생기면 이 파일은 지운다.
    /// 아이콘은 <c>Resources/Items/&lt;id&gt;</c>.
    /// </summary>
    public static class TestLootData
    {
        public const string BiomeId = "grass";

        private static readonly (string Id, string Name)[] GrassItems =
        {
            ("001", "고무 심장"),
            ("003", "산양의 마디뼈"),
            ("013", "제비꼬리 매듭"),
            ("020", "종이 풍차"),
            ("021", "화살고슴 밤송이"),
            ("026", "역추 시계"),
            ("035", "황금 누에"),
            ("041", "양치기 호각"),
            ("055", "풍향계 깃"),
            ("056", "허리 굽은 초"),
            ("076", "바람개비 방패"),
            ("099", "회전목마 말굽"),
            ("101", "민들레 풍선"),
            ("102", "메뚜기 용수철"),
            ("103", "들쥐 창고열쇠"),
            ("104", "도깨비풀 고리"),
            ("105", "종달새 목청"),
            ("106", "건초 베개"),
            ("107", "이리 송곳니"),
            ("108", "해시계 씨앗"),
        };

        private static ItemCatalog _catalog;

        public static ItemCatalog Catalog => _catalog ??= Build();

        /// <summary>표시용 이름. 목록에 없으면 id 를 그대로 돌려준다.</summary>
        public static string NameOf(string id)
        {
            foreach ((string itemId, string name) in GrassItems)
            {
                if (itemId == id)
                {
                    return name;
                }
            }

            return id;
        }

        private static ItemCatalog Build()
        {
            var list = new List<ItemDefinition>();
            foreach ((string id, _) in GrassItems)
            {
                list.Add(new ItemDefinition(id, ItemPool.Biome, BiomeId));
            }

            return new ItemCatalog(list);
        }
    }
}
