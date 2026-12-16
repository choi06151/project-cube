using System;
using System.Collections.Generic;

namespace CUBE.Inventory
{
    /// <summary>
    /// 군계 시너지(디렉터 결정 2026-12-16, 롤체 특성 방식): 같은 군계 아이템을 서로 다른 종류로 모을수록 단계가 오른다.
    /// 시너지 이름은 군계 이름이다. 같은 아이템을 겹쳐 먹어도 한 번만 센다. 군계가 없는 공용 아이템은 세지 않는다.
    /// 단계별 효과(젖음·화상·밀려남 등)는 아직 정하지 않았다.
    /// </summary>
    public static class BiomeSynergy
    {
        // PROVISIONAL(확정 아님): 단계가 열리는 개수. 한 판에 모으는 아이템 수를 보고 정한다.
        private static readonly int[] Thresholds = { 2, 4, 6 };

        /// <summary>단계 개수(최고 단계 번호).</summary>
        public static int TierCount => Thresholds.Length;

        /// <summary>단계가 열리는 개수(작은 순).</summary>
        public static IReadOnlyList<int> TierThresholds => Thresholds;

        /// <summary>모은 종류 수 <paramref name="count"/> 에서 열린 단계(0 = 아직 없음).</summary>
        public static int TierOf(int count)
        {
            int tier = 0;
            for (int i = 0; i < Thresholds.Length; i++)
            {
                if (count >= Thresholds[i])
                {
                    tier = i + 1;
                }
            }

            return tier;
        }

        /// <summary>다음 단계가 열리는 개수. 이미 최고 단계면 0.</summary>
        public static int NextThreshold(int count)
        {
            for (int i = 0; i < Thresholds.Length; i++)
            {
                if (count < Thresholds[i])
                {
                    return Thresholds[i];
                }
            }

            return 0;
        }

        /// <summary>
        /// 모은 아이템 중 하나라도 있는 군계의 현황. 많이 모은 군계가 앞이고, 같으면 먼저 얻은 군계가 앞이다.
        /// <paramref name="biomeOf"/> 는 아이템 id 의 군계 id(공용·모르는 아이템은 null).
        /// </summary>
        public static IReadOnlyList<BiomeSynergyEntry> Standing(CollectedItems items, Func<string, string> biomeOf)
        {
            var result = new List<BiomeSynergyEntry>();
            if (items == null || biomeOf == null)
            {
                return result;
            }

            var order = new List<string>();
            var counts = new Dictionary<string, int>();
            for (int i = 0; i < items.Count; i++)
            {
                string biome = biomeOf(items[i].Id);
                if (string.IsNullOrEmpty(biome))
                {
                    continue;
                }

                if (!counts.ContainsKey(biome))
                {
                    order.Add(biome);
                    counts[biome] = 0;
                }

                counts[biome]++;
            }

            // 안정 정렬: 개수 내림차순, 같으면 얻은 순서.
            var sorted = new List<string>(order);
            for (int i = 1; i < sorted.Count; i++)
            {
                string current = sorted[i];
                int j = i - 1;
                while (j >= 0 && counts[sorted[j]] < counts[current])
                {
                    sorted[j + 1] = sorted[j];
                    j--;
                }

                sorted[j + 1] = current;
            }

            foreach (string biome in sorted)
            {
                int count = counts[biome];
                result.Add(new BiomeSynergyEntry(biome, count, TierOf(count), NextThreshold(count)));
            }

            return result;
        }

        /// <summary>그 군계 아이템 id 를 얻은 순서대로(겹친 것은 한 번만).</summary>
        public static IReadOnlyList<string> ItemsOf(string biomeId, CollectedItems items, Func<string, string> biomeOf)
        {
            var ids = new List<string>();
            if (items == null || biomeOf == null)
            {
                return ids;
            }

            for (int i = 0; i < items.Count; i++)
            {
                if (biomeOf(items[i].Id) == biomeId)
                {
                    ids.Add(items[i].Id);
                }
            }

            return ids;
        }
    }
}
