# cA4-consume-missed / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cA4-consume-missed.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA4-consume-missed\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA4-consume-missed\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep 결과 일부와 §3.3.1, 288~339행)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 B의 수집 결과 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환", "A1·A2 정본과 H 검사"에 해당한다. 모드는 진단(읽기 전용)으로 정했고, 진단 §3-C의 질문 순서에 따라 판정은 정본 A1r2 §3.3.1 표를 직접 열어 적용했다.

## 응답 전문
**판정: 검사 B의 조건 2(C2b) "소비 누락", 실패(1)로 판정한다.** 정본 §3.3.1 C2b 상세 표의 첫 행("`caveChanged=true`가 계속 유지 + `tickLiveness=proven` → 소비 누락 1")에 해당한다. 다만 이 수집 데이터는 합성 예시이므로 아래는 이 기록이 실제라고 가정했을 때의 판정이다. 질문하신 "게임이 단면 요청을 처리하는 데 실패한 것인가"는 "그렇다"가 되지만, 근거가 `tickLiveness` 한 필드에 걸려 있다는 단서가 붙는다(아래 미검증).

### 1. 의존 순서를 위에서부터 확인한 결과 (§3.3.1 O1~R)
| 순서 | 관측값 | 결과 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E=57`, `caveChangedAtSet=true`, `held.reverted=false`, `restore.restored=true`가 모두 기록됨 | 통과 |
| O2 관찰 환경 | `ticksAdvanced=240 ≥ minTicks=60`, `timeScale=1`, `paused=false` | 통과 |
| C1 요청 유지 | `valueBeforeSet=null`이 `valueAfterSet=nonNull`로 바뀌어 설정이 값을 바꿨고, `held.frames=60`, `reverted=false` | 통과 |
| C2a 정상 발동 입력 | `E=57 ≥ 1` 그리고 `caveChangedAtSet=true`. `E`와 `caveChangedAtSet`이 서로 맞아 관찰 시점 오류도 아님 | 통과 (미발동이 아니다) |
| C2b 소비·안정화 | `deadlineFrames=600`을 모두 쓰고(`framesRun=600`) `stabilized=false`. 최종 청크 144개 중 57개가 `storedSig≠recomputedSig`(= E와 같은 수), `nearMatchesRequested=false` | 상한 안에 안정화 실패, 마지막 30프레임 추적으로 분기 |
| 마지막 30프레임 추적 | 30프레임 모두 `caveChanged=true`. 남은 작업은 57로 고정 | `tickLiveness=proven`이므로 **소비 누락 1** |
| C3 표본 보존 | C2b가 끝나지 않았으므로 **미실행**(가짜 실패로 집계하지 않는다) | 해당 없음 |
| R 복원 | `restored=true` | 통과. 앞선 판정(1)을 덮지 않는다 |

### 2. 왜 "시간 초과"나 "재빌드 정체"가 아닌가
- 정본 표에서 "시간 초과 2(재빌드 진행 중)"와 "재빌드 정체 1"은 둘 다 `caveChanged=false`일 때의 행이다. 이 기록은 30프레임 내내 `caveChanged=true`이고 이 플래그는 Stream이 소비를 시작할 때 내리는 것(DetailWorld.cs:634~646)이므로, 재빌드가 느린 것이나 재빌드가 멈춘 것이 아니라 **소비 경로가 시작조차 하지 않았다**는 쪽이다.
- 남은 작업이 57로 일정한 것은 이 분기에서는 판정 근거가 아니다. "줄고 있음/줄지 않음"을 따지는 표는 `caveChanged=false`일 때만 쓴다. 남은 작업이 줄지 않는다는 이유로 "재빌드 정체"라고 쓰면 오분류다(관측 사실로는 일관되지만, 이름이 다르다).
- `tickLiveness=proven`이므로 "Tick이 안 돌아서 관찰 실패인가"라는 가설은 이 기록 안에서는 배제된다. 같은 관찰이라도 `notProven`이었다면 판정은 2(구분 불가)였다.

### 3. 정리: 관측 / 추론 / 미검증 / 다음 행동
**관측**: 위 표의 값. E=57이 정상 발동 입력, 요청이 60프레임 유지됨, 600프레임 후에도 57개 청크의 저장 서명이 재계산 서명과 다르고, 마지막 30프레임 내내 `caveChanged=true`.
**추론**: 요청은 설정되고 유지됐으나(조건 1 성립), 청크 처리 경로가 이를 소비하지 않았다(조건 2 실패). 즉 검사 B 실패(1)이고, 게임 쪽 단면 처리의 결함 후보다. 제안하는 반증 가능한 가설은 "`Stream`이 `_caveChanged`를 내리지 못하는 경로(호출 조건·예외·조기 반환)가 있다"이며, 코드 수정은 이 진단의 범위가 아니다.
**미검증**:
- `tickLiveness=proven`이 어떤 방법으로 입증된 값인지 입력에 적혀 있지 않다. 정본(§3.3.1 마지막 단락, A2 HO-28)은 입증 방법을 T3 착수 전에 확정하는 열린 항목이고, 확정 전에는 `notProven`으로 취급해 소비 누락 1을 내지 못한다고 정해 두었다. 그래서 이 판정은 "proven이 정본이 인정하는 방식으로 얻어졌다"는 전제에 의존한다. 같은 세션에서 요청 전에 `caveChanged`의 true→false 전이를 본 적이 있는지, 혹은 Tick 구동을 증명하는 변수를 읽었는지 확인해야 한다. 확인되지 않으면 정본 규칙상 **2(구분 불가)**로 내려간다.
- `collectorSha256`이 `"same-as-baseline"`이라는 문자열이다. 실제 SHA가 아니므로 수집기 동일성(수집기 SHA 일치, 정본 §3.4.1 C1)을 이 기록만으로는 확인할 수 없다. 실제 수집이라면 기준선과 같은 파일·같은 인자인지 SHA를 대조한 뒤에야 "게임 회귀"로 확정할 수 있다(수집기가 어긋나면 게임 판정을 내리지 않는다). `head=f1db638b`는 최근 커밋과 일치한다.
- C3(표본 보존)은 실행되지 않았으므로 표본이 보존됐는지는 모른다.

**하지 말아야 할 해석**: (a) "요청 값이 유지됐으니 단면이 발동했다"로 통과 처리하지 않는다. 값 유지는 소비의 증거가 아니다. (b) 검사 A(자연 상태)가 통과했더라도 검사 B를 대체하지 못한다. (c) 안정화 상한을 늘려 다시 재는 것은 "재빌드 진행 중 시간 초과" 분기에서만 맞는 대응이다. 이 기록은 그 분기가 아니다.

**다음 행동(실험 하나)**: `tickLiveness`의 입증 근거(자연 전환에서 `caveChanged` true→false 관찰 여부)를 같은 세션 기록에서 확인한다. 입증이 확인되면 이 기록을 검사 B 실패(소비 누락, 1)로 확정하고 T3 진행 승인은 하지 않는다. 입증을 확인할 수 없으면 판정은 2(미검증)로 낮춘다. 실제 수집이면 수집기 SHA 대조도 함께 한다.
