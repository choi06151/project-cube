using CUBE.Integrated;
using UnityEngine;

namespace CUBE.Workshop
{
    /// <summary>
    /// 탐험 장면(IntegratedCombatController 가 있는 장면)을 열면 작업장 패널을 그 위에 붙인다.
    /// 평지 판을 따로 만들지 않고 실제 군계 지형·소품·셰이더 그대로 시험한다(디렉터 결정 2026-12-22).
    /// 작업장 장면(CombatWorkshop 이 있는 장면)에서는 아무것도 하지 않는다.
    /// </summary>
    internal static class ExplorationWorkshopBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Attach()
        {
            IntegratedCombatController host = Object.FindFirstObjectByType<IntegratedCombatController>();
            if (host == null || Object.FindFirstObjectByType<CombatWorkshop>() != null)
            {
                return;
            }

            CombatWorkshop.Attach(host);
        }
    }
}
