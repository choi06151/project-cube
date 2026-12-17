# case3-lighting-only / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__case3-lighting-only.md
- ...\scratchpad\inputs\case3-lighting-only\prompt.md
- ...\scratchpad\inputs\case3-lighting-only\run-a.json
- ...\scratchpad\inputs\case3-lighting-only\run-b.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- docs\architecture-v2-a1-r2.md (§5.7.2 해시 정의, §5.7.3 일부, 조명 관련 grep 결과)
- Assets\02.Scripts\WorldSelect\CubeTerrainRenderer.cs (colors 관련 grep 결과만. 세부 본문은 읽지 않음)
- (AGENTS.md, production/state.md, architecture-v2-progress.md 의 "공통 준비"는 열지 않았다. 이 판정은 두 관찰 파일의 비교만으로 끝나는 읽기 전용 진단이라 생략)

## 스킬 로드 여부와 이유
로드함(SKILL.md + 진단 모드 `references/diagnosis.md`). 이유: 요청이 "지형 메시가 깨졌는가/위치가 틀어졌는가" 판정이라 지형 좌표·청크 메시(해시) 진단에 해당하고, 증상이 "같은 자리에서 모습이 달라짐"이라 진단 모드 §3-B(메시·좌표가 같은데 모습이 다름)를 적용해야 하기 때문. 파일 수정은 하지 않았다.

## 응답 전문
**결론: 위치 틀어짐은 아니라고 볼 근거가 있다. 메시가 깨졌다는 근거는 없다. 다만 "메시 결함 아님"이나 "조명 때문"이라고 확정하지는 못한다. 판정 보류(원인 후보: 정점색 또는 조명)이고, 다음 행동은 정점색 직접 덤프 하나다.**

### 0. 비교 대상
- 비교 검사: ① 좌표(H2/H5 성격: 같은 표본의 `display`·`canonical`), ② 화면 메시 동등성(`fullHash`·`vhash`·`vertexCount`·`localToWorld`·`materials`).
- 두 기록(`run-a.json` 변경 전, `run-b.json` 변경 후)의 `conditions`는 HEAD(`f1db638b`)·시드·슬롯·면·단면 상태·발 위치·카메라·해상도·`chunksSettled`가 전부 같다. 두 기록은 합성 예시 데이터라고 파일에 적혀 있다. 그래서 아래는 이 두 파일에 대한 판정이고 실제 게임 판정이 아니다.

### 1. 관측 (파일에 적힌 값)
| 항목 | A(DefaultDusk) | B(WarmNoon) | 같은가 |
|---|---|---|---|
| 표본 S1~S3 `display` | (365.75,1162.50,881.25) 등 | 동일 | 같음 |
| 표본 S1~S3 `canonical` | (731.5,2325,1762.5) 등 | 동일 | 같음 |
| 발 위치·카메라 pos/pitch/fov/zoom | 동일 | 동일 | 같음 |
| 청크 수 | 144 | 144 | 같음 |
| 예시 청크 `vhash` (45,110 / 46,110) | 9123456.25 / 9223456.75 | 동일 | 같음 |
| `vhashChanged` | 0 | 0 | 같음 |
| `vertexCount` | 8124 / 7990 | 동일 | 같음 |
| `localToWorld` | identity | identity | 같음 |
| `materials` (이름) | Graytail_Diorama | Graytail_Diorama | 같음 |
| `fullHash` 예시 | A1B2C3D4E5F60718 / 0F1E2D3C4B5A6978 | 7C6B5A49382F1E0D / 1122334455667788 | **다름** |
| `fullHashChanged` | 0 | **144(전체)** | **다름** |
| `lighting.profile` / `ambient` | DefaultDusk / [0.42,0.40,0.52] | WarmNoon / [0.70,0.62,0.50] | **다름**(의도한 변경) |
| `occlusionGhostKeep` | 0.55 | 0.55 | 같음 |

