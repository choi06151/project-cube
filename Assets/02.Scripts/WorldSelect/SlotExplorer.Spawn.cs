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
                        if (!effect.Blocked && effect.BurnPerSecond <= 0f)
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
            // 도착 순간에는 캐릭터에서 가까운 구획만 먼저 만들고(진입이 멈추는 시간을 줄인다), 나머지는 Tick 의 스트리밍이 채운다.
            _world.Stream(_u, _v, StreamRadius(ArrivalViewHalfHeight), ArrivalChunkBudget);
            TeleportMotor();
            Place();
        }
    }
}
