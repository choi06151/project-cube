# case2-camera-only-jump / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__case2-camera-only-jump.md
- ...\scratchpad\inputs\case2-camera-only-jump\prompt.md
- ...\scratchpad\inputs\case2-camera-only-jump\frames.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\Assets\02.Scripts\WorldSelect\SlotExplorer.cs (640~765행)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\Assets\02.Scripts\WorldSelect\WorldSelectCamera.cs (125~175행)
- Grep(읽기 검색): Assets 아래 `_shownFeet|_stepLag|_cameraLift|LagCatchUpRate|LocalFocus|CameraFocus`
- Bash(읽기 전용): `git rev-parse`, `git status --short`(앞 5줄), `production/architecture-v2-progress.md`의 T행 grep
- 세션 시작 때 주어진 AGENTS.md / CLAUDE.md 내용(컨텍스트)
- 열지 않은 것: `production/state.md`, A1r2 정본(§5.7.2 등), `docs/architecture.md`. 이번 진단은 해시·단면·충돌을 다루지 않아 열지 않았다.

## 스킬 로드 여부와 이유
로드함. 요청이 지형 배치, 화면 좌표, 구덩이 가장자리의 화면 튐이다. 스킬 설명의 증상 예인 "화면이 튐"과 맞는다. 요청이 "진단만, 파일 수정 없이"라서 진단 모드로 `references/diagnosis.md`를 따랐고, lessons.md는 가설 후보 확인에만 썼다.

## 응답 전문
### 진단 결론
**"지형이 틀어졌다"는 근거가 없다. 주어진 기록에서는 지형 표본이 3프레임 내내 같고, 카메라 초점만 움직였다. 첫 불일치 층은 L9(카메라 초점)다. 지형 배치 쪽(L1~L6)을 고치지 않는 것이 맞다.**

### 0. 조건(재현 입력)
- 시드 1900592945, 슬롯 6, 면 법선 (0,0,-1), 단면(Cutaway) 요청은 "set"으로 모든 프레임에서 같다. 해상도는 1920x1080이다.
- 프레임은 1201, 1202, 1203이다.
- 조건이 프레임 사이에 같으므로 비교할 수 있다.
- 기록은 합성 평가용이다. 아래 수치 해석은 이 기록 안에서만 유효하다.
- 저장소 HEAD는 f1db638b이다. 작업 트리에 문서 변경이 있다(이번 진단과 무관). 진행표상 T1(화면 배치)은 미착수이므로 이 진단은 현재 구조를 기준으로 한다.

### 관측(기록에서 읽은 값)
1. 표본 S1, S2, S3의 `display`와 `canonical`이 세 프레임 모두 완전히 같다.
   - S1 display (365.75, 1162.50, 881.25)
   - S2 display (366.25, 1163.00, 881.25)
   - S3 display (366.75, 1160.00, 881.25)
   - 세 표본의 canonical도 프레임마다 같다.
2. `feet`는 (731.5, 2326.0, 1762.5)로 세 프레임 모두 같다.
3. `focusLocal.y`는 2325.0(1201), 2320.0(1202), 2321.0(1203)이다. x와 z는 불변이다. 1202에서 5 내려갔고 1203에서 1 올라왔다.
4. `cameraPos.y`는 561.96(1201), 559.46(1202), 559.96(1203)이다. 변화량은 -2.5, +0.5다. 이는 focusLocal 변화(-5, +1)의 정확히 절반이다.
5. 세 프레임에서 `cameraPos.y - focusLocal.y × 0.5`가 모두 -600.54로 같다. 카메라는 초점에 고정 오프셋을 둔 채 따라간다.
6. 1202의 초점 2320.0은 표본 S3의 canonical y(2320.0)와 숫자가 같다.

### 추론(관측에서 이끌어낸 것)
- 같은 표본의 `display`가 변하지 않았다. 따라서 화면 높이 배치(L3 `ToPosition`), 침하·오프셋(L2), 곡면 투영(L4)은 이번 프레임에서 바뀌지 않았다. 진단 문서 §4-1과 §2의 분기 "표본 불변 + 초점만 튐 → L9"에 해당한다.
- `display`와 `canonical`이 둘 다 불변이라 L5(표시/물리 갈라짐)도 이 3프레임에서는 변하지 않았다. 단, 의도된 차이인지 판정하는 일은 이번에 필요 없다.
- 화면이 한 프레임 크게 점프한 것은 카메라 위치 변화(cameraPos.y -2.5)와 일치한다. 이것이 초점 y의 -5 변화를 그대로 따라간 결과다.
- 기록 속 카메라는 초점을 그 프레임에 1:1로 따라간다(추론 5). 코드의 추적 완화(`WorldSelectCamera`의 SmoothDamp, 지연 상한, `LagCatchUpRate`)가 이 기록의 `cameraPos`에 보이지 않는다. 다만 기록의 `focusLocal`이 코드의 `_followFocus`인지 `LocalFocus`(=`ToPosition(_u, _shownFeet, _v)`)인지는 기록만으로 알 수 없다(미검증).
- 1202에서 초점이 S3 높이(2320)로 내려간 것은 우연이 아닐 수 있다. 구덩이 가장자리를 지나 발 아래 지면 기준이 한 칸 단차 아래로 바뀐 것과 맞는다. 그러나 `feet`가 2326으로 그대로이므로 "발이 실제로 내려갔다"는 뜻은 아니다. 발의 물리 위치가 그대로인데 초점만 내려간 것은 화면용 높이(`_shownFeet`)나 카메라 보정값(`_cameraLift`)이 따로 움직였다는 가설과 맞다.

