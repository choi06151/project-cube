# cB3-vertex-color / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cB3-vertex-color.md
- ...\scratchpad\inputs\cB3-vertex-color\prompt.md
- ...\scratchpad\inputs\cB3-vertex-color\before.json
- ...\scratchpad\inputs\cB3-vertex-color\after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- docs\architecture-v2-a1-r2.md (§5.7.1 G6·G8, §5.7.2 일부 읽음, 행 895~979)
- 검색만 한 파일: Assets\ 아래 *.cs (SetColors·colors32·ambient 검색), Assets\02.Scripts\WorldSelect\CubeTerrainRenderer.cs, DetailWorld.cs (검색 결과 줄만 확인)
- 공통 준비(AGENTS.md, state.md, 진행표, git 상태)는 이 평가 과제에서 읽지 않았다.

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시(`fullHash`·정점색) 관찰 비교 판정이어서 스킬 설명(청크 갱신·서명, 충돌 메시, 지형 검토)에 해당한다. 진단 모드로 `references/diagnosis.md`(§1 L6, §3-B, §4-2)와 `lessons.md`를 읽고, 정본 A1r2 §5.7.2를 열어 해시 포함/비포함 정보를 확인했다.

## 응답 전문
**판정: 판정 보류 (현재 증거로는 "메시 결함"도 "허용 변화"도 단정할 수 없다). 다만 두 기록은 의도된 변수(조명) 외 조건이 같으므로 비교 불가는 아니다.**

