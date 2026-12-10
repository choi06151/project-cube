using CUBE.Combat;

namespace CUBE.CombatView
{
    /// <summary>군계 적이 쓰는 이동 방식(기존 이동 규칙 재사용).</summary>
    public enum BiomeEnemyMove
    {
        Glide,
        Hop,
    }

    /// <summary>
    /// 전체 9군계 일반 적 27종의 시험용 수치 묶음(docs/design/군계별-적-도감.md).
    /// PROVISIONAL(확정 아님): 공격 예고 시간·피해량은 플레이 검증용 시험값이다.
    /// </summary>
    public sealed class BiomeEnemySpec
    {
        public BiomeEnemySpec(string slug, string name, int maxHealth, float bodyRadius, BiomeEnemyMove move, float approachSpeed, float stopDistance, float telegraph, float recover)
        {
            Slug = slug;
            Name = name;
            MaxHealth = maxHealth;
            BodyRadius = bodyRadius;
            Move = move;
            ApproachSpeed = approachSpeed;
            StopDistance = stopDistance;
            Telegraph = telegraph;
            Recover = recover;
        }

        public string Slug { get; }

        public string Name { get; }

        public int MaxHealth { get; }

        public float BodyRadius { get; }

        public BiomeEnemyMove Move { get; }

        public float ApproachSpeed { get; }

        public float StopDistance { get; }

        public float Telegraph { get; }

        public float Recover { get; }

        public LeapAttack Leap { get; private set; }

        public bool Ranged { get; private set; }

        public float RetreatDistance { get; private set; }

        public BiomeEnemySpec WithLeap(float trigger, float distance, float seconds, float height)
        {
            Leap = new LeapAttack(trigger, distance, seconds, height, BodyRadius);
            return this;
        }

        public BiomeEnemySpec WithShot(float retreatDistance)
        {
            Ranged = true;
            RetreatDistance = retreatDistance;
            return this;
        }

