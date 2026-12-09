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
