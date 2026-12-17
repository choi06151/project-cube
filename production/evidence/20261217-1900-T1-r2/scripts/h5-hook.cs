// T1 r2 H5 관찰 훅(검증 전용, 게임 코드 무변경). 매 프레임(onBeforeRender) 단면 요청 상태·청크 처리 상태·접지·카메라를 메모리에 기록한다.
// 게임 코드는 읽기만 한다(리플렉션). 기록은 h5-query.cs 가 파일로 내보낸다. 이미 설치된 훅은 제거하고 다시 설치한다.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Unity.Profiling;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

var inv = System.Globalization.CultureInfo.InvariantCulture;
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
string F(double x) => x.ToString("R", inv);
string V3(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]";
if (AppDomain.CurrentDomain.GetData("t1r2.h5hook") is UnityEngine.Events.UnityAction old) { Application.onBeforeRender -= old; }
if (AppDomain.CurrentDomain.GetData("t1r2.h5rec") is ProfilerRecorder[] oldRec) { foreach (var r in oldRec) r.Dispose(); }
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = view.ActiveExplorer;
var world = (DetailWorld)e.GetType().GetField("_world", fl).GetValue(e);
var wt = world.GetType();
var fSigs = wt.GetField("_signatures", fl); var fJob = wt.GetField("_job", fl); var fPend = wt.GetField("_pending", fl);
var fBlend = wt.GetField("_undergroundBlend", fl); var fCaveChanged = wt.GetField("_caveChanged", fl);
var fStream = e.GetType().GetField("_streamRemaining", fl); var fBuilding = e.GetType().GetField("_buildingCave", fl);
var fCutE = e.GetType().GetField("_cutaway", fl); var fPlayer = e.GetType().GetField("_player", fl);
var fMotor = e.GetType().GetField("_motor", fl);
var sigs = (Dictionary<Vector2Int, int>)fSigs.GetValue(world);
var pendingList = (System.Collections.IList)fPend.GetValue(world);
string[] names = { "SlotExplorer.StreamNearbyFaces", "SlotExplorer.UpdateCave" };
var recs = names.Select(n => ProfilerRecorder.StartNew(ProfilerCategory.Scripts, n, 120000)).ToArray();
var last = new int[names.Length];
var rows = new List<string>(1 << 16);
int stableRun = 0;
var rig = view.GetType().GetField("_cameraRig", fl).GetValue(view);
var ffField = rig.GetType().GetField("_followFocus", fl);
UnityEngine.Events.UnityAction hook = null;
hook = () =>
{
    var player = (Transform)fPlayer.GetValue(e);
    if (player == null) { Application.onBeforeRender -= hook; return; }   // Play 가 끝나 대상이 사라지면 스스로 해제한다(도메인은 다시 로드되지 않는다)
    int frame = Time.frameCount;
    var cnt = new int[names.Length];
    for (int i = 0; i < recs.Length; i++) { int n = recs[i].Count; cnt[i] = n - last[i]; last[i] = n; }
    int minus1 = 0; foreach (var kv in sigs) if (kv.Value == -1) minus1++;
    bool job = fJob.GetValue(world) != null; bool cc = (bool)fCaveChanged.GetValue(world);
    int stream = (int)fStream.GetValue(e); bool building = fBuilding.GetValue(e) != null;
    float blend = (float)fBlend.GetValue(world); float target = world.Cutaway != null ? 1f : 0f;
    bool stable = !job && minus1 == 0 && pendingList.Count == 0 && stream == 0 && !building && Mathf.Approximately(blend, target) && !cc;
    stableRun = stable ? stableRun + 1 : 0;
    var motor = fMotor.GetValue(e); bool grounded = (bool)motor.GetType().GetProperty("Grounded").GetValue(motor);
    var cam = Camera.main; var ff = (Vector3)ffField.GetValue(rig);
    rows.Add($"{{\"f\":{frame},\"rt\":{F(Time.realtimeSinceStartupAsDouble)},\"ts\":{F(Time.timeScale)},\"cutNull\":{(world.Cutaway == null ? "true" : "false")},\"cutENull\":{(fCutE.GetValue(e) == null ? "true" : "false")},\"cc\":{(cc ? "true" : "false")},\"job\":{(job ? "true" : "false")},\"pend\":{pendingList.Count},\"m1\":{minus1},\"stream\":{stream},\"blend\":{F(blend)},\"stable\":{(stable ? "true" : "false")},\"run\":{stableRun},\"cn\":[{string.Join(",", cnt)}],\"hero\":{V3(player.position)},\"cam\":{V3(cam.transform.position)},\"focus\":{V3(ff)},\"gr\":{(grounded ? "true" : "false")},\"gl\":{F((float)e.GetType().GetField("_groundLift", fl).GetValue(e))},\"sf\":{F((float)e.GetType().GetField("_shownFeet", fl).GetValue(e))}}}");
};
AppDomain.CurrentDomain.SetData("t1r2.h5hook", hook);
AppDomain.CurrentDomain.SetData("t1r2.h5rec", recs);
AppDomain.CurrentDomain.SetData("t1r2.h5rows", rows);
AppDomain.CurrentDomain.SetData("t1r2.h5stable", (Func<int>)(() => stableRun));
Application.onBeforeRender += hook;
return new { installed = true, frame = Time.frameCount, markers = names };
