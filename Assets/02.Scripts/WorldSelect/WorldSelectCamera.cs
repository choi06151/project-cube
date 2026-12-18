using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 월드 선택 장면의 카메라와 조명 전환: 큐브 전체 화면 맞춤, 슬롯으로 줌인·줌아웃, 상세 지면의 아이소메트릭 시점.
    /// 어느 단계인지는 호출한 쪽이 정하고 이 클래스는 카메라·조명 값만 바꾼다.
    /// </summary>
    public sealed class WorldSelectCamera
    {
        // PROVISIONAL(확정 아님): 큐브를 이만큼(직교 크기)까지 확대한 뒤 상세 지면으로 바꾼다.
        private const float CubeZoomSize = 0.3f;
        private const float DetailCameraDistance = 150f;
        private const float DefaultDetailYaw = 45f;
        // PROVISIONAL: 확대 화면 원근 카메라의 세로 시야각(도). 작을수록 직교에 가깝고 클수록 원근이 강하다.
        private const float DetailFieldOfView = 30f;

        // PROVISIONAL(확정 아님): 공전 최고 속도(도/초)와 가감속 시간, 초점 추적 시간, 추적이 뒤처질 수 있는 최대 거리(보이는 반높이 비율).
        private const float OrbitMaxDegreesPerSecond = 70f;
        private const float OrbitSmoothSeconds = 0.35f;
        private const float FollowSmoothSeconds = 0.45f;
        private const float FollowMaxLagFraction = 0.35f;
        // PROVISIONAL(확정 아님): 뒤처짐이 상한을 넘었을 때 초과분을 줄이는 속도(1/초). 클수록 빨리 따라잡는다.
        // 값은 CameraFollowSettings 에셋에서 시작 때 한 번 받는다(없거나 잘못되면 기본값 CameraFollowRate.Default).
        private float _lagCatchUpRate = CameraFollowRate.Default;

        private float _yaw = DefaultDetailYaw;
        private float _orbitVelocity;
        private float _orbitSmoothVelocity;
        private Vector3 _followFocus;
        private Vector3 _followVelocity;
        private bool _followValid;
        private Quaternion _detailRotation;
        private bool _detailRotationValid;
        private SlotExplorer _viewOwner;
        private int _viewVersion;
        private Quaternion _viewRotation = Quaternion.identity;

        private readonly float _overviewNearClip;

        private readonly Camera _camera;
        private readonly Light _sun;
        private readonly Vector3 _overviewPosition;
        private readonly float _overviewFarClip;
        private readonly Quaternion _overviewRotation;
        private readonly Vector3 _overviewFocus;
        private readonly float _distance;

        /// <summary>산이 상자 밖으로 솟는 높이(슬롯 한 변 = 1). 개요 카메라가 에베레스트까지 담도록 늘린다.</summary>
        public float Protrusion { get; set; }
        private readonly Quaternion _overviewSunRotation;
        private readonly Color _overviewBackground;

        /// <summary>
        /// 카메라 추적 설정을 적용한다(시작 때 한 번, 재시작 적용). 에셋이 없으면 기본값을 유지하고, 값이 범위 밖이면 진단 한 번과 함께 기본값을 쓴다.
        /// </summary>
        public void ApplyFollowSettings(CameraFollowSettings settings)
        {
            if (settings == null)
            {
                _lagCatchUpRate = CameraFollowRate.Default;
                return;
            }

            _lagCatchUpRate = CameraFollowRate.Resolve(settings.LagCatchUpRate, out bool usedDefault);
            if (usedDefault)
            {
                Debug.LogWarning(
                    $"CameraFollowSettings '{settings.name}': 따라잡기 속도 {settings.LagCatchUpRate} 는 범위({CameraFollowRate.Min}~{CameraFollowRate.Max}) 밖이라 기본값 {CameraFollowRate.Default} 를 쓴다.",
                    settings);
            }
        }

        /// <summary>현재 카메라 위치·회전·배경·태양을 "큐브 전체 화면"의 기준으로 기억한다.</summary>
        public WorldSelectCamera(Camera camera)
        {
            _camera = camera;
            _overviewPosition = camera.transform.position;
            _overviewFarClip = camera.farClipPlane;
            _overviewNearClip = camera.nearClipPlane;
            _overviewRotation = camera.transform.rotation;
            foreach (Light sceneLight in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (sceneLight.type == LightType.Directional)
                {
                    _sun = sceneLight;
                    break;
                }
            }

            _distance = Vector3.Dot(-_overviewPosition, camera.transform.forward);
            _overviewFocus = _overviewPosition + (camera.transform.forward * _distance);
            if (_sun != null)
            {
                _overviewSunRotation = _sun.transform.rotation;
            }

            _overviewBackground = camera.backgroundColor;
        }

        public Camera Camera => _camera;

        /// <summary>확대 화면 카메라의 방위각(도). 45가 기본이고 Q/E 로 플레이어를 중심으로 돈다.</summary>
        public float DetailYaw
        {
            get => _yaw;
            set
            {
                // 면 전환·진입처럼 한 번에 바뀌어야 하는 값이라 속도와 추적 위치도 같이 끊는다.
                _yaw = value;
                _orbitVelocity = 0f;
                _orbitSmoothVelocity = 0f;
                _followValid = false;
                _detailRotationValid = false;
            }
        }

        /// <summary>방위각을 기본값으로 되돌린다.</summary>
        public void ResetDetailYaw()
        {
            DetailYaw = DefaultDetailYaw;
        }

        /// <summary>면을 넘을 때 방위각 변화를 이어 붙여 카메라 회전 보간을 유지한다.</summary>
        public void AdjustDetailYaw(float delta)
        {
            _yaw = Mathf.Repeat(_yaw + delta, 360f);
        }

        /// <summary>
        /// 확대 화면 카메라를 한 프레임 앞으로 보낸다(프레임당 한 번만 부른다).
        /// 공전은 목표 속도로 부드럽게 가속·감속하고, 초점은 플레이어를 천천히 따라간다.
        /// </summary>
        /// <param name="orbit">공전 입력(-1 ~ 1, 1 = 시계 방향).</param>
        public void AdvanceDetail(float deltaTime, float orbit, IDetailCameraTarget explorer)
        {
            _orbitVelocity = Mathf.SmoothDamp(
                _orbitVelocity, orbit * OrbitMaxDegreesPerSecond, ref _orbitSmoothVelocity, OrbitSmoothSeconds, Mathf.Infinity, deltaTime);
            if (Mathf.Abs(_orbitVelocity) < 0.01f && orbit == 0f)
            {
                _orbitVelocity = 0f;
            }

            _yaw = Mathf.Repeat(_yaw + (_orbitVelocity * deltaTime), 360f);
            FollowViewRotation(explorer);

            Quaternion targetRotation = explorer.DetailCameraRotation(_yaw);
            if (!_detailRotationValid)
            {
                _detailRotation = targetRotation;
                _detailRotationValid = true;
            }
            else
            {
                _detailRotation = Quaternion.Slerp(_detailRotation, targetRotation, 1f - Mathf.Exp(-12f * deltaTime));
            }

            Vector3 target = explorer.CameraFocus(_detailRotation);
            if (!_followValid)
            {
                _followFocus = target;
                _followVelocity = Vector3.zero;
                _followValid = true;
                return;
            }

            _followFocus = Vector3.SmoothDamp(_followFocus, target, ref _followVelocity, FollowSmoothSeconds, Mathf.Infinity, deltaTime);

            // 아주 빨리 달려도 플레이어가 화면 밖으로 밀리지 않게 뒤처지는 거리에 상한을 둔다.
            float maxLag = explorer.ViewHalfHeight * FollowMaxLagFraction;
            Vector3 lag = _followFocus - target;
            if (lag.magnitude > maxLag)
            {
                // 바닥이 한 번에 깊어지는 곳(굴 입구·구덩이 가장자리)에서 목표가 크게 뛰면 한 프레임에 상한까지 끌어당기는 대신
                // 초과분만 빠르게 줄여, 카메라가 순간이동(확 바뀜)하지 않게 한다. PROVISIONAL(확정 아님).
                Vector3 limited = target + (lag.normalized * maxLag);
                _followFocus = Vector3.Lerp(_followFocus, limited, CameraFollowRate.CatchUpFactor(_lagCatchUpRate, deltaTime));
                _followVelocity = Vector3.zero;
            }
        }

        // 탐험 화면은 면을 넘을 때 확대 공간 전체를 돌린다(SlotExplorer.ViewRotation). 지형과 함께 카메라가 기억한 회전·초점도
        // 같은 만큼 돌려야 화면이 이어진다(돌리지 않으면 부드러운 추적이 90° 휘돈다).
        private void FollowViewRotation(IDetailCameraTarget target)
        {
            if (target is not SlotExplorer explorer)
            {
                _viewOwner = null;
                return;
            }

            if (_viewOwner != explorer)
            {
                _viewOwner = explorer;
                _viewVersion = explorer.ViewVersion;
                _viewRotation = explorer.ViewRotation;
                return;
            }

            if (_viewVersion == explorer.ViewVersion)
            {
                return;
            }

            Quaternion delta = explorer.ViewRotation * Quaternion.Inverse(_viewRotation);
            _viewVersion = explorer.ViewVersion;
            _viewRotation = explorer.ViewRotation;
            _detailRotation = delta * _detailRotation;
            _followFocus = delta * _followFocus;
            _followVelocity = delta * _followVelocity;
        }

        // PROVISIONAL(확정 아님): 지형 색이 하얗게 날리지 않는 조명 값. 칸이 작아 실시간 그림자는 가장자리가 깨져 끈다.
        public void ApplyOverviewLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f, 0.58f, 0.68f);
            if (_sun != null)
            {
                _sun.intensity = 0.95f;

                // 2026-12-13 큐브 전체 화면 3차: 큐브 화면에도 태양 그림자(나무·건물·산이 땅에 드리움). PROVISIONAL(확정 아님).
                _sun.shadows = LightShadows.Soft;
            }
        }

        // 큐브를 감싸는 구의 반지름을 쓰므로 어느 방향으로 돌아가도 잘리지 않는다.
        public float FitSize(float spacing)
        {
            float half = spacing + 0.5f;
            float reach = Mathf.Sqrt(((half + Protrusion) * (half + Protrusion)) + (2f * spacing * spacing));
            float radius = Mathf.Max(half * 1.7321f, reach) * 1.08f;
            return Mathf.Max(radius, radius / Mathf.Max(_camera.aspect, 0.01f));
        }

        /// <summary>화면 비율(가로·세로 모두)에 맞춰 큐브 전체가 들어오도록 직교 카메라 크기를 맞춘다.</summary>
        public void FitOverview(float spacing)
        {
            if (_camera == null || !_camera.orthographic)
            {
                return;
            }

            _camera.orthographicSize = FitSize(spacing);
        }

        /// <summary>amount 0 = 큐브 전체, 1 = 진입 지점 가까이. 클릭한 면이 바닥이 되도록 돌아간다.</summary>
        public void ShowZoom(float amount, SlotExplorer explorer, float spacing)
        {
            Quaternion rotation = Quaternion.Slerp(_overviewRotation, explorer.CubeCameraRotation, amount);

            // 크기는 비율로 보간해야 확대 속도가 일정하게 느껴진다.
            float fit = FitSize(spacing);
            float size = fit * Mathf.Pow(CubeZoomSize / fit, amount);

            // 보는 점은 화면에 보이는 범위가 줄어드는 만큼 옮겨야 목표가 화면 밖으로 밀리지 않는다.
            float travel = Mathf.InverseLerp(fit, CubeZoomSize, size);
            Vector3 focus = Vector3.Lerp(_overviewFocus, explorer.CubeFocus, travel);
            _camera.orthographic = true;
            _camera.nearClipPlane = _overviewNearClip;
            _camera.orthographicSize = size;
            _camera.transform.SetPositionAndRotation(focus - (rotation * Vector3.forward * _distance), rotation);
        }

        /// <summary>상세 지면의 아이소메트릭 카메라. 도착 직후에는 조금 멀리서 다가가 확대가 이어지는 느낌을 준다.</summary>
        /// <param name="arrival">도착 진행도(0~1).</param>
        public void ShowDetail(float arrival, IDetailCameraTarget explorer)
        {
            Quaternion rotation = _detailRotationValid ? _detailRotation : explorer.DetailCameraRotation(DetailYaw);
            _camera.farClipPlane = DetailCameraDistance * 3f;
            float eased = arrival * arrival * (3f - (2f * arrival));
            float halfHeight = Mathf.Lerp(SlotExplorer.ArrivalViewHalfHeight, explorer.ViewHalfHeight, eased);

            // 원근 카메라: 초점에서 보이는 반높이가 halfHeight 가 되는 거리에 둔다(직교일 때와 같은 구도, 멀수록 작아져 입체감).
            float fieldOfView = explorer is SlotExplorer slot && slot.FieldOfViewOverride > 0f ? slot.FieldOfViewOverride : DetailFieldOfView;
            _camera.orthographic = false;
            _camera.fieldOfView = fieldOfView;
            _camera.nearClipPlane = 0.3f;
            float distance = halfHeight / Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);
            Vector3 focus = _followValid ? _followFocus : explorer.CameraFocus(rotation);
            _camera.transform.SetPositionAndRotation(focus - (rotation * Vector3.forward * distance), rotation);
        }

        /// <summary>상세 지면의 하늘색·조명으로 바꾼다(DioramaTestScene 과 같다).</summary>
        public void ApplyDetailLook()
        {
            _camera.backgroundColor = new Color(0.74f, 0.88f, 0.98f);
            RenderSettings.ambientLight = new Color(0.78f, 0.78f, 0.86f);
            if (_sun != null)
            {
                _sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                _sun.color = new Color(1f, 0.96f, 0.9f);
                _sun.intensity = 1.1f;
                _sun.shadows = LightShadows.Soft;
            }
        }

        /// <summary>큐브 전체 화면의 배경·태양 방향·조명으로 되돌린다.</summary>
        public void RestoreOverviewLook()
        {
            _camera.farClipPlane = _overviewFarClip;
            _camera.backgroundColor = _overviewBackground;
            if (_sun != null)
            {
                _sun.transform.rotation = _overviewSunRotation;
            }

            ApplyOverviewLighting();
        }
    }
}
