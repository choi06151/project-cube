# 새 컴퓨터에서 같은 환경 만들기

저장소: `https://github.com/choi06151/project-cube` (비공개, `main`). 기준일 2026-12-08, Windows 11.
Git에는 규칙·스킬·코드·문서가 들어 있고, **플러그인 활성화·MCP 연결·계정 연동은 들어 있지 않다.** 아래를 순서대로 한다.

## 0. 체크리스트 (git 받기 외에 할 일)
**필수** — 이것만 하면 개발을 이어갈 수 있다.
- [ ] Git, GitHub CLI 설치와 `gh auth login` (§1, §2)
- [ ] Unity **6000.3.22f1** 설치, Unity 계정 로그인·라이선스 활성화 (§1, §4)
- [ ] Claude Code 설치·로그인 (§1)
- [ ] 플러그인 2개 설치 (§3)
- [ ] Unity CLI 설치와 `unity-editor-mcp` 등록 (§5)
- [ ] 동작 확인: `verify.ps1 -Batch` 92개 통과 (§7)

**해당 작업을 할 때만**
- [ ] 도트 작업: Aseprite(유료) 설치 + `/pixel-setup` (§3)
- [ ] `pixelcore`/`pixelfx`: Node.js (§1)
- [ ] Notion 정리: claude.ai Notion 커넥터 연결 (§6)
- [ ] 유료 생성·효과음 MCP 재등록, Chickxel (§6)

**따라오지 않는 것**: Claude Code 대화 기록과 메모리, MCP 등록·API 키, Unity `Library/`.
메모리 내용은 `docs/harness/director-notes.md`에 옮겨 뒀고, 이어서 할 일은 `production/state.md` 맨 위에 있다.
집에서 새 세션의 첫 말 예: "`production/state.md`의 '지금 상태' 읽고 이어서 해줘".

## 1. 설치할 프로그램
| 항목 | 기준 | 확인 |
|---|---|---|
| Git | 2.4x 이상 | `git --version` |
| GitHub CLI | 로그인 필요(비공개 저장소) | `gh auth login`, `gh auth status` |
| Unity Hub + Unity | **6000.3.22f1** 정확히 같은 버전 (`ProjectSettings/ProjectVersion.txt`) | 모듈은 Windows Build Support 정도면 충분 |
| Windows PowerShell | 5.1 (`tools\verify.ps1`이 요구) | `$PSVersionTable.PSVersion` |
| Claude Code | 최신 | `claude --version` |
| Node.js | `pixelcore`/`pixelfx` 스킬, **A2 검증 하네스(`tools\check-a2.ps1`, Node 20+ 권장)**. 해시 교차 검증은 `dotnet` SDK 가 있을 때만(없으면 미검증 2) | `node -v`, `dotnet --version` |

`bash.exe`가 WSL 스텁이어도 괜찮다(하네스는 Bash에 의존하지 않는다).

## 2. 저장소 가져오기
```powershell
cd C:\Users\<사용자>\Desktop\Projects
gh repo clone choi06151/project-cube UnityPluginTest
cd UnityPluginTest
```
- 폴더 이름은 자유지만 `AGENTS.md`의 경로(`C:\Users\choi0\...`)는 문서 속 예시일 뿐이다. 스크립트는 저장소 기준 상대 경로로 동작한다.
- `.ps1`은 UTF-8 BOM이어야 한다. 편집기가 BOM을 지우지 않게 주의한다(`.gitattributes`는 `.ps1`을 CRLF로 둔다).

## 3. Claude Code 플러그인 (프로젝트에 포함되지 않음)
`CLAUDE.md`가 쓰는 플러그인 두 개와 출처:

| 플러그인 | 마켓플레이스 | GitHub |
|---|---|---|
| `unity@unity-agent-plugin` | `unity-agent-plugin` | `Unity-Technologies/unity-agent-plugin` |
| `pixel-plugin@pixel-plugin` | `pixel-plugin` | `willibrandon/pixel-plugin` |

