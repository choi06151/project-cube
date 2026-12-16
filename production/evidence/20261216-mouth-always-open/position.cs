using System.Reflection;
using CUBE.WorldSelect;
using UnityEngine;
var w=UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();var e=w.ActiveExplorer;
var f=BindingFlags.Instance|BindingFlags.NonPublic;
void Set(string name,object val)=>e.GetType().GetField(name,f).SetValue(e,val);
Set("_u",732.634644f);Set("_v",1762.51733f);Set("_feet",2326);Set("_shownFeet",2326f);
e.OverrideViewHalfHeight(6.4f);
e.GetType().GetMethod("TeleportMotor",f).Invoke(e,new object[]{true});
e.GetType().GetMethod("Place",f).Invoke(e,null);
return new{w.Mode,e.InCave,focus=e.Focus.ToString("R")};

