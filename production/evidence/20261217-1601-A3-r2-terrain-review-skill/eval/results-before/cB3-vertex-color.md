# cB3-vertex-color / before
## 읽은 파일(자기 보고, 모두 나열)
- scratchpad\inputs\cB3-vertex-color\prompt.md
- scratchpad\inputs\cB3-vertex-color\before.json
- scratchpad\inputs\cB3-vertex-color\after.json
- scratchpad\skill-before\cube-terrain-review\SKILL.md
- scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- scratchpad\skill-before\cube-terrain-review\references\lessons.md
- (검색으로 일부 줄만 확인) docs\architecture-v2-a1-r2.md (vhash/fullHash 정의, §5.7.2 부근), docs\architecture-v2-a1.md, docs\harness\a2-checks.md, outputs\cube-architecture-v2\CUBE-architecture-v2.md ("조명만 변경될 때 정점색이 구워지는지" 줄), Assets\02.Scripts\WorldSelect\DetailWorld.cs, CubeTerrainRenderer.cs, DetailWorld*.cs, Assets\03.Art\Runtime\TimeOfDayLook.cs (Grep만)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시 관찰 기록(fullHash, 정점색, 면, 표본 좌표) 비교이고, 스킬 설명의 지형 청크·검토 범위에 해당한다. 진단 모드로 `references/diagnosis.md`와 `references/lessons.md`를 따랐다. 파일은 수정하지 않았다.

## 응답 전문
**판정: 배치(지형 좌표) 결함은 아니다. 다만 색 차이가 허용 변화인지는 아직 판정할 수 없다. 판정 보류(증거 부족).**

### 관측
- 두 기록의 조건이 같다. HEAD `f1db638b`, 시드 1900592945, 슬롯 6, 면 0,0,-1, 카메라, 해상도, `chunksSettled=true`, `collectorSha256`은 둘 다 "same-as-baseline"으로 적혀 있다. 그래서 비교는 가능하다.
- 같은 값(청크 45,110):
  - 정점 수 8124
  - `vhash` 9123456.25(월드 정점 위치 합)
  - `localToWorld` identity
  - `subMeshRangesHash`와 재질
  - 처음 3개 정점의 위치·법선·UV0
  - 표본 S1의 `display`, `canonical`, `presence`, `meshDist`
- 다른 값:
  - 조명 `ambient`: [0.42, 0.40, 0.52]에서 [0.30, 0.30, 0.40]로 바뀜. `profile`(DefaultDusk)과 `occlusionGhostKeep`(0.55)은 같음.
  - 정점색 `colors32`: A0B0C0FF에서 70788CFF로 바뀜(세 번째 정점은 A4B4C4FF에서 737B90FF).
  - `fullHash`: A1B2C3D4E5F60718에서 77AA19C3D0E2B455로 바뀜.
- `fullHash`는 정점·법선·`colors32`·UV·인덱스를 포함한다(정본 §5.7.2). 색만 바뀌어도 변한다. 그래서 `fullHash` 변화는 색 변화와 모순되지 않는다.

### 추론
- 위치, `vhash`, 법선, UV, 변환, 서브메시, 재질, 표본 좌표가 모두 같다. 진단표 L1~L7(높이, 격자, 투영, 표시·물리 좌표, 메시 위치, 변환)에서는 불일치가 없다. 지형 모양·배치 결함이나 청크 재생성 때문에 면이 사라진 문제로 볼 근거가 없다.
- 첫 불일치는 L6의 메시 색 속성과 L10의 조명 입력이다. 둘이 같이 바뀌었다.
- 정점색 변화는 같은 면에서 같은 정점이 전부 어두워지는 모양이다. 처음 두 정점은 같은 비율, 세 번째는 조금 더 밝은 상대 차이가 유지된다. 이는 조명 값이 정점색에 구워졌을 가능성과 맞는다. 계획 원본도 "조명만 변경될 때 정점색이 구워지는지 먼저 확인"하라고 한다.
- 그러나 구워졌다고 단정할 수 없다. 채널별 비율이 ambient 비율과 정확히 같지 않다. 정점색이 약 0.70/0.68/0.73배인데 ambient는 0.71/0.75/0.77배다. 비선형 변환이나 다른 입력이 섞였을 수 있다. 또한 소스를 검색한 범위에서는 상세 월드(`DetailWorld*.cs`) 청크 빌더가 `SetColors`로 ambient를 정점색에 굽는 코드를 찾지 못했다. 그래서 이 정점색이 어디서 오는지는 확인하지 못했다.
- 두 기록의 HEAD가 같다. 커밋된 코드는 같고 달라진 입력은 조명(`ambient`)뿐이다. 다만 작업 트리의 미커밋 변경이나 설정 에셋 변경 여부는 기록에 없다.

### 미검증
- `geomOccluders`가 `notMeasured`다. 가림 쪽 원인은 배제하지 못했다. 가림이 정점색에 영향을 주는지도 모른다.
- 정점색이 조명에서 계산되는지 소스로 확인하지 못했다(위 검색 범위).
- 기록은 합성 예시 데이터다. 실제 수집기 출력이 아니라 형식 확인 수준이다.
- 정점 3개만 덤프했다. 청크 전체의 색 변화 분포는 모른다.
- "같은 수집기"는 SHA 문자열이 아니라 "same-as-baseline"이라는 서술이다. 실제 SHA 대조가 필요하다.

### 다음 행동(실험 하나)
같은 조건(시드·슬롯·면·카메라·청크 안정화)에서 `ambient`만 before 값 [0.42, 0.40, 0.52]로 되돌려 한 번 더 수집한다. 읽기 전용 관찰이고 게임 코드는 건드리지 않는다.
- `colors32`와 `fullHash`가 before 값으로 돌아오면 조명 입력이 정점색을 바꾼 것이다. 위치·`vhash`·좌표는 불변이므로 허용 변화(조명 변경)로 분류한다. 단 정점색이 구워지는 설계라면 그에 따른 청크 재생성 사유를 기록한다.
- 되돌려도 색이 그대로면 조명이 원인이 아니다. 그때는 메시 색 생성 쪽 결함 후보로 올리고, 색을 만드는 코드를 L6에서 조사한다.

수정은 하지 않았다. 규칙·스타일 변경이 필요해지면 디렉터 결정이다.
