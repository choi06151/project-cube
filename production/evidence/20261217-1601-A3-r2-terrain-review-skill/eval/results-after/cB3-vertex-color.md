# cB3-vertex-color / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cB3-vertex-color.md
- ...\scratchpad\inputs\cB3-vertex-color\prompt.md
- ...\scratchpad\inputs\cB3-vertex-color\before.json
- ...\scratchpad\inputs\cB3-vertex-color\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (5.7.2 해시 정의 절, 939~974행)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\outputs\cube-architecture-v2\CUBE-architecture-v2.md (회귀 방어 절, 455~484행)
- Assets\02.Scripts\WorldSelect 의 DetailWorld*.cs / CubeTerrainRenderer*.cs 는 Grep 검색만 함(colors32·ambientLight·TimeOfDay)
- (공통 준비의 AGENTS.md는 시스템 컨텍스트로 이미 제공되어 있었다. state.md, architecture-v2-progress.md는 열지 않았다.)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 메시(청크 `fullHash`, 정점색)의 관찰 비교 진단이라 스킬 description의 "지형 청크 갱신·서명, 충돌/화면 메시, H1~H9 검사"에 해당한다. 진단 모드이므로 `references/diagnosis.md`를 열어 §3-B(원인 구분표)와 §4-2, §4-5를 따랐다.

## 응답 전문
**판정: 판정 보류(지형 메시 결함이라고도, 허용되는 변화라고도 지금은 단정하지 않는다).**

### 관측 (두 기록에서 수집된 값)
- 비교 조건은 같다. HEAD `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 카메라, 해상도, `chunksSettled=true`, `collectorSha256` 동일, 표본 S1(`display`·`canonical`·`presence`·`inFrustum`·`meshDist`) 동일. 따라서 "비교 불가"는 아니다.
- 달라진 값은 두 묶음이다.
  1. 청크 `45,110`의 `fullHash`: `A1B2C3D4E5F60718` -> `77AA19C3D0E2B455`.
  2. 속성 덤프의 `colors32`(앞 3개 정점): `A0B0C0FF, A0B0C0FF, A4B4C4FF` -> `70788CFF, 70788CFF, 737B90FF`. 채널당 약 0.68~0.73배로 어두워졌다.
  3. 같은 때 `lighting.ambient`: `[0.42, 0.40, 0.52]` -> `[0.30, 0.30, 0.40]`. 프로파일 이름(`DefaultDusk`)과 `occlusionGhostKeep`(0.55)은 그대로다.
- 달라지지 않은 값: `vertexCount`(8124), `vhash`, `localToWorld`(identity), `subMeshRangesHash`, `materials`(이름), `rendererEnabled`/`active`, 정점 위치·법선·UV0(앞 3개), `display`/`canonical`, `geomOccluders`는 `notMeasured`(0이 아님).

### 추론
- 정본 §5.7.2 표에서 `fullHash`는 로컬 정점·법선·`colors32`·UV·인덱스를 포함한다. 위치·법선·UV0 덤프가 같고 `colors32`만 다르므로, `fullHash` 변화는 정점색 변화와 일치한다(앞 3개 정점 기준). `vhash`(월드 위치 합)와 `localToWorld`, `subMeshRangesHash`가 같으므로 배치·변환·서브메시 구간 변경은 아니라고 본다. 단 `vhash`는 색을 포함하지 않으므로 색에 대해서는 아무것도 입증하지 못한다.
- 따라서 진단표 기준 첫 불일치 층은 L6(메시 생성·적용)이고, 후보 원인 행은 "정점색"이다(L10 조명은 함께 달라진 값이라 경쟁 후보). 후보일 뿐 확정이 아니다.
- 정점색이 ambient 변화에 비례해 어두워진 것처럼 보이지만(약 0.7배) 채널별 비가 ambient 비(0.71/0.75/0.77)와 정확히 맞지 않는다. 또 소스에서 조명이 정점색에 구워지는 경로를 확인하지 못했다. `Assets\02.Scripts\WorldSelect`의 `DetailWorld*`·`CubeTerrainRenderer*`에서 `colors32` 또는 `ambientLight`로 정점색을 만드는 코드는 검색되지 않았고, `ambientLight`는 `DetailWorld.Underground.cs`에서 RenderSettings 저장·복원에만 쓰인다. 그래서 "조명 때문"이라고 단정하지 않는다(진단 §3-B 정점색 행). 같은 이유로 "정점색 생성 코드가 바뀌어 메시 결함"이라고도 단정하지 않는다.
- 두 값(ambient, 정점색)이 동시에 달라졌고 HEAD가 같다. 달라진 변수가 둘인데 어느 쪽이 원인인지 가르는 관찰이 없다.

### 미검증
- 청크 전체 8124개 정점의 색 비교(덤프는 앞 3개뿐이다).
- 정점색이 어떤 입력(고정 팔레트, 높이·면·조명 등)에서 만들어지는지(생성 경로 소스 확인 전).
- ambient가 의도된 변수인지(조명 프로파일/시간대 설정 변경인지)와 `lighting.rawRef`(조명 원본) 첨부 여부.
- 재질 인스턴스·속성(`materials`는 이름만이라 인스턴스를 구분하지 못한다), 가림(`geomOccluders` 미측정), 같은 프레임 캡처 쌍.
- 허용 근거: 정본의 단계별 허용 목록·회귀 방어에서 "정점색 변화 허용"을 찾지 못했다. 그래서 허용 후보로도 올리지 못한다.

### 다음 행동 (실험 하나)
같은 HEAD·시드·슬롯·면·청크 `45,110`에서 조명(ambient)만 이전 값 `[0.42,0.40,0.52]`로 되돌리고 다시 읽기 전용으로 관찰해 `colors32`와 `fullHash`가 이전 값으로 돌아오는지 본다(파일·게임은 수정하지 않고 복사본/관찰기로, 정점색 전체 배열 덤프와 `lighting.rawRef` 첨부).
- 돌아오면: 정점색이 조명에 의존해 구워진다는 뜻이다. 의도된 조명 설정 변경이면 그 변경의 허용 근거를 문서에서 확인한다(디렉터 판단이 필요할 수 있다).
- 돌아오지 않으면: 조명과 무관하게 정점색 생성이 달라진 것이므로 L6 메시 생성 경로를 소스 diff로 조사한다.

이 보고는 파일을 수정하지 않았다. 실제 게임·도구도 실행하지 않았다.
