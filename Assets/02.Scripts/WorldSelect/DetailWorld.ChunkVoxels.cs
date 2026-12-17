using System;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>구획 하나와 둘레 한 칸의 고체 여부를 읽어 두는 버퍼.</summary>
    public sealed partial class DetailWorld
    {
        // 구획 하나와 둘레 한 칸의 고체 여부. 아래(Low 밑)는 고체, 위(High 이상)는 빈칸으로 본다.
        // 지하 화면에서는 열마다 "그릴 높이(top)"가 실제 지면보다 낮다. 걷어낸 열과 입구 둘레 열은 top 아래를 실제 복셀로 읽어
        // 굴의 벽·천장·바닥이 그대로 보인다. 나머지 열은 top 아래를 모두 고체로 본다(빠르다).
        private sealed class ChunkVoxels
        {
            private const int Side = ChunkSize + 2;

            private readonly DetailSurface _surface;
            private readonly int[] _real = new int[Side * Side];
            private readonly int[] _clip = new int[Side * Side];
            private readonly int[] _top = new int[Side * Side];
            // 실제 복셀을 읽는 열, 그 열의 가장 낮은 빈칸 높이, 열마다 Low 부터 top 까지의 고체 여부.
            private readonly bool[] _dense = new bool[Side * Side];
            private readonly int[] _lowestOpen = new int[Side * Side];
            private readonly bool[] _bits;
            private readonly int _range;
            private readonly int _firstU;
            private readonly int _firstV;
            // 곡면 높이 차(GroundDrop)는 열마다 네 이웃과 비교하느라 같은 열의 곡면 좌표 변환을 여러 번 했다(청크 시간의 약 70%).
            // 열의 윗면 곡면 위치·법선을 한 번만 구해 둔다. 계산식과 입력이 같아 결과도 같다.
            private readonly SurfaceVector3[] _groundPoints = new SurfaceVector3[Side * Side];
            private readonly SurfaceVector3[] _groundNormals = new SurfaceVector3[Side * Side];
            private readonly bool[] _pointReady = new bool[Side * Side];
            private readonly bool[] _normalReady = new bool[Side * Side];

            /// <param name="purpose">화면이면 지붕 걷어내기(굴 단면)·통로 지도에 따라 실제 복셀을 읽는 열을 넓힌다. 충돌은 이 둘을 보지 않는다(걷어내기와 무관한 정규 복셀).</param>
            /// <param name="denseAll">true 면 모든 열의 실제 복셀을 읽는다(충돌용: 굴 속 벽·바닥·천장을 빠짐없이).</param>
            /// <param name="forceLow">0 이상이면 이 높이 아래를 읽지 않고 바닥으로 막는다(충돌용 굴 깊이 한계).</param>
            public ChunkVoxels(DetailWorld world, int firstU, int firstV, BuildPurpose purpose, bool denseAll = false, int forceLow = -1)
            {
                _surface = world._surface;
                _firstU = firstU - 1;
                _firstV = firstV - 1;
                bool nearCave = purpose == BuildPurpose.Screen && world.ReadsCaveVoxels(firstU / ChunkSize, firstV / ChunkSize);
                bool passageChunk = !denseAll && purpose == BuildPurpose.Screen && world.ChunkNearPassage(firstU, firstV);
                int lowest = int.MaxValue;
                int highest = 0;
                bool anyDense = false;
                int passageLow = int.MaxValue;
                for (int u = 0; u < Side; u++)
                {
                    for (int v = 0; v < Side; v++)
                    {
                        int column = (u * Side) + v;
                        int real = _surface.HeightAt(_firstU + u, _firstV + v);
                        int clip = world.HeightShown(_firstU + u, _firstV + v);
                        _real[column] = real;
                        _clip[column] = clip;
                        _top[column] = clip;
                        _lowestOpen[column] = int.MaxValue;
                        _dense[column] = clip > 0
                            && (denseAll || nearCave || clip < real || _surface.MouthDistanceSquared(_firstU + u, _firstV + v) <= MouthVoxelRadius * MouthVoxelRadius);
                        if (clip > 0 && passageChunk)
                        {
                            // 가까운 구획이어도 통로 바닥이 지표 기준 깊이보다 깊을 수 있어 바닥 높이를 모은다.
                            int floor = world.PassageFloorNear(_firstU + u, _firstV + v);
                            if (floor != int.MaxValue)
                            {
                                _dense[column] = true;
                                passageLow = Mathf.Min(passageLow, floor);
                            }
                        }

                        anyDense |= _dense[column];
                        highest = Mathf.Max(highest, clip);
                        if (clip > 0)
                        {
                            lowest = Mathf.Min(lowest, clip);
                        }
                    }
                }

                // 맨 위 열의 바로 위 칸까지 실제 값을 담아야 윗면이 단면인지 열린 바닥인지 알 수 있다.
                High = highest + 1;
                Low = forceLow >= 0
                    ? Mathf.Min(forceLow, Mathf.Max(0, Mathf.Min(lowest, highest) - 1))
                    : Mathf.Max(0, Mathf.Min(lowest, highest) - DrawDepth);
                // 통로 바닥이 지표 기준 그리는 깊이(DrawDepth)보다 깊어도 바닥·벽이 잘리지 않게 한다.
                if (passageLow != int.MaxValue && forceLow < 0)
                {
                    Low = Mathf.Max(0, Mathf.Min(Low, passageLow - 2));
                }

                _range = Mathf.Max(1, High - Low);
                _bits = anyDense ? new bool[Side * Side * _range] : null;
                if (!anyDense)
                {
                    return;
                }

                for (int u = 0; u < Side; u++)
                {
                    for (int v = 0; v < Side; v++)
                    {
                        int column = (u * Side) + v;
                        if (!_dense[column])
                        {
                            continue;
                        }

                        for (int h = Low; h < _top[column]; h++)
                        {
                            bool solid = _surface.IsSolid(new Int3(_firstU + u, h, _firstV + v));
                            _bits[(column * _range) + (h - Low)] = solid;
                            if (!solid && h < _lowestOpen[column])
                            {
                                _lowestOpen[column] = h;
                            }
                        }
                    }
                }
            }

            public int Low { get; private set; }

            /// <summary>그릴 높이(걷어낸 뒤). 구획 둘레 한 칸까지 읽을 수 있다.</summary>
            public int TopAt(int u, int v)
            {
                return _top[((u - _firstU) * Side) + (v - _firstV)];
            }

            public int High { get; }

            public bool IsSolid(int u, int h, int v)
            {
                if (h < Low)
                {
                    return true;
                }

                if (h >= High)
                {
                    return false;
                }

                int column = ((u - _firstU) * Side) + (v - _firstV);
                if (h >= _top[column])
                {
                    return false;
                }

                return !_dense[column] || _bits[(column * _range) + (h - Low)];
            }

            /// <summary>열 (u, v) 의 top 아래에서 가장 낮은 빈칸 높이(실제 복셀을 읽지 않거나 빈칸이 없으면 <see cref="int.MaxValue"/>).</summary>
            public int LowestOpenAt(int u, int v)
            {
                return _lowestOpen[((u - _firstU) * Side) + (v - _firstV)];
            }

            /// <summary>
            /// 그린 높이(<see cref="TopAt"/>) 기준으로 열 (u, v) 의 윗면이 이웃 열 윗면보다 법선 방향으로 얼마나 높은가.
            /// <see cref="DetailSurface.GroundDrop(int, int, int, int, int, int)"/> 와 같은 값이며, 곡면 좌표를 열마다 한 번만 구한다.
            /// </summary>
            public int GroundDrop(int u, int v, int nextU, int nextV)
            {
                if ((uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width)
                {
                    return 0;
                }

                int here = ((u - _firstU) * Side) + (v - _firstV);
                int there = ((nextU - _firstU) * Side) + (nextV - _firstV);
                SurfaceVector3 a = GroundPoint(here, u, v);
                SurfaceVector3 b = GroundPoint(there, nextU, nextV);
                if (!_normalReady[here])
                {
                    _groundNormals[here] = _surface.SurfaceNormalAt(u + 0.5f, v + 0.5f);
                    _normalReady[here] = true;
                }

                SurfaceVector3 normal = _groundNormals[here];
                float drop = ((a.X - b.X) * normal.X) + ((a.Y - b.Y) * normal.Y) + ((a.Z - b.Z) * normal.Z);
                return drop <= 0f ? 0 : (int)Math.Ceiling(drop);
            }

            private SurfaceVector3 GroundPoint(int column, int u, int v)
            {
                if (!_pointReady[column])
                {
                    _groundPoints[column] = _surface.WorldPosition(u + 0.5f, _top[column], v + 0.5f);
                    _pointReady[column] = true;
                }

                return _groundPoints[column];
            }

            /// <summary>실제로는 고체인데 지붕을 걷어내느라 그리지 않는 칸인가.</summary>
            public bool IsCut(int u, int h, int v)
            {
                if (h < Low || h >= High)
                {
                    return false;
                }

                int column = ((u - _firstU) * Side) + (v - _firstV);
                return h >= _clip[column] && h < _real[column] && _surface.IsSolid(new Int3(u, h, v));
            }
        }
    }
}
