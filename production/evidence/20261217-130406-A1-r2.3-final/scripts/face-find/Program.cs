using System; using System.IO; using System.Linq; using System.Text.Json; using System.Collections.Generic; using CUBE.World;
class P { static void Main(string[] a){
 int seed=1900592945; var pts=JsonDocument.Parse(File.ReadAllText(a[0])).RootElement.EnumerateArray().Select(e=>(u:e.GetProperty("u").GetInt32(),v:e.GetProperty("v").GetInt32(),h:e.GetProperty("surfaceH").GetInt32(),s:e.GetProperty("sunk").GetInt32())).ToArray();
 var variants=new Dictionary<string,(CubePlacement pl,BiomeMap bm)>();
 var l1=RunLayout.ForSeed(seed); variants["scrambled(ForSeed.Start)"]=(l1.Start,l1.Biomes);
 var l2=RunLayout.CompletedForSeed(seed); variants["completed(initial)"]=(l2.Start,l2.Biomes);
 foreach(var kv in variants){ var terrain=new TerrainField(seed,SlotScale.DefaultSlotCells,kv.Value.bm);
  for(int f=0;f<FaceSlots.FaceCount;f++){ var n=FaceSlots.Normal(f); var surf=new DetailSurface(terrain,kv.Value.pl,n,DetailWorld_Refine);
   int mh=0,ms=0; foreach(var p in pts){ if(surf.HeightAt(p.u,p.v)==p.h) mh++; if(surf.SunkDepthAt(p.u,p.v)==p.s) ms++; }
   Console.WriteLine($"{kv.Key} face={f} normal={n} heightMatch={mh}/{pts.Length} sunkMatch={ms}/{pts.Length} width={surf.Width}"); } }
}
 const int DetailWorld_Refine=SlotScale.DetailRefine; }
