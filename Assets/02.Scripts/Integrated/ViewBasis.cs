using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// 지금 카메라가 보는 "화면 오른쪽·화면 위"를 지면(XZ) 위 방향으로 돌려준다.
    /// 카메라 방위각이 45도일 때 오른쪽 = (1,0,-1), 위 = (1,0,1)로 예전 고정값과 같고, 카메라가 돌면 함께 돈다.
    /// </summary>
    public static class ViewBasis
    {
        /// <summary>화면 오른쪽이 가리키는 지면 방향(길이 1).</summary>
        public static Vector3 Right(Camera camera)
        {
            Vector3 right = camera.transform.right;
            right.y = 0f;
            return right.normalized;
        }

        /// <summary>화면 위가 가리키는 지면 방향(길이 1).</summary>
        public static Vector3 Up(Camera camera)
        {
            Vector3 forward = camera.transform.forward;
            forward.y = 0f;
            return forward.normalized;
        }
    }
}
