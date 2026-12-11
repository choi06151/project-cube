// 1) 기준 구도 재현: 시드 12345 지형 그대로, 윗면(+Y)에 초원을 배정해 슬롯 24 로 들어간다. Play 시작 직후(Overview) 실행하고 1~2초 기다린다.
// 이유: 54슬롯 군계 배정(state.md §51) 뒤로 시드 12345 윗면은 설원이다. 군계 후보 순서(초원<->설원)만 바꾼 배정을 이 세션에만 끼운다(게임 코드·규칙 변경 없음).
using System.Collections.Generic; using UnityEngine; using CUBE.World; using CUBE.WorldSelect;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
Time.timeScale = 1f;
var v = Object.FindFirstObjectByType<WorldSelectView>();
var t = typeof(WorldSelectView); var f = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
v.Run.TryResetSeed(12345);
t.GetMethod("ApplyNewSeed", f).Invoke(v, null);
var l = new List<BiomeKind>(BiomeMap.DefaultCandidates); (l[0], l[2]) = (l[2], l[0]);
var biomes = BiomeMap.ForSeed(12345, l);
var terrain = new TerrainField(12345, (int)(t.GetField("SlotCells", f | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public).GetValue(null)), biomes);
var buildings = SignatureBuildingPlan.ForTerrain(terrain, biomes);
t.GetField("_biomes", f).SetValue(v, biomes); t.GetField("_terrain", f).SetValue(v, terrain); t.GetField("_buildings", f).SetValue(v, buildings);
var tr = t.GetField("_terrainRenderer", f).GetValue(v);
tr.GetType().GetMethod("Build").Invoke(tr, new object[]{terrain, biomes, buildings});
t.GetMethod("EnterSlot", f).Invoke(v, new object[]{24, Vector3.up});
return "faces=" + string.Join(",", biomes.FaceBiomes) + " mode=" + v.Mode;
