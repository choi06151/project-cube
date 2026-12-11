// 세 상태 전환: LIGHT = 그늘 조명 조정, VFX = 풀 바람·랜턴 날벌레. 원본 = false,false / 조명만 = true,false / 조명+VFX = true,true.
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
bool LIGHT = false, VFX = false;
var c = UnityEngine.Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>(); c.SetLightingTuned(LIGHT); c.SetAmbientVfx(VFX);
return $"light={LIGHT} vfx={VFX}";
