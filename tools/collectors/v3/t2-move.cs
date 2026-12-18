// T2 2회차 ⑥: 실제 재생 모드의 프레임마다 캐릭터를 걷게 하고(SlotExplorer.Walk = 키 입력이 부르는 같은 메서드) 상태를 기록한다. 게임 코드 무변경.
// 인자(AppDomain "t1pre.args"): out(JSON 경로), label, dx, dy(화면 방향), maxFrames, maxBlocks(걸은 거리 상한, 블록), snaps(캡처할 프레임 CSV), snapdir(캡처 폴더, 선택),
//   stopAfterFace(면이 바뀐 뒤 더 걷는 프레임, 기본 90), settleFrames(시작 전 가만히 기록하는 프레임, 기본 30)
// 이 스크립트는 즉시 반환한다. 프레임 구동은 EditorApplication.update 가 하며, 끝나면 out 에 JSON 을 쓰고 Time.captureFramerate 를 원래대로 돌린다.
// Time.captureFramerate=60: 프레임 시간을 1/60 로 고정해 변경 전후의 이동 거리가 같게 한다(실제 시간 아님, 렌더·물리는 실제 프레임으로 진행).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEditor;
using UnityEngine;

var inv = System.Globalization.CultureInfo.InvariantCulture;
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var A = new Dictionary<string, string>();
foreach (var part in (AppDomain.CurrentDomain.GetData("t1pre.args") as string ?? "").Split(';'))
{
    int ix = part.IndexOf('=');
    if (ix > 0) A[part.Substring(0, ix)] = part.Substring(ix + 1);
}
string Arg(string k, string d = "") => A.TryGetValue(k, out var v) ? v : d;
string OUT = Arg("out");
if (string.IsNullOrEmpty(OUT)) return new { error = "out 필요" };
if (AppDomain.CurrentDomain.GetData("t2move.running") as string == "1") return new { error = "이미 구동 중" };
float dx = float.Parse(Arg("dx", "0"), inv), dy = float.Parse(Arg("dy", "0"), inv);
int maxFrames = int.Parse(Arg("maxFrames", "600")); float maxBlocks = float.Parse(Arg("maxBlocks", "60"), inv);
int settle = int.Parse(Arg("settleFrames", "30")); int afterFace = int.Parse(Arg("stopAfterFace", "90"));
var snaps = new HashSet<int>(Arg("snaps").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse));
string snapDir = Arg("snapdir");
if (snaps.Count > 0 && !string.IsNullOrEmpty(snapDir)) Directory.CreateDirectory(snapDir);

