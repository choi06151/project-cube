using UnityEngine;

namespace CUBE.Shared
{
    /// <summary>
    /// HUD 전체를 스르륵 나타내거나 지울 때 쓰는 공통 투명도(디렉터 요청 2026-12-15).
    /// IMGUI 의 <c>GUI.color = ...</c> 는 앞선 값을 곱하지 않고 덮어쓰므로, HUD 코드는 색을 정할 때 <see cref="Tint"/> 를 거친다.
    /// 그리기 쪽은 <see cref="Begin"/> 으로 투명도를 정하고 끝나면 <see cref="End"/> 로 되돌린다.
    /// </summary>
    public static class HudFade
    {
        /// <summary>지금 그리는 HUD 의 투명도(0~1). <see cref="Begin"/>/<see cref="End"/> 안에서만 1 이 아니다.</summary>
        public static float Alpha { get; private set; } = 1f;

        /// <summary>색의 알파에 <see cref="Alpha"/> 를 곱한다.</summary>
        public static Color Tint(Color color)
        {
            color.a *= Alpha;
            return color;
        }

        /// <summary>이 투명도로 HUD 를 그리기 시작한다. 투명도가 거의 0 이면 false(그릴 필요 없음).</summary>
        public static bool Begin(float alpha)
        {
            Alpha = Mathf.Clamp01(alpha);
            GUI.color = Tint(Color.white);
            return Alpha > 0.003f;
        }

        /// <summary>투명도를 1 로 되돌리고 GUI 색을 흰색으로 돌린다.</summary>
        public static void End()
        {
            Alpha = 1f;
            GUI.color = Color.white;
        }
    }
}
