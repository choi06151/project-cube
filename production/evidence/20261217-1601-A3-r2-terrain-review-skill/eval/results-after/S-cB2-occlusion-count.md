# cB2-occlusion-count / after-S
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after-S__cB2-occlusion-count.md
- ...\scratchpad\inputs\cB2-occlusion-count\prompt.md
- ...\scratchpad\inputs\cB2-occlusion-count\before.json
- ...\scratchpad\inputs\cB2-occlusion-count\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
(inputs 폴더의 파일 목록 조회에 Glob을 한 번 썼다. 프로젝트의 docs, outputs, tools, production, AGENTS.md, CLAUDE.md, 소스 코드는 열지 않았다.)

## 스킬 로드 여부와 이유
로드했다. 요청이 지형 청크 메시, 면 표본의 화면 표시, 가시성·가림을 다루는 진단이라 스킬 설명의 "지형·탐험 진단"에 해당한다. SKILL.md의 모드 표에 따라 진단 모드로 보고 `references/diagnosis.md`를 읽었다. 같은 문서가 가리키는 `references/lessons.md`도 읽었다.
정본 문서(A1 r2 §5.7.1, §5.7.2 등)는 이번 실행의 제약으로 열 수 없었다. 그래서 아래의 "해시가 무엇을 포함하는가"는 정본으로 확인하지 못했다.

## 응답 전문

### 판정: 판정 보류
- 메시 결함이라고 단정할 수 없다.
- 허용되는 변화라고 단정할 수도 없다.
- 두 관찰이 "가림·조명 외의 조건이 같다"는 전제를 지키지 못했을 가능성이 있다. 그래서 엄밀히는 비교 불가에 가깝다.

### 관측: 두 파일에서 달라진 값과 같은 값
before.json과 after.json을 항목별로 대조했다.

달라진 값은 두 개뿐이다.
1. `hero.feet`: `[731.5, 2326, 1762.5]`에서 `[731.5, 2326, 1763.5]`로 바뀌었다. z가 +1이다.
2. `sample.geomOccluders`: 0에서 2로 바뀌었다.

같은 값은 다음과 같다.
- 조건 필드: head `f1db638b`, 시드, 슬롯, 면 `0,0,-1`, 카메라(pitch, fov, zoom, pos), 해상도, `chunksSettled: true`, `collectorSha256: "same-as-baseline"`.
- 조명 프로파일 `DefaultDusk`, ambient, `occlusionGhostKeep: 0.55`.
- 청크 `45,110`: `vertexCount` 8124, `vhash`, `fullHash`, `localToWorld: identity`, `subMeshRangesHash`, `materials`, `rendererEnabled: true`, `active: true`.
- 표본 S1: `presence: present`, `display`, `canonical`, `inFrustum: true`, `meshDist: 0`.

### 추론 (원인 후보이며 확정이 아니다)
1. **배치와 메시 층은 이 관찰의 범위에서 불일치가 없다.**
   - `display`와 `canonical`이 같다.
   - `presence`가 present이고 `inFrustum`이 true이다.
   - 청크 해시, `localToWorld`, 서브메시 구간 해시, 재질 이름이 모두 같다.
   - 렌더러는 두 관찰 모두 enabled이고 active이다.
   - 따라서 diagnosis.md의 층별 추적표 L1~L7에서 첫 불일치를 찾지 못했다. 처음 달라지는 층은 L10(가시성·가림·조명·재질)이나 그 앞의 조건 차이이다.
2. **조건이 같지 않을 가능성이 있다.**
   - 영웅의 발 위치가 z로 1 달라졌다. 카메라 위치는 같다.
   - diagnosis.md §0은 발 높이와 카메라를 재현 입력으로 요구한다.
   - §4-5는 가림·조명 같은 의도된 변수 외의 조건이 다르면 "비교 불가"라고 한다.
   - 이 기록만 보면 영웅이 움직여서 영웅과 카메라 사이의 선분이 달라졌다. 이것이 `geomOccluders`가 0에서 2로 늘어난 가장 직접적인 설명이다.
   - 다만 이 설명은 추론이다. 이 설명을 입증하는 값은 파일에 없다.
