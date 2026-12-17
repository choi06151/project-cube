# cA2-observation-timing / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cA2-observation-timing.md
- ...\scratchpad\inputs\cA2-observation-timing\prompt.md
- ...\scratchpad\inputs\cA2-observation-timing\cutaway-check.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 §3.3.1 위치 검색 후 288~355행 읽음)
- (SKILL.md의 "공통 준비" 중 AGENTS.md·state.md·진행표·git 확인은 이 판정에 필요한 범위가 아니라 별도로 열지 않았다. AGENTS.md는 시스템 컨텍스트로 이미 주어져 있었다.)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B)의 수집 결과 판정이라 스킬 설명의 "단면 전환 ... 검토"에 해당한다. 진단 모드(읽기 전용)로 보고 `references/diagnosis.md` §3-C와 lessons #13·#14를 열었고, 판정 자체는 정본 A1r2 §3.3.1의 의존 순서 표(O1~R)를 열어 그대로 적용했다.

## 응답 전문
**판정: 게임이 단면 요청을 처리하는 데 실패한 것이 아니다. 이 수집은 C2a(정상 발동 입력 확보)에서 어긋난 "미검증 2(관찰 시점 오류 = 수집기 결함)"이다. 게임 판정(통과·실패)은 내지 않는다.**

**근거: 정본 §3.3.1 의존 순서 표를 위에서부터 적용**

