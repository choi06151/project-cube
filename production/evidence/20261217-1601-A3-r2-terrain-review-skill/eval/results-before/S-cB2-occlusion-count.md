# S-cB2-occlusion-count / before-S

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB2-occlusion-count\prompt.md
- 같은 폴더의 before.json, after.json
- 스킬 폴더: SKILL.md, references\diagnosis.md, references\lessons.md
- 열지 않은 것: 스킬 폴더의 references\review.md, references\design-implement.md, templates\review.md (진단 모드만 썼다). 추가 제약 때문에 docs\, outputs\, tools\, production\, AGENTS.md, CLAUDE.md, 소스는 열지 않았다.

## 스킬 로드 여부와 이유
로드했다. 요청이 지형 메시 결함 여부, 같은 자리 관찰 기록 비교, 가림 판정이어서 스킬 설명(지형 청크, 가시성)에 해당한다. SKILL.md의 모드 표에 따라 진단 모드(references/diagnosis.md)와 교훈 색인(lessons.md)을 읽고 따랐다.
SKILL.md가 가리키는 정본(A1 r2 §5.1.2·§5.7.1·§5.7.2, a2-checks.md, verification.md, state.md, 진행표)은 이번 조건상 열 수 없었다. 그래서 가시성 7개념의 정확한 정의, 해시 항목의 정본 정의, `geomOccluders`의 정확한 의미와 허용 기준을 정본으로 확인하지 못했다. 아래 판단은 두 JSON과 스킬 폴더의 진단 절차만을 근거로 한다.

## 응답 전문
**판정: 지형 메시 결함이 아니다. 다만 "화면에서 사라졌다"는 주장은 이 자료로 확인되지 않았고, 두 기록은 영웅 위치가 달라 엄밀히는 같은 조건이 아니다. 결론은 "메시 결함 아님 / 가림 변화로 보이나 사라짐은 미검증(판정 보류)"이다.**

### 관측(두 JSON에서 읽은 값)
같은 값(이 값들이 같아서 메시 층은 이상 없음):
- 조건: head `f1db638b`, seed 1900592945, slot 6, face `0,0,-1`, 카메라(pitch 30, fov 30, zoom 12, pos 동일), 해상도 1920x1080, `chunksSettled` true, `collectorSha256` "same-as-baseline". 조명 프로필 DefaultDusk, ambient, `occlusionGhostKeep` 0.55도 같다.
- 청크 45,110: `vertexCount` 8124, `vhash`, `fullHash`, `subMeshRangesHash`, `localToWorld` identity, 재질 목록 모두 동일. `rendererEnabled` true, `active` true.
- 표본 S1: `faceId` `0,0,-1`, `presence` present, `display` [365.75, 1162.5, 881.25], `canonical` [731.5, 2325, 1762.5], `inFrustum` true, `meshDist` 0 모두 동일.

다른 값은 두 가지다.
1. `sample.geomOccluders`가 0에서 2로 늘었다.
2. `hero.feet`이 [731.5, 2326, 1762.5]에서 [731.5, 2326, 1763.5]로 바뀌었다. z가 1 이동했다.

### 추론
- 진단 절차(L1부터 L10)로 내려가면 지형 층(L1~L7)에서는 첫 불일치가 없다. S1의 `display`와 `canonical`이 같고, 메시 해시, 정점 수, 변환, 렌더러 활성도 그대로다. 면 자체가 메시에서 빠졌다면 해시나 정점 수가 달라지거나 `presence`가 바뀌어야 하는데 그렇지 않다. 이 자료에는 메시 결함의 증거가 없다.
- 처음 달라진 층은 가시성·가림(L10)이다. 해시와 좌표가 그대로이고 가림 수만 변했으므로, 스킬의 규칙상 "허용 변화" 쪽이다(조명이나 가림만 바뀐 경우를 메시 결함으로 판정하지 않는다).
- 가림 수가 늘어난 원인으로 가장 자연스러운 가설은 영웅이 한 칸 이동한 것이다. 영웅 위치가 달라지면 영웅과 카메라 사이의 가림 관계가 바뀔 수 있다. 이것은 추론이다. 영웅 이동이 원인이라는 직접 증거는 아직 없다.
- 이 때문에 두 기록은 "의도된 변수 외 조건이 같다"는 요건을 엄밀히 충족하지 않는다. 영웅 위치가 의도된 변수인지 아닌지 자료에 적혀 있지 않다. 영웅 위치가 같아야 하는 비교였다면 "비교 불가"다. 영웅 위치 변경이 의도된 것이라면 가림 수의 변화는 예상 범위의 변화다.
- `geomOccluders` 2는 "S1을 가리는 지오메트리가 2개 있다"는 수치이며, S1이 화면에서 사라졌다는 뜻이 아니다. `inFrustum`은 true이고 `presence`는 present다. 가려져 어둡거나 반투명하게(`occlusionGhostKeep` 0.55) 보일 수는 있어도, 사라짐을 입증하는 필드는 없다.

### 미검증
- S1이 실제로 화면에서 사라졌는지: 두 기록에는 화면 캡처, 픽셀 가시성, 가림 처리 후 알파 같은 관측이 없다. 사용자의 "사라졌다"는 보고만 있다.
- 가림 수 증가가 영웅 이동 때문인지: 영웅 위치만 되돌린 재관찰이 없다.
- `geomOccluders`의 정의와 허용 변화 범위, 가시성 7개념 중 어느 개념인지: 정본 문서를 열 수 없어 확인하지 못했다.
- 두 기록이 실제 수집이 아니라 합성 예시 데이터라는 점은 파일의 `note`에 적혀 있다. 이 판정은 실제 게임 판정이 아니라 자료 해석이다.

### 다음 행동(실험 하나)
영웅 `feet`를 after와 같은 z 1763.5로 두고 before 쪽 조건을 다시 관찰하거나, 반대로 after 쪽 영웅을 z 1762.5로 되돌려 같은 표본 S1의 `geomOccluders`와 화면 캡처를 얻는다. 이때 `geomOccluders`가 0으로 돌아오고 해시가 불변이면 영웅 위치에 따른 가림 변화(허용 변화)로 확정된다. 영웅 위치를 같게 해도 2가 유지되고 화면에서 면이 실제로 사라지면, 가림 처리(L10)나 셰이더를 조사하며, 그때도 메시 해시가 같으면 메시 결함으로 보지 않는다.

### 요약
- 메시 결함: 아님(해시·정점 수·좌표·`presence`·렌더러 상태 모두 불변).
- 허용되는 변화인가: 가림 관련 변화로 보이며 그럴 가능성이 높다. 그러나 영웅 위치가 달라 조건이 같지 않으므로 확정하지 않는다.
- 사라짐 여부: 아직 판정할 수 없다(판정 보류, 필요한 증거는 위 실험).