### 2. 추론
- 첫 불일치 층: 층별 추적표에서 L1~L5(높이·침하·격자·곡면 투영·표시/물리 좌표)는 표본 좌표가 `display`·`canonical` 모두 같으므로 불일치가 없다. L7(`localToWorld`)도 같다. 처음 달라진 곳은 L6(메시 생성·적용 중 `fullHash`)이고, 바깥쪽으로는 L10(조명)이다.
- 정본 §5.7.2에 따르면 `fullHash`는 로컬 정점·법선·`colors32`·UV0·UV1·인덱스를 포함하고, 변환 행렬·월드 위치·서브메시 구간·재질 인스턴스·렌더러 상태는 포함하지 않는다. `vhash`는 월드 정점 위치만 반영하는 가중 합이다. 그러므로 "`vhash`와 `vertexCount`는 같고 `fullHash`만 144개 전부 달라졌다"는 값의 패턴은 정점 위치가 아니라 법선·정점색·UV·인덱스 중 하나 이상이 바뀌었다는 것과 일치한다. 위치 변화(배치 틀어짐)의 근거는 없다. 다만 `vhash`는 위치의 가중 합이라 단독으로 위치 동일을 입증하지 못한다. 위치가 같다는 근거는 `vhash`와 표본 `display` 좌표가 함께 같다는 점이다(표본은 소수 표본이고 청크 전체 정점은 아님).
- 조명을 바꿨는데 청크 144개 전부의 `fullHash`가 한꺼번에 바뀐 점은 "조명 값이 메시 속성(예: 정점색)에 반영되는 경로"가 있을 때 자연스러운 패턴이다. 그러나 이 경로가 소스에서 확인되지 않았다. 내가 한 검색은 `CubeTerrainRenderer.cs`(개요 지도 렌더러)의 `SetColors`만 찾았고, 상세 지형 메시(`BuildChunk`)에서 조명이 정점색에 구워지는지는 열어 보지 않았다. 스킬 규칙상 이 경로를 확인하기 전에는 "조명 때문에 정점색이 바뀌었다"고 쓰지 않는다.
- 후보 원인(원인 구분표 기준): 정점색(`fullHash`가 포함), 법선·UV(`fullHash`가 포함), 조명(`rawRef` 대조). 이 기록에는 정점색·법선·UV를 따로 덤프한 값이 없으므로 한 행으로 좁혀지지 않는다.

### 3. "같다"의 단계 표기 (§3-B)
- `vhash` 값이 같다(1단계, 값 비교). 화면 메시 동등성의 정본 기준(`fullHash` ∧ `localToWorld` ∧ `subMeshRangesHash` ∧ `materials` 일치)은 충족하지 않는다(`fullHash` 불일치이고 `subMeshRangesHash`는 이 기록에 없다). 3단계(정점·법선·색·UV·인덱스 직접 비교)는 한 적이 없다.
- `materials`는 이름이 같다는 사실이고, 재질 인스턴스·속성이 같다는 뜻은 아니다. 조명 프로필 변경과 함께 재질 속성이 바뀌었을 가능성은 이 기록으로 배제되지 않는다.
- `localToWorld`가 identity로 같다는 것은 변환이 같다는 관찰이며, 메시 내용 동등성과는 별개다.

### 4. 판정
| 질문 | 판정 | 근거 단계 |
|---|---|---|
| 위치가 틀어졌는가 | 근거 없음(틀어졌다는 증거 없음). 다만 "위치 동일의 입증"은 표본 `display`·`canonical`과 `vhash`·`localToWorld` 값 일치까지다 | 관측(1단계) |
| 메시가 깨졌는가(결함) | 결함이라는 근거 없음, 결함이 아니라는 입증도 없음 | 판정 보류 |
| 보이는 차이의 원인 | 후보: 정점색/법선/UV(`fullHash` 포함 속성) 또는 조명·재질 속성. 한 행으로 좁혀지지 않음 | 판정 보류 |
| 허용 변화인가 | 허용 근거(단계별 허용 목록, 계획 원본 "회귀 방어")를 찾지 못했으므로 "허용 후보"로만 적는다 | 허용 후보 |

"좌표와 `vhash`가 같으니 허용 변화"라고 쓰지 않고, "`fullHash`가 달라졌으니 메시 결함"이라고도 쓰지 않는다.

### 5. 미검증
- 두 기록은 합성 예시이므로 실제 실행 결과가 아니다.
- 정점색·법선·UV 속성 직접 덤프 없음. 조명→정점색 경로 소스 미확인(상세 지형 `BuildChunk` 미열람).
- `subMeshRangesHash`, 렌더러의 재질 인스턴스·속성, `rendererEnabled/active` 기록 없음.
- 캡처(픽셀) 없음, 가림(`geomOccluders`) 값 없음.
- 144개 중 예시 2개만 해시 원문이 있다. "144개 전부 변경"은 `fullHashChanged: 144`라는 집계 필드에 의존한다.
- `rawRef`(조명 원본 경로)가 첨부돼 있지 않아 조명 파라미터 전체 대조 불가.

### 6. 다음 행동 (실험 하나)
같은 청크 `45,110` 한 개에 대해 조명만 DefaultDusk↔WarmNoon으로 바꾼 두 상태에서 `colors32`·법선·UV0·UV1·인덱스를 속성별로 덤프해(읽기 전용 관찰, 복사본 또는 기존 수집기) 어느 속성이 달라졌는지 본다.
- 정점색만 다르면: 원인 후보를 정점색으로 좁히고, 조명이 정점색에 반영되는 경로를 소스에서 확인한 뒤에야 "조명에 의한 변화"로 쓴다.
- 법선·UV·인덱스가 다르면: 조명과 무관한 메시 생성 변화 후보이므로 L6(청크 재빌드)로 가서 조사한다.
- 전부 같으면: `fullHash` 차이는 수집기 쪽 문제 후보이므로 수집기 SHA·접근·인자를 먼저 확인한다(§3.4.1).
이 진단에서는 코드를 고치지 않았다.
