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
            bool underground = _cutaway != null;
            SetUndergroundLighting(underground);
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

        private void SetUndergroundLighting(bool underground)
        {
            if (underground == _dimmed)
            {
                return;
            }

            if (underground)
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
                RenderSettings.ambientLight = UndergroundAmbient;
                if (_sun != null)
                {
                    _savedSunIntensity = _sun.intensity;
                    _sun.intensity = _savedSunIntensity * UndergroundSunScale;
                }
            }
            else
            {
                RenderSettings.ambientLight = _savedAmbient;
                if (_sun != null)
                {
                    _sun.intensity = _savedSunIntensity;
                }
            }

            _dimmed = underground;
        }
    }
}
