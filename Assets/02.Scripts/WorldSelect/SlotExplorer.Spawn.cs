using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>처음 설 자리 찾기와 등장.</summary>
    public sealed partial class SlotExplorer
    {
        // 클릭한 슬롯 면의 가운데에서 가까운 순서로 설 수 있는 열을 찾는다.
        private void Spawn(Int3 slotPosition)
        {
            int size = _terrain.SlotSize;
            var slotCenter = new Int3(
                (slotPosition.X * size) + (size / 2),
                (slotPosition.Y * size) + (size / 2),
                (slotPosition.Z * size) + (size / 2));
            Int3 coarseCenter = _faceFrame.ToFaceCell(slotCenter);
            var center = new Int3(
                (coarseCenter.X * DetailWorld.Refine) + (DetailWorld.Refine / 2),
                coarseCenter.Y,
                (coarseCenter.Z * DetailWorld.Refine) + (DetailWorld.Refine / 2));

            _u = center.X + 0.5f;
            _v = center.Z + 0.5f;
            _feet = _surface.HeightAt(center.X, center.Z);
            FindSafeColumn(center.X, center.Z, (size / 2) - SpawnSearchStep, out int safeU, out int safeV);
            FindStandingSpot(safeU, safeV, 20 * DetailWorld.Refine);
            FinishSpawn();
        }

        // 면 규모 지형에서는 슬롯 가운데가 깊은 물·물틈·용암일 수 있다. 같은 슬롯에서 가장 가까운 안전한 열을 찾고, 없으면 가운데를 쓴다.
        private void FindSafeColumn(int centerU, int centerV, int maxRadiusCells, out int safeU, out int safeV)
        {
            int step = SpawnSearchStep * DetailWorld.Refine;
            for (int ring = 0; ring * SpawnSearchStep <= maxRadiusCells; ring++)
            {
                for (int i = -ring; i <= ring; i++)
                {
                    for (int j = -ring; j <= ring; j++)
                    {
                        if (Mathf.Max(Mathf.Abs(i), Mathf.Abs(j)) != ring)
                        {
                            continue;
                        }

                        safeU = centerU + (i * step);
                        safeV = centerV + (j * step);
                        GroundEffect effect = GroundEffects.Evaluate(_surface.ZoneAt(safeU, safeV), WeatherKind.Clear);
                        if (!effect.Blocked && !effect.Floating && effect.BurnPerSecond <= 0f)
                        {
                            return;
                        }
                    }
                }
            }

            safeU = centerU;
            safeV = centerV;
        }

        private bool FindStandingSpot(int centerU, int centerV, int maxRadius)
        {
            for (int radius = 0; radius <= maxRadius; radius++)
            {
                for (int du = -radius; du <= radius; du++)
                {
                    for (int dv = -radius; dv <= radius; dv++)
                    {
                        // 안쪽은 이전 반지름에서 이미 봤다.
                        if (Mathf.Max(Mathf.Abs(du), Mathf.Abs(dv)) != radius)
                        {
                            continue;
                        }

                        int u = centerU + du;
                        int v = centerV + dv;
                        if ((uint)u >= _surface.Width || (uint)v >= _surface.Width)
                        {
                            continue;
                        }

                        if (!_world.IsTrunk(u, v)
                            && _walker.TryStand(u + 0.5f, v + 0.5f, _surface.HeightAt(u, v), out int feet))
                        {
                            _u = u + 0.5f;
                            _v = v + 0.5f;
                            _feet = feet;
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private void FinishSpawn()
        {
            _shownFeet = _feet;
            // 도착 구획은 여기서 한꺼번에 만들지 않는다. 확대 연출 동안 프레임마다 PrepareArrival 이 나눠 만든다.
            TeleportMotor(true);
            Place();
        }

        /// <summary>남은 구획을 한동안 프레임당 예산을 키워 따라잡게 한다.</summary>
        public void RequestCatchUp()
        {
            _lookCatchUpFrames = LookCatchUpFrames;
        }

        /// <summary>
        /// 도착 지점 주변 구획을 캐릭터에서 가까운 순서로 만든다. 확대 연출 중(탐험 월드가 아직 숨겨진 동안) 프레임마다 불러 클릭 순간의 멈춤을 없앤다.
        /// </summary>
        /// <param name="maxMilliseconds">이번 호출이 쓸 최대 시간(ms). 0 이하면 시간 제한 없이 남은 구획을 모두 만든다.</param>
        /// <returns>아직 남은 구획 수.</returns>
        public int PrepareArrival(float maxMilliseconds)
        {
            float ms = Mathf.Max(0f, maxMilliseconds);
            // 도착 로딩 중에는 Tick 이 돌지 않아 복셀 창의 초점이 이전 값(다른 면·이전 탐험)으로 남는다. 새 도착 지점으로 맞춘 뒤 만든다.
            UpdateVoxelFocus(StreamRadius(ArrivalViewHalfHeight));
            int remaining = _world.Stream(_u, _v, StreamRadius(ArrivalViewHalfHeight), ArrivalChunkBudget, ms);
            // 충돌 구획도 같이 나눠 만든다(생성자에서는 서 있는 구획만 만들었다). 마지막 호출(ms 0)은 한 번에 채운다.
            _world.UpdateCollision(_u, _v, _cave.NeedsFullCollision, _feet, ms > 0f ? 4 : 64, ms > 0f ? CollisionBudgetMilliseconds : 0f);
            if (ms > 0f)
            {
                WarmZones(ms * ZoneWarmShare);
            }

            return remaining;
        }

        // 도착 지점 둘레의 지표 구역 캐시를 미리 채운다. 구역은 처음 읽을 때 계산돼 캐시되는데, 첫 탐험 프레임의 광원 훑기(GraytailMoodLights.Scan)가
        // 반경 안 수천 칸을 한꺼번에 읽어 약 130ms 멈췄다. 표본 간격은 그 훑기(SampleStep 2)와 맞춘다.
        private void WarmZones(float milliseconds)
        {
            if (_zoneWarmDone)
            {
                return;
            }

            int centerU = Mathf.FloorToInt(_u);
            int centerV = Mathf.FloorToInt(_v);
            int side = (ZoneWarmRadius * 2 / ZoneWarmStep) + 1;
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            long limit = (long)(milliseconds * System.Diagnostics.Stopwatch.Frequency / 1000f);
            while (_zoneWarmNext < side * side)
            {
                int u = ((centerU - ZoneWarmRadius) & ~1) + ((_zoneWarmNext % side) * ZoneWarmStep);
                int v = ((centerV - ZoneWarmRadius) & ~1) + ((_zoneWarmNext / side) * ZoneWarmStep);
                ZoneAtColumn(u, v);
                _zoneWarmNext++;
                if ((_zoneWarmNext & 15) == 0 && System.Diagnostics.Stopwatch.GetTimestamp() - start >= limit)
                {
                    return;
                }
            }

            _zoneWarmDone = true;
        }
    }
}
