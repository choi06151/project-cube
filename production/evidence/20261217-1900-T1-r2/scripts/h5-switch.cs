// T1 r2 H5 단면 강제 전환(검증 전용). 치환: __MODE__ = off | on. T0 r2 20-set.cs 와 같은 호출(off: world.Cutaway=null, explorer._cutaway 유지 / on: explorer._cutaway 를 world 에 복원).
// 같은 eval(=같은 프레임, 다음 Tick 이전) 안에서 설정 전후를 읽는다: valueChangedBySet, caveChangedAtSet, E(= 저장 서명 ≠ 재계산 서명 청크 수), 기록 행 인덱스.
using System;
using System.Collections.Generic;
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;
string MODE = "__MODE__";
var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>(); var e = view.ActiveExplorer;
var world = (DetailWorld)e.GetType().GetField("_world", fl).GetValue(e);
var sigs = (Dictionary<Vector2Int, int>)world.GetType().GetField("_signatures", fl).GetValue(world);
var signatureOf = world.GetType().GetMethod("SignatureOf", fl); var fCC = world.GetType().GetField("_caveChanged", fl);
var cutE = (CaveCutaway)e.GetType().GetField("_cutaway", fl).GetValue(e);
bool beforeNull = world.Cutaway == null; bool ccBefore = (bool)fCC.GetValue(world);
if (MODE == "off") world.Cutaway = null; else world.Cutaway = cutE;
bool afterNull = world.Cutaway == null;
int E = 0, n = 0; foreach (var kv in sigs) { n++; int re = (int)signatureOf.Invoke(world, new object[] { kv.Key }); if (kv.Value != re) E++; }
var rows = (List<string>)AppDomain.CurrentDomain.GetData("t1r2.h5rows");
return new { MODE, frame = Time.frameCount, rowIndexAtSet = rows == null ? -1 : rows.Count, beforeNull, afterNull, valueChangedBySet = beforeNull != afterNull, caveChangedBefore = ccBefore, caveChangedAtSet = (bool)fCC.GetValue(world), E, chunkCount = n, timeScale = Time.timeScale, explorerCutawayNull = cutE == null };
