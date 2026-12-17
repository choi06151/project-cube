# cB2-occlusion-count / after
## 읽은 파일(자기 보고, 모두 나열)
- scratchpad\prompts\after__cB2-occlusion-count.md
- scratchpad\inputs\cB2-occlusion-count\prompt.md, before.json, after.json
- scratchpad\skill-after\cube-terrain-review\SKILL.md
- scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- scratchpad\skill-after\cube-terrain-review\references\lessons.md
- docs\architecture-v2-a1-r2.md (§5.2~5.3.1 일부, §5.7~5.7.3)
- 주의(자기 보고): occlusionGhostKeep 을 저장소에서 Grep 했을 때, 평가 자료 폴더(production\evidence\20261217-1601-A3-r2-...\eval\results-after\...)의 줄 일부가 검색 결과 미리보기로 화면에 나왔다. 파일을 열지 않았고, 판정 근거로 쓰지 않았다. 그 밖에 Assets\03.Art\Runtime\HeroDepthOcclusion.cs 의 상수 줄이 검색 결과로 나왔다(파일 자체는 열지 않음).

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시·면 표본의 가시성 변화 진단이라 스킬 설명(지형 청크, 충돌 메시, 진단)에 해당한다. 진단 모드이므로 references/diagnosis.md 와 lessons.md 를 읽고 정본 A1r2 §5.2·§5.3·§5.7 을 확인했다.

## 응답 전문
**판정: 판정 보류. "지형 메시 결함"으로 확정할 근거가 없고, "허용되는 변화"로 확정할 근거도 아직 없다.**

### 관측 (두 JSON의 값)
달라진 값은 정확히 둘이다.
1. `hero.feet` z: 1762.5 -> 1763.5 (x, y는 같다). 영웅 발 위치가 z로 1 유닛 움직였다.
2. `sample.geomOccluders`(S1): 0 -> 2.

같은 값:
- 조건: HEAD, 시드, 슬롯 6, 면 `0,0,-1`, 카메라(pitch, fov, zoom, pos), 해상도, `chunksSettled=true`, `collectorSha256`("same-as-baseline"라는 문자열 기록).
- 조명: 프로파일, ambient, `occlusionGhostKeep` 0.55.
- 청크 `45,110`: `vertexCount` 8124, `vhash`, `fullHash`, `localToWorld`, `subMeshRangesHash`, `materials`, `rendererEnabled=true`, `active=true`.
- 표본 S1: `presence=present`, `display`, `canonical`, `inFrustum=true`, `meshDist=0`.

### 추론
- 이 기록에서 S1은 존재하고(`present`), 화면 범위 안이고(`inFrustum`), 메시까지 거리 0이다. 청크는 활성이며 렌더러도 켜져 있다. 정본 §5.7.1 G8의 7개념 중 1(존재), 3(메시 거리), 4(화면 범위), 6(렌더러 상태)에서는 이상이 관측되지 않았다.
- 청크 해시는 값이 같다. 이것은 "관찰 사실(1단계)"일 뿐이다. `fullHash`는 변환 행렬·서브메시 구간·재질 인스턴스·렌더러 상태를 포함하지 않는다(§5.7.2). 다만 이번 기록에서는 `localToWorld`, `subMeshRangesHash`, `materials`, 렌더러 상태 값도 따로 같다. 정본의 화면 메시 동등성 기준(`fullHash` ∧ `localToWorld` ∧ `subMeshRangesHash` ∧ `materials`)에 요구되는 항목이 모두 같으므로 2단계(정본 비교 기준 충족)까지는 갔다고 쓸 수 있다. 정점·법선·색·UV·인덱스를 직접 덤프로 비교한 증거는 없으므로 3단계(속성 직접 입증)는 아니다. 또 `rendererEnabled`는 불리언만 있고 재질 인스턴스·속성은 기록에 없다.
- 달라진 값이 메시·좌표 쪽(L1~L7)에는 없고 가림 쪽(G8 개념 5, 층 L10)에만 있다. 그래서 첫 불일치 층은 L10(가시성·가림)이고, 메시 생성(L6)은 이 기록으로는 의심할 근거가 없다.
- `geomOccluders`는 "선분 교차 수"다. 영웅이 움직였으니 같은 카메라-표본 선분과 만나는 기하가 달라질 수 있다. 즉 0 -> 2는 영웅 이동으로 설명될 수 있는 후보다. 다만 이것은 가설이며 확정이 아니다.
- 반대로, 이 수치는 "화면에서 실제로 사라졌다"를 입증하지 못한다. 선분 교차 수는 셰이더 `discard`나 영웅 가림 처리(반투명 유지 `occlusionGhostKeep` 같은 조명/셰이더 쪽 동작)를 알지 못한다. 교차 2가 실제로 안 보임인지, 반투명으로 보이는지 이 값으로는 가를 수 없다. 개념 7(캡처 픽셀)이 이번 자료에 없다.

### 비교 조건 문제 (먼저 짚을 것)
정본 §5.2의 고정 비교 조건에는 "기준 위치·높이"와 카메라가 있고, H5(화면 판독)는 그것이 일치해야 한다. 이번 두 기록은 영웅 발 z가 1 다르다. 의도된 변경 조건으로 명시된 적이 없으므로, 이 비교는 H5 기준으로는 고정 조건 불일치(비교 불가 후보)다. 사용자가 "같은 자리"라고 했으나 기록상 발 위치가 다르다. 이 차이가 의도인지 수집 시점 차이인지는 기록만으로 알 수 없다. 또 `collectorSha256`이 실제 SHA가 아니라 "same-as-baseline" 문자열이라 수집기 동일성도 이 파일만으로는 확인되지 않는다(수집기 측 확인이 게임 판정보다 먼저다, §3.4.1).

### 결론
- 메시 결함: 이번 관찰 범위에서는 해당 근거가 없다(메시·청크·표본 좌표 불변). 확정도 아니다.
- 허용되는 변화: 허용 목록·정본 근거를 찾지 못했다. "영웅 이동에 따른 가림 변화"는 허용 후보로만 적는다.
- 따라서 "판정 보류"다. 해시·좌표 불변만으로 허용이라 하지 않고, 면이 안 보인다는 증언만으로 결함이라고도 하지 않는다.

### 미검증과 다음 행동 (실험 하나)
- 미검증: 실제 화면에서 S1이 보이는지(캡처 픽셀, 개념 7), 영웅 렌더러의 위치·가시성(`hero.renderers[]`는 기록에 없음 -> 원본 `rawRef`로 접근해야 함), 정점·법선·색 직접 비교, 수집기 실제 SHA.
- 가르는 실험 하나(읽기 전용, 게임 수정 없음): 영웅 발을 z=1762.5로 되돌린 상태와 1763.5인 상태에서, 같은 카메라로 같은 프레임의 캡처 쌍을 찍고 `geomOccluders`를 함께 기록한다. 발 위치만 바꿔서 S1 `geomOccluders`와 캡처의 S1 픽셀이 같이 변하면 영웅 가림이 원인(허용 후보)이고, 발이 같은 위치인데도 S1이 사라지면 렌더러/재질 인스턴스/셰이더 쪽을 이어서 조사한다(그때는 메시 덤프 비교로 3단계 입증).
- 코드 수정은 필요 없다. 진단 모드 결과이므로 승인 범위 밖 변경은 하지 않는다.
