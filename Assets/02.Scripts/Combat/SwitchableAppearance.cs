using CUBE.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CUBE.CombatView
{
    /// <summary>시험 장면용: V 키로 외형 후보(2D 도트 / 3D 복셀)를 바꿔 가며 비교한다. 전투 상태는 그대로다.</summary>
    public sealed class SwitchableAppearance : EnemyAppearance
    {
        [SerializeField] private EnemyAppearance[] _looks;

        private int _index;

        public override void ResetPose()
        {
            foreach (EnemyAppearance look in _looks)
            {
                look.gameObject.SetActive(true);
                look.ResetPose();
            }

            ShowCurrent();
        }

        public override void Render(EnemyBrain brain, float deltaTime) => _looks[_index].Render(brain, deltaTime);

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.vKey.wasPressedThisFrame)
            {
                _index = (_index + 1) % _looks.Length;
                ShowCurrent();
            }
        }

        private void ShowCurrent()
        {
            for (int i = 0; i < _looks.Length; i++)
            {
                _looks[i].gameObject.SetActive(i == _index);
            }
        }
    }
}
