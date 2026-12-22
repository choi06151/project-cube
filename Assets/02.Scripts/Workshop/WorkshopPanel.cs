using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Integrated;
using CUBE.Loot;
using CUBE.Resonance;
using CUBE.World;
using UnityEngine;

namespace CUBE.Workshop
{
    /// <summary>
    /// 화면 오른쪽의 접이식 작업장 패널(IMGUI, 기존 전투 HUD 와 같은 방식). 상태·카탈로그·최근 이벤트를 보여 주고 조작은 <see cref="CombatWorkshop"/> 에 넘긴다.
    /// 목록은 실제 카탈로그를 그대로 읽는다.
    /// </summary>
    internal sealed class WorkshopPanel
    {
        private const float ReferenceHeight = 1080f;
        private const float MinScale = 0.72f;
        private const float Width = 560f;
        private const float Margin = 10f;
        private const float RowHeight = 62f;
        private const float EventsHeight = 250f;
        private const string SearchName = "WorkshopSearch";

        private static readonly string[] TabNames = { "코어 파츠", "무기", "적", "환경·상태", "옛 기획" };
        private static readonly string[] LegacyNames = { "누적 아이템", "진화·시너지" };
        private static readonly Color HitColor = new(1f, 0.86f, 0.55f);
        private static readonly Color ItemColor = new(0.55f, 0.95f, 0.72f);
        private static readonly Color PlayerColor = new(1f, 0.58f, 0.55f);
        private static readonly Color GearColor = new(0.72f, 0.84f, 1f);
        private static readonly Color WorkshopColor = new(0.72f, 0.74f, 0.8f);

        private readonly CombatWorkshop _workshop;
        private readonly List<Weapon> _weapons = new();
        private readonly List<ItemDefinition> _items = new();
        private readonly List<EnemyKind> _enemies = new();
        private readonly string[] _queries = { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty };
        private readonly Vector2[] _scrolls = new Vector2[5];

        private GUIStyle _box;
        private GUIStyle _title;
        private GUIStyle _label;
        private GUIStyle _small;
        private GUIStyle _detail;
        private GUIStyle _button;
        private GUIStyle _field;
        private Texture2D _background;
        private bool _open = true;
        private bool _typing;
        private bool _releaseFocus;
        private Rect _searchRect;
        private int _tab;
        private bool _onlyWorking;
        private int _chestBiome;
        // 탐험 위에서는 오른쪽 위 미니맵·날씨 표시 아래에 접은 버튼을 둔다.
        private const float CollapsedTopAttached = 250f;

        private int _enemyCount = 1;
        private int _mutationIndex;
        private int _spawnPoint;
        private int _synergyBiome;
        private int _coreBiome;
        private int _coreFace;
        private int _legacyTab;

        public WorkshopPanel(CombatWorkshop workshop)
        {
            _workshop = workshop;
            Filter();
        }

        /// <summary>펼쳐져 있는가. 접으면 검색 입력도 놓아 이동 키가 바로 돌아온다.</summary>
        public bool Open
        {
            get => _open;
            set
            {
                _open = value;
                _typing = false;
                _releaseFocus = true;
            }
        }

        /// <summary>검색칸에 글자를 넣는 중인가. 이동·상호작용 키를 막을 때 쓴다.</summary>
        public bool IsTyping => _open && _typing;

        private static float Scale => Mathf.Max(MinScale, Screen.height / ReferenceHeight);

        /// <summary>입력 시스템 좌표(왼쪽 아래 원점)가 패널 위인가.</summary>
        public bool Contains(Vector2 pointer)
        {
            return PanelRect().Contains(new Vector2(pointer.x, Screen.height - pointer.y) / Scale);
        }

        public void Draw()
        {
            EnsureStyles();
            Matrix4x4 saved = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1f));
            Rect rect = PanelRect();
            ReleaseFocusOutsideSearch();
            GUI.Box(rect, GUIContent.none, _box);
            if (_open)
            {
                DrawOpen(rect);
            }
            else if (GUI.Button(rect, $"작업장 펼치기 ({_workshop.ToggleKeyName})", _button))
            {
                Open = true;
            }

            if (Event.current.type == EventType.Repaint)
            {
                _typing = GUI.GetNameOfFocusedControl() == SearchName;
            }

