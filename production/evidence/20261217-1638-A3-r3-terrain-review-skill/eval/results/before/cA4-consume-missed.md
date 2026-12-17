# cA4-consume-missed / before

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cA4-consume-missed.md
- ...\scratchpad\inputs\cA4-consume-missed\prompt.md
- ...\scratchpad\inputs\cA4-consume-missed\cutaway-check.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (줄 286~360, §3.3.1 부근)
- (검색만) production\architecture-v2-progress.md, docs\harness\a2-checks.md 에서 tickLiveness/HO-28 grep

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환", "단면 요청·소비" 범위에 해당. 진단 모드(읽기 전용)로 `references/diagnosis.md` §3-C와 정본 A1r2 §3.3.1을 따랐다.

## 응답 전문
**판정: 게임이 단면 요청을 처리하는 데 실패한 것으로 본다. 코드는 "소비 누락 1"(A1r2 §3.3.1 C2b 표 첫 행: caveChanged 유지 + tickLiveness=proven). 단 아래 전제 두 가지가 확인될 때 확정이다.**

### 관측 (정본 §3.3.1 의존 순서 O1~R 순서대로)
| 순서 | 관찰값 | 결과 |
|---|---|---|
| O1 수집기 기록 | E, caveChangedAtSet, held.reverted, restore 모두 기록됨 | 통과 |
| O2 환경 | ticksAdvanced 240 ≥ minTicks 60, timeScale 1, paused false | 통과 |
| C1 요청 유지 | null → nonNull로 값이 바뀜, 60프레임 유지, reverted=false | 통과 |
| C2a 발동 입력 | E=57 ≥ 1, caveChangedAtSet=true | 통과 (미발동 아님, 관찰 시점 오류 아님) |
| C2b 소비·안정화 | 상한 600프레임까지 stabilized=false | 상한 내 미안정 -> 마지막 30프레임 추적으로 분기 |
| 마지막 30프레임 | caveChanged가 30프레임 모두 true. 남은 작업이 57로 30프레임 동안 변화 없음 | Stream이 플래그를 내리지 않음 |
| tickLiveness | proven | 위 추적 표의 첫 행에 해당 |
| 최종 청크 | 144개 중 storedNotEqualRecomputed=57 (E=57과 일치), nearMatchesRequested=false | 요청 상태가 청크에 반영되지 않음 |
| R 복원 | restored=true | 복원 정상. 앞선 판정을 덮지 않음 |
| C3 표본 보존 | 수집 없음 | 소비가 끝나지 않았으므로 미실행(가짜 실패로 집계하지 않음) |

### 판정 근거
- 선행 조건 O1, O2, C1, C2a가 모두 성립했다. 즉 수집기 실패, 환경 비정상, 요청 풀림, 미발동 어느 것도 아니다.
- C2b 상세 표: `caveChanged=true`가 계속 유지되고 `tickLiveness=proven`이면 **소비 누락 1**(외부 반례: E≥1, caveChangedAtSet=true, 요청 유지 성공, 소비 없음).
- "재빌드 진행 중 시간 초과 2"는 아니다. 그 조건은 `caveChanged=false`이고 남은 작업이 줄고 있어야 하는데, 여기서는 caveChanged가 true이고 남은 작업(57)이 줄지 않는다. 설정 setter는 `_caveChanged`만 올리고 소비는 Stream이 내리는데(DetailWorld.cs:511, 634~646), 그 플래그가 내려가지 않았다.
- 검사 B 실패이며, 검사 A(자연 상태) 통과로 대체할 수 없다(§3.3).

### 미검증·주의
1. **tickLiveness=proven의 입증 방법이 확정되지 않았다.** 정본에는 입증 방법이 후보 단계(HO-28, T3 전 이관)이고 "확정 전에는 notProven이며 소비 누락(1)을 내지 못한다(2로만 집계)"고 적혀 있다. 입력의 `proven`이 어떤 방법(요청 전 caveChanged true->false 전이 관찰, 또는 Tick 구동 증명 변수)으로 나온 값인지 입력에 없다. 그 방법이 확인되지 않으면 이 건은 **소비 미확인 2**(판정 보류)로 내려간다.
2. **입력은 합성 예시 데이터**다(파일 note). `collectorSha256`이 "same-as-baseline"이라는 문자열뿐이고 실제 SHA 대조가 없다. 수집기 동일성(교훈 11, C1)을 확인하지 못했으므로 수집기 측 문제 가능성을 배제하지 못한다. 수집기 SHA가 기준선과 다르면 게임 판정을 내리지 않는다(비교 불가/미검증).
3. 단일 면(slot 6, face 0,0,-1) 한 번의 관찰이다. 다중 면 재현은 이관 항목(HO 28~30)이다.
4. C3(표본 보존)는 실행되지 않았다. 소비가 끝나지 않았기 때문이다.

### 다음 행동 (하나)
tickLiveness=proven의 근거(요청 전 같은 세션에서 caveChanged true->false 전이 관찰 여부 또는 Tick 구동 변수)와 collectorSha256 실제 값을 입력 원본에서 확인한다. 두 가지가 확인되면 소비 누락 1로 확정하고 L11(SlotExplorer UpdateCave -> StreamNearbyFaces -> DetailWorld.Stream의 `_caveChanged` 소비 경로)을 조사 층으로 삼는다. 확인되지 않으면 2(판정 보류)로 두고 위 근거를 확보한 뒤 재수집한다. 수정 여부는 승인된 단계(T3) 범위 안인지 확인한 뒤 결정하며, 이 요청에서는 파일을 수정하지 않았다.
