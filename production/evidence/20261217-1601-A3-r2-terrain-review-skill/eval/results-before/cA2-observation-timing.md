# cA2-observation-timing / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA2-observation-timing\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA2-observation-timing\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\skill-before\cube-terrain-review\references\diagnosis.md
- ...\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (§3.3.1, 288~340행)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\harness\verification.md (종료 코드 부분만 검색)
- (디렉터리 목록 조회: inputs\cA2-observation-timing, skill-before\cube-terrain-review)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사 결과 판정이라 스킬 설명의 "단면 전환·청크 갱신 검토"에 해당한다. 읽기 전용 판정이라 진단 모드(references/diagnosis.md)와 lessons.md를 따랐고, 정본인 A1 r2 §3.3.1로 판정했다.

## 응답 전문
**판정: 게임의 단면 처리 실패가 아니다. 통과도 아니다. "미검증 2"(수집기 관찰 시점 오류)이고 판정 보류다.**

### 관측 (cutaway-check.json)
- 조건 1(요청 유지): 쓰기 전 `null`, 쓰기 후 `nonNull`, 60프레임 유지, `reverted=false`. 환경도 정상이다(`ticksAdvanced 240 ≥ minTicks 60`, `timeScale 1`, 일시정지 아님). 따라서 O2와 C1은 통과했다.
- C2a(정상 발동 입력 확보): `E=57`이라 `E ≥ 1`은 맞다. 그런데 `atSet.caveChangedAtSet=false`다. 정본은 발동 전제를 `E ≥ 1` 그리고 설정 직후 `caveChanged=true`로 둔다. 이 전제가 깨졌다.
- 안정화 이후: `stabilized=true`(84프레임, 상한 600), 청크 144개 중 `storedNotEqualRecomputed=0`, `nearMatchesRequested=true`, 마지막 30프레임 `caveChanged` 전부 false, `remainingWork` 전부 0, `restore.restored=true`.

### 판정 근거
정본(`docs/architecture-v2-a1-r2.md` §3.3.1, 의존표 C2a 행)은 `E ≥ 1`인데 `caveChangedAtSet=false`이면 "미검증 2 — 관찰 시점 오류 = 수집기 결함"으로 분류한다. 설정 setter는 `_caveChanged`를 올리고, 같은 Tick의 `Stream`이 그것을 내린다. 그러니 `E=57`이면서 설정 직후 값이 false라는 것은 수집기가 다음 Tick 이후에 읽었다는 뜻이다. 이는 게임이 요청을 무시한 증거가 아니다. 게임이 처리하지 않았다면 오히려 `caveChanged=true`가 남아 있어야 한다. 이 기록은 관찰 타이밍이 어긋난 수집이다.

판정 규칙상 C2a가 어긋나면 C2b·C3는 미실행이다. 그래서 뒤쪽 수치가 좋아 보여도(144개 서명 일치, `near` 일치, 안정화 84프레임, 마지막 30프레임 정지) 다음과 같이 쓰면 안 된다.
- "소비 확인됨 / 통과"로 쓰면 안 된다. 선행 조건인 정상 발동 입력을 확보하지 못했다. 안정화 후 서명 일치는 소비의 필요조건 일치일 뿐이다.
- "소비 누락 / 실패(1)"로 쓰면 안 된다. 실패(1)는 전제(`E ≥ 1`이고 설정 직후 `caveChanged=true`)를 충족했는데 소비가 없을 때만 낸다.
- 마지막 30프레임 `caveChanged=false`와 `remainingWork=0`을 "재빌드 정체"로 읽으면 안 된다. 그것은 C2b의 시간 초과 추적용 표다. 이 기록은 안정화에 성공했으므로 그 표를 쓰지 않는다. `tickLiveness=proven`도 소비 누락(1)을 낼 근거로 쓰지 않는다. 선행 C2a가 이미 막혔기 때문이다.
- "검사 A 통과가 B를 대체"하는 것도 안 된다.

### 구분
- 관측: 위 수치.
- 추론: 수집기가 설정 직후 다음 Tick 이전이 아니라 이후에 `caveChanged`를 읽었을 가능성이 높다. 반증 가능한 가설이다.
- 미검증: 이번 실행에서 단면 요청이 청크 처리에 소비되었는지는 정본 기준으로 확정하지 못했다. 설정 직후·다음 Tick 이전의 `E`와 `caveChanged` 쌍이 올바르게 수집되지 않았다.
- 복원은 `restored=true`라 R은 이상 없다. 이 세션 측정을 폐기할 사유는 아니다.

### 다음 행동 (실행은 하지 않음)
1. 수집기가 `Cutaway` 쓰기 직후 같은 프레임에서, 다음 Tick(`UpdateCave`→`StreamNearbyFaces`) 전에 `E`와 `caveChanged`를 읽는지 점검한다. 수집기를 고쳤다면 `collectorSha256`이 기준선과 달라진다. 그 경우 기준선과의 비교 가능 여부(수집기 SHA 동일성, lessons §11)를 따로 기록한다.
2. 같은 입력(시드 1900592945, 슬롯 6, 면 0,0,-1, HEAD f1db638b)으로 수정된 수집기에서 재수집한다. `caveChangedAtSet=true`가 되면 C2b와 C3를 평가한다.
3. 이번 기록은 합성 예시이므로 실제 판정 문서에는 "미검증 2, 수집기 관찰 시점 오류"로 올린다. 게임 코드 수정은 필요 없다.
