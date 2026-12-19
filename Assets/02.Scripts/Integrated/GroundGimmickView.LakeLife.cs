using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>호수 수중 연출(기포·물고기 그림자). 반짝임 풀(<c>Spark</c>)은 본 클래스와 공유한다.</summary>
    internal sealed partial class GroundGimmickView
    {
        // 수중 연출(2026-12-19, 디렉터 요청): 호수 바닥에서 올라오는 기포와 바닥을 천천히 지나가는 물고기 그림자. 플레이어가 호수 위에 있을 때만 둘레에 만든다.
        // PROVISIONAL(확정 아님): 간격·개수·크기·투명도는 시험값.
        private const float BubbleInterval = 0.45f;
        private const float FishInterval = 3.2f;
        private const int FishMax = 4;
        private const float LakeLifeRadiusBlocks = 14f;
        private float _bubbleClock;
        private float _fishClock;
        private int _fishAlive;

        private void TickLakeLife(SlotExplorer explorer, Vector3 playerPos, float deltaTime)
        {
            explorer.ToFaceCoords(playerPos, out float faceU, out float faceV);
            if (!explorer.TryLakeBedPoint(Mathf.FloorToInt(faceU), Mathf.FloorToInt(faceV), out _, out _, out _))
            {
                return;
            }

            _bubbleClock += deltaTime;
            if (_bubbleClock >= BubbleInterval)
            {
                _bubbleClock = 0f;
                if (TryRandomLakeColumn(explorer, faceU, faceV, out Vector3 bed, out Vector3 water, out int carve) && carve >= 2)
                {
                    float rise = Vector3.Distance(bed, water);
                    Spark s = TakeSpark();
                    s.Flat = true;
                    s.Life = s.MaxLife = Mathf.Clamp(rise / 0.5f, 0.8f, 2.2f);
                    s.Velocity = Vector3.zero;
                    s.Drift = _faceUp * (rise / s.MaxLife);
                    s.ScaleRate = Vector3.zero;
                    s.PeakAlpha = 0.55f;
                    s.Body.position = bed + (_faceUp * 0.05f);
                    s.Body.rotation = Quaternion.identity;
                    s.Body.localScale = Vector3.one * Random.Range(0.06f, 0.11f);
                    SetColor(s.BodyRenderer, new Color(0.85f, 0.97f, 1f, 0.55f));
                    s.Body.gameObject.SetActive(true);
                }
            }

            _fishClock += deltaTime;
            if (_fishClock >= FishInterval && _fishAlive < FishMax)
            {
                _fishClock = 0f;
                if (TryRandomLakeColumn(explorer, faceU, faceV, out Vector3 bed, out _, out int carve) && carve >= 2)
                {
                    Vector3 heading = Vector3.ProjectOnPlane(Random.onUnitSphere, _faceUp).normalized;
                    if (heading.sqrMagnitude > 0.01f)
                    {
                        Spark s = TakeSpark();
                        s.Flat = true;
                        s.Life = s.MaxLife = Random.Range(5f, 8f);
                        s.Velocity = Vector3.zero;
                        s.Drift = heading * 0.5f;
                        s.ScaleRate = Vector3.zero;
                        s.PeakAlpha = 0.32f;
                        s.Body.position = bed + (_faceUp * 0.06f);
                        s.Body.rotation = Quaternion.LookRotation(heading, _faceUp);
                        s.Body.localScale = new Vector3(0.20f, 0.02f, 0.50f);
                        SetColor(s.BodyRenderer, new Color(0.04f, 0.14f, 0.2f, 0.32f));
                        s.Body.gameObject.SetActive(true);
                        _fishAlive++;
                        s.OnEnd = () => _fishAlive = Mathf.Max(0, _fishAlive - 1);
                    }
                }
            }
        }

        private static bool TryRandomLakeColumn(SlotExplorer explorer, float faceU, float faceV, out Vector3 bed, out Vector3 water, out int carve)
        {
            int u = Mathf.FloorToInt(faceU + Random.Range(-LakeLifeRadiusBlocks, LakeLifeRadiusBlocks));
            int v = Mathf.FloorToInt(faceV + Random.Range(-LakeLifeRadiusBlocks, LakeLifeRadiusBlocks));
            return explorer.TryLakeBedPoint(u, v, out bed, out water, out carve);
        }
    }
}
