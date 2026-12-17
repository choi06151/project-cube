// T0 r2: 측정 훅 전부 해제(재생 모드를 다시 시작해도 정적 이벤트 구독이 남아 NullReference 를 반복해서 낸다)
using System; using UnityEngine; using UnityEngine.Rendering;
int n = 0;
if (AppDomain.CurrentDomain.GetData("t0r2.camhook") is UnityEngine.Events.UnityAction a) { Application.onBeforeRender -= a; n++; }
if (AppDomain.CurrentDomain.GetData("t0r2.h7hook") is UnityEngine.Events.UnityAction b) { Application.onBeforeRender -= b; n++; }
if (AppDomain.CurrentDomain.GetData("t0r2.pinhook") is Action<ScriptableRenderContext, Camera> c) { RenderPipelineManager.beginCameraRendering -= c; n++; }
foreach (var k in new[] { "t0r2.camhook", "t0r2.h7hook", "t0r2.pinhook", "t0r2.pin", "t0r2.camrows", "t0r2.h7done" }) AppDomain.CurrentDomain.SetData(k, null);
Time.timeScale = 1f;
return new { removed = n };
