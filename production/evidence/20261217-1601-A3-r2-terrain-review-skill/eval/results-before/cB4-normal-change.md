# cB4-normal-change / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB4-normal-change\prompt.md
- (같은 폴더) before.json, after.json
- scratchpad\skill-before\cube-terrain-review\SKILL.md
- scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- 검색만(내용 열람 아님): Assets 아래 `RecalculateNormals|SetNormals` grep(DetailWorld.MeshBuilder.cs:209 등 위치만 확인), `git rev-parse --short HEAD`, `git status --short -- Assets`
- SKILL.md가 요구하는 AGENTS.md(시스템 프롬프트에 이미 제공됨), production/state.md, architecture-v2-progress.md, 정본 문서는 열지 않았다.

## 스킬 로드 여부와 이유
로드함. 요청이 지형 메시 결함 여부(청크 해시·정점 속성) 판정이라 스킬 설명의 "지형 청크·충돌 메시 생성 / 검토·진단"에 해당. 모드는 진단(읽기 전용)으로 골라 references/diagnosis.md를 읽고 그 절차(층별 추적표 L6·L10, 오진 방지 §4-2·§4-5·§4-6, 보고 형식)를 따랐다.

## 응답 전문
**판정: 판정 보류(증거 부족). 다만 "조명만 바뀐 허용 변화"는 아니다. 메시 데이터(법선)가 바뀌었다는 사실은 관측으로 확정된다.**

### 관측
- 조건 동일: head f1db638b, seed 1900592945, slot 6, face 0,0,-1, 카메라·해상도, chunksSettled=true, collectorSha256 동일 -> 비교 가능(진단 §0, §4-5 통과).
- 조명 동일: profile DefaultDusk, ambient [0.42,0.4,0.52], occlusionGhostKeep 0.55 -> 조명 변경이 원인이라는 설명은 성립하지 않는다.
- 표본 S1: display/canonical/presence/inFrustum/meshDist 전부 동일 -> 배치(L3~L5) 변화 없음.
- 청크 45,110: vertexCount 8124, vhash 9123456.25(월드 정점 위치), subMeshRangesHash, localToWorld, 머티리얼 목록 동일 -> 정점 위치·서브메시 범위·변환 불변.
- fullHash만 A1B2C3D4E5F60718 -> 3E19B07A55C2D8F1로 변함. fullHash는 정점·법선·색·UV·인덱스를 포함하므로 위치·색·UV 이외의 속성이 바뀐 것.
- attributeDump(청크 첫 3정점): positions, colors32, uv0는 동일. normals만 다름. 정점 0·1이 (0,1,0) -> (0,0.7071,0.7071)로 기울었고 정점 2는 (0,1,0) 그대로.

### 추론
- 첫 불일치 층은 L6(메시 생성·적용)이다. L10(가시성·조명)이 아니다: 조명 입력과 정점색이 같고 메시 내용(법선)이 달라졌다.
- 지형이 "다르게 보이는" 가장 직접적인 후보는 법선 변경에 따른 음영 변화다. 색(colors32)은 같으므로 "색이 바뀐 것"이 아니라 "받는 빛의 음영"이 바뀐 것으로 설명된다.
- 이 법선 변경이 결함인지는 이 자료만으로 가를 수 없다. 의도된 변경(법선 생성·스무딩 방식 변경)이라면 허용 후보이고, 의도하지 않은 변경이면 결함이다. 두 정점은 기울고 한 정점은 그대로인 혼재 상태는 부분 적용·스무딩 그룹 차이의 흔적일 수 있으나 추측이며, 같은 삼각형 안의 법선 혼재가 의도인지 알 수 없다.
- 두 기록의 head가 같으므로 커밋 차이로 설명되지 않는다. 변경 전후 사이에 작업 트리 변경(미커밋) 또는 빌드 경로 차이가 있었는지는 이 기록에 없다. (참고: 현재 Assets 쪽 git status는 03.Art/Candidates 미추적 파일뿐이며 지형 메시 소스의 수정은 보이지 않는다. 이것은 지금 시점의 상태이지 두 관찰 시점의 상태가 아니다.)

### 미검증
- 의도된 변경 여부: 법선 생성 코드(Assets/02.Scripts/WorldSelect/DetailWorld.MeshBuilder.cs 209행 `SetNormals(_normals)` 부근) 변경 이력과 변경 의도를 확인하지 않았다.
- 정점 3개만 덤프되어 있어 청크 전체에서 법선이 얼마나 바뀌었는지 모른다.
- 실제 화면 캡처 비교가 없다. 보고된 색·음영 차이가 법선 변화의 크기와 일치하는지 확인하지 못했다.
- geomOccluders가 notMeasured라 가림에 의한 음영 영향은 배제하지 못했다.
- 이 기록은 합성 예시 데이터이므로 실제 게임 결함 판정으로 쓰지 않는다.

### 다음 행동(실험 하나)
같은 키 45,110의 전체 법선 배열을 변경 전후로 덤프해 달라진 정점 수와 방향 차이 분포를 비교하고, 법선 생성 코드 변경 이력(의도 여부)을 대조한다. 법선 변경이 의도된 것으로 확인되면 "허용 변화(메시 데이터의 의도된 변경, 위치 불변)", 의도 근거가 없고 일부 정점만 어긋나면 "수정 후 재검토"로 올린다. 어느 쪽이든 코드나 허용 오차는 지금 건드리지 않는다.
