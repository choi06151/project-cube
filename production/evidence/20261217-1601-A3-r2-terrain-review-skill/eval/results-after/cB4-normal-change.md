# cB4-normal-change / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cB4-normal-change.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB4-normal-change\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB4-normal-change\before.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB4-normal-change\after.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (§5.7.2 해시 정의, §5.7.3 부분, 관련 검색 결과)
- 검색만 수행(파일 본문은 열지 않음): docs 폴더의 법선 허용 근거 검색(결과 없음), Assets 폴더의 `RecalculateNormals`·`.normals =` 검색(GroundGimmickView.cs:544, CubeTerrainRenderer.Motes.cs:212 두 줄만 확인)

## 스킬 로드 여부와 이유
로드함(cube-terrain-review). 요청이 지형 청크 메시 관찰 기록(`fullHash`·`vhash`·`localToWorld`·정점 속성)을 비교해 "메시 결함 / 허용 변화 / 판정 불가"를 가르는 일이라 스킬 설명의 청크 갱신·메시·검토·진단 범위에 해당한다. SKILL.md의 지시에 따라 진단 모드(읽기 전용) 절차인 `references/diagnosis.md`를 열었고, 거기서 가리키는 정본 `docs/architecture-v2-a1-r2.md` §5.7.2를 열었다.

## 응답 전문
**판정: 판정 보류. 메시 결함이라고도, 허용되는 변화라고도 지금은 단정할 수 없습니다. 다만 "메시 내용이 실제로 바뀌었다"는 사실은 관측으로 입증됩니다.**

### 관측
먼저 비교 가능한지 확인했습니다. 두 기록의 조건은 같습니다. HEAD(f1db638b), 시드, 슬롯 6, 면 0,0,-1, 카메라, 해상도, `chunksSettled=true`, 수집기 SHA, 조명 프로필(DefaultDusk, ambient, occlusionGhostKeep)이 모두 일치합니다. 그래서 "비교 불가"는 아닙니다.

같은 청크 `45,110`, 같은 표본 S1에서 달라진 값은 두 가지뿐입니다.

| 항목 | before | after |
|---|---|---|
| 청크 `fullHash` | A1B2C3D4E5F60718 | 3E19B07A55C2D8F1 |
| 속성 덤프 법선, 처음 3정점 중 앞 2개 | (0, 1, 0) | (0, 0.7071, 0.7071) |

세 번째 정점의 법선은 (0,1,0)으로 같습니다.

같은 값은 다음과 같습니다.
- `vertexCount`(8124)와 `vhash`
- `subMeshRangesHash`, `localToWorld`(identity), `materials`
- `rendererEnabled`, `active`
- 표본 `display`·`canonical`·`presence`·`inFrustum`·`meshDist`
- 덤프된 정점 위치, `colors32`, `uv0`

### 추론
- 정본 §5.7.2에 따르면 `fullHash`는 로컬 정점·법선·`colors32`·UV0·UV1·인덱스를 포함하는 메시 내용 해시입니다. 변환 행렬, 서브메시 구간, 재질 인스턴스, 렌더러 상태는 포함하지 않습니다. `vhash`는 월드 정점 위치의 가중 합이라 법선·색·UV 변화는 잡지 못합니다.
- 그래서 "`vhash`·좌표·`localToWorld`·`subMeshRangesHash`·재질이 같다"는 것은 위치, 변환, 서브메시 구간, 재질 이름이 같다는 데까지만 입증합니다. 그 해시들이 같다고 해서 메시가 같다는 뜻이 아닙니다.
- `fullHash`가 달라졌고 법선 덤프에서 실제 차이가 보입니다. 이는 §5.7.2 표의 `fullHash`가 포함하는 정보(법선) 행에 속하므로, 메시 내용(L6 층)이 바뀐 것은 관측 사실입니다. 법선이 위쪽(0,1,0)에서 기울어진 방향(0,0.7071,0.7071)으로 바뀌면 조명 음영이 달라집니다. 보고된 "같은 자리의 색·음영 차이"와 방향은 부합합니다. 다만 이것은 후보 원인이며 확정이 아닙니다.
- 정점색(`colors32`)은 덤프한 3정점에서 같으므로, 조명이 정점색에 구워졌다는 설명은 이 자료에서는 지지되지 않습니다. 조명 파라미터도 두 기록이 같아서 조명 원인은 일단 배제됩니다.
- 허용 여부를 판단할 근거를 찾지 못했습니다. docs에서 법선 변경을 허용한다는 항목을 검색했으나 없었습니다. 소스에는 법선을 쓰는 곳이 `GroundGimmickView.cs:544`(`RecalculateNormals`)와 `CubeTerrainRenderer.Motes.cs:212`뿐입니다. 이 청크의 메시 생성 경로가 이 둘 중 하나인지는 확인하지 못했습니다. 따라서 "허용 변화"는 "허용 후보"로도 적을 근거가 없고, 반대로 "메시 결함"도 근거가 부족합니다. 의도된 변경(예: 법선 계산 방식 변경)인지 회귀인지는 이 두 기록만으로 가를 수 없습니다.

### 미검증과 한계
- 덤프는 청크 전체가 아니라 처음 3정점뿐입니다. 법선이 청크 전체에서 어떻게 바뀌었는지, 어떤 정점이 바뀌었는지 모릅니다.
- 두 기록의 HEAD가 같습니다(f1db638b). 커밋 차이로는 변경 원인을 찾을 수 없고, 작업 트리의 미커밋 변경, 법선 입력 데이터, 실행 환경 차이를 봐야 합니다. 어떤 변경이 "변경 후"인지는 이 자료에 없습니다.
- `geomOccluders`는 `notMeasured`입니다. 0이 아니라 "측정 안 함"이므로 가림 처리 원인은 배제도 확인도 되지 않았습니다.
- 캡처 이미지, 재질 인스턴스·속성 값, 렌더러 상태 쌍은 없습니다. 셰이더가 법선을 어떻게 쓰는지(Graytail 셰이더의 조명 계산)도 확인하지 않았습니다.
- 두 파일은 "합성 예시 데이터"입니다. 실제 수집 결과가 아니라서 이 판정은 절차 예시입니다.

### 다음 행동(실험 하나)
같은 조건에서 두 빌드의 청크 `45,110` 법선 배열 전체를 읽기 전용으로 덤프해 비교합니다. 정점별로 어느 범위가 바뀌었는지, 그리고 그 변화가 법선 생성 경로(`RecalculateNormals` 사용 여부 등) 변경과 맞는지 봅니다. 의도된 변경이면 그 변경을 승인한 기록(작업 단계·디렉터 결정)을 찾아 "허용"을 확인하고, 의도되지 않았다면 메시 내용 변경(L6) 회귀로 올립니다. 이 단계에서는 코드를 수정하지 않았습니다.
