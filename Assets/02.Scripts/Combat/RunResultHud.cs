using System;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>승리(코어 파괴) / 패배(사망) 결과 오버레이 및 새 게임 버튼.</summary>
    public static class RunResultHud
    {
        private static GUIStyle _titleStyle;
        private static GUIStyle _bodyStyle;

        public static void Draw(bool victory, int seed, int itemsCollected, int enemiesDefeated, int minibossesDefeated, string coreSummary, Action onNewGame)
        {
            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 26, fontStyle = FontStyle.Bold };
            }

            if (_bodyStyle == null)
            {
                _bodyStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 15, wordWrap = true };
                _bodyStyle.normal.textColor = new Color(0.92f, 0.94f, 0.98f, 1f);
            }

            Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.03f, 0.04f, 0.08f, 0.72f));
            float w = 440f;
            float h = 260f;
            var box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            Fill(box, new Color(0.09f, 0.11f, 0.17f, 0.95f));

            _titleStyle.normal.textColor = victory ? new Color(1f, 0.86f, 0.36f, 1f) : new Color(0.96f, 0.38f, 0.36f, 1f);
            GUI.Label(new Rect(box.x, box.y + 18f, box.width, 40f), victory ? "코어 파괴 — 탐험 클리어!" : "쓰러졌습니다", _titleStyle);

            string details = $"월드 시드: {seed}\n누적 아이템: {itemsCollected}종   처치한 적: {enemiesDefeated}   중간보스: {minibossesDefeated}\n코어 6면: {coreSummary}";
            GUI.Label(new Rect(box.x + 20f, box.y + 70f, box.width - 40f, 100f), details, _bodyStyle);

            if (GUI.Button(new Rect(box.center.x - 110f, box.yMax - 64f, 220f, 44f), "새 게임 시작 (Enter)"))
            {
                onNewGame?.Invoke();
            }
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
