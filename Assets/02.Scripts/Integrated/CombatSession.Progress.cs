using System.Collections.Generic;
using CUBE.Combat;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary>
    /// <see cref="CombatSession"/> 의 주무기 진화·각성: 단계 확인, 각성 재료가 되는 행동 기록, 같은 무기 합치기(희생), 대가 각성.
    /// 규칙은 <see cref="WeaponEvolution"/>·<see cref="WeaponAwakening"/> 에 있다(docs/design/주무기-진화-방식.md).
    /// </summary>
    internal sealed partial class CombatSession
    {
        // PROVISIONAL(확정 아님): 연속처치 시련(3초 안에 5마리), 다중 시련(한 동작에 3마리).
        private const float RampageSeconds = 3f;
        private const int RampageKills = 5;
        private const int MultiHitTargets = 3;

        private readonly System.Random _luck = new();
        private readonly Queue<float> _recentKills = new();
        private readonly List<WeaponDeed> _killTrials = new();
        private readonly HashSet<int> _actionTargets = new();
        private Weapon _actionWeapon;
        private string _stageWeaponId;
        private WeaponStage _shownStage;
        private int _maxHealthLoss;

        /// <summary>무기 종류별 진화·각성 기록(한 판).</summary>
        public WeaponProgressBook Progress { get; } = new();

        /// <summary>손에 든 무기의 기록.</summary>
        public WeaponProgress CurrentProgress => Progress.Of(Weapon.Current.Id);

        /// <summary>손에 든 무기의 단계. 처음 진화·각성하면 알림을 띄운다.</summary>
        public WeaponStage CurrentStage()
        {
            Weapon current = Weapon.Current;
            WeaponStage stage = WeaponEvolution.StageOf(current.Id, Items, CurrentProgress);
            if (_stageWeaponId == current.Id && stage > _shownStage)
            {
                ShowBanner($"{WeaponEvolution.NameAt(current.Id, stage)} {(stage == WeaponStage.Awakened ? "각성!" : "진화!")}");
                Log(CombatEventKind.Gear, $"{current.DisplayName} → {WeaponEvolution.NameAt(current.Id, stage)} ({(stage == WeaponStage.Awakened ? "각성" : "진화")})");
            }

            _stageWeaponId = current.Id;
            _shownStage = stage;
            return stage;
        }

        /// <summary>무기 종류의 지금 단계.</summary>
        private WeaponStage StageOfWeapon(Weapon weapon) => WeaponEvolution.StageOf(weapon.Id, Items, Progress.Of(weapon.Id));

        private int ReflectedDamageOf(Weapon weapon)
        {
            // 성문 방패(냄비 뚜껑 각성)와 거울 방패는 되돌린 탄이 훨씬 아프다(WeaponArts.ReflectedDamageScale).
            return ReflectedDamage * WeaponArts.ReflectedDamageScale(weapon, StageOfWeapon(weapon));
        }

        /// <summary>단계 배율을 곱한 무기 피해(최소 원래 피해).</summary>
        private int StagedDamage(Weapon weapon)
        {
            WeaponStage stage = WeaponEvolution.StageOf(weapon.Id, Items, Progress.Of(weapon.Id));
            float multiplier = WeaponAwakening.PowerMultiplier(stage, WeaponAwakening.StarsOf(weapon.Id));
            return Mathf.Max(weapon.Damage, Mathf.RoundToInt(weapon.Damage * multiplier)) + GrowthPower(weapon);
        }

        /// <summary>대가가 있는 각성을 치른다(작업장·탐험의 G 키).</summary>
        public bool TryAwakenWithPrice()
        {
            Weapon current = Weapon.Current;
            int maxHealth = PlayerHealth.Max;
            if (!WeaponAwakening.HasPrice(current.Id) || !WeaponAwakening.TryAwaken(current.Id, Items, CurrentProgress, ref maxHealth))
            {
                return false;
            }

            if (maxHealth != PlayerHealth.Max)
            {
                _maxHealthLoss += PlayerHealth.Max - maxHealth;
                var health = new Health(maxHealth);
                health.TryDamage(Mathf.Max(0, maxHealth - Mathf.Min(PlayerHealth.Current, maxHealth)));
                PlayerHealth = health;
            }

            CurrentStage();
            return true;
        }

        // 적 하나를 때렸다. 쓰러졌으면 처치 계열 시련(_killTrials의 trialsFrom부터, 맞기 직전에 모음)도 센다.
        private void RecordStrike(Weapon weapon, bool killed, int trialsFrom)
        {
            int trialCount = _killTrials.Count - trialsFrom;
            if (weapon == null || weapon == CUBE.Combat.Weapon.BareHands)
            {
                _killTrials.RemoveRange(trialsFrom, trialCount);
                return;
            }

            WeaponProgress progress = Progress.Of(weapon.Id);
            RecordDeed(weapon, progress, WeaponDeed.Hit);
            if (!killed)
            {
                _killTrials.RemoveRange(trialsFrom, trialCount);
                return;
            }

            RecordDeed(weapon, progress, WeaponDeed.Kill);
            for (int i = trialsFrom; i < trialsFrom + trialCount; i++)
            {
                RecordDeed(weapon, progress, _killTrials[i]);
            }

            _killTrials.RemoveRange(trialsFrom, trialCount);

            float now = Time.time;
            _recentKills.Enqueue(now);
            while (_recentKills.Count > 0 && now - _recentKills.Peek() > RampageSeconds)
            {
                _recentKills.Dequeue();
            }

            if (_recentKills.Count >= RampageKills)
            {
                _recentKills.Clear();
                RecordDeed(weapon, progress, WeaponDeed.Rampage);
            }
        }

        // 한 동작이 끝났다. 서로 다른 적을 여럿 맞혔으면 다중 시련이다.
        private void RecordAction(Weapon weapon, int distinctTargets)
        {
            if (weapon != null && distinctTargets >= MultiHitTargets)
            {
                RecordDeed(weapon, Progress.Of(weapon.Id), WeaponDeed.MultiHit);
            }
        }

        private void RecordChestOpened()
        {
            Weapon current = Weapon.Current;
            if (current != CUBE.Combat.Weapon.BareHands)
            {
                RecordDeed(current, CurrentProgress, WeaponDeed.ChestOpen);
            }
        }

        // 바닥의 같은 무기를 손의 무기에 합친다(희생 재료가 있는 각성만). 합쳤으면 true.
        private bool TryMergeSameWeapon(Weapon ground)
        {
            Weapon current = Weapon.Current;
            if (ground == null || current.Id != ground.Id || CurrentStage() != WeaponStage.Evolved || !NeedsSacrifice(current.Id))
            {
                return false;
            }

            RecordDeed(current, CurrentProgress, WeaponDeed.Sacrifice);
            ShowBanner($"{WeaponEvolution.NameAt(current.Id, WeaponStage.Evolved)} 합침 ({CurrentProgress.CountOf(WeaponDeed.Sacrifice)}/{SacrificeNeeded(current.Id)})");
            return true;
        }

        private void RecordDeed(Weapon weapon, WeaponProgress progress, WeaponDeed deed)
        {
            WeaponEvolution.StageOf(weapon.Id, Items, progress);
            WeaponAwakening.Record(weapon.Id, progress, deed, 1, _luck.NextDouble);
        }

        private static bool NeedsSacrifice(string weaponId) => SacrificeNeeded(weaponId) > 0;

        private static int SacrificeNeeded(string weaponId)
        {
            foreach (AwakeningRequirement requirement in WeaponAwakening.RecipeOf(weaponId))
            {
                if (requirement.Kind == AwakeningRequirementKind.Deed && requirement.Deed == WeaponDeed.Sacrifice)
                {
                    return requirement.Count;
                }
            }

            return 0;
        }

        private void ResetProgress()
        {
            Progress.Clear();
            _recentKills.Clear();
            _stageWeaponId = null;
            _shownStage = WeaponStage.Base;
            _maxHealthLoss = 0;
        }
    }
}
