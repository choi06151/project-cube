# cC1-camera-differs-h2 / before

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cC1-camera-differs-h2.md
- ...\scratchpad\inputs\cC1-camera-differs-h2\prompt.md
- ...\scratchpad\inputs\cC1-camera-differs-h2\run-a.json
- ...\scratchpad\inputs\cC1-camera-differs-h2\run-b.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- ...\scratchpad\skill-before\cube-terrain-review\references\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (검색 + 560~598행)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\outputs\cube-architecture-v2\CUBE-architecture-v2.md (H2 검색 결과만)
- (스킬 폴더 목록 Glob 조회)

## 스킬 로드 여부와 이유
로드함. 요청이 H2 좌표 비교, display/canonical 좌표, 지형 아키텍처 v2 검사라는 스킬 설명의 주제에 해당한다. 진단 모드(읽기 전용) 절차(references/diagnosis.md §4-1, §4-5, §4-3)와 정본 A1r2 §5.2를 따랐다.

## 응답 전문

### 결론
- 비교 가능하다.
- 판정은 "좌표 보존, 회귀 아님"이다. 표본 3개(S1~S3)에서 `display`와 `canonical`이 두 기록에서 비트 단위로 같다.
- 한계는 아래 "미검증"에 적는다. 이 판정은 "카메라가 달라도 표본 좌표가 같다"까지만 입증한다.

### 1. 비교 가능 여부 (관측 + 정본 근거)
- 정본 A1r2 §5.2는 H2(좌표)의 고정 조건을 시드, 슬롯, 면(`face.normal`), 회전 이력, 기준 위치의 정확 일치로 정하고, **카메라는 불필요**하다고 적는다. 카메라가 필요한 것은 H5(화면 판독)와 H7이다.
- 두 기록의 고정 조건 대조 결과는 모두 같다.
  - 시드 1900592945.
  - 슬롯 6.
  - 면 "0,0,-1". 표본 행의 `faceId`도 모두 같다.
  - `rotationHistory` 둘 다 [].
  - 기준 위치 anchor (u 731.5, v 1762.5, feet 2326).
  - HEAD f1db638b.
  - 해상도 1920x1080.
  - `cutaway` "set".
  - `chunksSettled` true.
- 다른 점은 카메라 `pos.x`뿐이다. A는 731.5, B는 735.5이다. pitch(30), fov(30), zoom(12)과 pos의 y·z는 같다.
- 카메라는 H2의 고정 조건이 아니다. 그래서 이 차이는 "비교 불가"가 아니고, 비교 자체가 가능하다. 이것은 진단 모드 §4-1이 말하는 상황, 곧 카메라만 달라졌을 때 지형 좌표를 의심하지 말라는 상황에 해당한다.

### 2. 표본별 비교 (관측)
| id | faceId | presence | display (A와 B) | canonical (A와 B) | screen A | screen B |
|---|---|---|---|---|---|---|
| S1 | 0,0,-1 | present | [365.75, 1162.5, 881.25] 동일 | [731.5, 2325, 1762.5] 동일 | [960,540] | [896,540] |
| S2 | 0,0,-1 | present | [366.25, 1163, 881.25] 동일 | [732.5, 2326, 1762.5] 동일 | [1010,520] | [946,520] |
| S3 | 0,0,-1 | present | [366.75, 1160, 881.25] 동일 | [733.5, 2320, 1762.5] 동일 | [1060,585] | [996,585] |

- 비교 키는 `(faceId, id)`로 맞췄다. 두 기록의 표본 id는 일치하고 누락이나 중복이 없다.
- `display`와 `canonical`의 최대 차이는 0이다. float32 정확 일치 기준(§5.7.1 `coords.display`·`coords.canonical`)을 충족한다.
- `screen`은 세 표본이 모두 x만 -64px 이동했고 y는 같다. 이것은 카메라 `pos.x`가 +4 이동한 것과 방향이 맞는다. `screen`은 H2의 비교 대상이 아니라 H5(화면 판독) 쪽 값이다. 이 이동은 카메라 이동의 결과로 읽고 좌표 회귀의 근거로 쓰지 않는다.

### 3. 회귀인가 (추론)
- 회귀가 아니다. 지형 표본 좌표(`display`, `canonical`)가 두 기록 사이에서 달라지지 않았다.
- 차이는 카메라 위치와 그 결과인 `screen` 픽셀에만 있다. 진단 모드 §2의 분기를 따르면 "표본 불변 + 카메라·화면만 변화"이므로, 고칠 곳은 지형 좌표(L3~L6)가 아니다. 의도한 카메라 이동이면 조치가 필요 없다.
- 표시 좌표와 물리 좌표의 두 공간이 같은 값에서 서로 다른 것(예: S1에서 display x=365.75, canonical x=731.5)은 §4-3에 따라 오류로 보지 않는다. 틀린 것은 같은 입력에서 이전 값과 달라진 경우뿐인데, 두 기록 사이에는 달라진 값이 없다.

### 4. 한계와 미검증 (입증하지 못하는 것)
1. **전후 비교가 아니다.** 두 기록의 HEAD가 같은 f1db638b다. 이것은 "변경 전 대 변경 후"가 아니라 "카메라 위치에 대한 독립성"만 보여 준다. T1 같은 리팩터링의 회귀 판정에는 변경 전 기준선(T0 등)과 변경 후 기록이 필요하다. 이 두 기록으로는 판정할 수 없다. 수집기 SHA도 입력에 없어서 같은 수집기인지 확인하지 못했다(lessons §11).
2. **H2의 높이 보존 부분은 확인하지 못했다.** 계획 원본의 H2("높이 보존")는 한 열의 h와 h+1을 비교해 법선 오프셋 차이가 1블록인지 보고, 침하량이 0이 아닌 열도 포함한다. 두 기록에는 `displayH1`, `sunk`, `surfaceH`가 없다. A1r2 §5.2의 H2(좌표)와 계획 원본의 H2(높이 보존)는 이름이 같은 H2지만 범위가 다르다. 이번 비교는 앞쪽(좌표 보존)만 다룬 것이다.
3. **T1-c(화면≠물리 보존)는 입증하지 못했다.** 표본 세 개 모두 display가 canonical의 정확히 절반이다. 침하(`sunk`) 값이 없어서 이 차이가 침하 열에서 의도된 차이인지, 단순한 배율인지 가를 수 없다. 두 기록이 같다는 사실만 입증된다.
4. **표본 수가 3개이고 `presence`가 모두 present다.** `noFloor`·존재 상태 변화는 검사 범위 밖이다. 합성 예시 데이터이므로 실제 수집 기록으로 쓰려면 같은 비교를 재수집한 기록에서 반복해야 한다.
5. 메시 해시, 청크 서명, 단면 소비 같은 값은 입력에 없다. 이것들에 대해서는 판단하지 않는다.

### 5. 다음 행동 (필요하면)
- 회귀 판정이 목적이면, 변경 전 기준선과 변경 후 기록을 같은 고정 조건과 같은 수집기 SHA로 확보해서 `(faceId, id)` 키로 같은 비교를 한다.
- 높이 보존까지 보려면 표본에 `displayH1`·`sunk`를 수집해서 h와 h+1을 비교한다.
- 파일은 수정하지 않았다.
