using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 누적 아이템마다 효과가 실제로 작동하는지와 발동 조건을 알려 준다. 효과 계산은 <see cref="ItemEffectEngine"/> 이 하고 여기는 설명만 갖는다.
    /// 엔진에 효과를 더하고 여기에 적지 않으면 <c>ItemEffectCatalogTests</c> 가 실패한다.
    /// </summary>
    public static class ItemEffectCatalog
    {
        private static readonly Dictionary<string, ItemEffectInfo> Known = new(StringComparer.Ordinal)
        {
            ["001"] = NotConnected("투척물이 벽에 부딪힐 때", "도탄 횟수만 계산되고 투척물의 벽 충돌 판정이 전투에 연결되어 있지 않다"),
            ["002"] = Works("던진 무기가 맞거나 사거리 끝에서 사라질 때"),
            ["003"] = Works("근접 공격 적중"),
            ["020"] = Works("바람 폭풍에서 무기를 던질 때"),
            ["021"] = Works("적의 몸 공격에 피격(날아온 탄은 제외)"),
            ["025"] = Works("비틀거리는 적에게 근접 적중(헌 작업망치·종지기 음차로 비틀거림)"),
            ["035"] = Works("피격 없이 6초 걷기 → 다음 피격 1회 흡수"),
            ["040"] = Works("적의 몸 공격에 피격된 뒤 3.5초 안에 같은 적을 근접 적중"),
            ["076"] = Works("바람 폭풍에서 2초 멈춰 서기 → 다음 피격 1회 흡수"),
            ["106"] = Works("5칸 이상 높이에서 착지"),
            ["G001"] = Works("던진 무기가 첫 적을 맞힐 때"),
            ["G019"] = NotConnected("상시", "공속 수치만 오르고 공격 동작 속도에는 적용되지 않는다(도감 설명과도 다른 임시 효과)"),
            ["G031"] = Works("피격 없이 계속 걷기(5초에 최대)"),
            ["G098"] = Works("상시 · 공격 적중", "도감 설명과 다른 임시 효과(공격 피해 +1)"),
        };

        /// <summary><paramref name="itemId"/> 의 효과 상태. 목록에 없으면 효과 미구현이다.</summary>
        public static ItemEffectInfo Of(string itemId)
        {
            return itemId != null && Known.TryGetValue(itemId, out ItemEffectInfo info)
                ? info
                : new ItemEffectInfo(ItemEffectStatus.NotImplemented, string.Empty);
        }

        private static ItemEffectInfo Works(string condition, string note = "") => new(ItemEffectStatus.Implemented, condition, note);

        private static ItemEffectInfo NotConnected(string condition, string note) => new(ItemEffectStatus.NotConnected, condition, note);
    }
}
