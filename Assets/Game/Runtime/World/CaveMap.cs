using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 지하에 있을 때의 높이 지도. 캐릭터에서 걸어서 닿는 통로를 따라가며 열마다 그 바닥 높이를 기억한다.
    /// 통로는 바닥까지 걷어내고, 둘레는 가까운 통로 바닥에 맞춘 암반으로 채운다(안 이어진 굴은 보이지 않는다).
    /// </summary>
    public sealed class CaveMap
    {
        // PROVISIONAL(확정 아님): 통로 둘레 암반이 바닥 위로 서는 높이(블록).
        /// <summary>카메라에서 먼 쪽 벽의 높이.</summary>
        public const int BackWall = 3;

        /// <summary>카메라 쪽(−u, −v) 앞벽의 높이. 낮아야 통로 바닥이 보인다.</summary>
        public const int FrontWall = 1;

        // PROVISIONAL(확정 아님): 통로 둘레 암반이 바깥으로 한 열마다 올라가는 높이(블록). 4 = 거의 수직 벽이라 마인크래프트처럼 땅이 꽉 차 보이고 통로만 파여 보인다(디렉터 2026-12-16).
        /// <summary>통로에서 멀어질 때 열 하나당 오르는 암반 높이.</summary>
        public const int FunnelRise = 4;

        private static readonly Int3[] Steps =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private readonly Int3 _origin;
        private readonly int _radius;
        private readonly int _side;
        // 통로 바닥 높이(없으면 NoFloor). int? 배열은 칸당 8바이트라 반경이 넓으면 한 번에 수백 KB 가 쌓여 GC 끊김이 됐다.
        private const int NoFloor = int.MinValue;
        private readonly int[] _floors;
        // 암반 높이는 그릴 때만 필요해 처음 부를 때 계산한다(굴 안에서는 셰이더가 비우므로 화면에는 쓰지 않는다).
        private int[] _rock;
        private readonly Queue<Int3> _queue = new Queue<Int3>();
        private FaceWalker _walker;
        private Func<int, int, int, bool> _isCovered;

        /// <param name="walker">걷기 규칙. 통로의 이어짐은 이것으로만 판단한다.</param>
        /// <param name="isCovered">(u, 발 높이, v) 위에 지붕이 있는가. 하늘 아래로 나간 칸에서는 더 뻗지 않는다.</param>
        /// <param name="start">캐릭터 위치(x = u, y = 발 높이, z = v).</param>
        /// <param name="radius">캐릭터에서 따라갈 가로 거리(블록).</param>
        /// <param name="deferred">true 면 시작 열만 채우고 나머지는 <see cref="Advance"/> 로 나눠 퍼뜨린다(한 번에 만들면 반경 96칸에서 약 49ms 끊겼다).</param>
        public CaveMap(FaceWalker walker, Func<int, int, int, bool> isCovered, Int3 start, int radius, bool deferred = false)
        {
            if (walker == null)
            {
                throw new ArgumentNullException(nameof(walker));
            }

            if (isCovered == null)
            {
                throw new ArgumentNullException(nameof(isCovered));
            }

            _origin = start;
            _radius = radius;
            _side = (radius * 2) + 1;
            _floors = new int[_side * _side];
            Array.Fill(_floors, NoFloor);
            _walker = walker;
            _isCovered = isCovered;
            if (TryIndex(_origin.X, _origin.Z, out int first))
            {
                _floors[first] = _origin.Y;
                _queue.Enqueue(_origin);
            }

            if (!deferred)
            {
                Advance(int.MaxValue);
            }
        }

        /// <summary>통로를 끝까지 퍼뜨렸는가. 퍼지는 도중에도 <see cref="FloorAt"/> 은 이미 닿은 열(가까운 곳부터)을 바르게 돌려준다.</summary>
        public bool IsComplete => _queue.Count == 0;

        /// <summary>통로를 최대 <paramref name="maxCells"/> 칸만큼 더 퍼뜨린다. 끝났으면 true.</summary>
        public bool Advance(int maxCells)
        {
            int done = 0;
            while (_queue.Count > 0 && done < maxCells)
            {
                done++;
                Int3 current = _queue.Dequeue();
                if (!current.Equals(_origin) && !_isCovered(current.X, current.Y, current.Z))
                {
                    continue;
                }

                foreach (Int3 step in Steps)
                {
                    Int3 next = current + step;
                    if (TryIndex(next.X, next.Z, out int index)
                        && _floors[index] == NoFloor
                        && _walker.TryStand(next.X + 0.5f, next.Z + 0.5f, current.Y, out int feet))
                    {
                        _floors[index] = feet;
                        _queue.Enqueue(new Int3(next.X, feet, next.Z));
                    }
                }
            }

            if (_queue.Count == 0)
            {
                _walker = null;
                _isCovered = null;
            }

            return _queue.Count == 0;
        }

        /// <summary>열 (u, v) 의 통로 바닥 높이. 이어진 통로가 아니면 null.</summary>
        public int? FloorAt(int u, int v)
        {
            return TryIndex(u, v, out int index) && _floors[index] != NoFloor ? _floors[index] : null;
        }

        /// <summary>열 (u, v) 가 이 지도의 범위(캐릭터 중심 정사각형) 안인가. 밖이면 <see cref="DrawHeight"/> 를 쓰지 않는다.</summary>
        public bool Covers(int u, int v)
        {
            return TryIndex(u, v, out _);
        }

        /// <summary>열 (u, v) 를 어느 높이까지 그릴지. 실제 지면(<paramref name="surfaceHeight"/>)보다 높아지지 않는다.</summary>
        public int DrawHeight(int u, int v, int surfaceHeight)
        {
            if (!TryIndex(u, v, out int index))
            {
                return Math.Min(surfaceHeight, _origin.Y + BackWall);
            }

            if (_rock == null)
            {
                // 암반은 통로가 다 퍼진 뒤에만 맞게 계산된다.
                Advance(int.MaxValue);
                SpreadRock();
            }

            return Math.Min(surfaceHeight, _floors[index] != NoFloor ? _floors[index] : _rock[index]);
        }

        // 통로에 붙은 열부터 바깥으로 퍼지며, 가까운 통로 바닥 + 뒷벽 높이를 암반 높이로 삼는다.
        // 통로에서 멀어질수록 암반이 한 열에 FunnelRise 블록씩 올라 비탈(깔때기)이 된다. 평평하게 깎으면 지도 범위 전체(반경 48칸)가
        // 통로 바닥 높이로 내려앉아 땅이 비어 보인다(디렉터 2026-12-16). 먼 땅은 실제 높이를 유지한다.
        private void SpreadRock()
        {
            _rock = new int[_floors.Length];
            var level = new int?[_floors.Length];
            var steps = new int[_floors.Length];
            var queue = new Queue<int>();
            for (int i = 0; i < _floors.Length; i++)
            {
                if (_floors[i] != NoFloor)
                {
                    level[i] = _floors[i];
                    queue.Enqueue(i);
                }

                _rock[i] = _origin.Y + BackWall;
            }

            while (queue.Count > 0)
            {
                int index = queue.Dequeue();
                int x = index / _side;
                int z = index % _side;
                foreach (Int3 step in Steps)
                {
                    int nx = x + step.X;
                    int nz = z + step.Z;
                    int next = (nx * _side) + nz;
                    if ((uint)nx < _side && (uint)nz < _side && !level[next].HasValue)
                    {
                        level[next] = level[index];
                        steps[next] = steps[index] + 1;
                        _rock[next] = level[index].Value + BackWall + ((steps[next] - 1) * FunnelRise);
                        queue.Enqueue(next);
                    }
                }
            }

            for (int x = 0; x < _side; x++)
            {
                for (int z = 0; z < _side; z++)
                {
                    if (_floors[(x * _side) + z] == NoFloor && TryFloorBehind(x, z, out int floor))
                    {
                        _rock[(x * _side) + z] = floor + FrontWall;
                    }
                }
            }
        }

        // 이 열 바로 뒤(+u, +v)에 통로가 있으면 이 열은 앞벽이다. 여러 개면 가장 낮은 바닥에 맞춘다.
        private bool TryFloorBehind(int x, int z, out int floor)
        {
            floor = int.MaxValue;
            for (int dx = 0; dx <= BackWall; dx++)
            {
                for (int dz = 0; dz <= BackWall; dz++)
                {
                    int nx = x + dx;
                    int nz = z + dz;
                    if ((dx != 0 || dz != 0) && nx < _side && nz < _side && _floors[(nx * _side) + nz] != NoFloor)
                    {
                        floor = Math.Min(floor, _floors[(nx * _side) + nz]);
                    }
                }
            }

            return floor != int.MaxValue;
        }

        private bool TryIndex(int u, int v, out int index)
        {
            int x = u - _origin.X + _radius;
            int z = v - _origin.Z + _radius;
            index = (x * _side) + z;
            return (uint)x < _side && (uint)z < _side;
        }
    }
}
