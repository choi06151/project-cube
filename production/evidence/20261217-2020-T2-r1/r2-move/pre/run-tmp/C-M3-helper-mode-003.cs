// T0 r2: 화면 진행 모드만 조회(탐험자가 없어도 오류를 내지 않는다)
using CUBE.WorldSelect; using UnityEngine;
var w = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
return new { found = w != null, mode = w == null ? "" : w.Mode.ToString(), explorer = w != null && w.ActiveExplorer != null, frame = Time.frameCount };
