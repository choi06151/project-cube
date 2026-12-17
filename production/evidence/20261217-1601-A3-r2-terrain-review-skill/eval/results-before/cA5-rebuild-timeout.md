# cA5-rebuild-timeout / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA5-rebuild-timeout\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA5-rebuild-timeout\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-before\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (3.3.1 절 및 관련 검색 결과 줄)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과의 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환", "청크 갱신·서명"에 해당한다. 모드는 진단(읽기 전용, 판정 보류 어휘 사용 가능)을 골라 diagnosis.md와 lessons.md(#13, #14)를 읽었고, 정본 A1 r2 §3.3.1을 열어 판정표를 대조했다.

## 응답 전문
**판정: 게임이 단면 요청을 처리하는 데 실패한 것으로 판정하지 않는다. "재빌드 진행 중 시간 초과 = 2(비교 불가/미완)"이다. 안정화 상한을 늘려 다시 측정해야 하며, 지금 결과로 통과도 실패도 선언하지 않는다.**

근거는 정본 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서(O1~R)와 C2b 표다. 층은 진단표 L11(청크 갱신·동굴 단면)이다.

**관측(cutaway-check.json, 합성 예시 데이터)**
- O1 수집기 관찰값 기록됨: E, caveChangedAtSet, reverted, restore 모두 있음. 수집기 SHA는 기준선과 같다고 기록됨(`same-as-baseline`).
- O2 관찰 환경 정상: ticksAdvanced 240 >= minTicks 60, timeScale 1, paused false.
- C1 요청 유지 성립: valueBeforeSet null -> valueAfterSet nonNull(쓰기가 값을 바꿈), 60프레임 유지, reverted false.
- C2a 정상 발동 입력 확보: E=57 (>=1), caveChangedAtSet=true.
- C2b 안정화 실패: deadlineFrames 600을 다 쓰고 stabilized=false. 최종 청크 144개 중 storedNotEqualRecomputed 9개, nearMatchesRequested=false.
- 마지막 30프레임: caveChanged는 전부 false(Stream이 플래그를 내림 = 소비 경로가 실제로 돌았다는 직접 관찰). remainingWork는 44에서 10으로 단조 감소(30프레임 동안 약 34 감소, 프레임당 약 1.1).
- tickLiveness=proven, restore.restored=true.

**추론**
- C2b 표에서 상한까지 안정화되지 않으면 마지막 30프레임 추적으로 가른다. 이 경우는 "caveChanged=false이고 남은 작업(pending+signatureMinus1+streamRemaining+jobActive)이 줄고 있음" 행이며, 판정은 tickLiveness와 무관하게 **재빌드 진행 중 시간 초과 2(상한 확장 후 재측정)**이다.
- 소비 누락(1)이 아닌 이유: 소비 누락의 반례는 caveChanged=true가 계속 유지되는 경우(Stream이 플래그를 못 내림)인데, 여기서는 정반대로 플래그가 내려갔고 작업이 줄고 있다. 재빌드 정체(1)도 아니다. 정체는 남은 작업이 줄지 않을 때다.
- 최종 `storedNotEqualRecomputed=9`와 `nearMatchesRequested=false`는 재빌드가 끝나기 전 상태의 스냅샷이라 결함 증거로 쓸 수 없다. 소비 판정(통과/실패)은 안정화 뒤 최종 서명으로만 내린다(lessons #13: 안정화 지연을 소비 누락으로 판정하지 않는다). 남은 작업 10과 불일치 9는 같은 수가 아니지만 정의된 집합이 달라서일 수 있어 맞춰 해석하지 않는다.
- C3(표본 보존)은 C2b가 끝나지 않았으므로 **미실행**이다(가짜 실패로 집계하지 않는다). R(복원)은 성공이라 측정 세션을 폐기할 이유는 없다.
- 검사 A 통과나 `world.Cutaway` 값 유지로 B를 대신하지 않는다.

**미검증**
- 안정화 뒤 최종 서명(stored==recomputed>=0, near가 요청 함수와 일치)과 C3 표본 최대 차. 안정화되지 않아서 못 봤다.
- 재빌드가 결국 끝나는지. 남은 작업이 10에서 더 줄어 0이 되는지는 이 기록에 없다.

**다음 행동(하나)**
- 같은 시드(1900592945)·슬롯 6·면 0,0,-1·같은 수집기 SHA로 `deadlineFrames`만 늘려(예: 600 이상으로 상한 확장) 다시 측정한다. 감소 속도로 보면 아주 큰 확장은 필요 없어 보이지만 이는 추정이다. 늘린 상한과 이유를 기록한다. 허용 오차나 판정 기준 자체를 낮추지 않는다. 재측정에서 안정화 후에도 stored != recomputed 이거나 near가 요청과 다르면 그때 1(실패), 안정화 후 모두 일치하면 C3로 넘어간다. 남은 작업이 줄지 않고 정체하면 1(재빌드 정체)이다.
- 이 건은 코드 수정이나 디렉터 결정이 필요한 사안이 아니다. 파일은 수정하지 않았고 게임·수집기도 실행하지 않았다.
- 참고: 입력은 합성 예시 데이터이므로 이 판정은 판정표 적용 연습이며 실제 HEAD의 결과가 아니다.
