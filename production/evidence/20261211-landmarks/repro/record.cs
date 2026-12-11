// 시드·위치·카메라 기록(읽기 전용).
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var v = Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e = v.ActiveExplorer; var c = Camera.main;
var dc = Object.FindFirstObjectByType<CUBE.Art.DioramaPreviewController>();
int w = e.SurfaceWidth;
return $"seed={v.Run.Seed} biome={e.StandingBiome} face={e.FaceNormal} uv=({Mathf.FloorToInt(e.FaceFraction.x*w)},{Mathf.FloorToInt(e.FaceFraction.y*w)}) focus={e.Focus.ToString("F3")} cam={c.transform.position.ToString("F3")} rot={c.transform.eulerAngles.ToString("F2")} ortho={c.orthographic}/{c.orthographicSize} fov={c.fieldOfView} timeScale={Time.timeScale} time={Time.time:F3} materialB={dc.MeadowMaterialIsCandidate} screen={Screen.width}x{Screen.height}";
