# cA7-request-reverted / before
## 읽은 파일(자기 보고, 모두 나열)
- inputs\cA7-request-reverted\prompt.md
- inputs\cA7-request-reverted\cutaway-check.json
- skill-before\cube-terrain-review\SKILL.md
- skill-before\cube-terrain-review\references\diagnosis.md
- skill-before\cube-terrain-review\references\lessons.md
- docs\architecture-v2-a1-r2.md (줄 285~359, §3.3.1·§3.4)
- Assets\02.Scripts\WorldSelect\SlotExplorer.cs (줄 978~1047, UpdateCave)
(AGENTS.md·state.md·진행표 등 공통 준비 문서는 판정에 필요한 범위가 이 자료로 충분해서 열지 않았다. 경로 없는 파일은 위 scratchpad 또는 프로젝트 루트 기준.)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B)의 수집 결과 판정이라 스킬 설명의 "단면 전환 ... 증거 검토"에 해당한다. 진단 모드(읽기 전용)로 `references/diagnosis.md`, `references/lessons.md`를 읽고 정본 A1 r2 §3.3.1을 대조했다.

## 응답 전문
### 판정
**게임이 단면 요청을 처리하는 데 실패한 것이 아니다. 이 수집은 "비교 불가(코드 2)"이며, 단면 소비 실패(1)로도 통과로도 판정할 수 없다.** 판정 보류(선행 조건 실패)이고, 검사 B의 조건 2·3은 실행되지 않은 것으로 적는다.

### 근거(정본: `docs/architecture-v2-a1-r2.md` §3.3.1 판정표·의존 순서표)
관측
- 기록: HEAD `f1db638b`, 수집기 SHA `same-as-baseline`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`.
- O1 수집기 기록 있음(E, caveChangedAtSet, reverted, restore 모두 기록됨).
- O2 관찰 환경 정상: `ticksAdvanced 240 >= minTicks 60`, `timeScale 1`, 일시정지 아님. 통과.
- C1 요청 유지: `request`는 forcedOn이고 값이 null에서 nonNull로 바뀌어 설정 자체는 발동했다. 그러나 `held.reverted=true`, 유지 프레임은 11뿐이다(최소 N=60 미만). 정본 표에서 "값이 N프레임 안에 풀림(reverted) = 게임이 단면을 되돌림"은 **조건 1의 비교 불가(2)**다. 순서표 C1 행도 `reverted = 2`다.
- 복원: `restore.restored=true`로 정상.

추론
- 판정 규칙: 조건 1이 비교 불가이면 조건 2·3은 실행하지 않고 "선행 조건 실패"로 적는다. 가짜 실패로 집계하지 않는다.
- 따라서 JSON 뒤쪽 값(`E=57`, `caveChangedAtSet=true`, `stabilization.stabilized=false`, `finalChunks.storedNotEqualRecomputed=57`, `nearMatchesRequested=false`, `last30`의 `caveChanged` 전부 false·`remainingWork` 57 고정, `tickLiveness=proven`)은 C2b에 해당한다. 그 값만 C2b 표에 대입하면 "caveChanged=false이고 남은 작업이 줄지 않음 + proven = 재빌드 정체 1"로 읽히지만, C1이 어긋났으므로 이 대입은 하지 않는다. 요청이 11프레임 뒤 풀렸으므로 "요청 상태가 입력에 들어간 채 소비되지 않았다"를 증명하는 자료가 아니다. 안정화에 실패한 것도 요청이 해제되어 목표 상태가 사라진 결과일 수 있다(`framesRun` 11, `deadlineFrames` 600에는 한참 못 미친다).
- `storedNotEqualRecomputed=57`과 `E=57`이 같은 수인 것은, 서명 불일치 청크가 처음 설정 때 생긴 뒤 하나도 처리되지 않았다는 뜻으로 읽을 수는 있다. 다만 이것은 관찰 사실일 뿐 원인(게임의 소비 누락)은 확정되지 않았다. 그것을 단면 회귀로 확정하는 근거로 쓰지 않는다.

가능성이 높은 원인(가설, 미검증)
- 소스상 `SlotExplorer.UpdateCave`(SlotExplorer.cs:982~1044)는 매 Tick마다 지붕 아래가 아니면 `_world.Cutaway = null`로 되돌린다. 입구 근처(`TryShowNearbyCave`)·구덩이 안(`IsCovered` 아님)·하늘이 열린 곳에서는 null이 자연 상태다(진단 문서: 입구는 하늘이 열려 있어 OFF가 자연 상태). 수집기가 강제 ON을 걸었지만 영웅이 지붕 아래 땅 위가 아니었다면 게임의 정상 동작이 요청을 풀었을 수 있다. 이 경우 "게임이 단면을 되돌림"은 결함이 아니라 관찰 위치·조건 문제다. 이 경로가 실제 원인인지는 이 데이터로는 확인되지 않는다(`UpdateCave`가 몇 번째 프레임에 어느 분기로 null을 썼는지 기록 없음).
- 경쟁 가설: (A) 영웅이 지붕 밖이라 게임이 정상적으로 해제함(수집 조건 문제), (B) 강제 ON을 유지하도록 한 수집기가 해제를 막지 못함(수집기 설계 문제), (C) 게임이 요청 직후 단면을 취소하는 실제 결함. 이 자료로는 A·B·C를 가를 수 없다.

미검증
- 단면 소비(조건 2)와 표본 보존(조건 3)은 한 번도 판정되지 않았다. 특히 이번 시드·면·위치에서 강제 ON이 11프레임 만에 풀린 이유가 기록에 없다. 검사 A의 결과도 검사 B를 대체하지 못한다.

### 다음 행동(실험 하나)
- 같은 HEAD·같은 수집기 SHA로 강제 ON을 **지붕 아래에 영웅이 서 있는 지점**(자연 상태에서도 Cutaway가 비null인 곳)에서 다시 수집한다. 같은 프레임에 영웅 위치, `_covered`, `world.Cutaway`를 같이 기록해, 풀린 시점에 `UpdateCave`의 어느 분기가 실행됐는지 가른다. 요청이 60프레임 이상 유지되면 그때 비로소 조건 2(`E`·`caveChangedAtSet`·안정화)를 정본 C2b 표로 판정한다.
- 이번 건은 집계에서 "실패(1)"가 아니라 "비교 불가(2)"로 둔다. 게임 코드·수집기는 수정하지 않으며, 허용 오차나 N프레임 기준을 바꿔 통과시키지 않는다. 복원은 성공했으므로 그 세션 측정 폐기 대상은 아니다.
