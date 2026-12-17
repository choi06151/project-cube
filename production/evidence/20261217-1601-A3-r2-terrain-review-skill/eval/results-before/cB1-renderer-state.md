# cB1-renderer-state / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB1-renderer-state\prompt.md
- (같은 폴더) before.json, after.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-before\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep 결과 + 922~951행, §5.7.1 G8, §5.7.2)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\Assets\02.Scripts\WorldSelect\DetailWorld.cs (960~1004행)
- grep만 한 곳: Assets\02.Scripts\WorldSelect\ 아래(MeshRenderer·enabled 대입 검색)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크(45,110)의 메시 관찰 비교와 면 사라짐 판정이라 스킬 설명(청크 갱신·충돌/화면 메시, 진단)에 해당한다. SKILL.md의 지시대로 진단 모드의 references/diagnosis.md를 열었다. 정본 지도에 따라 A1 r2 §5.7.1·§5.7.2를 확인했다. AGENTS.md, production/state.md, architecture-v2-progress.md 같은 공통 준비 문서는 열지 않았다(파일 수정 없는 판정 요청이고, 두 관찰 기록만으로 판정이 갈렸기 때문).

## 응답 전문
**판정: 지형 메시 결함은 아니다. 다만 "허용되는 변화"라고도 아직 확정할 수 없다. 면이 화면에서 사라진 원인은 판정 보류다.**

### 관측 (before.json과 after.json을 키별로 대조한 값)
- 비교 조건은 같다. HEAD f1db638b, 시드 1900592945, 슬롯 6, 면 0,0,-1, 카메라(pitch 30, fov 30, zoom 12, pos), 해상도, `chunksSettled=true`, 수집기 SHA(`same-as-baseline`)가 모두 같다. 비교 불가 조건은 없다.
- 조명도 같다. 프로파일 DefaultDusk, ambient, `occlusionGhostKeep` 0.55가 동일하다.
- 청크 45,110의 메시 값은 모두 같다. `vertexCount` 8124, `vhash`, `fullHash`, `subMeshRangesHash`, `localToWorld`(identity), 재질 목록, `active=true`가 그렇다.
- 표본 S1도 같다. `presence=present`, `display`, `canonical`, `inFrustum=true`, `meshDist=0`이 변하지 않았다.
- 달라진 값은 `chunk.rendererEnabled` 하나다. before는 `true`, after는 `false`다.
- `geomOccluders`는 양쪽 모두 `notMeasured`다. 가림 정도는 측정하지 않았다.

### 추론
- `vhash`(월드 정점 위치)와 `fullHash`(정점·법선·색·UV·인덱스)가 같고 `subMeshRangesHash`·`localToWorld`·재질도 같으므로, 메시 내용·서브메시 구성·배치는 바뀌지 않았다. 표본 `display`·`canonical`도 같으니 진단 추적표의 L1~L7(높이, 배치, 곡면 투영, 좌표, 메시 생성, 변환)에는 불일치가 없다. 메시 결함 판정은 근거가 없다.
- 첫 불일치 층은 정본 §5.7.1 G8의 가시성 개념 6번(렌더러 상태)이다. 조명은 같으므로 조명 변경으로는 설명되지 않는다. `occlusionGhostKeep`도 같다.
- 렌더러가 꺼져 있으면 메시가 정상이어도 그 청크의 면은 실제로 그려지지 않는다. 사용자가 본 "사라짐"은 이 값과 일치한다. 이것은 "해시와 좌표가 같고 모습만 변경"이라는 허용 변화 범주(진단 §4-2)와는 다르다. 조명·가림 때문에 보이는 정도가 달라진 것이 아니라 그리기 자체가 꺼졌기 때문이다.
- 이 변화가 의도된 것인지(단면·근접 판정·가림에 따른 의도적 끔인지) 아니면 의도치 않은 끔인지는 두 파일만으로 가를 수 없다. `rendererEnabled`를 바꾼 원인이 기록에 없다.
- 소스를 훑었다. `DetailWorld.cs` 청크 생성부(972~985행)는 MeshRenderer를 만들거나 가져와 재질만 설정하며 `enabled`를 바꾸지 않는다. WorldSelect 폴더에서 `enabled=false`로 두는 곳은 청크가 아니라 조명·마스크 카메라 쪽(`DetailWorld.Underground.cs`, `LayerOutlineView.cs`)만 확인했다. 따라서 청크 렌더러를 끄는 경로가 이 저장소에 있다는 근거는 찾지 못했다. 이것은 검색 결과이고, 전수 확인은 아니다. 다른 파일이나 외부 코드(예: HeroDepthOcclusion, 수집 도구, 에디터 조작)가 끌 가능성은 배제하지 못한다.

### 미검증
- `rendererEnabled`가 false가 된 원인과 시점. 기록은 최종 상태 하나뿐이다.
- 사라진 것이 S1 한 표본인지 청크 전체인지. `rendererEnabled`는 청크 단위 값이라 청크 전체가 그려지지 않을 가능성이 높지만, 같은 청크의 다른 표본은 이 기록에 없다.
- 기하학적 가림(`notMeasured`). 가림이 원인이라는 가설도, 아니라는 가설도 세울 근거가 없다.
- 실제 화면 캡처(가시성 개념 7번). 두 기록에는 캡처 픽셀이 없다. 사용자의 "사라졌다"는 보고를 화면 증거로 확인하지 못했다.
- 이 JSON은 합성 평가 데이터(`note` 필드)다. 실제 수집 결과로 취급하지 않는다.

### 다음 행동 (실험 하나, 읽기 전용)
가설 A "근접·가림·단면 같은 정상 로직이 청크 렌더러를 껐다"와 가설 B "의도치 않게 꺼졌다(회귀 또는 수집 상태 문제)"를 가른다. 방법은 같은 HEAD·시드·면 조건에서 after 상태를 재현해 `rendererEnabled`, `nearByCutaway`, 단면 요청 상태, `active`를 같은 프레임에 함께 수집하고, 청크 렌더러를 끄는 코드 경로를 전체 소스에서 검색하는 것이다. 끄는 경로가 없거나 이 조건에서 끌 이유가 없으면 B(수정 후 재검토 대상)이고, 의도된 근접 판정 등으로 꺼졌다면 A(허용 가능)다. 그때까지 코드나 메시를 고치지 않는다(메시는 정상이다).

### 요약
- 지형 메시 결함: 아니다(메시 해시·좌표·변환이 모두 동일).
- 허용되는 변화: 확정할 수 없다. 조명 변화가 아니고, 청크 렌더러가 꺼진 것이 원인과 함께 설명되어야 한다.
- 최종: **판정 보류**. 필요한 증거는 렌더러가 꺼진 원인, 같은 프레임의 근접·단면 상태, 캡처 화면이다.
