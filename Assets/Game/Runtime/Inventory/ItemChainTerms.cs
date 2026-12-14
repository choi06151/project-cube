using System;
using System.Collections.Generic;

namespace CUBE.Inventory
{
    /// <summary>
    /// 효과가 작동하는 누적 아이템의 연계 용어(도감 "효과 연계" 칸). 화살표 앞이 발동 조건, 뒤가 만들어 내는 결과다.
    /// 화살표가 없는 단독 용어는 그 효과를 바꾸는 아이템이라 조건으로 본다. 이 표는 좌측 줄에서 이어지는 아이템을 묶는 데만 쓴다.
    /// </summary>
    public static class ItemChainTerms
    {
        // 플레이어가 직접 하는 행동이나 적이 하는 일. 아이템이 '만드는' 효과가 아니라서 이것으로는 묶지 않는다.
        private static readonly HashSet<string> Actions = new(StringComparer.Ordinal)
        {
            "근접", "투척", "보행", "피격", "처치", "강한 착지",
        };

        private static readonly Dictionary<string, string> Table = new(StringComparer.Ordinal)
        {
            ["001"] = "투척 → 도탄",
            ["002"] = "투척 → 파편",
            ["003"] = "근접 → 밀려남",
            ["004"] = "벽 충돌 → 비틀거림",
            ["005"] = "강한 착지 → 파문 → 비틀거림",
            ["006"] = "도탄 → 방전",
            ["013"] = "투척",
            ["014"] = "투척 → 표식",
            ["016"] = "투척 → 둔화",
            ["017"] = "도탄",
            ["020"] = "투척",
            ["021"] = "피격 → 파편",
            ["022"] = "근접 → 파문 → 밀려남",
            ["025"] = "비틀거림 + 근접 → 고정",
            ["026"] = "피격 → 밀려남",
            ["027"] = "근접 → 비틀거림",
            ["028"] = "근접 → 반사",
            ["032"] = "피격 → 젖음",
            ["033"] = "젖음 + 근접 → 고정",
            ["034"] = "젖음 + 피격 → 방전",
            ["035"] = "보행 → 보호막",
            ["036"] = "막 파괴 → 파편",
            ["037"] = "막 파괴 → 둔화",
            ["038"] = "젖음 + 피격 → 미끼",
            ["040"] = "피격 + 근접 → 회복",
            ["041"] = "처치 → 미끼",
            ["042"] = "처치 → 둔화",
            ["043"] = "피격 → 회복",
            ["045"] = "처치 → 보호막",
            ["067"] = "투척 → 젖음",
            ["069"] = "강한 착지 → 젖음",
            ["072"] = "젖음 + 투척 → 젖음",
            ["076"] = "보호막",
            ["090"] = "고정 + 근접 → 끌림",
            ["098"] = "강한 착지 + 투척 → 끌림",
            ["106"] = "강한 착지 → 미끼",
            ["112"] = "미끼 → 밀려남",
            ["116"] = "회복 → 미끼",
            ["G001"] = "투척",
            ["G006"] = "근접 + 투척 → 파편",
            ["G007"] = "투척 → 둔화",
            ["G011"] = "근접",
            ["G012"] = "근접 → 비틀거림",
            ["G013"] = "근접",
            ["G014"] = "근접 → 고정",
            ["G016"] = "근접 → 파편",
            ["G017"] = "근접 → 파문 → 밀려남",
            ["G018"] = "처치 → 근접",
            ["G019"] = "근접",
            ["G021"] = "근접 → 표식 → 고정",
            ["G023"] = "근접 → 밀려남",
            ["G025"] = "비틀거림 + 근접 → 비틀거림",
            ["G030"] = "피격 → 둔화",
            ["G031"] = "보행",
            ["G041"] = "피격 → 회복",
            ["G042"] = "회복 + 피격 → 고정",
            ["G043"] = "피격 + 회복",
            ["G044"] = "피격 → 보호막",
            ["G046"] = "회복",
            ["G048"] = "피격 → 보호막",
            ["G061"] = "처치 + 보행 → 미끼",
            ["G081"] = "근접 → 방전",
            ["G094"] = "처치 → 회복",
            ["G095"] = "근접 + 처치 → 보호막",
            ["G097"] = "비틀거림",
            ["G098"] = "근접",
        };

        private static Dictionary<string, (string[] Triggers, string[] Results)> _parsed;

        /// <summary>표에 있는 아이템 id(효과가 작동하는 것만).</summary>
        public static IEnumerable<string> Ids => Table.Keys;

        /// <summary>도감 "효과 연계" 칸 그대로(예: "투척 → 도탄"). 표에 없으면 빈 문자열.</summary>
        public static string TextOf(string id)
        {
            return id != null && Table.TryGetValue(id, out string text) ? text : string.Empty;
        }

        /// <summary>
        /// <paramref name="fromId"/> 의 결과가 <paramref name="toId"/> 의 발동 조건이 되는가.
        /// 같은 아이템, 표에 없는 아이템, 플레이어 행동으로만 이어지는 경우는 아니다.
        /// </summary>
        public static bool Feeds(string fromId, string toId)
        {
            if (fromId == toId || !TryParse(fromId, out _, out string[] results) || !TryParse(toId, out string[] triggers, out _))
            {
                return false;
            }

            foreach (string result in results)
            {
                if (Actions.Contains(result))
                {
                    continue;
                }

                foreach (string trigger in triggers)
                {
                    if (Reacts(trigger, result))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>발동 조건(화살표 앞, "+" 로 나눈 것). 표에 없으면 빈 목록.</summary>
        public static IReadOnlyList<string> TriggersOf(string id)
        {
            TryParse(id, out string[] triggers, out _);
            return triggers;
        }

        /// <summary>만들어 내는 결과(화살표 뒤, 순서대로). 표에 없으면 빈 목록.</summary>
        public static IReadOnlyList<string> ResultsOf(string id)
        {
            TryParse(id, out _, out string[] results);
            return results;
        }

        /// <summary>플레이어 행동·적의 일이라 아이템끼리 잇지 않는 낱말인가(근접·투척·보행·피격·처치·강한 착지).</summary>
        public static bool IsAction(string term) => term != null && Actions.Contains(term);

        /// <summary>결과 <paramref name="result"/> 가 조건 <paramref name="trigger"/> 을 발동시키는가.</summary>
        public static bool Reacts(string trigger, string result)
        {
            // 밀려난 적은 벽을 만날 수 있다. 벽 충돌 아이템은 미는 아이템 없이는 발동하지 않는다.
            return trigger == result || (trigger == "벽 충돌" && result == "밀려남");
        }

        private static bool TryParse(string id, out string[] triggers, out string[] results)
        {
            if (_parsed == null)
            {
                _parsed = new Dictionary<string, (string[], string[])>(Table.Count, StringComparer.Ordinal);
                foreach (KeyValuePair<string, string> pair in Table)
                {
                    string[] steps = pair.Value.Split('→');
                    string[] head = steps[0].Split('+');
                    for (int i = 0; i < head.Length; i++)
                    {
                        head[i] = head[i].Trim();
                    }

                    var tail = new string[steps.Length - 1];
                    for (int i = 1; i < steps.Length; i++)
                    {
                        tail[i - 1] = steps[i].Trim();
                    }

                    _parsed[pair.Key] = (head, tail);
                }
            }

            if (id != null && _parsed.TryGetValue(id, out (string[] Triggers, string[] Results) entry))
            {
                triggers = entry.Triggers;
                results = entry.Results;
                return true;
            }

            triggers = Array.Empty<string>();
            results = Array.Empty<string>();
            return false;
        }
    }
}
