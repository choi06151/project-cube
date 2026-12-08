# AGENTS.md — Project CUBE 공통 진입점

모든 모델(Claude, Codex 등)이 먼저 읽는 파일이다. 규칙은 **여기에만** 둔다.
`CLAUDE.md`는 이 파일을 참조하고 Claude 전용 차이만 적는다.

## 1. 프로젝트
- 위치: `C:\Users\choi0\Desktop\Projects\UnityPluginTest` (Windows, PowerShell)
- Unity 6000.3.22f1, URP(2D Renderer 에셋 사용), Unity Test Framework 1.6.0, 2D Aseprite Importer 3.0.2.
- 사용자는 **게임 디렉터**: 게임 규칙, 아트 방향, 비용·범위를 결정한다.
- Git 사용(2026-12-08 시작): 원격 `https://github.com/choi06151/project-cube`(비공개), 브랜치 `main`. `.gitignore`·`.gitattributes` 설정됨.
  푸시는 §6에 따라 사용자 결정이다(요청 없이 푸시하지 않는다). 그래도 지우거나 덮어쓰기 전에 대상을 확인한다.
  변경 전 기준선 해시: `production/evidence/baseline-2026-12-08-hashes.txt`.

## 2. 먼저 읽을 것 (순서대로)
1. `production/state.md` — 현재 작업, 마지막 통과 검사, 다음 명령. **재개의 출발점.**
2. `docs/PRD-prototype.md` — 확정/미정 게임 기준.
3. `docs/harness/verification.md` — 검증 명령과 상태 해석.
4. 코드 구조를 건드릴 때: `docs/architecture.md`(어셈블리·의존 방향·새 기능 둘 곳).
5. 필요할 때만: `docs/harness/art-pipeline.md`(아트·Meshy), `docs/harness/ccgs-adoption.md`(외부 템플릿 결정),
   `docs/harness/setup-new-machine.md`(새 컴퓨터 환경 구성).

## 3. 작업 순서
기획 정리 → 작업 분해 → (계산 작업은 테스트 먼저) → 구현 → QA → 수정 → 결과 보고.

### 3.0 작업 종류별 방식 (게임 디렉터 결정 2026-12-08)
- **계산 작업 = TDD**: 규칙·데이터 계산처럼 옳고 그름이 숫자로 떨어지고 엔진 화면과 무관한 것(시드 지형 생성·결정성, 슬롯 분할·합성,
  층 회전·복원, 경계 연속성, 시작 빛 좌표 고정 등). 테스트를 먼저 쓰고 FAIL을 확인한 뒤 구현한다. §5의 1항이 적용된다.
- **그 외 모든 개발 = 시각 확인**: 화면·연출·감각(렌더링, 카메라, 모서리 이동 감각, 큐브 외관, 조명, 이펙트, UI, 입력 느낌 등).
  테스트를 먼저 쓰지 않고, 만든 뒤 **실제 화면 캡처나 플레이로 보면서 디버깅**한다. §5의 4항(캡처를 열어 확인)이 이 작업의 완료 증거다.
- 구분이 애매하면: 정답이 숫자로 정해지면 계산, "보기 좋은가·편한가"로 판단하면 시각이다. 한 작업에 둘이 섞이면 계산 부분만 TDD로 분리한다.
- 아직 규칙이 정해지지 않은 계산(군계 경계 반응, 통로 알고리즘 등)은 디렉터가 규칙을 정한 뒤에 테스트를 쓴다.
- 시각 작업이어도 §5의 2·3·5·6항(`verify.ps1 -Batch`에 새 FAIL 없음, 콘솔 오류 없음, `state.md` 갱신, 미검증 보고)은 그대로 적용한다.
- 작은 작업 하나를 끝까지(테스트 통과 + 증거 + `production/state.md` 갱신) 돌린 뒤 다음으로 간다.
- 하네스(검증·문서)는 게임 런타임과 분리한다. 게임 코드가 `tools/`나 AI 도구에 의존하면 안 된다.
- 같은 Unity 장면·프리팹·ProjectSettings는 **한 번에 한 작업자만** 쓴다. 서브 에이전트를 못 쓰면 순차 실행한다.
- 서브 에이전트 위임은 독립 리뷰, 아트 후보 제작, 재현 가능한 QA처럼 분리 이득이 있을 때만.

