// T2 2회차: 게임 뷰 정지 캡처 한 장. 치환: __PATH__ = 저장 경로(PNG). 파일은 프레임 끝에 쓰인다.
using UnityEngine;
ScreenCapture.CaptureScreenshot("__PATH__");
return new { requested = "__PATH__", frame = Time.frameCount };
