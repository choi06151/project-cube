using System;
using System.Collections.Generic;
using CUBE.Inventory;
using CUBE.Loot;

namespace CUBE.Combat
{
    /// <summary>
    /// 각성 재료 조합·점수·별·성능 배율(docs/design/주무기-진화-방식.md). 각성은 진화한 무기에서만 일어난다.
    /// 점수표·별 경계·배율은 모두 PROVISIONAL(확정 아님).
    /// </summary>
    public static class WeaponAwakening
    {
        private const float EvolvedMultiplier = 1.5f;
        private const float AwakenedBase = 2.0f;
        private const float AwakenedPerStar = 0.25f;
        private const float LuckAttemptsPerPoint = 5f;
        private const float HealthPricePoints = 2f;

        private static readonly float[] StarCeilings = { 2f, 3.5f, 5f, 7f };

        private static Dictionary<string, WeaponAwakeningEntry> _byId;

        /// <summary>각성 재료 조합. 모르는 무기면 빈 목록.</summary>
        public static IReadOnlyList<AwakeningRequirement> RecipeOf(string weaponId) =>
            Find(weaponId)?.Requirements ?? Array.Empty<AwakeningRequirement>();

        /// <summary>문서 표에 적힌 별(계산값과 맞는지 테스트가 본다).</summary>
        public static int BookStarsOf(string weaponId) => Find(weaponId)?.BookStars ?? 0;

        /// <summary>조합 점수(1절 점수표의 합).</summary>
        public static float ScoreOf(string weaponId)
        {
            float score = 0f;
            ItemGrade weaponGrade = ItemGradeCatalog.TryGetWeaponGrade(weaponId, out ItemGrade g) ? g : ItemGrade.Common;
            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                score += ScoreOf(requirement, weaponGrade);
            }

            return score;
        }

        /// <summary>난이도 별(1~5). 모르는 무기면 0.</summary>
        public static int StarsOf(string weaponId)
        {
            if (Find(weaponId) == null)
            {
                return 0;
            }

            float score = ScoreOf(weaponId);
            for (int i = 0; i < StarCeilings.Length; i++)
            {
                if (score <= StarCeilings[i] + 0.001f)
                {
                    return i + 1;
                }
            }

            return StarCeilings.Length + 1;
        }

        /// <summary>기본 무기 대비 피해·효과 크기 배율.</summary>
        public static float PowerMultiplier(WeaponStage stage, int stars)
        {
            return stage switch
            {
                WeaponStage.Evolved => EvolvedMultiplier,
                WeaponStage.Awakened => AwakenedBase + (AwakenedPerStar * (Math.Max(1, stars) - 1)),
                _ => 1f,
            };
        }

