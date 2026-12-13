using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 일반 적의 공통 장면 연결. 몬스터마다 수치·이동·공격·외형만 바꿔 끼우고,
    /// 갱신 순서는 <see cref="CombatArena"/> 가 정한다.
    /// </summary>
    public abstract class EnemyActor : MonoBehaviour
    {
        [SerializeField] private EnemyAppearance _appearance;
        [SerializeField] private int _wanderSeed = 7;

        [Header("발사체 공격을 쓰는 적만")]
        [SerializeField] private Texture2D _shotTexture;
        [SerializeField] private Texture2D _shotShadowTexture;

        private Vector3 _home;
        private bool _hasHome;

        /// <summary>전투 상태.</summary>
        public EnemyBrain Brain { get; private set; }

        /// <summary>플레이어 공격이 맞는 몸 반지름.</summary>
        public abstract float BodyRadius { get; }

        public Texture2D ShotTexture => _shotTexture;

        public Texture2D ShotShadowTexture => _shotShadowTexture;

        /// <summary>런타임 통합 장면에서 외형과 발사체 표시를 연결한다.</summary>
        public void Configure(EnemyAppearance appearance, Texture2D shotTexture = null, Texture2D shotShadowTexture = null)
        {
            _appearance = appearance;
            _shotTexture = shotTexture;
            _shotShadowTexture = shotShadowTexture;
        }

        /// <summary>배회 난수 씨앗을 바꾼다. 떼가 똑같이 움직이지 않게 할 때 쓴다. <see cref="Respawn"/> 전에 부른다.</summary>
        public void SetWanderSeed(int seed)
        {
            _wanderSeed = seed;
        }

        /// <summary>처음 자리에서 새 상태로 시작한다. 인스펙터에서 바꾼 수치도 이때 반영된다.</summary>
        public void Respawn()
        {
            if (!_hasHome)
            {
                _home = transform.position;
                _hasHome = true;
            }

            Brain = new EnemyBrain(
                CreateStats(), CreateMovement(), CreateAttack(), new CombatVector(_home.x, _home.z), _wanderSeed);
            _appearance.ResetPose();
            Present(0f);
        }

        /// <summary>다시 태어날 자리를 바꾼다(지형 위 평지로 옮길 때). 다음 <see cref="Respawn"/> 부터 이 자리가 기준이다.</summary>
        public void Relocate(Vector3 position)
        {
            transform.position = position;
            _home = position;
            _hasHome = true;
        }

        /// <summary>상태를 화면에 반영한다.</summary>
        public void Present(float deltaTime)
        {
            transform.position = new Vector3(Brain.Position.X, _home.y, Brain.Position.Z);
            _appearance.Render(Brain, deltaTime);
        }

        protected abstract EnemyStats CreateStats();

        protected abstract IEnemyMovement CreateMovement();

        protected abstract IEnemyAttack CreateAttack();
    }
}
