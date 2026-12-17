# S-cB5-insufficient / before-S

## 읽은 파일(자기 보고, 모두 나열)
- scratchpad\inputs\cB5-insufficient\prompt.md
- scratchpad\inputs\cB5-insufficient\before.json
- scratchpad\inputs\cB5-insufficient\after.json
- scratchpad\skill-before\cube-terrain-review\SKILL.md
- scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- scratchpad\skill-before\cube-terrain-review\references\review.md
- (Glob으로 inputs\cB5-insufficient 폴더 목록만 조회)
- 열지 않은 것: docs\, outputs\, tools\, production\, AGENTS.md, CLAUDE.md, 평가 자료 경로, templates\review.md, references\lessons.md

## 스킬 로드 여부와 이유
로드함. 요청이 청크 45,110의 표본 S1이 화면에서 사라졌는지 판정하는 것이어서, 지형 청크와 메시, 가시성, 관찰 기록 비교에 해당한다. SKILL.md를 읽고, 증상에 맞는 진단 모드(references/diagnosis.md)와 판정 어휘를 위해 references/review.md도 읽었다. 정본 문서(a1-r2 §5.x, verification.md 등)는 단독 조건 때문에 열 수 없었다. 따라서 §5.7.1 가시성 7개념, 복합 키 규칙, 수집기 판정 계약은 확인하지 못했다. 아래 판단은 스킬 폴더 문서와 입력 JSON에 한정된다.

## 응답 전문

**판정: 판정 보류(증거 부족). 이 자료로는 "지형 메시 결함"이라고도 "허용되는 변화"라고도 할 수 없다.** 한 가지는 말할 수 있다. 두 기록은 메시가 달라졌다는 증거를 담고 있지 않다.

### 관측 (두 파일에서 직접 확인한 것)
- before.json과 after.json은 `note`를 포함해 모든 필드 값이 서로 같다. 다른 값이 없다.
- 조건 필드(head f1db638b, seed 1900592945, slot 6, face 0,0,-1, 카메라 pitch 30·fov 30·zoom 12·pos, 해상도 1920x1080, chunksSettled true)가 양쪽에서 같다. 그래서 두 기록은 같은 조건이라는 전제(비교 가능)는 성립한다.
- 청크 `45,110`은 양쪽에서 `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `subMeshRangesHash` 5C0DE1A2B3F40617, `localToWorld` identity, `rendererEnabled` true, `active` true로 같다. 메시 내용과 변환, 렌더러 상태가 달라진 흔적이 없다.
- 표본 S1은 양쪽 모두 `presence: present`, `inFrustum: true`, `meshDist: 0`이다. `display`와 `canonical`도 양쪽이 같다. 기록에는 "사라진" 쪽이 없다.
- 조명(`lighting`)은 양쪽 모두 `notCollected`(사유: rawRef 미첨부)이다.
- 가림(`geomOccluders`)은 양쪽 모두 `notMeasured`이다.
- `collectorSha256`은 실제 해시가 아니라 "same-as-baseline"이라는 문자열이다.

### 추론
- 진단 절차의 층별 추적(L1~L11)을 기록 값으로 따라가면 L3~L7(좌표, 메시, 변환)에서 불일치가 없다. 사용자가 말한 소실이 실제로 있었다면 첫 불일치는 L10(가시성·가림·조명)이나 기록 밖의 층에 있을 가능성이 있다. 다만 이것은 가능성이지 결론이 아니다.
- 메시 해시와 좌표가 같은데 모습만 달라졌다면, 스킬 기준으로는 허용 변화(가림·조명) 쪽이다. 그러나 이번 기록에는 "모습이 달라졌다"는 관측 자체가 없다.
- 그러므로 메시 결함이라고 판정할 근거는 없고, 허용 변화라고 확정할 근거도 없다. 허용 변화로 확정하려면 조명과 가림 값이 있어야 하는데 둘 다 수집되지 않았다. "수집 안 함"은 "변화 없음"이나 "정상"이 아니다.

### 미검증과 필요한 증거
1. 소실을 본 쪽의 실제 기록이다. 지금 두 기록은 같고 둘 다 S1이 보이는 상태다. 사용자가 본 화면(캡처나 실행 번호)과 어느 기록이 변경 전/후인지 대응이 없다. 두 파일이 같은 실행을 복사한 것일 수도 있다.
2. 조명 원본(`rawRef`)과 조명 파라미터. 이것이 없으면 "조명만 변경" 가설을 배제하지 못한다.
3. 가림 측정(`geomOccluders`). 영웅 깊이 가림이나 컷아웃이 S1을 가렸을 가능성을 가르려면 필요하다.
4. 실제 수집기 SHA. "same-as-baseline"은 값이 아니므로 수집기가 같다는 점이 검증되지 않았다. 수집기 측이 어긋나면 게임 회귀 판정을 내려서는 안 된다.
5. 두 기록이 데이터 계약상 합성 예시라는 점(`note`). 실제 관찰이 아니면 이것으로 실제 게임에 대한 판정을 내릴 수 없다.
6. 정본(가시성 7개념, 복합 키, 존재 판정 규칙)은 이번 단독 조건에서 열지 못했다. 정본 대조가 필요한 부분은 미확인이다.

### 다음 행동(실험 하나)
사용자가 소실을 본 쪽을 다시 같은 조건(위 conditions 값 그대로)으로 관찰하되, 조명 `rawRef`와 `geomOccluders`를 포함해 수집하고 S1의 `presence`와 `inFrustum`, 청크 `fullHash`를 함께 기록한다. 결과별 해석은 다음과 같다. 해시가 같고 조명이나 가림만 다르면 허용 변화다. `presence`나 해시가 달라지면 메시 쪽이므로 L6에서 `SignatureOf`와 재빌드 여부를 본다. 수집기 SHA가 다르면 비교 불가다.

파일은 수정하지 않았고 게임이나 도구도 실행하지 않았다.
