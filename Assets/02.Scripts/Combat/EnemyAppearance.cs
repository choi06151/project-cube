using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>몬스터별 외형. <see cref="EnemyBrain"/> 의 상태를 읽어 자세를 그리기만 하고 규칙을 바꾸지 않는다.</summary>
    public abstract class EnemyAppearance : MonoBehaviour
    {
        /// <summary>다시 태어날 때 자세를 초기화한다.</summary>
        public abstract void ResetPose();

        /// <summary>현재 상태를 화면에 반영한다. 위치(x, z)는 <see cref="EnemyActor"/> 가 옮긴다.</summary>
        public abstract void Render(EnemyBrain brain, float deltaTime);
    }
}
