using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>지하 조명: 굴 안에서 햇빛·주변광을 줄이고 가까운 횃불에 실제 불빛을 건다.</summary>
    public sealed partial class DetailWorld
    {
        /// <summary>
        /// 지하에 있으면 햇빛·주변광을 줄이고 가까운 횃불 몇 개에 실제 불빛을 건다. 매 프레임 불러도 된다.
        /// </summary>
        /// <param name="playerLocal">캐릭터 위치(상세 월드 좌표).</param>
        public void UpdateUnderground(Vector3 playerLocal, float deltaTime)
        {
            // 굴 안팎이 바뀌어도 조명이 한 프레임에 바뀌지 않게 0~1 비율로 서서히 옮긴다(디렉터 2026-12-16).
            // 지하 조명을 원하는지는 호출하는 쪽(SlotExplorer)이 UndergroundLit 로 정한다. 단면 객체와는 별개의 결정이다.
            _undergroundBlend.Step(UndergroundLit, deltaTime, UndergroundFadeSeconds);
            bool underground = _undergroundBlend.IsUnderground;
            ApplyUndergroundLighting(_undergroundBlend.Value);
            UpdateLantern(underground, playerLocal);
            if (_torchLights != null)
            {
                foreach (Light torchLight in _torchLights)
                {
                    torchLight.intensity = TorchLightIntensity * _undergroundBlend.Value;
                }
            }

            if (!underground)
            {
                if (_torchLights != null && _torchLights[0].enabled)
                {
                    foreach (Light torchLight in _torchLights)
                    {
                        torchLight.enabled = false;
                    }
                }

                return;
            }

            _torchClock -= deltaTime;
            if (_torchClock > 0f)
            {
                return;
            }

            _torchClock = 0.2f;
            if (_torchLights == null)
            {
                _torchLights = new Light[TorchLightCount];
                for (int i = 0; i < TorchLightCount; i++)
                {
                    var holder = new GameObject($"TorchLight {i}");
                    holder.transform.SetParent(_root, false);
                    Light torchLight = holder.AddComponent<Light>();
                    torchLight.type = LightType.Point;
                    torchLight.color = TorchColor;
                    torchLight.range = TorchLightRange;
                    torchLight.intensity = TorchLightIntensity;
                    torchLight.shadows = LightShadows.None;
                    torchLight.enabled = false;
                    _torchLights[i] = torchLight;
                }
            }

            int found = 0;
            float limit = TorchSearchRange * TorchSearchRange;
            foreach (List<Vector3> list in _torches.Values)
            {
                foreach (Vector3 position in list)
                {
                    float distance = (position - playerLocal).sqrMagnitude;
                    if (distance > limit)
                    {
                        continue;
                    }

                    // 가까운 순서로 TorchLightCount 개만 남긴다(작은 배열 삽입 정렬).
                    int slot = found < TorchLightCount ? found : TorchLightCount - 1;
                    if (found >= TorchLightCount && distance >= _nearestDistance[slot])
                    {
                        continue;
                    }

                    if (found < TorchLightCount)
                    {
                        found++;
                    }

                    while (slot > 0 && _nearestDistance[slot - 1] > distance)
                    {
                        _nearestDistance[slot] = _nearestDistance[slot - 1];
                        _nearestTorch[slot] = _nearestTorch[slot - 1];
                        slot--;
                    }

                    _nearestDistance[slot] = distance;
                    _nearestTorch[slot] = position;
                }
            }

            for (int i = 0; i < TorchLightCount; i++)
            {
                _torchLights[i].enabled = i < found;
                if (i < found)
                {
                    _torchLights[i].transform.localPosition = _nearestTorch[i];
                }
            }
        }

        /// <summary>
        /// 플레이어 근처의 동굴 벽 횃불 위치를 가까운 순서로 최대 <paramref name="maxCount"/> 개까지 화면 월드 좌표로 담는다(할당 없음).
        /// 시안 셰이더(<c>VoxelDioramaGraytail</c>)는 유니티 점광원 대신 전역 국소 광원 배열을 읽으므로 그쪽으로 넘길 때 쓴다.
        /// </summary>
        public void CollectNearbyTorches(Vector3 playerLocal, float maxRange, int maxCount, Quaternion viewRotation, List<Vector3> into)
        {
            into.Clear();
            if (!UndergroundLit || maxCount <= 0 || _torches.Count == 0)
            {
                return;
            }

            int cap = Mathf.Min(maxCount, TorchLightCount);
            int found = 0;
            float limit = maxRange * maxRange;
            foreach (List<Vector3> list in _torches.Values)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    Vector3 position = list[i];
                    float distance = (position - playerLocal).sqrMagnitude;
                    if (distance > limit)
                    {
                        continue;
                    }

                    int slot = found < cap ? found : cap - 1;
                    if (found >= cap && distance >= _nearestDistance[slot])
                    {
                        continue;
                    }

                    if (found < cap)
                    {
                        found++;
                    }

                    while (slot > 0 && _nearestDistance[slot - 1] > distance)
                    {
                        _nearestDistance[slot] = _nearestDistance[slot - 1];
                        _nearestTorch[slot] = _nearestTorch[slot - 1];
                        slot--;
                    }

                    _nearestDistance[slot] = distance;
                    _nearestTorch[slot] = position;
                }
            }

            for (int i = 0; i < found; i++)
            {
                into.Add(viewRotation * _nearestTorch[i]);
            }
        }

        // 굴 안에서 캐릭터 머리 위를 따라다니는 손전등. 걷어낸 굴 전체가 같은 밝기로 보이지 않고 가까운 곳에 시선이 모이게 한다.
        private void UpdateLantern(bool underground, Vector3 playerLocal)
        {
            if (_lantern == null)
            {
                if (!underground)
                {
                    return;
                }

                var holder = new GameObject("Lantern");
                holder.transform.SetParent(_root, false);
                _lantern = holder.AddComponent<Light>();
                _lantern.type = LightType.Point;
                _lantern.color = LanternColor;
                _lantern.range = LanternRange;
                _lantern.intensity = LanternIntensity;
                _lantern.shadows = LightShadows.None;
            }

            _lantern.enabled = underground;
            if (underground)
            {
                _lantern.intensity = LanternIntensity * _undergroundBlend.Value;
                _lantern.transform.localPosition = playerLocal + (Vector3.up * LanternHeight);
            }
        }

        // 굴 밖으로 바로 되돌릴 때(월드 정리 등)는 전환 없이 즉시 원래 조명으로 돌린다.
        private void SetUndergroundLighting(bool underground)
        {
            _undergroundBlend.Snap(underground);
            UndergroundLit = underground;
            ApplyUndergroundLighting(_undergroundBlend.Value);
        }

        /// <summary>
        /// 활성 월드에서 물러날 때 전역 주변광·태양을 원래 값으로 돌리고 이 월드의 등불을 끈다. 굴 여부(UndergroundLit)는 건드리지 않아
        /// 다시 활성이 되면 처음부터 서서히 켜진다. 전역 조명은 새 활성 월드가 적용하기 전에 이전 소유자가 먼저 풀어야 한다.
        /// </summary>
        public void ReleaseUndergroundLighting()
        {
            _undergroundBlend.Snap(false);
            ApplyUndergroundLighting(0f);
            UpdateLantern(false, Vector3.zero);
            if (_torchLights != null)
            {
                foreach (Light torchLight in _torchLights)
                {
                    torchLight.intensity = 0f;
                }
            }
        }

        // blend 0 = 지상 조명, 1 = 지하 조명. 0 에서 처음 벗어날 때 지상 값을 저장하고, 0 으로 돌아오면 그대로 복원한다.
        private void ApplyUndergroundLighting(float blend)
        {
            if (blend <= 0f)
            {
                if (_dimmed)
                {
                    RenderSettings.ambientLight = _savedAmbient;
                    if (_sun != null)
                    {
                        _sun.intensity = _savedSunIntensity;
                    }

                    _dimmed = false;
                }

                return;
            }

            if (!_dimmed)
            {
                _sun = RenderSettings.sun;
                if (_sun == null)
                {
                    foreach (Light candidate in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                    {
                        if (candidate.type == LightType.Directional)
                        {
                            _sun = candidate;
                            break;
                        }
                    }
                }

                _savedAmbient = RenderSettings.ambientLight;
                if (_sun != null)
                {
                    _savedSunIntensity = _sun.intensity;
                }

                _dimmed = true;
            }

            RenderSettings.ambientLight = Color.Lerp(_savedAmbient, UndergroundAmbient, blend);
            if (_sun != null)
            {
                _sun.intensity = Mathf.Lerp(_savedSunIntensity, _savedSunIntensity * UndergroundSunScale, blend);
            }
        }
    }
}
