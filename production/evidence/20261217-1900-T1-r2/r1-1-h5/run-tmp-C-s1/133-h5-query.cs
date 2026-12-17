// T1 r2 H5 기록 조회(검증 전용). 치환: dump = status | dump, 2252 시작 행, C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1900-T1-r2/r1-1-h5/raw-C-s1/OFF2-rows.json 덤프 파일.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
var rows = (List<string>)AppDomain.CurrentDomain.GetData("t1r2.h5rows");
if (rows == null) return new { error = "no-hook" };
if ("dump" == "status") { var st = (Func<int>)AppDomain.CurrentDomain.GetData("t1r2.h5stable"); return new { frame = Time.frameCount, rows = rows.Count, stableRun = st(), timeScale = Time.timeScale }; }
int from = int.Parse("2252"); var sb = new StringBuilder("["); for (int i = from; i < rows.Count; i++) { if (i > from) sb.Append(','); sb.Append(rows[i]); } sb.Append(']');
File.WriteAllText("C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1900-T1-r2/r1-1-h5/raw-C-s1/OFF2-rows.json", sb.ToString(), new UTF8Encoding(false));
return new { dumped = rows.Count - from, to = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1900-T1-r2/r1-1-h5/raw-C-s1/OFF2-rows.json" };
