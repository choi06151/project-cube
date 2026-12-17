// T1 r2 H5 기록 조회(검증 전용). 치환: status = status | dump, 0 시작 행, x 덤프 파일.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
var rows = (List<string>)AppDomain.CurrentDomain.GetData("t1r2.h5rows");
if (rows == null) return new { error = "no-hook" };
if ("status" == "status") { var st = (Func<int>)AppDomain.CurrentDomain.GetData("t1r2.h5stable"); return new { frame = Time.frameCount, rows = rows.Count, stableRun = st(), timeScale = Time.timeScale }; }
int from = int.Parse("0"); var sb = new StringBuilder("["); for (int i = from; i < rows.Count; i++) { if (i > from) sb.Append(','); sb.Append(rows[i]); } sb.Append(']');
File.WriteAllText("x", sb.ToString(), new UTF8Encoding(false));
return new { dumped = rows.Count - from, to = "x" };
