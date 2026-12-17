using System; using System.Collections.Generic; using System.Linq; using System.Reflection; using CUBE.World; using CUBE.WorldSelect; using UnityEngine;
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>(); var e = view.ActiveExplorer;
var world = (DetailWorld)e.GetType().GetField("_world", fl).GetValue(e);
object GW(string n) => world.GetType().GetField(n, fl).GetValue(world);
var torches = (Dictionary<Vector2Int, List<Vector3>>)GW("_torches");
var lantern = GW("_lantern") as Light; var tl = GW("_torchLights") as Light[];
var sun = RenderSettings.sun;
return new { frame = Time.frameCount, cutNull = world.Cutaway == null, blend = GW("_undergroundBlend"), ambient = RenderSettings.ambientLight.ToString("F3"), ambientMode = RenderSettings.ambientMode.ToString(), sun = sun == null ? "none" : $"{sun.name} int={sun.intensity:F3} rot={sun.transform.rotation.eulerAngles}", lantern = lantern == null ? "none" : $"en={lantern.enabled} int={lantern.intensity:F3} range={lantern.range}", torchChunks = torches.Count, torchTotal = torches.Values.Sum(l => l.Count), torchLights = tl == null ? -1 : tl.Count(l => l.enabled), torchLightInt = tl == null ? "" : string.Join(",", tl.Select(l => l.intensity.ToString("F2"))), nearestTorches = torches.Values.SelectMany(l => l).OrderBy(p => (p - e.Focus).sqrMagnitude).Take(3).Select(p => p.ToString("F1")).ToArray(), focus = e.Focus.ToString("F2") };
