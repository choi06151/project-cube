using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 최종 코어 보스('여섯잎 심장') 전투 중 화면 상단 중앙에 고정 표시되는 HP 바 + 6면 군계 배지(docs/design/탐험-전투-HUD.md).
    /// 플레이어 좌상단 하트와 우상단 미니맵을 가리지 않도록 중앙 폭 42% 이내로 그린다.
    /// </summary>
    public static class BossHud
    {
        private static readonly Color BackColor = new(0.06f, 0.06f, 0.11f, 0.88f);
        private static readonly Color BarFill = new(0.92f, 0.26f, 0.34f, 1f);
        private static readonly Color BarVulnerable = new(1.00f, 0.72f, 0.24f, 1f);
        private static readonly string[] AxisLabels = { "+X", "-X", "+Z", "-Z", "+Y", "-Y" };

        private static GUIStyle _titleStyle;
        private static GUIStyle _chipStyle;

        public static void Draw(string bossName, int currentHp, int maxHp, bool vulnerable, BiomeKind[] sixBiomes, int activeFaceIndex)
        {
            if (maxHp <= 0 || currentHp <= 0)
            {
                return;
            }

            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 16, fontStyle = FontStyle.Bold };
                _titleStyle.normal.textColor = Color.white;
            }

            if (_chipStyle == null)
            {
                _chipStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 11, fontStyle = FontStyle.Bold };
                _chipStyle.normal.textColor = new Color(0.1f, 0.1f, 0.14f, 1f);
            }

            float width = Mathf.Clamp(Screen.width * 0.40f, 280f, 540f);
            float x = (Screen.width - width) * 0.5f;
            float y = 14f;

            Fill(new Rect(x - 8f, y - 4f, width + 16f, 68f), BackColor);
            string stateTag = vulnerable ? "  [심장 노출 — 반격!]" : string.Empty;
            GUI.Label(new Rect(x, y, width, 22f), $"{bossName} ({currentHp}/{maxHp}){stateTag}", _titleStyle);

            var barBack = new Rect(x, y + 24f, width, 14f);
            Fill(barBack, new Color(0.18f, 0.18f, 0.24f, 1f));
            float frac = Mathf.Clamp01((float)currentHp / maxHp);
            Fill(new Rect(barBack.x, barBack.y, barBack.width * frac, barBack.height), vulnerable ? BarVulnerable : BarFill);

            if (sixBiomes != null && sixBiomes.Length == 6)
            {
                float chipW = (width - 20f) / 6f;
                for (int i = 0; i < 6; i++)
                {
                    var chip = new Rect(x + (i * (chipW + 4f)), y + 42f, chipW, 18f);
                    Color baseCol = BiomePalette.AccentOf(sixBiomes[i]);
                    if (i == activeFaceIndex)
                    {
                        Fill(new Rect(chip.x - 2f, chip.y - 2f, chip.width + 4f, chip.height + 4f), Color.yellow);
                    }

                    Fill(chip, baseCol);
                    GUI.Label(chip, $"{AxisLabels[i]} {BiomeMap.DisplayName(sixBiomes[i])}", _chipStyle);
                }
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
