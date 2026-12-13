using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.World;

namespace CUBE.Workshop
{
    /// <summary>실제 적 명단(<see cref="EnemyCatalog"/>)을 이름·ID로 찾는다. 항목을 따로 복사해 두지 않는다.</summary>
    public static class WorkshopCatalog
    {
        /// <summary>탐험에 나오는 일반 적 전부(군계 순서).</summary>
        public static IEnumerable<EnemyKind> Enemies => EnemyCatalog.All;

        /// <summary>적 종류 ID로 찾는다. 없으면 null.</summary>
        public static EnemyKind EnemyBySlug(string slug) => EnemyCatalog.BySlug(slug);

        /// <summary>그 적이 사는 군계 이름.</summary>
        public static string BiomeNameOf(EnemyKind kind) => kind != null ? BiomeMap.DisplayName(kind.Biome) : string.Empty;

        /// <summary>역할 이름(떼·돌격·사수·중장).</summary>
        public static string RoleNameOf(EnemyKind kind)
        {
            switch (kind.Role)
            {
                case EnemyRole.Swarm:
                    return "떼";
                case EnemyRole.Charger:
                    return "돌격";
                case EnemyRole.Shooter:
                    return "사수";
                default:
                    return "중장";
            }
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
