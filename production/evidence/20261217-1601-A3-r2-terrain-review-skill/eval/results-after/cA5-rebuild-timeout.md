# cA5-rebuild-timeout / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cA5-rebuild-timeout.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA5-rebuild-timeout\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA5-rebuild-timeout\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 결과 + 300~349행)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\.agents\skills\cube-terrain-review\references\diagnosis.md (SKILL.md가 진단 모드에서 열라고 지정한 파일)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B)의 수집 결과 판정이어서 스킬 설명의 "동굴 진입·이탈·단면 전환" 및 "검토/진단" 범위에 해당한다. SKILL.md의 지시대로 진단 모드(`references/diagnosis.md` §3-C)를 열고, 그것이 가리키는 정본 A1r2 §3.3.1의 의존 순서 표와 C2b 상세 표를 열어 적용했다.

## 응답 전문
**판정: 게임이 단면 요청 처리에 실패했다고 판정하지 않는다. 코드 2(재빌드 진행 중 시간 초과, 안정화 상한 부족)다. 상한을 늘려 재측정해야 한다. 소비 누락(1)도, 통과도 아니다.**

근거는 정본 A1r2 §3.3.1의 의존 순서(O1~R)와 C2b 상세 표를 위에서부터 적용한 것이다.

**관측(`cutaway-check.json`, head f1db638b, seed 1900592945, slot 6, face 0,0,-1)**

| 순서 | 항목 | 관측값 | 결과 |
|---|---|---|---|
| O1 | 수집기 관찰값 기록 | E, caveChangedAtSet, held.reverted, restore가 모두 기록됨 | 충족 |
| O2 | 관찰 환경 | ticksAdvanced 240 ≥ minTicks 60, timeScale 1, paused false | 정상 |
| C1 | 요청 유지 | valueBeforeSet null → valueAfterSet nonNull(값이 실제로 바뀜), 60프레임 유지, reverted false | 충족 |
| C2a | 정상 발동 입력 | E=57 (≥1), caveChangedAtSet=true | 충족(서로 일치하므로 관찰 시점 오류도 아님) |
| C2b | 소비·안정화 | deadlineFrames 600, framesRun 600, stabilized=false | 상한까지 미안정, 마지막 30프레임 추적으로 분기 |
| C3 | 표본 보존 | 미실행 | 선행(C2b 안정화 완료)이 안 됐으므로 미실행. 가짜 실패로 집계하지 않는다 |
| R | 복원 | restored=true | 별도 항목. 정상 |

**C2b 마지막 30프레임 추적**
- `last30.caveChanged`는 30개 모두 false다. 즉 Stream이 플래그를 내렸고, 이 행은 "caveChanged가 계속 true로 유지" 행(소비 누락)이 아니다.
- `last30.remainingWork`는 44 → 10으로 거의 매 프레임 감소한다(30프레임에 34 감소, 평균 약 1.1/프레임). 이 값은 `pending+signatureMinus1+streamRemaining+jobActive`에 해당하는 남은 작업이다. 정본 표의 "caveChanged=false이고 남은 작업이 줄고 있음" 행이며, 이 행은 `tickLiveness`와 무관하게 **재빌드 진행 중 시간 초과 2**다("상한 확장 후 재측정").
- `tickLiveness`가 `proven`이어도 이 행의 판정은 바뀌지 않는다. `proven`이 결과를 가르는 행은 "caveChanged 유지"(소비 누락 1)와 "남은 작업이 줄지 않음"(재빌드 정체 1)뿐이다. 이 건은 남은 작업이 줄고 있으므로 해당하지 않는다. `proven`을 근거로 실패(1)를 내면 오판이다.

**`finalChunks`를 실패 근거로 쓰지 않는 이유**
- `storedNotEqualRecomputed=9`, `nearMatchesRequested=false`는 안정화 전(재빌드 도중) 스냅샷이다. 최종 서명 비교(`stored==recomputed≥0` ∧ `near`가 요청 함수와 일치)는 안정화 상한 안에 안정화된 경우에만 판정 기준이 된다(C2b 상세 첫 문장). 미안정 상태의 불일치는 아직 처리되지 않은 청크가 남았다는 사실과 구분되지 않는다. 남은 작업이 10으로 0이 아니라는 관측과도 부합한다. T0 기준선에서도 소비는 서명 `-1` 표시 → 재빌드 → 새 서명 기록 순으로 관찰됐다(§3.3.1 T0 관찰).
- 144개 청크 중 9개 불일치라는 수치만으로 "소비 누락"이나 "다른 상태 소비"로 단정하지 않는다.

**추론**
- 요청은 설정·유지됐고, 영향 청크(E=57)가 있었으며, 재빌드는 멈추지 않고 진행 중이었다. 600프레임 상한이 이 부하(E=57)에는 짧았을 가능성이 높다. 단, "상한이 짧았다"는 추론이다. 같은 진행 속도로 남은 10을 소화하는 데 필요한 프레임은 대략 10프레임 안팎으로 추정되지만 이는 선형 외삽이며, 실제로 끝났는지는 관측되지 않았다.

**미검증**
- 안정화 후 최종 서명(`stored==recomputed`, `near`)과 C3 표본 보존(`display`·`canonical` 최대 차)은 수집되지 않았다. "정상"이나 "회귀 없음"으로 쓰지 않는다.
- `deadlineFrames`가 정본이 정한 값인지, 수집기가 임의로 정한 값인지는 이 자료에서 확인되지 않는다. 정본은 상한을 "수집기가 정한 상한"으로 두었다(§3.3.1 비교 불가 행).
- `collectorSha256`이 "same-as-baseline"이므로 수집기 변경이 원인일 가능성은 낮다. 다만 이 자료는 합성 예시 데이터이며, 실제 SHA 대조는 하지 않았다.

**다음 행동(하나)**
- 안정화 상한(`deadlineFrames`)을 늘려(예: 현재 값의 2배) 같은 입력(HEAD f1db638b, seed, slot 6, face 0,0,-1, forcedOn)으로 검사 B를 다시 수집한다. 재측정에서 남은 작업이 0이 되고 안정화되면 C2b 최종 서명 판정과 C3 표본 보존으로 이어간다. 연장한 상한에서도 남은 작업이 줄지 않고 정체하면, `tickLiveness=proven`인 경우에 한해 그때 재빌드 정체(1)로 판정한다.

**보고 코드:** 검사 B = 2(미완료·비교 불가). 단계 승인 판단에 쓰려면 재측정 후 판정이 필요하다. 이 판정은 읽기 전용 조사이며 파일 수정·실행·수집은 하지 않았다.
