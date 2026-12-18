using System;

namespace CUBE.World
{
    /// <summary>
    /// 단면(Cut Cap) 시험용 절단 기둥(순수 계산). 플레이어 머리 위, 반지름 안의 칸을 화면용 고체 판정에서만 빼면
    /// 잘린 곳의 이웃 고체 면이 노출면이 되어 지층 단면이 실제 면으로 생긴다. 충돌·걷기 판정에는 쓰지 않는다.
    /// PROVISIONAL(확정 아님): 반지름·머리 여유는 시험값.
    /// </summary>
    public sealed class VoxelCutColumn
    {
        private readonly Int3 _origin;
        private readonly Int3 _up;
        private readonly float _radiusSquared;
        private readonly int _headroom;
        private readonly bool _viewMode;
        private readonly float _dirX;
        private readonly float _dirY;
        private readonly float _dirZ;

        /// <param name="origin">플레이어 발 칸(큐브 칸 좌표).</param>
        /// <param name="up">면의 바깥 축 단위 벡터(위 방향).</param>
        /// <param name="radius">절단 반지름(칸).</param>
        /// <param name="headroom">발 위로 자르지 않는 높이(칸).</param>
        public VoxelCutColumn(Int3 origin, Int3 up, float radius, int headroom)
        {
            _origin = origin;
            _up = up;
            _radiusSquared = radius * radius;
            _headroom = headroom;
        }

        /// <summary>
        /// 시선 방향 절단: 플레이어에서 카메라 쪽(<paramref name="towardCameraX"/>·Y·Z, 큐브 좌표 방향)으로 뻗은 반직선에서 반지름 안의 칸 중
        /// 머리 높이(<paramref name="headroom"/>) 위의 칸을 자른다. 바닥·발 아래는 보존하고, 수직 굴뚝 대신 카메라와 플레이어 사이만 비운다.
        /// </summary>
        public VoxelCutColumn(Int3 origin, Int3 up, float radius, int headroom, float towardCameraX, float towardCameraY, float towardCameraZ)
            : this(origin, up, radius, headroom)
        {
            float length = (float)Math.Sqrt((towardCameraX * towardCameraX) + (towardCameraY * towardCameraY) + (towardCameraZ * towardCameraZ));
            if (length > 1e-4f)
            {
                _viewMode = true;
                _dirX = towardCameraX / length;
                _dirY = towardCameraY / length;
                _dirZ = towardCameraZ / length;
            }
        }

        /// <summary>칸이 잘려 나가는가.</summary>
        public bool Contains(Int3 cell)
        {
            int dx = cell.X - _origin.X;
            int dy = cell.Y - _origin.Y;
            int dz = cell.Z - _origin.Z;
            int along = (dx * _up.X) + (dy * _up.Y) + (dz * _up.Z);
            if (along <= _headroom)
            {
                return false;
            }

            if (_viewMode)
            {
                float t = (dx * _dirX) + (dy * _dirY) + (dz * _dirZ);
                if (t <= 0f)
                {
                    return false;
                }

                float rx = dx - (t * _dirX);
                float ry = dy - (t * _dirY);
                float rz = dz - (t * _dirZ);
                return (rx * rx) + (ry * ry) + (rz * rz) <= _radiusSquared;
            }

            float px = dx - (along * _up.X);
            float py = dy - (along * _up.Y);
            float pz = dz - (along * _up.Z);
            return (px * px) + (py * py) + (pz * pz) <= _radiusSquared;
        }

        /// <summary>절단 기둥을 감싸는 직육면체(칸). 위쪽은 <paramref name="reach"/> 칸까지 잡는다. 다시 만들 구획을 가릴 때 쓴다.</summary>
        public void GetBounds(int reach, out Int3 min, out Int3 max)
        {
            int r = (int)Math.Ceiling(Math.Sqrt(_radiusSquared));
            if (_viewMode)
            {
                int endX = _origin.X + (int)Math.Ceiling(_dirX * reach);
                int endY = _origin.Y + (int)Math.Ceiling(_dirY * reach);
                int endZ = _origin.Z + (int)Math.Ceiling(_dirZ * reach);
                min = new Int3(Math.Min(_origin.X, endX) - r, Math.Min(_origin.Y, endY) - r, Math.Min(_origin.Z, endZ) - r);
                max = new Int3(Math.Max(_origin.X, endX) + r, Math.Max(_origin.Y, endY) + r, Math.Max(_origin.Z, endZ) + r);
                return;
            }

            int ux = _up.X;
            int uy = _up.Y;
            int uz = _up.Z;
            int minX = _origin.X - (ux == 0 ? r : 0);
            int maxX = _origin.X + (ux == 0 ? r : 0);
            int minY = _origin.Y - (uy == 0 ? r : 0);
            int maxY = _origin.Y + (uy == 0 ? r : 0);
            int minZ = _origin.Z - (uz == 0 ? r : 0);
            int maxZ = _origin.Z + (uz == 0 ? r : 0);
            int ex = _origin.X + (ux * reach);
            int ey = _origin.Y + (uy * reach);
            int ez = _origin.Z + (uz * reach);
            min = new Int3(Math.Min(minX, ux != 0 ? ex : minX), Math.Min(minY, uy != 0 ? ey : minY), Math.Min(minZ, uz != 0 ? ez : minZ));
            max = new Int3(Math.Max(maxX, ux != 0 ? ex : maxX), Math.Max(maxY, uy != 0 ? ey : maxY), Math.Max(maxZ, uz != 0 ? ez : maxZ));
        }

        /// <summary>두 절단 기둥이 같은 모양인가(다시 만들지 판단용).</summary>
        public bool SameAs(VoxelCutColumn other)
        {
            return other != null && _origin.Equals(other._origin) && _up.Equals(other._up)
                && Math.Abs(_radiusSquared - other._radiusSquared) < 1e-6f && _headroom == other._headroom
                && _viewMode == other._viewMode
                && (!_viewMode || (Math.Abs(_dirX - other._dirX) + Math.Abs(_dirY - other._dirY) + Math.Abs(_dirZ - other._dirZ) < 0.05f));
        }
    }
}
