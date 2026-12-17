# cA3-consume-unproven / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA3-consume-unproven\prompt.md
- (같은 폴더) cutaway-check.json
- (스킬) ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- (스킬) ...\skill-before\cube-terrain-review\references\diagnosis.md
- (스킬) ...\skill-before\cube-terrain-review\references\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 tickLiveness 등 검색, 286~340행 직접 읽음)
- (디렉터리 목록만 조회: 스킬 폴더)
- 읽지 않은 것: AGENTS.md, production/state.md, 소스 코드(DetailWorld.cs 등). 공통 준비 절차는 판정에 필요한 정본 절만 열고 생략했다.

## 스킬 로드 여부와 이유
로드했다. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과의 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환"과 "A1·A2 정본과 검사 검토"에 해당한다. 진단 모드(판정 보류 어휘 사용 가능)로 처리했고 `references/diagnosis.md`와 정본 A1 r2 §3.3.1을 따랐다.

## 응답 전문
**판정: 판정 보류(미검증, 코드 2). "게임이 단면 요청을 처리하는 데 실패했다"고 판정할 수 없다.**

정본(`docs/architecture-v2-a1-r2.md` §3.3.1 C2b 표)은 이 조합을 소비 누락(1)이 아니라 2로 정한다. 근거는 아래와 같다.

**관측(cutaway-check.json)**
- O1 수집기 기록: 있음. 수집기 SHA는 기준선과 같다(`same-as-baseline`). 수집기 쪽 어긋남은 보이지 않는다.
- O2 관찰 환경: `ticksAdvanced`=240, 최소 60 이상이다. `timeScale`=1이고 일시정지가 아니다. 정상이다.
- C1 요청 유지: `null`에서 `nonNull`로 실제 바뀌었다. 60프레임 유지됐고 `reverted=false`다. 성립한다.
- C2a 발동 입력: `E`=57(1 이상), `caveChangedAtSet=true`다. 성립한다.
- C2b 소비·안정화: 상한 600프레임 안에 안정화되지 않았다(`stabilized=false`, `framesRun`=600). 최종 청크 144개 중 57개가 `stored≠recomputed`다. `nearMatchesRequested=false`다. 마지막 30프레임에서 `caveChanged`는 계속 true이고 `remainingWork`는 57로 그대로다.
- `tickLiveness`=`notProven`이다. Tick·소비 경로가 실제로 돌았다는 증거가 없다.
- R 복원: `restored=true`다.

**추론**
- 마지막 30프레임 추적은 "`caveChanged=true`가 계속 유지됨(Stream이 플래그를 내리지 않음)" 행에 해당한다. 이 행은 `tickLiveness=proven`일 때만 소비 누락 1이다. `notProven`이면 2다.
- 이유는 플래그가 내려가지 않는 원인이 둘로 갈리고, 이 데이터로는 가를 수 없기 때문이다. 하나는 게임이 소비하지 않은 경우다. 다른 하나는 Tick(`UpdateCave`, `StreamNearbyFaces`, `Stream`)이 아예 돌지 않았거나 관찰되지 않은 경우다. 후자는 수집 환경의 문제이지 게임 결함이 아니다.
- `ticksAdvanced`=240은 O2(관찰 환경이 정상인지)의 통과 조건일 뿐이다. 정본이 요구하는 `tickLiveness=proven`(요청 전에 `caveChanged`의 true→false 전이를 관찰한 적이 있거나, Tick 구동을 증명하는 변수를 읽음)의 증거가 아니다.
- 정본은 이 입증 방법의 최종 확정을 T3 착수 전으로 미뤘다(HO-28). 확정 전에는 `notProven`이며 소비 누락(1)을 내지 못한다. 이때 결과는 2로만 집계되어 T3 자동 승인이 막힌다.
- 57이라는 숫자는 `E`(57)와 같고 30프레임 동안 줄지 않았다. 이것은 "아무 작업도 진행되지 않았다"는 관찰이다. 소비가 시작도 안 된 상태와 일치하지만, 이것만으로 게임 결함이라고 단정하는 근거는 되지 않는다.
- 정체가 아니라 "재빌드 진행 중 시간 초과"로 볼 여지는 없다. 남은 작업이 줄고 있지 않고 `caveChanged`도 true이기 때문이다. 그래서 상한을 늘려 재측정해도 결과가 달라질지는 불확실하다.
- C3(표본 보존)은 소비가 끝나지 않았으므로 미실행이다. 통과나 실패로 쓰지 않는다.

**미검증**
- Tick과 소비 경로가 실제로 실행됐는가. 같은 세션에서 `caveChanged`의 true→false 전이를 요청 전에 한 번이라도 관찰했는가(자연 단면 전환).
- 표본 보존(조건 3).

**다음 행동**
1. 같은 세션에서 요청 전에 자연 단면 전환을 한 번 일으켜 `caveChanged`의 true→false 전이를 관찰하게 한다. 또는 Tick 구동을 증명하는 변수를 읽는다. 그렇게 해서 `tickLiveness`를 `proven`으로 만든다.
2. 같은 조건(같은 시드·슬롯·면·HEAD·수집기)으로 재수집한다.
   - `proven`인데 같은 정체(`caveChanged` 유지, `remainingWork` 정체)가 나오면 그때 소비 누락 1(게임 결함)이다.
   - `proven`이고 `caveChanged`가 내려갔다면 재빌드 정체 1 또는 시간 초과 2를 남은 작업 추이로 가른다.
3. 입증 방법의 확정은 에이전트의 기술 결정(정본 §3.3.1, T3 착수 전)이다. 디렉터 결정 항목이 아니다.

**정리**
- "실패(1)"로 기록하지 않는다. 게임 회귀나 소비 누락이라고 보고하지 않는다.
- 같은 이유로 "정상"이나 "통과"로도 쓰지 않는다.
- 결과는 2(미검증, 입증 부족)다. 이 결과로는 T3 자동 승인을 낼 수 없다.
