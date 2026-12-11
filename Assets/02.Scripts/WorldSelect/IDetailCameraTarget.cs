using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>확대 화면 카메라(<see cref="WorldSelectCamera"/>)가 따라가는 대상. 탐험 지형과 평지 작업장이 같은 구도를 쓰게 한다.</summary>
    public interface IDetailCameraTarget
    {
        /// <summary>화면 세로 절반이 담는 월드 높이.</summary>
        float ViewHalfHeight { get; }

        /// <summary>방위각 <paramref name="yaw"/>(도)에서의 카메라 회전.</summary>
        Quaternion DetailCameraRotation(float yaw);

        /// <summary>카메라가 볼 점.</summary>
        Vector3 CameraFocus(Quaternion cameraRotation);
    }
}
