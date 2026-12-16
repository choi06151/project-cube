using System;
using System.Collections.Generic;

namespace CUBE.Inventory
{
    /// <summary>
    /// 아이템의 발동 조건이 충족된 순간을 기록해 왼쪽 "발동 아이템" 열의 밝기를 정한다(디렉터 결정 2026-12-16).
    /// 시너지(장비 둘의 짝)가 아니라 아이템 하나의 효과가 실제로 일어났는지를 보여 준다. 시간은 호출하는 쪽이 넘긴다(순수 로직).
    /// </summary>
    public sealed class ItemActivity
    {
        // PROVISIONAL(확정 아님): 켜진 채 머무는 시간과 꺼지는 데 걸리는 시간(초).
        public const float HoldSeconds = 0.6f;
        public const float FadeSeconds = 1.4f;

        private readonly Dictionary<string, float> _firedAt = new(StringComparer.Ordinal);

        /// <summary>효과가 작동하는 아이템인가(도감 "효과 연계" 칸에 있는 것). 열에 칸을 둘지 가린다.</summary>
        public static bool HasEffect(string itemId) => ItemChainTerms.TextOf(itemId).Length > 0;

        /// <summary><paramref name="itemId"/> 의 효과가 <paramref name="now"/> 에 발동했다고 적는다. 다시 발동하면 처음부터 켜진다.</summary>
        public void Mark(string itemId, float now)
        {
            if (!string.IsNullOrEmpty(itemId))
            {
                _firedAt[itemId] = now;
            }
        }

        /// <summary>
        /// <paramref name="now"/> 의 밝기 0~1. 발동 직후 <see cref="HoldSeconds"/> 동안 1, 이어 <see cref="FadeSeconds"/> 동안 선형으로 0까지 줄어든다.
        /// 발동한 적 없으면 0. 시계가 발동 시각보다 앞서면(씬 재로드) 막 발동한 것으로 본다.
        /// </summary>
        public float Brightness(string itemId, float now)
        {
            if (string.IsNullOrEmpty(itemId) || !_firedAt.TryGetValue(itemId, out float firedAt))
            {
                return 0f;
            }

            float elapsed = Math.Max(0f, now - firedAt);
            if (elapsed <= HoldSeconds)
            {
                return 1f;
            }

            return Math.Max(0f, 1f - ((elapsed - HoldSeconds) / FadeSeconds));
        }

        /// <summary>기록을 모두 지운다(새 판 시작).</summary>
        public void Clear() => _firedAt.Clear();
    }
}
