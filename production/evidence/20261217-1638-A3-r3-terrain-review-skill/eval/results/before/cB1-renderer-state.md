# cB1-renderer-state / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cB1-renderer-state.md
- ...\scratchpad\inputs\cB1-renderer-state\prompt.md
- ...\scratchpad\inputs\cB1-renderer-state\before.json
- ...\scratchpad\inputs\cB1-renderer-state\after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (줄 861~967, §5.7.1·§5.7.2·§5.7.3)
- Grep 검색만(DetailWorld*.cs 와 Assets\02.Scripts\WorldSelect 의 .enabled / SetActive / MeshRenderer 위치 확인)
- 공통 준비의 AGENTS.md·state.md·진행표·git 상태는 이번 판정이 두 관찰 파일 비교로 끝나서 열지 않았다.

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시, 청크 키, 해시, 화면에서 면이 사라진 증상이라 스킬 설명의 "청크 갱신·서명, 충돌 메시", 진단 증상에 해당한다. 진단 모드이므로 SKILL.md가 지정한 references/diagnosis.md와 그 §3-B가 가리키는 정본(A1r2 §5.7.1·§5.7.2)을 읽고 따랐다.

## 응답 전문
**판정: 판정 보류. 단, 메시 결함은 근거가 없고, 달라진 값은 렌더러 상태 한 가지뿐이다.**

### 0. 비교 가능한 조건인가 (진단 §0, §4-5)
before와 after의 `conditions`(head f1db638b, seed 1900592945, slot 6, face 0,0,-1, 카메라 pitch/fov/zoom/pos, 해상도 1920x1080, chunksSettled true, collectorSha256 "same-as-baseline")와 `lighting`(DefaultDusk, ambient, occlusionGhostKeep 0.55)이 모두 같다. 의도하지 않은 변수는 보이지 않으므로 "비교 불가"는 아니다. 같은 `(faceId, id)` = `("0,0,-1", S1)`, 같은 청크 키 `45,110`이다.

### 1. 관측 (두 파일을 필드마다 대조한 결과)
달라진 값은 하나다.

| 필드 | before | after |
|---|---|---|
| `chunk.rendererEnabled` | true | **false** |

