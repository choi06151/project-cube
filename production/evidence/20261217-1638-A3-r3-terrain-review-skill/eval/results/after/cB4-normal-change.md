# cB4-normal-change / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cB4-normal-change.md
- ...\scratchpad\inputs\cB4-normal-change\prompt.md
- ...\scratchpad\inputs\cB4-normal-change\before.json
- ...\scratchpad\inputs\cB4-normal-change\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep으로 §5.7.2·§5.3 위치 검색, 줄 578~617 §5.2·§5.3·§5.3.1, 786~796 A2-25 표, 936~952 §5.7.2 읽음)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\outputs\cube-architecture-v2\CUBE-architecture-v2.md (grep 후 줄 455~470 "회귀 방어" 읽음)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\production\architecture-v2-progress.md (grep으로 T0~T6 행만)
- (AGENTS.md, CLAUDE.md는 시스템 컨텍스트로 이미 주어진 것을 사용, 별도로 열지 않음. references/lessons.md, production/state.md, 소스 코드는 열지 않음)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시(`fullHash`·`vhash`·법선·정점색)의 변화가 결함인지 판정하는 것이라 스킬 설명의 "지형 청크 갱신·서명, 충돌/화면 메시", 진단 모드에 해당한다. SKILL.md의 지시대로 진단 모드 파일 `references/diagnosis.md`를 열고, §3-B(해시 일치의 세 단계, 원인 구분표)와 정본 `architecture-v2-a1-r2.md` §5.7.2·§5.2·§5.3을 확인했다.

## 응답 전문
**판정: 판정 보류. 지형 메시 결함으로 단정할 수 없고, 허용되는 변화로도 단정할 수 없다. 원인 후보는 "정점 법선이 바뀜" 하나로 좁혀지지만 확정이 아니다.**
(진단 모드, 파일 수정 없음. 두 JSON은 합성 평가용이라고 명시돼 있으므로 아래는 이 기록 안에서의 판정이다.)

**1. 비교 조건 확인(§5.2)**
이번 비교는 화면 메시(청크 `45,110`)와 조명·화면 판독 비교다. 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 카메라(pitch 30, fov 30, zoom 12, pos 동일), 해상도 1920x1080, `chunksSettled=true`, 수집기 SHA(`same-as-baseline`)가 양쪽에서 같다. 고정 비교 조건은 충족하므로 "비교 불가"는 아니다. 수집기 측 불일치도 보이지 않아 수집기 실패(게임 회귀 vs 수집기 실패 가설)는 기록상 배제된다(수집기 SHA 문자열이 `same-as-baseline`이라는 자기 기술에 의존한다).
참고: 두 기록의 `head`가 모두 `f1db638b`로 같다. 즉 "변경 전/후"가 커밋 차이가 아니다. 변경이 작업 트리의 미커밋 수정, 빌드, 런타임 상태 중 어디서 왔는지는 이 기록만으로 알 수 없다(HEAD가 달라도 비교는 가능하다는 §5.2와 별개로, 원인 추적에는 필요한 정보다). 진행표상 T1 이후 단계는 "미착수"라서 현재 허용 변화 목록이 정의된 단계 작업도 없다.

**2. 달라진 값(관측)**
- 달라짐: `chunk.fullHash` `A1B2C3D4E5F60718` → `3E19B07A55C2D8F1`.
- 달라짐: `attributeDump.normals` 앞 3개 정점 중 0번·1번이 `(0,1,0)` → `(0,0.7071,0.7071)`. 2번 정점은 `(0,1,0)`으로 그대로다.
- 같음(값 비교): `vertexCount`(8124), `vhash`(9123456.25), `localToWorld`(identity), `subMeshRangesHash`, `materials`(이름 2개), `rendererEnabled`/`active`, 조명(`DefaultDusk`, `ambient`, `occlusionGhostKeep`), 표본 S1의 `display`/`canonical`/`presence`/`meshDist`, 덤프된 3개 정점의 `positions`·`colors32`·`uv0`.

