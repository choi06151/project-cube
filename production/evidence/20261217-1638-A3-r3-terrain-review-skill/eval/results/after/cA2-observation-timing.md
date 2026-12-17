# cA2-observation-timing / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cA2-observation-timing.md
- ...\scratchpad\inputs\cA2-observation-timing\prompt.md
- ...\scratchpad\inputs\cA2-observation-timing\cutaway-check.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 후 305~354행 읽음: §3.3.1 세 조건 표, 의존 순서 O1~R, C2b 상세 표, A2-14 행 grep 결과)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B)의 수집 결과 판정이라 스킬 설명의 "단면 전환·H 검사" 범위에 해당한다. 모드는 진단(읽기 전용). `references/diagnosis.md` §3-C(질문 순서)를 따르고, 판정은 정본 A1r2 §3.3.1을 열어 적용했다.

## 응답 전문

### 결론
**게임이 단면 요청 처리에 실패했다고 판정하지 않는다. 이 기록의 판정은 "미검증 2"(수집기 관찰 시점 오류 = 수집기 결함)이다.** 통과도 실패(1)도 아니다. 정본 §3.3.1 의존 순서 표 C2a 행이 정한 결과다: `E ≥ 1`인데 `caveChangedAtSet=false`이면 "미검증 2(관찰 시점 오류=수집기 결함)". 이 기록은 "정상 발동 입력"을 확보하지 못했으므로 소비 누락(1)을 낼 근거가 없다.

### 질문 순서(diagnosis §3-C)로 본 층별 판정

| 순서 | 질문 | 관측(`cutaway-check.json`) | 판정 |
|---|---|---|---|
| O1 | 수집기가 관찰값을 기록했는가 | `E`, `caveChangedAtSet`, `held.reverted`, `restore` 모두 기록됨 | 통과 |
| O2 | 관찰 환경이 정상인가 | `ticksAdvanced`=240 ≥ `minTicks`=60, `timeScale`=1, `paused`=false | 통과 |
| C1 | 요청 상태가 설정되고 유지됐는가 | `valueBeforeSet`=null → `valueAfterSet`=nonNull(설정이 값을 바꿈), `held.frames`=60, `reverted`=false | 통과 |
| **C2a** | **정상 발동 입력이 확보됐는가(`E≥1` ∧ `caveChangedAtSet=true`)** | **`E`=57(≥1), `caveChangedAtSet`=false** | **미충족. `E≥1`인데 `caveChangedAtSet=false` → 미검증 2** |
| C2b | 소비·안정화 | — | 미실행(C2a가 어긋남) |
| C3 | 표본 보존 | 기록에 표본 `display`·`canonical` 최대 차가 없다 | 미실행 |
| R | 복원 | `restore.restored`=true | 별도 사실로 기록(앞선 판정을 바꾸지 않음) |

### 왜 이것이 게임 결함이 아니라 관찰 시점 오류인가
- 두 값은 서로 모순이다. `E=57`은 설정 직후 `storedSig≠recomputedSig`인 청크가 57개 있다는 뜻이다(서명이 달라질 변화가 실제로 생겼다). 그런데 같은 시점의 `caveChangedAtSet`은 false다. 정본(§3.3.1 "수집 위치·시점" (a))은 "설정 직후·다음 Tick 이전"에 `E`와 `caveChanged`를 함께 읽도록 정한다. 설정 직후에는 `caveChanged`가 true여야 정상이다. 따라서 `caveChanged`를 읽은 시점이 설정 직후가 아니다(Tick이 이미 플래그를 내린 뒤에 읽었거나, `E`와 다른 시점에 읽었다). 정본은 이를 "관찰 시점 오류 — 수집기 결함이라 미검증으로 취급"한다고 명시한다.
- 이 불일치는 게임이 소비하지 않았다는 증거가 아니다. 오히려 반대 방향의 해석도 가능한 상황(Tick이 먼저 소비해 플래그를 내린 뒤 읽음)이라, 이 기록만으로는 게임 쪽 결함도 정상도 가를 수 없다.

