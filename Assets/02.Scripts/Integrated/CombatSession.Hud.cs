using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Loot;
using CUBE.World;
using UnityEngine;

namespace CUBE.Integrated
{
    /// <summary><see cref="CombatSession"/> 의 전투 HUD와 안내 문구. <c>Draw*</c> 는 OnGUI 안에서 부른다.</summary>
    internal sealed partial class CombatSession
    {
        private const float BreakMessageSeconds = 1.2f;
        private const float BannerSeconds = 2.4f;

        private ChestActor _revealChest;
        private string _revealName = string.Empty;
        private string _bannerText = string.Empty;
        private float _bannerTimer;
        private float _breakMessage;

        /// <summary>플레이어 머리 위에 잠시 안내를 띄운다.</summary>
        public void ShowBanner(string text)
        {
            _bannerText = text;
            _bannerTimer = BannerSeconds;
        }

        /// <summary>하트·누적 아이템·장착 칸과 스탯.</summary>
        public void DrawStatus()
        {
            HeartHud.Draw(PlayerHealth.Current, PlayerHealth.Max);
            ItemStackHud.Draw(Items);
            SynergyHud.Draw(CurrentSynergies(), EquipName);
            PlayerStats stats = Effects.CurrentStats;
            string shield = ShieldText.Length > 0 ? $"  {ShieldText}" : string.Empty;
            string text = $"{WeaponCatalog.DescriptionOf(Weapon.Current)}{EvolutionText(Weapon.Current)}\n\n"
                + $"체력 {PlayerHealth.Current}/{PlayerHealth.Max}{shield}\n"
                + $"공격력 {StagedDamage(Weapon.Current) + stats.AttackPower}  이속 {stats.MoveSpeed:0.00}x  공속 {stats.AttackSpeed:0.00}x"
                + GrowthText(Weapon.Current);
            EquipSlotHud.Draw(
                Weapon.IsArmed ? WeaponVisualCatalog.IconOf(Weapon.Current, _sprites.Branch) : null,
                Weapon.DurabilityFraction,
                StageTitle(Weapon.Current),
                text);
            HudTooltip.DrawPending();
        }

        // 진화·각성하면 이름이 바뀐다. 바뀐 공격은 아직 구현 전이라 배율만 오른다.
        private string StageTitle(Weapon weapon)
        {
            // 손에 든 무기는 CurrentStage 로 확인해 처음 진화·각성한 순간 알림을 띄운다.
            WeaponStage stage = weapon == Weapon.Current ? CurrentStage() : WeaponEvolution.StageOf(weapon.Id, Items, Progress.Of(weapon.Id));
            // 숙련 단계는 이름 앞 접두어로 보인다(PRD 2026-12-14). 진화하면 첫 단계부터 다시 시작한다.
            string name = WeaponMastery.PrefixedName(StageName(weapon, stage), Mastery.LevelOf(weapon.Id, stage));
            return stage switch
            {
                WeaponStage.Evolved => $"{name} (진화)",
                WeaponStage.Awakened => $"{name} (각성)",
                _ => name,
            };
        }

        private string EvolutionText(Weapon weapon)
        {
            IReadOnlyList<string> keys = WeaponEvolution.KeysOf(weapon.Id);
            if (keys.Count == 0)
            {
                return string.Empty;
            }

            WeaponProgress progress = Progress.Of(weapon.Id);
            WeaponStage stage = WeaponEvolution.StageOf(weapon.Id, Items, progress);
            int stars = WeaponAwakening.StarsOf(weapon.Id);
            int family = WeaponEvolution.FamilyItemCount(weapon.Id, Items);
            string evolveKey = $"{ThreeBiomeCatalogData.NameOf(keys[0])}{(Items.Contains(keys[0]) ? "(보유)" : string.Empty)}";
            string evolution = stage == WeaponStage.Base
                ? $"\n  열쇠 {evolveKey} · {FamilyName(weapon.Family)} 아이템 {Mathf.Min(family, WeaponEvolution.FamilyItemsNeeded)}/{WeaponEvolution.FamilyItemsNeeded}"
                : " (달성)";
            string awakening = stage == WeaponStage.Awakened ? " (달성)" : RecipeText(weapon.Id, progress, stage);
            string price = stage == WeaponStage.Evolved && WeaponAwakening.HasPrice(weapon.Id)
                ? (WeaponAwakening.CanAwaken(weapon.Id, Items, progress, PlayerHealth.Max) ? "\n  [G] 대가를 치르고 각성" : "\n  대가는 G 키로 치른다")
                : string.Empty;
            return $"\n\n진화 ×{WeaponAwakening.PowerMultiplier(WeaponStage.Evolved, stars):0.##} · {WeaponEvolution.EvolvedNameOf(weapon.Id)}: {WeaponEvolution.TextAt(weapon.Id, WeaponStage.Evolved)}{evolution}"
                + $"\n각성 {new string('★', stars)} ×{WeaponAwakening.PowerMultiplier(WeaponStage.Awakened, stars):0.##} · {WeaponEvolution.AwakenedNameOf(weapon.Id)}: {WeaponEvolution.TextAt(weapon.Id, WeaponStage.Awakened)}{awakening}{price}";
        }

