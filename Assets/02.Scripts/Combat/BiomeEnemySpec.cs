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
    /// 군계별 일반 적 한 종의 시험용 수치 묶음(docs/design/군계별-적-도감.md 27종 중 초원·숲·설원 9종).
    /// PROVISIONAL(확정 아님): 도감이 공격 예고 시간·피해를 미정으로 두었으므로, 기존 도약/씨앗 공격 규칙에 끼워 맞춘 시험값이다.
    /// 종 고유 행동(왕겨 기둥에 뿔 걸림, 그림자 찌르기 등)은 아직 없다.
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

        /// <summary>Resources/Enemies/&lt;Slug&gt; 시트 이름.</summary>
        public string Slug { get; }

        public string Name { get; }

        public int MaxHealth { get; }

        public float BodyRadius { get; }

        public BiomeEnemyMove Move { get; }

        public float ApproachSpeed { get; }

        public float StopDistance { get; }

        public float Telegraph { get; }

        public float Recover { get; }

        /// <summary>도약/돌진 공격(높이 0 이면 지면 돌진). 씨앗 공격과 둘 중 하나만 쓴다.</summary>
        public LeapAttack Leap { get; private set; }

        /// <summary>true 면 씨앗(콩) 발사체 공격을 쓴다.</summary>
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

        /// <summary>시험 전장에서 순서대로 만나는 군계 묶음.</summary>
        public static readonly BiomeEnemySpec[][] Rosters =
        {
            new[] // 초원 · 풍차 마을
            {
                new BiomeEnemySpec("bison", "왕겨 들소", 8, 0.75f, BiomeEnemyMove.Glide, 1.8f, 1.8f, 0.9f, 1.4f).WithLeap(3.2f, 4.2f, 0.5f, 0f),
                new BiomeEnemySpec("sparrow", "콩깍지 참새", 3, 0.4f, BiomeEnemyMove.Hop, 1.8f, 3.2f, 0.8f, 1.3f).WithShot(2f),
                new BiomeEnemySpec("weasel", "멍석 족제비", 4, 0.45f, BiomeEnemyMove.Glide, 2.6f, 1.4f, 0.7f, 1.2f).WithLeap(2.6f, 3.2f, 0.3f, 0.5f),
            },
            new[] // 숲 · 수관 다리집
            {
                new BiomeEnemySpec("monkey", "매듭원숭이", 5, 0.5f, BiomeEnemyMove.Glide, 2.2f, 1.6f, 0.8f, 1.2f).WithLeap(3f, 3.6f, 0.45f, 1f),
                new BiomeEnemySpec("beetle", "껍질 사슴벌레", 8, 0.6f, BiomeEnemyMove.Glide, 1.4f, 1.5f, 0.9f, 1.2f).WithLeap(2.2f, 2.4f, 0.6f, 0f),
                new BiomeEnemySpec("marten", "휘파람 담비", 4, 0.45f, BiomeEnemyMove.Glide, 2.4f, 1.5f, 0.8f, 1.2f).WithLeap(2.8f, 3.4f, 0.35f, 0f),
            },
            new[] // 설원 · 이글루 숙영지
            {
                new BiomeEnemySpec("hare", "눈삽 토끼", 3, 0.4f, BiomeEnemyMove.Hop, 2.2f, 1.4f, 0.8f, 1.2f).WithLeap(2.4f, 2.8f, 0.35f, 0.9f),
                new BiomeEnemySpec("owl", "굴뚝 눈올빼미", 4, 0.45f, BiomeEnemyMove.Glide, 1.6f, 2.5f, 0.9f, 1.5f).WithLeap(4f, 5f, 0.6f, 0.3f),
                new BiomeEnemySpec("hound", "서릿발 사냥개", 6, 0.55f, BiomeEnemyMove.Glide, 2.8f, 1.5f, 0.7f, 1.1f).WithLeap(3f, 3.6f, 0.4f, 0f),
            },
        };
    }
}
