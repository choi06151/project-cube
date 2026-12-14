using System.Collections.Generic;

namespace CUBE.Inventory
{
    /// <summary>
    /// 시너지 HUD 의 근거(PRD 2026-12-14): 주무기 효과와 누적 아이템 연계 용어(<see cref="ItemChainTerms"/>)에서
    /// '장비가 효과를 일으키고 → 다른 아이템이 그 효과에 반응하는' 조합을 찾는다. 행동 낱말(근접·처치 등)로는 잇지 않는다.
    /// </summary>
    public static class SynergyChains
    {
        /// <summary>
        /// 성립한 시너지 목록(효과 용어가 처음 나온 순서). <paramref name="weaponTerm"/> 은 주무기가 일으키는 용어이며 없으면 null.
        /// 일으키는 쪽과 반응하는 쪽이 같은 장비 하나뿐이면 시너지가 아니다.
        /// </summary>
        public static IReadOnlyList<Synergy> Build(string weaponId, string weaponTerm, IReadOnlyList<string> itemIds)
        {
            var items = itemIds ?? new string[0];
            var terms = new List<string>();
            var sourcesByTerm = new Dictionary<string, List<string>>();
            if (!string.IsNullOrEmpty(weaponTerm) && !string.IsNullOrEmpty(weaponId))
            {
                AddSource(terms, sourcesByTerm, weaponTerm, weaponId);
            }

            foreach (string id in items)
            {
                foreach (string result in ItemChainTerms.ResultsOf(id))
                {
                    if (!ItemChainTerms.IsAction(result))
                    {
                        AddSource(terms, sourcesByTerm, result, id);
                    }
                }
            }

            var synergies = new List<Synergy>();
            foreach (string term in terms)
            {
                List<string> sources = sourcesByTerm[term];
                var reactors = new List<string>();
                foreach (string id in items)
                {
                    if (ReactsTo(id, term) && HasOther(sources, id))
                    {
                        reactors.Add(id);
                    }
                }

                if (reactors.Count == 0)
                {
                    continue;
                }

                var usedSources = new List<string>();
                foreach (string source in sources)
                {
                    if (HasOther(reactors, source))
                    {
                        usedSources.Add(source);
                    }
                }

                var results = new List<string>();
                foreach (string reactor in reactors)
                {
                    foreach (string result in ItemChainTerms.ResultsOf(reactor))
                    {
                        if (!results.Contains(result))
                        {
                            results.Add(result);
                        }
                    }
                }

                synergies.Add(new Synergy(term, usedSources, reactors, results));
            }

            return synergies;
        }

        private static void AddSource(List<string> terms, Dictionary<string, List<string>> sourcesByTerm, string term, string id)
        {
            if (!sourcesByTerm.TryGetValue(term, out List<string> sources))
            {
                sources = new List<string>();
                sourcesByTerm[term] = sources;
                terms.Add(term);
            }

            if (!sources.Contains(id))
            {
                sources.Add(id);
            }
        }

        private static bool ReactsTo(string id, string term)
        {
            foreach (string trigger in ItemChainTerms.TriggersOf(id))
            {
                if (ItemChainTerms.Reacts(trigger, term))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasOther(List<string> ids, string self)
        {
            foreach (string id in ids)
            {
                if (id != self)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
