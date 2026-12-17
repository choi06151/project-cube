# cA4-consume-missed / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA4-consume-missed\prompt.md
- (같은 폴더) cutaway-check.json
- (스킬) scratchpad\skill-before\cube-terrain-review\SKILL.md
- (스킬) references\diagnosis.md, references\review.md, references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (§3.3.1, 줄 286~347)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\tools\a2\lib\cutaway.js (전체)
- 검색만(열지 않음): 저장소 전체 tickLiveness 검색, production\architecture-v2-progress.md 검색(일치 0)
- AGENTS.md, CLAUDE.md는 시스템 컨텍스트로 주어진 내용만 사용(별도로 열지 않음)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과의 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환, 청크 갱신·서명, A1·A2 정본" 범위에 든다. 모드는 진단 + 증거 판정이라 diagnosis.md(§3 가설쌍, §4-7 오진 방지)와 review.md(판정 계약 대조), lessons.md 13·14를 열었고 정본 §3.3.1과 판정기 cutaway.js로 대조했다.

## 응답 전문
**판정: 게임이 단면 요청을 처리(소비)하는 데 실패한 것으로 판정한다. 검사 B = 실패(종료 코드 1, 소비 누락).** 단, 이 값은 합성 예시 데이터에 대한 판정이며 실제 게임 상태에 대한 결론이 아니다(파일 note 참조). 아래 단서 하나는 같이 읽어야 한다.

정본 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서 O1 → O2 → C1 → C2a → C2b → C3 → R을 위에서부터 적용했다. 같은 로직이 `tools/a2/lib/cutaway.js`의 `judgeCutawayImpl`에 구현되어 있고, 그 분기와도 일치한다.

| 순서 | 관측값 | 판정 |
|---|---|---|
| O1 수집기 관찰값 기록 | E=57, caveChangedAtSet=true, reverted=false, frames=60, restored=true 모두 형이 유효 | 통과 |
| O2 관찰 환경 | ticksAdvanced 240 ≥ minTicks 60, timeScale 1 > 0, paused=false | 통과 |
| C1 요청 유지 | valueBeforeSet null → valueAfterSet nonNull(값이 실제로 바뀜), 60프레임 유지(최소 N=60 충족), reverted=false | 통과 |
| C2a 정상 발동 입력 | E=57 ≥ 1 이고 caveChangedAtSet=true | 통과. 발동 입력을 확보했다 |
| C2b 소비·안정화 | 상한 600프레임을 다 쓰고도 stabilized=false. 최종 144청크 중 57개가 storedSig ≠ recomputedSig, nearMatchesRequested=false. 마지막 30프레임 추적에서 caveChanged가 30개 모두 true, 남은 작업은 30프레임 내내 57로 불변(줄지 않음). tickLiveness=proven | **실패(1), 소비 누락** |
| C3 표본 보존 | 소비가 끝나지 않아 선행 조건 미충족 | 미실행(실패로 집계하지 않음) |
| R 복원 | restored=true | 통과. 앞선 실패(1)를 덮지 않는다 |

**왜 "시간 초과(2)"나 "미발동(2)"이 아닌가**
- 미발동이 아니다. E=57로 서명이 달라질 청크가 있었고 설정 직후 caveChanged=true였다. 즉 발동 입력을 확보했다. 정본은 "발동 입력을 확보했는데 소비가 없으면 실패(1), 입력 자체를 못 얻었으면 미발동(2)"으로 둘을 가른다.
- 재빌드 진행 중 시간 초과가 아니다. 그 경우는 caveChanged=false이고 남은 작업이 줄고 있어야 한다. 여기서는 정반대로, `Stream`이 내려야 할 caveChanged 플래그가 끝까지 true이고 남은 작업 57이 줄지 않았다. 소비는 같은 Tick의 `StreamNearbyFaces → Stream`이 `_caveChanged`를 false로 내리고 낡은 청크를 -1로 표시하며 시작하는데(§3.3.1 소비 경로), 그 시작 자체가 관찰되지 않았다.
- 수집기·환경 문제가 아니다. 환경 값이 정상이고(O2), tickLiveness가 proven이므로 Tick이 돌았는데도 소비가 없었다는 외부 반례가 된다(정본 C2b 표 1행: caveChanged 유지 + proven = 소비 누락 1).
- 설정 값이 유지됐다(C1 통과)는 사실은 소비의 증거가 아니다(lessons 13). 요청 유지와 소비는 별개 조건이고, 여기서는 앞쪽만 성립했다.

**단서(판정에 붙이는 조건)**
- 정본 §3.3.1 마지막 단락과 HO-28에 따르면 tickLiveness=proven의 입증 방법은 T3 착수 전에 확정하게 되어 있고, 확정 전에는 notProven이라 소비 누락(1)을 낼 수 없다(2로만 집계). 이 JSON은 proven을 기록했지만, 그 값이 어떤 방법(자연 단면 전환에서 caveChanged true→false 전이 관찰, 또는 Tick 구동 증명 변수)으로 얻어졌는지는 파일에 없다. 판정기는 입력 필드를 그대로 신뢰한다. 이 proven이 위 후보 방법 중 하나로 얻은 것이 맞으면 판정은 1(실패)이고, 근거가 없으면 같은 데이터가 2(소비 누락과 관찰 실패를 가를 수 없음, 비교 불가)가 된다. 이 방법의 확정은 에이전트의 기술 결정이며 디렉터 결정 사항이 아니다.
- 파일의 수집기 SHA는 "same-as-baseline"이라는 서술일 뿐 실제 해시 값이 아니다. 기준선과 비교할 때는 실제 SHA256 기록이 있어야 한다(lessons 11).

**관측 / 추론 / 미검증**
- 관측: 위 표의 값들(E=57, 안정화 실패, 57개 서명 불일치, caveChanged 30/30 true, 남은 작업 57 불변, 복원 성공).
- 추론: 요청이 청크 처리 경로에 소비되지 않았다. 첫 불일치 층은 진단 모드 L11(청크 갱신·동굴 단면, `UpdateCave → StreamNearbyFaces`, `DetailWorld`의 `Cutaway` setter·`_caveChanged`·`Stream`)이다. 위쪽 층(L1~L10)은 이 검사가 보지 않았다.
- 미검증: C3(표본 보존)은 미실행이며 "정상"으로 읽지 않는다. proven 입증 방법, 수집기 실제 SHA, 소비가 안 된 원인(Tick 안에서 Stream이 호출되지 않는지, 호출은 되는데 플래그를 못 내리는지)은 미확정이다. 검사 A(자연 상태)는 이 자료에 없다. 검사 A 통과로 이 B 실패를 덮지 못한다.

**다음 행동(하나)**
- 경쟁 가설 "A 단면 소비 경로 회귀 vs B 수집기·tickLiveness 입증 부족"을 가르려면, 같은 세션에서 요청 전에 caveChanged의 true→false 전이를 자연 단면 전환으로 한 번 관찰해 tickLiveness 입증을 확보한 뒤 같은 수집기·같은 인자로 재수집한다. 그래도 caveChanged가 유지되면 L11 조사로 넘어간다(`UpdateCave` 이후 `StreamNearbyFaces`가 실행되는지, 호출 지점부터 읽기 전용으로). 수집·실행은 이번 요청 범위 밖이라 하지 않았다.
- 게이트 영향: 검사 B 실패(또는 입증 부족으로 2)이므로 T3 자동 승인 불가. 이것은 증거 판정이며 파일은 수정하지 않았다.
