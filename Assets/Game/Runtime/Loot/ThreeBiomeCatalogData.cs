using System;
using System.Collections.Generic;
using CUBE.Relics;

namespace CUBE.Loot
{
    /// <summary>
    /// 전체 9군계 누적 아이템 카탈로그: 9군계 × 20종(180종) + 공용 100종 = 280종.
    /// 기준: docs/design/누적-아이템-도감-개편.md, docs/design/공용-누적-아이템-도감-개편.md(디렉터 교체 결정 2026-12-12).
    /// 표 내용은 <see cref="ItemRosterData"/> 에 생성돼 있다.
    /// </summary>
    public static class ThreeBiomeCatalogData
    {
        private static ItemCatalog _catalog;
        private static Dictionary<string, ItemRosterEntry> _byId;

        /// <summary>9군계 180종 + 공용 100종 = 280종 카탈로그.</summary>
        public static ItemCatalog Catalog => _catalog ??= Build();

        /// <summary>표시용 한글 이름. 목록에 없으면 ID를 돌려준다.</summary>
        public static string NameOf(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return string.Empty;
            }

            return Find(id)?.Name ?? RelicCatalog.Find(id)?.Name ?? id;
        }

        /// <summary>도감 표기 번호(초원-01, G001). 목록에 없으면 빈 문자열.</summary>
        public static string BookNumberOf(string id) => Find(id)?.BookNumber ?? string.Empty;

        /// <summary>도감의 계열 칸 순서대로의 계열. 첫 계열이 스탯 한 줄을 정한다. 목록에 없으면 빈 목록.</summary>
        public static IReadOnlyList<ItemFamily> FamiliesOf(string id) => Find(id)?.Families ?? Array.Empty<ItemFamily>();

        /// <summary>누적 아이템 HUD·획득 알림용 효과 문장(도감 효과 칸). 목록에 없으면 빈 문자열.</summary>
        public static string DescriptionOf(string id) => Find(id)?.Effect ?? RelicCatalog.Find(id)?.Effect ?? string.Empty;

        /// <summary>도감 등급. 목록에 없으면 false.</summary>
        internal static bool TryGetGrade(string id, out ItemGrade grade)
        {
            ItemRosterEntry entry = Find(id);
            grade = entry?.Grade ?? ItemGrade.Common;
            return entry != null;
        }

        private static ItemRosterEntry Find(string id)
        {
            if (id == null)
            {
                return null;
            }

            if (_byId == null)
            {
                var map = new Dictionary<string, ItemRosterEntry>(ItemRosterData.Entries.Length, StringComparer.Ordinal);
                foreach (ItemRosterEntry entry in ItemRosterData.Entries)
                {
                    map.Add(entry.Id, entry);
                }

                _byId = map;
            }

            return _byId.TryGetValue(id, out ItemRosterEntry found) ? found : null;
        }

        private static ItemCatalog Build()
        {
            var list = new List<ItemDefinition>(ItemRosterData.Entries.Length);
            foreach (ItemRosterEntry entry in ItemRosterData.Entries)
            {
                list.Add(new ItemDefinition(entry.Id, entry.Pool, entry.BiomeId));
            }

            return new ItemCatalog(list);
        }
    }
}
