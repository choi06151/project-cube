// T0 r2: 시간 정지/해제. 캡처·스냅샷 묶음 동안 물결 같은 시간 애니메이션을 멈춰 같은 렌더 상태를 얻는다. 치환: __MODE__ = freeze | thaw
using UnityEngine;
if ("__MODE__" == "freeze") Time.timeScale = 0f; else Time.timeScale = 1f;
return new { timeScale = Time.timeScale, frame = Time.frameCount };
