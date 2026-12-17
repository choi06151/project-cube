// T0 r2 H7 비용 측정 구동기. 게임 코드는 읽기만 한다(리플렉션). Cutaway 토글은 r1 과 같은 호출(world.Cutaway = null / explorer._cutaway).
// 치환: C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/r2p1-h7.json 결과 JSON 경로, 3 예열 사이클 수, 20 측정 사이클 수, 600 토글 없는 기준 프레임 수, 60 안정 판정 연속 프레임 수, 20000 단계 최대 프레임
// 단계 기계(Application.onBeforeRender 에서 한 프레임에 한 번): IDLE → (OFF → ON) × (WARMUP + CYCLES). 단계마다 '안정' = 연속 STABLE 프레임 동안
// 진행 중인 구획 작업 없음 + signature -1 없음 + 대기 목록 0 + streamRemaining 0 + 지하 조명 혼합이 목표에 도달.
// 구획 이벤트는 프레임 단위 표본이라 한 프레임 안의 여러 이벤트는 구별하지 못한다(한계). 시간은 ProfilerRecorder(Scripts 마커)의 합이다.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Unity.Profiling;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
using UnityEngine.Rendering;

string OUT = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-094105-T0-r2/raw/r2p1-h7.json";
int WARMUP = int.Parse("3"), CYCLES = int.Parse("20"), IDLE = int.Parse("600"), STABLE = int.Parse("60"), MAXPHASE = int.Parse("20000");
var inv = System.Globalization.CultureInfo.InvariantCulture;
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
string F(double x) => x.ToString("R", inv);

