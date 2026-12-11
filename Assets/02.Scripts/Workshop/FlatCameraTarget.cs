using CUBE.Integrated;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Workshop
{
    /// <summary>탐험 확대 화면과 같은 피치·화면 크기로 평지의 플레이어를 따라가는 카메라 대상.</summary>
    internal sealed class FlatCameraTarget : IDetailCameraTarget
    {
        // SlotExplorer.CameraFocus 와 같은 비율: 초점을 화면 위쪽으로 조금 올려 앞이 더 보이게 한다.
        private const float LookAhead = 0.1f;

        private readonly DetailPlayer _player;

        public FlatCameraTarget(DetailPlayer player)
        {
            _player = player;
        }

        public float ViewHalfHeight => SlotExplorer.DefaultViewHalfHeightValue;

        public Quaternion DetailCameraRotation(float yaw) => Quaternion.Euler(SlotExplorer.DetailPitch, yaw, 0f);

        public Vector3 CameraFocus(Quaternion cameraRotation)
        {
            Vector3 screenUp = Vector3.ProjectOnPlane(cameraRotation * Vector3.up, Vector3.up).normalized;
            return _player.Position + (screenUp * (ViewHalfHeight * LookAhead));
        }
    }
}
