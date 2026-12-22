using System;
using CUBE.Combat;
using CUBE.Inventory;

namespace CUBE.Relics
{
    /// <summary>
    /// 유물이 무기의 공격 모양에 더하는 공통 규칙(개편안 §3.2 다섯 계승 규칙). 모든 동작 무기가 같은 규칙을 받는다.
    /// 도감에 있는 값은 세 갈래·튐 2회·+25%·크기 2배(디렉터 결정 2026-12-22)·0.2초·50% 이고 나머지는 PROVISIONAL(확정 아님).
    /// </summary>
    public readonly struct RelicShotRules
    {
        /// <summary>그림자가 되풀이하기까지의 시간(초).</summary>
        public const float EchoSeconds = 0.2f;

        /// <summary>그림자 공격의 피해 배율.</summary>
        public const float EchoDamage = 0.5f;

        private const int TridentSpread = 3;
        private const float SpreadDegrees = 16f;
        private const float SideDamage = 0.7f;
        private const int RubberBounces = 2;
        private const float BounceGrowth = 0.25f;
        private const float HomingDegrees = 300f;
        private const float GiantSize = 2f;
        private const float GiantPush = 1.6f;
        private const float HawkAssist = 1.7f;

        private RelicShotRules(CollectedItems items)
        {
            Spread = items.Contains(RelicCatalog.TridentTip) ? TridentSpread : 1;
            ExtraBounces = items.Contains(RelicCatalog.RubberHeart) ? RubberBounces : 0;
            Homes = items.Contains(RelicCatalog.HawkEye);
            Returns = items.Contains(RelicCatalog.ReturnRing);
            Echoes = items.Contains(RelicCatalog.TwinShadow);
            bool giant = items.Contains(RelicCatalog.GiantBelt);
            Size = giant ? GiantSize : 1f;
            Push = giant ? GiantPush : 1f;
        }

        /// <summary>한 발이 몇 갈래로 나가는가.</summary>
        public int Spread { get; }

        public int ExtraBounces { get; }

        public bool Homes { get; }

        public bool Returns { get; }

        /// <summary>그림자가 공격을 되풀이하는가.</summary>
        public bool Echoes { get; }

        /// <summary>무기 그림·판정·투사체·폭발의 크기 배율.</summary>
        public float Size { get; }

        /// <summary>밀치는 거리 배율.</summary>
        public float Push { get; }

        /// <summary>근접 무기가 파고드는 거리 배율.</summary>
        public float Assist => Homes ? HawkAssist : 1f;

        /// <summary>근접 타격이 검기를 날리는가. 갈래·튐·추적·되돌아옴은 날아가는 것이 있어야 드러난다.</summary>
        public bool AddsWave => Spread > 1 || ExtraBounces > 0 || Homes || Returns;

        public static RelicShotRules From(CollectedItems items) => new(items);

        /// <summary><paramref name="index"/> 번째 갈래가 겨눈 쪽에서 벌어진 각도. 0번이 가운데다.</summary>
        public float SpreadAngle(int index) => index == 0 ? 0f : SpreadDegrees * ((index + 1) / 2) * (index % 2 == 1 ? 1f : -1f);

        /// <summary>갈래의 피해 배율.</summary>
        public float SpreadDamage(int index) => index == 0 ? 1f : SideDamage;

        /// <summary>벽에서 <paramref name="bouncesUsed"/> 번 튕긴 뒤의 피해 배율.</summary>
        public float BounceDamage(int bouncesUsed) => ExtraBounces > 0 ? 1f + (BounceGrowth * bouncesUsed) : 1f;

        /// <summary>날아가는 것에만 튐·추적·되돌아옴을 더한다. 놓아 두는 것은 그대로다.</summary>
        public MotionShotFlight Apply(MotionShotFlight flight)
        {
            if (flight.Speed <= 0f)
            {
                return flight;
            }

            flight.Bounces += ExtraBounces;
            flight.Returns |= Returns;
            if (Homes)
            {
                flight.Homing = Math.Max(flight.Homing, HomingDegrees);
            }

            return flight;
        }
    }
}
