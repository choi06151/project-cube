using System;
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
var e=UnityEngine.Object.FindFirstObjectByType<WorldSelectView>().ActiveExplorer;
var flags=BindingFlags.NonPublic|BindingFlags.Instance;
object Get(string n)=>e.GetType().GetField(n,flags).GetValue(e);
var s=(DetailSurface)Get("_surface");
var w=(DetailWorld)Get("_world");
float u=(float)Get("_u"),v=(float)Get("_v"); int feet=(int)Get("_feet");
var rows=new System.Collections.Generic.List<object>();
for(int du=-24;du<=24;du+=4)for(int dv=-24;dv<=24;dv+=4){int x=(int)u+du,z=(int)v+dv; if(!s.IsSolid(new Int3(x,feet+1,z))) rows.Add(new{x,z,top=s.HeightAt(x,z),dist=s.MouthDistanceSquared(x,z),near=w.GetType().GetMethod("ReadsCaveVoxels",flags).Invoke(w,new object[]{x/DetailWorld.ChunkColumns,z/DetailWorld.ChunkColumns})});}
return new{u,v,feet,e.InCave,dist=s.MouthDistanceSquared((int)u,(int)v),rows};