var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = view.ActiveExplorer; var et = e.GetType();
object GE(string n) => et.GetField(n, fl).GetValue(e);
var motor = GE("_motor"); var mt = motor.GetType();
var player = (Transform)GE("_player");
var world0 = (DetailWorld)GE("_world");
float speed = (float)typeof(SlotScale).GetField("ExplorerWalkBlocksPerSecond", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic).GetRawConstantValue();
var tryGround = mt.GetMethod("TryGroundBelow");
string F(float x) => x.ToString("R", inv);
var rows = new List<string>(); var events = new List<string>();
int prevCap = Time.captureFramerate; Time.captureFramerate = 60;
AppDomain.CurrentDomain.SetData("t2move.running", "1");
int startFrame = Time.frameCount, lastFrame = -1, i = 0, faceChangedAt = -1; float walked = 0f;
string face0 = $"{e.FaceNormal.X},{e.FaceNormal.Y},{e.FaceNormal.Z}"; string prevFace = face0;
Vector3 prevPos = Vector3.zero; bool havePrev = false;
double maxStepAll = 0, maxStepAtFaceChange = -1; int doneWalkingFrames = 0;
EditorApplication.CallbackFunction cb = null;
Action finish = () =>
{
    EditorApplication.update -= cb;
    Time.captureFramerate = prevCap;
    AppDomain.CurrentDomain.SetData("t2move.running", "0");
    var sb = new StringBuilder(1 << 16);
    sb.Append("{\"schema\":\"t2-move/1\",\"label\":" + Q(Arg("label")) + ",\"collector\":{\"file\":\"t2-move.cs\",\"sha\":" + Q(Arg("sha")) + "},");
    sb.Append("\"params\":{\"dx\":" + F(dx) + ",\"dy\":" + F(dy) + ",\"walkBlocksPerSecond\":" + F(speed) + ",\"fixedDt\":" + F(1f / 60f) + ",\"maxFrames\":" + maxFrames + ",\"maxBlocks\":" + F(maxBlocks) + ",\"settle\":" + settle + "},");
    sb.Append("\"face0\":" + Q(face0) + ",\"faceChangedAtIndex\":" + faceChangedAt + ",\"walkedBlocks\":" + F(walked) + ",\"maxMotorStep\":" + maxStepAll.ToString("R", inv) + ",\"motorStepAtFaceChange\":" + maxStepAtFaceChange.ToString("R", inv) + ",");
    sb.Append("\"columns\":\"i,frame,u,v,feet,shownFeet,mx,my,mz,grounded,groundDist,px,py,pz,cx,cy,cz,face,hasCollision\",");
    sb.Append("\"events\":[" + string.Join(",", events.Select(Q)) + "],\"rows\":[" + string.Join(",", rows) + "]}");
    File.WriteAllText(OUT, sb.ToString(), new UTF8Encoding(false));
};
string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
cb = () =>
{
    try
    {
        if (Time.frameCount == lastFrame) return;
        lastFrame = Time.frameCount;
        var ex = view.ActiveExplorer;
        if (ex == null) { events.Add("탐험자 없음 i=" + i); finish(); return; }
        string face = $"{ex.FaceNormal.X},{ex.FaceNormal.Y},{ex.FaceNormal.Z}";
        if (face != prevFace) { events.Add($"face {prevFace} -> {face} at i={i} frame={Time.frameCount}"); if (faceChangedAt < 0) faceChangedAt = i; prevFace = face; }
        bool walking = i >= settle && !(walked >= maxBlocks);
        if (walking) { float dist = speed * Time.deltaTime; ex.Walk(new Vector2(dx, dy), dist); walked += dist; }
        var exT = ex.GetType();
        float u = (float)exT.GetField("_u", fl).GetValue(ex), v = (float)exT.GetField("_v", fl).GetValue(ex);
        int feet = (int)exT.GetField("_feet", fl).GetValue(ex); float shown = (float)exT.GetField("_shownFeet", fl).GetValue(ex);
        var m = exT.GetField("_motor", fl).GetValue(ex); var mtt = m.GetType();
        Vector3 mp = (Vector3)mtt.GetProperty("Position").GetValue(m); bool gr = (bool)mtt.GetProperty("Grounded").GetValue(m);
        var args = new object[] { 3f, 0f, Vector3.zero }; float gd = -1f;
        try { bool hit = (bool)tryGround.Invoke(m, args); gd = hit ? (float)args[1] : -1f; } catch (TargetInvocationException) { gd = -2f; }
        var w = (DetailWorld)exT.GetField("_world", fl).GetValue(ex);
        bool hasCol = w != null && w.HasUsableCollision(u, v, (bool)exT.GetField("_cave", fl).FieldType.GetProperty("InCaveSpace").GetValue(exT.GetField("_cave", fl).GetValue(ex)));
        var pp = ((Transform)exT.GetField("_player", fl).GetValue(ex)).position; var cam = Camera.main.transform.position;
        if (havePrev) { double st = (mp - prevPos).magnitude; if (st > maxStepAll) maxStepAll = st; if (faceChangedAt == i) maxStepAtFaceChange = st; }
        prevPos = mp; havePrev = true;
        rows.Add($"[{i},{Time.frameCount},{F(u)},{F(v)},{feet},{F(shown)},{F(mp.x)},{F(mp.y)},{F(mp.z)},{(gr ? 1 : 0)},{F(gd)},{F(pp.x)},{F(pp.y)},{F(pp.z)},{F(cam.x)},{F(cam.y)},{F(cam.z)},{Q(face)},{(hasCol ? 1 : 0)}]");
        if (snaps.Contains(i) && !string.IsNullOrEmpty(snapDir)) ScreenCapture.CaptureScreenshot(Path.Combine(snapDir, $"f{i:D4}.png"));
        i++;
        bool timeUp = i >= maxFrames;
        bool faceDone = faceChangedAt >= 0 && i - faceChangedAt >= afterFace;
        if (walked >= maxBlocks) doneWalkingFrames++;
        bool stopped = doneWalkingFrames > 30;           // 걷기를 마친 뒤 30프레임 더 기록(정지·착지 확인)
        if (timeUp || faceDone || stopped) finish();
    }
    catch (Exception ex2) { events.Add("예외: " + ex2.GetType().Name + " " + ex2.Message); finish(); }
};
EditorApplication.update += cb;
return new { started = true, face0, speed, startFrame, captureFramerate = Time.captureFramerate };
