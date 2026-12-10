// 시안 전환 전후 상태 덤프: 햇빛, 카메라(피치·반높이·방위각), HUD 뮤트, 지형 높이 격자 해시와 차이, 캐릭터, 점광원 수.
using UnityEngine;
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer;
var bf = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var dc = Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>(); var dt = typeof(CUBE.Art.DioramaPreviewController);
Light sun = null; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) sun = l;
int lanternLights = 0; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.name.StartsWith("LanternLight")) lanternLights++;
long hash = 1469598103934665603L; int cells = 0; int above = 0;
for (int vv = 1940; vv <= 2190; vv += 2) for (int u = 150; u <= 400; u += 2) { int h = e.SurfaceHeightAt(u, vv); hash = (hash ^ h) * 1099511628211L; cells++; }
int sample = e.SurfaceHeightAt(330, 2064) - e.SurfaceHeightAt(272, 2063);
var cam = Camera.main;
var combat = Object.FindFirstObjectByType<CUBE.Integrated.IntegratedCombatController>();
return "preset=" + dt.GetField("_preset", bf).GetValue(dc) + " sun=" + sun.color + "/" + sun.intensity.ToString("F2") + " pitch=" + e.PitchDegrees.ToString("F1") + " halfH=" + e.ViewHalfHeight.ToString("F2") + " yaw=" + v.DetailCameraYaw + " camBg=" + cam.backgroundColor + " hudMuted=" + CUBE.Shared.HudTone.Muted + " terrace=" + e.HasTerrace + " heightHash=" + hash + " rise(330,2064 vs 272,2063)=" + sample + " lanternLights=" + lanternLights + " candidateChar=" + dt.GetField("_characterIsCandidate", bf).GetValue(dc) + " pixelPass=" + dt.GetField("_pixelPassActive", bf).GetValue(dc) + " ppOn=" + cam.targetTexture;
