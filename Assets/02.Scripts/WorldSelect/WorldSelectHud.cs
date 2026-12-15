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
        }

        /// <summary>
        /// 큐브 ↔ 상세 지면 전환을 덮는 구름. 미니맵·큰 지도까지 가리도록 <see cref="Draw"/> 와 따로 두어, 그것들을 그린 뒤 마지막에 부른다.
        /// </summary>
        public void DrawFlash(in WorldSelectHudState state)
        {
            if (state.Flash > 0.001f)
            {
                // 눈이 편하도록 흰색이 아니라 회색 구름 바탕을 쓴다(디렉터 요청 2026-12-14). PROVISIONAL(확정 아님): 색.
                // 로딩 중(Flash = 1)에는 덜 만들어진 맵이 비치지 않도록 완전히 덮고, 걷히기 시작하면 맵이 은은하게 비치는 정도(CloudMaxCover)로 풀린다.
                float flash = Mathf.Clamp01(state.Flash);
                float closed = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.92f, 1f, flash));
                GUI.color = new Color(CloudBase.r, CloudBase.g, CloudBase.b, flash * Mathf.Lerp(CloudMaxCover, 1f, closed));
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                DrawCloudHaze(Mathf.Clamp01(state.Flash));
                GUI.color = Color.white;
            }
        }

        // 구름 속에 들어온 느낌: 회색 바탕 위에 부드러운 구름 덩어리가 여러 겹으로 다가온다(끝없이 확대되며 사라지고 새로 생긴다).
        // 큰 덩어리 → 작은 덩어리까지 5겹 잡음(fBm)이라 모자이크처럼 각져 보이지 않는다. PROVISIONAL(확정 아님): 크기·속도·색(디렉터가 룩을 고른다).
        private static Texture2D _cloudNoise;
        private static Texture2D _cloudVignette;
        /// <summary>구름 바탕색. 구름이 화면에 합성되지 않는 프레임의 배경을 이 색으로 맞춰 지면이 비치지 않게 한다.</summary>
        public static readonly Color CloudBase = new(0.56f, 0.59f, 0.65f, 1f);

        // 구름이 가장 짙을 때도 뒤의 맵이 아주 은은하게 비치도록 바탕과 구름 층의 불투명도를 낮춘다(디렉터 요청 2026-12-14).
        // PROVISIONAL(확정 아님): 바탕 최대 불투명도, 구름 층 불투명도.
        private const float CloudMaxCover = 0.80f;
        private const float CloudLayerOpacity = 0.45f;

        private static Texture2D CloudNoise()
        {
            if (_cloudNoise != null)
            {
                return _cloudNoise;
            }

            const int Size = 256;
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = x / (float)Size;
                    float v = y / (float)Size;
                    float n = 0f;
                    float amplitude = 0.5f;
                    float total = 0f;
                    for (int octave = 0; octave < 5; octave++)
                    {
                        int period = 2 << octave;
                        n += PeriodicNoise(u * period, v * period, period, octave * 31) * amplitude;
                        total += amplitude;
                        amplitude *= 0.5f;
                    }

                    n /= total;
                    n = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.30f, 0.78f, n));
                    pixels[(y * Size) + x] = new Color32(255, 255, 255, (byte)(n * 255f));
                }
            }

            _cloudNoise = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave,
            };
            _cloudNoise.SetPixels32(pixels);
            _cloudNoise.Apply(false, true);
            return _cloudNoise;
        }

        // 가장자리가 어긋남 없이 이어지는(주기 period) 값 잡음. 격자점 값을 부드러운 곡선으로 섞는다.
        private static float PeriodicNoise(float x, float y, int period, int seed)
        {
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            float tx = x - x0;
            float ty = y - y0;
            tx = tx * tx * tx * ((tx * ((tx * 6f) - 15f)) + 10f);
            ty = ty * ty * ty * ((ty * ((ty * 6f) - 15f)) + 10f);
            int xa = ((x0 % period) + period) % period;
            int ya = ((y0 % period) + period) % period;
            int xb = (xa + 1) % period;
            int yb = (ya + 1) % period;
            float top = Mathf.Lerp(LatticeValue(xa, ya, seed), LatticeValue(xb, ya, seed), tx);
            float bottom = Mathf.Lerp(LatticeValue(xa, yb, seed), LatticeValue(xb, yb, seed), tx);
            return Mathf.Lerp(top, bottom, ty);
        }

        private static float LatticeValue(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)((x * 374761393) + (y * 668265263) + (seed * 362437));
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFu) / 65535f;
            }
        }

        // 화면 가장자리를 살짝 어둡게 해 구름 속에 갇힌 느낌(깊이)을 준다.
        private static Texture2D CloudVignette()
        {
            if (_cloudVignette != null)
            {
                return _cloudVignette;
            }

            const int Size = 64;
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float dx = ((x + 0.5f) / Size * 2f) - 1f;
                    float dy = ((y + 0.5f) / Size * 2f) - 1f;
                    float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1.35f, Mathf.Sqrt((dx * dx) + (dy * dy))));
                    pixels[(y * Size) + x] = new Color32(255, 255, 255, (byte)(edge * 255f));
                }
            }

            _cloudVignette = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave,
            };
            _cloudVignette.SetPixels32(pixels);
            _cloudVignette.Apply(false, true);
            return _cloudVignette;
        }

        private static void DrawCloudHaze(float strength)
        {
            Texture2D noise = CloudNoise();
            float time = Time.unscaledTime;
            float aspect = Screen.width / Mathf.Max(1f, Screen.height);
            var rect = new Rect(0f, 0f, Screen.width, Screen.height);
            float fade = Mathf.Sqrt(strength);
            for (int layer = 0; layer < 3; layer++)
            {
                // 층마다 다가오는 속도·방향·색이 달라 서로 어긋나며 지나간다. 가까운 층일수록 빠르고 밝다.
                float rate = 0.06f + (layer * 0.035f);
                float shade = layer / 2f;
                var tint = new Color(0.62f + (shade * 0.16f), 0.65f + (shade * 0.16f), 0.72f + (shade * 0.12f));
                for (int copy = 0; copy < 2; copy++)
                {
                    // 복제 두 장이 반 주기씩 어긋나 한 장이 사라질 때 다른 한 장이 나타나므로, 끝없이 다가오는 것처럼 이어진다.
                    float phase = Mathf.Repeat((time * rate) + (copy * 0.5f) + (layer * 0.19f), 1f);
                    // 한 화면에 타일이 많이 들어오면 같은 덩어리가 바둑판처럼 반복돼 보인다. 1.7 → 0.55 타일 높이로 다가온다.
                    float height = Mathf.Lerp(1.7f, 0.55f, phase);
                    float width = height * aspect;
                    float centerX = 0.5f + (layer * 0.27f) + (copy * 0.41f) + (Mathf.Sin((time * 0.07f) + layer) * 0.04f);
                    float centerY = 0.5f + (layer * 0.13f) + (copy * 0.23f);
                    var uv = new Rect(centerX - (width * 0.5f), centerY - (height * 0.5f), width, height);
                    float envelope = Mathf.Sin(phase * Mathf.PI);
                    GUI.color = new Color(tint.r, tint.g, tint.b, CloudLayerOpacity * envelope * envelope * fade);
                    GUI.DrawTextureWithTexCoords(rect, noise, uv);
                }
            }

            GUI.color = new Color(0.34f, 0.37f, 0.44f, 0.5f * fade);
            GUI.DrawTexture(rect, CloudVignette());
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
