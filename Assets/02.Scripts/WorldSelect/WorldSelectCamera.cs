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

        /// <summary>현재 카메라 위치·회전·배경·태양을 "큐브 전체 화면"의 기준으로 기억한다.</summary>
        public WorldSelectCamera(Camera camera)
        {
            _camera = camera;
            _overviewPosition = camera.transform.position;
            _overviewFarClip = camera.farClipPlane;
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

        // PROVISIONAL(확정 아님): 지형 색이 하얗게 날리지 않는 조명 값. 칸이 작아 실시간 그림자는 가장자리가 깨져 끈다.
        public void ApplyOverviewLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f, 0.58f, 0.68f);
            if (_sun != null)
            {
                _sun.intensity = 0.95f;
                _sun.shadows = LightShadows.None;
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
            _camera.orthographicSize = size;
            _camera.transform.SetPositionAndRotation(focus - (rotation * Vector3.forward * _distance), rotation);
        }

        /// <summary>상세 지면의 아이소메트릭 카메라. 도착 직후에는 조금 멀리서 다가가 확대가 이어지는 느낌을 준다.</summary>
        /// <param name="arrival">도착 진행도(0~1).</param>
        public void ShowDetail(float arrival, SlotExplorer explorer)
        {
            Quaternion rotation = Quaternion.Euler(35.264f, 45f, 0f);
            _camera.farClipPlane = DetailCameraDistance * 3f;
            float eased = arrival * arrival * (3f - (2f * arrival));
            _camera.orthographicSize = Mathf.Lerp(SlotExplorer.ArrivalViewHalfHeight, explorer.ViewHalfHeight, eased);
            _camera.transform.SetPositionAndRotation(
                explorer.Focus - (rotation * Vector3.forward * DetailCameraDistance),
                rotation);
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
