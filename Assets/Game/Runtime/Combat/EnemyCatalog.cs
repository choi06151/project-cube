using System.Collections.Generic;
using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>
    /// 일반 적 개편판 명단: 9군계 × 역할 4종 = 36종(docs/design/적-도감-개편.md, 디렉터 채택 2026-12-12).
    /// PROVISIONAL(확정 아님): 모든 수치는 플레이 검증용 시험값이다. 역할별 기본값에서 종마다 조금씩만 다르다.
    /// </summary>
    public static class EnemyCatalog
    {
        private const int RoleCount = 4;

        private static readonly EnemyKind[] Kinds =
        {
            // 초원
            Swarm("field_mouse", "들쥐 도적단", BiomeKind.Grass, 0.4f, EnemyMoveStyle.Glide, 3.2f, 0.25f),
            Charger("gale_ram", "돌풍 숫양", BiomeKind.Grass, 1.0f, 8, 6.2f, 0f),
            Rooted("sunflower_archer", "해바라기 사수", BiomeKind.Grass, 1.3f, 5).WithVolley(3, 0.18f, 0f),
            Heavy("windmill_golem", "풍차 골렘", BiomeKind.Grass, 2.5f, 30, 1.0f),

            // 숲
            Swarm("fang_wolf", "송곳니 늑대 무리", BiomeKind.Forest, 0.6f, EnemyMoveStyle.Glide, 3.3f, 0.35f),
            Charger("antler_stag", "큰뿔 사슴", BiomeKind.Forest, 1.3f, 7, 5.0f, 1.4f),
            Rooted("pinecone_owl", "솔방울 부엉이", BiomeKind.Forest, 0.8f, 4),
            Heavy("treant", "나무 정령", BiomeKind.Forest, 2.8f, 34, 0.9f),

            // 설원
            Swarm("snowman", "꼬마 눈사람단", BiomeKind.Snow, 0.5f, EnemyMoveStyle.Glide, 3.0f, 0f),
            Charger("frost_wolf", "서리 늑대", BiomeKind.Snow, 1.1f, 7, 6.4f, 0f),
            Shooter("baby_mammoth", "꼬마 매머드", BiomeKind.Snow, 1.0f, 6, EnemyMoveStyle.Glide, 1.6f, 2.4f).WithVolley(3, 0.12f, 24f),
            Heavy("yeti", "설인", BiomeKind.Snow, 2.8f, 34, 1.1f),

            // 빙판
            Swarm("sled_penguin", "펭귄 썰매단", BiomeKind.Ice, 0.5f, EnemyMoveStyle.Glide, 3.4f, 0f),
            Charger("icebreaker_bear", "쇄빙 북극곰", BiomeKind.Ice, 1.3f, 9, 7.0f, 0f),
            Shooter("snow_jelly", "눈꽃 해파리", BiomeKind.Ice, 0.9f, 4, EnemyMoveStyle.Glide, 1.4f, 1.8f).WithVolley(6, 0f, 360f),
            Heavy("musk_ox", "빙벽 사향소", BiomeKind.Ice, 2.3f, 36, 0.9f),

            // 화산
            Swarm("ember_imp", "불씨 도깨비", BiomeKind.Volcano, 0.4f, EnemyMoveStyle.Hop, 3.0f, 0.5f),
            Charger("lava_lizard", "용암 도마뱀", BiomeKind.Volcano, 1.0f, 8, 5.6f, 0f),
            Shooter("volcano_turtle", "화산 거북", BiomeKind.Volcano, 0.9f, 7, EnemyMoveStyle.Glide, 1.0f, 0f),
            Heavy("obsidian_golem", "흑요석 골렘", BiomeKind.Volcano, 2.8f, 38, 1.0f),

            // 호수
            Swarm("plump_frog", "통통 개구리단", BiomeKind.Lake, 0.5f, EnemyMoveStyle.Hop, 3.0f, 0.9f),
            Charger("pike", "창꼬치", BiomeKind.Lake, 0.6f, 6, 7.0f, 0.4f),
            Shooter("pelican", "물폭탄 펠리컨", BiomeKind.Lake, 1.2f, 5, EnemyMoveStyle.Glide, 2.2f, 2.0f),
            Heavy("turtle_knight", "거북 기사", BiomeKind.Lake, 2.2f, 34, 1.0f),

            // 사막
            Swarm("scarab", "풍뎅이 떼", BiomeKind.Desert, 0.3f, EnemyMoveStyle.Glide, 3.4f, 0.2f),
            Charger("ostrich", "질주 타조", BiomeKind.Desert, 1.5f, 7, 7.0f, 0f),
            Rooted("cactus_archer", "선인장 사수", BiomeKind.Desert, 1.4f, 6).WithVolley(8, 0f, 360f),
            Heavy("mummy_general", "미라 장군", BiomeKind.Desert, 2.6f, 32, 1.1f),

            // 수정 지대
            Swarm("crystal_bat", "수정 박쥐 떼", BiomeKind.Crystal, 0.4f, EnemyMoveStyle.Glide, 3.5f, 0.6f),
            Charger("thunder_lynx", "번개 살쾡이", BiomeKind.Crystal, 0.9f, 6, 5.2f, 0.5f),
            Shooter("prism_eye", "프리즘 눈알", BiomeKind.Crystal, 1.0f, 4, EnemyMoveStyle.Glide, 1.2f, 0f),
            Heavy("crystal_golem", "수정 골렘", BiomeKind.Crystal, 2.6f, 34, 1.0f),

            // 버섯 숲
            Swarm("mushroom_trooper", "꼬마 버섯병", BiomeKind.Mushroom, 0.5f, EnemyMoveStyle.Glide, 2.9f, 0f),
            Charger("pill_bug", "버섯 공벌레", BiomeKind.Mushroom, 0.9f, 8, 4.8f, 1.6f),
            Rooted("spore_cannon", "포자 대포", BiomeKind.Mushroom, 1.5f, 6),
            Heavy("mushroom_giant", "버섯 거인", BiomeKind.Mushroom, 3.0f, 40, 0.8f),
        };

        private static readonly Dictionary<string, EnemyKind> BySlugMap = BuildSlugMap();

        /// <summary>36종 전부. 군계 순서(<see cref="BiomeKind"/>), 군계 안에서는 떼·돌격·사수·중장 순서다.</summary>
        public static IReadOnlyList<EnemyKind> All => Kinds;

        /// <summary>그 군계의 4종(떼·돌격·사수·중장 순서).</summary>
        public static IReadOnlyList<EnemyKind> OfBiome(BiomeKind biome)
        {
            return new System.ArraySegment<EnemyKind>(Kinds, (int)biome * RoleCount, RoleCount);
        }

        public static EnemyKind Of(BiomeKind biome, EnemyRole role) => Kinds[(int)biome * RoleCount + (int)role];

        /// <summary>없으면 null.</summary>
        public static EnemyKind BySlug(string slug)
        {
            return slug != null && BySlugMap.TryGetValue(slug, out EnemyKind kind) ? kind : null;
        }

        // 떼: 약하고 빠르다. 짧게 달려들어 찌른다.
        private static EnemyKind Swarm(string slug, string name, BiomeKind biome, float size, EnemyMoveStyle move, float speed, float leapHeight)
        {
            return new EnemyKind(slug, name, biome, EnemyRole.Swarm, size, 2, 0.28f, move, speed, 0.9f, 0.45f, 0.9f)
                .WithLeap(1.6f, 1.8f, 0.22f, leapHeight, 0.3f);
        }

        // 돌격: 멀리서 멈춰 예고하고 직선으로 길게 달려든다. 빗나가면 오래 쉰다.
        private static EnemyKind Charger(string slug, string name, BiomeKind biome, float size, int health, float distance, float leapHeight)
        {
            return new EnemyKind(slug, name, biome, EnemyRole.Charger, size, health, 0.55f, EnemyMoveStyle.Glide, 2.2f, 3.2f, 0.9f, 1.8f)
                .WithLeap(4.6f, distance, distance / 12f, leapHeight, 0.6f)
                .WithWallStun(1.6f);
        }

        // 사수: 거리를 벌리며 쏜다.
        private static EnemyKind Shooter(string slug, string name, BiomeKind biome, float size, int health, EnemyMoveStyle move, float speed, float retreat)
        {
            return new EnemyKind(slug, name, biome, EnemyRole.Shooter, size, health, 0.45f, move, speed, 3.4f, 0.9f, 1.4f)
                .WithShot(retreat);
        }

        // 뿌리 박힌 사수: 못 움직이는 대신 멀리까지 쏜다.
        private static EnemyKind Rooted(string slug, string name, BiomeKind biome, float size, int health)
        {
            return new EnemyKind(slug, name, biome, EnemyRole.Shooter, size, health, 0.45f, EnemyMoveStyle.Rooted, 0f, 0f, 1.0f, 1.4f)
                .WithShot(0f, 5.8f, 7.5f, 8f);
        }

        // 중장: 느리게 다가와 넓게 내려친다.
        private static EnemyKind Heavy(string slug, string name, BiomeKind biome, float size, int health, float speed)
        {
            return new EnemyKind(slug, name, biome, EnemyRole.Heavy, size, health, 1.0f, EnemyMoveStyle.Glide, speed, 1.7f, 1.1f, 1.6f)
                .WithLeap(2.7f, 1.0f, 0.3f, 0f, 1.5f)
                .WithDamage(2);
        }

        private static Dictionary<string, EnemyKind> BuildSlugMap()
        {
            var map = new Dictionary<string, EnemyKind>(Kinds.Length);
            foreach (EnemyKind kind in Kinds)
            {
                map.Add(kind.Slug, kind);
            }

            return map;
        }
    }
}