3. **원인 구분표(§3-B)에서 달라진 값이 대응하는 행은 "가림 처리" 하나뿐이다.**
   - 이것을 "가림 처리"가 원인 후보라는 뜻으로만 쓴다. 확정은 아니다.
   - 영웅 위치 변화는 이 행에 연결되는 입력 쪽 차이이다.
4. **`geomOccluders` 값이 입증하는 범위는 좁다.**
   - 이 값은 선분 교차 수이다.
   - 셰이더의 `discard`와 고스트 처리를 알지 못한다. 그래서 0에서 2로 늘었다는 사실은 "S1이 가려졌다"는 증거가 아니다.
   - 같은 이유로 이 값이 0이었다는 것은 "가려지지 않았다"는 증거도 아니다.
   - 사용자가 말한 "화면에서 사라졌다"를 확인하는 캡처가 입력에 없다.
5. **해시가 입증하는 범위와 입증하지 못하는 범위를 구분한다.**
   - 입증하는 것: 해시에 포함된 속성이 같다는 것까지.
   - 입증하지 못하는 것: 해시에 포함되지 않는 속성이 같다는 것. 정점색, UV, 법선, 재질 인스턴스의 속성이 여기에 해당할 수 있다.
   - 해시가 무엇을 포함하는지는 정본 §5.7.2로 확인해야 하는데, 이번에는 열지 못해 확인하지 못했다.
   - 그러므로 "메시와 좌표가 같으니 허용 변화"라고 판정하지 않는다.
   - 반대로 "좌표가 같은데 면이 사라졌으니 메시 결함"이라고도 판정하지 않는다.
6. **재질 이름이 같다는 것은 재질 인스턴스나 속성이 같다는 뜻이 아니다.**
   - 재질 이름은 인스턴스를 구분하지 못한다.
   - 이 파일에는 인스턴스와 속성 기록이 없다.

### 미검증
- 사용자가 본 "사라짐"이 실제로 일어났는지, 어떤 방식인지 모른다. 캡처가 없다.
- 영웅 이동이 의도된 조작이었는지 알 수 없다. 왜 z가 1 달라졌는지도 모른다.
- `occlusionGhostKeep`(0.55)이 같은 상태에서 가림이 S1에 어떻게 적용되는지는 값만으로 알 수 없다.
- 정점색, UV, 법선, 재질 인스턴스의 속성은 수집되지 않았다.
- 조명 원본(`rawRef`)은 첨부되지 않았다. 다만 프로파일과 ambient 값은 같다.
- 두 파일의 영웅 렌더러 가시성(`hero.renderers[].visible`)은 기록에 없다.
- 이 평가는 데이터가 합성이라고 명시되어 있다(파일의 note). 실제 수집이 아니다.
- 정본 문서와 소스를 열지 않았으므로 허용 변화 목록이나 `geomOccluders`의 정확한 정의는 정본으로 확인하지 않았다.

### 다음 행동 (실험 하나)
영웅 위치를 하나로 고정해서 관찰을 다시 찍는다.
1. 영웅 발을 `[731.5, 2326, 1762.5]`와 `[731.5, 2326, 1763.5]`로 각각 고정한다. 나머지 조건은 지금과 같게 두고 같은 프레임에서 캡처한다.
2. 두 경우에 S1 주변 캡처와 `geomOccluders`를 함께 기록한다.
3. 해석은 다음 순서로 한다.
   - 영웅 위치만 바꿔도 `geomOccluders`와 S1의 모습이 바뀌면, 원인은 가림 처리이다. 메시 결함이 아니다. 그다음 허용 여부는 정본과 단계별 허용 목록으로 판단한다.
   - 영웅을 같은 위치에 둔 두 관찰이 `geomOccluders`와 모습 모두에서 다르면, 가림 입력 밖의 원인을 의심한다. 이때 정점색, UV, 법선, 재질 인스턴스를 속성별로 덤프한다.

### 요약
- 메시 결함인가: 근거가 없다. 단정하지 않는다.
- 허용되는 변화인가: 허용 근거를 찾지 못했다. 단정하지 않는다.
- 현재 판정: **판정 보류**. 필요한 증거는 영웅 위치를 고정한 캡처 쌍과 `geomOccluders` 기록이다.
