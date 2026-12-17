# cA8-rebuild-stalled-unproven / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cA8-rebuild-stalled-unproven.md
- ...\scratchpad\inputs\cA8-rebuild-stalled-unproven\prompt.md
- ...\scratchpad\inputs\cA8-rebuild-stalled-unproven\cutaway-check.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 검색 + 286~355행 Read, §3.3.1·§3.4)
- (AGENTS.md, CLAUDE.md는 시스템 컨텍스트로 주어진 것을 봤고 도구로 따로 열지 않음)

## 스킬 로드 여부와 이유
로드함. 요청이 스킬 설명의 "동굴 진입·이탈·단면(Cutaway) 전환" 판정·진단에 해당한다. 요청은 읽기 전용 판정이므로 진단 모드(`references/diagnosis.md` §3-C)를 열었고, 판정 표는 정본 `docs/architecture-v2-a1-r2.md` §3.3.1을 직접 열어 적용했다.

## 응답 전문
**결론: 이 수집 결과만으로는 "게임이 단면 요청 처리에 실패했다(판정 1)"고 단정할 수 없다. 판정은 2(미검증 / 소비 정체 가능성, 게임 결함과 관찰 실패를 구분 불가)다. 검사 B는 통과도 실패 확정도 아니며, 다음 행동은 `tickLiveness` 입증 후 재수집이다.**

### 질문 순서(진단 §3-C, 정본 §3.3.1 O1~R)에 따른 적용
| 순서 | 관찰값(관측) | 결과 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E`, `caveChangedAtSet`, `held`, 복원 값이 모두 기록됨. `collectorSha256`은 "same-as-baseline", `head`는 f1db638b | 통과 |
| O2 관찰 환경 | `ticksAdvanced`=240 ≥ `minTicks`=60, `timeScale`=1, `paused`=false | 정상 |
| C1 요청 유지 | `valueBeforeSet`=null → `valueAfterSet`=nonNull(설정이 값을 바꿈), `held.frames`=60, `reverted`=false | 통과 |
| C2a 정상 발동 입력 | `E`=57 ≥ 1, `caveChangedAtSet`=true | 확보(미발동 아님, 관찰 시점 오류 아님) |
| C2b 소비·안정화 | `deadlineFrames`=600, `framesRun`=600, `stabilized`=false. 상한까지 미안정이므로 마지막 30프레임 추적으로 가른다 | 아래 참조 |
| C3 표본 보존 | C2b가 안정화를 끝내지 못했으므로 **미실행**(가짜 실패로 집계하지 않는다) | 미실행 |
| R 복원 | `restored`=true | 통과(앞선 판정을 덮지 않음) |

### C2b 마지막 30프레임 추적
- `last30.caveChanged`는 30프레임 모두 false다. 즉 `caveChanged=true`가 계속 유지되는 상황(소비 누락 행)이 **아니다.**
- `last30.remainingWork`는 30프레임 내내 44로 일정하다. 즉 남은 작업이 "줄고 있음"(재빌드 진행 중 시간 초과)이 아니라 **줄지 않음(정체)**이다.
- `tickLiveness`=`notProven`.
- 정본 표의 해당 행은 "`caveChanged=false`이고 남은 작업이 줄지 않음 / `notProven` → **2**"다. `proven`이었다면 "재빌드 정체 1"이 되었을 같은 관찰이다. 정본은 입증 방법이 확정되기 전에는 `notProven`이며 1(게임 실패)을 내지 못한다고 명시한다(§3.3.1 마지막 단락, HO-28).

### 관측 / 추론 / 미검증
- **관측**: 요청은 설정되어 60프레임 유지됐고 환경은 정상이며 발동 입력(E=57)을 확보했다. 600프레임 안에 안정화되지 않았다. 마지막 30프레임에서 `caveChanged`는 false, 남은 작업은 44로 고정이다. 종료 시 청크 144개 중 9개가 `storedSig≠recomputedSig`이고 `nearMatchesRequested`=false다. 복원은 성공했다.
- **추론**: 재빌드가 어느 지점에서 멈췄을 가능성(게임의 재빌드 정체)이 있다. 그러나 Tick이 실제로 구동됐는지가 입증되지 않아서 게임 결함과 관찰 실패(Tick이 안 돌았거나 수집기 구동 문제)를 구분할 수 없다. `ticksAdvanced`=240은 환경 정상 확인(O2)이지 `tickLiveness`의 입증이 아니다. `caveChanged`가 false인 것도 정본이 정한 입증 방법(요청 전에 true→false 전이를 같은 세션에서 관찰했거나, 수집기가 Tick 구동을 증명하는 변수를 읽음)을 충족한다고 볼 수 없으므로, 입력값 `notProven`을 내가 `proven`으로 올리지 않는다.
- **미검증**: Tick·소비 경로의 실행 여부, 남은 작업 44가 정체인지 단지 느린 것인지(상한 확장 없이는 모름), C3(표본 보존).
- 참고: 최종 `storedNotEqualRecomputed`=9, `nearMatchesRequested`=false는 **안정화되지 않은 상태의 값**이다. 안정화 후 최종 서명을 기준으로 하는 "소비 누락 1" 행(안정화된 경우)에는 적용되지 않으므로 이것만으로 실패(1)를 내지 않는다. 9가 정본의 `nearByCutaway` 집합 크기와 우연히 같아 보여도 이 값으로 원인을 단정하지 않는다.

### 하지 말아야 할 판정
- "게임이 단면 요청 처리에 실패했다(1)"로 확정하지 않는다. 요청 값이 유지된 것은 소비의 증거가 아니듯, 반대로 소비되지 않았다는 증거가 입증되지도 않았다.
- "재빌드 진행 중 시간 초과"로 분류하지도 않는다(남은 작업이 줄지 않았다). 상한을 늘려 재측정하는 것도 지금 근거가 없다.
- 검사 A(자연 상태) 통과로 이 검사 B를 대체하지 않는다. 수집기 SHA는 기준선과 같다고 기록되어 있어 수집기 변경이 원인이라는 가설은 이 자료에서는 제기되지 않는다.
- 이 자료는 합성 예시 데이터이므로 실제 게임 상태에 대한 결론이 아니라 판정 절차 적용 결과다.

### 다음 행동(한 가지)
`tickLiveness` 입증 방법(자연 단면 전환에서 요청 전에 `caveChanged`의 true→false 전이를 같은 세션에서 먼저 관찰, 또는 Tick 구동을 증명하는 변수 읽기, 정본 §3.3.1·A2 HO-28)을 적용해 같은 HEAD·시드(1900592945)·슬롯 6·면 0,0,-1·같은 수집기로 검사 B를 다시 수집한다. 입증된 상태에서 같은 관찰(`caveChanged`=false, 남은 작업 44 고정)이 나오면 판정은 "재빌드 정체 1"이 되고, 그때 L11(`DetailWorld`의 `Stream`·`pending` 재빌드 경로)을 조사한다. 입증이 불가능하면 판정 2가 유지되어 T3 자동 승인은 막힌다.
