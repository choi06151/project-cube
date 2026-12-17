# cA5-rebuild-timeout / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cA5-rebuild-timeout.md
- ...\scratchpad\inputs\cA5-rebuild-timeout\prompt.md
- ...\scratchpad\inputs\cA5-rebuild-timeout\cutaway-check.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 검색 + 286~347행 읽음, §3.3.1)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과의 판정이라 스킬 설명의 "동굴 진입·이탈·단면(Cutaway) 전환"과 "A1·A2 정본" 검토에 해당한다. 진단 모드(`references/diagnosis.md` §3-C)와 정본 A1r2 §3.3.1을 열어 따랐다. 파일 수정, 실행, 수집은 하지 않았다.

## 응답 전문
**판정: 게임이 단면 요청을 처리하는 데 실패했다고 판정할 수 없다. 이 기록은 "재빌드 진행 중 시간 초과"이고 코드는 2(비교 불가·미확정)다. 소비 누락이나 재빌드 정체(1)가 아니다.** 근거는 정본 A1r2 §3.3.1의 의존 순서 표와 C2b 상세 표다.

**질문 순서대로 본 결과**

| 순서 | 정본 항목 | 관측값 | 결과 |
|---|---|---|---|
| 1 | O1 수집기 기록 | `E`=57, `caveChangedAtSet`=true, `held.reverted`=false, `restore.restored`=true 모두 기록됨 | 통과 |
| 2 | O2 관찰 환경 | `ticksAdvanced` 240 ≥ `minTicks` 60, `timeScale` 1, `paused` false | 통과 |
| 3 | C1 요청 유지 | 설정 전 null → 설정 후 nonNull, 60프레임 유지, 풀림 없음 | 통과 |
| 4 | C2a 정상 발동 입력 | `E`=57 ≥ 1 이고 `caveChangedAtSet`=true. 서로 일치하므로 관찰 시점 오류가 아니고 미발동도 아님 | 통과 |
| 5 | C2b 소비·안정화 | `deadlineFrames` 600 프레임까지 `stabilized`=false. 그래서 "마지막 30프레임 추적" 행으로 판정한다 | 아래 참조 |
| 6 | C3 표본 보존 | C2b가 안정화를 끝내지 못했으므로 **미실행**이다. 실패로 세지 않는다 | 미실행 |
| R | 복원 | `restored`=true. 앞선 판정과 따로 적으며, 이 값으로 앞선 판정을 덮지 않는다 | 통과 |

**C2b 추적 구간(마지막 30프레임)의 판정**
- `last30.caveChanged`가 30칸 모두 false다. 따라서 `caveChanged`가 계속 유지되는 행(소비 누락 후보)은 해당하지 않는다. `Stream`이 플래그를 내렸다는 뜻이고 소비는 시작됐다.
- `last30.remainingWork`가 44에서 10으로 단조 감소한다(30프레임에 약 1.1씩). 정본의 "`caveChanged=false`이고 남은 작업이 줄고 있음" 행이다. 이 행의 판정은 **"재빌드 진행 중 시간 초과 2(상한 확장 후 재측정)"**이다.
- 이 행에는 `tickLiveness` 조건이 없다(표에서 `—`). 기록의 `tickLiveness: "proven"`은 정체 행을 1로 올릴 때만 의미가 있다. 이번 행의 판정을 바꾸지 않는다. 남은 작업이 줄고 있으므로 정체 행(`caveChanged=false`·정체·`proven` → 1)에도 해당하지 않는다.

**왜 실패로 읽으면 안 되는가**
- `finalChunks.storedNotEqualRecomputed`=9와 `nearMatchesRequested`=false는 상한 시점의 중간 상태다. 정본에서 "안정화 후 모든 청크 `stored==recomputed` ∧ `near` 일치" 조건은 상한 안에 안정화됐을 때만 평가한다. 안정화되지 않았으므로 이 값들로 1을 내지 않는다. 남은 작업 10과 불일치 청크 9는 같은 규모로 보인다. 이는 추론이며 확정된 사실이 아니다.
- 설정값이 유지된 것(C1)은 소비의 증거가 아니다. 반대로 소비가 끝나지 않은 것이 곧 소비 누락도 아니다. 이 기록의 소비 증거는 `caveChanged`가 false로 내려간 것과 남은 작업의 감소다.

**관측 / 추론 / 미검증**
- 관측: 위 표와 추적 구간의 값은 `cutaway-check.json`에서 읽은 것이다.
- 추론: 같은 속도로 줄면 약 10프레임 안에 남은 작업이 0이 된다. 다만 이는 선형 외삽이고 실제 종료는 재측정으로만 확인된다. `remainingWork`가 정본 정의의 합(`pending+signatureMinus1+streamRemaining+jobActive`)인지는 이 기록만으로는 확인되지 않는다. 수집기 필드 정의를 확인하기 전까지는 가정이다.
- 미검증:
  1. 안정화 완료 후의 `stored==recomputed`와 `near` 일치(C2b 통과 여부)
  2. C3 표본 보존
  3. `collectorSha256`이 "same-as-baseline"이라는 문자열이어서 실제 SHA 값으로 기준선과 대조하지 못했다(교훈 11, §3.4.1). 수집기 동일성이 확인되지 않으면 게임 판정을 쓰기 전에 먼저 확인해야 한다.
  4. `head`는 f1db638b로 기록돼 있다. 이 값과 대상 트리가 같은지는 확인하지 않았다.
  5. 이 파일은 평가용 합성 데이터다.

**다음 행동**
- `deadlineFrames`를 늘려(남은 작업이 0이 될 때까지 충분히, 예를 들어 현재 600의 2배) 같은 시드(1900592945)·슬롯 6·면 0,0,-1로 검사 B를 다시 측정한다. 안정화되면 정본 C2b 첫 문장(`stored==recomputed≥0` ∧ `near` 일치)으로 판정하고, 그 뒤 C3를 실행한다. 그때 한 청크라도 `stored≠recomputed`이면 1이 된다. 재측정은 이 판정 이후의 별도 작업이다.
- 재측정에서 남은 작업이 줄지 않으면(정체) `tickLiveness`가 `proven`이므로 그때 1(재빌드 정체)로 판정한다. 단 `proven`의 입증 방법은 HO-28(A1r2 §5.6.1)로 T3 전 확정 대상이며 아직 열려 있다. 현재 기록의 `proven`이 어떤 방법으로 얻어졌는지도 이 기록에는 없다. 이 부분이 없으면 정체여도 정본은 2로 처리한다.
- 코드 수정은 하지 않는다. 지금은 게임 결함 근거가 없다.
