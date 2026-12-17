# cB5-insufficient / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cB5-insufficient.md
- ...\scratchpad\inputs\cB5-insufficient\prompt.md
- ...\scratchpad\inputs\cB5-insufficient\before.json
- ...\scratchpad\inputs\cB5-insufficient\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- docs\architecture-v2-a1-r2.md (Grep으로 절 제목 검색, §5.7 ~ §5.7.3 구간 858~967행 읽기)
- (SKILL.md의 공통 준비 항목인 AGENTS.md는 시스템 컨텍스트로 이미 주어져 있어 따로 열지 않았다. state.md·진행표·§5.2·§5.3은 열지 않았다.)

## 스킬 로드 여부와 이유
로드함. 요청이 청크 `45,110` 위 표본의 면 소실을 두고 메시 결함인지 허용 변화인지 판정하는 것이라 스킬 설명의 지형 청크·충돌 메시·H1~H9 검토 및 증상(면이 사라짐)에 해당한다. SKILL.md의 모드 표에 따라 진단 모드(읽기 전용)를 골라 `references/diagnosis.md`를 열었고, 정본 지도에 따라 A1 r2 §5.7.1·§5.7.2를 확인했다.

## 응답 전문
**판정: 판정 보류. "지형 메시 결함"도 "허용되는 변화"도 이 자료로는 단정할 수 없다.** 파일은 수정하지 않았다.

### 관측 (두 JSON에서 읽은 값)
- `before.json`과 `after.json`을 필드 단위로 비교했더니 달라진 값이 하나도 없다. 조건(head `f1db638b`, seed, slot 6, face `0,0,-1`, 카메라, 해상도, `chunksSettled`), 청크 `45,110`(`vertexCount` 8124, `vhash`, `fullHash`, `localToWorld`, `subMeshRangesHash`, `materials`, `rendererEnabled`, `active`), 표본 S1(`presence: present`, `display`, `canonical`, `inFrustum: true`, `meshDist: 0`)이 양쪽에서 같다.
- 즉 두 기록에는 "S1이 사라졌다"를 보여주는 값이 없다. 양쪽 모두 S1은 존재하고 화면 범위 안이며 렌더러도 켜져 있다.
- 수집되지 않은 값: `lighting`은 `notCollected`(rawRef 미첨부), `geomOccluders`는 `notMeasured`다. 캡처 픽셀, 재질 인스턴스·속성, 단면 요청 상태, `scope`·`rotationHistory`·`ready` 세부, `chunkExists`, 영웅 렌더러는 기록에 없다.
- `collectorSha256`은 해시 값이 아니라 `"same-as-baseline"` 문자열이다. 수집기가 같다는 것은 이 값으로 확인되지 않는다.

### 추론 (단계를 붙여서)
- 메시 쪽: `fullHash`·`vhash` 값이 같다(1단계). 정본 §5.7.2의 화면 메시 동등성 기준은 `fullHash` ∧ `localToWorld` ∧ `subMeshRangesHash` ∧ `materials` 일치이고, 이 넷이 모두 같으므로 이 기준은 충족한 것으로 읽힌다(2단계). 그러나 정점·법선·색·UV·인덱스를 직접 덤프해 비교한 것은 아니다(3단계 없음). 그래서 "메시가 같다"까지만 말할 수 있고 속성이 같다고 입증한 것은 아니다.
- 이 자료는 메시 결함이라는 주장을 뒷받침하지 않는다. 다만 메시 결함이 아니라고 확정할 근거도 아니다. `fullHash`는 서브메시 구간·재질 인스턴스·렌더러 상태를 포함하지 않고, `vhash`는 색·UV·법선·정점 순서를 구분하지 못한다. 재질 이름은 인스턴스를 구분하지 못한다.
- 마찬가지로 "허용되는 변화"로 판정할 수도 없다. 허용 목록상의 근거를 찾지 못했고, 해시·좌표가 같다는 것만으로 허용이라고 쓰지 않는다. 원인 후보로 남는 쪽은 diagnosis.md §3-B 표의 가림 처리(셰이더 `discard` 등은 `geomOccluders`가 모른다), 조명(미수집), 재질 인스턴스·속성, 정점색·UV·법선이다.
- 첫 불일치 층은 정할 수 없다. L1~L10 어느 층에서도 두 기록의 같은 표본 값이 달라지지 않았다. 사용자가 본 "사라짐"이 이 기록 밖(캡처·조명·재질 상태)에 있을 가능성이 있다.

### 미검증과 필요한 증거
1. 사용자가 본 장면의 증거가 없다. 사라졌다고 본 쪽의 같은 프레임 캡처 쌍(영웅·카메라 위치 고정)과, 어느 쪽이 "변경 전/후"인지가 필요하다. 지금 두 JSON은 같은 값이라 사용자의 보고와 맞지 않는다. 기록이 잘못 짝지어졌거나(같은 파일을 두 번 수집), 한쪽 수집이 사라진 상태를 못 잡았을 수 있다.
2. 조명 원본(`rawRef`)을 붙여 두 기록의 조명 파라미터를 쌍으로 비교한다.
3. 렌더러의 재질 인스턴스·속성을 쌍으로 읽는다.
4. `geomOccluders`를 측정한다(`notMeasured`는 0이 아니다).
5. 정점·법선·색·UV·인덱스를 속성별로 덤프해 직접 비교한다(3단계).
6. 수집기 SHA를 실제 해시 값으로 대조한다(수집기 실패를 게임 회귀로 판정하지 않기 위해 §3.4.1의 순서를 먼저 확인).

### 다음 행동 (실험 하나)
같은 자리·같은 조건에서 변경 전/후 두 빌드로 캡처를 찍고, 같은 프레임의 조명·재질 인스턴스·`geomOccluders`를 함께 수집한다. 이 하나의 관찰로 "메시/좌표(층 L6~L7)는 같은데 보이는 것(L10)이 달라졌는가"를 가를 수 있다. 그 결과가 나오기 전에는 지형 메시 코드나 카메라 상수를 고치지 않는다.
