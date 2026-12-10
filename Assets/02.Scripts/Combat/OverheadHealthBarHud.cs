using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 일반 적·군계별 중간보스 피격 후 머리 위에 잠시 표시되는 HP 바(docs/design/탐험-전투-HUD.md).
    /// 평소 숨김, 피격 시 표시, 연속 피격 시 표시 시간 갱신, 사망 시 즉시 숨김.
    /// </summary>
    public static class OverheadHealthBarHud
    {
        // PROVISIONAL(확정 아님): 피격 후 표시 시간과 바 크기.
        public const float ShowSeconds = 3.0f;
        private const float BarWidth = 52f;
        private const float BarHeight = 7f;
        private const float MinibossBarWidth = 84f;
        private const float MinibossBarHeight = 10f;

        private static readonly Color BackColor = new(0.06f, 0.07f, 0.11f, 0.85f);
        private static readonly Color EnemyFill = new(0.92f, 0.28f, 0.28f, 1f);
        private static readonly Color MinibossFill = new(0.96f, 0.56f, 0.16f, 1f);

        public static void Draw(Camera camera, Vector3 worldHeadPosition, int current, int max, bool isMiniboss = false)
        {
            if (camera == null || max <= 0 || current <= 0)
            {
                return;
            }

            Vector3 screen = camera.WorldToScreenPoint(worldHeadPosition);
            if (screen.z <= 0f)
            {
                return;
            }

            float w = isMiniboss ? MinibossBarWidth : BarWidth;
            float h = isMiniboss ? MinibossBarHeight : BarHeight;
            float x = screen.x - (w * 0.5f);
            float y = Screen.height - screen.y - h - 6f;

            Fill(new Rect(x - 1f, y - 1f, w + 2f, h + 2f), BackColor);
            float fraction = Mathf.Clamp01((float)current / max);
            Fill(new Rect(x, y, w * fraction, h), isMiniboss ? MinibossFill : EnemyFill);
        }

        private static void Fill(Rect rect, Color color)
        {
            Color prev = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = prev;
        }
    }
}
