using System;
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
var e=UnityEngine.Object.FindFirstObjectByType<WorldSelectView>().ActiveExplorer;
var fl=BindingFlags.NonPublic|BindingFlags.Instance;
object Get(string n)=>e.GetType().GetField(n,fl).GetValue(e);
var s=(DetailSurface)Get("_surface");
float u0=(float)Get("_u"),v0=(float)Get("_v"); int f0=(int)Get("_feet");
var found=new System.Collections.Generic.List<object>();
for(int du=-30;du<=30;du++)for(int dv=-30;dv<=30;dv++)for(int dy=-14;dy<=1;dy++){
 int x=(int)u0+du,z=(int)v0+dv,y=f0+dy;
 if(!s.IsSolid(new Int3(x,y,z))&&!s.IsSolid(new Int3(x,y+1,z))&&s.IsSolid(new Int3(x,y-1,z))&&s.IsCovered(x,y,z)){
  found.Add(new{x,y,z,d=du*du+dv*dv+dy*dy});
 }}
found.Sort((a,b)=>((int)a.GetType().GetProperty("d").GetValue(a)).CompareTo((int)b.GetType().GetProperty("d").GetValue(b)));
return new{u0,v0,f0,count=found.Count,first=found.GetRange(0,Math.Min(12,found.Count))};
