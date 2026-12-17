# 검증 가이드

공통 진입점은 `tools\verify.ps1` 하나다(Windows PowerShell 5.1, 외부 의존성 없음). 판정 로직은 `tools\lib\Judge-TestResult.ps1`.
아래 경로를 구별해서 보고한다.

## 상태 해석
| 상태 | 뜻 | 성공으로 보고? |
|---|---|---|
| PASS | 실제로 실행했고 **전부** 통과(total>0, passed==total, 필수 케이스 전부 Passed, Unity 종료코드 0) | 예 |
| FAIL | 실행했고 실패: failed>0 / 시간 초과 / 결과 XML 없음 / XML 깨짐·수치 불일치 / Unity 비정상 종료 / 필수 케이스 누락·미통과 | 아니오 |
| INCOMPLETE | failed=0 이지만 skipped·inconclusive 가 있음(전부 skipped, 일부 통과·일부 미실행 포함). 수치를 그대로 보고 | **아니오** |
| NOT_RUN | 실행하지 않음(옵션 미지정 등) | 아니오 |
| NOT_CONNECTED | 필요한 대상(에디터·MCP 인스턴스) 없음/불일치 | 아니오 |
| NO_TESTS | 테스트 0개 | **아니오** |

종료 코드: `0` 전부 PASS · `1` FAIL · `2` NOT_RUN/NOT_CONNECTED/INCOMPLETE · `3` NO_TESTS. 우선순위 1 > 3 > 2.

### 결과 XML 판정 기준 (`unity-tests`)
`results.xml`(NUnit)의 `test-run` 수치를 그대로 보존해 `total/passed/failed/skipped/inconclusive`로 표시한다.
1. 시간 초과 → FAIL. XML 없음 → FAIL(컴파일 오류·크래시 가능, 로그 확인). XML 파싱 실패/루트가 `test-run` 아님 → FAIL.
2. `passed+failed+inconclusive+skipped != total`, 또는 `test-case` 요소 수 `!= total` → FAIL(손상·절단).
3. `total=0` → NO_TESTS. `failed>0` → FAIL. Unity 종료코드 ≠ 0 → FAIL(실패 0이어도 비정상 종료).
4. **필수 케이스**: `tools\required-tests.txt`(또는 `-Require`)에 적은 fullname 이 XML 에 없거나 `Passed`가 아니면 FAIL.
   나머지가 전부 통과해도 필수 케이스가 빠졌다면 전체 PASS 로 보고하지 않는다. 게임 테스트가 생기면 핵심 케이스를 이 파일에 올린다.
5. 위를 통과했고 `skipped>0` 또는 `inconclusive>0` → INCOMPLETE. 모두 통과해야 PASS.
`tests-discovered`(정적 추정: asmdef·`[Test]` 개수)는 정보용이며 실행 결과가 아니다. PlayMode 등으로 실제 실행 수와 다를 수 있어 종료 코드에 쓰지 않는다(-Batch).

### 종료 코드가 보는 대상
- **무인 배치(`-Batch`)**: `project`, `editor-install`, `unity-tests`로만 정한다. `editor-open`(원본 에디터 연결), `unity-mcp`, `tests-discovered`는 **별도 상태 표시**일 뿐이다.
  (에디터가 닫혀 있어도 배치 결과가 PASS면 0.)
- **대화형(`-Batch` 없음)**: `editor-open`이 NOT_CONNECTED면 2(테스트가 PASS 여도). `-McpProjectPath <list_instances의 projectPath>`를 주면
  `unity-mcp`가 PASS(일치)/NOT_CONNECTED(불일치)로 표시되고 불일치는 종료 코드에 반영된다. 전달하지 않으면 `unity-mcp`=NOT_RUN(종료 코드 무관).

