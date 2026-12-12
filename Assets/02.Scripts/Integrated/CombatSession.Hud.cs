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
            PlayerStats stats = Effects.CurrentStats;
            string shield = ShieldText.Length > 0 ? $"  {ShieldText}" : string.Empty;
            string text = $"{WeaponCatalog.DescriptionOf(Weapon.Current)}\n\n"
                + $"체력 {PlayerHealth.Current}/{PlayerHealth.Max}{shield}\n"
                + $"공격력 {Weapon.Current.Damage + stats.AttackPower}  이속 {stats.MoveSpeed:0.00}x  공속 {stats.AttackSpeed:0.00}x";
            EquipSlotHud.Draw(
                Weapon.IsArmed ? WeaponVisualCatalog.IconOf(Weapon.Current, _sprites.Branch) : null,
                Weapon.DurabilityFraction,
                Weapon.Current.DisplayName,
                text);
            HudTooltip.DrawPending();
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
