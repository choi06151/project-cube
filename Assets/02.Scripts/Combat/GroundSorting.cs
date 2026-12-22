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

        // 지형(순서 0)보다 늘 뒤에 그려지게 하는 바탕값. 음수가 되면 지형이 나중에 그려져 깊이를 무시하는 효과의 발아래쪽을 덮는다.
        private const int Base = 16000;
        // 카메라 자리를 이 간격으로 끊어 기준으로 삼는다. 한 프레임 안에서 카메라가 움직여도 서로의 앞뒤가 어긋나지 않는다.
        private const float AnchorStep = 64f;
        private const int Reach = 14000;

        /// <summary>멀수록 작은 순서. 월드 좌표를 그대로 쓰면 큐브의 절반에서 음수가 되고 16비트를 넘으므로 카메라 둘레를 기준으로 잰다.</summary>
        public static int Order(Vector3 groundPosition, Camera camera)
        {
            Vector3 forward = camera.transform.forward;
            forward.y = 0f;
            forward.Normalize();
            float anchor = Mathf.Round(Vector3.Dot(camera.transform.position, forward) / AnchorStep) * AnchorStep;
            float distance = Vector3.Dot(groundPosition, forward) - anchor;
            return Base - Mathf.Clamp(Mathf.RoundToInt(distance * 100f), -Reach, Reach);
        }
    }
}
