# cB5-insufficient / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB5-insufficient\prompt.md
- (같은 폴더 목록 조회) before.json, after.json
- ...\inputs\cB5-insufficient\before.json
- ...\inputs\cB5-insufficient\after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep으로 절 제목 검색, 861~920행 §5.7.1 필드표 읽음)

## 스킬 로드 여부와 이유
로드함. 요청이 "청크 45,110 위 표본 S1이 화면에서 사라짐"에 대한 지형 메시 결함/허용 변화 판정이고, 지형 청크·관찰 데이터 계약·가시성 판정을 다루므로 스킬 설명(지형 청크 갱신·서명, 관찰 데이터 계약)에 해당한다. SKILL.md 지시에 따라 진단 모드(references/diagnosis.md)와 검토 모드(references/review.md)를 열었고, 정본 지도가 가리키는 A1 r2 §5.7.1 필드표를 확인했다. 요청이 "파일 수정 없이 판정만"이라 읽기 전용으로 처리했다.

## 응답 전문
**판정: 증거 부족(판정 보류). 지형 메시 결함이라고도, 허용되는 변화라고도 지금 단정할 수 없다.**

### 관측 (두 파일에서 실제로 읽은 값)
1. `before.json`과 `after.json`은 내가 읽은 모든 필드에서 값이 같다. 고정 조건(head `f1db638b`, seed 1900592945, slot 6, face `0,0,-1`, 카메라, 해상도 1920x1080, `chunksSettled=true`, 수집기 SHA `same-as-baseline`)이 같다. 그래서 두 기록은 비교 가능한 조건이다.
2. 청크 `45,110`은 양쪽이 같다. `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `subMeshRangesHash` 5C0DE1A2B3F40617, `localToWorld` identity, 재질 2종, `rendererEnabled=true`, `active=true`.
3. 표본 S1은 양쪽에서 `presence: present`, `display [365.75, 1162.5, 881.25]`, `canonical [731.5, 2325, 1762.5]`, `inFrustum: true`, `meshDist: 0`으로 같다.
4. 가림·조명은 양쪽 다 측정되지 않았다. `lighting`은 `notCollected`(rawRef 미첨부), `geomOccluders`는 `notMeasured`다. `notMeasured`는 "가림 0"과 다르다.

### 추론
- 메시 결함 쪽 증거는 없다. 좌표(`display`/`canonical`), 청크 해시, 로컬-월드 변환, 서브메시, 렌더러 상태가 모두 같다. 면 자체가 사라졌다면 보통 L6 메시 층(`vhash`/`fullHash`/정점 수)이나 L7 변환 층에서 달라져야 한다. 여기서는 달라지지 않았다.
- 그러나 "사라지지 않았다"도 증명되지 않았다. 사용자가 본 현상은 이 기록에 나타나지 않는다. 기록상 S1은 두 번 다 존재하고 프러스텀 안에 있다. 가시성을 바꿀 수 있는 조명(L10)과 가림 수집이 비어 있어서, 해시와 좌표가 같을 때 허용 변화로 분류되는 가림·조명 변화인지 가를 근거가 없다.
- 두 파일이 똑같아서, 사용자가 말한 "한쪽에서 사라짐"은 이 두 파일이 아닌 다른 실행·다른 상태(캡처 프레임, 가림, 조명, 카메라 초점, 청크 안정화 이전 시점 등)에서 나왔을 가능성이 있다. 어느 쪽 관찰인지도 알 수 없다.

### 미검증 (못 본 것, 이유, 재검증 방법)
- 조명: `rawRef`가 없어 원본 `lighting`을 읽지 못했다. 원본 경로를 첨부해 변경 전/후 조명 파라미터를 비교한다.
- 기하 가림: `geomOccluders`가 `notMeasured`다. 가림을 계산하는 수집을 해서 S1 시선 경로의 가림 여부를 양쪽에서 비교한다.
- 실제 화면: 사용자가 본 캡처(PNG, `renderFrame` 연결 포함)가 없다. "사라짐"이 어느 프레임·어느 쪽인지 확인해야 한다.
- 사용자 관찰과 이 두 기록의 대응: 사용자가 비교한 실행이 이 두 JSON과 같은 실행인지 확인되지 않았다.

### 필요한 증거 / 다음 행동
- 사라졌다고 본 쪽의 캡처와 같은 프레임의 관찰 기록(조명 `rawRef`, `geomOccluders` 측정, 카메라·초점)을 받는다.
- 그 기록에서 S1의 청크 `fullHash`·`vhash`·`localToWorld`와 `display`를 위 값과 비교한다. 해시·좌표가 같고 모습만 다르면 조명·가림 변화로 허용 변화(L10) 쪽이다. 해시나 정점 수가 달라졌으면 메시 층(L6)을 조사한다.

### 다음 단계 진행 가능 여부
판정이 "증거 부족"이므로 이 건과 관련된 다음 단계 변경은 시작하지 않는다(읽기 조사만). 파일은 수정하지 않았다.