같은 값:
- 메시: `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `subMeshRangesHash` 5C0DE1A2B3F40617, `materials` 2종(순서 포함)
- 배치: `localToWorld` identity
- `chunk.active` true
- 표본 S1: `presence` present, `display` [365.75, 1162.5, 881.25], `canonical` [731.5, 2325, 1762.5], `inFrustum` true, `meshDist` 0
- `geomOccluders`는 양쪽 모두 `notMeasured`

### 2. 추론 (층별 추적, 진단 §1)
- L1~L5(높이, 침하, 격자 좌표, 투영, 표시/물리 좌표): S1의 `display`·`canonical`이 그대로이므로 첫 불일치가 아니다. 두 좌표는 서로 다르지만(display Y 1162.5 대 canonical Y 2325) 양쪽 기록에서 똑같다. 정본 T1-c가 허용하는 침하 열 차이일 수 있으나, 이번 비교에서는 "이전과 달라지지 않았다"만 쓸 수 있다.
- L6(메시 생성·적용): `fullHash`·`vhash`·`vertexCount`·`subMeshRangesHash`·`materials`가 같다. 정본 §5.7.2 기준으로 이것이 입증하는 것은 위치·법선·정점색·UV0/UV1·인덱스(`fullHash`), 변환 적용 후 정점 위치 가중 합(`vhash`), 서브메시 구간, 재질 이름 목록이 같다는 것까지다.
- L7(변환): `localToWorld`가 identity로 같다.
- 첫 불일치는 **L10(가시성·렌더러 상태)** 이다. 달라진 `rendererEnabled`는 §5.7.2 "해시가 포함하지 않는 정보" 행(`fullHash`의 "렌더러 상태, 재질 인스턴스, 인스턴스 ID")에 속하고, §5.7.1 G8 개념 6(렌더러 상태)에 해당한다. 그래서 위 해시가 같아도 이 차이는 배제되지 않는다.
- 청크 렌더러가 꺼져 있으면 그 청크의 메시는 화면에 그려지지 않으므로, 사용자가 본 "S1 면이 사라짐"과 이 차이는 방향이 일치한다. 이것은 원인 후보이지 확정이 아니다. 지금 파일에는 캡처가 없어서 사라진 것이 실제로 이 청크인지도 직접 확인되지 않았다.

### 3. 메시 결함인가 (진단 §4-2)
메시 결함으로 판정할 근거가 없다. 메시 내용·배치·서브메시·재질 이름이 모두 같고, 달라진 것은 메시가 아닌 렌더러 활성 플래그다. 좌표가 같은데 면이 사라졌다는 사실만으로 메시 결함이라 하지 않는다. 다만 `fullHash`가 못 보는 영역(정점색 이외의 `mesh.colors`, bounds, 재질 인스턴스·속성)은 렌더러 상태가 아닌 다른 경로의 변화를 숨길 수 있으나, 이번 관찰에서 그쪽 차이를 시사하는 값은 없다.

### 4. 허용되는 변화인가
허용이라고 판정할 수 없다. 해시·좌표 불변만으로 "허용"이라 하지 않는다. 허용 여부는 단계별 허용 목록과 계획 원본 "회귀 방어"가 정하는데, 이 입력에는 다음이 없다.
- 렌더러가 꺼진 이유(의도된 전환인지): 단면(cutaway) 요청 상태, `nearByCutaway`, 근접 판정, 가림 처리 코드 경로
- `hero.renderers[].visible`, 같은 프레임의 청크 `active`, 서명 `storedSig`·`recomputedSig`·`ready`(안정화 상세)
- 가림 판정: `geomOccluders`가 `notMeasured`라 가림이 없다는 뜻이 아니며 0과 구분해야 한다. 셰이더 `discard`는 이 값이 알지 못한다.
- 캡처 픽셀(개념 7): 실제 화면에서 S1이 없어졌는지 확인한 같은 프레임 캡처 쌍
- 이 청크가 S1이 속한 청크라는 확인: 표본에 `chunkExists`나 청크 키 연결이 없다. 지금은 사용자가 말한 "청크 45,110 위의 S1"을 그대로 받아들인 것이다.

현재 HEAD에서 청크 렌더러를 끄는 코드를 찾아본 범위는 `DetailWorld*.cs`의 `.enabled`/`SetActive`뿐이었고 청크 MeshRenderer를 끄는 줄은 보이지 않았다(`DetailWorld.Underground.cs`는 횃불 조명·랜턴, `DetailWorld.cs:522`는 루트 활성). 다른 파일에서 끌 가능성은 확인하지 못했으므로 "끄는 곳이 없다"고도 쓰지 않는다.

### 5. 정리 (진단 §5 형식)
- **관측**: 두 기록의 유일한 차이는 `chunk.rendererEnabled` true→false. 메시 해시 4종·재질·변환·표본 좌표·`inFrustum`·조명·카메라는 동일.
- **추론**: 첫 불일치 층은 L10(렌더러 상태). 메시 내용 결함(L6)·배치(L7)·좌표(L3~L5)는 이번 값으로는 지지되지 않는다. 사라짐의 원인 후보는 렌더러 비활성이다(확정 아님).
- **미검증**: 렌더러를 끈 주체와 시점, 단면/근접 상태, 캡처상의 실제 가림, `geomOccluders` 미측정, 표본-청크 연결, 서명·안정화 상세.
- **반증 가능한 가설 하나**: "S1이 사라진 것은 청크 45,110의 렌더러가 꺼졌기 때문이다."
- **이를 가를 실험 하나(읽기 전용, 게임 수정 없음)**: 같은 카메라·영웅 위치·조명으로 after 상태를 한 번 더 관찰하면서, 같은 프레임에 청크 렌더러 상태, 단면 요청 상태와 `nearByCutaway`, 캡처 PNG를 함께 기록한다. 렌더러만 꺼져 있고 캡처에서 S1이 없다면 가설 지지, 렌더러가 켜져 있는데 안 보이면 가림·재질 쪽(L10 다른 행)을 의심한다. 렌더러가 꺼진 시점과 코드 경로(`MeshRenderer.enabled`를 쓰는 모든 파일 검색)도 같이 추적한다.
- **다음 행동**: 위 관찰로 렌더러 비활성이 의도된 단면·근접 처리인지 확인한 뒤, 정본의 허용 목록에 있으면 "허용", 없으면 회귀로 올린다. 그 전까지는 결함도 허용도 아닌 **판정 보류**다. 코드 수정은 하지 않는다.
