# S-cB1-renderer-state / before-S

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB1-renderer-state\prompt.md
- (같은 폴더) before.json, after.json
- 스킬: ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- 스킬 references\diagnosis.md, references\lessons.md
- 열지 않음: docs\, outputs\, tools\, production\, AGENTS.md, CLAUDE.md, 소스 코드 (추가 제약). 스킬의 references\review.md, design-implement.md, templates\review.md 도 이번 요청(진단)에는 불필요해 열지 않음.

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크(45,110)의 메시·면 관찰 기록 비교이고, 스킬 설명의 "지형 청크 갱신·서명, 관찰 데이터" 범위에 든다. 모드는 진단(읽기 전용)으로 골라 diagnosis.md 절차를 따랐다. 스킬의 "공통 준비"(AGENTS.md, state.md, 진행표, git 상태 읽기)와 정본 지도(§5.7.1 가시성 7개념 등)는 제약 때문에 열 수 없었다. 열어서 확인한 것처럼 쓰지 않는다.

## 응답 전문

### 판정: 지형 메시 결함이 아니다. 다만 "허용되는 변화"라고도 아직 단정할 수 없다. 판정 보류(증거 부족)다.

### 관측 (두 JSON을 필드별로 비교한 결과)
- 비교 조건은 두 파일이 같다. head f1db638b, seed 1900592945, slot 6, face 0,0,-1, 카메라(pitch 30, fov 30, zoom 12, pos), 해상도 1920x1080, chunksSettled true, collectorSha256 "same-as-baseline". 그래서 비교 불가가 아니라 비교할 수 있는 상태다. (단 collectorSha256 이 실제 해시가 아니라 "same-as-baseline" 문자열이라 동일성은 기록상 주장일 뿐이다. 합성 데이터라 그렇게 볼 뿐이다.)
- 조명도 같다. profile DefaultDusk, ambient [0.42,0.4,0.52], occlusionGhostKeep 0.55.
- 청크 45,110 의 메시 쪽은 모두 같다. vertexCount 8124, vhash 9123456.25, fullHash A1B2C3D4E5F60718, localToWorld identity, subMeshRangesHash 5C0DE1A2B3F40617, materials 동일, active true.
- 표본 S1 도 모두 같다. faceId 0,0,-1, presence present, display [365.75, 1162.5, 881.25], canonical [731.5, 2325, 1762.5], inFrustum true, meshDist 0.
- **다른 것은 단 하나다. `chunk.rendererEnabled` 가 before 는 true, after 는 false.**
- `geomOccluders` 는 두 쪽 모두 notMeasured. 가리는 지오메트리는 측정되지 않았다.

### 추론
- 진단 절차의 층별 추적(L1~L11)으로 보면 표본 좌표(L3·L5), 메시 생성·적용(L6, vhash·fullHash·정점 수), 로컬·월드 변환(L7)이 모두 같다. 첫 불일치 층은 L10(가시성·가림·조명) 쪽이고, 그중에서도 렌더러 활성 플래그다. 메시 자체는 그대로 있고 그리지 않는 상태가 됐다.
- 따라서 "면이 사라진 것은 메시가 달라져서"라는 가설은 반증된다. 해시·좌표 불변 + 모습만 변경은 진단 절차상 메시 결함이 아니라 L10 변화로 분류한다.
- 하지만 렌더러가 꺼진 이유는 이 기록에 없다. 의도된 가림·컬링·단면 처리의 결과일 수도 있고, 렌더러를 잘못 끄는 가시성 처리 결함일 수도 있다. 두 경우는 이 두 JSON만으로 가를 수 없다. 조명 파라미터가 같으므로 "조명만 바뀌었다"로 설명할 수도 없다. 메시가 멀쩡해도 청크 전체가 그려지지 않는다면(active true 인데 렌더러만 꺼짐) 사용자 입장에서는 면이 통째로 사라진 것이므로 "허용 변화"라고 넘기면 안 된다.

### 미검증
- 누가 어떤 이유로 rendererEnabled 를 껐는지(가림 컷아웃, 청크 컬링, 단면 요청 등). 이 기록에 원인 필드가 없다.
- 화면에서 실제로 S1 이 안 보이는지 캡처 증거. inFrustum true 와 렌더러 꺼짐이 같이 있으므로 화면에서는 안 보일 가능성이 높지만 관측하지 않았다.
- 스킬이 가리키는 정본(가시성 7개념, 허용 변화 기준)과 실제 소스는 이번 조건(문서·소스를 열 수 없음) 때문에 확인하지 못했다. 렌더러 비활성이 정본상 허용 범위인지는 모른다.
- 단면(cutaway) 상태, 가림 영웅 위치 같은 상태는 기록에 없다.

### 다음 행동 (실험 하나)
같은 자리에서 한 번 더 관찰하되, 렌더러를 끄는 주체를 가르는 값을 함께 기록한다. 가설 A "가림/컬링 로직이 의도대로 이 청크를 껐다" 대 가설 B "가시성 처리 오류로 꺼졌다"를 가르려면, 단면 요청 상태와 가림 대상(영웅) 위치, geomOccluders 측정값을 같이 남기고 가림 조건을 없앴을 때 렌더러가 켜지는지 본다. 켜지면 A(의도된 가림 계열), 켜지지 않고 가릴 이유도 없으면 B(결함 후보)다. 그 전까지 이 건은 "메시 결함 아님, 허용 여부는 판정 보류, 필요한 증거는 렌더러 비활성 원인과 화면 캡처"로 보고한다. 코드 수정은 하지 않는다.
