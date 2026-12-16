using System;
using System.Collections.Generic;
using CUBE.Inventory;
using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>
    /// 주무기 진화·각성 조건과 단계별 이름·문장(docs/design/주무기-도감-개편.md "읽는 법").
    /// 진화: 그 무기를 든 채 진화 열쇠 1종 + 무기 계열 아이템 3개(열쇠 자신은 세지 않고, 같은 아이템을 여러 개 모으면 개수만큼 센다).
    /// 각성: 진화한 뒤 무기마다 다른 재료 조합을 채운다(<see cref="WeaponAwakening"/>, docs/design/주무기-진화-방식.md). 세부 해석은 PROVISIONAL(확정 아님).
    /// </summary>
    public static class WeaponEvolution
    {
        // PROVISIONAL(확정 아님): 도감 기준값.
        private const int FamilyItemsToEvolve = 3;

        private static Dictionary<string, WeaponRosterEntry> _byId;

        /// <summary>도감 이름. 모르는 무기면 빈 문자열.</summary>
        public static string BookNameOf(string weaponId) => Find(weaponId)?.Name ?? string.Empty;

        /// <summary>도감 유형 칸.</summary>
        public static WeaponBookKind BookKindOf(string weaponId) => Find(weaponId)?.Kind ?? WeaponBookKind.Melee;

        /// <summary>도감 계열. 모르는 무기(맨손 포함)는 타격.</summary>
        public static ItemFamily FamilyOf(string weaponId) => Find(weaponId)?.Family ?? ItemFamily.Strike;

        /// <summary>각성 열쇠 3종(아이템 ID). 첫째가 진화 열쇠다. 모르는 무기면 빈 목록.</summary>
        public static IReadOnlyList<string> KeysOf(string weaponId) => Find(weaponId)?.Keys ?? Array.Empty<string>();

        /// <summary>진화형 이름.</summary>
        public static string EvolvedNameOf(string weaponId) => Find(weaponId)?.EvolvedName ?? string.Empty;

        /// <summary>각성형 이름.</summary>
        public static string AwakenedNameOf(string weaponId) => Find(weaponId)?.AwakenedName ?? string.Empty;

        /// <summary>단계별 이름.</summary>
        public static string NameAt(string weaponId, WeaponStage stage)
        {
            WeaponRosterEntry entry = Find(weaponId);
            if (entry == null)
            {
                return string.Empty;
            }

            return stage switch
            {
                WeaponStage.Evolved => entry.EvolvedName,
                WeaponStage.Awakened => entry.AwakenedName,
                _ => entry.Name,
            };
        }

        /// <summary>단계별 공격 문장(도감 공격·진화·각성 칸).</summary>
        public static string TextAt(string weaponId, WeaponStage stage)
        {
            WeaponRosterEntry entry = Find(weaponId);
            if (entry == null)
            {
                return string.Empty;
            }

            return stage switch
            {
                WeaponStage.Evolved => entry.EvolvedText,
                WeaponStage.Awakened => entry.AwakenedText,
                _ => entry.Attack,
            };
        }

        /// <summary>모은 아이템만 보고 진화 조건을 채웠는지(기본 또는 진화). 각성은 기록이 필요해 <see cref="StageOf(string, CollectedItems, WeaponProgress)"/> 가 본다.</summary>
        public static WeaponStage StageOf(string weaponId, CollectedItems items)
        {
            WeaponRosterEntry entry = Find(weaponId);
            if (entry == null || items == null)
            {
                return WeaponStage.Base;
            }

            bool evolved = items.Contains(entry.Keys[0]) && FamilyItemCount(weaponId, items) >= FamilyItemsToEvolve;
            return evolved ? WeaponStage.Evolved : WeaponStage.Base;
        }

        /// <summary>기록을 보고 이 무기가 도달한 단계. 한 번 도달한 단계는 내려가지 않는다.</summary>
        /// <remarks>대가가 있는 각성은 여기서 일어나지 않는다. 플레이어가 고르면 <see cref="WeaponAwakening.TryAwaken"/> 로 한다.</remarks>
        public static WeaponStage StageOf(string weaponId, CollectedItems items, WeaponProgress progress)
        {
            if (progress == null)
            {
                return StageOf(weaponId, items);
            }

            if (progress.Stage == WeaponStage.Base && StageOf(weaponId, items) == WeaponStage.Evolved)
            {
                progress.Stage = WeaponStage.Evolved;
            }

            if (progress.Stage == WeaponStage.Evolved && !WeaponAwakening.HasPrice(weaponId)
                && WeaponAwakening.RequirementsMet(weaponId, items, progress))
            {
                progress.Stage = WeaponStage.Awakened;
            }

            return progress.Stage;
        }

        /// <summary>진화에 필요한 계열 아이템 수.</summary>
        public static int FamilyItemsNeeded => FamilyItemsToEvolve;

        /// <summary>진화 조건으로 세는 계열 아이템 수(열쇠 3종은 빼고, 겹친 개수만큼 센다).</summary>
        public static int FamilyItemCount(string weaponId, CollectedItems items)
        {
            WeaponRosterEntry entry = Find(weaponId);
            if (entry == null || items == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < items.Count; i++)
            {
                CollectedItem item = items[i];
                if (!IsKey(entry, item.Id) && HasFamily(item.Id, entry.Family))
                {
                    count += item.Count;
                }
            }

            return count;
        }

        /// <summary><see cref="FamilyItemCount"/> 에 세어지는 아이템 id(열쇠 제외, 겹친 것은 한 번만, 얻은 순서). 조건 표시에서 이름을 나열한다.</summary>
        public static IReadOnlyList<string> FamilyItemIds(string weaponId, CollectedItems items)
        {
            var ids = new List<string>();
            WeaponRosterEntry entry = Find(weaponId);
            if (entry == null || items == null)
            {
                return ids;
            }

            for (int i = 0; i < items.Count; i++)
            {
                string id = items[i].Id;
                if (!IsKey(entry, id) && HasFamily(id, entry.Family))
                {
                    ids.Add(id);
                }
            }

            return ids;
        }

        private static bool IsKey(WeaponRosterEntry entry, string itemId)
        {
            foreach (string key in entry.Keys)
            {
                if (string.Equals(key, itemId, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasFamily(string itemId, ItemFamily family)
        {
            foreach (ItemFamily f in ThreeBiomeCatalogData.FamiliesOf(itemId))
            {
                if (f == family)
                {
                    return true;
                }
            }

            return false;
        }

        private static WeaponRosterEntry Find(string weaponId)
        {
            if (weaponId == null)
            {
                return null;
            }

            if (_byId == null)
            {
                var map = new Dictionary<string, WeaponRosterEntry>(WeaponRosterData.Entries.Length, StringComparer.Ordinal);
                foreach (WeaponRosterEntry entry in WeaponRosterData.Entries)
                {
                    map.Add(entry.Id, entry);
                }

                _byId = map;
            }

            return _byId.TryGetValue(weaponId, out WeaponRosterEntry found) ? found : null;
        }
    }
}
