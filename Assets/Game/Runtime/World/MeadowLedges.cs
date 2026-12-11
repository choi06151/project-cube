using System;

namespace CUBE.World
{
    /// <summary>초원 턱을 잔디·흙·돌 구간으로 나누는 순수 계산. 높이는 읽기만 한다. PROVISIONAL(확정 아님): 모든 문턱은 시험값이다.</summary>
    public static class MeadowLedges
    {
        /// <summary>구간 값이 이보다 작으면 잔디. 셰이더(VoxelDioramaGraytail)의 같은 문턱과 맞춘다.</summary>
        public const float SoilFrom = 0.48f;

        /// <summary>구간 값이 이 이상이면 돌. 셰이더의 같은 문턱과 맞춘다.</summary>
        public const float StoneFrom = 0.61f;

        // 이웃 땅보다 이만큼(블록) 넘게 높거나 낮아야 계단 위로 본다.
        private const float StepTolerance = 0.3f;
        private const float TopEdgeWeight = 0.25f;

        // 낮은 턱 하나(2블록)까지는 변화를 다 쓰고, 이 높이부터는 최소값만 쓴다.
        private const float LowRelief = 2f;
        private const float TallRelief = 8f;
        private const float TallVariety = 0.35f;

        /// <summary>구간 값(0~1)의 종류.</summary>
        public static LedgeKind KindOf(float segment)
        {
            return segment < SoilFrom ? LedgeKind.Grass : segment < StoneFrom ? LedgeKind.Soil : LedgeKind.Stone;
        }

        /// <summary>
        /// 윗면 한 지점이 턱 계단에 속하는 정도(0~1). 턱 아래 평지는 0 이라 발 디딜 면의 색이 바뀌지 않고, 윗모서리는 일부만 바뀐다.
        /// </summary>
        /// <param name="elevation">그 지점의 보이는 지면 높이(블록).</param>
        /// <param name="lowest">바로 둘레의 가장 낮은 지면.</param>
        /// <param name="highest">바로 둘레의 가장 높은 지면.</param>
        public static float TreadWeight(float elevation, float lowest, float highest)
        {
            if (elevation - lowest <= StepTolerance)
            {
                return 0f;
            }

            return highest - elevation > StepTolerance ? 1f : TopEdgeWeight;
        }

        /// <summary>둘레 지면 높이 차(블록)에 따른 변화 세기. 높은 비탈·절벽에서 같은 무늬가 층층이 반복되지 않게 줄인다.</summary>
        public static float Variety(float reliefNearby)
        {
            float t = Math.Min(1f, Math.Max(0f, (reliefNearby - LowRelief) / (TallRelief - LowRelief)));
            return 1f - ((1f - TallVariety) * t);
        }
    }
}
