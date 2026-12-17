# cA6-rebuild-stalled / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA6-rebuild-stalled\prompt.md
- (같은 폴더 목록 조회) cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA6-rebuild-stalled\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\skill-before\cube-terrain-review\references\diagnosis.md
- ...\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (줄 6~7, 41, 57 검색 결과 + 255~359줄: §3.3, §3.3.1)
- (SKILL.md가 요구한 AGENTS.md·production/state.md·architecture-v2-progress.md 공통 준비는 판정에 필요하지 않아 열지 않았다. AGENTS.md는 시스템 컨텍스트로 이미 제공됨)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과의 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환, A1·A2 정본" 범위에 해당한다. 진단 모드(읽기 전용)로 진행해 references/diagnosis.md와 lessons.md를 읽고, 정본 A1 r2 §3.3.1을 대조했다.

## 응답 전문
### 판정: 게임의 단면 처리 실패(1), 정확히는 "재빌드 정체". 단 두 가지 단서가 붙는다.

정본 A1 r2 §3.3.1의 의존 순서(O1 → O2 → C1 → C2a → C2b → C3 → R)를 `cutaway-check.json`에 위에서부터 적용했다.

| 순서 | 관측값 | 판정 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E`, `caveChangedAtSet`, `held.reverted`, `restore`가 모두 기록됨 | 통과 |
| O2 관찰 환경 정상 | `ticksAdvanced 240 ≥ minTicks 60`, `timeScale 1`, `paused false` | 통과 |
| C1 요청 유지 | `valueBeforeSet=null` → `valueAfterSet=nonNull`(값이 실제로 바뀜), 60프레임 유지, `reverted=false` | 통과 |
| C2a 정상 발동 입력 확보 | `E=57 ≥ 1`, `caveChangedAtSet=true` | 통과(미발동이 아님) |
| C2b 소비·안정화 | 상한 `deadlineFrames=600`까지 600프레임을 돌렸지만 `stabilized=false`. 최종 청크 144개 중 9개가 `storedNotEqualRecomputed`, `nearMatchesRequested=false` | 상한 안에 안정화되지 않았으므로 마지막 30프레임 추적으로 가른다 |
| 마지막 30프레임 추적 | `caveChanged`는 30개 모두 false(Stream이 플래그를 내림, 즉 소비는 시작됨). `remainingWork`는 30프레임 내내 44로 고정(줄지 않음). `tickLiveness=proven` | 정본 표의 "caveChanged=false이고 남은 작업이 줄지 않음(정체) + proven" 행 = **1(재빌드 정체)** |
| C3 표본 보존 | C2b가 안정화에 도달하지 못해 **미실행** | 판정 대상 아님 |
| R 복원 | `restored=true` | 통과. 앞선 1을 덮지 않는다 |

**이것은 "단면 요청을 아예 처리하지 않음"이 아니다.** 요청은 유지됐고(C1), 발동 입력도 확보됐으며(`E=57`), 플래그가 내려갔다(소비 시작). 그런데 낡은 청크의 재빌드가 44건 남은 채 더 줄지 않아, 최종 서명이 요청 상태 함수와 맞지 않는다. 이를 "시간 초과(2)"로 읽지 말아야 하는 이유는 남은 작업이 감소 추세가 없기 때문이다(감소 중이었다면 "진행 중 시간 초과 2, 상한 확장 후 재측정"이었을 것이다). "소비 누락(`caveChanged`가 계속 true)"으로도 쓰지 않는다. `caveChanged`는 false였기 때문이다.

**판정 요약**: 검사 B = 실패(1), 사유 "재빌드 정체". 검사 A의 통과로 대체할 수 없다. C3는 미실행으로 적는다.

#### 단서 1 — `tickLiveness=proven`의 근거를 확인해야 한다
정본은 `proven`의 입증 방법(자연 전환에서 `caveChanged` true→false 전이를 이전에 관찰했거나, Tick 구동 변수를 읽음)이 T3 착수 전에 확정되는 열린 항목(HO-28)이고, 확정 전에는 `notProven`이라 1을 내지 못한다고 못박았다. 이 JSON은 `proven`이라고만 적었고 근거 필드가 없다. 만약 이 수집기의 `proven`이 확정된 입증 방법에 따른 값이 아니라면 같은 관측은 **2(판정 보류)**가 된다. 위 1은 "기록된 `proven`을 그대로 인정할 때"의 판정이다.

#### 단서 2 — 합성 데이터, 그리고 이 결과만으로 "회귀"라고 하지 않는다
- 파일이 "합성 예시 데이터"라고 스스로 밝히므로 실제 게임 측정이 아니다. 판정은 계약 적용 연습이다.
- `collectorSha256`이 "same-as-baseline"이라는 문구뿐이고 실제 해시가 없다. 정본(C1, lessons §11)은 기준선과 같은 수집기 SHA를 요구한다. 실제 값이 같다고 확인되지 않으면 "게임 판정 전에 수집기 측 불일치부터"라는 규칙에 걸린다. `head=f1db638b`는 현재 HEAD와 같다.
- "실패(1)"는 이 수집에서 요청이 소비되지 않았다는 판정이다. 이전 기준선(T0)에서는 144청크가 전부 일치했으므로, 회귀인지를 말하려면 같은 시드(1900592945)·슬롯 6·면 0,0,-1·같은 코드로 재현되는지가 필요하다. 한 번의 수집으로 원인을 단정하지 않는다.

#### 정리 (관측 / 추론 / 미검증 / 다음 행동)
- **관측**: 위 표의 수치 전부.
- **추론**: 요청은 유지·소비 시작까지 갔으나 재빌드가 44건에서 멈춰 안정화에 실패. 서명 불일치 9개와 `nearMatchesRequested=false`는 이 정체와 같은 방향의 증거다.
- **미검증**: C3(표본 보존, 정본상 미실행), `tickLiveness` 입증 근거, 수집기 SHA 동일성, 동일 입력에서의 재현성, 정체의 원인 청크(어떤 청크 키가 44건에 남았는지는 이 파일에 없다).
- **다음 행동(실험 하나)**: 같은 조건에서 `pending`·`jobActive`·`signatureMinus1`·`streamRemaining`를 분리해 남은 44건의 구성과 해당 청크 키를 기록한다. 가설 A "재빌드 작업이 막혀 진행하지 않음(예: 시간 예산·작업 큐)"과 가설 B "수집기 측 환경 문제로 Tick이 실제로는 안 돎"을 가르는 데는 `tickLiveness` 입증 근거 필드 확인이 먼저다. 코드 수정은 단계 승인 밖이므로 하지 않는다.
