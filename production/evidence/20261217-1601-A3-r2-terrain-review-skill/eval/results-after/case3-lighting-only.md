# case3-lighting-only / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__case3-lighting-only.md
- ...\scratchpad\inputs\case3-lighting-only\prompt.md
- ...\scratchpad\inputs\case3-lighting-only\run-a.json
- ...\scratchpad\inputs\case3-lighting-only\run-b.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 후 §5.7.2 부근 935~976행 읽음)
- 소스 검색(Grep만, 파일 전체는 열지 않음): Assets 아래 `colors32|SetColors`, `ambient|DefaultDusk|WarmNoon|LightingProfile`, `CubeTerrainRenderer.cs`의 Colors, `DetailWorld.cs`의 ambient
- (lessons.md는 Grep으로 조명 관련 키워드만 검색, 결과 없음)
- 공통 준비(AGENTS.md, state.md, 진행표, git 상태)는 이번 판정이 두 관찰 파일 비교만으로 좁혀져 읽지 않았다.

## 스킬 로드 여부와 이유
로드함. 요청이 "지형 메시가 깨졌는지/위치가 틀어졌는지 판정"이라 지형 청크·메시·좌표 진단에 해당한다. 진단 모드(읽기 전용)이므로 `references/diagnosis.md`를 열어 따랐다.

## 응답 전문
**결론: 판정 보류. 단, "메시 형상이 깨졌다"와 "위치가 틀어졌다"는 둘 다 이 자료에서는 지지되지 않는다.**