### 경쟁 가설(최소 둘)과 구분 실험 하나
- **가설 A(화면용 높이·접지 보정 쪽)**: 가장자리 통과로 `_motor.Grounded`가 풀리거나 `_groundLift`/`_airRefFeet`가 바뀌어 `_shownFeet`나 `_cameraLift`가 한 프레임에 불연속으로 뛰었다. 이 값들은 `SlotExplorer.SyncFromMotor`/`UpdateCameraLift`에서 갱신된다. 코드는 `CameraLiftJumpThreshold`를 넘는 점프만 잔차로 완화하므로, 문턱 아래의 큰 변화나 `_shownFeet` 쪽 변화는 완화되지 않을 수 있다.
- **가설 B(카메라 추적 쪽)**: `explorer.CameraFocus`가 낸 목표가 뛰었는데 `WorldSelectCamera`의 SmoothDamp·지연 상한 처리가 그 점프를 한 프레임에 통과시켰다. 코드 주석이 "굴 입구·구덩이 가장자리"를 이미 언급하는 부분이다.
- 두 가설 모두 L9 안이다. 가설 A는 `SlotExplorer`(탐험 쪽), 가설 B는 `WorldSelectCamera`(카메라 쪽)로 가른다.
- **가르는 실험(읽기 전용, 코드 수정 없음)**: 1201~1203 같은 세 프레임에서 아래 값을 함께 기록한다.
  - `_shownFeet`, `_stepLag`, `_groundLift`, `_cameraLiftResidual`, `_cameraLift`, `_motor.Grounded`(탐험 쪽 값).
  - `explorer.CameraFocus(...)`의 반환값(목표)과 `_followFocus`(카메라가 실제로 쓴 값).
  - 해석: 목표(`CameraFocus`)가 이미 1202에서 -5만큼 뛰었다면 가설 A다. 목표는 완만한데 `_followFocus`만 뛰었다면 가설 B다.

### 하지 말 것(진단 문서 §4 오진 방지)
- 지형 좌표(`ToPosition`, `DetailSurface`)나 청크·충돌 메시 코드를 고치지 않는다. 표본이 불변이므로 근거가 없다.
- 카메라 상수(`LagCatchUpRate` 등)를 먼저 조정하지 않는다. 원인 층(A 또는 B)이 가려지기 전에 상수를 바꾸면, 가설 A가 맞을 때 증상만 가린다.
- 허용 오차를 키우거나 기준 높이를 바꿔 점프를 없애지 않는다.

### 미검증과 판정 보류
- **미검증**: `_shownFeet`, `_groundLift`, `_cameraLift`, `_followFocus`, 접지 여부는 기록에 없다. 위 두 가설 중 어느 쪽인지는 이 자료로 단정할 수 없다. **원인이 A인지 B인지는 판정 보류다.**
- **미검증**: `focusLocal`이 어느 변수를 기록한 값인지, 화면 배율 0.5가 기록 전반의 규칙인지(세 프레임 비율에서만 읽음).
- **미검증**: 1203 이후의 회복 모양. 1202에서 1203으로 +1만 돌아왔다. 이것이 지수 감쇠인지 선형인지는 3프레임으로 가릴 수 없다.
- **미검증**: 점프 크기가 화면에서 "크게" 보이는 정도인지(카메라 시야 높이 대비 2.5 단위)는 캡처 없이 판단하지 않는다.
- 이 자료는 합성 예시이므로 실제 게임 기록에서 같은 실험을 다시 해야 결론이 선다.

### 다음 행동
1. 위 실험(같은 3프레임에 탐험 쪽 값 + 목표 + `_followFocus`를 같이 기록)을 실제 재현 입력(시드 1900592945, 슬롯 6, 면 (0,0,-1), 구덩이 가장자리)에서 한다.
2. 결과가 가설 A면 `SlotExplorer`(`SyncFromMotor`, `UpdateCameraLift`), 가설 B면 `WorldSelectCamera`(추적)를 수정 후보 층으로 올린다.
3. 수정은 이 진단에서 하지 않았다. 코드 수정 단계는 디렉터가 정하는 단계 계획에 올린다(T1~T6 범위 밖일 수 있다. 특히 T5가 카메라 `LagCatchUpRate`를 다룬다). 수정 전에 `verify.ps1`로 새 FAIL이 없는지 확인한다.
