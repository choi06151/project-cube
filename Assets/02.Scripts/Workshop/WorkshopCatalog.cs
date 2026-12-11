using System;
using System.Collections.Generic;
using CUBE.CombatView;
using CUBE.World;

namespace CUBE.Workshop
{
    /// <summary>실제 적 명단(<see cref="BiomeEnemySpec.Rosters"/>)을 이름·ID로 찾는다. 항목을 따로 복사해 두지 않는다.</summary>
    public static class WorkshopCatalog
    {
        /// <summary>탐험에 나오는 일반 적 전부(군계 순서).</summary>
        public static IEnumerable<BiomeEnemySpec> Enemies
        {
            get
            {
                foreach (BiomeEnemySpec[] roster in BiomeEnemySpec.Rosters)
                {
                    foreach (BiomeEnemySpec spec in roster)
                    {
                        yield return spec;
                    }
                }
            }
        }

        /// <summary>적 종류 ID로 찾는다. 없으면 null.</summary>
        public static BiomeEnemySpec EnemyBySlug(string slug)
        {
            foreach (BiomeEnemySpec spec in Enemies)
            {
                if (spec.Slug == slug)
                {
                    return spec;
                }
            }

            return null;
        }

        /// <summary>그 적이 사는 군계 이름.</summary>
        public static string BiomeNameOf(BiomeEnemySpec spec)
        {
            for (int i = 0; i < BiomeEnemySpec.Rosters.Length; i++)
            {
                if (Array.IndexOf(BiomeEnemySpec.Rosters[i], spec) >= 0)
                {
                    return BiomeMap.DisplayName((BiomeKind)i);
                }
            }

            return string.Empty;
        }

        /// <summary>검색어가 ID나 이름에 들어 있는가. 빈 검색어는 모두 맞는다.</summary>
        public static bool Matches(string query, string id, string name)
        {
            string needle = query.Trim();
            return needle.Length == 0
                || id.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