            GUI.matrix = saved;
        }

        private Rect PanelRect()
        {
            float screenWidth = Screen.width / Scale;
            float screenHeight = Screen.height / Scale;
            return _open
                ? new Rect(screenWidth - Width - Margin, Margin, Width, screenHeight - (Margin * 2f))
                : new Rect(screenWidth - 190f - Margin, _workshop.Attached ? CollapsedTopAttached : Margin, 190f, 34f);
        }

        // 검색칸 밖(패널 버튼 포함)을 누르거나 Enter·Esc 를 치면 글자 입력을 끝내 이동 키를 돌려준다.
        private void ReleaseFocusOutsideSearch()
        {
            Event current = Event.current;
            bool clickedAway = current.type == EventType.MouseDown && !_searchRect.Contains(current.mousePosition);
            bool finished = current.type == EventType.KeyDown
                && (current.keyCode == KeyCode.Return || current.keyCode == KeyCode.Escape);
            if (_releaseFocus || clickedAway || finished)
            {
                _releaseFocus = false;
                GUI.FocusControl(null);
                GUIUtility.keyboardControl = 0;
            }
        }

        private void DrawOpen(Rect rect)
        {
            float x = rect.x + 12f;
            float width = rect.width - 24f;
            float y = rect.y + 8f;
            GUI.Label(new Rect(x, y, width, 28f), "전투 작업장", _title);
            if (GUI.Button(new Rect(rect.xMax - 112f, y, 100f, 26f), $"접기 ({_workshop.ToggleKeyName})", _button))
            {
                Open = false;
            }

            y = DrawState(x, y + 34f, width);
            y = DrawActions(x, y, width);
            int tab = GUI.Toolbar(new Rect(x, y, width, 30f), _tab, TabNames, _button);
            if (tab != _tab)
            {
                _tab = tab;
                _releaseFocus = true;
            }

            y += 36f;
            float eventsTop = rect.yMax - EventsHeight;
            var content = new Rect(x, y, width, eventsTop - y - 8f);
            switch (_tab)
            {
                case 0:
                    DrawCore(content);
                    break;
                case 1:
                    DrawWeapons(content);
                    break;
                case 2:
                    DrawEnemies(content);
                    break;
                case 3:
                    DrawConditions(content);
                    break;
                default:
                    DrawLegacy(content);
                    break;
            }

            DrawEvents(new Rect(x, eventsTop, width, EventsHeight - 8f));
        }

        private float DrawState(float x, float y, float width)
        {
            CombatSession session = _workshop.Session;
            Weapon weapon = session.Weapon.Current;
            PlayerStats stats = session.Effects.CurrentStats;
            string shield = session.ShieldText.Length > 0 ? $" · {session.ShieldText}" : string.Empty;
            string text = $"<b>무기</b>  {weapon.Id} {weapon.DisplayName}\n"
                + $"<b>스탯</b>  체력 {session.PlayerHealth.Current}/{session.PlayerHealth.Max}{shield} · 공격력 {weapon.Damage + stats.AttackPower}"
                + $" · 이동 {stats.MoveSpeed:0.00}배 · 공속 {stats.AttackSpeed:0.00}배\n"
                + $"<b>코어</b>  {CoreText(session)}\n"
                + $"<b>누적 {session.Items.Count}종</b>  {ItemNames(session)}\n"
                + $"<b>적</b>  {EnemyStates(session)}";
            float height = _small.CalcHeight(new GUIContent(text), width);
            GUI.Label(new Rect(x, y, width, height), text, _small);
            return y + height + 8f;
        }

        private float DrawActions(float x, float y, float width)
        {
            float cell = (width - 12f) / 4f;
            if (GUI.Button(new Rect(x, y, cell, 32f), _workshop.Attached ? "체력 회복" : "체력 회복 F2", _button))
            {
                _workshop.Heal();
            }

            if (GUI.Button(new Rect(x + cell + 4f, y, cell, 32f), _workshop.Attached ? "적만 재소환" : "적만 재소환 F3", _button))
            {
                _workshop.RespawnEnemies();
            }

            if (GUI.Button(new Rect(x + ((cell + 4f) * 2f), y, cell, 32f), _workshop.Attached ? "적 정리" : "적 정리 F4", _button))
            {
                _workshop.ClearEnemies();
            }

            if (GUI.Button(new Rect(x + ((cell + 4f) * 3f), y, cell, 32f), _workshop.Attached ? "회복·재소환" : "전투 재시작 F5", _button))
            {
                _workshop.RestartBattle();
            }

            return y + 40f;
        }

        // 삼면 코어 파츠 27종: 군계 한 줄에 윗면·왼면·오른면. 칸을 누르면 고르고, 아래 버튼으로 장착·드롭한다.
        private void DrawCore(Rect outer)
        {
            _scrolls[0] = GUI.BeginScrollView(outer, _scrolls[0], new Rect(0f, 0f, outer.width - 18f, 640f));
            DrawCoreBody(new Rect(0f, 0f, outer.width - 18f, 640f));
            GUI.EndScrollView();
        }

        private void DrawCoreBody(Rect rect)
        {
            CombatSession session = _workshop.Session;
            float half = (rect.width - 4f) / 2f;
            if (GUI.Button(new Rect(rect.x, rect.y, half, 30f), "코어 비우기", _button))
            {
                _workshop.ClearCore();
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, rect.y, half, 30f), "R 스킬 대기 없애기", _button))
            {
                _workshop.ResetSkillCooldown();
            }

            float y = rect.y + 36f;
            float nameWidth = 64f;
            float cell = (rect.width - nameWidth - 8f) / 3f;
            GUI.Label(new Rect(rect.x, y, nameWidth, 22f), "군계", _small);
            string[] faces = { "윗면·기동", "왼면·스킬(R)", "오른면·운명" };
            for (int f = 0; f < 3; f++)
            {
                GUI.Label(new Rect(rect.x + nameWidth + (f * (cell + 4f)), y, cell, 22f), faces[f], _small);
            }

            y += 24f;
            const float rowHeight = 34f;
            for (int b = 0; b < BiomeMap.BiomeCount; b++)
            {
                var biome = (BiomeKind)b;
                GUI.Label(new Rect(rect.x, y, nameWidth, rowHeight - 2f), BiomeMap.DisplayName(biome), _label);
                for (int f = 0; f < 3; f++)
                {
                    var face = (TriCoreFace)f;
                    bool equipped = session.Core[face] == biome;
                    bool selected = _coreBiome == b && _coreFace == f;
                    string mark = equipped ? "● " : selected ? "▶ " : string.Empty;
                    if (GUI.Button(new Rect(rect.x + nameWidth + (f * (cell + 4f)), y, cell, rowHeight - 2f), mark + CorePartCatalog.NameOf(biome, face), _button))
                    {
                        _coreBiome = b;
                        _coreFace = f;
                    }
                }

                y += rowHeight;
            }

            var picked = (BiomeKind)_coreBiome;
            var pickedFace = (TriCoreFace)_coreFace;
            string detail = $"<b>{CorePartCatalog.NameOf(picked, pickedFace)}</b>  ({BiomeMap.DisplayName(picked)} · {faces[_coreFace]})\n{CorePartCatalog.EffectOf(picked, pickedFace)}";
            float detailHeight = Mathf.Max(48f, _small.CalcHeight(new GUIContent(detail), rect.width));
            GUI.Label(new Rect(rect.x, y + 2f, rect.width, detailHeight), detail, _small);
            y += detailHeight + 6f;
            float third = (rect.width - 8f) / 3f;
            if (GUI.Button(new Rect(rect.x, y, third, 32f), "이 파츠 장착", _button))
            {
                _workshop.EquipCorePart(picked, pickedFace);
            }

            if (GUI.Button(new Rect(rect.x + third + 4f, y, third, 32f), "발밑 드롭", _button))
            {
                _workshop.DropCorePartAtFeet(picked, pickedFace);
            }

            if (GUI.Button(new Rect(rect.x + ((third + 4f) * 2f), y, third, 32f), "세 면 모두 이 군계", _button))
            {
                _workshop.EquipCoreBiome(picked);
            }

            y += 38f;
            if (y < rect.yMax)
            {
                GUI.Label(
                    new Rect(rect.x, y, rect.width, rect.yMax - y),
                    $"<b>공명: {ResonanceCatalog.NameOf(session.Resonance) ?? "없음"}</b>\n{ResonanceCatalog.EffectOf(session.Resonance)}\n\n"
                    + "R 은 왼면 파츠, 우클릭 대시·점프는 윗면 파츠, 오른면 파츠는 타격·처치에 저절로 발동한다. 효과가 문구보다 줄어든 곳은 설명에 적혀 있다.",
                    _small);
            }
        }

        private static string CoreText(CombatSession session)
        {
            string Face(TriCoreFace face) => session.Core[face] is { } biome ? CorePartCatalog.NameOf(biome, face) : "비어 있음";
            string cooldown = session.SkillCooldownRemaining > 0f ? $" · R {session.SkillCooldownRemaining:0.0}초" : session.Core.SkillBiome != null ? " · R 준비" : string.Empty;
            return $"{Face(TriCoreFace.Mobility)} / {Face(TriCoreFace.Skill)} / {Face(TriCoreFace.Fate)}{cooldown}";
        }

        // 기획이 바뀌기 전의 누적 아이템·진화·시너지 시험. 새 기획으로 옮겨 가는 동안 남겨 둔다.
        private void DrawLegacy(Rect rect)
        {
            int tab = GUI.Toolbar(new Rect(rect.x, rect.y, rect.width, 28f), _legacyTab, LegacyNames, _button);
            if (tab != _legacyTab)
            {
                _legacyTab = tab;
                _releaseFocus = true;
            }

            var inner = new Rect(rect.x, rect.y + 34f, rect.width, rect.height - 34f);
            if (_legacyTab == 0)
            {
                DrawItems(inner);
            }
            else
            {
                DrawStatusTest(inner);
            }
        }

        private void DrawWeapons(Rect rect)
        {
            DrawSearch(new Rect(rect.x, rect.y, rect.width, 28f));
            DrawRows(new Rect(rect.x, rect.y + 34f, rect.width, rect.height - 34f), _weapons.Count, (row, i) =>
            {
                Weapon weapon = _weapons[i];
                DrawName(row, 226f, $"{weapon.Id} {weapon.DisplayName}  {WeaponGradeTag(weapon)}  {Tag(WeaponEffectSupport.StatusOf(weapon.EffectKind))}", WeaponCatalog.DescriptionOf(weapon));
                if (GUI.Button(new Rect(row.xMax - 220f, row.y + 6f, 72f, 32f), "즉시 장착", _button))
                {
                    _workshop.EquipNow(weapon.Id);
                }

                if (GUI.Button(new Rect(row.xMax - 146f, row.y + 6f, 72f, 32f), "발밑 드롭", _button))
                {
                    _workshop.DropWeaponAtFeet(weapon.Id);
                }

                if (GUI.Button(new Rect(row.xMax - 72f, row.y + 6f, 68f, 32f), "등급 견본", _button))
                {
                    _workshop.PlaceGradeSamples(weapon.Id);
                }
            });
        }

        private void DrawItems(Rect rect)
        {
            DrawSearch(new Rect(rect.x, rect.y, rect.width - 130f, 28f));
            bool only = GUI.Toggle(new Rect(rect.xMax - 124f, rect.y, 124f, 28f), _onlyWorking, "작동하는 것만", _button);
            if (only != _onlyWorking)
            {
                _onlyWorking = only;
                Filter();
            }

            float y = rect.y + 34f;
            string biome = BiomeMap.DisplayName((BiomeKind)_chestBiome);
            if (GUI.Button(new Rect(rect.x, y, 200f, 28f), $"군계: {biome} ▸", _button))
            {
                _chestBiome = (_chestBiome + 1) % BiomeMap.BiomeCount;
            }

            if (GUI.Button(new Rect(rect.x + 206f, y, rect.width - 206f, 28f), "이 군계의 추첨 상자를 드롭 지점에 놓기", _button))
            {
                _workshop.PlaceBiomeChest(BiomeMap.IdOf((BiomeKind)_chestBiome));
            }

            DrawRows(new Rect(rect.x, y + 34f, rect.width, rect.height - 68f), _items.Count, (row, i) =>
            {
                ItemDefinition item = _items[i];
                ItemEffectInfo info = ItemEffectCatalog.Of(item.Id);
                string owned = _workshop.Session.Items.Contains(item.Id) ? "  <color=#ffd966>보유</color>" : string.Empty;
                string detail = info.Status == ItemEffectStatus.NotImplemented
                    ? ThreeBiomeCatalogData.DescriptionOf(item.Id)
                    : info.Status == ItemEffectStatus.NotConnected ? info.Note : $"조건: {info.Condition}";
                DrawName(row, 160f, $"{item.Id} {ThreeBiomeCatalogData.NameOf(item.Id)}  {ItemGradeTag(item.Id)}  {Tag(info.Status)}{owned}", detail);
                if (GUI.Button(new Rect(row.xMax - 154f, row.y + 6f, 73f, 32f), "획득", _button))
                {
                    _workshop.AcquireItem(item.Id);
                }

                if (GUI.Button(new Rect(row.xMax - 77f, row.y + 6f, 73f, 32f), "상자로", _button))
                {
                    _workshop.PlaceItemChest(item.Id);
                }
            });
        }

        private void DrawEnemies(Rect rect)
        {
            DrawSearch(new Rect(rect.x, rect.y, rect.width, 28f));
            float y = rect.y + 34f;
            GUI.Label(new Rect(rect.x, y, 90f, 28f), $"수량 {_enemyCount}", _label);
            if (GUI.Button(new Rect(rect.x + 76f, y, 36f, 28f), "−", _button))
            {
                _enemyCount = Mathf.Max(1, _enemyCount - 1);
            }

            if (GUI.Button(new Rect(rect.x + 116f, y, 36f, 28f), "+", _button))
            {
                _enemyCount = Mathf.Min(WorkshopEnemyGroup.MaxCount, _enemyCount + 1);
            }

            if (_workshop.SpawnPointCount > 0
                && GUI.Button(new Rect(rect.x + 164f, y, rect.width - 164f, 28f), $"지점: {_workshop.SpawnPointName(_spawnPoint)} ▸", _button))
            {
                _spawnPoint = (_spawnPoint + 1) % _workshop.SpawnPointCount;
            }

            y += 32f;

            // 변이: 효과가 구현된 것만 고를 수 있다(EnemyMutationPlan.Available).
            EnemyMutation mutation = _mutationIndex == 0 ? EnemyMutation.None : EnemyMutationPlan.Available[_mutationIndex - 1];
            string mutationName = mutation == EnemyMutation.None ? "없음" : EnemyMutations.Prefix(mutation);
            if (GUI.Button(new Rect(rect.x, y, rect.width, 28f), $"변이: {mutationName} ▸", _button))
            {
                _mutationIndex = (_mutationIndex + 1) % (EnemyMutationPlan.Available.Count + 1);
            }

            y += 32f;
            const float BossHeight = 62f;
            GUI.Label(new Rect(rect.x, y, rect.width, 22f), $"구성: {_workshop.PlanSummary()}", _small);
            y += 24f;
            DrawRows(new Rect(rect.x, y, rect.width, rect.yMax - y - BossHeight), _enemies.Count, (row, i) =>
            {
                EnemyKind spec = _enemies[i];
                string attack = spec.Ranged ? "원거리(탄)" : "몸 공격";
                DrawName(row, 160f, spec.Name, $"{WorkshopCatalog.BiomeNameOf(spec)} · {WorkshopCatalog.RoleNameOf(spec)} · 체력 {spec.MaxHealth} · {attack} · {spec.Slug}");
                if (GUI.Button(new Rect(row.xMax - 154f, row.y + 6f, 73f, 32f), "추가", _button))
                {
                    _workshop.AddEnemies(spec.Slug, _enemyCount, _spawnPoint, mutation);
                }

                if (GUI.Button(new Rect(row.xMax - 77f, row.y + 6f, 73f, 32f), "교체", _button))
                {
                    _workshop.ReplaceEnemies(spec.Slug, _enemyCount, _spawnPoint, mutation);
                }
            });
            GUI.Label(
                new Rect(rect.x, rect.yMax - BossHeight + 4f, rect.width, BossHeight - 4f),
                $"보스(전용 아레나 필요 · 여기서 소환하지 않음)\n중간보스 {Enum.GetValues(typeof(MinibossKind)).Length}종은 탐험의 제단, 최종 보스 '여섯잎 심장'은 탐험의 코어 입구(F8)에서 확인",
                _small);
        }

        // 진화·발동 아이템·버프·디버프를 한 화면에서 확인한다(디렉터 요청 2026-12-16).
        private void DrawStatusTest(Rect rect)
        {
            float half = (rect.width - 4f) / 2f;
            float y = rect.y;
            GUI.Label(new Rect(rect.x, y, rect.width, 24f), "진화·각성 (조건 동그라미는 무기 그림 오른쪽 아래, 자세한 글은 무기 그림에 마우스)", _small);
            y += 26f;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), "진화 재료 모두 받기", _button))
            {
                _workshop.GiveEvolutionMaterials();
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), "각성 재료 모두 받기", _button))
            {
                _workshop.GiveAwakeningMaterials();
            }

            y += 36f;
            GUI.Label(new Rect(rect.x, y, rect.width, 40f), "각성은 재료를 갖춘 뒤 G 키. 대가 재료(체력·아이템)는 직접 정한다.", _small);
            y += 44f;

            GUI.Label(new Rect(rect.x, y, rect.width, 24f), "군계 시너지 열 (왼쪽, 하트 아래): 같은 군계 아이템 2·4·6종에서 단계", _small);
            y += 26f;
            string synergyName = BiomeMap.DisplayName((BiomeKind)_synergyBiome);
            if (GUI.Button(new Rect(rect.x, y, half, 32f), $"군계: {synergyName} ▸", _button))
            {
                _synergyBiome = (_synergyBiome + 1) % BiomeMap.BiomeCount;
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, (half - 4f) / 2f, 32f), "+1", _button))
            {
                _workshop.GiveBiomeItems(BiomeMap.IdOf((BiomeKind)_synergyBiome), 1);
            }

            if (GUI.Button(new Rect(rect.x + half + 8f + ((half - 4f) / 2f), y, (half - 4f) / 2f, 32f), "+2", _button))
            {
                _workshop.GiveBiomeItems(BiomeMap.IdOf((BiomeKind)_synergyBiome), 2);
            }

            y += 40f;
            GUI.Label(new Rect(rect.x, y, rect.width, 24f), "효과 표 아이템 (옛 발동 열 시험용, 지금 HUD 에는 안 보임)", _small);
            y += 26f;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), "효과 표 아이템 받기", _button))
            {
                _workshop.GiveActivityItems();
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), "전부 발동 표시", _button))
            {
                _workshop.FireAllActivity();
            }

            y += 36f;
            GUI.Label(new Rect(rect.x, y, rect.width, 40f), "도감 아이템은 효과 표 id 와 달라 이 열이 비므로 표의 옛 id 를 직접 준다.", _small);
            y += 44f;

            GUI.Label(new Rect(rect.x, y, rect.width, 40f), "보호막·비·바닥 시험은 환경·상태 탭으로 옮겼다.", _small);
        }

        private void DrawConditions(Rect outer)
        {
            _scrolls[3] = GUI.BeginScrollView(outer, _scrolls[3], new Rect(0f, 0f, outer.width - 18f, 960f));
            DrawConditionsBody(new Rect(0f, 0f, outer.width - 18f, 960f));
            GUI.EndScrollView();
        }

        private void DrawConditionsBody(Rect rect)
        {
            float y = rect.y;
            float half = (rect.width - 4f) / 2f;
            if (_workshop.Attached)
            {
                GUI.Label(new Rect(rect.x, y, rect.width, 40f), "실제 탐험 화면에 붙어 있다. 군계·날씨·바닥은 지금 서 있는 곳 그대로이므로 바꾸지 않는다.", _small);
                y += 44f;
                DrawStateTools(new Rect(rect.x, y, rect.width, rect.height), half);
                return;
            }

            GUI.Label(new Rect(rect.x, y, rect.width, 20f), "배경 군계 (바닥·하늘·햇빛 색)", _label);
            y += 22f;
            float third = (rect.width - 8f) / 3f;
            for (int b = 0; b < 9; b++)
            {
                var biome = (BiomeKind)b;
                string mark = _workshop.LookBiome == biome ? "● " : string.Empty;
                if (GUI.Button(new Rect(rect.x + ((b % 3) * (third + 4f)), y, third, 28f), $"{mark}{BiomeMap.DisplayName(biome)}", _button))
                {
                    _workshop.SetLookBiome(biome);
                }

                if (b % 3 == 2)
                {
                    y += 32f;
                }
            }

            y += 6f;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), _workshop.WindStorm ? "바람 폭풍: 켜짐" : "바람 폭풍: 꺼짐", _button))
            {
                _workshop.SetWindStorm(!_workshop.WindStorm);
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), _workshop.Rain ? "비: 켜짐 (플레이어 젖음)" : "비: 꺼짐", _button))
            {
                _workshop.SetRain(!_workshop.Rain);
            }

            y += 36f;
            if (GUI.Button(new Rect(rect.x, y, rect.width, 32f), _workshop.BlocksOn ? "벽·기둥·턱: 있음" : "벽·기둥·턱: 없음 (빈 평지)", _button))
            {
                _workshop.SetBlocks(!_workshop.BlocksOn);
            }

            y += 36f;
            GUI.Label(new Rect(rect.x, y, rect.width, 24f), "벽 도탄·벽 충돌·엄폐·턱에서 뛰어내리기를 시험한다.", _small);
            y += 28f;
            GUI.Label(new Rect(rect.x, y, rect.width, 40f), "바람은 020·076, 비는 034·038·067 의 발동 조건이다. 조건만 만들고 날씨 그림은 나오지 않는다.", _small);
            y += 44f;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), "적 모두 적시기 (10초)", _button))
            {
                _workshop.WetEnemies();
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), "보호막 1겹 받기", _button))
            {
                _workshop.GiveShield();
            }

            y += 36f;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), "체력 2로 (낮은 체력)", _button))
            {
                _workshop.LowerHealthTo(2);
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), "체력 1로 (빈사)", _button))
            {
                _workshop.LowerHealthTo(1);
            }

            y += 40f;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), "6칸에서 낙하 (피해 1)", _button))
            {
                _workshop.DropPlayer(6f);
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), "9칸에서 낙하 (피해 2)", _button))
            {
                _workshop.DropPlayer(9f);
            }

            y += 36f;
            GUI.Label(new Rect(rect.x, y, rect.width, 24f), "강한 착지(005·069·098·106)의 발동 조건이며 설피 도약의 착지 충격파도 시험한다.", _small);
            y += 30f;
            GUI.Label(new Rect(rect.x, y, rect.width, 24f), "바닥(눈길 감속·빙판 가속·용암 면역 등 기동 파츠 시험)", _small);
            y += 26f;
            SurfaceZone[] zones = { SurfaceZone.Plain, SurfaceZone.LavaGroove, SurfaceZone.DeepSnow, SurfaceZone.SmoothIce };
            for (int z = 0; z < zones.Length; z++)
            {
                string mark = _workshop.GroundZone == zones[z] ? "● " : string.Empty;
                if (GUI.Button(new Rect(rect.x + ((z % 2) * (half + 4f)), y, half, 30f), $"{mark}{CombatWorkshop.GroundName(zones[z])}", _button))
                {
                    _workshop.SetGround(zones[z]);
                }

                if (z % 2 == 1)
                {
                    y += 34f;
                }
            }

            y += 4f;
            if (GUI.Button(new Rect(rect.x, y, rect.width, 32f), "지금 장비·아이템·적을 시작 조건으로 쓰기", _button))
            {
                _workshop.UseCurrentAsSetup();
            }

            y += 36f;
            string source = _workshop.UsesPanelSetup ? "지금 시작 조건: 패널에서 지정 (Play 를 끝내면 사라짐)" : "지금 시작 조건: Inspector 값";
            GUI.Label(new Rect(rect.x, y, rect.width, 24f), source, _small);
            y += 26f;
            if (_workshop.UsesPanelSetup && GUI.Button(new Rect(rect.x, y, rect.width, 32f), "시작 조건을 Inspector 값으로 되돌리기", _button))
            {
                _workshop.UseInspectorSetup();
            }

            y += 40f;
            GUI.Label(
                new Rect(rect.x, y, rect.width, 60f),
                "누적 아이템은 모두 조건이 맞으면 저절로 발동한다. 사용 키가 구현된 아이템은 아직 없다.",
                _small);
        }

        // 탐험 위에서도 쓰는 상태 시험 도구(날씨·바닥·낙하는 실제 지형에 맡기므로 뺀다).
        private void DrawStateTools(Rect rect, float half)
        {
            float y = rect.y;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), "적 모두 적시기 (10초)", _button))
            {
                _workshop.WetEnemies();
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), "보호막 1겹 받기", _button))
            {
                _workshop.GiveShield();
            }

            y += 36f;
            if (GUI.Button(new Rect(rect.x, y, half, 32f), "체력 2로 (낮은 체력)", _button))
            {
                _workshop.LowerHealthTo(2);
            }

            if (GUI.Button(new Rect(rect.x + half + 4f, y, half, 32f), "체력 1로 (빈사)", _button))
            {
                _workshop.LowerHealthTo(1);
            }

            y += 40f;
            GUI.Label(new Rect(rect.x, y, rect.width, 60f), "누적 아이템은 조건이 맞으면 저절로 발동한다. 소환한 적은 플레이어 앞(화면 위쪽)에 선다.", _small);
        }

        private void DrawEvents(Rect rect)
        {
            GUI.Label(new Rect(rect.x, rect.y, rect.width, 22f), "<b>최근 전투 이벤트</b> (위가 최신)", _small);
            float y = rect.y + 24f;
            IReadOnlyList<CombatEvent> events = _workshop.Events;
            Color saved = GUI.color;
            for (int i = events.Count - 1; i >= 0; i--)
            {
                var content = new GUIContent($"{events[i].Time:0.0}s  {events[i].Text}");
                float height = _small.CalcHeight(content, rect.width);
                if (y + height > rect.yMax)
                {
                    break;
                }

                GUI.color = ColorOf(events[i].Kind);
                GUI.Label(new Rect(rect.x, y, rect.width, height), content, _small);
                y += height + 1f;
            }

            GUI.color = saved;
        }

        private void DrawSearch(Rect rect)
        {
            GUI.Label(new Rect(rect.x, rect.y, 44f, rect.height), "검색", _label);
            _searchRect = rect;
            GUI.SetNextControlName(SearchName);
            string query = GUI.TextField(new Rect(rect.x + 44f, rect.y, rect.width - 44f, rect.height), _queries[_tab], 24, _field);
            if (query != _queries[_tab])
            {
                _queries[_tab] = query;
                _scrolls[_tab] = Vector2.zero;
                Filter();
            }
        }

        // 보이는 줄만 그린다(아이템 280종을 매 프레임 모두 그리지 않는다).
        private void DrawRows(Rect view, int count, Action<Rect, int> drawRow)
        {
            var content = new Rect(0f, 0f, view.width - 18f, count * RowHeight);
            _scrolls[_tab] = GUI.BeginScrollView(view, _scrolls[_tab], content);
            int first = Mathf.Max(0, Mathf.FloorToInt(_scrolls[_tab].y / RowHeight));
            int last = Mathf.Min(count - 1, Mathf.CeilToInt((_scrolls[_tab].y + view.height) / RowHeight));
            for (int i = first; i <= last; i++)
            {
                drawRow(new Rect(0f, i * RowHeight, content.width, RowHeight), i);
            }

            GUI.EndScrollView();
        }

        private void DrawName(Rect row, float buttonsWidth, string title, string detail)
        {
            GUI.Label(new Rect(row.x, row.y + 2f, row.width - buttonsWidth, 21f), title, _label);
            GUI.Label(new Rect(row.x, row.y + 22f, row.width - buttonsWidth, 38f), detail, _detail);
        }

        private void Filter()
        {
            _weapons.Clear();
            foreach (Weapon weapon in WeaponCatalog.All)
            {
                if (WorkshopCatalog.Matches(_queries[1], weapon.Id, weapon.DisplayName))
                {
                    _weapons.Add(weapon);
                }
            }

            _items.Clear();
            foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
            {
                if ((!_onlyWorking || ItemEffectCatalog.Of(item.Id).Status == ItemEffectStatus.Implemented)
                    && WorkshopCatalog.Matches(_queries[4], item.Id, ThreeBiomeCatalogData.NameOf(item.Id)))
                {
                    _items.Add(item);
                }
            }

            _enemies.Clear();
            foreach (EnemyKind spec in WorkshopCatalog.Enemies)
            {
                if (WorkshopCatalog.Matches(_queries[2], spec.Slug, spec.Name))
                {
                    _enemies.Add(spec);
                }
            }
        }

        private static string ItemNames(CombatSession session)
        {
            if (session.Items.Count == 0)
            {
                return "없음";
            }

            var names = new List<string>();
            for (int i = 0; i < session.Items.Count; i++)
            {
                names.Add(ThreeBiomeCatalogData.NameOf(session.Items[i].Id));
            }

            return string.Join(", ", names);
        }

        private static string EnemyStates(CombatSession session)
        {
            var parts = new List<string>();
            foreach (BiomeEnemyField.SpawnEntry entry in session.Enemies.Entries)
            {
                if (entry.Actor == null || entry.Actor.Brain.Health.IsDead)
                {
                    continue;
                }

                EnemyBrain brain = entry.Actor.Brain;
                string status = Remaining("비틀", brain.Status.StaggerRemaining) + Remaining("고정", brain.Status.RootRemaining)
                    + Remaining("둔화", brain.Status.SlowRemaining) + Remaining("젖음", brain.Status.WetRemaining);
                parts.Add($"{entry.Label} {brain.Health.Current}/{brain.Health.Max}{status}");
                if (parts.Count == 6)
                {
                    parts.Add("…");
                    break;
                }
            }

            return parts.Count > 0 ? string.Join(", ", parts) : "없음";
        }

        private static string Remaining(string name, float seconds) => seconds > 0f ? $" [{name} {seconds:0.0}초]" : string.Empty;

        // 등급이 없어 등급선을 생략하는 항목은 이유를 따로 보여 준다(docs/design/아이템-등장-등급-외곽선.md).
        private static string WeaponGradeTag(Weapon weapon)
        {
            return ItemGradeCatalog.WeaponGradeStatusOf(weapon.Id) switch
            {
                WeaponGradeStatus.Assigned when ItemGradeCatalog.TryGetWeaponGrade(weapon.Id, out ItemGrade grade) => GradePalette.RichName(grade),
                WeaponGradeStatus.CommonUndecided => "<color=#ffb870>공용 등급 미정</color>",
                _ => string.Empty,
            };
        }

        private static string ItemGradeTag(string itemId)
        {
            return ItemGradeCatalog.TryGetItemGrade(itemId, out ItemGrade grade) ? GradePalette.RichName(grade) : "<color=#ffb870>등급 미배정</color>";
        }

        private static string Tag(ItemEffectStatus status)
        {
            return status switch
            {
                ItemEffectStatus.Implemented => "<color=#8df0b0>작동</color>",
                ItemEffectStatus.NotConnected => "<color=#ffb870>연결 미확인</color>",
                _ => "<color=#a0a4b0>효과 미구현</color>",
            };
        }

        private static Color ColorOf(CombatEventKind kind)
        {
            return kind switch
            {
                CombatEventKind.Hit => HitColor,
                CombatEventKind.Item => ItemColor,
                CombatEventKind.Player => PlayerColor,
                CombatEventKind.Gear => GearColor,
                _ => WorkshopColor,
            };
        }

        private void EnsureStyles()
        {
            if (_box != null)
            {
                return;
            }

            _background = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            _background.SetPixel(0, 0, new Color(0.05f, 0.06f, 0.09f, 0.9f));
            _background.Apply();
            _box = new GUIStyle(GUI.skin.box);
            _box.normal.background = _background;
            _title = new GUIStyle(GUI.skin.label) { fontSize = 19, fontStyle = FontStyle.Bold };
            _label = new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip, wordWrap = false };
            _small = new GUIStyle(GUI.skin.label) { fontSize = 13, richText = true, wordWrap = true };
            _detail = new GUIStyle(_small) { clipping = TextClipping.Clip, alignment = TextAnchor.UpperLeft };
            _button = new GUIStyle(GUI.skin.button) { fontSize = 14 };
            _field = new GUIStyle(GUI.skin.textField) { fontSize = 15, alignment = TextAnchor.MiddleLeft };
        }
    }
}
