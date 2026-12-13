using CUBE.World;

namespace CUBE.Combat
{
    /// <summary>
    /// 일반 적 한 종의 정의(docs/design/적-도감-개편.md). 수치는 모두 PROVISIONAL(확정 아님) 시험값이다.
    /// 화면 쪽은 <see cref="Slug"/> 로 도트 시트를 찾고 나머지는 여기서 만든 수치·이동·공격을 그대로 쓴다.
    /// </summary>
    public sealed class EnemyKind
    {
        private float _leapTrigger;
        private float _leapDistance;
        private float _leapSeconds;
        private float _leapHeight;
        private float _leapHitRadius;
        private float _shotTrigger;
        private float _shotSpeed;
        private float _shotRange;
        private float _shotRadius;
        private int _shotCount = 1;
        private float _shotInterval;
        private float _shotSpread;
        private float _wallStunSeconds;

        public EnemyKind(
            string slug, string name, BiomeKind biome, EnemyRole role, float size, int maxHealth, float bodyRadius,
            EnemyMoveStyle move, float approachSpeed, float stopDistance, float telegraphSeconds, float recoverSeconds)
        {
            Slug = slug;
            Name = name;
            Biome = biome;
            Role = role;
            Size = size;
            MaxHealth = maxHealth;
            BodyRadius = bodyRadius;
            Move = move;
            ApproachSpeed = approachSpeed;
            StopDistance = stopDistance;
            TelegraphSeconds = telegraphSeconds;
            RecoverSeconds = recoverSeconds;
        }

        /// <summary>도트 시트 파일 이름이자 작업장·기록의 ID.</summary>
        public string Slug { get; }

        public string Name { get; }

        public BiomeKind Biome { get; }

        public EnemyRole Role { get; }

        /// <summary>플레이어 키를 1 로 본 대략의 높이. 외형 크기와 체력 바 높이에 쓴다.</summary>
        public float Size { get; }

        public int MaxHealth { get; }

        public float BodyRadius { get; }

        public EnemyMoveStyle Move { get; }

        public float ApproachSpeed { get; }

        public float StopDistance { get; }

        public float TelegraphSeconds { get; }

        public float RecoverSeconds { get; }

        /// <summary>한 번 맞혔을 때 깎는 체력.</summary>
        public int Damage { get; private set; } = 1;

        /// <summary>탄을 쏘는가.</summary>
        public bool Ranged { get; private set; }

        /// <summary>대상이 이 거리 안으로 붙으면 물러난다. 0 이면 물러나지 않는다.</summary>
        public float RetreatDistance { get; private set; }

        /// <summary>몸으로 뛰어드는 공격을 쓴다. <paramref name="hitRadius"/> 가 0 이면 몸 반지름을 쓴다.</summary>
        public EnemyKind WithLeap(float trigger, float distance, float seconds, float height, float hitRadius = 0f)
        {
            Ranged = false;
            _leapTrigger = trigger;
            _leapDistance = distance;
            _leapSeconds = seconds;
            _leapHeight = height;
            _leapHitRadius = hitRadius > 0f ? hitRadius : BodyRadius;
            return this;
        }

        /// <summary>제자리에서 탄을 쏘는 공격을 쓴다.</summary>
        public EnemyKind WithShot(float retreatDistance, float trigger = 4.5f, float speed = 7f, float range = 6.5f, float radius = 0.2f)
        {
            Ranged = true;
            RetreatDistance = retreatDistance;
            _shotTrigger = trigger;
            _shotSpeed = speed;
            _shotRange = range;
            _shotRadius = radius;
            return this;
        }

        /// <summary>한 번에 여러 발을 쏜다. <see cref="WithShot"/> 뒤에 부른다. 각도 360 은 사방이다.</summary>
        public EnemyKind WithVolley(int shots, float interval, float spreadDegrees)
        {
            _shotCount = shots;
            _shotInterval = interval;
            _shotSpread = spreadDegrees;
            return this;
        }

        /// <summary>달려들다 벽에 박으면 이 시간만큼 비틀거린다.</summary>
        public EnemyKind WithWallStun(float seconds)
        {
            _wallStunSeconds = seconds;
            return this;
        }

        public EnemyKind WithDamage(int damage)
        {
            Damage = damage;
            return this;
        }

        /// <summary>
        /// 분열 변이가 죽을 때 나오는 조각: 같은 종의 작고 약한 개체. 공격 방식은 그대로다.
        /// PROVISIONAL(확정 아님): 크기 0.6배, 체력 3분의 1.
        /// </summary>
        public EnemyKind Fragment()
        {
            const float Scale = 0.6f;
            var piece = new EnemyKind(
                Slug, Name, Biome, Role, Size * Scale, System.Math.Max(1, MaxHealth / 3), BodyRadius * Scale,
                Move, ApproachSpeed, StopDistance, TelegraphSeconds, RecoverSeconds)
            {
                Damage = Damage,
                Ranged = Ranged,
                RetreatDistance = RetreatDistance,
                _leapTrigger = _leapTrigger,
                _leapDistance = _leapDistance,
                _leapSeconds = _leapSeconds,
                _leapHeight = _leapHeight,
                _leapHitRadius = _leapHitRadius * Scale,
                _shotTrigger = _shotTrigger,
                _shotSpeed = _shotSpeed,
                _shotRange = _shotRange,
                _shotRadius = _shotRadius,
                _shotCount = _shotCount,
                _shotInterval = _shotInterval,
                _shotSpread = _shotSpread,
                _wallStunSeconds = _wallStunSeconds,
            };
            return piece;
        }

        public EnemyStats CreateStats()
        {
            bool rooted = Move == EnemyMoveStyle.Rooted;
            return new EnemyStats
            {
                MaxHealth = MaxHealth,
                Damage = Damage,
                ApproachSpeed = ApproachSpeed,
                WanderSpeed = ApproachSpeed * 0.35f,
                StopDistance = StopDistance,
                RetreatDistance = rooted ? 0f : RetreatDistance,
                DetectRange = Ranged ? 6f : 5f,
                LoseRange = Ranged ? 8.5f : 7.5f,
                TelegraphSeconds = TelegraphSeconds,
                WallStunSeconds = Ranged ? 0f : _wallStunSeconds,
                RecoverSeconds = RecoverSeconds,

                // 뿌리 박힌 적과 중장은 맞아도 밀리지 않는다.
                KnockbackDistance = rooted || Role == EnemyRole.Heavy ? 0f : 0.5f,
                SquashAmount = Role == EnemyRole.Heavy ? 0.12f : 0.3f,
            };
        }

        public IEnemyMovement CreateMovement()
        {
            switch (Move)
            {
                case EnemyMoveStyle.Hop:
                    return new HopMovement();
                case EnemyMoveStyle.Rooted:
                    return new RootedMovement();
                default:
                    return new GlideMovement();
            }
        }

        public IEnemyAttack CreateAttack()
        {
            if (Ranged && _shotCount > 1)
            {
                return new VolleyShot(_shotTrigger, _shotSpeed, _shotRange, _shotRadius, _shotCount, _shotInterval, _shotSpread);
            }

            return Ranged
                ? new SeedShot(_shotTrigger, _shotSpeed, _shotRange, _shotRadius, 0.25f)
                : new LeapAttack(_leapTrigger, _leapDistance, _leapSeconds, _leapHeight, _leapHitRadius);
        }
    }
}
