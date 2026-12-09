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
            float flash)
        {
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
    }

    /// <summary>
    /// 월드 선택 장면의 IMGUI HUD(확인용 글자·시험 버튼·흰색 페이드). 값은 <see cref="WorldSelectHudState"/> 로 받고,
    /// 버튼 결과는 이벤트로 알리기만 한다.
    /// </summary>
    public sealed class WorldSelectHud
    {
        // PROVISIONAL(확정 아님): 상세 화면 가장자리를 어둡게 하는 비네팅. 디렉터 요청 2026-12-09(레퍼런스의 어두운 둘레).
        private const float VignetteStrength = 0.5f;
        private const float VignetteStart = 0.55f;

        private GUIStyle _style;
        private Texture2D _vignette;

        /// <summary>"Reset world seed (test)" 버튼이 눌렸다.</summary>
        public event Action ResetSeedClicked;

        /// <summary>"New game (test)" 버튼이 눌렸다.</summary>
        public event Action NewGameClicked;

        /// <summary>"Back to cube (Esc)" 버튼이 눌렸다.</summary>
        public event Action BackClicked;

        /// <summary>OnGUI 안에서 부른다.</summary>
        public void Draw(in WorldSelectHudState state)
        {
            if (state.Mode == WorldSelectMode.InSlot)
            {
                DrawVignette();
            }

            DrawLabelsAndButtons(state);
            if (state.Flash > 0.001f)
            {
                GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(state.Flash));
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        private void DrawVignette()
        {
            if (_vignette == null)
            {
                const int width = 64;
                const int height = 36;
                _vignette = new Texture2D(width, height, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                    hideFlags = HideFlags.HideAndDontSave,
                };
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        float dx = ((x + 0.5f) / width * 2f) - 1f;
                        float dy = ((y + 0.5f) / height * 2f) - 1f;
                        float t = Mathf.Clamp01((Mathf.Sqrt((dx * dx) + (dy * dy)) - VignetteStart) / (1.35f - VignetteStart));
                        _vignette.SetPixel(x, y, new Color(0.04f, 0.06f, 0.12f, t * t * (3f - (2f * t)) * VignetteStrength));
                    }
                }

                _vignette.Apply(false, true);
            }

            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _vignette, ScaleMode.StretchToFill, true);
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
            return ButtonRect(0).Contains(imguiPosition) || ButtonRect(1).Contains(imguiPosition);
        }

        private void DrawLabelsAndButtons(in WorldSelectHudState state)
        {
            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true };
                _style.normal.textColor = new Color(0.12f, 0.12f, 0.2f);
            }

            // 큐브 화면은 어두운 우주 배경, 확대 화면은 하늘색 배경이라 글자 색을 나눈다.
            _style.normal.textColor = state.Mode == WorldSelectMode.Overview
                ? new Color(0.88f, 0.9f, 1f)
                : new Color(0.12f, 0.12f, 0.2f);

            if (state.Mode != WorldSelectMode.Overview)
            {
                string where = state.Mode == WorldSelectMode.InSlot ? "Exploring" : "Zooming";
                GUI.Label(
                    new Rect(12, 8, 1200, 120),
                    $"{where}: entered slot <b>{state.FocusSlotId}</b>   {state.ExplorerLine}   World seed: <b>{state.Seed}</b>\n"
                    + "WASD/arrows walk   Q/E zoom   Esc: back to cube",
                    _style);

                if (state.Mode == WorldSelectMode.InSlot && GUI.Button(ButtonRect(0), "Back to cube (Esc)"))
                {
                    BackClicked?.Invoke();
                }

                return;
            }

            string placement = state.PlacementRestored ? "<color=#6be08f>same as initial</color>" : "<color=#ffb066>changed</color>";
            GUI.Label(
                new Rect(12, 8, 900, 120),
                $"World select check (T2/T3)   World seed: <b>{state.Seed}</b>\nAxis: <b>{state.SelectedAxis}</b>   Layer: <b>{state.SelectedLayer + 1}</b>   Moves: {state.MoveCount}   Placement: {placement}\n"
                + $"Start light cell: {state.StartLightCell} (fixed in world)   Slot under light: <b>{state.SlotUnderLight}</b> (initial: {CubePlacement.IdOf(state.StartLightCell)})\n"
                + "Mouse: click a cube to zoom in, drag a face to rotate   Keys: X/Y/Z axis, 1/2/3 layer, Q/E rotate, R reset seed (before exploring only), N new game, Space explode",
                _style);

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

            GUI.enabled = wasEnabled;
        }
    }
}
