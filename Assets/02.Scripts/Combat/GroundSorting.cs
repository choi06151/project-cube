using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 도트 스프라이트끼리의 앞뒤를 서 있는 지면 위치로 정한다. 스프라이트는 깊이를 쓰지 않고,
    /// 바닥에 묻히지 않게 카메라 쪽으로 당기는 거리가 서로 달라서 카메라 거리만으로는 앞뒤가 틀린다.
    /// </summary>
    public static class GroundSorting
    {
        /// <summary>바닥에 깔리는 표시(그림자·화살표)는 이 값 근처를 써서 항상 캐릭터 아래에 그린다.</summary>
        public const int GroundLayer = -30000;

        public static int Order(Vector3 groundPosition, Camera camera)
        {
            Vector3 forward = camera.transform.forward;
            forward.y = 0f;
            return -Mathf.RoundToInt(Vector3.Dot(groundPosition, forward.normalized) * 100f);
        }
    }
}
