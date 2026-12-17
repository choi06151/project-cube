# cB5-insufficient / after

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cB5-insufficient.md
- scratchpad\inputs\cB5-insufficient\prompt.md
- scratchpad\inputs\cB5-insufficient\before.json
- scratchpad\inputs\cB5-insufficient\after.json
- scratchpad\skill-after\cube-terrain-review\SKILL.md
- scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- scratchpad\skill-after\cube-terrain-review\references\lessons.md
- docs\architecture-v2-a1-r2.md (§5.7.2 언급 위치만 Grep으로 확인, 본문 표는 열지 않음)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크(45,110)의 면 표본이 화면에서 사라졌다는 진단 건이고, 스킬 설명의 "지형 청크 갱신·서명, 메시 결함 판정"에 해당한다. 모드는 진단(읽기 전용)이다.

## 응답 전문
**판정: 판정 보류. 지형 메시 결함이라고도, 허용되는 변화라고도 말할 수 없다. 두 기록에서는 변화 자체가 관찰되지 않는다.**

### 관측
- `before.json`과 `after.json`은 모든 필드가 같다. 달라진 값이 하나도 없다.
- 조건이 같다: HEAD `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 카메라(pitch 30, fov 30, zoom 12, pos [731.5, 561.96, 1762.5]), 해상도 1920x1080, `chunksSettled: true`, `collectorSha256: same-as-baseline`. 이 조건은 비교 가능하다.
- 청크 `45,110`은 양쪽에서 같다. `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `localToWorld` identity, `subMeshRangesHash` 5C0DE1A2B3F40617, 재질 2종, `rendererEnabled` true, `active` true.
- 표본 S1은 양쪽에서 `presence: present`, `inFrustum: true`, `meshDist: 0`이고, `display`는 [365.75, 1162.5, 881.25], `canonical`은 [731.5, 2325, 1762.5]이다.
- 수집되지 않은 값이 있다. 조명은 `notCollected`(rawRef 없음)이고, `geomOccluders`는 `notMeasured`다. 캡처(화면 픽셀)와 렌더러의 재질 인스턴스·속성은 이 기록에 없다.

### 추론
- 이 기록 기준으로 S1은 두 쪽 모두 존재하고, 위치, 메시 해시, 변환, 렌더러 상태가 같다. 따라서 "사라졌다"는 주장을 이 두 기록으로는 재현하지 못했다.
- 사용자가 말한 "화면에서 사라짐"은 이 기록에 수집된 항목으로는 설명되지 않는다. 수집되지 않은 항목(조명, 가림, 재질 인스턴스·속성, 정점색, UV·법선, 캡처 픽셀)에서 생겼을 수도 있고, 사용자가 본 장면이 이 기록의 조건과 다른 상태였을 수도 있다.
- 해시와 좌표가 같다는 것은 그 해시에 포함된 속성이 같다는 것까지만 입증한다(§5.7.2). `fullHash`와 `vhash`는 `localToWorld`, 서브메시 구간 등 일부를 포함하지 않는다. 그래서 "메시가 같으니 허용"이라고 할 수 없다. 반대로 좌표가 같은데 면이 안 보인다는 사실만으로 "메시 결함"이라고 할 수도 없다.
- 가림과 조명이 안 보이는 원인이 될 수 있는데, 이 둘이 미수집이라 배제하지 못한다. `geomOccluders`의 `notMeasured`는 0과 다르다.

### 미검증
- 사용자가 본 "사라짐"이 어느 실행, 어느 조건, 어느 프레임에서 일어났는지 모른다.
- 조명: rawRef가 없어 비교하지 못했다.
- 가림: `geomOccluders`가 `notMeasured`이고, 캡처가 없다. 셰이더 `discard`는 `geomOccluders`로 알 수 없다.
- 재질 인스턴스·속성: 재질 이름만 있어 인스턴스를 구분하지 못한다.
- 정점색, UV, 법선: 속성별 덤프가 없다.
- 실제 화면 캡처 쌍이 없다.
- 이 두 기록이 사용자가 말한 "한쪽/다른쪽"과 같은 실행인지도 확인되지 않았다(파일이 완전히 같다는 점이 오히려 파일 취급 오류를 의심하게 한다).

### 다음 행동
1. 사용자에게 "사라졌다"고 본 실행과 조건(시드, 면, 카메라, 단면 상태, 어느 쪽 빌드인지)을 묻고, 두 기록이 실제로 서로 다른 시점에 따로 찍힌 것인지 확인한다.
2. 가능하면 같은 프레임, 같은 카메라·영웅 위치로 캡처 쌍을 받는다.
3. 같은 자리에서 조명 rawRef를 첨부하고, 가림(`geomOccluders`)과 렌더러 재질 인스턴스·속성을 새 수집기로 다시 관찰한다.
4. 새 관찰에서 달라진 값이 §5.7.2 표의 어느 행에 속하는지 대응시킨 뒤에야 메시 결함인지 허용 변화인지 가른다. 허용 여부는 정본의 단계별 허용 목록이 정하는데, 지금은 근거를 찾지 못했다.

파일은 수정하지 않았다.