### 3.1 C# 코드 컨벤션 (Microsoft C# Coding Conventions 준수)
기준: Microsoft "C# Coding Conventions"와 ".NET Framework Design Guidelines" 이름 규칙. 새 코드와 수정한 코드에 적용한다.
- 이름: 타입·메서드·프로퍼티·이벤트·public 필드·네임스페이스는 `PascalCase`, 지역 변수·매개변수는 `camelCase`,
  인터페이스는 `I` 접두사, private/internal 필드는 `_camelCase`, 상수는 `PascalCase`. 약어는 두 글자 초과면 `Xml`처럼 Pascal 처리.
- 서식: 들여쓰기 공백 4칸, Allman 중괄호(여는 괄호는 새 줄), 한 줄에 문장 하나, `using`은 파일 맨 위에 두고 정렬한다.
- 타입 선언: 접근 제한자를 항상 명시한다. 형식이 명백할 때만 `var`를 쓴다. 타입 이름이 `new`로 드러나면 target-typed `new()` 허용.
  언어 키워드(`string`, `int`)를 `String`, `Int32` 대신 쓴다. 문자열 합치기는 보간(`$""`)을 쓴다.
- 구조: 파일 하나에 최상위 타입 하나, 파일 이름 = 타입 이름. 네임스페이스는 폴더 구조와 맞춘다(`CUBE.<영역>`).
  예외 처리는 구체적인 예외만 잡고, 빈 `catch`를 쓰지 않는다. 주석은 "왜"만 쓰고, 공개 API에는 XML 문서 주석(`///`)을 단다.
- Unity 관례: 인스펙터에 노출하는 필드는 `[SerializeField] private`를 쓴다(public 필드 금지). `MonoBehaviour`에 의존하지 않는
  순수 로직은 일반 클래스로 분리해 EditMode 테스트가 가능하게 한다. `Update`에서 할당·`Find*`·LINQ 호출을 피한다.
- 확인: `.editorconfig`가 있으면 따른다. 없으면 이 절이 기준이다. 컨벤션 위반은 리뷰에서 수정 대상이며, 기존 파일은 건드릴 때만 맞춘다.

### 3.2 기능별 Notion 현황 정리
기능(작업 분해의 한 단위, 예: T1)을 하나 끝낼 때마다 Notion에 현황 페이지를 만들거나 갱신한다. `production/state.md` 갱신 **다음에** 한다.
- 도구: claude.ai Notion 커넥터(`notion-create-pages`, `notion-update-page`). 도구 이름은 실행 시 조회한다. 미연결·미인증이면 건너뛰고
  "Notion 미반영 + 원인"을 `production/state.md`와 보고에 적는다(가짜로 완료 처리하지 않는다).
- 위치: 사용자가 정한 부모 페이지/데이터베이스가 있으면 거기에, 없으면 비공개 초안으로 만들고 링크를 보고한다. 링크는 `production/state.md`에 적는다.
- 한 기능당 한 페이지. 내용: ① 기능 이름·PRD 기준 번호 ② 상태(진행/완료/막힘) ③ 한 일 요약 ④ 검증 결과(`verify.ps1` 종료 코드와
  total/passed/failed 수치, FAIL→PASS 증거 폴더 경로) ⑤ 변경 파일 ⑥ 임시값(`PROVISIONAL`) 목록 ⑦ 미검증 항목과 재검증 방법
  ⑧ 사용자 결정 대기 항목 ⑨ 다음 작업.
