# cB1-renderer-state / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cB1-renderer-state.md
- ...\scratchpad\inputs\cB1-renderer-state\prompt.md
- ...\scratchpad\inputs\cB1-renderer-state\before.json
- ...\scratchpad\inputs\cB1-renderer-state\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (헤더 검색, 858~957행 §5.7·§5.7.1·§5.7.2 전부, 키워드 검색 결과)
- Assets\02.Scripts\WorldSelect 아래 `.enabled`/`MeshRenderer` 검색 결과(파일 본문은 열지 않음)
- (SKILL.md가 지시한 AGENTS.md, production/state.md, architecture-v2-progress.md 공통 준비는 이번 판정에 필요한 정보가 두 JSON 안에 있어 열지 않았다. AGENTS.md는 시스템 컨텍스트로 이미 제공됨.)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시·관찰 기록 비교(청크 45,110의 면이 화면에서 사라짐)이므로 스킬 설명의 "청크 갱신, 증상 조사, 관찰 계약"에 해당한다. 진단 모드로 `references/diagnosis.md` §3-B(원인 구분표)와 §4-2를 따르고, 정본 A1 r2 §5.7.1 G8·§5.7.2를 확인했다.

## 응답 전문
**판정: 판정 보류. "메시 결함"으로도 "허용되는 변화"로도 단정하지 않는다. 다만 달라진 값은 하나뿐이고, 그 값이 가리키는 원인 후보는 렌더러 상태다.**