Claude Code 안에서(프로젝트 폴더에서 `claude` 실행):
```
/plugin marketplace add Unity-Technologies/unity-agent-plugin
/plugin marketplace add willibrandon/pixel-plugin
/plugin install unity@unity-agent-plugin
/plugin install pixel-plugin@pixel-plugin
```
설치하면 `.claude/settings.local.json`(Git 제외 파일)에 아래가 생긴다. 직접 만들어도 된다:
```json
{ "enabledPlugins": { "unity@unity-agent-plugin": true, "pixel-plugin@pixel-plugin": true } }
```
- `pixel-plugin`은 Aseprite와 `pixel-mcp` 서버가 필요하다. `/pixel-setup`으로 설정·확인한다.
- Unity 작업은 `unity:using-unity` 스킬을 먼저 읽는다(`CLAUDE.md`).
- 프로젝트 스킬 `pixelcore`·`pixelfx`는 `.claude/skills/`에 이미 들어 있어 설치가 필요 없다(출처와 버전: `skills-lock.json`).

## 4. Unity 열기
1. Unity Hub → Add → 클론한 폴더 → 버전 6000.3.22f1로 연다.
2. 첫 실행은 `Library/`를 처음부터 만들어 오래 걸린다(Git에 없음, 정상).
3. 패키지는 `Packages/manifest.json` 기준으로 자동 설치된다(`com.unity.pipeline` 1.0.1, URP 17.3.0, Test Framework 1.6.0, 2D Aseprite Importer 3.0.2 등).
4. 콘솔에 **`Animmal/Vertical Fog` 셰이더 오류**가 나오면 기존 KUBIKOS 애셋의 알려진 문제다(이번 프로젝트 코드 때문이 아님).
5. 게임 씬은 `Assets/01.Scenes/WorldSelectScene.unity`(시험 씬: `PlayerTestScene`, `DioramaTestScene`). 장면을 다시 만들려면 메뉴 `CUBE > Build WorldSelectScene`.
6. Game 뷰 해상도를 가로(예: 1920×1080)로 맞춘다. 게임은 가로형이다(PRD 개요).
7. 3D 큐브는 `Renderer3D_HD2D` 렌더러로 그려진다(프로젝트 기본은 2D 렌더러). 씬 빌더가 번호를 찾아 쓴다.

## 5. Unity MCP (`unity-editor-mcp`) 연결
플러그인만으로는 연결되지 않는다. **Unity CLI를 설치하고 MCP 서버를 사용자 설정에 직접 등록해야 한다**(저장소에 설정 파일 없음).
```powershell
irm https://unity.com/install.ps1 | iex      # Unity CLI 설치 (기존 PC: 1.0.0-beta.5, %LOCALAPPDATA%\Unity\bin\unity.exe)
# 새 PowerShell 창에서
unity --version
claude mcp add --scope user unity-editor-mcp -- "$env:LOCALAPPDATA\Unity\bin\unity.exe" mcp
```
- 에디터 쪽 `com.unity.pipeline` 패키지는 `Packages/manifest.json`에 있어 자동 설치된다.
- 도구 이름은 컴퓨터·세션마다 다를 수 있으니 **실행 시 도구 목록을 조회한다.**
- 연결 확인은 `list_instances`의 `projectPath`가 클론한 폴더와 같은지 본다(다른 Unity가 열려 있으면 다른 값이 나온다).
- 로컬 HTTP(7800)는 인증이 필요하다(401). 토큰을 찾아다니지 않는다.
- 상세 절차: `docs/harness/verification.md` "MCP 확인 절차", `CLAUDE.md`.

## 6. 계정 단위 연동 (컴퓨터가 아니라 로그인한 계정을 따라간다)
claude.ai 커넥터(Notion 등)와 유료 생성 서비스 MCP(PixelLab, ElevenLabs, Meshy)는 **계정·키 설정**이다. Git에 넣지 않는다.
- Notion: claude.ai 커넥터 설정에서 연결·인증. 안 되면 `AGENTS.md` §3.2에 따라 "Notion 미반영 + 원인"을 기록한다.
- 유료 생성(Meshy, PixelLab, ElevenLabs)은 `production/state.md`의 "승인된 비용"이 있을 때만 쓴다. API 키는 환경 변수·로컬 설정에 두고 문서·로그에 복사하지 않는다.
- GitHub 푸시는 사용자가 요청할 때만 한다(`AGENTS.md` §6).

