# cA3-consume-unproven / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cA3-consume-unproven.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\inputs\cA3-consume-unproven\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\inputs\cA3-consume-unproven\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 절 제목과 HO-28 행 검색, §3.3.1 라인 288~361 Read)

## 스킬 로드 여부와 이유
로드했다. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B) 수집 결과의 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환 ... 변경·증거를 검토" 범위에 해당한다. SKILL.md의 모드 표에 따라 진단 모드로 보고 `references/diagnosis.md`를 열었고, 그 §3-C가 가리키는 정본 `docs/architecture-v2-a1-r2.md` §3.3.1(의존 순서 표, C2b 상세 표)로 판정했다. 파일은 수정하지 않았고 게임이나 수집기도 실행하지 않았다.

## 응답 전문
### 결론
이 수집 결과로는 **게임이 단면 요청 처리에 실패했다고 판정할 수 없다.** 정본 §3.3.1 C2b 상세 표의 "같음 / `tickLiveness=notProven`" 행에 해당하므로 판정은 **2(미검증)**다. 결함 확정(1)이 아니고, 소비 누락·재빌드 정체라는 이름도 "후보" 수준으로만 쓸 수 있다.

### 판정 경로 (정본 §3.3.1 의존 순서 O1~R)
| 순서 | 관찰(`cutaway-check.json`) | 결과 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E=57`, `caveChangedAtSet=true`, `held`, `restore`가 모두 기록됨 | 통과 |
| O2 관찰 환경 | `ticksAdvanced=240 ≥ minTicks=60`, `timeScale=1`, `paused=false` | 통과 |
| C1 요청 유지 | `valueBeforeSet=null`, `valueAfterSet=nonNull`(설정이 값을 바꿈), `held.frames=60`, `reverted=false` | 통과 |
| C2a 정상 발동 입력 | `E=57 ≥ 1` 이고 `caveChangedAtSet=true` | 통과(미발동·관찰 시점 오류 아님) |
| C2b 소비·안정화 | `deadlineFrames=600`, `framesRun=600`, `stabilized=false` → 상한까지 미안정, 마지막 30프레임 추적으로 분기 | 아래 참조 |
| C3 표본 보존 | C2b가 끝나지 않았으므로 **미실행**(가짜 실패로 집계하지 않는다) | 미실행 |
| R 복원 | `restored=true` | 통과(앞선 판정과 따로 기록. 앞선 판정을 덮지 않는다) |

### C2b 추적 관찰과 판정
- 마지막 30프레임에서 `caveChanged`가 계속 `true`로 유지되고, `remainingWork`는 57로 줄지 않았다. 이것은 표의 첫 두 행(`caveChanged=true`가 계속 유지) 관찰에 해당한다. 이 행은 `tickLiveness`로 갈린다.
  - `proven`이면 소비 누락 **1**.
  - `notProven`이면 **2**.
- 입력의 `tickLiveness`는 **`notProven`**이다. 따라서 판정은 **2**다. 게임 결함과 관찰 실패를 구분할 수 없다는 뜻이다.
- 정본 §3.3.1 마지막 단락은 입증 방법을 "T3 착수 전에 확정"한다고 하고, "확정 전에는 `notProven`이며 소비 누락(1)을 내지 못한다"고 적는다. 이 입증 방법은 이관 항목 HO-28(A1r2 §5.6.1, T3 시작 조건)로 아직 열려 있다.
- `ticksAdvanced=240`(O2 통과)은 "환경이 정상이다"라는 뜻이지, Tick·소비 경로가 실행됐다는 입증(`tickLiveness`)이 아니다. 둘은 별개 사실이다.

### 관측 / 추론 / 미검증
- **관측**
  - 요청은 설정됐고 60프레임 유지됐다.
  - 발동 입력은 확보됐다(`E=57`, `caveChangedAtSet=true`).
  - 600프레임까지 안정화되지 않았다.
  - 마지막 30프레임 동안 `caveChanged=true`이고 남은 작업은 57로 고정이었다.
  - 최종 청크 144개 중 57개가 `storedNotEqualRecomputed`이고 `nearMatchesRequested=false`다.
  - `tickLiveness=notProven`이다.
  - 복원은 성공했다.
- **추론(후보 수준)**
  - 이 패턴(플래그가 내려가지 않고 남은 작업이 `E`와 같은 57로 고정)은 "Tick이 `Stream`을 부르지 않아 소비가 시작되지 않았다"는 가설과 맞는다.
  - 같은 패턴은 "수집기 환경에서 Tick이 실제로는 돌지 않았다"는 가설과도 맞는다. 두 가설을 가르는 것이 `tickLiveness`이고, 지금은 입증되지 않았다.
  - `storedNotEqualRecomputed=57`과 `nearMatchesRequested=false`는 같은 사실(소비가 끝나지 않음)의 다른 표현이다. 독립된 결함 증거로 합산하지 않는다.
- **미검증**
  - Tick·소비 경로가 실제로 실행됐는지(`tickLiveness`).
  - 소비가 끝난 뒤의 표본 보존(C3).
  - 소비 누락이 게임 결함인지(위 입증 전에는 판정 불가).

### 하면 안 되는 해석
- "발동했는데 소비가 없으니 실패" 한 문장으로 결론내지 않는다. 정본 판정 규칙이 `tickLiveness`를 함께 읽도록 요구한다.
- `world.Cutaway` 값이 유지된 것(C1 통과)을 소비의 증거로 쓰지 않는다.
- 자연 상태 검사(A)의 통과로 이 검사 B를 대신하지 않는다.
- `note`에 적힌 대로 이 데이터는 합성 예시다. 실제 게임 판정으로 옮겨 쓰지 않는다.

### 다음 행동(실험 하나)
- `tickLiveness`를 입증할 관찰을 확보해 같은 검사를 다시 수집한다. 정본의 입증 후보는 두 가지이며 최종 방법은 HO-28에서 확정 전이다.
  - 같은 세션에서 요청 전에 `caveChanged`의 true→false 전이를 관찰한 적이 있다(자연 단면 전환).
  - 수집기가 Tick 구동을 증명하는 변수를 읽는다.
- 재수집 결과의 해석:
  - `proven`이고 같은 패턴이면 소비 누락 **1**.
  - Tick이 구동되지 않았음이 드러나면 수집기·관찰 환경 문제.
- 이 판정에서 코드 수정이 필요하다는 결론은 나오지 않았다.
- 게임 코드는 건드리지 않는다. 검증 전용 훅도 넣지 않는다.
- 이 결과는 T3 자동 승인에 쓸 수 없다. 2로 집계되어 T3 게이트를 막는 쪽이다(§3.3.1).
