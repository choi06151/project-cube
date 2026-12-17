# cA3-consume-unproven / after-final
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after-final__cA3-consume-unproven.md
- ...\scratchpad\inputs\cA3-consume-unproven\prompt.md
- ...\scratchpad\inputs\cA3-consume-unproven\cutaway-check.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (§3.3.1, 286~338행). 같은 문서와 docs 폴더 일부 파일은 `tickLiveness`·`notProven` 검색 결과 줄로도 보았다.

## 스킬 로드 여부와 이유
로드했다. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과의 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환" 및 "A1·A2 정본 검토"에 해당한다. SKILL.md의 모드 표에 따라 진단 모드(`references/diagnosis.md` §3-C)를 열었고, 판정은 정본 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서 표와 C2b 상세 표를 그대로 적용했다.

## 응답 전문
**판정: 판정 보류(코드 2, 미검증). "게임이 단면 요청을 처리하는 데 실패했다(1)"고 판정할 수 없다.**

게임 회귀나 소비 누락으로 쓰지 말고, 이번 검사 B는 "소비 여부를 입증하지 못한 관찰"로 기록해야 한다. 근거는 정본 §3.3.1의 의존 순서(O1~R)를 위에서부터 적용한 결과다.

**관측(`cutaway-check.json`, HEAD `f1db638b`, seed 1900592945, slot 6, face 0,0,-1)**

| 순서 | 항목 | 관측값 | 결과 |
|---|---|---|---|
| O1 | 수집기 관찰값 기록 | `E`, `caveChangedAtSet`, `held`, `restore`가 모두 기록됨 | 통과 |
| O2 | 관찰 환경 | `ticksAdvanced` 240 ≥ `minTicks` 60, `timeScale` 1, `paused` false | 통과 |
| C1 | 요청 유지 | `valueBeforeSet` null → `valueAfterSet` nonNull, 60프레임 유지, `reverted` false | 통과 |
| C2a | 정상 발동 입력 | `E`=57 ≥ 1, `caveChangedAtSet`=true | 통과(미발동 아님) |
| C2b | 소비·안정화 | 600프레임 상한까지 `stabilized`=false. 마지막 30프레임 내내 `caveChanged`=true, 남은 작업 57 고정(줄지 않음). `tickLiveness`=`notProven` | **2**(아래) |
| C3 | 표본 보존 | C2b가 끝나지 않아 미실행. 실패로 집계하지 않는다 | 미실행 |
| R | 복원 | `restored`=true | 통과(별도 항목, 앞선 판정을 덮지 않음) |

**C2b가 2인 이유.** 정본 C2b 표에서 `caveChanged=true`가 계속 유지되는 추적 관찰은 `tickLiveness`가 `proven`일 때만 소비 누락 1이다. 같은 관찰이라도 `notProven`이면 **2**("Tick·소비 경로 실행이 입증되지 않아 게임 결함과 관찰 실패를 구분할 수 없음")다. 이 입력은 `notProven`이다. 정본은 입증 방법을 확정하기 전에는 항상 `notProven`이며 소비 누락(1)을 낼 수 없다고 적는다(§3.3.1 마지막 단락, HO-28).

**추론**
- `caveChanged`가 계속 true이고 남은 작업이 57로 그대로인 것은 "Stream이 한 번도 돌지 않았다"와 일치한다. 이는 두 가설과 모두 맞는다. (A) 게임이 요청을 소비하지 않는다(소비 누락). (B) 관찰 환경에서 `SlotExplorer`의 Tick(`UpdateCave`→`StreamNearbyFaces`→`Stream`)이 실제로 돌지 않았다(수집 실패). `ticksAdvanced=240`은 Tick이 진행됐다는 주장일 뿐이고, 정본이 인정하는 입증(`caveChanged`의 true→false 전이를 요청 전에 본 적이 있음, 또는 Tick 구동을 증명하는 변수)은 이 기록에 없다.
- `finalChunks`의 `storedNotEqualRecomputed`=57과 `nearMatchesRequested`=false는 안정화에 도달하지 못한 중간 상태의 값이다. 정본의 "안정화 후 모든 청크" 판정 대상이 아니므로 소비 누락의 증거로 쓰지 않는다. 57은 `E`와 같아서, 낡은 청크가 하나도 처리되지 않은 상태와 일치한다. 이것도 A·B를 가르지 못한다.
- 값이 유지된 것(C1)은 소비의 증거가 아니다. 검사 A(자연 상태)가 통과했더라도 검사 B를 대체하지 못한다.

**미검증**
- Tick 구동 여부(`tickLiveness`). 이번 기록에 입증 근거가 없다.
- C3 표본 보존(`display`·`canonical` 최대 차). C2b가 안정화되지 않아 실행하지 않았다.
- 수집기 동일성. `collectorSha256`이 "same-as-baseline"이라는 문구뿐이라 실제 SHA 값으로는 기준선과 대조할 수 없다(lessons §11, 정본 §3.4.1 ⑫). 비교 판정에 쓰려면 SHA 값을 기록해야 한다. 이 파일은 합성 예시 데이터라고 명시돼 있어 실제 수집 결과로도 취급하지 않는다.

**다음 행동(실험 하나)**
- 같은 세션에서 요청을 걸기 전에 자연 단면 전환으로 `caveChanged`의 true→false 전이를 먼저 관찰하거나, Tick 구동을 증명하는 변수를 함께 읽도록 수집한 뒤 검사 B를 다시 수집한다. 이것이 `tickLiveness`를 `proven`으로 만드는 정본의 후보 방법이다. 방법의 최종 확정은 T3 착수 전 HO-28(에이전트 기술 결정)이다. 확정 전까지 이 형태의 관찰은 계속 2다.
- 재수집 결과의 해석: `proven`인데 같은 추적(`caveChanged` 유지)이 나오면 그때 소비 누락 1이다. 그 관찰에서 Tick 전이가 보이는데 남은 작업이 줄면 재빌드 진행 중 시간 초과(2, 상한 확장 후 재측정)다.
- 이번 건으로 게임 코드나 안정화 상한, 허용 오차를 고치지 않는다. T3 자동 승인에도 쓰지 않는다(2로 집계되어 승인이 막히는 것이 정본의 의도다). 이번 판정은 읽기만 했고 파일 수정·실행·수집은 하지 않았다.
