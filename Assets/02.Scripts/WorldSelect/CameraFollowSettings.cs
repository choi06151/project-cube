using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 확대 화면 카메라 추적 설정(편집용 원본). 실행 중에는 시작 때 읽은 값을 쓰며 이 에셋을 바꾸거나 저장하지 않는다.
    /// </summary>
    [CreateAssetMenu(fileName = "CameraFollowSettings", menuName = "CUBE/Camera Follow Settings")]
    public sealed class CameraFollowSettings : ScriptableObject
    {
        [Tooltip("초점 뒤처짐이 상한을 넘었을 때 초과분을 줄이는 속도(1/초, 지수 보간 계수). 클수록 빨리 따라잡는다. 시작할 때 한 번 적용된다. 허용 범위 밖이면 기본값을 쓴다.")]
        [SerializeField] private float _lagCatchUpRate = CameraFollowRate.Default;

        /// <summary>뒤처짐 따라잡기 속도(1/초). 검증 전의 원본 값이다.</summary>
        public float LagCatchUpRate => _lagCatchUpRate;
    }
}
