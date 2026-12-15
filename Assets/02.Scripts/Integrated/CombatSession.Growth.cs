using System.Collections.Generic;
using System.Text;
using CUBE.Combat;
using CUBE.Inventory;
using CUBE.Loot;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 의 처치 보상과 무기 성장(PRD 2026-12-14): 처치 경험치, 주무기 숙련 단계(이름 접두어·스탯),
    /// 강화 시설에서 경험치로 붙이는 파츠. 규칙은 <see cref="KillReward"/>·<see cref="WeaponMastery"/>·<see cref="WeaponEnhancements"/> 에 있다.
    /// </summary>
    internal sealed partial class CombatSession
    {
        // PROVISIONAL(확정 아님): 모닥불 점화 때 달아나는 적의 속도(m/s).
        private const float FleeSpeed = 7f;

        private System.Random _enhanceRandom = new();
        private readonly List<string> _synergyIds = new();
        private IReadOnlyList<Synergy> _synergies = new Synergy[0];
        private int _synergyKey = int.MinValue;

        /// <summary>처치로 모은 경험치(강화 재화).</summary>
        public ExperiencePurse Experience { get; } = new();

        /// <summary>무기별 숙련 기록.</summary>
        public WeaponMasteryBook Mastery { get; } = new();

        /// <summary>무기별 강화 파츠.</summary>
        public WeaponEnhancements Parts { get; } = new();

        /// <summary>손에 든 무기의 숙련 단계.</summary>
        public int CurrentMasteryLevel => Mastery.LevelOf(Weapon.Current.Id, StageOfWeapon(Weapon.Current));

        /// <summary>손에 든 무기를 강화한다. 경험치가 부족하면 안내만 띄운다.</summary>
        public bool TryEnhanceCurrent()
        {
            Weapon current = Weapon.Current;
            if (!Parts.TryEnhance(current.Id, Experience, _enhanceRandom, out WeaponPart part))
            {
                ShowBanner($"경험치가 부족하다 ({Experience.Amount}/{WeaponEnhancements.Cost})");
                return false;
            }

            ShowBanner($"강화! {part.DisplayName} — {StatText(part.Stat, part.Amount)}");
            Log(CombatEventKind.Gear, $"{current.DisplayName} 강화: {part.DisplayName} ({StatText(part.Stat, part.Amount)}), 경험치 -{WeaponEnhancements.Cost}");
            return true;
        }

        private void ResetGrowth(int seed)
        {
            Experience.Clear();
            Mastery.Clear();
            Parts.Clear();
            _enhanceRandom = new System.Random(seed);
        }

        // 처치마다 경험치와, 지금 손에 든 주무기의 숙련도가 한 번씩 오른다.
        private void OnEnemyDefeated(BiomeEnemyField.SpawnEntry entry)
        {
            Weapon current = Weapon.Current;
            WeaponStage stage = StageOfWeapon(current);
            int before = Mastery.LevelOf(current.Id, stage);
            KillReward.Grant(Experience, Mastery, current.Id, stage, KillReward.ExperienceFor(entry?.Spec));
            int after = Mastery.LevelOf(current.Id, stage);
            if (after > before)
            {
                string name = WeaponMastery.PrefixedName(StageName(current, stage), after);
                MasteryBonus bonus = WeaponMastery.BonusFor(current.AttackKind, after);
                ShowBanner($"숙련 상승: {name}");
                Log(CombatEventKind.Gear, $"{name} (숙련 {after + 1}단계, {StatText(bonus.Stat, bonus.Amount)})");
            }
        }

        // 숙련과 파츠가 그 무기에 더하는 값(무기를 바꾸면 따라 바뀐다).
        private float GrowthBonus(Weapon weapon, ItemStat stat)
        {
            WeaponStage stage = StageOfWeapon(weapon);
            MasteryBonus mastery = WeaponMastery.BonusFor(weapon.AttackKind, Mastery.LevelOf(weapon.Id, stage));
            float total = mastery.Stat == stat ? mastery.Amount : 0f;
            IReadOnlyList<WeaponPart> parts = Parts.PartsOf(weapon.Id);
            for (int i = 0; i < parts.Count; i++)
            {
                if (parts[i].Stat == stat)
                {
                    total += parts[i].Amount;
                }
            }

            return total;
        }

        private int GrowthPower(Weapon weapon) => (int)GrowthBonus(weapon, ItemStat.AttackPower);

        private static string StageName(Weapon weapon, WeaponStage stage)
        {
            return stage == WeaponStage.Base ? weapon.DisplayName : WeaponEvolution.NameAt(weapon.Id, stage);
        }

        private string GrowthText(Weapon weapon)
        {
            WeaponStage stage = StageOfWeapon(weapon);
            float points = Mastery.PointsOf(weapon.Id, stage);
            int level = WeaponMastery.LevelFor(points);
            string next = level + 1 < WeaponMastery.LevelCount ? $"{(int)WeaponMastery.ProgressPercent(points)}%" : "최고";
            var text = new StringBuilder();
            text.Append($"\n경험치 {Experience.Amount} · 숙련 {WeaponMastery.Prefix(level)} {next}");
            IReadOnlyList<WeaponPart> parts = Parts.PartsOf(weapon.Id);
            if (parts.Count > 0)
            {
                text.Append("\n파츠:");
                for (int i = 0; i < parts.Count; i++)
                {
                    text.Append($" {parts[i].DisplayName}({StatText(parts[i].Stat, parts[i].Amount)})");
                }
            }

            return text.ToString();
        }

        // 시너지 HUD 근거. 장비 조합이 바뀐 프레임에만 다시 계산한다.
        private IReadOnlyList<Synergy> CurrentSynergies()
        {
            Weapon current = Weapon.Current;
            int key = current.Id.GetHashCode();
            for (int i = 0; i < Items.Count; i++)
            {
                key = unchecked((key * 31) + Items[i].Id.GetHashCode());
            }

            if (key == _synergyKey)
            {
                return _synergies;
            }

            _synergyKey = key;
            _synergyIds.Clear();
            for (int i = 0; i < Items.Count; i++)
            {
                _synergyIds.Add(Items[i].Id);
            }

            _synergies = SynergyChains.Build(current.Id, WeaponSynergyTerms.Of(current.EffectKind), _synergyIds);
            return _synergies;
        }

        private string EquipName(string id)
        {
            return id == Weapon.Current.Id ? $"[주무기] {Weapon.Current.DisplayName}" : ThreeBiomeCatalogData.NameOf(id);
        }

        private static string StatText(ItemStat stat, float amount)
        {
            return stat switch
            {
                ItemStat.AttackPower => $"공격력 +{amount:0}",
                ItemStat.AttackSpeed => $"공속 +{amount * 100f:0}%",
                ItemStat.MoveSpeed => $"이속 +{amount * 100f:0}%",
                _ => $"체력 +{amount:0}",
            };
        }
    }
}
