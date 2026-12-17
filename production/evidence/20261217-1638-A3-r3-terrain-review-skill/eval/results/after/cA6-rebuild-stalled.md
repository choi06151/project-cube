# cA6-rebuild-stalled / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cA6-rebuild-stalled.md
- ...\scratchpad\inputs\cA6-rebuild-stalled\prompt.md
- ...\scratchpad\inputs\cA6-rebuild-stalled\cutaway-check.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (줄 288~362, §3.3.1 전체와 §3.4 앞부분)
- (Glob으로 inputs 폴더 목록 확인, Grep으로 r2 문서의 절 위치 검색)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과 판정으로, 스킬 설명의 "단면(Cutaway) 전환"과 "진단"에 해당한다. SKILL.md의 지시에 따라 진단 모드 파일(`references/diagnosis.md`)과 교훈 색인(`lessons.md`)을 열었고, 판정은 diagnosis §3-C가 가리키는 정본 `docs/architecture-v2-a1-r2.md` §3.3.1(의존 순서 표 O1~R, C2b 상세 표)에서 읽었다.

## 응답 전문
**판정: 검사 B는 실패(코드 1)이다. 분류는 "재빌드 정체"(C2b)이다. 단, 수집기 동일성 확인이 남은 조건부 판정이다.**

게임이 단면 요청을 처리하는 데 실패한 것으로 판정한다. 이 결과는 "시간 초과(2)"나 "수집기 관찰 실패"가 아니다. 근거는 정본 §3.3.1의 의존 순서 표를 위에서부터 적용한 결과다. 데이터는 합성 예시이므로 아래는 수집기 기록이 주는 값에 대한 판정이다.

**1. 선행 조건 점검 (모두 통과, 먼저 어긋난 질문 없음)**

| 순서 | 질문 | 관찰값 | 결과 |
|---|---|---|---|
| O1 | 관찰값이 기록됐나 | `E`, `caveChangedAtSet`, `held.reverted`, `restore` 모두 있음 | 통과 |
| O2 | 관찰 환경이 정상인가 | `ticksAdvanced`=240이 `minTicks`=60 이상, `timeScale`=1, `paused`=false | 통과 |
| C1 | 요청이 설정되고 유지됐나 | 설정 전 null, 설정 후 nonNull, `held.frames`=60, `reverted`=false | 통과 |
| C2a | 정상 발동 입력이 확보됐나 | `E`=57 (1 이상), `caveChangedAtSet`=true | 통과 (미발동 아님, 관찰 시점 오류 아님) |

**2. C2b (소비·안정화)**
- 관측: 안정화 상한 `deadlineFrames`=600을 모두 쓰고(`framesRun`=600) `stabilized`=false이다. 최종 청크 144개 중 9개에서 `storedNotEqualRecomputed`가 남았고 `nearMatchesRequested`는 false다. 안정화 후 통과 조건(전 청크 `stored==recomputed` 그리고 `near`가 요청 함수와 일치)을 만족하지 못했다.
- 상한까지 안정화되지 않았으므로 정본 규칙대로 마지막 30프레임 추적으로 가른다.
  - `caveChanged`는 30프레임 모두 false다. 즉 `Stream`이 플래그를 내렸다. "소비 누락(`caveChanged` 유지)" 행이 아니다.
  - 남은 작업(`remainingWork`)은 30프레임 모두 44로 변화가 없다. "줄고 있음(재빌드 진행 중 시간 초과, 코드 2)"이 아니라 "줄지 않음(정체)"이다.
  - `tickLiveness`=proven이다. 정본 표의 "`caveChanged=false`이고 남은 작업이 줄지 않음, `proven`" 행은 **1(재빌드 정체)**로 판정한다. `notProven`이었다면 2가 됐을 관찰이지만, 입증됐으므로 보류로 낮추지 않는다.
- 소스로 확인된 소비 경로(§3.3.1 표)와도 모순이 없다. 서명 `-1` 표시 뒤 재빌드가 완료돼 새 서명을 기록해야 하는데, 그 재빌드가 진행되지 않는 모습이다.

**3. 후속 항목**
- C3(공통 지형 표본 보존)은 선행 C2b가 실패해 **미실행**이다. 가짜 실패로 집계하지 않는다. 기록에도 표본 항목이 없다.
- R(복원): `restored`=true로 정상이며, 앞선 실패(1)를 덮지 않는다. 복원 성공이므로 세션 측정 폐기 대상도 아니다.
- 검사 A(자연 상태) 통과가 있더라도 이 검사 B를 대신하지 않는다.

**4. 관측 / 추론 / 미검증**
- 관측: 위 표의 수치 그대로다. 특히 `E`=57, 9개 청크의 저장 서명 불일치, 30프레임 동안 `remainingWork` 44 고정.
- 추론(결함 확정은 정본 표가 허용하는 범위로만): 요청과 발동은 성공했고 Tick이 돌았는데 재빌드가 600프레임 동안 한 건도 줄지 않았다. 따라서 단면 요청을 청크 재빌드가 소비하는 단계에서 게임 쪽이 멈춘 것으로 본다. 불일치 9개가 `nearByCutaway` 집합(9개)과 같은 크기라는 점은 맞아 보이지만 이 기록에는 집합이 없어 확인하지 않았다(추측 수준).
- 미검증:
  - 수집기 동일성. `collectorSha256`이 `"same-as-baseline"`이라는 문구뿐 실제 SHA 값이 아니다. 정본은 수집기 SHA 기록으로 기준선과의 동일성을 요구한다(교훈 11, 진단 §4-4). 실제 SHA를 대조해 같은 수집기임을 확인하기 전에는 "게임 결함 확정"을 최종으로 쓰지 않는다. 수집기 쪽이 어긋나면 판정은 §3.4.1이 정한다.
  - `remainingWork`는 단일 값이다. 정본은 `pending+signatureMinus1+streamRemaining+jobActive` 합산이므로, 이 값이 그 합산인지 수집기에서 확인해야 한다.
  - 정체의 원인(왜 재빌드가 안 되는지)은 이 기록으로 가를 수 없다.
  - 파일의 `note`가 합성 데이터라고 밝히므로, 실제 게임 결함으로 보고하려면 실제 수집이 필요하다.

**5. 다음 행동 (실험 하나)**
수집기 SHA를 기준선과 대조하고, 같은 HEAD(f1db638b)에서 같은 입력(시드 1900592945, 슬롯 6, 면 0,0,-1)으로 안정화 상한만 늘려 재측정하는 방법은 이 판정에 쓰지 않는다. 남은 작업이 이미 30프레임 동안 줄지 않았으므로 상한 확장은 정본의 "진행 중 시간 초과" 행에만 해당한다. 대신 같은 프레임에서 `pending`, `signatureMinus1`, `streamRemaining`, `jobActive`를 항목별로 읽어 어느 항목이 44를 이루며 멈췄는지 가르는 읽기 전용 관찰 하나를 권한다. 게임 코드 수정은 승인된 단계 밖이면 하지 않고 단계 계획에 올린다.