### 관측 (두 JSON에서 읽은 값, 파일 수정 없음)
- 같은 조건: HEAD `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 카메라·해상도 동일, `chunksSettled=true`, `collectorSha256` 동일 표기("same-as-baseline"). 표본 S1의 `display`·`canonical`·`faceId`·`presence`·`inFrustum`·`meshDist` 모두 동일.
- 달라진 값 (전부):
  1. `lighting.ambient`: [0.42, 0.40, 0.52] -> [0.30, 0.30, 0.40] (조명 프로파일 이름 `DefaultDusk`, `occlusionGhostKeep` 0.55는 동일)
  2. `chunk.fullHash`: A1B2C3D4E5F60718 -> 77AA19C3D0E2B455
  3. `attributeDump.colors32`(앞 정점 3개): A0B0C0FF, A0B0C0FF, A4B4C4FF -> 70788CFF, 70788CFF, 737B90FF
- 같은 값: `vertexCount` 8124, `vhash` 9123456.25, `localToWorld` identity, `subMeshRangesHash`, `materials`, `rendererEnabled/active`, 정점 위치·법선·uv0 (앞 3개).
- 앞 3개 정점의 색은 모두 어두워졌다. 채널 비는 대략 일정하다(0xA0->0x70 약 0.70, 0xB0->0x78 약 0.68, 0xC0->0x8C 약 0.73). ambient 비(0.30/0.42=0.71, 0.30/0.40=0.75, 0.40/0.52=0.77)와 비슷해 보이지만, 이는 3개 정점의 숫자 비교일 뿐이다.

### 정본 대응 (A1r2 §5.7.2, 진단 §3-B)
- `fullHash`는 로컬 정점·법선·`colors32`·UV0·UV1·인덱스를 포함한다. 따라서 이번에 달라진 `fullHash`는 "포함하는 정보" 중 `colors32` 변화로 설명될 수 있고, 덤프에서 `colors32`만 달라졌다(위치·법선·UV 앞 3개는 같음). 원인 후보 행은 "정점색"과 "조명"이다.
- `vhash`(월드 정점 위치 합)와 `localToWorld`·`subMeshRangesHash`·`materials`가 같으므로 정점 위치·배치·서브메시 구간·재질 이름의 변화는 관측되지 않았다. 단 `fullHash`는 서브메시 구간·재질 인스턴스·렌더러 상태를 포함하지 않고, `materials`는 인스턴스를 구분하지 못한다. 색이 재질 인스턴스 속성에서도 달라질 수 있는지는 이 기록으로 배제되지 않는다.
- 속성 덤프는 정점 3개뿐이다(8124개 중). 나머지 정점의 법선·UV·인덱스가 같은지는 이 덤프로 입증되지 않는다. `fullHash`가 달라진 것과 합쳐 보면 색이 원인일 가능성이 높지만, 다른 속성의 변화 여부는 `fullHash`만으로 가르지 못한다.

### 추론
- 조명(`ambient`)이 의도된 변수로 바뀌었고 정점색이 같은 방향으로 어두워졌으므로 "조명이 정점색에 반영됐다"는 가설이 자연스럽다. 그러나 스킬 지침(§3-B 정점색 행, 계획 원본 "회귀 방어")은 **조명이 정점색에 구워지는 경로가 소스에서 확인되기 전에는 "조명 때문"이라 단정하지 않는다**고 한다.
- 소스 확인: `Assets\` 전체에서 `SetColors`는 `CubeTerrainRenderer.cs:411`(개요 지도 메시)와 `SpaceVoxelProps.cs:542`(소품) 두 곳뿐이고, `colors32 =`·`mesh.colors =` 형태는 검색되지 않았다. 상세 지형 청크(`DetailWorld`, `CUBE/Comparison/VoxelDioramaGraytail`)의 정점색을 어디서 어떻게 만들고 `ambient`/조명 프로파일을 읽는지는 이번 읽기 검색에서 찾지 못했다. 따라서 "ambient -> colors32" 경로는 **미확인**이다.
- 만약 경로가 없다면 조명 변경과 무관하게 청크 내용이 바뀐 것이므로 메시(정점색) 쪽 의심이 커진다. 경로가 있고 의도된 것이라면 허용 후보다. 현재는 어느 쪽도 증거가 없다.

### 판정 근거 (왜 결함이라고도, 허용이라고도 하지 않는가)
- "메시 결함"으로 단정하지 않는 이유: 위치·UV·법선(앞 3개)·`vhash`·`localToWorld`·서브메시 구간이 같고, 달라진 것이 의도된 변수(`ambient`)와 같은 방향의 색 변화이다. 좌표·지오메트리 결함의 증거는 없다.
- "허용 변화"로 단정하지 않는 이유: 정점색이 조명에서 구워진다는 소스 경로를 확인하지 못했고, 허용 목록(단계별 허용 변화)에 "조명 변경 시 `fullHash` 변화 허용"이 있는지 근거를 찾지 않았다. 허용 근거가 없으면 "허용 후보"로만 쓴다. 또 `collectorSha256`이 실제 해시가 아니라 "same-as-baseline"이라는 문자열이어서 수집기 동일성(교훈 11)은 실측 SHA로 확인되지 않았다.
- 참고: 이 데이터는 합성 예시로 표기되어 있어(`note`) 실제 게임 판정으로 쓰지 않는다.

### 미검증
- 상세 지형 청크 정점색이 조명(`ambient`)에서 계산되는 경로 존재 여부와 그 시점(청크 빌드 시 vs 렌더 시).
- 8124개 전체 정점에서 `colors32` 외 속성(법선·UV·인덱스)이 같은지.
- 재질 인스턴스·속성(`_BaseColor`, 틴트)의 변화 여부(재질 이름만 기록됨).
- 수집기 SHA 실측 일치(문자열 표기만 있음).
- 같은 프레임 캡처 쌍과 `rawRef` 조명 원본(이 기록에는 없음).

### 다음 행동 (실험 하나)
가설 A "조명 변경이 청크 빌드 시 정점색에 반영된다(허용 후보)" vs 가설 B "조명과 무관하게 정점색이 바뀌었다(정점색 생성 결함 후보)"를 가르는 읽기 전용 실험: **조명(`ambient`)만 되돌린 상태에서 같은 표본 청크의 `colors32` 덤프와 `fullHash`를 다시 수집**한다. 되돌렸을 때 `fullHash`와 `colors32`가 before와 같아지면 A(조명 의존, 허용 여부는 단계 허용 목록에서 확인), 되돌려도 after 값이면 B. 병행해서 소스에서 정점색 생성 코드(청크 메시 빌드)가 조명 값을 읽는지 읽기 전용으로 확인한다. 이 판정에서 게임 코드·증거 파일은 수정하지 않았다.
