using System;
using System.Collections.Generic;

namespace CUBE.Combat
{
    /// <summary>
    /// 누적 아이템마다 효과가 실제로 작동하는지와 발동 조건을 알려 준다. 효과 계산은 <see cref="ItemEffectEngine"/> 과 <see cref="ItemArts"/> 가 하고 여기는 설명만 갖는다.
    /// 엔진에 효과를 더하고 여기에 적지 않으면 <c>ItemEffectCatalogTests</c> 가 실패한다.
    /// </summary>
    public static class ItemEffectCatalog
    {
        private static readonly Dictionary<string, ItemEffectInfo> Known = new(StringComparer.Ordinal)
        {
            ["001"] = Works("던진 무기가 벽에 부딪힐 때(작업장은 바닥 가장자리가 벽)"),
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
            ["G019"] = Works("상시", "도감 설명과 다른 임시 효과(공격 동작 15% 빠르게)"),
            ["G031"] = Works("피격 없이 계속 걷기(5초에 최대)"),
            ["G098"] = Works("상시 · 공격 적중", "도감 설명과 다른 임시 효과(공격 피해 +1)"),

            // 아래는 ItemArts 가 낸다.
            ["004"] = Works("밀려난 적이 벽에 부딪힐 때(산양의 마디뼈·밀치는 무기로 작업장 가장자리까지)"),
            ["005"] = Works("5칸 이상 높이에서 착지"),
            ["006"] = Works("던진 무기가 벽에서 튕길 때(고무 심장 001·깨진 접시)"),
            ["013"] = Works("던진 무기가 아무도 못 맞히고 사거리 끝에 닿을 때(줄돌 제외)"),
            ["014"] = Works("던진 무기로 서로 다른 두 적을 차례로 적중"),
            ["016"] = Works("멈춰 서서 던진 무기가 첫 적을 맞힐 때"),
            ["017"] = Works("던진 무기가 벽에서 튕길 때(고무 심장 001·깨진 접시)"),
            ["022"] = Works("근접 공격 헛침(앞쪽 3.5m 안에 적)"),
            ["026"] = Works("정면에서 적의 몸 공격에 피격"),
            ["027"] = Works("같은 적에게 근접 3연속 적중"),
            ["028"] = Works("근접 공격으로 적 탄을 쳐낼 때(원거리 적 필요)"),
            ["032"] = Works("피격"),
            ["033"] = Works("젖은 적에게 근접 적중(발동 조건 탭의 적 모두 적시기)"),
            ["034"] = Works("젖은 채 피격(발동 조건 탭의 비)"),
            ["036"] = Works("보호막이 깨질 때"),
            ["037"] = Works("보호막이 있는 채 1.5초 멈춰 선 뒤 보호막이 깨질 때"),
            ["038"] = Works("젖은 채 피격(발동 조건 탭의 비)"),
            ["041"] = Works("적 처치"),
            ["042"] = Works("적 처치 → 다른 적이 그 자리를 밟을 때"),
            ["043"] = Works("6m 안에 적 없이 3초 멈춰 선 뒤 피격"),
            ["045"] = Works("체력 2 이하에서 적 처치"),
            ["067"] = Works("비를 맞으며 2초 멈춰 서기 → 비가 그친 뒤 첫 투척 적중"),
            ["069"] = Works("5칸 이상 높이에서 착지"),
            ["072"] = Works("젖은 적에게 투척 적중"),
            ["090"] = Works("고정된 적에게 근접 적중"),
            ["098"] = Works("5칸 이상 높이에서 착지한 뒤 4초 안의 첫 투척 적중"),
            ["112"] = Works("적이 미끼 곁에서 공격할 때(휘파람 041·허물 038·미끼 무기)"),
            ["116"] = Works("회복"),
            ["G006"] = Works("근접 적중 → 다음 투척 적중(빗나가도 준비가 사라진다)"),
            ["G007"] = Works("던진 무기로 서로 다른 두 적을 연속 적중"),
            ["G011"] = Works("1.5초 안에 같은 방향으로 두 번째 휘두르기"),
            ["G012"] = Works("근접 적중 뒤 0.6~1.6초 쉬었다가 다시 적중"),
            ["G013"] = Works("1.5초 안에 반대 방향으로 휘두르기"),
            ["G014"] = Works("몸 공격을 헛친 직후의 적에게 근접 적중"),
            ["G016"] = Works("한 번 휘둘러 두 적 적중"),
            ["G017"] = Works("무기를 든 적이 있고, 무기가 사라진 뒤 첫 맨손 적중"),
            ["G018"] = Works("근접 처치 → 다음 휘두르기"),
            ["G021"] = Works("근접 적중으로 끈을 묶은 적이 다시 다가올 때"),
            ["G023"] = Works("2.2m 안에 적이 둘 이상일 때 첫 근접 적중"),
            ["G025"] = Works("비틀거리는 적 옆의 다른 적을 근접 적중"),
            ["G030"] = Works("적의 몸 공격에 피격"),
            ["G041"] = Works("피격 뒤 3초 움직이지 않기"),
            ["G042"] = Works("회복 뒤 체력이 절반 이하 → 다음 피격"),
            ["G043"] = Works("쓰러질 공격에 피격(판당 한 번)"),
            ["G044"] = Works("피격으로 체력이 절반 이하로 내려갈 때"),
            ["G046"] = Works("체력 2 이하에서 무기 교체"),
            ["G048"] = Works("등 뒤에서 피격(조준 반대쪽에서 온 공격)"),
            ["G061"] = Works("근접 처치 뒤 그 자리에서 2m 물러나기"),
            ["G081"] = Works("같은 적에게 맨손 3연속 적중"),
            ["G094"] = NotConnected("무기를 다 쓰는 마지막 공격으로 처치 → 구슬 밟기", "주무기 내구도 폐기(2026-12-15)로 발동 조건이 사라졌다. 새 조건은 디렉터가 정한다"),
            ["G095"] = Works("무기로 한 번이라도 적중한 뒤 맨손으로 처치"),
            ["G097"] = Works("무기를 바꿔 같은 적을 연속 적중(투척 포함)"),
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