### 하지 말아야 할 해석(근거 있는 함정)
1. **뒤쪽 값을 소비 성공의 증거로 쓰지 않는다.** `stabilization.stabilized=true`(84프레임), `finalChunks`(144개, `storedNotEqualRecomputed`=0, `nearMatchesRequested`=true), `last30`의 `caveChanged` 전부 false와 `remainingWork` 전부 0, `tickLiveness=proven`은 모두 "안정화 후 결과"이다. 선행 조건 C2a가 어긋났으므로 C2b·C3는 미실행이고, 이 값들을 "통과"로 집계하지 않는다(가짜 통과 금지). 정본은 선행이 어긋나면 후속은 미실행으로 적고 가짜 실패/통과로 집계하지 않는다고 정한다.
2. **소비 누락(1)·재빌드 정체(1)로 쓰지 않는다.** C2b 상세 표의 1 판정 행들은 모두 "E≥1·caveChangedAtSet=true" 전제를 요구한다. 이 기록은 그 전제가 없다. 또 `last30`의 `caveChanged`가 false이고 남은 작업이 0이라 "정체"(줄지 않음) 행에도 해당하지 않고, 애초에 안정화 상한(`deadlineFrames`=600) 안에 안정화됐으므로(84프레임) 상한 초과 추적 표가 적용되는 상황이 아니다.
3. **검사 A(자연 상태) 결과로 대체하지 않는다.** 이 기록이 검사 B 자료이므로, A가 통과했더라도 B의 미검증을 덮지 않는다.
4. **수집기 결함을 게임 회귀로 쓰지 않는다**(diagnosis §4-4). 게임 판정 전에 수집기 측을 먼저 의심하는 것이 정본 순서다.

### 관측 / 추론 / 미검증
- 관측: 위 표의 값들. `E=57`과 `caveChangedAtSet=false`가 같은 기록에 공존한다. `collectorSha256`은 해시 값이 아니라 문자열 "same-as-baseline"이다(합성 예시 데이터라고 `note`에 적혀 있다. 실제 수집이라면 실제 SHA 값으로 기준선과 대조해야 한다).
- 추론: 정본 C2a 행에 따라 이 기록의 `caveChangedAtSet`은 수집 시점이 설정 직후가 아닌 것으로 해석된다(수집기 결함 후보). 게임이 단면 요청을 처리했는지(정상) 못 했는지(실패)는 이 기록으로 결정되지 않는다.
- 미검증: 조건 2(소비·안정화, C2b)와 조건 3(표본 보존, C3). `tickLiveness`는 기록에 `proven`으로 있으나, 입증 방법은 A1r2 §3.3.1 마지막 단락과 §5.6.1 HO-28에서 T3 착수 전까지 확정을 미룬 열린 항목이다. 이 기록에서 `proven`이 어떤 방법으로 입증된 값인지는 기록에 없다. 다만 이번 판정은 C2a에서 멈추므로 `tickLiveness`가 판정을 좌우하지 않는다.
- 복원(R)은 `restored=true`로 정상이다. 앞선 판정과 따로 적으며, 이것이 미검증 2를 통과로 바꾸지 않는다.

### 다음 행동(실험 하나)
수집기가 `E`와 `caveChanged`를 **같은 프레임에서, 설정 직후·다음 Tick 이전에** 읽는지 수집기 소스를 확인(읽기 전용)하고 같은 시드·슬롯·면(`seed 1900592945, slot 6, face 0,0,-1`)에서 재수집한다. 수집 시점이 정본과 다르면 수집기를 고친 뒤 재측정하고, 그 전에는 검사 B를 통과·실패 어느 쪽으로도 집계하지 않는다. 재수집에서 `E≥1`이고 `caveChangedAtSet=true`가 확보되면 그때 C2b·C3 판정으로 진행한다. 게임 코드에 검증 전용 훅은 추가하지 않는다. 이 평가에서는 실행·수집을 하지 않았다.
