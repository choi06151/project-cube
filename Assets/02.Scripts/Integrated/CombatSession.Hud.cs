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
        private const float BannerSeconds = 2.4f;

        private readonly List<PlayerStatusEntry> _statusEntries = new();
        private ChestActor _revealChest;
        private string _revealName = string.Empty;
        private string _bannerText = string.Empty;
        private float _bannerTimer;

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
            PlayerStatusHud.Draw(CollectPlayerStatuses());
            BiomeSynergyHud.Draw(Items); // 군계 시너지 열(디렉터 결정 2026-12-16, 발동 아이템 열을 대신한다)
            // 여행자의 직검을 든 동안에는 손에 보이는 것이 검이므로 주무기 칸도 검을 보여 준다(디렉터 요청 2026-12-21).
            if (_holdsTravelerSword || _heldTestKey != null)
            {
                DrawMotionWeaponSlot();
            }
            else
            {
                DrawWeaponSlot();
            }

            DrawCorePanel();
            if (RelicPanelOpen)
            {
                RelicTestHud.Draw(Items);
            }

            HudTooltip.DrawPending();
        }

        // 오른쪽 아래 삼면 코어 패널(디렉터 요청 2026-12-21): 세 면의 파츠와 스킬 대기.
        private readonly List<PlayerStatHud.CoreHudFace> _coreFaces = new(3);

        private void DrawCorePanel()
        {
            _coreFaces.Clear();
            AddCoreFace(TriCoreFace.Mobility, "윗면");
            AddCoreFace(TriCoreFace.Skill, "왼면");
            AddCoreFace(TriCoreFace.Fate, "오른면");
            PlayerStatHud.Draw(
                _coreFaces, CUBE.Resonance.ResonanceCatalog.NameOf(Resonance), CUBE.Resonance.ResonanceCatalog.EffectOf(Resonance), CoreSkillName, _skillCooldown.Remaining, SkillCooldownSeconds);
        }

        private void AddCoreFace(TriCoreFace face, string faceName)
        {
            if (Core[face] is not { } biome)
            {
                _coreFaces.Add(new PlayerStatHud.CoreHudFace(faceName, "비어 있음", CoreRamp.Empty, false, "파츠를 끼우지 않았다."));
                return;
            }

            string name = CorePartCatalog.NameOf(biome, face);
            _coreFaces.Add(new PlayerStatHud.CoreHudFace(faceName, name, (CoreRamp)(int)biome, true, CorePartEffect(biome, face)));
        }

        private void DrawWeaponSlot()
        {
            // 무기 그림 호버: 다음 단계에 필요한 조건을 자세히 보여 준다(디렉터 요청 2026-12-16).
            RefreshConditions(Weapon.Current, StageOfWeapon(Weapon.Current));
            // 주무기 그림은 등급선을 입혀 그린다(등급이 없는 무기는 원본 그대로).
            EquipSlotHud.Draw(
                Weapon.IsArmed ? GradeOutlineSprites.ForWeapon(WeaponVisualCatalog.IconOf(Weapon.Current, _sprites.Branch), Weapon.Current.Id) : WeaponVisualCatalog.BareHandsIcon(),
                StageTitle(Weapon.Current),
                ConditionTooltip());
            DrawWeaponInfo();
        }

        // 동작 무기는 아직 무기 카탈로그에 없어 숙련·진화 조건이 없다. 이름 색(일반 등급)과 설명은 PROVISIONAL(확정 아님).
        private void DrawMotionWeaponSlot()
        {
            EquipSlotHud.Draw(_motion.Icon);
            WeaponInfoHud.Draw(_motion.DisplayName, null, 0, null, 0f, GradePalette.ColorOf(ItemGrade.Common), _motion.Summary);
        }

        // 하트 아래 상태 줄(디렉터 요청 2026-12-16): 지금 플레이어에게 실제로 걸린 효과만 모은다(노면 효과·보호막).
        private IReadOnlyList<PlayerStatusEntry> CollectPlayerStatuses()
        {
            _statusEntries.Clear();
            if (PlayerHealth.IsDead)
            {
                return _statusEntries;
            }

            GroundEffect ground = Player.GroundEffect;
            int shield = Effects.ShieldLayers;
            if (shield > 0)
            {
                _statusEntries.Add(new PlayerStatusEntry("보호막", PlayerStatusKind.Buff, "다음 피해를 한 번 막아 준다.", shield));
            }

            if (_reactions.HasBackShield)
            {
                _statusEntries.Add(new PlayerStatusEntry("보호막", PlayerStatusKind.Buff, "등 뒤에서 오는 피해를 한 번 막아 준다."));
            }

            if (ground.BurnPerSecond > 0f)
            {
                _statusEntries.Add(new PlayerStatusEntry("화상", PlayerStatusKind.Debuff, "달아오른 바닥 때문에 서 있는 동안 계속 다친다."));
            }

            if (_isWet || ground.Wet)
            {
                _statusEntries.Add(new PlayerStatusEntry("젖음", PlayerStatusKind.Debuff, "물에 젖었다. 마르면 풀린다."));
            }

            if (ground.SpeedMultiplier < 0.999f)
            {
                _statusEntries.Add(new PlayerStatusEntry("둔화", PlayerStatusKind.Debuff, $"발밑 때문에 이동 속도가 {ground.SpeedMultiplier:0.00}배로 느려진다."));
            }

            if (ground.Slippery)
            {
                _statusEntries.Add(new PlayerStatusEntry("미끄러짐", PlayerStatusKind.Debuff, "빙판 위라 멈추거나 방향을 바꾸기 어렵다."));
            }

            return _statusEntries;
        }

        // 주무기 칸 위의 정보 패널(디렉터 요청 2026-12-15): 무기 이름·숙련. 레벨·스탯은 오른쪽 아래 PlayerStatHud.
        private void DrawWeaponInfo()
        {
            Weapon weapon = Weapon.Current;
            // 맨손도 숙련이 쌓인다(디렉터 요청 2026-12-16): 처치 보상이 W000 에도 이미 쌓이고 있어 숙련 줄만 보이게 했다.
            WeaponStage stage = StageOfWeapon(weapon);
            float points = Mastery.PointsOf(weapon.Id, stage);
            int mastery = WeaponMastery.LevelFor(points);
            bool top = mastery + 1 >= WeaponMastery.LevelCount;
            float percent = WeaponMastery.ProgressPercent(points);
            float progress = percent / 100f;
            string text = top ? "최고" : $"{Mathf.FloorToInt(percent)}%";
            ItemGrade grade = ItemGradeCatalog.TryGetWeaponGrade(weapon.Id, out ItemGrade found) ? found : ItemGrade.Common;
            // 진화·각성하면 이름 자체가 바뀌므로 "(진화)" 꼬리표는 붙이지 않고, 이름 옆 단계 표시(마름모 두 칸)로 알린다.
            WeaponInfoHud.Draw(StageName(weapon, stage), WeaponMastery.Prefix(mastery), mastery, text, progress, GradePalette.ColorOf(grade), EffectText(weapon, stage), _conditionDots, (int)stage);
        }

        // 주무기 조건(디렉터 요청 2026-12-16): 바로 다음 단계(진화 또는 각성)에 필요한 조건만 모은다. 강화는 시설에서 하는 별도 갈래라 넣지 않는다.
        // 화면에는 무기 그림 오른쪽 아래 동그라미(조건 하나당 하나, 갖추면 초록)로 보이고, 자세한 글은 무기 그림에 마우스를 올리면 뜬다.
        private readonly List<ConditionEntry> _conditions = new(5);
        private readonly List<bool> _conditionDots = new(5);

        private readonly struct ConditionEntry
        {
            public ConditionEntry(string text, bool met, bool dot)
            {
                Text = text;
                Met = met;
                Dot = dot;
            }

            public string Text { get; }

            public bool Met { get; }

            /// <summary>동그라미로 세는 조건인가(대가 줄·안내 줄은 글에만 나온다).</summary>
            public bool Dot { get; }
        }

        private void RefreshConditions(Weapon weapon, WeaponStage stage)
        {
            _conditions.Clear();
            _conditionDots.Clear();
            if (!Weapon.IsArmed)
            {
                return;
            }

            if (stage == WeaponStage.Base)
            {
                IReadOnlyList<string> keys = WeaponEvolution.KeysOf(weapon.Id);
                if (keys.Count > 0)
                {
                    bool hasKey = Items.Contains(keys[0]);
                    _conditions.Add(new ConditionEntry($"진화 · 열쇠 {ThreeBiomeCatalogData.NameOf(keys[0])}", hasKey, true));
                    _conditions.Add(new ConditionEntry(FamilyLine("진화", weapon.Id, WeaponEvolution.FamilyItemsNeeded), WeaponEvolution.FamilyItemCount(weapon.Id, Items) >= WeaponEvolution.FamilyItemsNeeded, true));
                }
            }
            else if (stage == WeaponStage.Evolved)
            {
                WeaponProgress progress = Progress.Of(weapon.Id);
                foreach (AwakeningRequirement requirement in WeaponAwakening.RecipeOf(weapon.Id))
                {
                    bool price = requirement.Kind == AwakeningRequirementKind.PriceHealth || requirement.Kind == AwakeningRequirementKind.PriceItem;
                    string text = requirement.Kind == AwakeningRequirementKind.Family
                        ? FamilyLine("각성", weapon.Id, requirement.Count)
                        : $"각성 · {RequirementText(weapon.Id, requirement, progress)}";
                    _conditions.Add(new ConditionEntry(text, !price && WeaponAwakening.IsRequirementMet(weapon.Id, requirement, Items, progress), !price));
                }

                if (WeaponAwakening.CanAwaken(weapon.Id, Items, progress, PlayerHealth.Max))
                {
                    _conditions.Add(new ConditionEntry("각성 가능 · G 키", true, false));
                }
            }
            else
            {
                _conditions.Add(new ConditionEntry("각성 달성", true, false));
            }

            foreach (ConditionEntry entry in _conditions)
            {
                if (entry.Dot)
                {
                    _conditionDots.Add(entry.Met);
                }
            }
        }

        // 마우스를 올렸을 때 보이는 조건 글. 툴팁은 색을 못 쓰므로 갖춘 줄 끝에 (달성)을 붙인다.
        private string ConditionTooltip()
        {
            var text = new System.Text.StringBuilder();
            foreach (ConditionEntry entry in _conditions)
            {
                if (text.Length > 0)
                {
                    text.Append('\n');
                }

                text.Append(entry.Text);
                if (entry.Met && entry.Dot)
                {
                    text.Append(" (달성)");
                }
            }

            return text.ToString();
        }

        // "진화 · 탄도 아이템 2/3 (조약돌 주머니, 바람개비)": 세어진 아이템 이름을 필요한 수까지 나열한다.
        private string FamilyLine(string label, string weaponId, int needed)
        {
            int have = WeaponEvolution.FamilyItemCount(weaponId, Items);
            IReadOnlyList<string> ids = WeaponEvolution.FamilyItemIds(weaponId, Items);
            var names = new List<string>(ids.Count);
            for (int i = 0; i < ids.Count && i < needed; i++)
            {
                names.Add(ThreeBiomeCatalogData.NameOf(ids[i]));
            }

            string list = names.Count > 0 ? $" ({string.Join(", ", names)}{(ids.Count > needed ? " 외" : string.Empty)})" : string.Empty;
            return $"{label} · {FamilyName(WeaponEvolution.FamilyOf(weaponId))} 아이템 {Mathf.Min(have, needed)}/{needed}{list}";
        }


        // 주무기 그림 오른쪽 효과 글: 기본 단계는 [유형] 설명, 진화·각성하면 그 단계의 설명으로 바뀐다.
        private static string EffectText(Weapon weapon, WeaponStage stage)
        {
            if (stage == WeaponStage.Base)
            {
                return WeaponCatalog.DescriptionOf(weapon);
            }

            string text = WeaponEvolution.TextAt(weapon.Id, stage);
            return string.IsNullOrEmpty(text) ? WeaponCatalog.DescriptionOf(weapon) : text;
        }

        // 진화·각성하면 이름이 바뀐다. 바뀐 공격은 아직 구현 전이라 배율만 오른다.
        private string StageTitle(Weapon weapon)
        {
            // 손에 든 무기는 CurrentStage 로 확인해 처음 진화·각성한 순간 알림을 띄운다.
            WeaponStage stage = weapon == Weapon.Current ? CurrentStage() : WeaponEvolution.StageOf(weapon.Id, Items, Progress.Of(weapon.Id));
            // 숙련 단계는 이름 앞 접두어로 보인다(PRD 2026-12-14). 진화하면 첫 단계부터 다시 시작한다.
            return WeaponMastery.PrefixedName(StageName(weapon, stage), Mastery.LevelOf(weapon.Id, stage));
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
            if (Pickups.Reachable != null && Pickups.Reachable.CorePart is { } part)
            {
                InteractPrompt.Draw(camera, Pickups.Reachable.Ground, $"F - {CorePartLabel(part, Pickups.Reachable.CoreFace)} 장착\n{CorePartEffect(part, Pickups.Reachable.CoreFace)}");
            }
            else if (Pickups.Reachable != null && Pickups.Reachable.IsSword)
            {
                InteractPrompt.Draw(camera, Pickups.Reachable.Ground, "F - [일반] 여행자의 직검 장착\n3연속 베기 · 길게 눌러 돌진");
            }
            else if (Pickups.Reachable != null)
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

        private void TickMessages(float deltaTime)
        {
            _bannerTimer = Mathf.Max(0f, _bannerTimer - deltaTime);
        }

        private void ResetMessages()
        {
            _bannerTimer = 0f;
            _revealChest = null;
        }
    }
}
