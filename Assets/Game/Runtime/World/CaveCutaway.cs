using System;

namespace CUBE.World
{
    /// <summary>
    /// 지하에서 지붕을 어디까지 걷어낼지 정한다. 칸은 실제 복셀 그대로 그리고, 열마다 "이 높이부터 위는 그리지 않는다"만 정한다.
    /// 걷어내는 곳은 두 군데다: 플레이어 둘레의 머리 위(반경 <see cref="BackRadiusCells"/>)와, 플레이어에서 카메라 쪽으로 뻗는 시선 통로.
    /// 둘 밖은 실제 높이 그대로라 벽과 천장이 마인크래프트처럼 남는다.
    /// </summary>
    public sealed class CaveCutaway
    {
        // PROVISIONAL(확정 아님): 모든 길이는 큐브 칸(굵은 블록) 단위이고, 세밀한 블록으로는 refine 배 한다.
        /// <summary>플레이어 둘레에서 머리 위를 걷어내는 반경.</summary>
        public const float BackRadiusCells = 6f;

        /// <summary>둘레 안에서 발 위로 남기는 벽 높이.</summary>
        public const float BackWallCells = 4f;

        /// <summary>카메라 쪽 시선 통로의 반경.</summary>
        public const float PipeRadiusCells = 3.5f;

        /// <summary>시선 통로가 플레이어를 지나는 높이(발 위).</summary>
        public const float PipeCenterCells = 1f;

        /// <summary>카메라 쪽 벽이 발 위로 최소한 남는 높이.</summary>
        public const float FrontWallCells = 0.5f;

        private readonly float _playerU;
        private readonly float _playerV;
        private readonly int _feet;
        private readonly float _towardCameraU;
        private readonly float _towardCameraV;
        private readonly float _tanPitch;
        private readonly float _cosPitch;
        private readonly float _back;
        private readonly float _backWall;
        private readonly float _pipe;
        private readonly float _pipeCenter;
        private readonly float _frontWall;

        /// <param name="playerU">플레이어 면 좌표 u(세밀한 블록).</param>
        /// <param name="playerV">플레이어 면 좌표 v(세밀한 블록).</param>
        /// <param name="feet">발 높이(세밀한 블록).</param>
        /// <param name="cameraYawDegrees">카메라 방위각. 45 이면 카메라가 (+u,+v) 쪽을 본다.</param>
        /// <param name="pitchDegrees">카메라가 내려다보는 각도.</param>
        /// <param name="refine">세밀한 블록이 큐브 칸의 몇 분의 1인지의 역수.</param>
        public CaveCutaway(float playerU, float playerV, int feet, float cameraYawDegrees, float pitchDegrees, int refine)
        {
            _playerU = playerU;
            _playerV = playerV;
            _feet = feet;
            double yaw = cameraYawDegrees * Math.PI / 180.0;
            // 카메라는 보는 방향 (sin, cos) 의 반대쪽에 있다.
            _towardCameraU = (float)-Math.Sin(yaw);
            _towardCameraV = (float)-Math.Cos(yaw);
            double pitch = pitchDegrees * Math.PI / 180.0;
            _tanPitch = (float)Math.Tan(pitch);
            _cosPitch = (float)Math.Cos(pitch);
            _back = BackRadiusCells * refine;
            _backWall = BackWallCells * refine;
            _pipe = PipeRadiusCells * refine;
            _pipeCenter = PipeCenterCells * refine;
            _frontWall = FrontWallCells * refine;
        }

        /// <summary>
        /// 열 (u, v) 를 어느 높이까지 그릴지. <paramref name="real"/>(실제 지면)보다 높아지지 않는다.
        /// </summary>
        public int ClipAt(int u, int v, int real)
        {
            float dx = u + 0.5f - _playerU;
            float dz = v + 0.5f - _playerV;
            float along = (dx * _towardCameraU) + (dz * _towardCameraV);
            float perp = Math.Abs((-dx * _towardCameraV) + (dz * _towardCameraU));
            float limit = real;

            if ((dx * dx) + (dz * dz) <= _back * _back)
            {
                limit = Math.Min(limit, _feet + _backWall);
            }

            if (along > 0f && perp < _pipe)
            {
                float half = (float)Math.Sqrt((_pipe * _pipe) - (perp * perp)) / _cosPitch;
                float lowEdge = _feet + _pipeCenter + (along * _tanPitch) - half;
                limit = Math.Min(limit, lowEdge);
            }

            if (limit >= real)
            {
                return real;
            }

            int clip = (int)Math.Floor(limit);
            return Math.Min(real, Math.Max(clip, _feet + (int)Math.Ceiling(_frontWall)));
        }

        /// <summary>이 걷어내기를 만들 때의 발 높이(세밀한 블록).</summary>
        public int Feet => _feet;

        /// <summary>두 걷어내기 설정이 눈에 띄게 다른가(다르면 화면 조각을 다시 만든다).</summary>
        public bool DiffersFrom(CaveCutaway other, float moveThreshold)
        {
            return other == null
                || _feet != other._feet
                || Math.Abs(_playerU - other._playerU) >= moveThreshold
                || Math.Abs(_playerV - other._playerV) >= moveThreshold
                || Math.Abs(_towardCameraU - other._towardCameraU) > 0.04f
                || Math.Abs(_towardCameraV - other._towardCameraV) > 0.04f;
        }
    }
}