        /// <summary>9군계 순서(Grass, Forest, Snow, Ice, Volcano, Lake, Desert, Crystal, Mushroom) × 3종 = 27종.</summary>
        public static readonly BiomeEnemySpec[][] Rosters =
        {
            new[] // 0: 초원 · 풍차 마을
            {
                new BiomeEnemySpec("bison", "왕겨 들소", 8, 0.75f, BiomeEnemyMove.Glide, 1.8f, 1.8f, 0.9f, 1.4f).WithLeap(3.2f, 4.2f, 0.5f, 0f),
                new BiomeEnemySpec("sparrow", "콩깍지 참새", 3, 0.4f, BiomeEnemyMove.Hop, 1.8f, 3.2f, 0.8f, 1.3f).WithShot(2f),
                new BiomeEnemySpec("weasel", "멍석 족제비", 4, 0.45f, BiomeEnemyMove.Glide, 2.6f, 1.4f, 0.7f, 1.2f).WithLeap(2.6f, 3.2f, 0.3f, 0.5f),
            },
            new[] // 1: 숲 · 수관 다리집
            {
                new BiomeEnemySpec("monkey", "매듭원숭이", 5, 0.5f, BiomeEnemyMove.Glide, 2.2f, 1.6f, 0.8f, 1.2f).WithLeap(3f, 3.6f, 0.45f, 1f),
                new BiomeEnemySpec("beetle", "껍질 사슴벌레", 8, 0.6f, BiomeEnemyMove.Glide, 1.4f, 1.5f, 0.9f, 1.2f).WithLeap(2.2f, 2.4f, 0.6f, 0f),
                new BiomeEnemySpec("marten", "휘파람 담비", 4, 0.45f, BiomeEnemyMove.Glide, 2.4f, 1.5f, 0.8f, 1.2f).WithLeap(2.8f, 3.4f, 0.35f, 0f),
            },
            new[] // 2: 설원 · 이글루 숙영지
            {
                new BiomeEnemySpec("hare", "눈삽 토끼", 3, 0.4f, BiomeEnemyMove.Hop, 2.2f, 1.4f, 0.8f, 1.2f).WithLeap(2.4f, 2.8f, 0.35f, 0.9f),
                new BiomeEnemySpec("owl", "굴뚝 눈올빼미", 4, 0.45f, BiomeEnemyMove.Glide, 1.6f, 2.5f, 0.9f, 1.5f).WithLeap(4f, 5f, 0.6f, 0.3f),
                new BiomeEnemySpec("hound", "서릿발 사냥개", 6, 0.55f, BiomeEnemyMove.Glide, 2.8f, 1.5f, 0.7f, 1.1f).WithLeap(3f, 3.6f, 0.4f, 0f),
            },
            new[] // 3: 빙판 · 유빙 나루
            {
                new BiomeEnemySpec("seal", "썰매턱 물범", 6, 0.6f, BiomeEnemyMove.Glide, 2.0f, 2.0f, 0.85f, 1.3f).WithLeap(3.8f, 5.0f, 0.55f, 0f),
                new BiomeEnemySpec("heron", "얼음송곳 왜가리", 4, 0.45f, BiomeEnemyMove.Hop, 1.9f, 2.4f, 0.8f, 1.4f).WithLeap(3.0f, 3.4f, 0.35f, 0.6f),
                new BiomeEnemySpec("crayfish", "닻집게 가재", 7, 0.6f, BiomeEnemyMove.Glide, 1.5f, 1.6f, 0.9f, 1.3f).WithLeap(2.3f, 2.5f, 0.4f, 0f),
            },
            new[] // 4: 화산 · 현무암 제련소
            {
                new BiomeEnemySpec("toad", "풀무 두꺼비", 7, 0.65f, BiomeEnemyMove.Hop, 1.3f, 2.6f, 0.95f, 1.4f).WithShot(1.8f),
                new BiomeEnemySpec("slag_beetle", "슬래그 갑충", 9, 0.65f, BiomeEnemyMove.Glide, 1.4f, 1.5f, 0.9f, 1.3f).WithLeap(2.2f, 2.6f, 0.5f, 0f),
                new BiomeEnemySpec("ember_swallow", "불티 제비", 3, 0.4f, BiomeEnemyMove.Glide, 2.8f, 2.6f, 0.75f, 1.2f).WithLeap(4.2f, 5.2f, 0.45f, 0.5f),
            },
            new[] // 5: 호수 · 말뚝 어촌
            {
                new BiomeEnemySpec("mudskipper", "물총 망둑이", 4, 0.45f, BiomeEnemyMove.Hop, 1.8f, 3.0f, 0.8f, 1.3f).WithShot(2.2f),
                new BiomeEnemySpec("hermit_crab", "통발 소라게", 8, 0.6f, BiomeEnemyMove.Glide, 1.3f, 1.5f, 0.9f, 1.3f).WithLeap(2.1f, 2.3f, 0.5f, 0f),
                new BiomeEnemySpec("otter", "그물코 수달", 5, 0.5f, BiomeEnemyMove.Glide, 2.4f, 2.0f, 0.8f, 1.2f).WithLeap(3.0f, 3.5f, 0.4f, 0.3f),
            },
            new[] // 6: 사막 · 대상 우물역
            {
                new BiomeEnemySpec("sand_lizard", "모래돛 도마뱀", 5, 0.5f, BiomeEnemyMove.Glide, 2.7f, 1.8f, 0.75f, 1.1f).WithLeap(3.2f, 4.0f, 0.4f, 0f),
                new BiomeEnemySpec("scorpion", "물동이 전갈", 6, 0.55f, BiomeEnemyMove.Glide, 1.9f, 1.7f, 0.85f, 1.3f).WithLeap(2.6f, 3.0f, 0.35f, 0.2f),
                new BiomeEnemySpec("vulture", "천막 독수리", 4, 0.5f, BiomeEnemyMove.Glide, 2.1f, 2.8f, 0.9f, 1.4f).WithLeap(4.4f, 5.2f, 0.5f, 0.6f),
            },
            new[] // 7: 수정 지대 · 공명 종탑
            {
                new BiomeEnemySpec("crystal_goat", "음차 산양", 6, 0.55f, BiomeEnemyMove.Hop, 2.2f, 1.8f, 0.85f, 1.3f).WithLeap(3.0f, 3.8f, 0.45f, 0.3f),
                new BiomeEnemySpec("mirror_moth", "거울날 나방", 4, 0.45f, BiomeEnemyMove.Glide, 2.0f, 3.0f, 0.8f, 1.3f).WithShot(2.4f),
                new BiomeEnemySpec("quartz_snail", "석영 소라", 7, 0.55f, BiomeEnemyMove.Glide, 1.2f, 2.8f, 0.95f, 1.5f).WithShot(1.8f),
            },
            new[] // 8: 버섯 숲 · 포자 건조장
            {
                new BiomeEnemySpec("puff_possum", "말불 주머니쥐", 4, 0.45f, BiomeEnemyMove.Hop, 2.1f, 2.6f, 0.8f, 1.3f).WithShot(2.4f),
                new BiomeEnemySpec("mycelium_spider", "균사 실거미", 5, 0.5f, BiomeEnemyMove.Glide, 2.3f, 1.8f, 0.8f, 1.2f).WithLeap(3.0f, 3.4f, 0.4f, 0.5f),
                new BiomeEnemySpec("lamp_snail", "갓등 달팽이", 6, 0.55f, BiomeEnemyMove.Glide, 1.6f, 1.8f, 0.85f, 1.3f).WithLeap(3.2f, 4.0f, 0.5f, 0f),
            },
        };
    }
}