기존 PC에 등록돼 있던 MCP(필요할 때 다시 등록. `<...>`는 각 서비스 계정 페이지에서 발급받아 넣는다):
```powershell
# ElevenLabs (효과음·음성) — uv 필요: winget install astral-sh.uv
claude mcp add elevenlabs --scope user --env ELEVENLABS_API_KEY=<키> -- uvx elevenlabs-mcp
# PixelLab — 프로젝트 폴더에서 실행(이 프로젝트에만 등록)
claude mcp add pixellab https://api.pixellab.ai/mcp --transport http --header "Authorization: Bearer <토큰>"
```

Chickxel(도트 에디터, 기존 PC 버전 1.14.168). 기존 PC에서도 Claude Code에는 **미등록**이다.
1. 앱 설치(설치 파일 받는 곳은 기록이 없다). 기본 위치 `%LOCALAPPDATA%\Programs\Chickxel\Chickxel.exe`.
2. 앱을 켜고 환경 설정 > AI 상태 > "외부 AI 연결 허용".
3. 프로젝트 폴더의 PowerShell에서 등록한 뒤 Claude Code 새 세션:
   `claude mcp add --scope local chickxel -- "$env:LOCALAPPDATA\Programs\Chickxel\Chickxel.exe" --mcp`
- 직접 그리기 도구는 앱만 켜져 있으면 되고, AI 생성(`generate_pixel_art`)은 Codex 사용량을 쓰므로 먼저 승인받는다.
- 이어서 할 아트 작업: `production/todo-player-art-after-merge.md`.

## 7. 동작 확인 (순서대로)
```powershell
# 1) Unity를 열지 않는 빠른 점검 — 프로젝트·에디터 설치 경로를 본다
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1

# 2) 하네스 자체 점검 (Unity 불필요, 종료 코드 0 기대)
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -SelfTest judge

# 3) EditMode 테스트 (수 분, 에디터가 열려 있어도 복사본으로 실행)
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch
```
기대: 3번이 **92개 테스트 전부 통과, 종료 코드 0**(2026-12-08, 커밋 `180c6c7` 기준). 필수 케이스 목록은 `tools\required-tests.txt`.
- 에디터 설치 경로를 못 찾으면 `verify.ps1`이 `editor-install`을 FAIL로 표시한다. 스크립트는 `C:\Program Files\Unity\Hub\Editor\6000.3.22f1\Editor\Unity.exe`와 `%LOCALAPPDATA%\Programs\Unity\Hub\Editor\6000.3.22f1\Editor\Unity.exe` 두 곳을 찾는다. 다른 위치에 설치했다면 `tools\verify.ps1` 77~78행을 확인한다.
- 배치 캐시는 `%LOCALAPPDATA%\cube-batch\`(컴퓨터마다 새로 생김). `-Batch`는 한 번에 하나만 돌린다.
- PASS 이외의 상태(`FAIL`, `NOT_RUN`, `NOT_CONNECTED`, `NO_TESTS`, `INCOMPLETE`)는 성공이 아니다.

## 8. 알려진 차이·주의
- **`Assets/Assets/` 중첩 폴더**(`ArtRef`, `KUBIKOS - World`, `PixelPipeline`)는 아직 정리 결정 전이다. 코드는 옛 경로(`Assets/PixelPipeline/...`)를 하드코딩해서, 그대로면 HD2D 시안 재생성이 실패하고 PixelPipeline 가져오기가 새 `Assets/PixelPipeline/` 폴더를 따로 만든다.
- 기준선 해시(`production/evidence/baseline-2026-12-08-hashes.txt`)는 최초 구축 시점 값이다. `ProjectSettings.asset`·`EditorBuildSettings.asset`·`UniversalRP.asset`은 이후 달라졌다(`production/state.md` "설정 파일 주의").
- `Library`, `Temp`, `Logs`, `UserSettings`, `*.csproj`, `*.sln`은 Git에 없고 Unity가 다시 만든다.
- `PixelPipelineInbox/{Fx,Parallax}/<이름>/.ready`는 에디터가 감시해 소비·삭제한다. 검증에는 별도 이름의 복사본만 넣는다(`AGENTS.md` §7).
