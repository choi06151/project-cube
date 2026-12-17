using System.Reflection;
using CUBE.WorldSelect;
using UnityEngine;
var w=UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var f=BindingFlags.Instance|BindingFlags.NonPublic;
w.Run.NewGame(1900592945);
w.GetType().GetMethod("ApplyNewSeed",f).Invoke(w,new object[]{false});
w.GetType().GetMethod("EnterSlot",f).Invoke(w,new object[]{6,new Vector3(0,0,-1)});
return new{mode=w.Mode.ToString(),seed=w.Run.Seed};
