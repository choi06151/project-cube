using System;

namespace CUBE.World
{
    /// <summary>
    /// 한 면 위를 걸을 때 설 수 있는 바닥을 찾는다. 높이는 면 좌표의 h(발 높이 = 딛은 칸의 h + 1)다.
    /// </summary>
    public sealed class FaceWalker
    {
        // PROVISIONAL(확정 아님): 보행 시험 수치.
        private const int MaxClimb = 1;
        private const int MaxDrop = 3;
        private const int Headroom = 2;
        private const float FootRadius = 0.35f;

        private readonly FaceFrame _frame;
        private readonly Func<Int3, bool> _isSolidWorldCell;
        private readonly int _maxHeight;
        private readonly int _maxDrop;
        private readonly int _headroom;
        private readonly float _footRadius;
        private readonly Func<int, int, int> _extraClimb;

        /// <param name="frame">걷는 면의 좌표계.</param>
        /// <param name="isSolidWorldCell">월드 칸이 고체인가. 월드 안의 칸만 물어본다.</param>
        /// <param name="extraClimb">열 (u, v) 로 올라설 때 기본 오르기 높이에 더하는 블록 수(버섯 선반 발판 등). 없으면 0.</param>
        /// <param name="scale">블록이 1/scale 로 잘아진 비율. 내려가는 높이·머리 위 공간·발 반지름은 같은 실제 크기를 유지하고, 오르는 높이만 블록 하나다.</param>
        public FaceWalker(FaceFrame frame, Func<Int3, bool> isSolidWorldCell, int maxHeight = 0, int scale = 1, Func<int, int, int> extraClimb = null)
        {
            _frame = frame ?? throw new ArgumentNullException(nameof(frame));
            _isSolidWorldCell = isSolidWorldCell ?? throw new ArgumentNullException(nameof(isSolidWorldCell));
            _maxHeight = maxHeight > 0 ? maxHeight : frame.Size;
            if (scale < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(scale));
            }

            _maxDrop = MaxDrop * scale;
            _headroom = Headroom * scale;
            _footRadius = FootRadius * scale;
            _extraClimb = extraClimb;
        }

        /// <summary>
        /// 발 높이 <paramref name="feet"/> 에서 (u, v) 로 옮겨 설 수 있는가. 발자국의 네 모서리가 모두 바닥을 가져야 한다.
        /// </summary>
        public bool TryStand(float u, float v, int feet, out int newFeet)
        {
            newFeet = 0;
            for (int corner = 0; corner < 4; corner++)
            {
                float cornerU = u + (corner % 2 == 0 ? -_footRadius : _footRadius);
                float cornerV = v + (corner < 2 ? -_footRadius : _footRadius);
                if (!TryFindStep((int)Math.Floor(cornerU), (int)Math.Floor(cornerV), feet, out int floor))
                {
                    newFeet = 0;
                    return false;
                }

                newFeet = Math.Max(newFeet, floor);
            }

            return true;
        }

        /// <summary>
        /// 걸어 내려갈 수 있는 높이(<c>MaxDrop</c>)를 넘는 낙차도 포함해 (u, v) 로 옮겨 설 수 있는가. 낙차가 크면 떨어져 내려앉는 높이를 준다.
        /// 발자국 네 모서리 아래가 모두 비어 있다가 바닥을 만나야 하며, 벽(오를 수 없는 높이)은 통과하지 못한다.
        /// </summary>
        public bool TryDrop(float u, float v, int feet, out int newFeet)
        {
            newFeet = 0;
            for (int corner = 0; corner < 4; corner++)
            {
                float cornerU = u + (corner % 2 == 0 ? -_footRadius : _footRadius);
                float cornerV = v + (corner < 2 ? -_footRadius : _footRadius);
                if (!TryFindDrop((int)Math.Floor(cornerU), (int)Math.Floor(cornerV), feet, out int floor))
                {
                    newFeet = 0;
                    return false;
                }

                newFeet = Math.Max(newFeet, floor);
            }

            return true;
        }

        /// <summary>큐브 모서리에서는 발 일부가 이웃 면에 걸쳐도 현재 면 위의 지지 칸으로 설 자리를 판정한다.</summary>
        public bool TryStandAtFaceBoundary(float u, float v, int feet, out int newFeet)
        {
            newFeet = 0;
            if (u < 0f || u > _frame.Size || v < 0f || v > _frame.Size
                || (u > _footRadius && u < _frame.Size - _footRadius
                    && v > _footRadius && v < _frame.Size - _footRadius))
            {
                return false;
            }

            int supportedCorners = 0;
            for (int corner = 0; corner < 4; corner++)
            {
                float cornerU = u + (corner % 2 == 0 ? -_footRadius : _footRadius);
                float cornerV = v + (corner < 2 ? -_footRadius : _footRadius);
                int cellU = (int)Math.Floor(cornerU);
                int cellV = (int)Math.Floor(cornerV);
                if (!IsOnFace(cellU, cellV))
                {
                    continue;
                }

                supportedCorners++;
                if (!TryFindStep(cellU, cellV, feet, out int floor))
                {
                    newFeet = 0;
                    return false;
                }

                newFeet = Math.Max(newFeet, floor);
            }

            return supportedCorners >= 2;
        }

        /// <summary>열 (u, v) 에서 바깥에서부터 처음 만나는 바닥.</summary>
        public bool TryFindSurface(int u, int v, out int feet)
        {
            if (IsOnFace(u, v))
            {
                for (int h = _frame.Size - 1; h >= 0; h--)
                {
                    if (IsSolid(u, h, v))
                    {
                        feet = h + 1;
                        return true;
                    }
                }
            }

            feet = 0;
            return false;
        }

        private bool TryFindStep(int u, int v, int feet, out int floor)
        {
            if (IsOnFace(u, v))
            {
                int standing = feet - 1;
                int climb = MaxClimb + (_extraClimb != null ? _extraClimb(u, v) : 0);
                for (int h = standing + climb; h >= standing - _maxDrop; h--)
                {
                    if (IsSolid(u, h, v) && HasHeadroom(u, h, v))
                    {
                        floor = h + 1;
                        return true;
                    }
                }
            }

            floor = 0;
            return false;
        }

        // 오를 수 있는 높이에서 아래로 처음 만나는 고체가 바닥이다. 그 위에 머리 공간이 없으면(벽 속) 막힌 것이다.
        private bool TryFindDrop(int u, int v, int feet, out int floor)
        {
            floor = 0;
            if (!IsOnFace(u, v))
            {
                return false;
            }

            for (int h = feet - 1 + MaxClimb; h >= 0; h--)
            {
                if (IsSolid(u, h, v))
                {
                    if (!HasHeadroom(u, h, v))
                    {
                        return false;
                    }

                    floor = h + 1;
                    return true;
                }
            }

            return false;
        }

        private bool HasHeadroom(int u, int h, int v)
        {
            for (int i = 1; i <= _headroom; i++)
            {
                if (IsSolid(u, h + i, v))
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsOnFace(int u, int v)
        {
            return (uint)u < _frame.Size && (uint)v < _frame.Size;
        }

        private bool IsSolid(int u, int h, int v)
        {
            return (uint)h < _maxHeight && _isSolidWorldCell(_frame.ToWorldCell(new Int3(u, h, v)));
        }
    }
}