- 게시 범위: 사용자 소유 워크스페이스의 페이지 작성·수정만 한다. 페이지를 외부에 공개(웹 공유)하거나 다른 사람에게 공유하는 것은 §6에 따라 사용자 결정이다.
- 기록하지 않는 것: API 키·토큰, 로컬 계정·이메일 같은 개인정보. 수치와 경로는 사실대로 쓰고 PASS 이외 상태를 성공으로 쓰지 않는다.

## 4. 검증 명령
```powershell
# 상태 점검 (빠름, Unity를 실행하지 않음)
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1
# Unity EditMode 테스트 (프로젝트 복사본에서 배치 실행, 수 분)
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch
# 하네스 자체 점검 (아래 세 모드의 의미)
#  judge: Unity 없이 XML 픽스처 21건으로 판정 로직만 검증 (정상·실패·0개·전부 skipped/inconclusive·일부 통과·깨진/누락 XML·비정상 종료·필수 케이스 누락·에디터/MCP 상태별 종료 코드). 0 기대
#  fail : 복사본에 Calc.Add = a-b 결함을 주입 → 실제 Unity 가 테스트를 FAIL 로 내고 verify 가 종료코드 1을 내는지 (실패 재현)
#  pass : 같은 테스트에 최소 수정 Calc.Add = a+b 를 주입 → 종료코드 0 (수정 후 통과). fail→pass 사이의 차이는 Calc.cs 한 줄뿐이다
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -SelfTest judge
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch -SelfTest fail
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch -SelfTest pass
```
**공유 배치 캐시(`%LOCALAPPDATA%\cube-batch\`)는 한 번에 하나의 `-Batch`만 쓴다(직렬). 동시에 두 개를 돌리지 않는다.**
상태: `PASS` / `FAIL` / `NOT_RUN` / `NOT_CONNECTED` / `NO_TESTS` / `INCOMPLETE`(일부만 통과·일부 skipped/inconclusive). **PASS 이외는 성공이 아니다.**
테스트 0개(`NO_TESTS`), 미연결(`NOT_CONNECTED`), 일부 미실행(`INCOMPLETE`)을 성공으로 보고하지 않는다. 수치(total/passed/failed/skipped/inconclusive)는 그대로 보고한다.
필수 케이스(`tools\required-tests.txt` 또는 `-Require`)가 누락·미통과면 다른 케이스가 모두 통과해도 `FAIL`이다.
종료 코드: 0 전부 PASS · 1 FAIL · 2 미연결/미실행/INCOMPLETE · 3 NO_TESTS. 판정 기준 전문은 `docs/harness/verification.md`.

- **무인 배치(`-Batch`)**: 종료 코드는 요청한 배치 테스트의 실제 결과(`unity-tests`)와 project·editor-install 로 정한다. 원본 에디터 연결(`editor-open`)·MCP(`unity-mcp`)는 **별도 상태로 표시만** 한다.
- **대화형(`-Batch` 없음)**: 대상 프로젝트 연결을 확인한다. `list_instances`의 `projectPath`를 `-McpProjectPath`로 넘기면 일치 여부(`PASS`/`NOT_CONNECTED`)가 표에 반영된다. `editor-open`도 종료 코드에 반영된다.
- `-Batch`만 지정하고 `-SelfTest`가 없으면 `tools\required-tests.txt`의 필수 케이스를 적용한다. 테스트가 생기면 이 파일에 핵심 케이스 fullname 을 적는다.
PlayMode 테스트가 생기면 `-Batch -PlayMode`. 기준선 해시 비교: `production/evidence/baseline-2026-12-08-hashes.txt`의
각 줄(앞 16자 SHA256 + 경로)을 `Get-FileHash`로 대조한다(기존 파일 변경 여부 확인).
**MCP 기능은 에이전트/모델마다 다르다(Claude Code·Codex 등). 문서에 적힌 도구 이름을 믿지 말고 실행 시 조회한다.**
세 층을 구분해 보고한다: ① 도구 노출(도구 목록에 보임) ② 인스턴스 연결(`list_instances` projectPath 일치) ③ 실제 검증 성공(명령 결과·종료 코드).
①·②는 ③이 아니다. Unity MCP가 `test run`을 노출하지 않으면 테스트 실행은 `verify.ps1 -Batch`. 상세: `docs/harness/verification.md`, `CLAUDE.md`.


### 4.1 Unity 없이 하는 확인 (로직 dotnet 검증 · 지형 미리보기)
Unity 가 없는 컴퓨터이거나 빠르게 계산 작업을 확인할 때. `dotnet` SDK 만 필요하다. **이것은 `verify.ps1 -Batch`(Unity 러너)를 대신하지 못한다.** 보고할 때 "로직 dotnet 검증"으로 구분해 적는다.
```powershell
# 순수 로직 테스트(Assets/Game/Runtime·Tests/EditMode 와 같은 소스, 수 초). 종료 코드·필수 케이스 규칙은 verify.ps1 과 같다
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify-logic.ps1 [-Label 이름]
# 지형 모양을 PNG 로 (게임 화면이 아니라 TerrainField 데이터). -Cut 은 동굴 단면, -Rotate 'Y,2,1;X,0,-1' 은 층 회전 뒤 배치
powershell -NoProfile -ExecutionPolicy Bypass -File tools\preview-terrain.ps1 -Seed 12345 [-Cut] [-Rotate ...]
# 뷰 코드(Assets/02.Scripts)가 컴파일되는지(실행 아님. UnityEngine.Modules 2021.3 + Input System 스텁, asmdef 경계 포함). 시각 작업을 고친 뒤 Unity 를 열기 전에 돌린다
powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-view-compile.ps1
```
코드 구조와 의존 방향은 `docs/architecture.md`가 기준이다. 새 asmdef·파일을 만들면 그 문서와 `tools\view-compile\`의 어셈블리 구성을 같이 맞춘다.
계산 작업(§3.0)의 FAIL→PASS 증거로 쓸 수 있지만, Unity 가 있으면 `-Batch` 로 한 번 더 확인한다. 지형을 고칠 때는 수치만 보지 말고 미리보기 PNG 를 **열어서** 모양을 본다.

## 5. 완료 조건
작업이 끝났다고 말하려면 모두 충족한다.
1. **계산 작업(§3.0)**: 관련 테스트가 `PASS`이고, 새 동작에는 먼저 실패하던 테스트가 있었다.
   **시각 작업(§3.0)**은 이 항을 4항(캡처 확인)으로 대신한다. 단 기존 테스트에 새 FAIL이 없어야 한다.
   그 **FAIL 실행의 증거 폴더(`results.xml`)를 지우지 않고** `production/state.md`에 경로를 적는다(실패 → 통과 두 폴더가 한 쌍).
2. `tools\verify.ps1 -Batch`에 새 `FAIL`이 없다. 기존 문제와 구분해 보고한다
   (기준선: `production/baseline-2026-12-08.md` + `production/state.md`의 "마지막으로 통과한 검사").
3. Unity 콘솔에 이번 작업이 만든 오류가 없다. MCP 연결 시 작업 전후로 `batch`
   `[{"command":"console status","params":{}},{"command":"console get","params":{"tail":20}}]`를 호출해 오류 수를 비교한다.
4. 시각 결과가 있는 작업은 캡처를 **실제로 열어** 확인한다. 증거는 `production/evidence/<날짜-라벨>/`.
   시각 결과가 없는 작업(순수 로직)은 "시각 해당 없음"이라고 보고에 적는다.
5. `production/state.md`를 갱신한다(현재 작업, 마지막 통과 검사, 변경 파일, 증거 경로, 다음 명령).
   새 C# 코드는 §3.1 컨벤션을 지켰는지 훑어본다.
   기능 하나를 끝냈다면 §3.2에 따라 Notion 현황 페이지를 만들거나 갱신하고 링크를 `state.md`에 적는다.
6. 실행하지 못한 것은 "미검증 + 원인 + 재검증 방법"으로 적는다. 가짜 산출물은 만들지 않는다.

## 6. 승인 기준 (공통 원본 — 다른 문서는 이 절을 따른다)
**사용자(게임 디렉터)가 결정**:
- 게임 규칙 변경(PRD §1 확정 항목 변경 포함, 규칙 성격의 미정 항목을 정하는 것).
- 대표 스타일(픽셀 밀도·팔레트·시점)의 **최초 채택과 이후 변경**.
- 범위·비용 확대: 승인된 범위·예산(`production/state.md`의 "승인된 비용")을 넘는 것. 유료 생성(Meshy, PixelLab, ElevenLabs 등)은 승인된 예산이 있을 때만.
- 파괴적 작업(삭제·덮어쓰기)과 외부 공개(원격 저장소·게시·푸시). 스케줄러·상시 백그라운드 작업.

**에이전트가 스스로 처리하고 기록**:
- 되돌릴 수 있는 시험용 선택(노이즈 종류·해상도·슬롯 크기 같은 임시 상수), 재현 가능한 오류 수정, 파일 이름·테스트 구조.
- **이미 승인된** 대표 스타일·예산 안에서의 소품·변형 제작과 채택(승인된 스타일이 없는 동안 모든 아트는 "후보"다).
- 임시값은 코드에 `PROVISIONAL(확정 아님)` 주석 + `production/state.md`에 적고, **PRD의 확정 사항으로 올리지 않는다.** 시험용으로 골랐다고 확정 기획이 되지 않는다.

| 사례 | 판정 |
|---|---|
| 지형 노이즈 종류·슬롯 해상도를 시험 상수로 선택 | 에이전트 (임시 표기, PRD 미반영) |
| 테스트가 드러낸 버그 수정 | 에이전트 |
| 대표 스타일이 없는 상태에서 캐릭터·소품 시안 생성 | 에이전트가 후보로만 제작, **채택은 사용자** |
| 승인된 스타일·예산 안의 소품 변형 | 에이전트가 채택 |
| 대표 스타일 최초 채택 / 변경 | 사용자 |
| 예산 초과 또는 승인 없는 유료 생성 | 사용자 |
| 통로 생성 알고리즘·상세 군계 조합 확정 | 사용자 (규칙 성격) |
| 파일 삭제·덮어쓰기, 원격 푸시·게시 | 사용자 |
## 7. 주의할 기존 자동화
- `PixelPipelineInbox/{Fx,Parallax}/<이름>/…/.ready`는 에디터가 감시한다. `.ready`를 **소비**하고
  성공하면 입력 폴더를 **삭제**한다. 검증에는 원본이 아닌 **별도 이름의 복사본**만 넣는다.
- 에디터가 이 프로젝트를 열고 있으면 `Unity.exe -batchmode -projectPath <원본>`은 잠금으로 실패한다.
  배치 검증은 `tools\verify.ps1 -Batch`가 `%LOCALAPPDATA%\cube-batch\`의 복사본에서 실행한다.
- `.ps1` 파일은 **UTF-8 BOM**으로 저장한다(Windows PowerShell 5.1이 한글을 깨뜨린다).
- 설정 파일의 키·토큰은 문서·로그에 복사하지 않는다.

## 8. 폴더
| 경로 | 용도 |
|---|---|
| `AGENTS.md`, `CLAUDE.md` | 진입점 |
| `docs/PRD-prototype.md`, `docs/harness/` | 기획·하네스 문서 |
| `production/state.md`, `production/evidence/`, `production/meshy/` | 상태·증거·유료 작업 기록 |
| `tools/` | 검증 스크립트와 자체 점검 픽스처 (Assets 밖) |
| `Assets/PixelPipeline/` | 기존 픽셀 FX/Parallax 파이프라인 (수정 전 이유를 적는다) |
