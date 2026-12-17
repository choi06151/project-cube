# A-K2 중단 기록
2026-12-17 15:13, 기준점 A 의 충돌 세션 K2 가 강제 수집 3회 뒤 중단됐다. 원인: `run-baseline.ps1` 의 `Log` 가 `Add-Content` 로 로그 파일에 쓰는 순간
Desktop 클라우드 업로드(`Desktop\.tmp.driveupload`)가 같은 파일을 잡고 있어 IOException → `$ErrorActionPreference='Stop'` 로 세션 종료(exit 1). 게임·수집기 결함이 아니다.
수정: `Log`·JSON 저장을 잠김 재시도(40회×250ms)로 바꿨다(수집기 `.cs` 는 변경 없음, SHA-256 동일). 이 폴더의 부분 기록은 판정에 쓰지 않고 보존만 한다. A-K2 는 같은 이름으로 처음부터 다시 실행했다.