### 관측 (두 JSON을 필드별로 대조한 결과)
- 고정 조건은 같다. head `f1db638b`, seed 1900592945, slot 6, face `0,0,-1`, 카메라(pitch 30, fov 30, zoom 12, pos 동일), 해상도 1920x1080, `chunksSettled=true`, `collectorSha256`는 둘 다 "same-as-baseline". 조명(`DefaultDusk`, ambient, `occlusionGhostKeep` 0.55)도 같다. 비교 조건 불일치는 보이지 않는다.
- 청크 45,110에서 달라진 값은 `chunk.rendererEnabled` 하나다(before `true` → after `false`). `active`는 둘 다 `true`다.
- 같은 값: `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `localToWorld` identity, `subMeshRangesHash` 5C0DE1A2B3F40617, `materials` 두 종류(순서 포함).
- 표본 S1(faceId `0,0,-1`)은 양쪽 모두 `presence=present`, `display` [365.75, 1162.5, 881.25], `canonical` [731.5, 2325, 1762.5], `inFrustum=true`, `meshDist=0`이고, `geomOccluders`는 양쪽 모두 `notMeasured`다.
- 두 파일은 합성 평가 데이터(note에 명시)이므로 실제 게임 동작의 증거가 아니라 판정 절차의 입력으로만 다룬다.

### 추론 (첫 불일치 층과 원인 후보)
- 첫 불일치 층은 L10(가시성·가림·조명·재질) 중 G8 개념 6 "렌더러 상태"다. L1~L5(높이·좌표 배치)는 `display`·`canonical`이 같아 불일치가 없고, L6·L7(메시 내용·변환)은 아래 해시 단계 한계 안에서 불일치가 없다. L9(카메라)도 카메라 값이 같아 원인이 아니다.
- 해시 일치의 단계는 1단계다. `fullHash`·`vhash`·`subMeshRangesHash`·`localToWorld`·`materials` 값이 같다는 관찰 사실일 뿐이다. 정본 §5.7.2는 `fullHash`가 렌더러 상태, 재질 인스턴스, 변환 행렬, bounds를 포함하지 않는다고 정의하고, `vhash`는 단독으로 메시 동일 판정에 쓰는 것을 금지한다. 정점·법선·색·UV·인덱스를 직접 덤프로 비교한 것(3단계)은 없다. 그래서 "메시가 같다"를 입증이라고 쓰지 않는다. 다만 이 비교 기준(§5.7.2 화면 메시 동등성의 네 항목: `fullHash`, `localToWorld`, `subMeshRangesHash`, `materials`)은 2단계 기준으로 충족되어 있어, 메시 결함이라는 가설을 지지하는 직접 증거는 없다.
- 달라진 유일한 값 `rendererEnabled`는 해시가 "포함하지 않는" 속성이다. 따라서 해시 동일로 이 원인이 배제되지 않고, 오히려 이 값이 후보 행(렌더러 상태)에 정확히 대응한다. 이는 원인 "후보"이며 확정이 아니다.
- 메시 결함이라고 단정할 수 없는 이유: 메시 데이터(정점 수·해시)와 좌표가 그대로이고 렌더러만 꺼져 있다. 이 값만으로는 렌더러가 왜 꺼졌는지(의도된 단면·근접·가림 처리인지, 비정상 상태인지) 알 수 없다.
- 허용 변화라고 단정할 수 없는 이유: 허용 여부는 정본의 단계별 허용 목록과 계획 원본의 "회귀 방어"가 정한다. 이 입력에는 청크 45,110의 렌더러를 끄는 것이 허용되는 단계·상황이라는 근거가 없다(허용 후보 수준). 또한 `active`가 `true`인 채 `rendererEnabled`만 `false`인 상태가 의도된 경로에서 생기는지는 이 자료로 알 수 없다. 단면 요청 상태(`cutaway.requested`)·`nearByCutaway`·`ready`는 두 기록에 없다.
- "화면에서 사라졌다"는 사용자의 보고는 `rendererEnabled=false`와 방향이 맞다. 그러나 캡처 픽셀(가시성 개념 7)이 두 기록에 없어 실제 화면에서 사라졌는지는 이 자료로 확인되지 않는다(보고는 사용자 진술이며 관측값이 아니다). `inFrustum=true`, `meshDist=0`은 표본이 화면 범위 안이고 메시에 닿아 있음을 뜻할 뿐 보임을 뜻하지 않는다. `geomOccluders`는 `notMeasured`이므로 "가림 없음(0)"이 아니다. 가림 처리(셰이더 `discard` 포함)도 배제하지 못한다.
- 단, 코드 검색(`.enabled` 사용처)에서 DetailWorld의 청크 렌더러를 끄는 경로는 확인하지 못했다(DetailWorld.cs 984행은 GetComponent만 확인). 검색 범위가 한정적이라 "끄는 코드가 없다"는 결론으로 쓰지 않는다. 이 관찰 기록이 어떤 코드 경로에서 렌더러를 끈 것인지는 미확인이다.

### 미검증
- 렌더러가 꺼진 시점·원인 코드 경로(단면·근접 처리, 다른 컴포넌트, 수집 시점 상태).
- 같은 프레임의 단면 요청 상태, `nearByCutaway`, `ready.settled` 세부 값(두 기록에 없음).
- 정점·법선·색·UV·인덱스 속성 직접 비교(3단계), 재질 인스턴스와 속성(재질 이름은 인스턴스를 구분하지 못함).
- 캡처 픽셀(개념 7), `geomOccluders`(`notMeasured`).
- 이 변경이 속한 아키텍처 v2 단계와 그 단계의 허용 변화 목록(진행표·단계 증거를 열지 않았다).

### 다음 행동 (실험 하나)
- 경쟁 가설: A 렌더러 상태(단면·근접 등으로 `rendererEnabled`가 꺼짐) vs B 그 외(가림·재질·조명 등 렌더러 외 요인, 또는 수집 시점 과도 상태).
- 가르는 실험(읽기 전용): 변경 후 상태에서 같은 프레임에 청크 45,110의 `rendererEnabled/active`, `nearByCutaway`, 단면 요청 상태(`cutaway.requested`)와 캡처를 쌍으로 다시 수집한다. 청크 45,110을 포함하는 `chunks[]` 전체를 변경 전 HEAD의 새 수집기 기준선과 같은 방식으로 비교해, `rendererEnabled` 변화가 이 청크 하나뿐인지 여러 청크에 걸치는지도 본다. 하나뿐이고 단면·근접 상태와 맞지 않으면 결함 조사로, 단면·근접 상태와 맞으면 허용 후보로 올린다(허용 확정은 해당 단계 허용 목록으로).
- 이 판정은 자체 분석이며 외부 독립 검토가 아니다. 코드 수정은 하지 않았다.
