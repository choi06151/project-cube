// 화면의 나무 반투명 상태(읽기 전용): 주인공에서 가까운 나무 그룹들의 알파와 잎 수.
using UnityEngine;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var f = Object.FindFirstObjectByType<CUBE.WorldSelect.MeadowBillboardField>(); var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var trees = (System.Collections.IList)f.GetType().GetField("_trees", bf).GetValue(f); var s = "";
var hero = CUBE.WorldSelect.MeadowBillboardField.HeroChest ?? Vector3.zero;
foreach (var t in trees) { var g = (CUBE.WorldSelect.TreeFadeGroup)t; var mesh = (MeshRenderer)g.GetType().GetField("_mesh", bf).GetValue(g); if (mesh == null) continue; float d = Vector3.Distance(mesh.bounds.center, hero); if (d > 12f) continue; int leaves = ((System.Collections.IList)g.GetType().GetField("_leaves", bf).GetValue(g)).Count; s += $"d={d:F1} alpha={g.Alpha:F2} leaves={leaves}; "; }
return s;