        // 각성 재료 한 줄씩. 진화 전에는 행동이 세어지지 않는다는 것을 같이 적는다.
        private string RecipeText(string weaponId, WeaponProgress progress, WeaponStage stage)
        {
            var lines = new System.Text.StringBuilder();
            foreach (AwakeningRequirement requirement in WeaponAwakening.RecipeOf(weaponId))
            {
                lines.Append("\n  · ").Append(RequirementText(weaponId, requirement, progress));
            }

            if (stage == WeaponStage.Base)
            {
                lines.Append("\n  (진화한 뒤부터 센다)");
            }

            return lines.ToString();
        }

        private string RequirementText(string weaponId, AwakeningRequirement requirement, WeaponProgress progress)
        {
            switch (requirement.Kind)
            {
                case AwakeningRequirementKind.Key:
                    return $"{ThreeBiomeCatalogData.NameOf(requirement.ItemId)}{(Items.Contains(requirement.ItemId) ? " (보유)" : string.Empty)}";
                case AwakeningRequirementKind.Family:
                    int family = WeaponEvolution.FamilyItemCount(weaponId, Items);
                    return $"{FamilyName(WeaponEvolution.FamilyOf(weaponId))} 아이템 {Mathf.Min(family, requirement.Count)}/{requirement.Count}";
                case AwakeningRequirementKind.Deed:
                    return $"{DeedName(requirement.Deed)} {Mathf.Min(progress.CountOf(requirement.Deed), requirement.Count)}/{requirement.Count}";
                case AwakeningRequirementKind.Luck:
                    string streak = requirement.Consecutive ? " 연속" : string.Empty;
                    return $"{DeedName(requirement.Deed)} 때 {requirement.Chance * 100f:0}% 확률{streak} 성공 {Mathf.Min(progress.LuckSuccesses, requirement.Count)}/{requirement.Count}";
                case AwakeningRequirementKind.PriceHealth:
                    return $"대가: 최대 체력 -{requirement.Count}";
                case AwakeningRequirementKind.PriceItem:
                    return $"대가: {GradeName(requirement.Grade)} 이상 아이템 1개";
                default:
                    return string.Empty;
            }
        }

        private static string DeedName(WeaponDeed deed)
        {
            return deed switch
            {
                WeaponDeed.Kill => "처치",
                WeaponDeed.Hit => "적중",
                WeaponDeed.ReturnHit => "회수 적중",
                WeaponDeed.Block => "막기",
                WeaponDeed.Pull => "끌기",
                WeaponDeed.MultiHit => "한 번에 3마리 적중",
                WeaponDeed.WallKill => "벽 처치",
                WeaponDeed.Rampage => "연속 처치(3초 5마리)",
                WeaponDeed.WetKill => "젖은 적 처치",
                WeaponDeed.BurnKill => "불붙은 적 처치",
                WeaponDeed.FrozenKill => "얼어붙은 적 처치",
                WeaponDeed.PoisonKill => "중독된 적 처치",
                WeaponDeed.WeatherKill => "비 오는 중 처치",
                WeaponDeed.BossKill => "보스 처치",
                WeaponDeed.ChestOpen => "상자 열기",
                WeaponDeed.Sacrifice => "같은 무기 합치기",
                _ => deed.ToString(),
            };
        }

