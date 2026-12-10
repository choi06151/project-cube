using System;
using System.Collections.Generic;

namespace CUBE.World
{
    /// <summary>
    /// 걸을 수 있는 비탈 통로 한 구간(면 좌표, 포함 범위). 안쪽 열은 원래 높이와 무관하게 진행 방향(<see cref="AlongU"/>)을 따라
    /// <see cref="LowRaw"/>·<see cref="HighRaw"/> 가 가리키는 두 단 사이를 1블록씩 오르는 계단이 된다(한 번에 오르는 높이 1 = 걷기 규칙의 오르기 한계).
    /// </summary>
    public readonly struct TerraceRamp
    {
        public TerraceRamp(int minU, int maxU, int minV, int maxV, bool alongU, bool ascending, int lowRaw, int highRaw)
        {
            AlongU = alongU;
            Ascending = ascending;
            MinU = minU;
            MaxU = maxU;
            MinV = minV;
            MaxV = maxV;
            LowRaw = lowRaw;
            HighRaw = highRaw;
        }

        public bool AlongU { get; }

        public bool Ascending { get; }

        public int MinU { get; }

        public int MaxU { get; }

        public int MinV { get; }

        public int MaxV { get; }

        /// <summary>통로 아래쪽 평지의 원래 높이(양자화 전).</summary>
        public int LowRaw { get; }

        /// <summary>통로 위쪽 고원의 원래 높이(양자화 전).</summary>
        public int HighRaw { get; }

        public bool Contains(int u, int v)
        {
            return u >= MinU && u <= MaxU && v >= MinV && v <= MaxV;
        }

        /// <summary>진행 방향 길이(열 수).</summary>
        public int Span => AlongU ? MaxU - MinU + 1 : MaxV - MinV + 1;

        /// <summary>아래쪽에서 시작해 몇 번째 열인가(0 = 아래 끝). 내려가는 통로면 반대편이 아래 끝이다.</summary>
        public int PositionFromLow(int u, int v)
        {
            int position = AlongU ? u - MinU : v - MinV;
            return Ascending ? position : Span - 1 - position;
        }
    }

    /// <summary>
    /// 얇은 1블록 계단 줄무늬를 두툼한 한 덩어리 절벽 단으로 묶는 지면 높이 양자화(시안 v3 후보용).
    /// 기준 높이 주변 ±(step/2) 블록은 한 평지로 묶고, 단은 항상 step 블록 간격이다. 통로(<see cref="TerraceRamp"/>)만 1블록 계단을 남긴다.
    /// PROVISIONAL(확정 아님): step 과 통로 위치는 시험값이다. 원본 지형 데이터는 바꾸지 않고 읽는 높이만 걸러낸다.
    /// </summary>
    public sealed class TerraceHeights
    {
        private readonly int _baseHeight;
        private readonly int _step;
        private readonly TerraceRamp[] _ramps;

        public TerraceHeights(int baseHeight, int step, IReadOnlyList<TerraceRamp> ramps = null)
        {
            if (step < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(step));
            }

            _baseHeight = baseHeight;
            _step = step;
            _ramps = ramps == null ? Array.Empty<TerraceRamp>() : new List<TerraceRamp>(ramps).ToArray();
        }

        /// <summary>한 단의 높이(블록).</summary>
        public int Step => _step;

        /// <summary>열 (u, v) 의 원래 높이 <paramref name="raw"/> 를 걸러낸 높이를 돌려준다. 지면이 없는 열(0 이하)은 그대로다.</summary>
        public int Apply(int u, int v, int raw)
        {
            if (raw <= 0)
            {
                return raw;
            }

            for (int i = 0; i < _ramps.Length; i++)
            {
                if (_ramps[i].Contains(u, v))
                {
                    int low = Quantize(_ramps[i].LowRaw);
                    int high = Quantize(_ramps[i].HighRaw);
                    int bands = high - low + 1;
                    return low + (_ramps[i].PositionFromLow(u, v) * bands / _ramps[i].Span);
                }
            }

            return Quantize(raw);
        }

        /// <summary>원래 높이를 단 높이로 맞춘다(통로 무관).</summary>
        public int Quantize(int raw)
        {
            int shifted = raw - _baseHeight + (_step / 2);
            int level = shifted >= 0 ? shifted / _step : -((-shifted + _step - 1) / _step);
            return _baseHeight + (level * _step);
        }
    }
}
