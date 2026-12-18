// T2 2회차: (u,v) 열의 지면 높이와 덮임 여부. 치환: 720.5 1760.5. 읽기 전용.
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
var fl = BindingFlags.NonPublic | BindingFlags.Instance;
var e = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>().ActiveExplorer;
var surface = (DetailSurface)e.GetType().GetField("_surface", fl).GetValue(e);
int u = Mathf.FloorToInt(float.Parse("720.5", System.Globalization.CultureInfo.InvariantCulture)), v = Mathf.FloorToInt(float.Parse("1760.5", System.Globalization.CultureInfo.InvariantCulture));
int h = surface.HeightAt(u, v);
return new { u, v, height = h, covered = surface.IsCovered(u, h, v) };
