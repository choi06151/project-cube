using System;

namespace CUBE.World
{
    /// <summary>
    /// 굴 안에 있다는 표식과 플레이어 위치. 예전에는 플레이어 둘레의 지붕·벽 위를 지형 메시에서 걷어냈지만(걸을 때마다 메시를 다시 만들어 끊겼다),
    /// 지금은 지형을 그대로 두고 셰이더가 플레이어 둘레를 원형으로 비우고 그 밖은 반투명 망점으로 비춘다(디렉터 2026-12-16).
    /// 이 객체는 "굴 안이다"라는 상태와 굴 속 실제 복셀을 읽을 구획 범위(<see cref="IsNearChunk"/>)를 알려 준다.
    /// </summary>
    public sealed class CaveCutaway
    {
        // PROVISIONAL(확정 아님): 플레이어가 선 구획에서 이 구획 수 안은 굴 속 복셀을 실제로 읽어 그린다.
        // 안 읽은 열은 속이 찬 바위로 보인다. 구획 단위라 걸어도 구획 경계를 넘을 때만 메시를 다시 만든다.
        private const int NearChunkReach = 1;

        private readonly float _playerU;
        private readonly float _playerV;
        private readonly int _feet;

        /// <param name="playerU">플레이어 면 좌표 u(세밀한 블록).</param>
        /// <param name="playerV">플레이어 면 좌표 v(세밀한 블록).</param>
        /// <param name="feet">발 높이(세밀한 블록).</param>
        public CaveCutaway(float playerU, float playerV, int feet)
        {
            _playerU = playerU;
            _playerV = playerV;
            _feet = feet;
        }

        /// <summary>이 객체를 만들 때의 발 높이(세밀한 블록).</summary>
        public int Feet => _feet;

        /// <summary>구획(<paramref name="chunkU"/>, <paramref name="chunkV"/>)이 플레이어 가까이라 굴 속을 실제로 그려야 하는가.</summary>
        /// <param name="chunkSize">구획 한 변의 열 수.</param>
        public bool IsNearChunk(int chunkU, int chunkV, int chunkSize)
        {
            int playerChunkU = (int)Math.Floor(_playerU / chunkSize);
            int playerChunkV = (int)Math.Floor(_playerV / chunkSize);
            return Math.Abs(chunkU - playerChunkU) <= NearChunkReach && Math.Abs(chunkV - playerChunkV) <= NearChunkReach;
        }

        /// <summary>플레이어가 다른 구획으로 넘어갔거나 층이 바뀌었는가(다르면 화면 조각을 다시 판단한다).</summary>
        public bool DiffersFrom(CaveCutaway other, int chunkSize)
        {
            return other == null
                || _feet != other._feet
                || (int)Math.Floor(_playerU / chunkSize) != (int)Math.Floor(other._playerU / chunkSize)
                || (int)Math.Floor(_playerV / chunkSize) != (int)Math.Floor(other._playerV / chunkSize);
        }
    }
}
