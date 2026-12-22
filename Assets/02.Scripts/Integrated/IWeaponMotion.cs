using CUBE.Player;
using UnityEngine;
using PlayerInput = CUBE.Player.PlayerInput;

namespace CUBE.Integrated
{
    /// <summary>
    /// 무기를 든 동안의 동작 방식 하나(입력·판정 시점·연출). 전투 본체는 이 인터페이스만 부른다.
    /// 근접 콤보는 <see cref="ComboWeaponMotion"/>. 활·마법처럼 방식이 다른 무기는 새 구현을 더한다.
    /// </summary>
    internal interface IWeaponMotion
    {
        Sprite Icon { get; }

        string DisplayName { get; }

        string Summary { get; }

        string Help { get; }

        /// <summary>자원을 읽는다. 실패하면 이 무기는 들 수 없다.</summary>
        bool Load();

        /// <summary>한 프레임 진행하고, 이 무기가 가져간 입력을 뺀 나머지를 돌려준다.</summary>
        PlayerInput Tick(PlayerInput input, Camera camera, float deltaTime);

        /// <summary>삼면 코어를 그리기 직전에 코어의 반응을 정한다.</summary>
        void ReactCore();

        /// <summary>플레이어 그림을 정한 뒤에 무기를 그린다.</summary>
        void Present(Camera camera);

        /// <summary>카메라 자리를 정한 뒤에 무기의 카메라 반응을 더한다.</summary>
        void ApplyCamera(Camera camera);

        /// <summary>손에서 내려놓는다: 진행 중인 것을 버리고 그림을 감춘다.</summary>
        void Stop();

        /// <summary>자원을 돌려준다. 다시 쓰려면 새로 만든다.</summary>
        void Release();
    }
}
