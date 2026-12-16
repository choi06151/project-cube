using System;
using System.Text.RegularExpressions;
using CUBE.Combat;
using CUBE.Shared;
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
            int[] stabilityCounts = null,
            bool hasSlotInfo = false,
            string slotBiome = "",
            string slotWeather = "",
            bool hasStart = false,
            bool cubePerfect = false,
            BiomeKind slotBiomeKind = BiomeKind.Grass,
            WeatherKind slotWeatherKind = WeatherKind.Clear)
        {
            SlotWeatherKind = slotWeatherKind;
            SlotBiomeKind = slotBiomeKind;
            HasSlotInfo = hasSlotInfo;
            SlotBiome = slotBiome ?? string.Empty;
            SlotWeather = slotWeather ?? string.Empty;
            HasStart = hasStart;
            CubePerfect = cubePerfect;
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

        /// <summary>마우스가 올라온 슬롯(시작 위치 표시)의 정보가 있는가.</summary>
        public bool HasSlotInfo { get; }

        public string SlotBiome { get; }

        public BiomeKind SlotBiomeKind { get; }

        public WeatherKind SlotWeatherKind { get; }

        public string SlotWeather { get; }

        /// <summary>시작 위치 표시가 할당되어 있는가.</summary>
        public bool HasStart { get; }

        /// <summary>큐브 전체가 완전한가(표시가 없을 때 우측 패널의 기준).</summary>
        public bool CubePerfect { get; }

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

        private static bool _backButtonVisible;

        public static bool IsOverButton(Vector2 imguiPosition)
        {
            // 큐브 화면에는 버튼이 없다. 슬롯 안의 "Back to cube" 버튼 영역만 큐브 선택으로 치지 않는다.
            return _backButtonVisible && ButtonRect(0).Contains(imguiPosition);
        }

        // 디렉터 요청 2026-12-11: 큐브 화면 우측 상단에 안정도를 표시한다(시작 지역 등급 + 슬롯 분포).
        // 디렉터 요청 2026-12-15: 픽셀 글씨체(Galmuri11, OFL)로 다듬는다. PROVISIONAL(확정 아님): 색·크기·배치.
        internal static readonly Color DimText = new(0.62f, 0.62f, 0.78f, 1f);

        private static Font _pixelFont;

        internal static Font PixelFont()
        {
            if (_pixelFont == null)
            {
                _pixelFont = Resources.Load<Font>("Galmuri11"); // Assets/Fonts/Resources. 없으면 기본 글꼴로 대신한다.
            }

            return _pixelFont;
        }

        // 배경 판 없이 글자만 쓴다(디렉터 요청 2026-12-15). 우주·큐브 위에서도 읽히도록 어두운 한 칸 외곽선을 8방향으로 두른다.
        private static readonly Color OutlineColor = new(0.04f, 0.03f, 0.10f, 0.95f);
        private static readonly Regex RichTag = new("<[^>]*>");
        private static readonly Vector2[] OutlineDirections =
        {
            new(-1f, -1f), new(0f, -1f), new(1f, -1f), new(-1f, 0f), new(1f, 0f), new(-1f, 1f), new(0f, 1f), new(1f, 1f),
        };

        // 디렉터 요청 2026-12-15: 글자에 마우스를 올리면 진해지거나 밝아지는 반응을 없앤다. IMGUI 는 마우스가 올라오면 hover/active 상태 색을 쓰므로 모든 상태를 같은 색으로 맞춘다.
        private static void SetAllStateColors(GUIStyle style, Color color)
        {
            style.normal.textColor = color;
            style.hover.textColor = color;
            style.active.textColor = color;
            style.focused.textColor = color;
            style.onNormal.textColor = color;
            style.onHover.textColor = color;
            style.onActive.textColor = color;
            style.onFocused.textColor = color;
        }

        internal static void PixelLabel(Rect rect, string text, GUIStyle style, float u, Color? outline = null)
        {
            GUI.color = HudFade.Tint(Color.white);
            Color keep = style.normal.textColor;
            SetAllStateColors(style, outline ?? OutlineColor);
            string plain = RichTag.Replace(text, string.Empty); // 색 태그가 외곽선 색을 덮지 않게 한다.
            foreach (Vector2 d in OutlineDirections)
            {
                GUI.Label(new Rect(rect.x + (d.x * u), rect.y + (d.y * u), rect.width, rect.height), plain, style);
            }

            SetAllStateColors(style, keep);
            GUI.Label(rect, text, style);
        }

        // 현재 지역 안정도가 플레이에 주는 영향(PRD "월드 안정도 시스템" + 구현된 변이 확률). 난이도는 안정도가 낮을수록 어려워진다는 디렉터 설명(2026-12-15) 기준 문구.
        // PROVISIONAL(확정 아님): 문구.
        private static string StabilityDescription(WorldStability stability)
        {
            return stability switch
            {
                WorldStability.Perfect => "변이 몬스터가 나오지 않는다\n변이 아이템이 나오지 않는다",
                WorldStability.Stable => "변이 몬스터가 나오지 않는다\n변이 아이템이 나오지 않는다",
                WorldStability.PartiallyStable => "변이 몬스터 출현 확률 10%\n변이 아이템 획득 확률이 늘어난다",
                _ => "변이 몬스터 출현 확률 33%\n변이 아이템 획득 확률이 크게 늘어난다",
            };
        }

        private static void Fill(Rect rect, Color color)
        {
            GUI.color = HudFade.Tint(color);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = HudFade.Tint(Color.white);
        }

        private static (string Name, WorldStability Level, string Description) MixingLevel(int mixing)
        {
            if (mixing <= 0)
            {
                return ("섞이지 않음", WorldStability.Perfect, "적 체력·공격력이 기본값이다");
            }

            if (mixing <= 33)
            {
                return ("조금 섞임", WorldStability.Stable, "적 체력·공격력이 조금 증가한다");
            }

            if (mixing <= 66)
            {
                return ("많이 섞임", WorldStability.PartiallyStable, "적 체력·공격력이 증가한다");
            }

            return ("뒤죽박죽", WorldStability.Unstable, "적 체력·공격력이 크게 증가한다");
        }

        // 디렉터 요청 2026-12-15: 우측 상단에 붙여 오른쪽 정렬로 다듬는다. PROVISIONAL(확정 아님): 여백·크기·구분선 모양.
        private void DrawStabilityPanel(in WorldSelectHudState state)
        {
            // 픽셀 글꼴은 정수 배율일 때만 또렷하다. 화면 높이 540 당 1배.
            float u = Mathf.Max(1f, Mathf.Round(Screen.height / 540f));
            Font font = PixelFont();
            int small = Mathf.RoundToInt(11f * u);
            if (_stabilityStyle == null || _stabilityStyle.font != font)
            {
                _stabilityStyle = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.UpperRight, wordWrap = false, font = font };
            }

            _stabilityStyle.alignment = TextAnchor.UpperRight;
            _stabilityStyle.wordWrap = false;
            _stabilityStyle.fontSize = small;
            _stabilityStyle.normal.textColor = DimText;

            // 디렉터 결정 2026-12-15: 우측은 큐브 전체의 혼합도(전투 난이도), 좌측은 슬롯별 안정도. 안정도라는 말은 좌측에서만 쓴다.
            // PROVISIONAL(확정 아님): 혼합도 산식(100 - 슬롯 점수 평균), 구간(0/33/66)·이름·설명. PRD: 혼합도 공식은 미정.
            int mixing = 100 - StabilityScore.Percent(state.StabilityCounts);
            (string gradeName, WorldStability level, string description) = MixingLevel(mixing);
            Color gradeColor = MinimapView.StabilityColor(level);
            string hex = ColorUtility.ToHtmlStringRGB(gradeColor);

            float width = 150f * u * 2f;
            float right = Screen.width - (22f * u);
            float x = right - width;
            float y = 20f * u;
            _stabilityStyle.wordWrap = true;
            float descHeight = _stabilityStyle.CalcHeight(new GUIContent(description), width);
            _stabilityStyle.wordWrap = false;

            // 1) 이름 + 퍼센트.
            float titleH = small + (4f * u);
            PixelLabel(new Rect(x, y, width, titleH), $"큐브 혼합도  <color=#{hex}>{mixing}%</color>", _stabilityStyle, u);
            y += titleH + (2f * u);

            // 2) 구분선: 오른쪽 끝에서 왼쪽으로 옅어지는 등급 색 선과 끝의 작은 마름모.
            const int steps = 24;
            float stepW = width / steps;
            for (int i = 0; i < steps; i++)
            {
                float t = (i + 1f) / steps;
                Fill(new Rect(x + (i * stepW), y, Mathf.Ceil(stepW) + 0.5f, 2f * u), new Color(gradeColor.r, gradeColor.g, gradeColor.b, t * t * 0.9f));
            }

            Fill(new Rect(right - (3f * u), y - (u), 4f * u, 4f * u), gradeColor);
            y += (2f * u) + (3f * u);

            // 3) 등급: 큰 글자, 등급 색.
            float gradeH = (small * 2) + (4f * u);
            _stabilityStyle.fontSize = small * 2;
            _stabilityStyle.normal.textColor = gradeColor;
            PixelLabel(new Rect(x, y, width, gradeH), gradeName, _stabilityStyle, u);
            y += gradeH + (2f * u);

            // 4) 상태 설명.
            _stabilityStyle.fontSize = small;
            _stabilityStyle.normal.textColor = DimText;
            _stabilityStyle.wordWrap = true;
            PixelLabel(new Rect(x, y, width, descHeight), description, _stabilityStyle, u);
            _stabilityStyle.wordWrap = false;
            GUI.color = HudFade.Tint(Color.white);
        }

        private void DrawLabelsAndButtons(in WorldSelectHudState state)
        {
            _backButtonVisible = false;
            if (state.Mode == WorldSelectMode.InSlot)
            {
                // 디렉터 요청(2026-12-10): 슬롯 안 좌측 상단 안내 글자는 지웠다(하트 HUD 로 대체).
                // 디렉터 요청 2026-12-15: 우하단 "Back to cube (Esc)" 버튼도 지웠다. Esc 키로 그대로 돌아간다.
                return;
            }

            // 디렉터 요청 2026-12-15: 큐브 화면 좌상단 안내 글자와 우하단 시험 버튼(Reset·New game·배치 확정)은 지웠다.
            // 조작은 키보드(Enter 확정, N 새 게임, 드래그 회전)로 그대로 가능하다.
            DrawStabilityPanel(state);
            DrawSlotPanel(state);
        }

        private GUIStyle _slotStyle;

        // 디렉터 요청 2026-12-15: 우측 패널의 좌우 대칭(데칼코마니). 마우스가 올라온 슬롯의 군계·날씨·안정도. 위치 정보는 없다.
        // PROVISIONAL(확정 아님): 여백·크기·문구.
        private void DrawSlotPanel(in WorldSelectHudState state)
        {
            if (!state.HasSlotInfo)
            {
                return;
            }

            float u = Mathf.Max(1f, Mathf.Round(Screen.height / 540f));
            Font font = PixelFont();
            int small = Mathf.RoundToInt(11f * u);
            if (_slotStyle == null || _slotStyle.font != font)
            {
                _slotStyle = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.UpperLeft, wordWrap = false, font = font };
            }

            _slotStyle.fontSize = small;
            _slotStyle.normal.textColor = DimText;

            Color gradeColor = MinimapView.StabilityColor(state.StartStability);
            string hex = ColorUtility.ToHtmlStringRGB(gradeColor);
            Color biomeColor = BiomeColor(state.SlotBiomeKind); // 구분선·군계 이름은 군계 색, 안정도 줄만 등급 색.
            float width = 150f * u * 2f;
            float x = 22f * u;
            float y = 20f * u;

            float titleH = small + (4f * u);
            PixelLabel(new Rect(x, y, width, titleH), "지역 정보", _slotStyle, u);
            y += titleH + (2f * u);

            DrawDivider(x, y, width, biomeColor, u);
            y += (2f * u) + (3f * u);

            float bigH = (small * 2) + (4f * u);
            _slotStyle.fontSize = small * 2;
            _slotStyle.normal.textColor = biomeColor;
            PixelLabel(new Rect(x, y, width, bigH), state.SlotBiome, _slotStyle, u);
            y += bigH + (2f * u);

            _slotStyle.fontSize = small;
            _slotStyle.normal.textColor = DimText;
            float lineH = small + (4f * u);
            // 날씨는 다른 줄보다 눈에 띄게: 날씨 색 글자.
            Color weatherColor = WeatherColor(state.SlotWeatherKind);
            PixelLabel(new Rect(x, y, width, lineH), $"날씨  <color=#{ColorUtility.ToHtmlStringRGB(weatherColor)}>{state.SlotWeather}</color>", _slotStyle, u);
            y += lineH;
            PixelLabel(new Rect(x, y, width, lineH), $"안정도  <color=#{hex}>{StabilityName(state.StartStability)}</color>", _slotStyle, u);
            y += lineH;

            // 안정도가 바꾸는 것은 변이 콘텐츠뿐이라 모든 등급에서 같은 두 줄로 보여 준다(큐브 전체 난이도는 우측 혼합도가 맡는다).
            // 변이 몬스터 확률은 EnemyMutationPlan 값. PROVISIONAL(확정 아님): 변이 아이템 확률(아직 구현 전이라 몬스터와 같은 값을 임시로 쓴다).
            int monsterPercent = EnemyMutationPlan.MutationPercent(state.StartStability);
            PixelLabel(new Rect(x, y, width, lineH), $"변이 몬스터 출현  <color=#{hex}>{monsterPercent}%</color>", _slotStyle, u);
            y += lineH;
            PixelLabel(new Rect(x, y, width, lineH), $"변이 아이템 획득  <color=#{hex}>{monsterPercent}%</color>", _slotStyle, u);
            GUI.color = HudFade.Tint(Color.white);
        }

        /// <summary>구분선: 왼쪽 끝 마름모에서 오른쪽으로 옅어진다. 큐브 화면 지역 정보와 인게임 미니맵이 같이 쓴다.</summary>
        internal static void DrawDivider(float x, float y, float width, Color color, float u, bool alignRight = false)
        {
            const int steps = 24;
            float stepW = width / steps;
            for (int i = 0; i < steps; i++)
            {
                float t = alignRight ? (i + 1f) / steps : 1f - (i / (float)steps);
                Fill(new Rect(x + (i * stepW), y, Mathf.Ceil(stepW) + 0.5f, 2f * u), new Color(color.r, color.g, color.b, t * t * 0.9f));
            }

            Fill(alignRight ? new Rect(x + width - (3f * u), y - u, 4f * u, 4f * u) : new Rect(x - u, y - u, 4f * u, 4f * u), color);
        }

        // 군계 이름 색: 군계 모습에서 따온 밝은 색(어두운 우주 배경에서 읽히도록 밝게). PROVISIONAL(확정 아님).
        internal static Color BiomeColor(BiomeKind biome)
        {
            return biome switch
            {
                BiomeKind.Forest => new Color(0.30f, 0.78f, 0.46f),
                BiomeKind.Snow => new Color(0.86f, 0.94f, 1.00f),
                BiomeKind.Ice => new Color(0.50f, 0.86f, 1.00f),
                BiomeKind.Volcano => new Color(1.00f, 0.50f, 0.25f),
                BiomeKind.Lake => new Color(0.36f, 0.62f, 1.00f),
                BiomeKind.Desert => new Color(0.96f, 0.80f, 0.50f),
                BiomeKind.Crystal => new Color(0.72f, 0.52f, 1.00f),
                BiomeKind.Mushroom => new Color(1.00f, 0.52f, 0.68f),
                _ => new Color(0.66f, 0.92f, 0.34f), // 초원: 연두
            };
        }

        // 날씨 강조 색. PROVISIONAL(확정 아님).
        internal static Color WeatherColor(WeatherKind weather)
        {
            return weather switch
            {
                WeatherKind.Rain => new Color(0.36f, 0.58f, 1.00f),
                WeatherKind.WindStorm => new Color(0.55f, 0.95f, 0.85f),
                WeatherKind.LightningStorm => new Color(1.00f, 0.90f, 0.35f),
                _ => new Color(0.62f, 0.88f, 1.00f), // 맑음: 맑은 하늘색
            };
        }

        private static string StabilityName(WorldStability stability)
        {
            return stability switch
            {
                WorldStability.Perfect => "완전",
                WorldStability.Stable => "안정",
                WorldStability.PartiallyStable => "부분 안정",
                _ => "불안정",
            };
        }
    }
}
