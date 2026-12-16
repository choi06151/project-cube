using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
// MODE: setup | off | on | read   (첫 줄 아래 한 줄만 바꿔서 실행한다)
string MODE = "__MODE__";
string OUT = "__OUT__";
var w = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = w.ActiveExplorer;
var fl = BindingFlags.NonPublic | BindingFlags.Instance;
object GetE(string n) => e.GetType().GetField(n, fl).GetValue(e);
var world = (DetailWorld)GetE("_world");
var surface = (DetailSurface)GetE("_surface");
object GetW(string n) => world.GetType().GetField(n, fl).GetValue(world);

if (MODE == "setup")
{
    void Set(string name, object val) => e.GetType().GetField(name, fl).SetValue(e, val);
    Set("_u", 731.5f); Set("_v", 1762.5f); Set("_feet", 2326); Set("_shownFeet", 2326f);
    e.OverrideViewHalfHeight(6.4f);
    e.GetType().GetMethod("TeleportMotor", fl).Invoke(e, new object[] { true });
    e.GetType().GetMethod("Place", fl).Invoke(e, null);
}
else if (MODE == "off")
{
    world.Cutaway = null; // explorer._cutaway 는 그대로 두어 explorer 가 되살리지 않게 한다
}
else if (MODE == "on")
{
    world.Cutaway = (CaveCutaway)GetE("_cutaway");
}

float u = (float)GetE("_u"), v = (float)GetE("_v"); int feet = (int)GetE("_feet");
var sb = new StringBuilder();
string F(float x) => x.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
string V3(Vector3 p) => $"[{F(p.x)},{F(p.y)},{F(p.z)}]";
sb.Append("{");
sb.Append($"\"mode\":\"{MODE}\",\"frame\":{Time.frameCount},\"seed\":{w.Run.Seed},\"slot\":{e.StandingSlotId},\"faceUp\":{V3(e.FaceUpVector)},");
sb.Append($"\"u\":{F(u)},\"v\":{F(v)},\"feet\":{feet},\"covered\":{(((bool)GetE("_covered")) ? "true" : "false")},\"inCave\":{(e.InCave ? "true" : "false")},");
sb.Append($"\"worldCutawayNull\":{(world.Cutaway == null ? "true" : "false")},\"explorerCutawayNull\":{(GetE("_cutaway") == null ? "true" : "false")},");
sb.Append($"\"collisionMode\":{(((bool)GetW("_collisionMode")) ? "true" : "false")},\"gridReference\":{(int)GetW("_gridReference")},");
var cam = Camera.main;
sb.Append($"\"camPos\":{V3(cam.transform.position)},\"camRot\":[{F(cam.transform.rotation.x)},{F(cam.transform.rotation.y)},{F(cam.transform.rotation.z)},{F(cam.transform.rotation.w)}],\"camOrtho\":{(cam.orthographic ? "true" : "false")},\"camSize\":{F(cam.orthographic ? cam.orthographicSize : cam.fieldOfView)},\"screen\":[{Screen.width},{Screen.height}],");
sb.Append($"\"focus\":{V3(e.Focus)},");
// 샘플: 발 주변 5x5 열(간격 4), 각 열의 윗면 높이에서 화면 좌표와 정규 좌표
sb.Append("\"samples\":[");
bool first = true;
for (int du = -8; du <= 8; du += 4)
for (int dv = -8; dv <= 8; dv += 4)
{
    float su = Mathf.Floor(u) + du + 0.5f, sv = Mathf.Floor(v) + dv + 0.5f;
    int h = surface.HeightAt(Mathf.FloorToInt(su), Mathf.FloorToInt(sv));
    if (!first) sb.Append(",");
    first = false;
    sb.Append($"{{\"id\":\"c{du}_{dv}\",\"u\":{F(su)},\"v\":{F(sv)},\"h\":{h},\"screen\":{V3(world.ToPosition(su, h, sv))},\"screenH1\":{V3(world.ToPosition(su, h + 1, sv))},\"canonical\":{V3(world.ToCanonical(su, h, sv))},\"sunk\":{surface.SunkDepthAt(Mathf.FloorToInt(su), Mathf.FloorToInt(sv))}}}");
}
sb.Append("],");
sb.Append($"\"feetScreen\":{V3(world.ToPosition(u, feet, v))},\"feetCanonical\":{V3(world.ToCanonical(u, feet, v))},");
var sig = (System.Collections.IDictionary)GetW("_signatures");
var keys = sig.Keys.Cast<object>().Select(k => (k.ToString(), (int)sig[k])).OrderBy(t => t.Item1).ToList();
sb.Append($"\"chunkCount\":{keys.Count},\"signatures\":{{{string.Join(",", keys.Select(t => $"\"{t.Item1}\":{t.Item2}"))}}}");
sb.Append("}");
File.WriteAllText(OUT, sb.ToString(), new UTF8Encoding(false));
return new { MODE, frame = Time.frameCount, inCave = e.InCave, worldCutawayNull = world.Cutaway == null, chunks = keys.Count, OUT };
