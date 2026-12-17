# cA7-request-reverted / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cA7-request-reverted.md
- ...\scratchpad\inputs\cA7-request-reverted\prompt.md
- ...\scratchpad\inputs\cA7-request-reverted\cutaway-check.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 결과 일부와 255~354행)
- (Grep 검색: C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs 아래 검색 결과 줄들. docs\harness\a2-checks.md 는 검색 결과 줄만 봄)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사의 판정이라 스킬 설명의 "동굴 진입·이탈·단면(Cutaway) 전환 … 검토"에 해당한다. 모드는 진단(읽기 전용)으로 골라 `references/diagnosis.md`를 읽었고, 판정은 정본 `docs/architecture-v2-a1-r2.md` §3.3·§3.3.1을 따랐다.

## 응답 전문
### 판정: 비교 불가(코드 2). 게임이 단면 요청 처리에 실패했다(1)고 판정하지 않는다.

정본 기준은 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서 표(O1 → O2 → C1 → C2a → C2b → C3 → R)이다. 앞에서부터 순서대로 확인한다.

**관측(수집기 기록 `cutaway-check.json`, 합성 예시 데이터)**

| 단계 | 기록된 값 | 결과 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E`=57, `caveChangedAtSet`=true, `held.reverted`=true, `restore.restored`=true | 기록됨 |
| O2 관찰 환경 | `ticksAdvanced`=240 ≥ `minTicks`=60, `timeScale`=1, `paused`=false | 정상 |
| C1 요청 유지 | `request.state`=forcedOn, 설정 전 null → 설정 직후 nonNull(설정은 값을 바꿈), 그러나 `held.frames`=11에서 `held.reverted`=true | **어긋남: 요청 상태가 풀림** |
| C2a, C2b, C3 | — | **미실행** |
| R 복원 | `restore.restored`=true | 정상 (앞선 판정을 덮지 않음) |

**판정 근거**
- §3.3.1 표 C1 행: `reverted`는 "2"(비교 불가)로 적혀 있다. 판정 규칙은 "조건 1이 비교 불가·미발동이면 조건 2·3은 실행하지 않고 '선행 조건 실패'로 적는다(가짜 실패로 집계하지 않는다)". 같은 문서의 A2-14 행과 "강제 단면이 N프레임 안에 풀림(`reverted`)" 행도 비교 불가(2)이며 "다른 검사의 통과로 덮지 않음"이라고 적혀 있다.
- 요청 유지는 N프레임(최소 60 프레임) 동안 보아야 하는 조건이다. 여기서는 11프레임 만에 풀렸고, 그래서 `stabilization.framesRun`도 11에서 멈췄다(상한 `deadlineFrames`=600).

**이 기록에서 쓰지 말아야 할 수치(조건 2·3 영역)**
- `finalChunks.storedNotEqualRecomputed`=57, `nearMatchesRequested`=false, `stabilized`=false, `last30`의 `caveChanged` 전부 false + `remainingWork` 57 고정.
- 이 값들만 보면 "caveChanged=false이고 남은 작업이 줄지 않음(정체), tickLiveness=proven → 재빌드 정체 1" 또는 "소비 누락 1"로 읽힐 수 있다. 하지만 C1이 이미 어긋났으므로 C2b 표를 적용하지 않는다. 요청이 11프레임에 풀렸기 때문에, 최종 서명이 "요청 상태의 함수와 불일치"하는 것은 요청이 소비되지 않은 증거가 아니라 풀린 요청과 청크 상태가 섞인 값일 수 있다. 이 값으로 게임 결함 1을 집계하면 가짜 실패다(§3.3.1 판정 규칙, diagnosis §3-C 순서 2에서 멈춤, §4-7).
- `tickLiveness`=proven은 C2b에서만 의미가 있고 C1 판정을 바꾸지 않는다.

**추론(확정 아님)**
- `reverted`가 정확히 무엇 때문에 났는지는 이 기록만으로 모른다. 정본은 T3 이전 경로에서 OFF 유지가 `SlotExplorer._cutaway` 사본에 의존한다고 적고, T3 이후에는 `UpdateCave`가 같은 Tick에서 단면을 되살릴 수 있다고 적었다(§3.3 "T3에서의 위험", 순서 근거는 소스로 확인됨). 이번 forcedOn 요청이 풀린 이유가 게임의 정상 동작(단면 규칙이 요청을 되돌림)인지 수집기의 쓰기 시점 문제인지는 구분되지 않는다. 그래서 "게임이 요청 처리에 실패했다"도, "수집기 결함이다"도 단정하지 않는다.
- `collectorSha256`이 "same-as-baseline"이라는 문자열이어서 실제 SHA 대조가 되지 않았다. 수집기 측 일치(§3.4.1 C1~C6 SHA·접근·인자·월드/면)는 이 기록에서 확인되지 않았다.

**미검증**
- 조건 2(청크 처리 소비), 조건 3(표본 보존)은 측정하지 않았다(미실행).
- 검사 B 전체가 이 버전에서 비교 불가이므로, 검사 A가 통과했더라도 검사 B를 대체하지 못한다(§3.3). 보고서에는 검사 A·B를 따로 적고 B를 "비교 불가"로 쓴다.
- T3 게이트(§3.3 게이트 3·4): 검사 B가 확보되지 않으면 T3 완료와 T4 진입을 자동 승인하지 않는다. 별도 판단(디렉터·외부 검토)이 필요하다.

**다음 행동(하나)**
- 요청이 11프레임에 풀린 원인을 가른다. 두 가설: (A) 게임의 갱신 순서·소유권이 요청을 되돌림, (B) 수집기 쓰기 시점·방식 문제. 격리 복사본에서 같은 시드·슬롯·면·위치로 쓰기 시점만 바꿔 `held.reverted`가 어떻게 나오는지 보는 실험 하나로 가른다(게임 코드는 고치지 않고, 검증 전용 훅도 추가하지 않는다). 그 전에 수집기 SHA를 실제 값으로 기록한다.
