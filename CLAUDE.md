@AGENTS.md

# Claude Code 전용 차이

공통 규칙은 위 `AGENTS.md`가 전부다. 여기에는 Claude Code에서만 다른 점만 적는다.

## 스킬 (프로젝트 `.claude/skills/`, 기존 것 보존)
- `pixelcore`: 캐릭터·소품 시안과 픽셀 프리뷰 (Node/WebGL2 엔진).
- `pixelfx`: 픽셀 VFX 생성 → `PixelPipelineInbox`로 내보내 임포트.
- 플러그인(`.claude/settings.local.json`): `unity@unity-agent-plugin`, `pixel-plugin@pixel-plugin`.
  Unity 작업은 `unity:using-unity` 스킬을 먼저 읽는다.
- 외부 템플릿(Claude Code Game Studios)의 스킬·훅은 **설치하지 않았다.** 이유: `docs/harness/ccgs-adoption.md`.

## Unity MCP (`unity-editor-mcp`) 사용 시 주의
- 도구 노출·인스턴스 연결·실제 검증 성공을 구분한다(`docs/harness/verification.md` "MCP 확인 절차"). 아래는 **2026-12-08 관찰값**이며 세션마다 도구 목록을 조회해 재확인한다.
- 먼저 `list_instances`로 `projectPath`가 이 프로젝트 루트와 **같은지** 확인한다(다른 Unity가 동시에 열려 있을 수 있다). 같으면 `verify.ps1 -McpProjectPath <그 값>`으로 기록한다.
- (관찰) MCP 도구 이름이 겹쳤다: `run`은 **빌드 실행**, `get`은 **AnimationClip 읽기**, `status`는 **빌드 상태**.
  콘솔 조회는 `batch`로 `{"command":"console get","params":{"tail":20}}`, `console status`를 호출한다.
- (관찰) `test run`/`test list`는 `batch`에서 제외되고 전용 도구도 노출되지 않았다. 노출되지 않으면 **테스트 실행은 `tools\verify.ps1 -Batch`를 쓴다.** 노출되더라도 ③ 증거는 종료 코드·XML이다.
- 로컬 HTTP(7800)는 인증이 필요하다(401). 토큰을 찾으러 다니지 않는다.
- 캡처: `game_view`(`output-path`를 `production/evidence/...`로, `source: camera`), `scene_view`, `editor_window`.
  캡처 파일은 `Read`로 열어서 눈으로 확인한 뒤 완료로 친다.

## 권한·훅 차이
- `.claude/settings.json`: `tools\verify.ps1` 실행만 허용 목록에 둔다. 훅은 쓰지 않는다.
- 이번 하네스는 Bash/Python/Git에 의존하지 않는다(PowerShell 5.1만 필요). `bash.exe`는 WSL 스텁이라 쓰지 않는다.
  Bash 도구(Git Bash)로 `.ps1`을 부를 땐 `powershell -NoProfile -ExecutionPolicy Bypass -File ...`.
- 서브 에이전트는 사용 가능하면 독립 리뷰·아트 후보·QA에만 쓴다. 불가하면 같은 절차를 순차로 수행한다.
