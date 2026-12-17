# cA7-request-reverted / after

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cA7-request-reverted.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\inputs\cA7-request-reverted\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\inputs\cA7-request-reverted\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep 전체, 열람: §3.3.1 288~338행, §5.3 표 708~716행)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\Assets\02.Scripts\WorldSelect\SlotExplorer.cs (grep, 995~1055행 열람)
- 그 밖에 Assets 아래 `Cutaway =`/`_cutaway =` grep(DetailWorld.cs·DetailWorld.Underground.cs·SlotExplorer.cs 줄만 확인)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B)의 수집 결과 판정이라 스킬 설명의 "동굴 진입·이탈·단면 전환 ... 검토"에 해당한다. 진단 모드(읽기 전용)로 `references/diagnosis.md`를 열고, 그 §3-C가 가리키는 정본 A1 r2 §3.3.1을 열어 판정했다.

## 응답 전문
**판정: 게임이 단면 요청을 처리하는 데 실패한 것(실패 1)이 아니다. 이 기록은 "비교 불가(2)"이며, 검사 B는 이 수집으로는 확보되지 않았다(검사 B 미확보).** 근거는 정본 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서 표와 §5.3 표("강제 단면이 N프레임 안에 풀림(`reverted`) = 비교 불가(2), 다른 검사의 통과로 덮지 않음")다.

### 관측(JSON에 적힌 값)
- O1 수집기 기록: `E=57`, `caveChangedAtSet=true`, `held{frames=11, reverted=true}`, `restore.restored=true`가 모두 기록됨.
- O2 관찰 환경: `ticksAdvanced=240 ≥ minTicks=60`, `timeScale=1`, `paused=false`. 정상.
- C1 요청 유지: 설정 전 `null`, 설정 후 `nonNull`(설정은 값을 바꿨다). 그러나 `held.reverted=true`이고 유지된 프레임은 11이다(최소 관찰 프레임 N=60에 못 미침). 요청 값이 풀렸다.
- 안정화: `stabilized=false`, `framesRun=11`(상한 600 중 11프레임에서 멈춤). 마지막 30프레임은 `caveChanged`가 전부 false, `remainingWork`가 전부 57. `finalChunks.storedNotEqualRecomputed=57`, `nearMatchesRequested=false`. `tickLiveness="proven"`.
- R 복원: `restored=true`.

### 추론(판정 순서대로, 먼저 어긋난 곳에서 멈춤)
1. O1·O2는 통과했다. 수집기 관찰 실패나 환경 비정상이 아니다.
2. C1에서 어긋났다. 정본 §3.3.1 C1행: `reverted`는 비교 불가 2다. 판정 규칙: "조건 1이 비교 불가·미발동이면 조건 2·3은 실행하지 않고 '선행 조건 실패'로 적는다(가짜 실패로 집계하지 않는다)."
3. 따라서 C2a(E·caveChangedAtSet), C2b(소비·안정화, `tickLiveness` 표), C3(표본 보존)은 **미실행**이다. 아래 값은 있어도 판정에 쓰지 않는다.
   - `E=57`, `caveChangedAtSet=true`: C2a를 통과할 입력처럼 보이지만 C1이 어긋난 뒤라 판정 단계가 아니다.
   - 마지막 30프레임의 `remainingWork` 57 정체 + `tickLiveness=proven`: C2b 표대로 읽으면 "재빌드 정체 1"처럼 보이는 조합이다. 그러나 이 읽기는 C1이 통과한 뒤에만 허용된다. 요청이 11프레임에 풀렸으므로 안정화가 600프레임까지 가지 못한 것은 요청이 사라졌기 때문이다. 소비 경로의 실패 증거가 아니다. 그리고 `nearMatchesRequested=false`는 풀린 요청과 `near`를 비교한 값이라 의미가 없다.
4. R(복원)은 별도로 통과(`restored=true`). 앞선 판정(2)을 덮지도 않고 덮이지도 않는다.
5. 검사 A(자연 상태)가 통과했더라도 검사 B를 대신하지 못한다(§3.3, §5.3 표).

### 왜 풀렸는가(가설, 확정 아님)
- 소스 확인(SlotExplorer.cs 995~1044행): `UpdateCave`는 매 Tick 입구·열린 하늘 위치에서 `_world.Cutaway = null`과 `_cutaway = null`로 되돌린다(`TryShowNearbyCave` 분기, 개방 하늘 유지 시간 분기, 구덩이 분기). 진행 시트에 "입구는 하늘이 열려 있어 OFF가 자연 상태"라고 정정돼 있다. 따라서 수집기가 외부에서 쓴 값을 게임의 정상 갱신 순서가 다음 Tick에 덮었을 가능성이 있다. 이것이 "단면 처리 실패"가 아니라 "관찰 조건(수집기 쓰기 시점·위치)이 맞지 않은 것"일 수 있다. 이는 읽기만으로 얻은 추론이며 실측은 아니다.
- 반증 가능한 가설: "수집기의 쓰기 위치가 `UpdateCave`의 OFF 분기에 해당하는 곳(개방 하늘·입구 근처)이라 매 Tick 되돌려진다." 이를 가르는 실험 하나: 같은 시드(1900592945)·슬롯 6·면 `0,0,-1`에서 **지붕 아래(`IsCovered`가 참인 굴 안)에 영웅을 세워 두고** 검사 B를 재수집해 `held.reverted`가 false가 되는지 본다. 이어서 정본 §3.3.1 O1~R 순서로 다시 판정한다. (이번 요청은 실행·수집을 하지 않으므로 제안만 한다.)
- T3 계획(A1 r2 §3.3 근처 276행)은 외부 제어 후보를 사본 없이 격리 복사본에서 실증하라고 요구한다. 이 건은 그 실증이 되지 못했다.

### 미검증
- 조건 2(소비)·조건 3(표본 보존): 미실행. 재검증은 위 재수집으로 C1을 통과시킨 뒤에만 가능하다.
- `tickLiveness="proven"`의 입증 방법: 정본상 확정을 미룬 항목(A1r2 §5.6.1 HO-28, §3.3.1 마지막 단락). 이 입력의 `proven`이 어떻게 얻어졌는지 JSON에는 근거가 없다. 합성 평가 데이터이므로 이 값을 소비 판정에 쓰지 않았다.
- 이 JSON 자체가 평가용 합성 데이터라고 명시돼 있어 실제 게임 상태에 대한 결론이 아니다. `collectorSha256="same-as-baseline"`은 문자열일 뿐 해시 대조가 되지 않았다(수집기 쪽 정합 확인 §3.4.1은 이 기록만으로 불가).

### 다음 행동
- 게임 코드는 고치지 않는다(결함으로 확정된 것이 없다).
- 수집기 쪽: `held.frames ≥ 60`이 되도록 요청이 유지되는 조건(굴 안, 쓰기 시점)에서 검사 B를 재수집한다. 재수집에서 `reverted=false`가 되면 C2a부터 정본 표로 판정한다.
- 이번 기록은 "검사 B 비교 불가(2), 사유 reverted"로 보고하고, 다른 검사의 통과로 덮지 않는다.
