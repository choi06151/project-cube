using CUBE.Shared;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 좌측 상단 체력 하트(도트 시트 <c>Resources/UI/heart_sheet</c>). OnGUI 안에서 <see cref="Draw"/> 를 부른다.
    /// 칸 하나 = 하트 하나이고, 반 칸 하트는 0.5 단위 체력용이다(지금 체력은 정수라 쓰이지 않는다).
    /// </summary>
    public static class HeartHud
    {
        // PROVISIONAL(확정 아님): 배율·여백·간격은 시험값이다.
        // 도트 하트 시트: 9x8 도트 3칸(가득/빈/반), 팔레트 HUD-Heart v1(tools/make-heart-sheet.ps1 이 만든다). 도트 하나 = 화면 정수 배율 칸.
        private const int CellWidth = 9;
        private const int CellHeight = 8;
        private const int FullColumn = 0;
        private const int EmptyColumn = 1;
        private const int HalfColumn = 2;
        private const float Margin = 12f;
        private const float TopMargin = 12f; // 좌측 상단 글자를 지웠으므로 맨 위에 붙인다
        private const int GapPixels = 1;

        private static Texture2D _sheet;
        private static bool _missing;

        /// <summary>하트 줄이 차지하는 위·왼쪽 여백 포함 높이(px). 다른 HUD 글자는 이 아래에 둔다.</summary>
        public static float Height => TopMargin + CellHeight * Scale + 8f;

        // 화면 높이 150px 당 1배(1080p 에서 7배 = 하트 63x56px), 도트가 뭉개지지 않게 정수 배율만 쓴다. 디렉터 요청 2026-12-16: 기존(180px 당 1배)의 1.2배.
        private static int Scale => Mathf.Clamp(Mathf.RoundToInt(Screen.height / 150f), 5, 15);

        /// <summary>하트 도트 하나의 화면 크기(px). 아래 상태 줄이 같은 도트 기준으로 크기를 맞춘다.</summary>
        public static int PixelScale => Scale;

        /// <summary>하트 줄의 왼쪽 여백(px). 아래 상태 줄이 같은 왼쪽 끝에 맞춘다.</summary>
        public static float Left => Margin;

        /// <summary>현재 체력과 최대 체력(하트 개수)으로 하트 줄을 그린다. 0.5 는 반 칸이다.</summary>
        public static void Draw(float current, int max)
        {
            if (!TryLoad())
            {
                return;
            }

            // 디렉터 요청 2026-12-15: 하트가 글자보다 어두워 보여서 HUD 뮤트 톤(HudTone)을 거치지 않고 원래 색 그대로 그린다.
            Texture2D sheet = _sheet;
            int scale = Scale;
            float width = CellWidth * scale;
            float height = CellHeight * scale;
            float pitch = (CellWidth + GapPixels) * scale;
            for (int i = 0; i < max; i++)
            {
                int column = current >= i + 1f ? FullColumn : current >= i + 0.5f ? HalfColumn : EmptyColumn;
                var uv = new Rect((float)column * CellWidth / _sheet.width, 0f, (float)CellWidth / _sheet.width, 1f);
                GUI.DrawTextureWithTexCoords(new Rect(Margin + i * pitch, TopMargin, width, height), sheet, uv);
            }
        }

        private static bool TryLoad()
        {
            if (_sheet != null)
            {
                return true;
            }

            if (_missing)
            {
                return false;
            }

            _sheet = Resources.Load<Texture2D>("UI/heart_sheet");
            if (_sheet == null)
            {
                _missing = true;
                Debug.LogWarning("HeartHud: Resources/UI/heart_sheet 를 찾지 못했다. 하트를 그리지 않는다.");
                return false;
            }

            _sheet.filterMode = FilterMode.Point;
            return true;
        }
    }
}
