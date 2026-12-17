// T0 r2: 측정 구동기 상태 조회(40-h7-run.cs 가 남긴 함수 호출)
using System;
var f = AppDomain.CurrentDomain.GetData("t0r2.h7done") as Func<string>;
return f == null ? "no-run" : f();