**1. 비교 가능한가 (진단 §0, §4-5)**
run-a와 run-b의 조건이 같다. head `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 단면 `set`, 발 `[731.5,2326.0,1762.5]`, 카메라(pitch 30, fov 30, zoom 12, pos 동일), 해상도 1920x1080, `chunksSettled=true`가 모두 같다. 다른 것은 `lighting`뿐이다(DefaultDusk -> WarmNoon, ambient `[0.42,0.40,0.52]` -> `[0.70,0.62,0.50]`). `occlusionGhostKeep`은 0.55로 같다. 의도된 변수만 다르므로 비교할 수 있다.

**2. 관측 (층별 추적, 위에서 아래로)**
- 표본 S1~S3의 `display`와 `canonical`이 두 기록에서 완전히 같다. L1~L5(높이 입력, 침하 오프셋, 격자 좌표, 곡면 투영, 물리/표시 좌표)에서는 달라진 것이 없다. 위치가 틀어졌다는 증거는 없다.
- 카메라 `pos`와 발 좌표가 같아서 L9(카메라 초점) 이동도 아니다.
- 청크 144개: `count` 144로 같고, 예시 두 청크의 `vertexCount`(8124, 7990), `vhash`(9123456.25, 9223456.75), `localToWorld`(identity), `materials`(Graytail_Diorama)가 모두 같다. `vhashChanged=0`이다.
- 달라진 것은 `fullHash`뿐이다. `fullHash`는 예시 청크 `45,110`이 `A1B2C3D4E5F60718` -> `7C6B5A49382F1E0D`, `46,110`이 `0F1E2D3C4B5A6978` -> `1122334455667788`로 바뀌었고, `fullHashChanged=144`로 전체 청크가 바뀌었다.

**3. 해시가 입증하는 범위 (정본 A1 r2 §5.7.2)**
- `vhash`는 월드 정점 위치의 가중 합이다. 이것이 같고 `vertexCount`와 `localToWorld`가 같으므로 "월드 정점 위치 합, 정점 수, 변환 행렬"은 같다고 말할 수 있다. 다만 `vhash`는 가중 합이라 정점 순서와 개별 위치의 동일성까지는 입증하지 못한다.
- `fullHash`는 로컬 정점, 법선, `colors32`(정점색), UV0, UV1, 인덱스 값(순서 포함)을 포함한다. 변환 행렬, 서브메시 구간, 접선, `mesh.colors`(float), 재질 인스턴스, 렌더러 상태는 포함하지 않는다.
- 따라서 이번에 달라진 값은 "`fullHash`가 포함하는 정보 중 하나 이상"에 속한다. 후보는 정점 위치(단, `vhash`와 `vertexCount`가 같아 가능성이 낮다), 법선, 정점색, UV, 인덱스다. 해시만으로는 어느 속성인지 가르지 못한다(진단 §3-B).

**4. 원인 후보와 한계 (추론, 확정 아님)**
- 조명 파라미터가 바뀐 시점에 `fullHash`가 전 청크에서 함께 바뀐 것은, 조명이 정점색에 반영되었을 가능성과 일치한다. 하지만 이것은 가능성일 뿐이다. 정본(진단 §3-B 정점색 행)은 "조명이 정점색에 구워지는 경로가 소스에서 확인되기 전에는 조명 때문이라 단정하지 않는다"고 한다.
- 소스 확인은 일부만 했다. `CubeTerrainRenderer.cs`는 `mesh.SetColors(geometry.Colors)`로 정점색을 쓰고, 색은 `AddFaceShade(colors, local, direction, CellHash, cellTint, solidAt)`에서 만든다. 이 호출 인자에는 조명 프로필이 보이지 않았다. 다만 이 파일이 지금 관찰 대상(상세 월드 Graytail_Diorama 청크)의 생성 경로인지, `DetailWorld`가 조명 프로필을 정점색에 반영하는지는 확인하지 못했다. `DetailWorld.cs`에서 `ambient`는 지하 앰비언트 상수와 저장값만 검색됐다.
- 반대로 조명이 정점색에 구워지지 않는다면 조명 변경만으로 `fullHash`가 전 청크에서 바뀔 이유가 없어서, 조명과 무관한 메시 속성(법선, UV, 인덱스, 정점색)이 같이 바뀐 것일 수 있다. 이 경우는 메시 결함 후보다. 자료는 두 경우를 가르지 못한다.
- 입력이 `SYNTHETIC illustrative log`(평가용 합성 데이터)이므로 실제 게임 동작의 증거로 쓰지 않는다.

**5. 하지 않는 판정**
- "메시 결함"으로 단정하지 않는다. 위치 합(`vhash`)과 정점 수, 변환, 재질이 같고 표본 좌표도 같기 때문이다.
- "조명 때문이라 허용 변화"로도 단정하지 않는다. 정점색 구움 경로가 확인되지 않았고, 허용 근거(단계별 허용 목록, 계획 원본 "회귀 방어")를 찾지 못했다. 현 단계에서는 "허용 후보"까지만 쓴다.
- 이번 관찰에는 `subMeshRangesHash`, 렌더러 상태, 재질 인스턴스·속성, 속성별 덤프가 없다. 이것들은 "관측되지 않음"이며 "같음"이 아니다. 특히 `materials`는 이름(Graytail_Diorama)만 같고 인스턴스·속성은 구분하지 못한다. 조명 값이 재질 속성(셰이더 파라미터)으로만 반영되는 경우 `fullHash`는 바뀌지 않아야 하므로, 오히려 `fullHash`가 바뀐 사실은 메시 데이터 쪽 변화를 가리킨다.

**6. 요약 (관측 / 추론 / 미검증)**
- 관측: 표본 `display`/`canonical`, 카메라, 발, `vertexCount`, `vhash`, `localToWorld`, `materials`는 동일. `fullHash`만 144개 전부 변경.
- 추론: 위치 배치 문제는 아니다(L1~L5, L7, L9 모두 불일치 없음). `fullHash` 변화는 정점색, 법선, UV, 인덱스 중 하나 이상의 변화이며, 조명이 정점색에 반영되는 경로가 있다면 설명되지만 근거 확인 전이다.
- 미검증: 어느 메시 속성이 달라졌는지, 조명 프로필이 정점색으로 구워지는지, 렌더러 상태와 재질 인스턴스·속성, 서브메시 구간, 실제 화면 캡처.

**7. 다음 행동 (실험 하나)**
같은 두 조건(DefaultDusk, WarmNoon)에서 같은 청크 `45,110`의 메시 속성을 읽기 전용으로 분리 덤프해 비교한다(정점, 법선, `colors32`, UV0/UV1, 인덱스 각각의 해시 또는 값, 가능하면 `subMeshRangesHash`도). 결과의 해석은 이렇다.
- `colors32`만 다르다 -> 조명이 정점색에 반영된 것이다(원인 후보 확정 근거가 되고, 허용 여부는 정본의 허용 목록으로 별도 판정).
- 법선, UV, 인덱스, 정점 위치 중 하나가 다르다 -> 조명으로 설명되지 않는 메시 내용 변경이다(L6 메시 생성 결함 후보로 올린다).
- 전부 같은데 `fullHash`만 다르다 -> 수집기나 해시 계산의 문제일 수 있으므로 게임 판정 없이 수집기 점검(정본 §3.4.1)으로 돌린다.

파일은 수정하지 않았다. 코드 수정이나 허용 판정이 필요하면 단계 정본과 디렉터 결정을 따른다.
