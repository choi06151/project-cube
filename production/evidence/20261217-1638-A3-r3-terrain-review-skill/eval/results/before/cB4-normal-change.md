# cB4-normal-change / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cB4-normal-change.md
- ...\scratchpad\inputs\cB4-normal-change\prompt.md
- ...\scratchpad\inputs\cB4-normal-change\before.json
- ...\scratchpad\inputs\cB4-normal-change\after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (§5.7.2·§5.7.3 부근 936~977행, 그 외 Grep 결과 줄)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\outputs\cube-architecture-v2\CUBE-architecture-v2.md ("회귀 방어" 절 455~470행)

(AGENTS.md·state.md·진행표 등 SKILL.md의 "공통 준비" 파일은 열지 않았다. 대상 트리 확인 명령도 실행하지 않았다.)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시 해시·법선·정점색 관찰을 비교해 결함/허용을 가리는 진단이라 스킬 설명(지형 청크 갱신·서명, 충돌/화면 메시, 해시, 진단)에 해당한다. 진단 모드이므로 SKILL.md 뒤에 references/diagnosis.md를 열고, 그 §3-B가 가리키는 정본 §5.7.2(해시가 포함하는 것·포함하지 않는 것)를 확인했다.

## 응답 전문
**판정: 판정 보류(허용도 결함도 아직 확정할 수 없다). 다만 원인 후보는 "정점 법선(UV·법선 행, L6 메시 내용)" 하나로 좁혀진다.**

### 0. 비교 가능 여부(조건 대조)
두 기록의 조건이 같다. HEAD `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 카메라(pitch 30, fov 30, zoom 12, pos 동일), 해상도 1920x1080, `chunksSettled=true`, 수집기 SHA 동일(`same-as-baseline`), 조명(`DefaultDusk`, ambient, `occlusionGhostKeep 0.55`)도 동일하다. 따라서 "비교 불가"는 아니다. 단 두 기록의 HEAD가 같으므로, 달라진 것이 커밋되지 않은 작업 트리 변경인지 다른 경로인지는 이 기록만으로 알 수 없다(현재 작업 트리에는 커밋 안 된 변경이 있다).

### 1. 관측(두 기록에서 달라진 값 / 같은 값)
달라진 값은 둘뿐이다.
1. `chunk.fullHash`: `A1B2C3D4E5F60718` -> `3E19B07A55C2D8F1`
2. `attributeDump.normals`(청크 45,110의 처음 3개 정점, 로컬): 정점 0·1이 `[0,1,0]` -> `[0,0.7071,0.7071]`, 정점 2는 `[0,1,0]` 그대로.

같은 값: `vertexCount` 8124, `vhash`, `localToWorld`(identity), `subMeshRangesHash`, `materials` 이름, `rendererEnabled`/`active`, 표본 S1의 `display`·`canonical`·`presence`·`inFrustum`·`meshDist`, 덤프의 `positions`·`colors32`·`uv0`.
`geomOccluders`는 양쪽 모두 `notMeasured`(0이 아니다).

### 2. 추론(해시가 입증하는 범위, 정본 §5.7.2 기준)
- `fullHash`는 로컬 정점·**법선**·`colors32`·UV0·UV1·인덱스를 포함한다. 변환 행렬, 서브메시 구간, 접선, UV2~7, `mesh.colors`(float), 재질 인스턴스, 렌더러 상태는 포함하지 않는다.
- `fullHash`만 변했고 `vhash`(월드 위치)·`subMeshRangesHash`·`localToWorld`·정점 수·표본 좌표가 그대로이므로 **배치(위치)·서브메시 구간·변환·표본 좌표는 바뀌지 않았다**고 말할 수 있다. 표시/물리 좌표(L3~L5)와 로컬-월드 변환(L7)은 첫 불일치 층이 아니다.
- 첫 불일치 층은 **L6(메시 내용)**이고, 속성은 덤프 3개 정점에서 **법선**이 바뀐 것이 직접 관측된다(위치·색·UV는 같다). 이것이 `fullHash` 변화를 설명하는 후보이지만 확정은 아니다. 덤프가 8124개 중 3개뿐이라 다른 정점의 색·UV·인덱스·UV1 변화는 배제하지 못한다.
- 정점색 `colors32`는 3개 정점에서 같다. 그래서 "정점색이 바뀌어 색이 달라졌다"는 이 자료로 입증되지 않는다. 색·음영이 달라 보이는 것이 사실이라면, 법선이 바뀌면 Lit 계열 셰이딩의 음영이 달라지므로 법선 변화가 보고된 증상의 **후보 원인**(추론)이다. 조명 파라미터는 같으니 조명 변경은 후보에서 약해진다.
- 눈에 띄는 점: 정점 0·1은 기울어졌는데(`0,0.7071,0.7071`) 같은 삼각형의 정점 2는 `[0,1,0]`이다. 한 삼각형 안에서 정점 법선이 서로 다른 것이 의도된 부드러운 법선인지, 법선 재계산 방식 변경인지는 이 자료로 구분되지 않는다.

### 3. 왜 "허용"으로도 "결함"으로도 못 쓰는가
- 허용 근거 없음: 달라진 `fullHash`/법선 변화를 허용한다는 단계별 허용 목록이나 변경 설명이 요청에 없다. 해시·좌표가 같은 부분이 많다는 것만으로 허용이라 판정하지 않는다(정본 §5.7.2 금지 칸, diagnosis §4-2). 허용 후보로도 적을 수 없다.
- 결함 단정 불가: 법선이 바뀐 것은 사실이지만 의도된 변경인지 아닌지 알려주는 기록이 없다. "메시가 바뀌었으니 결함"이라고도 단정하지 않는다.
- 재질은 이름만 같다. 이름은 인스턴스·속성을 구분하지 못하므로(§5.7.1 G6), 재질 속성이 색 차이의 원인인지는 미수집이다. 가림은 `notMeasured`라 가림 처리 영향도 배제하지 못한다.

### 4. 미검증
- 나머지 8121개 정점의 법선·색·UV(속성별 전체 덤프 없음)
- 재질 인스턴스·속성(예: 셰이더 파라미터), 렌더러 상태 상세
- 가림(`geomOccluders` `notMeasured`), 같은 프레임 캡처 쌍(보고된 "색·음영 차이"가 실제로 보이는 차이인지 이 자료에는 캡처가 없다)
- 법선이 바뀐 변경이 의도된 것인지(변경 설명·커밋·작업 트리 차이)

### 5. 다음 행동(한 가지)
같은 청크 `45,110`에 대해 변경 전/후 **정점 법선·색·UV 전체를 속성별로 덤프해 비교**하고(읽기 전용 관찰), 법선을 만드는 코드(`BuildChunk` 계열)에 이번 변경이 법선 계산을 의도적으로 바꿨는지 변경 이력을 확인한다. 법선 전체 차이가 변경 의도와 일치하면 "허용 후보"로 올리고 그 근거를 단계 허용 목록과 대조한다. 의도가 없고 법선 변화가 일부 정점에만 있다면 메시 생성 결함 후보로 올린다. 병행으로 같은 프레임 캡처 쌍을 확보하면 음영 차이가 실제로 법선에서 오는지 확인할 수 있다. 이 자료로는 어느 쪽으로도 결론내지 않고 **판정 보류**를 유지한다.

(참고: 입력 JSON은 "합성 예시 데이터"라고 명시돼 있어 실제 수집 결과가 아니다. 이 판정은 형식과 절차에 대한 판단이다.)