        private static string GradeName(ItemGrade grade)
        {
            return grade switch
            {
                ItemGrade.Common => "일반",
                ItemGrade.Rare => "고급",
                ItemGrade.Epic => "영웅",
                ItemGrade.Legendary => "전설",
                _ => "신화",
            };
        }

        private static string FamilyName(ItemFamily family)
        {
            return family switch
            {
                ItemFamily.Ballistic => "탄도",
                ItemFamily.Strike => "타격",
                ItemFamily.Impact => "충격",
                ItemFamily.Bind => "포박",
                ItemFamily.Storm => "뇌우",
                ItemFamily.Lantern => "등불",
                ItemFamily.Hunt => "사냥",
                ItemFamily.Guard => "수호",
                ItemFamily.Glide => "활강",
                _ => "순례",
            };
        }

        /// <summary>손이 닿는 바닥 무기나 상자의 안내.</summary>
        public void DrawInteractPrompt(Camera camera)
        {
            if (Pickups.Reachable != null)
            {
                Weapon weapon = Pickups.Reachable.Weapon;
                string grade = ItemGradeCatalog.TryGetWeaponGrade(weapon.Id, out ItemGrade value) ? $"[{ItemGradeCatalog.DisplayName(value)}] " : string.Empty;
                InteractPrompt.Draw(camera, Pickups.Reachable.Ground, $"F - {grade}{weapon.DisplayName} 장착\n{WeaponCatalog.DescriptionOf(weapon)}");
            }
            else if (Chests.Reachable != null)
            {
                string biomeName = BiomeDisplayName(Chests.Reachable.Spot.BiomeId);
                InteractPrompt.Draw(
                    camera,
                    Chests.Reachable.Actor.GroundPosition + (Vector3.up * 0.4f),
                    $"F - 보물상자 열기\n[{biomeName} 전용 · 공용 누적 아이템 1종 획득]");
            }
        }

        /// <summary>방금 연 상자에서 나온 아이템 이름.</summary>
        public void DrawReveal(Camera camera)
        {
            if (_revealChest != null && _revealChest.RevealRemaining > 0f && _revealName.Length > 0)
            {
                InteractPrompt.Draw(camera, _revealChest.IconWorldPosition, _revealName);
            }
        }

        /// <summary>머리 위 안내 문구와 무기 파손 문구.</summary>
        public void DrawMessages(Camera camera)
        {
            if (_bannerTimer > 0f && Player != null && !string.IsNullOrEmpty(_bannerText))
            {
                InteractPrompt.Draw(camera, Player.Position + (Vector3.up * 2.0f), _bannerText);
            }

            if (_breakMessage > 0f)
            {
                GUI.Label(new Rect((Screen.width * 0.5f) - 70f, Screen.height * 0.68f, 220f, 30f), "무기가 부러졌습니다!");
            }
        }

        /// <summary>군계 식별자의 한글 이름.</summary>
        public static string BiomeDisplayName(string biomeId)
        {
            for (int i = 0; i < BiomeMap.BiomeCount; i++)
            {
                var kind = (BiomeKind)i;
                if (BiomeMap.IdOf(kind) == biomeId)
                {
                    return BiomeMap.DisplayName(kind);
                }
            }

            return biomeId;
        }

        private void Reveal(ChestActor chest, ItemDefinition item)
        {
            _revealChest = chest;
            if (item == null)
            {
                _revealName = string.Empty;
                chest.BeginOpen(null, null);
                return;
            }

            _revealName = $"{ThreeBiomeCatalogData.NameOf(item.Id)} 획득!\n{ThreeBiomeCatalogData.DescriptionOf(item.Id)}";
            ItemGrade? grade = ItemGradeCatalog.TryGetItemGrade(item.Id, out ItemGrade value) ? value : null;
            chest.BeginOpen(Resources.Load<Texture2D>($"Items/{item.Id}"), grade);
        }

        private void ShowBroken()
        {
            _breakMessage = BreakMessageSeconds;
        }

        private void TickMessages(float deltaTime)
        {
            _bannerTimer = Mathf.Max(0f, _bannerTimer - deltaTime);
            _breakMessage = Mathf.Max(0f, _breakMessage - deltaTime);
        }

        private void ResetMessages()
        {
            _bannerTimer = 0f;
            _breakMessage = 0f;
            _revealChest = null;
        }
    }
}