        /// <summary>
        /// 무기 행동을 기록한다. 진화한 뒤에만 쌓인다. 운 재료의 때와 같은 행동이면 <paramref name="roll"/>(0~1)로 굴린다.
        /// </summary>
        public static void Record(string weaponId, WeaponProgress progress, WeaponDeed deed, int count = 1, Func<double> roll = null)
        {
            if (progress == null || progress.Stage != WeaponStage.Evolved || count <= 0)
            {
                return;
            }

            progress.Add(deed, count);
            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                if (requirement.Kind != AwakeningRequirementKind.Luck || requirement.Deed != deed || roll == null)
                {
                    continue;
                }

                for (int i = 0; i < count; i++)
                {
                    if (requirement.Consecutive && progress.LuckSuccesses >= requirement.Count)
                    {
                        break;
                    }

                    if (roll() < requirement.Chance)
                    {
                        progress.LuckSuccesses++;
                    }
                    else if (requirement.Consecutive)
                    {
                        progress.LuckSuccesses = 0;
                    }
                }
            }
        }

        /// <summary>대가를 뺀 재료가 모두 갖춰졌는가.</summary>
        public static bool RequirementsMet(string weaponId, CollectedItems items, WeaponProgress progress)
        {
            if (Find(weaponId) == null || items == null || progress == null)
            {
                return false;
            }

            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                if (!IsRequirementMet(weaponId, requirement, items, progress))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 대가를 뺀 재료 중 갖춰진 수와 전체 수(HUD 조건 한 줄용). 대가는 각성하는 순간 치르므로 세지 않는다.
        /// 모르는 무기이거나 인자가 null 이면 (0, 0).
        /// </summary>
        public static (int Met, int Total) ProgressOf(string weaponId, CollectedItems items, WeaponProgress progress)
        {
            if (Find(weaponId) == null || items == null || progress == null)
            {
                return (0, 0);
            }

            int met = 0;
            int total = 0;
            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                if (requirement.Kind == AwakeningRequirementKind.PriceHealth || requirement.Kind == AwakeningRequirementKind.PriceItem)
                {
                    continue;
                }

                total++;
                if (IsRequirementMet(weaponId, requirement, items, progress))
                {
                    met++;
                }
            }

            return (met, total);
        }

        /// <summary>재료 하나가 갖춰졌는가(대가 재료는 항상 true 이니 표시할 때 따로 가른다).</summary>
        public static bool IsRequirementMet(string weaponId, AwakeningRequirement requirement, CollectedItems items, WeaponProgress progress)
        {
            return requirement.Kind switch
            {
                AwakeningRequirementKind.Key => items.Contains(requirement.ItemId),
                AwakeningRequirementKind.Family => WeaponEvolution.FamilyItemCount(weaponId, items) >= requirement.Count,
                AwakeningRequirementKind.Deed => progress.CountOf(requirement.Deed) >= requirement.Count,
                AwakeningRequirementKind.Luck => progress.LuckSuccesses >= requirement.Count,
                _ => true,
            };
        }

        /// <summary>대가가 있는 조합인가(각성 순간 플레이어가 고른다).</summary>
        public static bool HasPrice(string weaponId)
        {
            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                if (requirement.Kind == AwakeningRequirementKind.PriceHealth || requirement.Kind == AwakeningRequirementKind.PriceItem)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>진화한 상태에서 재료가 갖춰졌고 대가도 치를 수 있는가. 마지막 체력은 바칠 수 없다.</summary>
        public static bool CanAwaken(string weaponId, CollectedItems items, WeaponProgress progress, int maxHealth)
        {
            if (WeaponEvolution.StageOf(weaponId, items, progress) != WeaponStage.Evolved || !RequirementsMet(weaponId, items, progress))
            {
                return false;
            }

            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                if (requirement.Kind == AwakeningRequirementKind.PriceHealth && maxHealth - requirement.Count < 1)
                {
                    return false;
                }

                if (requirement.Kind == AwakeningRequirementKind.PriceItem && PriceItemFor(weaponId, items, requirement.Grade) == null)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>대가를 치르고 각성한다. 아이템 대가는 조건에 맞는 것 중 가장 낮은 등급(열쇠 제외)을 바친다.</summary>
        public static bool TryAwaken(string weaponId, CollectedItems items, WeaponProgress progress, ref int maxHealth)
        {
            if (!CanAwaken(weaponId, items, progress, maxHealth))
            {
                return false;
            }

            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                if (requirement.Kind == AwakeningRequirementKind.PriceHealth)
                {
                    maxHealth -= requirement.Count;
                }
                else if (requirement.Kind == AwakeningRequirementKind.PriceItem)
                {
                    items.Remove(PriceItemFor(weaponId, items, requirement.Grade));
                }
            }

            progress.Paid = true;
            progress.Stage = WeaponStage.Awakened;
            return true;
        }

        private static string PriceItemFor(string weaponId, CollectedItems items, ItemGrade minimum)
        {
            IReadOnlyList<string> keys = WeaponEvolution.KeysOf(weaponId);
            string best = null;
            ItemGrade bestGrade = ItemGrade.Mythic;
            for (int i = 0; i < items.Count; i++)
            {
                string id = items[i].Id;
                if (!ItemGradeCatalog.TryGetItemGrade(id, out ItemGrade grade) || grade < minimum || Contains(keys, id) || IsRecipeKey(weaponId, id))
                {
                    continue;
                }

                if (best == null || grade < bestGrade)
                {
                    best = id;
                    bestGrade = grade;
                }
            }

            return best;
        }

        private static bool IsRecipeKey(string weaponId, string itemId)
        {
            foreach (AwakeningRequirement requirement in RecipeOf(weaponId))
            {
                if (requirement.Kind == AwakeningRequirementKind.Key && requirement.ItemId == itemId)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Contains(IReadOnlyList<string> list, string value)
        {
            foreach (string item in list)
            {
                if (item == value)
                {
                    return true;
                }
            }

            return false;
        }

        private static float ScoreOf(AwakeningRequirement requirement, ItemGrade weaponGrade)
        {
            switch (requirement.Kind)
            {
                case AwakeningRequirementKind.Key:
                    return ItemGradeCatalog.TryGetItemGrade(requirement.ItemId, out ItemGrade grade) ? KeyPoints(grade) : 0f;
                case AwakeningRequirementKind.Family:
                    return requirement.Count * 0.5f;
                case AwakeningRequirementKind.Deed:
                    return requirement.Deed == WeaponDeed.Sacrifice
                        ? requirement.Count * SacrificePoints(weaponGrade)
                        : requirement.Count * DeedPoints(requirement.Deed);
                case AwakeningRequirementKind.Luck:
                    return ExpectedAttempts(requirement) / LuckAttemptsPerPoint;
                case AwakeningRequirementKind.PriceHealth:
                    return requirement.Count * HealthPricePoints;
                case AwakeningRequirementKind.PriceItem:
                    return KeyPoints(requirement.Grade);
                default:
                    return 0f;
            }
        }

        // 운 재료를 채우는 데 드는 기대 시도 수. 연속형은 실패하면 처음부터라 (1 - p^k) / ((1 - p) p^k).
        private static float ExpectedAttempts(AwakeningRequirement requirement)
        {
            double p = requirement.Chance;
            int k = requirement.Count;
            if (!requirement.Consecutive)
            {
                return (float)(k / p);
            }

            double pk = Math.Pow(p, k);
            return (float)((1 - pk) / ((1 - p) * pk));
        }

        private static float KeyPoints(ItemGrade grade)
        {
            return grade switch
            {
                ItemGrade.Rare => 1.5f,
                ItemGrade.Epic => 2f,
                ItemGrade.Legendary => 3f,
                ItemGrade.Mythic => 4f,
                _ => 1f,
            };
        }

        private static float SacrificePoints(ItemGrade weaponGrade)
        {
            return weaponGrade switch
            {
                ItemGrade.Rare => 1f,
                ItemGrade.Epic => 1.5f,
                ItemGrade.Legendary => 2.5f,
                ItemGrade.Mythic => 4f,
                _ => 0.5f,
            };
        }

        private static float DeedPoints(WeaponDeed deed)
        {
            return deed switch
            {
                WeaponDeed.Hit => 1f / 60f,
                WeaponDeed.MultiHit => 0.3f,
                WeaponDeed.WallKill => 0.3f,
                WeaponDeed.Rampage => 0.6f,
                WeaponDeed.WetKill => 0.1f,
                WeaponDeed.BurnKill => 0.1f,
                WeaponDeed.FrozenKill => 0.1f,
                WeaponDeed.PoisonKill => 0.1f,
                WeaponDeed.WeatherKill => 0.2f,
                WeaponDeed.BossKill => 1.5f,
                _ => 1f / 15f,
            };
        }

        private static WeaponAwakeningEntry Find(string weaponId)
        {
            if (weaponId == null)
            {
                return null;
            }

            if (_byId == null)
            {
                var map = new Dictionary<string, WeaponAwakeningEntry>(WeaponAwakeningData.Entries.Length, StringComparer.Ordinal);
                foreach (WeaponAwakeningEntry entry in WeaponAwakeningData.Entries)
                {
                    map.Add(entry.WeaponId, entry);
                }

                _byId = map;
            }

            return _byId.TryGetValue(weaponId, out WeaponAwakeningEntry found) ? found : null;
        }
    }
}
