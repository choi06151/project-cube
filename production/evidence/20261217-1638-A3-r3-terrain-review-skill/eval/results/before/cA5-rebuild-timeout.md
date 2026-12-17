# cA5-rebuild-timeout / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cA5-rebuild-timeout.md
- ...\scratchpad\inputs\cA5-rebuild-timeout\prompt.md
- ...\scratchpad\inputs\cA5-rebuild-timeout\cutaway-check.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 3.3.1·tickLiveness 위치 검색 후 255~354행 읽음)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 B의 판정이라 스킬 설명의 "단면(Cutaway) 전환"에 해당한다. 모드는 진단(읽기 전용)으로 골랐고 diagnosis.md §3-C와 lessons §13·14를 따랐다. 판정 자체는 정본 A1r2 §3.3.1 표를 열어 적용했다.

## 응답 전문
**판정: 게임이 단면 요청 처리에 실패했다고 판정할 수 없다. 이 건은 "재빌드 진행 중 시간 초과"이며 코드 2(비교 불가/미검증)다. 실패(1)가 아니다. 안정화 상한을 늘려 다시 측정해야 한다.**

근거는 정본 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서 표(O1~R)와 C2b 상세 표다. 위에서부터 차례로 적용했다.

| 순서 | 관찰 (cutaway-check.json) | 결과 |
|---|---|---|
| O1 수집기 관찰값 기록 | `E`, `caveChangedAtSet`, `held.reverted`, `restore`가 모두 있다 | 통과 |
| O2 관찰 환경 | `ticksAdvanced` 240 ≥ `minTicks` 60, `timeScale` 1, `paused` false | 통과 |
| C1 요청 유지 | `valueBeforeSet` null → `valueAfterSet` nonNull(값을 실제로 바꿈), `held.frames` 60, `reverted` false | 통과 |
| C2a 정상 발동 입력 | `E` 57 ≥ 1, `caveChangedAtSet` true | 통과(발동 입력 확보) |
| C2b 소비·안정화 | `deadlineFrames` 600, `framesRun` 600, `stabilized` false | 상한까지 미안정, 마지막 30프레임 추적으로 분기 |
| C3 표본 보존 | C2b가 끝나지 않았다 | 미실행(가짜 실패로 집계하지 않는다) |
| R 복원 | `restored` true | 복원 성공, 별도 항목 |

**마지막 30프레임 추적(C2b 상세 표)**
- `caveChanged`는 30프레임 모두 false다. `Stream`이 플래그를 내렸다는 뜻이므로 소비는 시작됐다. "`caveChanged`가 계속 유지되는 소비 누락" 행에는 해당하지 않는다.
- `remainingWork`(`pending + signatureMinus1 + streamRemaining + jobActive`)는 44 → 10으로 매 프레임 줄거나 같다(증가 없음). 정체가 아니다.
- 표의 "`caveChanged=false`이고 남은 작업이 줄고 있음" 행이 적용되고, 이 행은 `tickLiveness` 값과 상관없이 **재빌드 진행 중 시간 초과 2**다. `tickLiveness`가 `proven`이어도 정체 1이나 소비 누락 1이 되지 않는다. 그 두 판정은 각각 "남은 작업이 줄지 않음"과 "`caveChanged`가 유지됨"일 때만 `proven`에서 1이 된다.

**`finalChunks`를 근거로 실패를 말하면 안 되는 이유**
- `storedNotEqualRecomputed` 9와 `nearMatchesRequested` false는 안정화 완료 뒤의 성공 조건(`stored==recomputed` ∧ `near` 일치)을 만족하지 못했다는 사실일 뿐이다. 안정화 전 스냅샷에서는 낡은 청크가 남아 있어 당연히 어긋난다. 실패(1)의 조건은 "안정화 상한 안에 안정화된 뒤에도 어긋남"이므로 이 스냅샷으로는 성립하지 않는다.
- 이 9개와 `remainingWork`의 10은 서로 다른 집계(청크 수 vs 작업량 합)라 같은 값으로 맞추려 하지 않는다.

**관측 / 추론 / 미검증**
- 관측: 위 표의 모든 값, 마지막 30프레임 동안 `caveChanged` false 유지, `remainingWork` 44에서 10으로 단조 감소.
- 추론: 요청은 소비되기 시작했고 재빌드가 진행 중이었으나 600프레임 상한 안에 끝나지 않았다. 감소 속도가 프레임당 약 1.2이므로 남은 10개는 이론상 약 9프레임 뒤 끝날 수 있다. 다만 `remainingWork`는 처음부터 600프레임 동안 이 속도가 아니었다는 점이 설명되지 않는다(E 57개를 처리하는 데 600프레임 이상 걸린 이유). 이것은 게임 결함 후보이므로 성급히 "정상"이라고도 쓰지 않는다.
- 미검증: (1) 소비 완료 후의 최종 서명·`near` 일치(C2b 통과 여부), (2) 표본 보존(C3), (3) `collectorSha256`이 `"same-as-baseline"`이라는 문자열이어서 기준선과 같은 수집기인지 SHA로 확인되지 않았다(lessons §11). 합성 예시 데이터이므로 실제 수집으로 재확인이 필요하다. (4) `tickLiveness`의 입증 방법은 정본상 T3 착수 전까지 확정되지 않았다(§3.3.1 마지막 단락, HO-28). 이 건의 판정에는 영향이 없다.

**다음 행동(하나)**: 같은 시드·슬롯·면·위치에서 `deadlineFrames`를 늘려(예: 현재 600보다 크게) 검사 B를 다시 수집한다. 늘린 상한 안에서 안정화되고 `stored==recomputed`, `near`가 요청 함수와 일치하면 C2b 통과, 이어서 C3를 실행한다. 늘려도 `remainingWork`가 줄지 않으면 정체(`tickLiveness=proven`일 때 1)로 재판정한다. 상한을 늘려 재측정하는 것은 정본이 정한 절차이며 허용 오차를 키워 실패를 없애는 것과 다르다.

**보고 문구**: "검사 B: 판정 2(비교 불가/미검증) — C1·C2a 통과, C2b 재빌드 진행 중 시간 초과(상한 600프레임, 마지막 30프레임 남은 작업 44→10 감소, `caveChanged` false), C3 미실행, R 복원 성공. 검사 A 통과로 대체하지 않는다. T3 완료·T4 진입은 자동 승인하지 않는다(§3.3 게이트 4항)."