if (AppDomain.CurrentDomain.GetData("t0r2.h7hook") is UnityEngine.Events.UnityAction old) { Application.onBeforeRender -= old; }
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = view.ActiveExplorer;
var world = (DetailWorld)e.GetType().GetField("_world", fl).GetValue(e);
var cutawayE = (CaveCutaway)e.GetType().GetField("_cutaway", fl).GetValue(e);
if (cutawayE == null) return new { error = "explorer._cutaway is null: 지붕 아래 상태가 아니다(setup 먼저)" };
var wt = world.GetType();
var fChunks = wt.GetField("_chunks", fl); var fSigs = wt.GetField("_signatures", fl); var fJob = wt.GetField("_job", fl);
var fPend = wt.GetField("_pending", fl); var fBlend = wt.GetField("_undergroundBlend", fl); var fCaveChanged = wt.GetField("_caveChanged", fl);
var fStream = e.GetType().GetField("_streamRemaining", fl); var fBuilding = e.GetType().GetField("_buildingCave", fl);
var chunks = (Dictionary<Vector2Int, GameObject>)fChunks.GetValue(world);
var sigs = (Dictionary<Vector2Int, int>)fSigs.GetValue(world);
var pendingList = (System.Collections.IList)fPend.GetValue(world);
string[] names = { "DetailWorld.BuildChunk", "DetailWorld.BuildChunk.Voxels", "DetailWorld.BuildChunk.Columns", "DetailWorld.BuildChunk.Corners", "DetailWorld.BuildChunk.MeshBuild", "DetailWorld.BuildChunk.Billboards", "SlotExplorer.StreamNearbyFaces", "SlotExplorer.UpdateCave" };
var recs = names.Select(n => ProfilerRecorder.StartNew(ProfilerCategory.Scripts, n, 120000)).ToArray();
var last = new int[names.Length];
var rows = new StringBuilder(1 << 22);
var prevSig = sigs.ToDictionary(k => k.Key, k => k.Value);
var prevPend = new HashSet<Vector2Int>();
var prevKeys = new HashSet<Vector2Int>(chunks.Keys);
string[] phases = new string[1 + (WARMUP + CYCLES) * 2];
phases[0] = "idle";
for (int c = 0; c < WARMUP + CYCLES; c++) { string tag = c < WARMUP ? "w" : "m"; phases[1 + c * 2] = $"{tag}{c:D2}-OFF"; phases[2 + c * 2] = $"{tag}{c:D2}-ON"; }
int phase = -1, phaseStartFrame = 0, stableRun = 0, rowCount = 0, startFrame = Time.frameCount, toggledFrame = 0;
bool done = false; string finishReason = "";
var phaseSummary = new List<string>();
var swWall = System.Diagnostics.Stopwatch.StartNew();
long startMem = GC.GetTotalMemory(false);
double startRealtime = Time.realtimeSinceStartupAsDouble;
bool Stable()
{
    bool jobActive = fJob.GetValue(world) != null;
    int minus1 = 0; foreach (var kv in sigs) if (kv.Value == -1) minus1++;
    float blend = (float)fBlend.GetValue(world);
    float target = world.Cutaway != null ? 1f : 0f;
    return !jobActive && minus1 == 0 && pendingList.Count == 0 && (int)fStream.GetValue(e) == 0 && fBuilding.GetValue(e) == null && Mathf.Approximately(blend, target) && !(bool)fCaveChanged.GetValue(world);
}
void Finish(string reason)
{
    if (done) return; done = true; finishReason = reason;
    Application.onBeforeRender -= (UnityEngine.Events.UnityAction)AppDomain.CurrentDomain.GetData("t0r2.h7hook");
    AppDomain.CurrentDomain.SetData("t0r2.h7hook", null);
    var env = new StringBuilder();
    env.Append($"{{\"unity\":\"{Application.unityVersion}\",\"editor\":{(Application.isEditor ? "true" : "false")},\"playing\":{(Application.isPlaying ? "true" : "false")},\"platform\":\"{Application.platform}\",\"gfxApi\":\"{SystemInfo.graphicsDeviceType}\",\"gpu\":\"{SystemInfo.graphicsDeviceName}\",\"cpu\":\"{SystemInfo.processorType}\",\"cpuCount\":{SystemInfo.processorCount},\"ramMB\":{SystemInfo.systemMemorySize},\"os\":\"{SystemInfo.operatingSystem}\",");
    env.Append($"\"screen\":[{Screen.width},{Screen.height}],\"vSync\":{QualitySettings.vSyncCount},\"targetFrameRate\":{Application.targetFrameRate},\"runInBackground\":{(Application.runInBackground ? "true" : "false")},\"timeScale\":{F(Time.timeScale)},\"quality\":\"{QualitySettings.names[QualitySettings.GetQualityLevel()]}\",\"srp\":\"{GraphicsSettings.currentRenderPipeline?.name}\",\"debugBuild\":{(Debug.isDebugBuild ? "true" : "false")},");
    env.Append($"\"gcStartBytes\":{startMem},\"gcEndBytes\":{GC.GetTotalMemory(false)},\"monoUsedBytes\":{UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()},\"totalAllocBytes\":{UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()},\"gfxDriverBytes\":{UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver()}}}");
    var sb = new StringBuilder(rows.Length + 4096);
    sb.Append($"{{\"finishReason\":\"{finishReason}\",\"startFrame\":{startFrame},\"endFrame\":{Time.frameCount},\"wallSeconds\":{F(swWall.Elapsed.TotalSeconds)},\"params\":{{\"warmup\":{WARMUP},\"cycles\":{CYCLES},\"idle\":{IDLE},\"stableFrames\":{STABLE},\"maxPhase\":{MAXPHASE}}},\"env\":{env},");
    sb.Append("\"markers\":[" + string.Join(",", names.Select(n => "\"" + n + "\"")) + "],");
    sb.Append("\"phases\":[" + string.Join(",", phaseSummary) + "],\"rows\":[" + rows.ToString().TrimEnd(',') + "]}");
    File.WriteAllText(OUT, sb.ToString(), new UTF8Encoding(false));
    foreach (var r in recs) r.Dispose();
}
UnityEngine.Events.UnityAction hook = null;
hook = () =>
{
    if (done) return;
    int frame = Time.frameCount;
    // 이번 프레임에 새로 쌓인 마커 표본
    var ms = new double[names.Length]; var cnt = new int[names.Length];
    for (int i = 0; i < recs.Length; i++)
    {
        int n = recs[i].Count;
        for (int s = last[i]; s < n; s++) { ms[i] += recs[i].GetSample(s).Value / 1e6; cnt[i]++; }
        last[i] = n;
    }
    // 서명·대기·키 변화
    var ev = new StringBuilder();
    foreach (var kv in sigs)
    {
        if (!prevSig.TryGetValue(kv.Key, out int p)) { ev.Append($"S+{kv.Key.x},{kv.Key.y}:{kv.Value} "); }
        else if (p != kv.Value) { ev.Append($"S{kv.Key.x},{kv.Key.y}:{p}>{kv.Value} "); }
    }
    foreach (var kv in prevSig) if (!sigs.ContainsKey(kv.Key)) ev.Append($"S-{kv.Key.x},{kv.Key.y} ");
    prevSig = sigs.ToDictionary(k => k.Key, k => k.Value);
    var curPend = new HashSet<Vector2Int>(); foreach (var o in pendingList) curPend.Add((Vector2Int)o);
    foreach (var k in curPend) if (!prevPend.Contains(k)) ev.Append($"P+{k.x},{k.y} ");
    foreach (var k in prevPend) if (!curPend.Contains(k)) ev.Append($"P-{k.x},{k.y} ");
    prevPend = curPend;
    foreach (var k in chunks.Keys) if (!prevKeys.Contains(k)) ev.Append($"K+{k.x},{k.y} ");
    foreach (var k in prevKeys) if (!chunks.ContainsKey(k)) ev.Append($"K-{k.x},{k.y} ");
    prevKeys = new HashSet<Vector2Int>(chunks.Keys);
    object job = fJob.GetValue(world);
    string jobKey = job == null ? "" : job.GetType().GetField("Key").GetValue(job).ToString();
    float blend = (float)fBlend.GetValue(world);
    bool stable = Stable();
    string phaseName = phase < 0 ? "pre" : phases[phase];
    rows.Append($"{{\"f\":{frame},\"ph\":\"{phaseName}\",\"dt\":{F(Time.unscaledDeltaTime * 1000.0)},\"cn\":[{string.Join(",", cnt)}],\"ms\":[{string.Join(",", ms.Select(F))}],\"job\":\"{jobKey}\",\"pend\":{pendingList.Count},\"blend\":{F(blend)},\"stable\":{(stable ? 1 : 0)},\"ev\":\"{ev.ToString().Trim()}\"}},");
    rowCount++;
    // 단계 기계
    stableRun = stable ? stableRun + 1 : 0;
    bool advance = false;
    if (phase < 0) { advance = stableRun >= STABLE; }
    else if (phase == 0) { advance = frame - phaseStartFrame >= IDLE; }
    else { advance = stableRun >= STABLE || frame - phaseStartFrame >= MAXPHASE; }
    if (advance)
    {
        if (phase >= 0)
        {
            phaseSummary.Add($"{{\"phase\":\"{phases[phase]}\",\"startFrame\":{phaseStartFrame},\"endFrame\":{frame},\"toStableFrames\":{frame - phaseStartFrame - (phase == 0 ? 0 : STABLE - 1)},\"hitMax\":{(phase > 0 && stableRun < STABLE ? "true" : "false")}}}");
        }
        phase++;
        if (phase >= phases.Length) { Finish("completed"); return; }
        phaseStartFrame = frame; stableRun = 0;
        string p = phases[phase];
        if (p.EndsWith("-OFF")) { world.Cutaway = null; }
        else if (p.EndsWith("-ON")) { world.Cutaway = cutawayE; }
        rows.Append($"{{\"f\":{frame},\"ph\":\"{p}\",\"marker\":\"phase-start\",\"cutawayNull\":{(world.Cutaway == null ? "true" : "false")}}},");
    }
};
AppDomain.CurrentDomain.SetData("t0r2.h7hook", hook);
AppDomain.CurrentDomain.SetData("t0r2.h7done", (Func<string>)(() => done ? $"done:{finishReason}:{Time.frameCount}" : $"running:phase={(phase < 0 ? "pre" : phases[phase])}:rows={rowCount}"));
Application.onBeforeRender += hook;
return new { started = true, startFrame, phases = phases.Length, names };
