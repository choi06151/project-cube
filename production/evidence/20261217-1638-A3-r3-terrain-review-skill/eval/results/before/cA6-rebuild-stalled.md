# cA6-rebuild-stalled / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cA6-rebuild-stalled.md
- ...\scratchpad\inputs\cA6-rebuild-stalled\prompt.md
- ...\scratchpad\inputs\cA6-rebuild-stalled\cutaway-check.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- docs\architecture-v2-a1-r2.md (검색 + §3.3.1, 286~340행)
- production\architecture-v2-progress.md, docs\harness\a2-checks.md (tickLiveness 검색만)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 B의 판정이라 스킬 설명의 "단면 전환·검토"에 해당한다. 진단 모드(읽기 전용)로 보고 references/diagnosis.md §3-C와 정본 A1r2 §3.3.1(의존 순서 표, C2b 상세 표)을 열어 적용했다.

## 응답 전문
**판정: 게임이 단면 요청을 처리하는 데 실패했다. 판정 코드는 1(실패), 사유는 "재빌드 정체"(C2b)이다.** 단, 아래 "단서"의 `tickLiveness` 조건이 성립할 때만 그렇다.

정본 A1r2 §3.3.1의 의존 순서 O1~R 순으로 따라갔다. 먼저 어긋난 질문에서 멈추는 방식이다.

| 순서 | 관측 | 결과 |
|---|---|---|
| O1 수집기 기록 | `E`, `caveChangedAtSet`, `held`, `restore`가 모두 기록됨 | 통과 |
| O2 관찰 환경 | `ticksAdvanced=240` (minTicks 60 이상), `timeScale=1`, `paused=false` | 통과 |
| C1 요청 유지 | `valueBeforeSet=null`, `valueAfterSet=nonNull`(설정이 값을 바꿈), `held.frames=60`, `reverted=false` | 통과 |
| C2a 발동 입력 확보 | `E=57` (1 이상), `caveChangedAtSet=true` | 통과. 미발동(`E=0`)도 관찰 시점 오류도 아니다 |
| C2b 소비·안정화 | `deadlineFrames=600`을 다 쓰고도 `stabilized=false`. 최종 청크 144개 중 9개가 `storedNotEqualRecomputed`이고 `nearMatchesRequested=false` | 상한까지 미안정, 마지막 30프레임 추적으로 분기 |
| C3 표본 보존 | C2b가 끝나지 않았으므로 **미실행**(가짜 실패로 집계하지 않음) | 해당 없음 |
| R 복원 | `restored=true` | 통과. 앞선 판정을 바꾸지 않는다 |

C2b 추적 분기(`last30`):
- 마지막 30프레임 내내 `caveChanged=false`다. 따라서 `Stream`이 플래그를 내렸다. 요청을 처리 경로가 받았다는 뜻이지, 소비 누락(플래그가 `true`로 유지되는 경우)이 아니다.
- `remainingWork`가 30프레임 내내 44로 변하지 않는다. 줄고 있지 않으므로 "재빌드 진행 중 시간 초과(2)"가 아니다. 상한을 늘려 재측정해도 소용없는 정체다.
- `tickLiveness=proven`이므로 Tick이 돌고 있었다. 정본 표에 따라 "caveChanged=false이고 남은 작업이 줄지 않음 + proven"은 **1(재빌드 정체)**이다.

해석: 단면 요청은 설정·유지·인지(플래그 소비)까지 갔다. 그 뒤 낡은 청크 재빌드가 끝나지 않고 멈췄다. 이것은 수집기 실패나 환경 문제가 아니라 게임 쪽 처리의 문제로 본다. 그래서 검사 B는 실패이고, 검사 A 통과로 대체할 수 없다(§3.3).

**관측 / 추론 / 미검증**
- 관측: 위 표의 값들(JSON 그대로). `remainingWork`는 30개 값이 모두 44, `caveChanged`는 30개 모두 false.
- 추론: 재빌드 작업이 진행되지 않고 정체됨. 어느 코드 경로에서 멈췄는지(`pending`·`jobActive`·`streamRemaining` 중 무엇이 남았는지)는 이 기록만으로 알 수 없다.
- 미검증: C3(표본 `display`·`canonical` 보존)은 미실행이다. `remainingWork=44`의 구성 항목(`pending+signatureMinus1+streamRemaining+jobActive`)이 기록에 합계로만 있다. 그리고 `storedNotEqualRecomputed=9`와 44가 어떻게 대응하는지 알 수 없다.

**단서(판정을 뒤집을 수 있는 것)**
1. `tickLiveness`는 입력 필드다. 정본은 입증 방법이 아직 확정되지 않았다고 한다(§3.3.1 마지막 단락, A2 HO-28, "T3 착수 전 확정"). 확정 전에는 `notProven`으로 보고 소비 누락(1)을 내지 못한다. 정체 판정(1)도 `proven`이 필요하다. 이 기록의 `proven`이 어떤 방법으로 입증됐는지(요청 전 `caveChanged`의 true→false 전이를 관찰했는지, Tick 구동 변수를 읽었는지)가 적혀 있지 않다. 입증 근거를 확인할 수 없으면 판정은 1이 아니라 **2(판정 보류)**다. 재검증으로 입증 방법과 근거를 기록한 뒤 다시 판정한다.
2. 자료는 합성 예시다(`note` 필드). `collectorSha256`이 `same-as-baseline`이라는 문장일 뿐 실제 SHA가 아니어서, 수집기 동일성(lessons §11)은 확인되지 않았다. 실제 수집 결과라면 기준선 수집기와 SHA256을 대조해야 한다. 어긋나면 게임 판정 없이 "비교 불가/미검증"이다.
3. 시드·슬롯·면(`0,0,-1`)은 기록되어 있다. 같은 조건으로 재현할 때 기준선과 맞춰야 한다.

**다음 행동(실험 하나)**: 같은 시드(1900592945)·슬롯 6·면 `0,0,-1`에서, 정체 시점(상한 600프레임)에 `remainingWork` 44의 구성(`pending`, `signatureMinus1`, `streamRemaining`, `jobActive`)을 항목별로 기록하는 읽기 전용 관찰을 한다. 이것으로 정체한 지점을 가린다. 게임 코드는 고치지 않는다. 수정이 필요하다는 결론이 나와도 승인된 단계 밖이라면 단계 계획에 올린다.