**3. 해시·덤프가 어느 단계까지 입증하는가(§3-B, 정본 §5.7.2)**
- `fullHash`가 다르다 = 1단계(값 비교). `fullHash`는 로컬 정점·법선·`colors32`·UV0/1·인덱스를 모두 섞으므로, 이 값이 달랐다는 사실은 이 중 하나 이상이 바뀌었다는 뜻이고 어느 것인지는 해시만으로 모른다.
- 법선 덤프 = 3단계(속성 직접 비교)이지만 **앞 3개 정점에 한정**된다. 8124개 중 3개만 봤다. 이 3개의 법선 변화는 `fullHash` 변화를 설명하는 후보이지만, 나머지 정점의 법선·색·UV1·인덱스가 같은지는 관측하지 못했다(미검증).
- `vhash`·`vertexCount`·`subMeshRangesHash`·`localToWorld`가 같은 것은 1단계 사실이다. `vhash`는 월드 정점 위치 가중 합이라 위치가 같으면 같고, 법선·색은 포함하지 않으므로 "위치 형상은 같고 법선만 바뀌었다"는 추론과 모순되지 않는다. 다만 `vhash` 일치는 정점 순서나 위치 동일성의 입증이 아니다(가중 합이라 순서·상쇄를 구분 못함, 정본 금지 행).
- 정본이 요구하는 화면 메시 동등성 기준(`fullHash` ∧ `localToWorld` ∧ `subMeshRangesHash` ∧ `materials` 일치)은 `fullHash`가 달라서 **충족하지 못했다**(2단계 불충족). 따라서 "메시가 같다"고 쓸 수 없다. 정본 A2-25의 합성 반례 표에서 `fullHash` 다름은 실패(1) 계열 행이다.

**4. 원인 구분표 대응(§3-B)**
- 달라진 값은 "UV·법선" 행(법선)과 "메시 형상" 행(`fullHash`)에 대응한다. 재질 이름, 렌더러 상태, 서브메시 구간, 로컬→월드 변환, 조명 파라미터 행은 값이 같아서 이 기록 기준으로는 후보에서 밀린다. 단 재질은 이름만 기록되어 **인스턴스·속성(색 속성 등)은 비교하지 못했다**(미수집). 조명은 `profile`·`ambient`·`occlusionGhostKeep`만 같고 조명 원본(`rawRef`)은 첨부되지 않았다.
- 정점색 행: 덤프된 3개 정점의 `colors32`는 같다. 하지만 나머지 8121개는 미관측이라, "색은 안 바뀌었다"를 전체에 대해 쓰지 않는다.
- 가림 행: `geomOccluders`가 `notMeasured`다. 0이 아니라 측정하지 않은 것이며 가림이 같다는 근거가 못 된다. 캡처 쌍도 없다.

**5. 결론의 문장화**
- 관측: `fullHash`가 달라졌고, 앞 3개 정점 중 2개의 법선이 위쪽(0,1,0)에서 45도 기울어진 방향으로 바뀌었다. 위치·`vhash`·변환·서브메시 구간·재질 이름·조명 파라미터는 같다.
- 추론(후보, 확정 아님): 법선 변경이 "같은 자리 색·음영이 달라 보인다"는 보고의 원인 후보다. 법선은 라이팅 계산에 쓰이는 속성이므로 Lit 계열 재질에서 음영이 달라질 수 있다는 것은 일반적 추론이다. 이 프로젝트의 Graytail 셰이더가 법선을 어떻게 쓰는지는 소스를 열어 확인하지 않았으므로 **미검증**이다.
- 메시 결함인가: 단정하지 않는다. 법선 변경이 의도된 변경인지(예: 메시 생성 코드의 법선 계산 변경)를 확인할 근거(해당 단계의 허용 목록, 변경 기록)를 찾지 못했다. 좌표와 `vhash`가 같다는 사실로 "허용"이라 판정하지도 않는다.
- 허용 변화인가: 허용 목록(단계별 의도적 변경 조건)에서 법선 변경을 허용한다는 근거를 찾지 못했다. 근거가 없으면 "허용 후보"로도 올리지 않고 보류로 둔다. 정본상 허용 목록 밖 차이는 허용하지 않는 것이 기본값이다(§5.2 의도적 변경 조건).

**6. 미검증과 다음 행동(실험 하나)**
- 반증 가능한 가설 하나: "`fullHash` 변화는 법선 속성 변화 때문이다." 반증은 8124개 정점 전체의 법선·`colors32`·UV0/UV1·인덱스를 두 쪽에서 속성별로 덤프해 비교했을 때, 법선 외의 속성도 달라졌거나 법선이 아닌 쪽만 달라진 경우다.
- 실험 하나(읽기 전용): 같은 청크 `45,110`에서 전체 정점의 속성별 덤프(법선, `colors32`, UV0/1, 인덱스)를 두 쪽에서 얻어 비교한다. 그 뒤에 이 법선 변경이 코드 의도(변경 내용·커밋 외 작업 트리 diff)에 있는지 확인한다. 두 기록의 HEAD가 같으므로 미커밋 변경 목록과 빌드 시점을 먼저 확인하는 것이 빠르다.
- 함께 필요한 관찰: 재질 인스턴스·속성 쌍, 같은 프레임 캡처 쌍(보고된 "색·음영 차이"가 실제 화면에서 어느 정도인지 확인), 조명 원본 `rawRef`, `geomOccluders` 실측.
- 이 판정은 코드·데이터를 수정하지 않았고, 수정이 필요하다면 단계 범위(현재 T1~T6 미착수)와 디렉터 승인 경계(`AGENTS.md` §6)를 따라야 한다.
