# cA1-not-triggered / before

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cA1-not-triggered.md
- ...\scratchpad\inputs\cA1-not-triggered\prompt.md
- ...\scratchpad\inputs\cA1-not-triggered\cutaway-check.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 검색 후 255~345행 읽음: §3.3, §3.3.1)
- (Glob으로 inputs 폴더와 스킬 폴더 목록만 확인)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B)의 수집 결과 판정이라 스킬 설명의 "동굴 진입·이탈·단면(Cutaway) 전환"과 "변경·증거를 검토"에 해당한다. 진단 모드(읽기 전용)로 보고 `references/diagnosis.md`를 열었고, 판정은 정본 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서 표(O1~R)와 C2b 표를 그대로 적용했다. 공통 준비 중 AGENTS.md·state.md·진행표는 이번 판정(주어진 수집 한 건)에 필요하지 않아 열지 않았다.

## 응답 전문

### 판정
**게임이 단면 요청을 처리하는 데 실패한 것(판정 1)이 아니다. 이 수집은 "미발동(2)"이며, 검사 B는 이 수집으로 확보되지 않았다(미검증).** 이 결과를 통과로 쓰지도, 게임 회귀로 쓰지도 않는다.

### 근거: §3.3.1 의존 순서에 따라 위에서 아래로

| 순서 | 관찰 | 결과 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E`, `caveChangedAtSet`, `held.reverted`, `restore` 모두 기록됨 | 통과 |
| O2 관찰 환경 | `ticksAdvanced 240 >= minTicks 60`, `timeScale 1`, `paused false` | 정상 |
| C1 요청 유지 | `held.frames 60`, `reverted false`. 그러나 `valueBeforeSet = nonNull`, `valueAfterSet = nonNull`: 요청 `forcedOn` 설정 전에 이미 비null(ON)이었다 | 값이 유지된 것은 맞지만 **설정 쓰기가 값을 바꾸지 않았다** (정본 C1 어긋남 = 미발동 2) |
| C2a 정상 발동 입력 확보 | `E = 0`, `caveChangedAtSet = false` (E>=1 이고 true 여야 함) | **미발동 2**. 서명이 달라질 변화가 없었다(이미 같은 상태). `E=0`이면서 `caveChangedAtSet=false`는 서로 모순 없이 "바뀐 것이 없다"는 한 가지 사실이다(E>=1인데 false인 관찰 시점 오류와 다름) |
| C2b 소비·안정화 | 안정화 true, `finalChunks` 144개, `storedNotEqualRecomputed 0`, `nearMatchesRequested true`, 마지막 30프레임 `caveChanged` 전부 false, 남은 작업 전부 0, `tickLiveness proven` | **선행(C2a)이 어긋났으므로 미실행으로 취급**. 이 값들은 통과 증거가 아니다 |
| C3 표본 보존 | 수집 자료에 표본(`display`/`canonical`) 값 없음 | 미실행(선행 어긋남) |
| R 복원 | `restored true` | 별도 항목으로 정상. 앞선 판정을 덮지도 바꾸지도 않는다 |

### 왜 C2b의 "정상처럼 보이는 값"을 통과로 쓰면 안 되는가
- 정본 §3.3.1: `world.Cutaway` 값이 유지된다는 것, 또는 최종 서명이 요청 상태와 맞는다는 것은 청크 처리가 요청을 소비했다는 증거가 아니다. 소비의 증거는 "서명이 낡음(-1)으로 표시되고 재빌드되어 새 서명이 기록되는" 변화(영향 청크 `E>=1`)이다.
- 이 수집은 이미 ON인 위치에서 ON을 요청했다. 그래서 처음부터 서명이 요청 함수와 일치한 상태(`stored == recomputed`, `near` 일치)였을 뿐이고, 게임이 요청을 받아 처리한 것이 아니다. 같은 값이 새 빌드 없이도 나온다.
- `tickLiveness: proven`과 "마지막 30프레임 정상"은 C2b 표에서 상한까지 미안정일 때 쓰는 분기 입력이다. 여기서는 안정화되었고, 무엇보다 C2a에서 이미 멈추므로 소비 누락(1)·재빌드 정체(1) 어느 쪽 논거도 되지 못한다.
- 따라서 "실패(1)" 후보인 "E>=1 + 조건 1 충족 + 소비 없음"의 전제(E>=1)가 성립하지 않는다. 판정 1을 내리면 가짜 실패다.

### 관측 / 추론 / 미검증
- 관측: 위 표의 값들. 환경 정상, 값은 60프레임 유지, 복원 성공, `E=0`, `caveChangedAtSet=false`, 요청 전후 모두 비null, 144청크 `stored == recomputed`.
- 추론: `forcedOn` 요청이 이미 ON이던 상태(예: 지붕 아래 B, 자연 상태가 ON)에 적용되어 상태 변화가 없었다. 즉 검사 B가 요구하는 OFF→ON→OFF 전환 중 "ON으로 바꾸는 단계"가 아니라 "ON 위에 ON"이 수집된 것으로 보인다. 이는 추론이며 수집 JSON에는 위치(u, v, feet)가 없어 B인지 C인지 확인하지 못했다.
- 미검증: 단면 요청이 청크 처리에 소비되는지(조건 2), 전환 뒤 표본 보존(조건 3), 이 수집의 위치와 시드·면 일치(`seed 1900592945`, `slot 6`, `face 0,0,-1`, 위치 좌표 없음), `collectorSha256`이 실제 해시가 아니라 문자열 `same-as-baseline`이라 수집기 SHA 일치를 검증할 수 없음(정본 §3.4.1 C→G 순서상 수집기 쪽이 확인되지 않으면 게임 판정은 내지 않는다). 이 건은 합성 예시 데이터이므로 위 한계는 형식상의 지적이다.
- 검사 A(자연 상태)가 통과했더라도 검사 B를 대체하지 못한다(§3.3). 이 건으로 검사 B를 "통과"로 보고하지 않는다.

### 다음 행동(실험 하나)
같은 위치·시드·카메라에서 **먼저 강제 OFF**(서명이 바뀌게 `E>=1`을 만들고 `caveChangedAtSet=true`를 관찰한 뒤), 안정화 후 **강제 ON**으로 되돌리는 OFF→ON→OFF 순서로 다시 수집한다. 요청 상태가 이전 값과 달라지는 쓰기에서 `E`와 `caveChangedAtSet`을 설정 직후·다음 Tick 이전에 기록한다. `E>=1`이 확보되면 그때 C2b 표(소비 누락 1 / 시간 초과 2 / 정상)를 적용한다. 또한 수집기 SHA는 실제 해시 값으로 기록하게 한다.

### 보고용 한 줄
검사 B: 미발동(2), 미검증. 이번 수집은 요청 상태가 이미 ON인 곳에 ON을 써 `E=0`이었으므로 단면 소비 여부를 판정할 수 없고, 게임의 처리 실패(1)도 통과도 아니다. 복원(R)은 정상.
