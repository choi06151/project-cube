using System;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>HUD 가 보여 줄 값. 화면 쪽이 매 프레임 채워 준다.</summary>
    public readonly struct WorldSelectHudState
    {
        public WorldSelectHudState(
            WorldSelectMode mode,
            int seed,
            int focusSlotId,
            string explorerLine,
            Axis selectedAxis,
            int selectedLayer,
            int moveCount,
            bool placementRestored,
            Int3 startLightCell,
            int slotUnderLight,
            bool canResetSeed,
            bool canInteract,
            float flash,
            string startSummary = "",
            string coreSummary = "",
            WorldStability startStability = WorldStability.Unstable,
            int[] stabilityCounts = null)
        {
            StartStability = startStability;
            StabilityCounts = stabilityCounts ?? new int[4];
            Mode = mode;
            Seed = seed;
            FocusSlotId = focusSlotId;
            ExplorerLine = explorerLine;
            SelectedAxis = selectedAxis;
            SelectedLayer = selectedLayer;
            MoveCount = moveCount;
            PlacementRestored = placementRestored;
            StartLightCell = startLightCell;
            SlotUnderLight = slotUnderLight;
            CanResetSeed = canResetSeed;
            CanInteract = canInteract;
            Flash = flash;
            StartSummary = startSummary ?? string.Empty;
            CoreSummary = coreSummary ?? string.Empty;
        }

        public WorldSelectMode Mode { get; }

        public int Seed { get; }

        public int FocusSlotId { get; }

        /// <summary>슬롯 안에서 서 있는 곳 설명(없으면 빈 문자열).</summary>
        public string ExplorerLine { get; }

        public Axis SelectedAxis { get; }

        public int SelectedLayer { get; }

        public int MoveCount { get; }

        public bool PlacementRestored { get; }

        public Int3 StartLightCell { get; }

        public int SlotUnderLight { get; }

        public bool CanResetSeed { get; }

        /// <summary>회전·드래그 중이 아니라 버튼을 누를 수 있는가.</summary>
        public bool CanInteract { get; }

        /// <summary>큐브 ↔ 상세 지면을 바꾸는 순간을 덮는 흰색 페이드(0~1).</summary>
        public float Flash { get; }

        /// <summary>시작 빛 아래 슬롯의 군계·날씨 요약.</summary>
        public string StartSummary { get; }

        /// <summary>코어 인접 6면의 군계 요약.</summary>
        public string CoreSummary { get; }

        /// <summary>시작 빛 아래 슬롯의 안정도.</summary>
        public WorldStability StartStability { get; }

        /// <summary>안정도별 슬롯 수(<see cref="WorldStability"/> 값 순서: 불안정, 부분 안정, 안정, 완전).</summary>
        public int[] StabilityCounts { get; }
    }

    /// <summary>
    /// 월드 선택 장면의 IMGUI HUD(확인용 글자·시험 버튼·흰색 페이드). 값은 <see cref="WorldSelectHudState"/> 로 받고,
    /// 버튼 결과는 이벤트로 알리기만 한다.
    /// </summary>
    public sealed class WorldSelectHud
    {
        private GUIStyle _style;
        private GUIStyle _stabilityStyle;

        /// <summary>"Reset world seed (test)" 버튼이 눌렸다.</summary>
        public event Action ResetSeedClicked;

        /// <summary>"New game (test)" 버튼이 눌렸다.</summary>
        public event Action NewGameClicked;

        /// <summary>"Back to cube (Esc)" 버튼이 눌렸다.</summary>
        public event Action BackClicked;

        /// <summary>"배치 확정 · 탐험 시작 (Enter)" 버튼이 눌렸다.</summary>
        public event Action ConfirmClicked;

        /// <summary>OnGUI 안에서 부른다.</summary>
        public void Draw(in WorldSelectHudState state)
        {
            if (state.Mode == WorldSelectMode.InSlot)
            {
                VignetteOverlay.Request(); // 비네팅은 UI 보다 항상 뒤(GUI.depth)에 그린다.
            }

            DrawLabelsAndButtons(state);
            if (state.Flash > 0.001f)
            {
                GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(state.Flash));
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        // 우측 하단 버튼 영역(IMGUI 좌표, 위가 0). index 0 이 맨 아래, 1 은 그 위.
        // 클릭 판정에서 이 영역은 큐브 선택으로 치지 않는다.
        public static Rect ButtonRect(int index)
        {
            const float buttonWidth = 220f;
            const float buttonHeight = 48f;
            const float gap = 8f;
            float y = Screen.height - buttonHeight - 16f - (index * (buttonHeight + gap));
            return new Rect(Screen.width - buttonWidth - 16f, y, buttonWidth, buttonHeight);
        }

        public static bool IsOverButton(Vector2 imguiPosition)
        {
            return ButtonRect(0).Contains(imguiPosition) || ButtonRect(1).Contains(imguiPosition) || ButtonRect(2).Contains(imguiPosition);
        }

        // 디렉터 요청 2026-12-11: 큐브 화면 우측 상단에 안정도를 표시한다(시작 지역 등급 + 슬롯 분포).
        private void DrawStabilityPanel(in WorldSelectHudState state)
        {
            const float width = 250f;
            var panel = new Rect(Screen.width - width - 16f, 12f, width, 48f);
            GUI.color = new Color(0f, 0f, 0f, 0.45f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (_stabilityStyle == null)
            {
                _stabilityStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, richText = true, alignment = TextAnchor.UpperLeft };
                _stabilityStyle.normal.textColor = new Color(0.88f, 0.9f, 1f);
            }

            string hex = ColorUtility.ToHtmlStringRGB(MinimapView.StabilityColor(state.StartStability));
            int[] c = state.StabilityCounts;
            int stable = c[(int)WorldStability.Stable] + c[(int)WorldStability.Perfect];
            GUI.Label(
                new Rect(panel.x + 8f, panel.y + 3f, panel.width - 16f, panel.height - 6f),
                $"안정도  <b><color=#{hex}>{StabilityJudge.DisplayName(state.StartStability)}</color></b> <size=11>(시작 지역)</size>\n"
                + $"<size=12>안정 {stable} · 부분 {c[(int)WorldStability.PartiallyStable]} · 불안정 {c[(int)WorldStability.Unstable]} / {FaceSlots.Count}</size>",
                _stabilityStyle);
        }

        private void DrawLabelsAndButtons(in WorldSelectHudState state)
        {
            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label) { fontSize = 14, richText = true };
                _style.normal.textColor = new Color(0.12f, 0.12f, 0.2f);
            }

            // 큐브 화면은 어두운 우주 배경, 확대 화면은 하늘색 배경이라 글자 색을 나눈다.
            _style.normal.textColor = state.Mode == WorldSelectMode.Overview
                ? new Color(0.88f, 0.9f, 1f)
                : new Color(0.12f, 0.12f, 0.2f);

            if (state.Mode != WorldSelectMode.Overview)
            {
                // 디렉터 요청(2026-12-10): 슬롯 안 좌측 상단 안내 글자는 지웠다(하트 HUD 로 대체).
                if (state.Mode == WorldSelectMode.InSlot && GUI.Button(ButtonRect(0), "Back to cube (Esc)"))
                {
                    BackClicked?.Invoke();
                }

                return;
            }

            string placement = state.PlacementRestored ? "<color=#6be08f>complete (all faces restored)</color>" : "<color=#ffb066>mixed</color>";
            string extra = string.IsNullOrEmpty(state.StartSummary)
                ? string.Empty
                : $"\n시작 위치: <b>{state.StartSummary}</b>   코어 6면: {state.CoreSummary}";
            // 2026-12-13 큐브 전체 화면 3차: 글자가 우주 배경·큐브와 섞이지 않게 반투명 어두운 판 위에 둔다.
            GUI.color = new Color(0f, 0f, 0f, 0.45f);
            GUI.DrawTexture(new Rect(8f, 6f, 780f, 84f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(
                new Rect(14, 9, 960, 140),
                $"Project CUBE (9군계 프로토타입)   World seed: <b>{state.Seed}</b>\nAxis: <b>{state.SelectedAxis}</b>   Layer: <b>{state.SelectedLayer + 1}</b>   Moves: {state.MoveCount}   Placement: {placement}{extra}\n"
                + "드래그: 층 회전   Enter / 배치 확정: 시작 위치로 탐험 시작   X/Y/Z 축, 1/2/3 층, Q/E 회전, N 새 게임, Space 벌려 보기",
                _style);

            DrawStabilityPanel(state);

            // 테스트 버튼(우측 하단): 탐험 시작 전에만 시드를 초기화할 수 있다. 탐험 중에는 잠긴다.
            bool wasEnabled = GUI.enabled;
            GUI.enabled = state.CanInteract && state.CanResetSeed;
            string resetLabel = state.CanResetSeed ? "Reset world seed (test)" : "Reset locked (exploring)";
            if (GUI.Button(ButtonRect(0), resetLabel))
            {
                ResetSeedClicked?.Invoke();
            }

            // 새 게임(시험용): 어느 때나 새 시드로 처음부터 시작하고 잠금을 푼다.
            GUI.enabled = state.CanInteract;
            if (GUI.Button(ButtonRect(1), "New game (test)"))
            {
                NewGameClicked?.Invoke();
            }

            if (GUI.Button(ButtonRect(2), "배치 확정 · 탐험 시작 (Enter)"))
            {
                ConfirmClicked?.Invoke();
            }

            GUI.enabled = wasEnabled;
        }
    }
}
