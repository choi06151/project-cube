// T1 r2 H5 관찰 훅 제거(검증 전용). Play 를 끝내도 도메인이 다시 로드되지 않으므로 훅을 명시적으로 떼고 프로파일러 기록기를 해제한다.
using System;
using Unity.Profiling;
using UnityEngine;
bool removed = false;
if (AppDomain.CurrentDomain.GetData("t1r2.h5hook") is UnityEngine.Events.UnityAction old) { Application.onBeforeRender -= old; removed = true; }
if (AppDomain.CurrentDomain.GetData("t1r2.h5rec") is ProfilerRecorder[] rec) { foreach (var r in rec) r.Dispose(); }
AppDomain.CurrentDomain.SetData("t1r2.h5hook", null); AppDomain.CurrentDomain.SetData("t1r2.h5rec", null); AppDomain.CurrentDomain.SetData("t1r2.h5rows", null); AppDomain.CurrentDomain.SetData("t1r2.h5stable", null);
return new { removed, playing = Application.isPlaying };