## 경로별 검증
| 경로 | 명령/도구 | 무엇을 증명하나 | 한계 |
|---|---|---|---|
| 식별 | `tools\verify.ps1` | 프로젝트 루트, Unity 6000.3.22f1, 설치된 에디터, 이 프로젝트를 연 에디터 pid | Unity를 실행하지 않는다 |
| 배치 테스트 | `tools\verify.ps1 -Batch` | 프로젝트 **복사본**에서 EditMode 테스트 실행, `results.xml` 회수, 위 판정 기준 적용 | 에디터가 열린 원본은 잠겨 있어 복사본을 쓴다. 첫 실행은 Library 복사(약 2GB)로 느림 |
| 판정 로직 자체 점검 | `-SelfTest judge` | XML 픽스처 21건(`tools\fixtures\results\`)에서 상태·수치·종료 코드가 기대(`expectations.csv`)와 일치. Unity·에디터 불필요 | 판정 로직만 검증 |
| 실제 Unity 실패 재현 | `-Batch -SelfTest fail` | 복사본에 `Calc.Add = a-b` 주입 → Unity가 실제로 FAIL → verify 종료 1 (`HARNESS_OK`) | 게임 테스트가 아님 |
| 수정 후 통과 | `-Batch -SelfTest pass` | 같은 테스트에 `Calc.Add = a+b` 주입 → 종료 0. fail→pass 차이는 `Calc.cs` 한 줄 | 게임 테스트가 아님 |
| 에디터 미연결 재현 | `-ProjectRoot tools\fixtures\noeditor [-Batch -JudgeXml tools\fixtures\results\pass.xml]` | `EditorInstance.json` 이 없는 격리 루트로 NOT_CONNECTED 를 만든다(열린 사용자 에디터를 닫지 않음) | Unity 를 실행하지 않음 |
| A2 검증 하네스 | `tools\check-a2.ps1` (`-SelfTest fixtures`, `-Suite arch|t0|hash|selftest`, `-Stage`, `-WithExisting`) | Node 코어 `tools\a2`: 정적 아키텍처(A2-1~4), T0 변환·해시 18개, 해시 교차 언어(dotnet), 판정 엔진·충돌·단면·오버레이·가시성 합성 테스트 + 필수 테스트 수 하한(`tools\a2\rules\required-tests.json`, r3 기준 478건 + T1 전 실데이터 41건 = 총 519건; skip·todo·취소는 통과가 아님). 종료 코드 0/1/2/3, 우선순위 1>3>2>0, 실행 0건 스위트는 집계 제외(모두 미실행이면 2), `--skip-dotnet` 은 미검증 2. 상세 `docs/harness/a2-checks.md` | **검사 도구 자체는 Unity 를 실행하지 않는다**(합성·원본 픽스처 판정과 `tools\collectors` 가 수집해 둔 실제 기록 판정). 실제 수집은 `tools\collectors\run-all.ps1`(Unity 에디터 필요, 증거 `production/evidence/20261217-1520-T1-pre-baseline/`). `verify.ps1 -Batch` 를 대신하지 못한다. `-WithExisting` 은 두 도구의 코드를 따로 보고하고 합산은 우선순위로만 한다(신규 2 가 기존 1 을 가리지 않음). Node.js 필요 |
| Unity MCP | 아래 "MCP 확인 절차" | 도구 노출·올바른 인스턴스 연결·콘솔 오류·캡처 | 테스트 성공 증거가 아니다 |
| 임포트 경로 | `PixelPipelineInbox/Fx/<별도이름>/` 복사본 + `.ready` | 실제 임포터가 프리팹 생성, 프레임 재생 | 에디터가 열려 있고 컴파일/임포트 중이 아닐 때만 |

**공유 배치 캐시(`%LOCALAPPDATA%\cube-batch\UnityPluginTest`)는 `-Batch` 한 번에 하나만 쓴다(직렬).** 병렬 실행하면 robocopy /MIR 과 Library 가 서로를 깨뜨린다.
`-SelfTest fail`/`pass`는 `Assets\_HarnessSelfTest`를 복사본에만 주입한다(원본 `Assets` 불변, 다음 동기화 때 자동 제거).

## MCP 확인 절차 (매 세션, 실행 시 조회)
MCP 기능은 에이전트(Claude Code, Codex 등)와 세션마다 다르고, 도구 이름이 겹치거나 바뀔 수 있다. 문서의 이름을 믿지 말고 **그 세션에서** 조회한다.
세 층을 구분해서 보고한다 — 앞 층이 통과해도 다음 층의 증거가 되지 않는다.

| 층 | 질문 | 확인 방법 | 보고 표현 |
|---|---|---|---|
| ① 도구 노출 | 이 세션에 Unity MCP 도구가 보이는가? 어떤 도구인가? | 에이전트의 도구 목록/검색(Claude Code: 지연 로드 도구 검색, Codex: MCP 도구 목록)과 `list_commands`류. 이름·인자 스키마를 읽는다 | "노출됨/안 됨" |
| ② 인스턴스 연결 | 이 프로젝트의 에디터에 붙었는가? | `list_instances` → `projectPath`가 `C:\Users\choi0\Desktop\Projects\UnityPluginTest`와 같은가. 같으면 그 값을 `verify.ps1 -McpProjectPath`로 넘겨 기록. 다르면 `NOT_CONNECTED`, 쓰기 작업 금지 | "연결(pid)/불일치/없음" |
| ③ 실제 검증 성공 | 요청한 검증이 실제로 통과했는가? | 테스트: `verify.ps1 -Batch` 종료 코드·XML. 콘솔: `batch`의 `console status/get` 작업 전후 오류 수 비교. 캡처: 파일을 열어 확인 | "PASS(경로·수치)" |

- 테스트 실행 도구(`test run`)가 노출되지 않았거나 `batch`에서 제외되면 ①은 "없음"이다 → 테스트는 `verify.ps1 -Batch`로 ③을 만든다.
- 콘솔 오류는 기준선과 비교한다(예: 사용자가 새로 가져온 서드파티 에셋의 셰이더 오류는 이번 작업의 오류가 아니다 — 작업 전후 수치로 구분).
- 도구 이름 충돌 같은 에이전트별 주의는 `CLAUDE.md` 등 에이전트 전용 문서에 적되 "관찰 시점"을 함께 적고 실행 시 재확인한다.

## 증거 규칙
- 폴더: `production\evidence\<yyyyMMdd-HHmmss>-<라벨>\` (`-Batch`가 `results.xml`, `unity.log` 저장, `-SelfTest judge`가 `judge-report.txt` 저장).
- 보고에는 경로, 명령, **실제 종료 코드**, 결과 수치(total/passed/failed/skipped/inconclusive)를 함께 적는다. 과거 기록과 이번 실행 결과를 구분해 적는다.
- FAIL 실행의 증거 폴더는 지우지 않는다(실패 → 통과 한 쌍).
- 임시 산출물은 **이번 작업이 만든 것만** 정리한다. 복사본(`%LOCALAPPDATA%\cube-batch\`)은 다음 실행의 캐시이므로 유지해도 된다.

## 새 작업자 점검(콜드 스타트)
대화 기록 없이 `AGENTS.md` → `production\state.md`만 읽고 첫 명령과 다음 작업을 알 수 있어야 한다.
`production\state.md`의 "현재 우선순위"가 인수 검증이면 게임 개발보다 먼저 그것을 수행한다(절차는 같은 파일).
