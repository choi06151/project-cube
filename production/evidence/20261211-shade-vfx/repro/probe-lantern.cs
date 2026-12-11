// 왼쪽 위 랜턴(LanternLight1) 둘레 4월드 안의 렌더러 이름·크기·재질(읽기 전용, 큰 사각형 원인 찾기).
using UnityEngine;
if (!Application.isPlaying) return "STOP: not playing";
Light L = null; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.name == "LanternLight1") L = l;
if (L == null) return "no light";
var s = ""; foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) { if (!r.enabled || Vector3.Distance(r.bounds.center, L.transform.position) > 4f) continue; if (r.bounds.size.magnitude < 0.05f) continue; s += $"{r.name}[{r.GetType().Name}] size={r.bounds.size.ToString("F2")} mat={(r.sharedMaterial ? r.sharedMaterial.name : "-")} | "; }
return s;
