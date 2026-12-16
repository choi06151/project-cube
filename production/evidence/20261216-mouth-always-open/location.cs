using System.Reflection;
using CUBE.WorldSelect;
using UnityEngine;
var w=UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();var e=w.ActiveExplorer;
return new{seed=w.Run.Seed,slot=e.StandingSlotId,normal=e.FaceUpVector.ToString("R"),focus=e.Focus.ToString("R"),rotation=e.ViewRotation.ToString("R"),fields=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Where(w.GetType().GetFields(BindingFlags.Instance|BindingFlags.NonPublic),f=>f.Name.Contains("seed")||f.Name.Contains("Seed")),f=>f.Name+"="+f.GetValue(w)))};