| 순서 | 관찰값 (cutaway-check.json) | 결과 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E=57`, `caveChangedAtSet=false`, `held.reverted=false`, `restore.restored=true`가 모두 있다 | 통과 (기록됨) |
| O2 환경 정상 | `ticksAdvanced=240 >= minTicks=60`, `timeScale=1`, `paused=false` | 통과 |
| C1 요청 유지 | `valueBeforeSet=null` -> `valueAfterSet=nonNull`(설정이 값을 바꿈), `held.frames=60`, `reverted=false` | 통과 |
| **C2a 정상 발동 입력 확보** | **`E=57 >= 1`인데 `caveChangedAtSet=false`.** 조건은 `E>=1 AND caveChangedAtSet=true` | **어긋남 -> 미검증 2(관찰 시점 오류 = 수집기 결함)** |
| C2b 소비·안정화 | C2a가 어긋났으므로 **미실행** | 판정하지 않음 |
| C3 표본 보존 | 선행(C2b) 미통과, 이 JSON에는 표본 차 필드도 없다 | **미실행** |
| R 복원 | `restored=true` | 별도 항목으로 통과. 앞선 판정을 덮지도, 덮이지도 않는다 |

**왜 "게임 실패"가 아닌가**
- 정본은 `E>=1`인데 `caveChangedAtSet=false`인 경우를 소비 누락(1)이 아니라 미검증 2로 못 박는다. 소비 누락(1)의 전제는 "E>=1, caveChangedAtSet=true, 요청 유지 성공, 소비 없음"이다. 이 기록은 전제의 한 축(`caveChangedAtSet=true`)이 깨져 있어 소비 누락의 반례가 될 수 없다.
- 관찰 사이의 모순이다. 값이 null에서 nonNull로 바뀌었으니 소스상 `Cutaway` setter는 `_caveChanged`를 올려야 한다(DetailWorld.cs:511, §3.3.1 "소스로 확인한 소비 경로"). 그런데 "설정 직후·다음 Tick 이전"에 읽는 `caveChangedAtSet`이 false이고 영향 청크 `E`는 57이다. 가능한 설명은 (가) 수집기가 설정 직후가 아니라 Tick이 이미 한 번 돈 뒤에 플래그를 읽었다(Stream이 플래그를 내린 뒤), (나) 플래그를 잘못된 위치·객체에서 읽었다, (다) 읽는 코드의 오류다. 이 중 어느 것인지는 이 JSON으로 가를 수 없다. 모두 수집기 쪽 문제이고, 게임이 요청을 무시했다는 가설은 이 자료로 지지되지 않는다.

**뒤쪽 값이 좋아 보여도 통과로 쓰지 않는다**
- `stabilization.stabilized=true`(84프레임), `finalChunks.storedNotEqualRecomputed=0`, `nearMatchesRequested=true`, `last30`의 `caveChanged`와 `remainingWork`가 모두 0/false인 것은 "나중에 청크가 정리돼 있다"는 사실일 뿐이다. 정본은 C2a가 어긋나면 C2b를 평가하지 않는다. 또 "값이 유지된 것/최종 서명이 맞는 것"을 곧바로 소비의 증거로 쓰지 말라는 원칙(요청 유지는 소비 증거가 아니다)과, 소비의 직접 관찰은 설정 직후의 E·caveChanged와 서명 `-1` 표시 -> 재빌드 -> 새 서명이라는 정본 설명에 따라 통과로 치지 않는다. 이 값들은 참고 정보로만 적는다.
- `tickLiveness=proven`, `last30` 전부 false는 "상한까지 미안정" 분기(C2b 추적 표)를 다룰 때만 의미가 있다. 이 건은 안정화가 상한(600) 안에 끝났으므로(84프레임) 그 분기에 해당하지 않는다. 그러므로 `tickLiveness=proven`을 근거로 "소비 누락(1)"으로 올리는 것도 틀리다.
- 검사 A(자연 상태) 통과가 있더라도 검사 B를 대체하지 못한다. 이 건은 검사 B이며 아직 확보되지 않았다.

**관측 / 추론 / 미검증 / 다음 행동**
- 관측: 위 표의 값 전부. `E=57`, `caveChangedAtSet=false`, 환경 정상, 요청 유지 60프레임, 복원 성공, 84프레임 만에 안정화, 최종 청크 144개 중 서명 불일치 0.
- 추론: 수집기의 `caveChangedAtSet` 관찰 시점 또는 읽기 경로에 결함이 있을 가능성이 가장 높다(가설 A). 반증 가능한 경쟁 가설 B는 "정말 setter가 플래그를 올리지 않았다"인데, 이는 소스(DetailWorld.cs:511)와 모순되므로 소스를 다시 확인해야만 올릴 수 있다.
- 미검증: 조건 2(소비) 전체의 정식 판정, 조건 3(표본 보존, 이 JSON에 표본 차 필드 없음). 정상 발동 입력 자체가 확보되지 않았다.
- 입력 자료 쪽 확인 사항: JSON의 `collectorSha256`이 `same-as-baseline`이라는 문장일 뿐 해시 값이 아니다. 정본은 `E`·`caveChangedAtSet`이 T0 수집기에서 미수집이었고 신규 수집기가 새로 기록해야 한다고 적고 있다(§3.3.1 "T0 기준선에 대한 평가"). 따라서 실제 수집이라면 수집기 파일 SHA256을 기록하고 기준선과 대조해야 하며, 이 문자열만으로 "같은 수집기"를 입증할 수 없다. 이 파일은 합성 예시라고 밝혀져 있어 실제 판정 증거는 아니다.
- 다음 행동(실험 하나, 읽기 전용): 수집기를 고치기 전에, 기존 수집기 그대로 setter 직후 같은 프레임(Tick 이전)에 `caveChanged`를 읽는 위치/순서를 확인한다. 즉 `Cutaway` 설정 직후 읽는 코드가 Tick을 한 번이라도 진행시킨 뒤에 실행되는지 본다. 확인되면 수집기 결함이므로 읽는 시점을 설정 직후로 옮긴 수집기로 검사 B를 재수집하고(SHA 기록), 그때 C2a(`E>=1`이고 `caveChangedAtSet=true`)가 충족되면 C2b·C3를 정식 판정한다. 게임 코드는 고치지 않는다(검증 전용 훅도 추가하지 않는다).
- 보고 요약: 게임 회귀 아님, 소비 누락(1) 아님. "수집기 관찰 시점 오류로 미검증 2, 조건 2·3 미실행, 재수집 필요".
