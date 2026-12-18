// T0 r2: 준비 상태 조회(가벼움). 고정 대기 시간 대신 상태로 '생성 완료'를 판정하는 데 쓴다.
using System; using System.Collections.Generic; using System.Reflection; using CUBE.World; using CUBE.WorldSelect; using UnityEngine;
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>(); var e = view.ActiveExplorer;
object GE(string n) => e.GetType().GetField(n, fl).GetValue(e);
var world = (DetailWorld)GE("_world"); object GW(string n) => world.GetType().GetField(n, fl).GetValue(world);
var sigs = (Dictionary<Vector2Int, int>)GW("_signatures"); int minus1 = 0; foreach (var kv in sigs) if (kv.Value == -1) minus1++;
var pending = (System.Collections.IList)GW("_pending");
var blendObj = GW("_undergroundBlend"); float blend = (float)blendObj.GetType().GetProperty("Value").GetValue(blendObj); float target = world.UndergroundLit ? 1f : 0f;
var cam = Camera.main; var p = cam.transform.position; var r = cam.transform.rotation;
var rig = view.GetType().GetField("_cameraRig", fl).GetValue(view);
var ff = (Vector3)rig.GetType().GetField("_followFocus", fl).GetValue(rig);
bool grounded = (bool)GE("_motor").GetType().GetProperty("Grounded").GetValue(GE("_motor"));
bool stable = GW("_job") == null && minus1 == 0 && pending.Count == 0 && (int)GE("_streamRemaining") == 0 && GE("_buildingCave") == null && Mathf.Approximately(blend, target) && !(bool)GW("_caveChanged");
return new { frame = Time.frameCount, stable, blend, target, minus1, pending = pending.Count, grounded, covered = (bool)GE("_cave").GetType().GetProperty("InCaveSpace").GetValue(GE("_cave")), inCave = e.InCave, worldCutawayNull = world.Cutaway == null, explorerCutawayNull = world.Cutaway == null, timeScale = Time.timeScale,
  cam = $"{p.x:R},{p.y:R},{p.z:R},{r.x:R},{r.y:R},{r.z:R},{r.w:R}", follow = $"{ff.x:R},{ff.y:R},{ff.z:R}" };
